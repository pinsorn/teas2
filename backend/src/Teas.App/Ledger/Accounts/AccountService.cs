using System.Globalization;
using System.Text;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.App.Platform.Roles;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.Accounts;

/// <summary>The contract vocabulary of the chart (frontend/src/contract/ledger.ts: ACCOUNT_CLASSES, SUB_CLASS_GROUP, DBD_LINES, PND50_BOXES); AccountsTests compares them with the TS.</summary>
public static class ChartVocabulary
{
    public static readonly IReadOnlyList<string> Classes =
    [
        "current-asset", "non-current-asset", "current-liability", "non-current-liability", "equity", "sales-revenue", "other-income", "cost-of-sales",
        "selling-admin-expense", "other-expense", "finance-cost", "income-tax",
    ];

    public static readonly IReadOnlyDictionary<string, string> SubClassGroup = new Dictionary<string, string>
    {
        ["header"] = "any",
        ["cash"] = "asset",
        ["bank"] = "asset",
        ["receivable"] = "asset",
        ["prepayment"] = "asset",
        ["tax-asset"] = "asset",
        ["current-asset"] = "asset",
        ["fixed-asset"] = "asset",
        ["accumulated-depreciation"] = "asset",
        ["payable"] = "liability",
        ["accrual"] = "liability",
        ["tax-liability"] = "liability",
        ["deposit"] = "liability",
        ["payroll-liability"] = "liability",
        ["current-liability"] = "liability",
        ["capital"] = "equity",
        ["retained"] = "equity",
        ["current-year"] = "equity",
        ["opening"] = "equity",
        ["sales"] = "revenue",
        ["contra-sales"] = "revenue",
        ["other-income"] = "revenue",
        ["expense"] = "expense",
        ["payroll-expense"] = "expense",
    };

    public static readonly IReadOnlyList<string> DbdLines =
    [
        "bs-cash-and-equivalents", "bs-short-term-investments", "bs-trade-and-other-current-receivables", "bs-contract-assets-current", "bs-short-term-loans-given",
        "bs-inventories", "bs-current-tax-asset", "bs-biological-assets-current", "bs-other-current-assets", "bs-held-for-sale-current", "bs-pledged-deposits",
        "bs-investment-subsidiaries", "bs-investment-joint-ventures", "bs-investment-associates", "bs-other-long-term-investments",
        "bs-trade-and-other-noncurrent-receivables", "bs-long-term-loans-given", "bs-contract-assets-noncurrent", "bs-investment-property", "bs-ppe", "bs-goodwill",
        "bs-intangible-assets", "bs-biological-assets-noncurrent", "bs-deferred-tax-asset", "bs-other-noncurrent-assets", "bs-held-for-sale-noncurrent",
        "bs-overdrafts-and-bank-loans-short", "bs-trade-and-other-current-payables", "bs-billings-in-excess-current", "bs-long-term-debt-current-portion",
        "bs-finance-lease-current-portion", "bs-short-term-loans-received", "bs-income-tax-payable", "bs-employee-benefit-provision-current",
        "bs-other-short-term-provisions", "bs-other-current-liabilities", "bs-long-term-borrowings", "bs-finance-lease-liabilities",
        "bs-trade-and-other-noncurrent-payables", "bs-billings-in-excess-noncurrent", "bs-deferred-tax-liability", "bs-employee-benefit-provision-noncurrent",
        "bs-other-long-term-provisions", "bs-other-noncurrent-liabilities", "bs-paid-up-capital", "bs-share-premium", "bs-other-capital-surplus", "bs-legal-reserve",
        "bs-other-appropriated", "bs-unappropriated", "bs-other-equity-interest", "bs-other-equity-components", "bs-non-controlling-interests",
        "pl-revenue-from-sales-or-services", "pl-cost-of-sales-or-services", "pl-other-income", "pl-selling-expenses", "pl-administrative-expenses", "pl-other-expenses",
        "pl-equity-method-share", "pl-finance-costs", "pl-income-tax",
    ];

