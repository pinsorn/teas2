using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.App.Platform.Roles;
using Teas.Domain;

namespace Teas.App.Masters;

/// <summary>A row as the contract writes it: members whose value is null are left out.</summary>
public sealed class Row : Dictionary<string, object?>
{
    public string S(string k) => (string)this[k]!;
    public bool B(string k) => (bool)this[k]!;
    public Row Opt(string key, object? value) { if (value is not null) this[key] = value; return this; }
}

/// <summary>Contract <c>Page&lt;Row&gt;</c> of a record kind.</summary>
public sealed record RecordPage(IReadOnlyList<Row> Items, int Total, string? NextCursor = null);

/// <summary>A stored record and its wire row.</summary>
internal sealed record Rec(Guid Id, int Version, bool Active, Row Row);

/// <summary>A request body read by member name: a member the kind does not read (a payer mode, an e-WHT flag, a treaty rate: ADR-0010, D-F5) is never looked at, so it is never stored.</summary>
internal readonly struct Body(JsonElement e)
{
    public string? Str(string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String && v.GetString()!.Trim() is { Length: > 0 } s ? s : null;
    public bool True(string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.True;
    public JsonElement? Get(string k) => e.TryGetProperty(k, out var v) ? v : null;
    public bool Blank(string k) => Get(k) is not { } v || v.ValueKind == JsonValueKind.Null || v.ValueKind == JsonValueKind.Undefined || v.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(v.GetString());
}

/// <summary>One record kind's SQL and rules; <see cref="RecordService"/> does the shared flow (404 / 409 / 422 order, audit).</summary>
internal abstract class KindOps(TeasDbContext db, Guid company)
{
    protected TeasDbContext Db => db;
    protected Guid Company => company;
    public abstract string Select { get; }
    public abstract string BaseWhere { get; }
    public abstract string[] QColumns { get; }
    public abstract string Order { get; }
    public abstract Rec Map(NpgsqlDataReader r);
    /// <summary>All field errors (the mock's validate, text verbatim); a posting.* refusal is thrown.</summary>
    public abstract Task<List<(string, string)>> ValidateAsync(Body v, Rec? prev, CancellationToken ct);
    public abstract Task<Guid> InsertAsync(Body v, CancellationToken ct);
    public abstract Task UpdateAsync(Rec prev, int version, Body v, CancellationToken ct);
    public virtual Task CanDeactivateAsync(Rec r, CancellationToken ct) => Task.CompletedTask;
    public abstract string Table { get; }
    /// <summary>The lock a write of this kind takes FIRST, before it reads anything it validates against (none by default).</summary>
    public virtual Task LockAsync(CancellationToken ct) => Task.CompletedTask;
    /// <summary>The field a unique violation on insert / update belongs to.</summary>
    public virtual (string Field, string Text) UniqueField => ("code", "รหัสนี้ใช้แล้ว");
    /// <summary>Facts the row query does not carry, computed once for a whole page (an item's inUse).</summary>
    public virtual Task FillAsync(IReadOnlyList<Rec> rows, CancellationToken ct) => Task.CompletedTask;

    public static string? Str(JsonElement? v) => v is { ValueKind: JsonValueKind.String } s && s.GetString()!.Trim() is { Length: > 0 } t ? t : null;

    public async Task<Rec?> ByIdAsync(Guid id, CancellationToken ct)
    {
        var rec = await Q.OneAsync(db, Select + " WHERE " + BaseWhere + " AND x.id = @i", Map, ct, TxSql.P("c", company), TxSql.P("i", id));
        if (rec is not null) await FillAsync([rec], ct);
        return rec;
    }

    protected Task<bool> TakenAsync(string table, string where, CancellationToken ct, params NpgsqlParameter[] ps) =>
        Q.ScalarAsync<bool>(db, $"SELECT EXISTS (SELECT 1 FROM teas.{table} x WHERE x.company_id = @c AND {where})", ct, [TxSql.P("c", company), .. ps]);
}

/// <summary>
/// SP4.2 D2 (routes 1-5, spec 4.12): customers, vendors, items and bank / cash accounts. The rules are the mock's (frontend/src/mocks/records/{parties,items,bank-accounts}.ts) verbatim, text included.
/// Order as the mock: kind (404) -> id (404) -> version (409) -> validate (422). <see cref="CreateAsync"/> opens no transaction: it runs inside IdempotencyRunner's.
/// </summary>
public sealed class RecordService(TeasDbContext db, TenantScope scope, IAudit audit, PostingRuleService posting)
{
    public static readonly string[] Kinds = ["customer", "vendor", "item", "bank-account"];

    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    KindOps Ops(string kind) => kind switch
    {
        "customer" => new PartyOps(db, Company, "customer"),
        "vendor" => new PartyOps(db, Company, "vendor"),
        "item" => new ItemOps(db, Company),
        "bank-account" => new BankOps(db, Company, posting),
        _ => throw new TeasException("record.kind_unknown"),
    };

    static Guid ParseId(string id) => Guid.TryParse(id, out var g) ? g : throw new TeasException("record.not_found");
    static TeasException Crossed() => new("record.version_conflict", "another command holds the same rows the other way round; retry");

    // ---------------------------------------------------------------- reads

    public async Task<RecordPage> ListAsync(string kind, string? q, string? active, int? limit, string? cursor, CancellationToken ct)
    {
        var ops = Ops(kind);
        var take = limit is > 0 ? Math.Min(limit.Value, 100) : 25;
        var offset = 0;
        if (cursor is not null && !TryOffset(cursor, out offset)) throw Invalid.Fields(("cursor", "ตำแหน่งหน้าไม่ถูกต้อง"));
        var text = string.IsNullOrWhiteSpace(q) ? null : q.Trim().ToLowerInvariant();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var where = " WHERE " + ops.BaseWhere + (active == "all" ? "" : active == "false" ? " AND NOT x.active" : " AND x.active")
            + (text is null ? "" : " AND (" + string.Join(" OR ", ops.QColumns.Select(c => $"strpos(lower(coalesce({c}, '')), @q) > 0")) + ")");
        NpgsqlParameter[] Ps() => text is null ? [TxSql.P("c", Company)] : [TxSql.P("c", Company), TxSql.P("q", text)];
        var from = " " + ops.Select[System.Text.RegularExpressions.Regex.Match(ops.Select, @"\bFROM teas\.\w+ x\b").Index..];
        var total = await Q.ScalarAsync<long>(db, "SELECT count(*)" + from + where, ct, Ps());
        var rows = await Q.ManyAsync(db, ops.Select + where + " ORDER BY " + ops.Order + " OFFSET @o LIMIT @l", ops.Map, ct, [.. Ps(), TxSql.P("o", offset), TxSql.P("l", take)]);
        await ops.FillAsync(rows, ct);
        var next = offset + take;
        return new([.. rows.Select(r => r.Row)], (int)total, next < total ? Convert.ToBase64String(Encoding.UTF8.GetBytes(next.ToString(CultureInfo.InvariantCulture))) : null);
    }

    static bool TryOffset(string cursor, out int offset)
    {
        offset = 0;
        var bytes = new byte[cursor.Length];
        return Convert.TryFromBase64String(cursor, bytes, out var n) && int.TryParse(Encoding.UTF8.GetString(bytes, 0, n), NumberStyles.None, CultureInfo.InvariantCulture, out offset);
    }

    public async Task<Row> GetAsync(string kind, string id, CancellationToken ct)
    {
        var ops = Ops(kind);
        var guid = ParseId(id);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        return (await ops.ByIdAsync(guid, ct) ?? throw new TeasException("record.not_found")).Row;
    }

    // ---------------------------------------------------------------- writes

    public async Task<Row> CreateAsync(string kind, JsonElement body, CancellationToken ct)
    {
        var ops = Ops(kind);
        if (body.ValueKind != JsonValueKind.Object) throw new TeasException("record.invalid");
        try
        {
            await ops.LockAsync(ct);   // before the validation reads: what it checks cannot change under it
            if (await ops.ValidateAsync(new Body(body), null, ct) is { Count: > 0 } errors) throw Invalid.Fields(errors);
            Guid id;
            try { id = await ops.InsertAsync(new Body(body), ct); }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation) { throw Invalid.Fields(ops.UniqueField); }
            var row = (await ops.ByIdAsync(id, ct) ?? throw new InvalidOperationException("the record just inserted is not visible")).Row;
            await audit.RecordAsync($"record.{kind}.create", id.ToString(), null, row, ct);
            return row;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
    }

    /// <summary>The row lock of a write, in a statement of its own (then the facts are read in new statements: READ COMMITTED).</summary>
    async Task<Rec> LockedAsync(KindOps ops, Guid id, int version, CancellationToken ct)
    {
        if (await Q.ScalarAsync<int>(db, $"SELECT 1 FROM teas.{ops.Table} WHERE company_id = @c AND id = @i FOR NO KEY UPDATE", ct, TxSql.P("c", Company), TxSql.P("i", id)) != 1) throw new TeasException("record.not_found");
        var prev = await ops.ByIdAsync(id, ct) ?? throw new TeasException("record.not_found");
        if (version != prev.Version) throw new TeasException("record.version_conflict");
        return prev;
    }

    public async Task<Row> UpdateAsync(string kind, string id, JsonElement body, CancellationToken ct)
    {
        var ops = Ops(kind);
        var guid = ParseId(id);
        var version = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : 0;
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await ops.LockAsync(ct);   // the config lock before the row lock, the order every posting-config writer takes them in
            var prev = await LockedAsync(ops, guid, version, ct);
            if (await ops.ValidateAsync(new Body(body), prev, ct) is { Count: > 0 } errors) throw Invalid.Fields(errors);
            try { await ops.UpdateAsync(prev, version, new Body(body), ct); }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation) { throw Invalid.Fields(ops.UniqueField); }
            var row = (await ops.ByIdAsync(guid, ct) ?? throw new InvalidOperationException("the record just updated is not visible")).Row;
            await audit.RecordAsync($"record.{kind}.update", id, prev.Row, row, ct);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
    }

    /// <summary>404 -> 409 -> already there (no write, no audit) -> the kind's deactivation refusal -> write.</summary>
    public async Task<Row> SetActiveAsync(string kind, string id, int version, bool active, CancellationToken ct)
    {
        var ops = Ops(kind);
        var guid = ParseId(id);
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await ops.LockAsync(ct);
            var prev = await LockedAsync(ops, guid, version, ct);
            if (prev.Active == active) return prev.Row;
            if (!active) await ops.CanDeactivateAsync(prev, ct);
            await VersionedUpdate.UpdateAsync(db, ops.Table, "active = @a", guid, version, TxSql.P("a", active));
            var row = (await ops.ByIdAsync(guid, ct) ?? throw new InvalidOperationException("the record just updated is not visible")).Row;
            await audit.RecordAsync($"record.{kind}.{(active ? "activate" : "deactivate")}", id, prev.Row, row, ct);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
    }
}

/// <summary>The lists copied from the frontend mock until SP4.4's tables replace them; MastersTables tests compare them with the TS.</summary>
public static class MasterLists
{
    public static readonly IReadOnlyList<string> Banks = ["kbank", "scb", "bbl", "ktb", "bay", "ttb", "gsb"];

    // ponytail: the mock's WHT income types (fixtures/wht-types.ts), codes only; SP4.4's WHT table replaces this list (and registers IWhtTypeDirectory)
    public static readonly IReadOnlyList<string> WhtTypes =
        ["RENT", "SVC", "SVC-IND", "ADS", "PROF", "TRANS", "COMM", "ROYAL", "INT", "INT-IND", "PRIZE", "AGRI", "ENTERTAIN", "CONTRACT", "FOR-SVC", "FOR-ROYAL"];

    public static readonly IReadOnlyList<string> PartyGroups = ["general", "major", "government", "foreign"];
}

/// <summary>M1 / M2: customers and vendors (D0a: vatStatus is required and three-valued, the branch is never defaulted).</summary>
internal sealed partial class PartyOps(TeasDbContext db, Guid company, string kind) : KindOps(db, company)
{
    static readonly string[] EntityKinds = ["individual", "juristic", "foreign"];
    static readonly string[] VatStatuses = ["yes", "no", "unknown"];
    bool Vendor => kind == "vendor";

    public override string Table => "parties";
    public override string BaseWhere => $"x.company_id = @c AND x.kind = '{kind}'";
    public override string[] QColumns => ["x.code", "x.name", "x.name_en", "x.tax_id"];
    // natural order as the mock's localeCompare(numeric): the ICU collation teas.code_natural (0201)
    public override string Order => "x.code COLLATE teas.code_natural, x.id";

    public override string Select => """
        SELECT x.id, x.version, x.active, EXISTS (SELECT 1 FROM teas.documents d WHERE d.company_id = x.company_id AND d.party_id = x.id),
               x.entity_kind, x.code, x.name, x.name_en, x.tax_id, x.branch_code, x.vat_status, x.address, x.phone, x.email, x.payment_term_days, x.party_group,
               x.default_wht_type_code, x.notes, x.vat_d_registered, x.bank_name, x.bank_account_no, x.bank_account_name, x.usual_item_ids
        FROM teas.parties x
        """;

    public override Rec Map(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        var row = new Row
        {
            ["id"] = r.GetGuid(0).ToString(), ["version"] = r.GetInt32(1), ["active"] = r.GetBoolean(2), ["inUse"] = r.GetBoolean(3),
            ["code"] = r.GetString(5), ["name"] = r.GetString(6), ["vatStatus"] = r.GetString(10), ["paymentTermDays"] = r.IsDBNull(14) ? 0 : r.GetInt32(14),
        };
        row.Opt("entityKind", S(4)).Opt("nameEn", S(7)).Opt("taxId", S(8)).Opt("branchCode", S(9)).Opt("address", S(11)).Opt("phone", S(12)).Opt("email", S(13))
            .Opt("partyGroup", S(15)).Opt("defaultWhtTypeCode", S(16)).Opt("notes", S(17));
        if (Vendor)
            row.Opt("bankName", S(19)).Opt("bankAccountNo", S(20)).Opt("bankAccountName", S(21)).Opt("vatDRegistered", r.GetBoolean(18))
                .Opt("usualItemIds", r.GetFieldValue<Guid[]>(22).Select(g => g.ToString()).ToArray());
        return new(r.GetGuid(0), r.GetInt32(1), r.GetBoolean(2), row);
    }

    public override async Task<List<(string, string)>> ValidateAsync(Body v, Rec? prev, CancellationToken ct)
    {
        var e = new List<(string, string)>();
        var entityKind = v.Str("entityKind") ?? "";
        if (!EntityKinds.Contains(entityKind)) e.Add(("entityKind", "ต้องระบุประเภทคู่ค้า"));
        var code = v.Str("code");
        if (code is null) e.Add(("code", "ต้องระบุรหัส"));
        else if (await TakenAsync("parties", "x.kind = @k AND x.code = @code AND x.id IS DISTINCT FROM @i", ct, TxSql.P("k", kind), TxSql.P("code", code), Q.N("i", NpgsqlDbType.Uuid, prev?.Id)))
            e.Add(("code", "รหัสนี้ใช้แล้ว"));
        else if (prev is not null && code != prev.Row.S("code") && prev.Row.B("inUse")) e.Add(("code", "รหัสแก้ไม่ได้หลังจากใช้ในเอกสารแล้ว"));
        if (v.Str("name") is null) e.Add(("name", "ต้องระบุชื่อ"));
        var taxId = v.Str("taxId");
        var vatStatus = v.Str("vatStatus");
        var vat = vatStatus == "yes";
        var needsBranch = vat || entityKind == "juristic";
        if (vatStatus is null || !VatStatuses.Contains(vatStatus)) e.Add(("vatStatus", "ต้องระบุสถานะจดทะเบียน VAT"));
        if (taxId is not null && !IsValidTin(taxId)) e.Add(("taxId", "เลขประจำตัวผู้เสียภาษีไม่ถูกต้อง (ตรวจสอบหลักสุดท้าย)"));
        else if (taxId is null && needsBranch) e.Add(("taxId", "ต้องระบุเลขประจำตัวผู้เสียภาษี"));
        if ((needsBranch || v.Str("branchCode") is not null) && !Branch().IsMatch(v.Str("branchCode") ?? "")) e.Add(("branchCode", "ต้องระบุสาขา 5 หลัก"));
        if (vat && v.Str("address") is null) e.Add(("address", kind == "customer" ? "ผู้ซื้อที่จดทะเบียน VAT ต้องมีที่อยู่ตามทะเบียน" : "ผู้ขายที่จดทะเบียน VAT ต้องมีที่อยู่ตามทะเบียน"));
        if (!v.Blank("paymentTermDays") && TermDays(v) is null) e.Add(("paymentTermDays", "ต้องเป็นจำนวนเต็มไม่น้อยกว่า 0"));
        var group = v.Str("partyGroup");
        if (group is not null && !MasterLists.PartyGroups.Contains(group)) e.Add(("partyGroup", "กลุ่มไม่ถูกต้อง"));
        var wht = v.Str("defaultWhtTypeCode");
        if (wht is not null && !MasterLists.WhtTypes.Contains(wht)) e.Add(("defaultWhtTypeCode", "ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้"));
        if (Vendor && v.Get("usualItemIds") is { ValueKind: JsonValueKind.Array } items)
        {
            var ids = items.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.String && Guid.TryParse(x.GetString(), out var g) ? g : (Guid?)null).ToList();
            var distinct = ids.OfType<Guid>().Distinct().ToArray();
            if (ids.Any(g => g is null) || await Q.ScalarAsync<long>(Db, "SELECT count(*) FROM teas.items WHERE company_id = @c AND id = ANY(@ids)", ct,
                    TxSql.P("c", Company), Q.N("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid, distinct)) != distinct.Length)
                e.Add(("usualItemIds", "มีสินค้าที่ไม่พบในบริษัทนี้"));
        }
        return e;
    }

    static int? TermDays(Body v) =>
        v.Get("paymentTermDays") is { ValueKind: JsonValueKind.Number } n && n.TryGetInt32(out var d) && d >= 0 ? d : null;

    [GeneratedRegex(@"^\d{5}$")] private static partial Regex Branch();

    static bool IsValidTin(string tin)
    {
        if (tin.Length != 13 || !tin.All(char.IsAsciiDigit)) return false;
        var sum = 0;
        for (var i = 0; i < 12; i++) sum += (tin[i] - '0') * (13 - i);
        return (11 - sum % 11) % 10 == tin[12] - '0';
    }

    NpgsqlParameter[] Params(Body v)
    {
        var taxId = v.Str("taxId");
        var foreignVat = Vendor && v.Str("entityKind") == "foreign" && v.True("vatDRegistered");
        var bank = Vendor ? (Name: v.Str("bankName"), No: v.Str("bankAccountNo"), Account: v.Str("bankAccountName")) : default;
        var items = Vendor && v.Get("usualItemIds") is { ValueKind: JsonValueKind.Array } a ? a.EnumerateArray().Select(x => Guid.Parse(x.GetString()!)).Distinct().ToArray() : [];
        return
        [
            TxSql.P("code", v.Str("code")!), TxSql.P("name", v.Str("name")!), TxSql.P("ek", v.Str("entityKind")!), Q.N("nen", NpgsqlDbType.Text, v.Str("nameEn")), Q.N("tax", NpgsqlDbType.Text, taxId),
            Q.N("br", NpgsqlDbType.Text, taxId is null ? null : v.Str("branchCode")), TxSql.P("vs", v.Str("vatStatus")!), Q.N("adr", NpgsqlDbType.Text, v.Str("address")),
            Q.N("ph", NpgsqlDbType.Text, v.Str("phone")), Q.N("em", NpgsqlDbType.Text, v.Str("email")), TxSql.P("pt", TermDays(v) ?? 0), Q.N("pg", NpgsqlDbType.Text, v.Str("partyGroup")),
            Q.N("wht", NpgsqlDbType.Text, v.Str("defaultWhtTypeCode")), Q.N("nt", NpgsqlDbType.Text, v.Str("notes")), TxSql.P("vd", foreignVat),
            Q.N("bn", NpgsqlDbType.Text, bank.Name), Q.N("bno", NpgsqlDbType.Text, bank.No), Q.N("ban", NpgsqlDbType.Text, bank.Account),
            Q.N("ui", NpgsqlDbType.Array | NpgsqlDbType.Uuid, items),
        ];
    }

    public override Task<Guid> InsertAsync(Body v, CancellationToken ct) => Q.ScalarAsync<Guid>(Db, """
        INSERT INTO teas.parties (company_id, kind, code, name, entity_kind, name_en, tax_id, branch_code, vat_status, address, phone, email, payment_term_days, party_group,
                                  default_wht_type_code, notes, vat_d_registered, bank_name, bank_account_no, bank_account_name, usual_item_ids)
        VALUES (@c, @k, @code, @name, @ek, @nen, @tax, @br, @vs, @adr, @ph, @em, @pt, @pg, @wht, @nt, @vd, @bn, @bno, @ban, @ui) RETURNING id
        """, ct, [TxSql.P("c", Company), TxSql.P("k", kind), .. Params(v)]);

    public override Task UpdateAsync(Rec prev, int version, Body v, CancellationToken ct) => VersionedUpdate.UpdateAsync(Db, "parties", """
        code = @code, name = @name, entity_kind = @ek, name_en = @nen, tax_id = @tax, branch_code = @br, vat_status = @vs, address = @adr, phone = @ph, email = @em, payment_term_days = @pt,
        party_group = @pg, default_wht_type_code = @wht, notes = @nt, vat_d_registered = @vd, bank_name = @bn, bank_account_no = @bno, bank_account_name = @ban, usual_item_ids = @ui
        """, prev.Id, version, Params(v));
}

/// <summary>M2b: items.</summary>
internal sealed partial class ItemOps(TeasDbContext db, Guid company) : KindOps(db, company)
{
    public override string Table => "items";
    public override string BaseWhere => "x.company_id = @c";
    public override string[] QColumns => ["x.code", "x.name"];
    public override string Order => "x.code COLLATE teas.code_natural, x.id";

    public override string Select => """
        SELECT x.id, x.version, x.active, false,
               x.kind, x.code, x.name, x.unit, x.unit_price, x.tax_code, x.wht_type_code, x.usage_sales, x.usage_purchase, x.expense_category
        FROM teas.items x
        """;

    /// <summary>
    /// inUse (a document line names the item) for the whole page in ONE query over the page's ids, not one scan per row.
    /// ponytail: scans the company's document lines once per page; a GIN index on documents.lines when documents grow.
    /// </summary>
    public override async Task FillAsync(IReadOnlyList<Rec> rows, CancellationToken ct)
    {
        if (rows.Count == 0) return;
        var used = (await Q.ManyAsync(Db, """
            SELECT DISTINCT l ->> 'itemId' FROM teas.documents d, jsonb_array_elements(d.lines) l WHERE d.company_id = @c AND l ->> 'itemId' = ANY(@ids)
            """, r => r.GetString(0), ct, TxSql.P("c", Company), TxSql.P("ids", rows.Select(r => r.Id.ToString()).ToArray()))).ToHashSet();
        foreach (var r in rows) r.Row["inUse"] = used.Contains(r.Id.ToString());
    }

    public override Rec Map(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        bool sales = r.GetBoolean(11), purchase = r.GetBoolean(12);
        var row = new Row
        {
            ["id"] = r.GetGuid(0).ToString(), ["version"] = r.GetInt32(1), ["active"] = r.GetBoolean(2), ["inUse"] = r.GetBoolean(3), ["kind"] = r.GetString(4), ["code"] = r.GetString(5),
            ["name"] = r.GetString(6), ["unit"] = r.GetString(7), ["unitPrice"] = (r.IsDBNull(8) ? 0m : r.GetDecimal(8)).ToString("F2", CultureInfo.InvariantCulture), ["taxCode"] = S(9) ?? "EX",
            ["usage"] = sales && purchase ? "both" : purchase ? "purchase" : "sales", ["usageSales"] = sales, ["usagePurchase"] = purchase,
        };
        row.Opt("whtTypeCode", S(10)).Opt("expenseCategory", S(13));
        return new(r.GetGuid(0), r.GetInt32(1), r.GetBoolean(2), row);
    }

    /// <summary>Blank = 0.00; otherwise a non-negative number with at most two decimals (and the 16 integer digits numeric(18,2) holds).</summary>
    static string? Price(Body v)
    {
        var s = v.Get("unitPrice") is { } p ? p.ValueKind switch { JsonValueKind.Number => p.GetRawText(), JsonValueKind.String => p.GetString()!.Trim(), _ => "" } : "";
        if (s.Length == 0) return "0.00";
        return PriceRule().IsMatch(s) ? decimal.Parse(s, CultureInfo.InvariantCulture).ToString("F2", CultureInfo.InvariantCulture) : null;
    }

    [GeneratedRegex(@"^\d{1,16}(\.\d{1,2})?$")] private static partial Regex PriceRule();

    public override async Task<List<(string, string)>> ValidateAsync(Body v, Rec? prev, CancellationToken ct)
    {
        var e = new List<(string, string)>();
        var kind = v.Str("kind") ?? "";
        if (kind is not ("good" or "service")) e.Add(("kind", "ต้องเลือกประเภท"));
        var code = v.Str("code");
        if (code is null) e.Add(("code", "ต้องระบุรหัส"));
        else if (await TakenAsync("items", "x.code = @code AND x.id IS DISTINCT FROM @i", ct, TxSql.P("code", code), Q.N("i", NpgsqlDbType.Uuid, prev?.Id))) e.Add(("code", "รหัสนี้ใช้แล้ว"));
        else if (prev is not null && code != prev.Row.S("code") && prev.Row.B("inUse")) e.Add(("code", "รหัสแก้ไม่ได้หลังจากใช้ในเอกสารแล้ว"));
        if (v.Str("name") is null) e.Add(("name", "ต้องระบุชื่อ"));
        if (v.Str("unit") is null) e.Add(("unit", "ต้องระบุหน่วย"));
        if (Price(v) is null) e.Add(("unitPrice", "ราคาต่อหน่วยต้องเป็นตัวเลขไม่ติดลบ ทศนิยมไม่เกิน 2 ตำแหน่ง"));
        // a non-VAT company has no VAT code to choose: whatever arrives is ignored (stored EX)
        if (await VatAsync(ct) && v.Str("taxCode") is { } tc && tc is not ("S7" or "Z0" or "EX")) e.Add(("taxCode", "รหัสภาษีไม่ถูกต้อง"));
        if (kind != "good" && v.Str("whtTypeCode") is { } wht && !MasterLists.WhtTypes.Contains(wht)) e.Add(("whtTypeCode", "ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้"));
        if (!v.True("usageSales") && !v.True("usagePurchase")) e.Add(("usageSales", "ต้องเลือกอย่างน้อยหนึ่งการใช้งาน"));
        if (v.True("usagePurchase") && v.Str("expenseCategory") is { } cat
            && !await Q.ScalarAsync<bool>(Db, "SELECT EXISTS (SELECT 1 FROM teas.expense_categories WHERE company_id = @c AND code = @k)", ct, TxSql.P("c", Company), TxSql.P("k", cat)))
            e.Add(("expenseCategory", "ไม่พบหมวดค่าใช้จ่ายนี้"));
        return e;
    }

    Task<bool> VatAsync(CancellationToken ct) => Q.ScalarAsync<bool>(Db, "SELECT vat_registered FROM teas.companies WHERE id = @c", ct, TxSql.P("c", Company));

    async Task<NpgsqlParameter[]> ParamsAsync(Body v, CancellationToken ct)
    {
        var service = v.Str("kind") == "service";
        var purchase = v.True("usagePurchase");
        return
        [
            TxSql.P("code", v.Str("code")!), TxSql.P("kind", v.Str("kind")!), TxSql.P("name", v.Str("name")!), TxSql.P("unit", v.Str("unit")!), TxSql.P("price", decimal.Parse(Price(v)!, CultureInfo.InvariantCulture)),
            TxSql.P("tax", await VatAsync(ct) ? v.Str("taxCode") ?? "S7" : "EX"), Q.N("wht", NpgsqlDbType.Text, service ? v.Str("whtTypeCode") : null),
            TxSql.P("us", v.True("usageSales")), TxSql.P("up", purchase), Q.N("cat", NpgsqlDbType.Text, purchase ? v.Str("expenseCategory") : null),
        ];
    }

    public override async Task<Guid> InsertAsync(Body v, CancellationToken ct) => await Q.ScalarAsync<Guid>(Db, """
        INSERT INTO teas.items (company_id, code, kind, name, unit, unit_price, tax_code, wht_type_code, usage_sales, usage_purchase, expense_category)
        VALUES (@c, @code, @kind, @name, @unit, @price, @tax, @wht, @us, @up, @cat) RETURNING id
        """, ct, [TxSql.P("c", Company), .. await ParamsAsync(v, ct)]);

    public override async Task UpdateAsync(Rec prev, int version, Body v, CancellationToken ct) => await VersionedUpdate.UpdateAsync(Db, "items",
        "code = @code, kind = @kind, name = @name, unit = @unit, unit_price = @price, tax_code = @tax, wht_type_code = @wht, usage_sales = @us, usage_purchase = @up, expense_category = @cat",
        prev.Id, version, await ParamsAsync(v, ct));
}