    public static readonly IReadOnlyList<string> Pnd50Boxes =
    [
        "p50-revenue-direct", "p50-cogs-opening-inventory", "p50-cogs-purchases", "p50-cogs-goodwill-rights", "p50-cogs-purchase-expenses", "p50-cogs-closing-inventory",
        "p50-prod-opening-materials", "p50-prod-materials-purchases", "p50-prod-materials-purchase-expenses", "p50-prod-closing-materials", "p50-prod-opening-wip",
        "p50-prod-wages", "p50-prod-goodwill-rights", "p50-prod-fuel-energy", "p50-prod-packaging", "p50-prod-depreciation", "p50-prod-other", "p50-prod-closing-wip",
        "p50-other-income-disposal-gain", "p50-other-income-fx-gain", "p50-other-income-interest", "p50-other-income-dividend", "p50-other-income-tax-refund",
        "p50-other-income-misc", "p50-other-expense-disposal-loss", "p50-other-expense-fx-loss", "p50-other-expense-finance-cost", "p50-other-expense-misc",
        "p50-sga-employee", "p50-sga-director-pay", "p50-sga-utilities", "p50-sga-travel", "p50-sga-freight", "p50-sga-rent", "p50-sga-repairs", "p50-sga-entertainment",
        "p50-sga-commission-advertising", "p50-sga-specific-business-tax", "p50-sga-other-taxes", "p50-sga-finance-cost", "p50-sga-bookkeeping", "p50-sga-audit",
        "p50-sga-political-donation", "p50-sga-charity", "p50-sga-education-sport", "p50-sga-advisory-fees", "p50-sga-other-fees", "p50-sga-bad-debt",
        "p50-sga-depreciation", "p50-sga-other", "p50-sga-double-deduction", "p50-income-tax",
    ];
}

/// <summary>Contract <c>AccountBody</c>. class / dbdLine / pnd50Box are plain strings on the wire (checked here with the mock's field texts) so a wrong value is a field error, not a binding failure.</summary>
public sealed record AccountBody(string Code, string NameTh, string Class, string SubClass, string? NameEn = null, string? Parent = null, bool? Postable = null,
    string? DbdLine = null, string? Pnd50Box = null);

/// <summary>Contract <c>AccountRow</c>. <see cref="Id"/> is the account's uuid; <see cref="Parent"/> is the parent's CODE.</summary>
public sealed record AccountRow(string Id, int Version, bool Active, bool InUse, string Code, string Name, string NameTh, bool Postable, string Class, string SubClass,
    string? NameEn = null, string? Parent = null, string? DbdLine = null, string? Pnd50Box = null, string? DimensionRules = null);

/// <summary>Contract <c>Page&lt;AccountRow&gt;</c>.</summary>
public sealed record AccountPage(IReadOnlyList<AccountRow> Items, int? Total = null, string? NextCursor = null);

/// <summary>Contract <c>PostableAccount</c>.</summary>
public sealed record PostableAccount(string Code, string NameTh, string Class);

/// <summary>
/// SP4.1 L3 (spec 4.5, routes 1-7): the chart of accounts. The rules are the mock's (frontend/src/mocks/records/accounts.ts) verbatim, text included. Every write
/// is one transaction that first locks the account row in a statement of its own (SELECT 1 ... FOR UPDATE) and only then reads used / balance / claims / parent facts in NEW statements
/// (READ COMMITTED: a locking statement that waited still returns its pre-wait snapshot, so an EXISTS inside it would miss the posting it waited for). Post reads its accounts FOR SHARE, so the two serialize both ways.
/// <see cref="CreateAsync"/> opens no transaction: it runs inside IdempotencyRunner's.
/// </summary>
public sealed class AccountService(TeasDbContext db, TenantScope scope, IAudit audit, IEnumerable<IAccountClaim> claims)
{
    Guid Company => scope.Current.CompanyId ?? throw new InvalidOperationException("accounts need a company scope");

    sealed record Acct(Guid Id, int Version, bool Active, bool InUse, string Code, string NameTh, string? NameEn, string? ParentCode, bool Postable, string Class, string SubClass,
        string? DbdLine, string? Pnd50Box, string Dims, Guid? ParentId, string? ParentClass, string? ControlRole)
    {
        public AccountRow ToRow() => new(Id.ToString(), Version, Active, InUse, Code, NameTh, NameTh, Postable, Class, SubClass, NameEn, ParentCode, DbdLine, Pnd50Box, DimensionText(Dims));
        public AccountFacts Facts => new(Id, Code, NameTh, Class, SubClass, ControlRole, Postable, Active);
        public object Shape => new { code = Code, nameTh = NameTh, nameEn = NameEn, parent = ParentCode, postable = Postable, @class = Class, subClass = SubClass, dbdLine = DbdLine, pnd50Box = Pnd50Box, active = Active, version = Version };
    }

    const string Select = """
        SELECT a.id, a.version, a.active, EXISTS (SELECT 1 FROM teas.journal_lines l WHERE l.company_id = a.company_id AND l.account_code = a.code),
               a.code, a.name_th, a.name_en, p.code, a.postable, a.class, a.sub_class, a.dbd_line, a.pnd50_box, a.dimension_rules::text, a.parent_id, p.class, a.control_role
        FROM teas.accounts a LEFT JOIN teas.accounts p ON p.company_id = a.company_id AND p.id = a.parent_id
        """;

    static Acct Read(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        return new(r.GetGuid(0), r.GetInt32(1), r.GetBoolean(2), r.GetBoolean(3), r.GetString(4), r.GetString(5), S(6), S(7), r.GetBoolean(8), r.GetString(9), r.GetString(10), S(11), S(12),
            r.GetString(13), r.IsDBNull(14) ? null : r.GetGuid(14), S(15), S(16));
    }

    static readonly IReadOnlyDictionary<string, string> RuleTh = new Dictionary<string, string> { ["required"] = "บังคับ", ["optional"] = "ไม่บังคับ", ["forbidden"] = "ห้ามใช้" };

    /// <summary>The structured rules as the list shows them: "แผนก: บังคับ, ..." (edited in ST2).</summary>
    static string? DimensionText(string json)
    {
        var rules = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        return rules.Count == 0 ? null : string.Join(", ", rules.Select(kv => $"{kv.Key}: {RuleTh.GetValueOrDefault(kv.Value, kv.Value)}"));
    }

    Task<Acct?> ByIdAsync(Guid id, CancellationToken ct) =>
        Q.OneAsync(db, Select + " WHERE a.company_id = @c AND a.id = @i", Read, ct, TxSql.P("c", Company), TxSql.P("i", id));

    /// <summary>The row lock of an account write, in a statement of its own: false = no such account (404).</summary>
    async Task<bool> LockAsync(Guid id, CancellationToken ct) =>
        await Q.ScalarAsync<int>(db, "SELECT 1 FROM teas.accounts WHERE company_id = @c AND id = @i FOR UPDATE", ct, TxSql.P("c", Company), TxSql.P("i", id)) == 1;

    /// <summary>A named parent is read FOR SHARE (held to commit): it cannot become postable while a child is being put under it. Facts (postable, class) are re-read after any wait.</summary>
    async Task<Acct?> ParentAsync(string code, CancellationToken ct)
    {
        var id = await Q.ScalarAsync<Guid?>(db, "SELECT id FROM teas.accounts WHERE company_id = @c AND code = @k FOR SHARE", ct, TxSql.P("c", Company), TxSql.P("k", code));
        return id is { } g ? await ByIdAsync(g, ct) : null;
    }

    static TeasException Crossed() => new("record.version_conflict", "another command holds the same rows the other way round; retry");

    static Guid ParseId(string id) => Guid.TryParse(id, out var g) ? g : throw new TeasException("record.not_found");

    static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    // ---------------------------------------------------------------- reads

    /// <param name="active">"all", "false" (inactive only), anything else = active only (the mock's list).</param>
    public async Task<AccountPage> ListAsync(string? q, string? active, int? limit, string? cursor, CancellationToken ct)
    {
        var take = limit is > 0 ? Math.Min(limit.Value, 100) : 25;   // the mock: 0 / absent = 25
        var offset = 0;
        if (cursor is not null && !TryOffset(cursor, out offset)) throw Invalid.Fields(("cursor", "ตำแหน่งหน้าไม่ถูกต้อง"));   // any cursor we did not issue is a 422
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var where = " WHERE a.company_id = @c" + (active == "all" ? "" : active == "false" ? " AND NOT a.active" : " AND a.active")
            + (Clean(q) is null ? "" : " AND (strpos(lower(a.code), @q) > 0 OR strpos(lower(a.name_th), @q) > 0 OR strpos(lower(coalesce(a.name_en, '')), @q) > 0)");
        NpgsqlParameter[] Ps() => Clean(q) is { } text ? [TxSql.P("c", Company), TxSql.P("q", text.ToLowerInvariant())] : [TxSql.P("c", Company)];   // a parameter belongs to one command
        var total = await Q.ScalarAsync<long>(db, "SELECT count(*) FROM teas.accounts a" + where, ct, Ps());
        var rows = await Q.ManyAsync(db, Select + where + " ORDER BY a.code::int OFFSET @o LIMIT @l", Read, ct, [.. Ps(), TxSql.P("o", offset), TxSql.P("l", take)]);
        var next = offset + take;
        return new([.. rows.Select(r => r.ToRow())], (int)total, next < total ? Convert.ToBase64String(Encoding.UTF8.GetBytes(next.ToString(CultureInfo.InvariantCulture))) : null);
    }

    static bool TryOffset(string cursor, out int offset)
    {
        offset = 0;
        var bytes = new byte[cursor.Length];
        return Convert.TryFromBase64String(cursor, bytes, out var n) && int.TryParse(Encoding.UTF8.GetString(bytes, 0, n), NumberStyles.None, CultureInfo.InvariantCulture, out offset);
    }

    public async Task<AccountRow> GetAsync(string id, CancellationToken ct)
    {
        var guid = ParseId(id);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        return (await ByIdAsync(guid, ct) ?? throw new TeasException("record.not_found")).ToRow();
    }

    /// <summary>Route 6: postable, active accounts a journal voucher may touch (?for=OB: an opening balance may touch every one but the system's own equity).</summary>
    public async Task<IReadOnlyList<PostableAccount>> JournalAccountsAsync(string? forDoc, CancellationToken ct)
    {
        var ob = forDoc == "OB";
        return await PickerAsync(a => ob ? a.Facts.SubClass is not ("opening" or "current-year") : ControlExit.Of(a.Facts, a.Roles, ManualScope.Jv) is null, ct);
    }

    /// <summary>Route 7: postable, active accounts an inline journal on a bank line may touch.</summary>
    public Task<IReadOnlyList<PostableAccount>> InlineAccountsAsync(CancellationToken ct) => PickerAsync(a => ControlExit.Of(a.Facts, a.Roles, ManualScope.Inline) is null, ct);

    async Task<IReadOnlyList<PostableAccount>> PickerAsync(Func<(AccountFacts Facts, List<AccountingRole> Roles), bool> keep, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var rows = await Q.ManyAsync(db, """
            SELECT a.id, a.code, a.name_th, a.class, a.sub_class, a.control_role, a.postable, a.active,
                   coalesce((SELECT array_agg(r.role) FROM teas.posting_rules r WHERE r.company_id = a.company_id AND r.account_id = a.id), '{}')
            FROM teas.accounts a WHERE a.company_id = @c AND a.postable AND a.active ORDER BY a.code::int
            """, r =>
        {
            var facts = new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7));
            return (Facts: facts, Roles: RolesOf(r.GetFieldValue<string[]>(8), facts.ControlRole));
        }, ct, TxSql.P("c", Company));
        return [.. rows.Where(keep).Select(a => new PostableAccount(a.Facts.Code, a.Facts.Name, a.Facts.Class))];
    }

    static List<AccountingRole> RolesOf(IEnumerable<string> ruleRoles, string? controlRole) =>
        [.. ruleRoles.Append(controlRole).Where(x => x is not null).Select(x => Enum.TryParse<AccountingRole>(x, out var role) ? (AccountingRole?)role : null).OfType<AccountingRole>()];

    async Task<List<AccountingRole>> RolesAsync(Acct a, CancellationToken ct) =>
        RolesOf(await Q.ManyAsync(db, "SELECT DISTINCT role FROM teas.posting_rules WHERE company_id = @c AND account_id = @a", r => r.GetString(0), ct, TxSql.P("c", Company), TxSql.P("a", a.Id)), a.ControlRole);

    async Task<AccountClaim?> ClaimOfAsync(Acct a, CancellationToken ct)
    {
        foreach (var c in claims.OrderBy(x => x.Order))
            if (await c.ClaimAsync(db, Company, a.Id, ct) is { } claim) return claim;
        return null;
    }

    // ---------------------------------------------------------------- validation (mock accountImpl.validate)

    static readonly IReadOnlyDictionary<string, string> GroupTh = new Dictionary<string, string>
    {
        ["asset"] = "สินทรัพย์", ["liability"] = "หนี้สิน", ["equity"] = "ส่วนของเจ้าของ", ["revenue"] = "รายได้", ["expense"] = "ค่าใช้จ่าย",
    };

    static string Group(string cls) => GroupTh[AccountClasses.GroupOf[cls]];

    /// <summary>In the mock's order: the frozen-after-use rule, the controlled-account rule, then every field error together (422 record.invalid). Returns the parent row.</summary>
    async Task<Acct?> ValidateAsync(Acct? prev, AccountBody v, CancellationToken ct)
    {
        var code = Clean(v.Code); var parent = Clean(v.Parent); var cls = Clean(v.Class); var sub = Clean(v.SubClass);
        var postable = v.Postable ?? prev?.Postable ?? true;
        var classOk = cls is not null && ChartVocabulary.Classes.Contains(cls);
        var parentRow = parent is null ? null : await ParentAsync(parent, ct);

        if (prev is { InUse: true })
        {
            var changed = new List<string>();
            if (code != prev.Code) changed.Add("รหัส");
            if (cls != prev.Class) changed.Add("หมวดบัญชี");
            if (sub != prev.SubClass) changed.Add("ประเภทย่อย");
            if (postable != prev.Postable) changed.Add("การลงรายการ");
            if (parent != prev.ParentCode && parentRow?.Class != prev.ParentClass) changed.Add("บัญชีหมวดที่อยู่ภายใต้ (ย้ายข้ามหมวดบัญชี)");
            if (changed.Count > 0)
                throw new TeasException("account.in_use", $"แก้{string.Join(" / ", changed)}ของบัญชี {prev.Code} ไม่ได้ เพราะมีรายการบัญชีแล้ว (แก้ชื่อและการจับคู่งบการเงินได้ ถ้าต้องการเปลี่ยนให้เปิดบัญชีใหม่แล้วโอนยอดด้วยสมุดรายวัน)");
        }

        if (prev is not null && (cls != prev.Class || sub != prev.SubClass))
        {
            var roles = await RolesAsync(prev, ct);
            var exit = ControlExit.Of(prev.Facts, roles, ManualScope.Jv) ?? ControlExit.Of(prev.Facts, roles, ManualScope.Inline);
            if (exit is not null)
                throw new TeasException("account.controlled", $"แก้หมวดบัญชี/ประเภทย่อยของบัญชี {prev.Code} ไม่ได้ เพราะเป็นบัญชีควบคุมที่เอกสารหรือหน้าจอเฉพาะเป็นเจ้าของ ({exit})");
        }

        var errors = new List<(string, string)>();
        if (code is null || !System.Text.RegularExpressions.Regex.IsMatch(code, "^[0-9]{4,6}$")) errors.Add(("code", "รหัสบัญชีต้องเป็นตัวเลข 4–6 หลัก"));
        else if (await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.accounts WHERE company_id = @c AND code = @k AND id <> @i)", ct, TxSql.P("c", Company), TxSql.P("k", code), TxSql.P("i", prev?.Id ?? Guid.Empty)))
            errors.Add(("code", "รหัสบัญชีนี้ใช้แล้ว"));
        else if (prev is not null && code != prev.Code && await ClaimOfAsync(prev, ct) is { } claim)
            errors.Add(("code", $"เปลี่ยนรหัสไม่ได้ {claim.Text}"));
        if (Clean(v.NameTh) is null) errors.Add(("nameTh", "ต้องระบุชื่อบัญชี"));
        if (!classOk) errors.Add(("class", "ต้องเลือกหมวดบัญชี"));
        if (sub is null || !ChartVocabulary.SubClassGroup.ContainsKey(sub)) errors.Add(("subClass", "ต้องเลือกประเภทย่อย"));
        else if (classOk && ChartVocabulary.SubClassGroup[sub] != "any" && ChartVocabulary.SubClassGroup[sub] != AccountClasses.GroupOf[cls!]) errors.Add(("subClass", "ประเภทย่อยนี้ไม่ใช่ของหมวดบัญชีที่เลือก"));
        if (Clean(v.DbdLine) is { } dbd && !ChartVocabulary.DbdLines.Contains(dbd)) errors.Add(("dbdLine", "ไม่พบบรรทัดงบการเงิน (DBD) นี้"));
        if (Clean(v.Pnd50Box) is { } box && !ChartVocabulary.Pnd50Boxes.Contains(box)) errors.Add(("pnd50Box", "ไม่พบช่อง ภ.ง.ด.50 นี้"));

        if (parent is not null)
        {
            if (parentRow is null) errors.Add(("parent", "ไม่พบบัญชีหมวดนี้"));
            else if (parentRow.Postable) errors.Add(("parent", "ต้องเลือกบัญชีหมวด (ไม่ใช่บัญชีที่ลงรายการได้)"));
            else if (prev is not null && await Q.ScalarAsync<bool>(db, """
                WITH RECURSIVE up AS (SELECT id, parent_id FROM teas.accounts WHERE company_id = @c AND id = @p
                                      UNION ALL SELECT a.id, a.parent_id FROM teas.accounts a JOIN up ON a.id = up.parent_id AND a.company_id = @c)
                SELECT EXISTS (SELECT 1 FROM up WHERE id = @s)
                """, ct, TxSql.P("c", Company), TxSql.P("p", parentRow.Id), TxSql.P("s", prev.Id)))
                errors.Add(("parent", "ย้ายบัญชีหมวดไปไว้ใต้ตัวเองหรือบัญชีย่อยของตัวเองไม่ได้"));
            else if (classOk && AccountClasses.GroupOf[parentRow.Class] != AccountClasses.GroupOf[cls!])
                errors.Add(("parent", $"ย้ายไปไว้ใต้บัญชีหมวดของหมวดอื่นไม่ได้ (หมวด{Group(parentRow.Class)} ≠ หมวด{Group(cls!)})"));
        }
        else if (postable) errors.Add(("parent", "บัญชีที่ลงรายการได้ต้องอยู่ใต้บัญชีหมวด"));
        if (prev is not null && await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.accounts WHERE company_id = @c AND parent_id = @i)", ct, TxSql.P("c", Company), TxSql.P("i", prev.Id)))
        {   // a header with sub-accounts stays a header of its group
            if (postable) errors.Add(("postable", "บัญชีหมวดที่มีบัญชีย่อยเปลี่ยนเป็นบัญชีที่ลงรายการได้ไม่ได้"));
            if (classOk && AccountClasses.GroupOf[cls!] != AccountClasses.GroupOf[prev.Class]) errors.Add(("class", "เปลี่ยนหมวดของบัญชีหมวดที่มีบัญชีย่อยไม่ได้"));
        }
        if (errors.Count > 0) throw Invalid.Fields(errors);
        return parentRow;
    }

    // ---------------------------------------------------------------- writes

    /// <summary>Runs inside IdempotencyRunner's transaction (route 3).</summary>
    public async Task<AccountRow> CreateAsync(AccountBody v, CancellationToken ct)
    {
        Acct? parent;
        try { parent = await ValidateAsync(null, v, ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
        Guid id;
        try
        {
            id = await Q.ScalarAsync<Guid>(db, """
                INSERT INTO teas.accounts (company_id, code, name_th, name_en, parent_id, postable, class, sub_class, dbd_line, pnd50_box)
                VALUES (@c, @code, @nth, @nen, @par, @pst, @cls, @sub, @dbd, @pnd) RETURNING id
                """, ct, Params(v, parent, null));
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation) { throw Invalid.Fields(("code", "รหัสบัญชีนี้ใช้แล้ว")); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
        var row = await ByIdAsync(id, ct) ?? throw new InvalidOperationException("the account just inserted is not visible");
        await audit.RecordAsync("record.account.create", id.ToString(), null, row.Shape, ct);
        return row.ToRow();
    }

    NpgsqlParameter[] Params(AccountBody v, Acct? parent, Acct? prev) =>
    [
        TxSql.P("c", Company), TxSql.P("code", Clean(v.Code)!), TxSql.P("nth", Clean(v.NameTh)!), Q.N("nen", NpgsqlDbType.Text, Clean(v.NameEn)), Q.N("par", NpgsqlDbType.Uuid, parent?.Id),
        TxSql.P("pst", v.Postable ?? prev?.Postable ?? true), TxSql.P("cls", Clean(v.Class)!), TxSql.P("sub", Clean(v.SubClass)!), Q.N("dbd", NpgsqlDbType.Text, Clean(v.DbdLine)), Q.N("pnd", NpgsqlDbType.Text, Clean(v.Pnd50Box)),
    ];

    public async Task<AccountRow> UpdateAsync(string id, int version, AccountBody v, CancellationToken ct)
    {
        var guid = ParseId(id);
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            if (!await LockAsync(guid, ct)) throw new TeasException("record.not_found");
            var prev = await ByIdAsync(guid, ct) ?? throw new TeasException("record.not_found");   // a NEW statement: used / parent facts are read after the lock wait
            if (version != prev.Version) throw new TeasException("record.version_conflict");
            var parent = await ValidateAsync(prev, v, ct);
            // a header's new code needs nothing more: its sub-accounts hold parent_id
            await VersionedUpdate.UpdateAsync(db, "accounts", "code = @code, name_th = @nth, name_en = @nen, parent_id = @par, postable = @pst, class = @cls, sub_class = @sub, dbd_line = @dbd, pnd50_box = @pnd",
                guid, version, [.. Params(v, parent, prev).Where(p => p.ParameterName != "c")]);
            var row = await ByIdAsync(guid, ct) ?? throw new InvalidOperationException("the account just updated is not visible");
            await audit.RecordAsync("record.account.update", id, prev.Shape, row.Shape, ct);
            await tx.CommitAsync(ct);
            return row.ToRow();
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation) { throw Invalid.Fields(("code", "รหัสบัญชีนี้ใช้แล้ว")); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
    }

    /// <summary>404 -> 409 -> already there (no write, no audit) -> deactivation refusals (claims, live children, balance) -> write.</summary>
    public async Task<AccountRow> SetActiveAsync(string id, int version, bool active, CancellationToken ct)
    {
        var guid = ParseId(id);
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            if (!await LockAsync(guid, ct)) throw new TeasException("record.not_found");
            var prev = await ByIdAsync(guid, ct) ?? throw new TeasException("record.not_found");
            if (version != prev.Version) throw new TeasException("record.version_conflict");
            if (prev.Active == active) return prev.ToRow();
            if (!active) await CanDeactivateAsync(prev, ct);
            await VersionedUpdate.UpdateAsync(db, "accounts", "active = @a", guid, version, TxSql.P("a", active));
            var row = await ByIdAsync(guid, ct) ?? throw new InvalidOperationException("the account just updated is not visible");
            await audit.RecordAsync(active ? "record.account.activate" : "record.account.deactivate", id, prev.Shape, row.Shape, ct);
            await tx.CommitAsync(ct);
            return row.ToRow();
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Crossed(); }
    }

    /// <summary>Each refusal names its way out (§7). Being used alone is never a refusal.</summary>
    async Task CanDeactivateAsync(Acct a, CancellationToken ct)
    {
        TeasException No(string code, string why) => new(code, $"ปิดใช้งานบัญชี {a.Code} {a.NameTh} ไม่ได้: {why}");
        if (await ClaimOfAsync(a, ct) is { } claim) throw No(claim.Code, claim.Text);
        var live = await Q.ManyAsync(db, "SELECT code FROM teas.accounts WHERE company_id = @c AND parent_id = @i AND active ORDER BY code::int", r => r.GetString(0), ct, TxSql.P("c", Company), TxSql.P("i", a.Id));
        if (live.Count > 0) throw No("account.has_children", $"ยังมีบัญชีย่อยที่ใช้งานอยู่ {live.Count} บัญชี (เช่น {live[0]}) ย้ายหรือปิดบัญชีย่อยก่อน");
        var balance = await Q.ScalarAsync<decimal>(db, "SELECT coalesce(sum(debit - credit), 0) FROM teas.journal_lines WHERE company_id = @c AND account_code = @k", ct, TxSql.P("c", Company), TxSql.P("k", a.Code));
        if (balance != 0)
        {   // a controlled account is emptied by its own document / screen; any other by a journal voucher
            var owner = ControlExit.Of(a.Facts, await RolesAsync(a, ct), ManualScope.Jv);
            throw No("account.has_balance", $"ยังมียอดคงเหลือ {Math.Abs(balance).ToString("#,##0.00", CultureInfo.InvariantCulture)} บาท ({(balance > 0 ? "เดบิต" : "เครดิต")}) {(owner is not null ? $"ล้างยอดที่ต้นทาง: {owner}" : "โอนยอดออกด้วยสมุดรายวัน")}");
        }
    }
}

/// <summary>Someone holds the account: <see cref="Code"/> is the error code a deactivation answers (account.mapped / bank_bound / scheduled), <see cref="Text"/> names the holder and the way out.</summary>
public sealed record AccountClaim(string Code, string Text);

/// <summary>
/// SP4.1 4.8: who holds an account (a code change and a deactivation are refused while anyone does). The first claim in <see cref="Order"/> wins; the mock's order is
/// schedule 10 (SP4.6) -> bank account 20 (SP4.2: its own Cash rule is the same binding, so it must come before the rules) -> posting rules 30 -> control role 40.
/// Runs inside the command's transaction.
/// </summary>
public interface IAccountClaim
{
    int Order { get; }
    Task<AccountClaim?> ClaimAsync(TeasDbContext db, Guid company, Guid account, CancellationToken ct);
}

/// <summary>Posting rules that point at the account (mock <c>claimedBy</c>, rules branch): default rules first, then keyed ones. A bank account's own Cash rule (default level, keyed) is the bank binding, not a rule claim: SP4.2's earlier claim reports it.</summary>
public sealed class RuleClaim : IAccountClaim
{
    public int Order => 30;

    public async Task<AccountClaim?> ClaimAsync(TeasDbContext db, Guid company, Guid account, CancellationToken ct)
    {
        var rules = await Q.ManyAsync(db, """
            SELECT role, key FROM teas.posting_rules WHERE company_id = @c AND account_id = @a AND NOT (role = 'Cash' AND key IS NOT NULL AND level = 'default')
            ORDER BY (level <> 'default'), (key IS NOT NULL), role, key
            """,
            r => (Role: r.GetString(0), Key: r.IsDBNull(1) ? null : r.GetString(1)), ct, TxSql.P("c", company), TxSql.P("a", account));
        if (rules.Count == 0) return null;
        var (role, key) = rules[0];
        return new("account.mapped", $"ถูกกำหนดในกฎการลงบัญชี “{role}” ({key ?? "ค่าเริ่มต้น"}){(rules.Count > 1 ? $" และอีก {rules.Count - 1} กฎ" : "")} แก้ที่ ตั้งค่า → การลงบัญชี (ชี้กฎไปบัญชีอื่นก่อน)");
    }
}

/// <summary>The chart's own <c>control_role</c> (mock <c>claimedBy</c>, control-role branch).</summary>
public sealed class ControlRoleClaim : IAccountClaim
{
    public int Order => 40;

    public async Task<AccountClaim?> ClaimAsync(TeasDbContext db, Guid company, Guid account, CancellationToken ct) =>
        await Q.ScalarAsync<string>(db, "SELECT control_role FROM teas.accounts WHERE company_id = @c AND id = @a", ct, TxSql.P("c", company), TxSql.P("a", account)) is { } role
            ? new("account.mapped", $"เป็นบัญชีควบคุมของบทบาท “{role}” แก้ที่ ตั้งค่า → การลงบัญชี")
            : null;
}
