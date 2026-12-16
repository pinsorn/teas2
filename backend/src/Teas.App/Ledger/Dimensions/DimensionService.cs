using System.Text.Json;
using System.Text.RegularExpressions;
using Npgsql;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.App.Platform.Roles;
using Teas.Domain;

namespace Teas.App.Ledger.Dimensions;

public sealed record DimensionTypeBody(string Key, string NameTh);
public sealed record UpdateDimensionTypeBody(string NameTh, int Version);
public sealed record DimensionValueBody(string Code, string NameTh);
public sealed record UpdateDimensionValueBody(int Version, string? NameTh = null, bool? Active = null);
public sealed record AccountRulesBody(Dictionary<string, string>? Rules, int Version);

public sealed record DimensionValueRow(string Code, string NameTh, bool Active, int Version, bool InUse);
public sealed record DimensionTypeRow(string Key, string NameTh, int Version, bool InUse, IReadOnlyList<DimensionValueRow> Values);
public sealed record DimensionsView(int MaxTypes, IReadOnlyList<DimensionTypeRow> Types);
public sealed record AccountRuleRow(string Code, string NameTh, int Version, IReadOnlyDictionary<string, string> Rules);
public sealed record AccountRulesList(IReadOnlyList<AccountRuleRow> Items);

/// <summary>Whether a document (header, line or a recurring template) carries a tag (SP4.2 registers it; <c>valueCode</c> null = any value of the type). Runs inside the command's transaction.</summary>
public interface IDimensionUsage
{
    Task<bool> InUseAsync(TeasDbContext db, Guid company, string typeKey, string? valueCode, CancellationToken ct);
}

/// <summary>
/// SP4.1 L4 (routes 17-25): dimension types (at most 4), their values, and the per-account rules (mock records/dimensions.ts verbatim). Documents and posted lines carry a tag as <c>{type: value}</c>;
/// nothing here rewrites them. Every write is one transaction under the company's dimensions lock (the 4-type cap and the unique names cannot interleave). A delete locks what it deletes
/// <c>FOR UPDATE</c> and re-reads "in use" in a NEW statement; the kernel's Post holds the tagged values <c>FOR SHARE</c>, so the two serialize and a tag can never outlive its value (L-I25).
/// Lock order is the kernel's: accounts, then values.
/// </summary>
public sealed partial class DimensionService(TeasDbContext db, TenantScope scope, IAudit audit, IEnumerable<IDimensionUsage> usage)
{
    public const int MaxTypes = 4;
    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    [GeneratedRegex("^[a-z][a-z0-9_]{0,19}$")] private static partial Regex KeyRule();
    [GeneratedRegex("^[A-Za-z0-9_-]{1,20}$")] private static partial Regex CodeRule();

    static TeasException Conflict() => new("record.version_conflict", "ข้อมูลมิตินี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก");
    static TeasException InUseError(string what) => new("dimension.in_use", $"ลบ{what}ไม่ได้ เพราะมีเอกสารหรือรายการลงบัญชีใช้อยู่ ทางออก: ปิดใช้งานแทนการลบ");
    static TeasException TypeNotFound() => new("dimension.not_found", "ไม่พบประเภทมิติ");

    Task LockAsync(CancellationToken ct) => Q.ExecAsync(db, "SELECT pg_advisory_xact_lock(hashtextextended(@k, 0))", ct, TxSql.P("k", "dimensions:" + Company));

    /// <summary>A stored line, a document or a template carries the tag.</summary>
    async Task<bool> InUseAsync(string type, string? value, CancellationToken ct)
    {
        if (await Q.ScalarAsync<bool>(db, value is null
                ? "SELECT EXISTS (SELECT 1 FROM teas.journal_lines WHERE company_id = @c AND dimensions ->> @k IS NOT NULL)"
                : "SELECT EXISTS (SELECT 1 FROM teas.journal_lines WHERE company_id = @c AND dimensions ->> @k = @v)", ct,
                TxSql.P("c", Company), TxSql.P("k", type), TxSql.P("v", value ?? ""))) return true;
        foreach (var u in usage) if (await u.InUseAsync(db, Company, type, value, ct)) return true;
        return false;
    }

    // ---------------------------------------------------------------- read

    sealed record TypeRec(string Key, string NameTh, int Version);
    sealed record Acct(string Name, bool Postable, int Version, Dictionary<string, string> Rules);
    sealed record ValueRec(string Type, string Code, string NameTh, bool Active, int Version);

    Task<List<TypeRec>> TypesAsync(CancellationToken ct) =>
        Q.ManyAsync(db, "SELECT key, name_th, version FROM teas.dimension_types WHERE company_id = @c ORDER BY key", r => new TypeRec(r.GetString(0), r.GetString(1), r.GetInt32(2)), ct, TxSql.P("c", Company));

    Task<List<ValueRec>> ValuesAsync(CancellationToken ct) =>
        Q.ManyAsync(db, "SELECT type_key, code, name_th, active, version FROM teas.dimension_values WHERE company_id = @c ORDER BY type_key, code",
            r => new ValueRec(r.GetString(0), r.GetString(1), r.GetString(2), r.GetBoolean(3), r.GetInt32(4)), ct, TxSql.P("c", Company));

    async Task<DimensionTypeRow> TypeRowAsync(TypeRec t, List<ValueRec> values, CancellationToken ct)
    {
        var rows = new List<DimensionValueRow>();
        foreach (var v in values.Where(v => v.Type == t.Key)) rows.Add(new(v.Code, v.NameTh, v.Active, v.Version, await InUseAsync(t.Key, v.Code, ct)));
        return new(t.Key, t.NameTh, t.Version, await InUseAsync(t.Key, null, ct), rows);
    }

    async Task<DimensionTypeRow> TypeByKeyAsync(string key, CancellationToken ct)
    {
        var t = (await TypesAsync(ct)).SingleOrDefault(x => x.Key == key) ?? throw TypeNotFound();
        return await TypeRowAsync(t, await ValuesAsync(ct), ct);
    }

    public async Task<DimensionsView> ViewAsync(CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var values = await ValuesAsync(ct);
        var rows = new List<DimensionTypeRow>();
        foreach (var t in await TypesAsync(ct)) rows.Add(await TypeRowAsync(t, values, ct));
        return new(MaxTypes, rows);
    }

    // ---------------------------------------------------------------- types

    public async Task<DimensionTypeRow> CreateTypeAsync(DimensionTypeBody b, CancellationToken ct)
    {
        string key = PostingConfig.Clean(b.Key) ?? "", nameTh = PostingConfig.Clean(b.NameTh) ?? "";
        var e = new List<(string, string)>();
        if (!KeyRule().IsMatch(key)) e.Add(("key", "รหัสประเภทมิติใช้ตัวอักษรอังกฤษพิมพ์เล็ก ตัวเลข และ _ ไม่เกิน 20 ตัว ขึ้นต้นด้วยตัวอักษร"));
        if (nameTh.Length == 0) e.Add(("nameTh", "ต้องระบุชื่อมิติ")); else if (nameTh.Length > 40) e.Add(("nameTh", "ชื่อมิติยาวเกิน 40 ตัวอักษร"));
        if (e.Count > 0) throw Invalid.Fields(e);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            var mine = await TypesAsync(ct);
            if (mine.Any(t => t.Key == key || t.NameTh == nameTh)) throw new TeasException("dimension.duplicate", "มีมิติรหัสหรือชื่อนี้อยู่แล้ว");
            if (mine.Count >= MaxTypes) throw new TeasException("dimension.max_types", $"มิติมีได้ไม่เกิน {MaxTypes} ประเภท ทางออก: ปิดใช้งานหรือลบประเภทที่ไม่ใช้ก่อน");
            await Q.ExecAsync(db, "INSERT INTO teas.dimension_types (company_id, key, name_th) VALUES (@c, @k, @n)", ct, TxSql.P("c", Company), TxSql.P("k", key), TxSql.P("n", nameTh));
            await audit.RecordAsync("dimension.type.create", key, null, new { key, nameTh }, ct);
            var row = await TypeByKeyAsync(key, ct);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    public async Task<DimensionTypeRow> UpdateTypeAsync(string key, UpdateDimensionTypeBody b, CancellationToken ct)
    {
        Invalid.RequireVersion(b.Version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            var t = (await TypesAsync(ct)).SingleOrDefault(x => x.Key == key) ?? throw TypeNotFound();
            if (b.Version != t.Version) throw Conflict();
            var nameTh = PostingConfig.Clean(b.NameTh) ?? "";
            if (nameTh.Length == 0 || nameTh.Length > 40) throw Invalid.Fields(("nameTh", nameTh.Length == 0 ? "ต้องระบุชื่อมิติ" : "ชื่อมิติยาวเกิน 40 ตัวอักษร"));
            if ((await TypesAsync(ct)).Any(x => x.Key != key && x.NameTh == nameTh)) throw new TeasException("dimension.duplicate", "มีมิติชื่อนี้อยู่แล้ว");
            if (await Q.ExecAsync(db, "UPDATE teas.dimension_types SET name_th = @n, version = version + 1 WHERE company_id = @c AND key = @k AND version = @v", ct,
                    TxSql.P("n", nameTh), TxSql.P("c", Company), TxSql.P("k", key), TxSql.P("v", b.Version)) != 1) throw Conflict();
            await audit.RecordAsync("dimension.type.update", key, new { key, nameTh = t.NameTh }, new { key, nameTh }, ct);
            var row = await TypeByKeyAsync(key, ct);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    public async Task DeleteTypeAsync(string key, int version, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            var t = (await TypesAsync(ct)).SingleOrDefault(x => x.Key == key) ?? throw TypeNotFound();
            if (version != t.Version) throw Conflict();
            // the accounts' rules that name the type go with it, the trail keeps them: accounts first, then the values (the kernel's order)
            var rules = new Dictionary<string, string>();
            foreach (var (code, rule) in await Q.ManyAsync(db, "SELECT code, dimension_rules ->> @k FROM teas.accounts WHERE company_id = @c AND dimension_rules ->> @k IS NOT NULL ORDER BY code FOR UPDATE",
                         r => (r.GetString(0), r.GetString(1)), ct, TxSql.P("k", key), TxSql.P("c", Company))) rules[code] = rule;
            await Q.ExecAsync(db, "SELECT 1 FROM teas.dimension_values WHERE company_id = @c AND type_key = @k ORDER BY code FOR UPDATE", ct, TxSql.P("c", Company), TxSql.P("k", key));
            if (await InUseAsync(key, null, ct)) throw InUseError("ประเภทมิตินี้");   // a NEW statement: a posting that held a value FOR SHARE has committed its tags
            await Q.ExecAsync(db, "UPDATE teas.accounts SET dimension_rules = dimension_rules - @k WHERE company_id = @c AND dimension_rules ->> @k IS NOT NULL", ct, TxSql.P("k", key), TxSql.P("c", Company));
            await Q.ExecAsync(db, "DELETE FROM teas.dimension_values WHERE company_id = @c AND type_key = @k", ct, TxSql.P("c", Company), TxSql.P("k", key));
            if (await Q.ExecAsync(db, "DELETE FROM teas.dimension_types WHERE company_id = @c AND key = @k AND version = @v", ct, TxSql.P("c", Company), TxSql.P("k", key), TxSql.P("v", version)) != 1) throw Conflict();
            await audit.RecordAsync("dimension.type.delete", key, new { key, nameTh = t.NameTh, accountRules = rules }, null, ct);
            await tx.CommitAsync(ct);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    // ---------------------------------------------------------------- values

    public async Task<DimensionValueRow> CreateValueAsync(string typeKey, DimensionValueBody b, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            _ = (await TypesAsync(ct)).SingleOrDefault(x => x.Key == typeKey) ?? throw TypeNotFound();
            string code = PostingConfig.Clean(b.Code) ?? "", nameTh = PostingConfig.Clean(b.NameTh) ?? "";
            var e = new List<(string, string)>();
            if (!CodeRule().IsMatch(code)) e.Add(("code", "รหัสค่ามิติใช้ตัวอักษรอังกฤษ ตัวเลข - และ _ ไม่เกิน 20 ตัว"));
            if (nameTh.Length == 0) e.Add(("nameTh", "ต้องระบุชื่อค่ามิติ")); else if (nameTh.Length > 60) e.Add(("nameTh", "ชื่อค่ามิติยาวเกิน 60 ตัวอักษร"));
            if (e.Count > 0) throw Invalid.Fields(e);
            if ((await ValuesAsync(ct)).Any(x => x.Type == typeKey && x.Code == code)) throw Invalid.Fields(("code", "รหัสนี้มีอยู่แล้วในมิตินี้"));
            await Q.ExecAsync(db, "INSERT INTO teas.dimension_values (company_id, type_key, code, name_th) VALUES (@c, @t, @k, @n)", ct, TxSql.P("c", Company), TxSql.P("t", typeKey), TxSql.P("k", code), TxSql.P("n", nameTh));
            await audit.RecordAsync("dimension.value.create", $"{typeKey}:{code}", null, new { typeKey, code, nameTh, active = true }, ct);
            var row = (await TypeByKeyAsync(typeKey, ct)).Values.Single(v => v.Code == code);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    async Task<ValueRec> ValueAsync(string typeKey, string code, CancellationToken ct)
    {
        _ = (await TypesAsync(ct)).SingleOrDefault(x => x.Key == typeKey) ?? throw TypeNotFound();
        return (await ValuesAsync(ct)).SingleOrDefault(x => x.Type == typeKey && x.Code == code) ?? throw new TeasException("dimension.not_found", "ไม่พบค่ามิติ");
    }

    public async Task<DimensionValueRow> UpdateValueAsync(string typeKey, string code, UpdateDimensionValueBody b, CancellationToken ct)
    {
        Invalid.RequireVersion(b.Version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            var x = await ValueAsync(typeKey, code, ct);
            if (b.Version != x.Version) throw Conflict();
            var nameTh = b.NameTh is null ? x.NameTh : PostingConfig.Clean(b.NameTh) ?? "";
            if (nameTh.Length == 0 || nameTh.Length > 60) throw Invalid.Fields(("nameTh", nameTh.Length == 0 ? "ต้องระบุชื่อค่ามิติ" : "ชื่อค่ามิติยาวเกิน 60 ตัวอักษร"));
            var active = b.Active ?? x.Active;
            if (await Q.ExecAsync(db, "UPDATE teas.dimension_values SET name_th = @n, active = @a, version = version + 1 WHERE company_id = @c AND type_key = @t AND code = @k AND version = @v", ct,
                    TxSql.P("n", nameTh), TxSql.P("a", active), TxSql.P("c", Company), TxSql.P("t", typeKey), TxSql.P("k", code), TxSql.P("v", b.Version)) != 1) throw Conflict();
            await audit.RecordAsync("dimension.value.update", $"{typeKey}:{code}", new { code, nameTh = x.NameTh, active = x.Active }, new { code, nameTh, active }, ct);
            var row = (await TypeByKeyAsync(typeKey, ct)).Values.Single(v => v.Code == code);
            await tx.CommitAsync(ct);
            return row;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    public async Task DeleteValueAsync(string typeKey, string code, int version, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            var x = await ValueAsync(typeKey, code, ct);
            if (version != x.Version) throw Conflict();
            await Q.ExecAsync(db, "SELECT 1 FROM teas.dimension_values WHERE company_id = @c AND type_key = @t AND code = @k FOR UPDATE", ct, TxSql.P("c", Company), TxSql.P("t", typeKey), TxSql.P("k", code));
            if (await InUseAsync(typeKey, code, ct)) throw InUseError("ค่ามิตินี้");   // a NEW statement, after a posting that held the value FOR SHARE has committed
            if (await Q.ExecAsync(db, "DELETE FROM teas.dimension_values WHERE company_id = @c AND type_key = @t AND code = @k AND version = @v", ct,
                    TxSql.P("c", Company), TxSql.P("t", typeKey), TxSql.P("k", code), TxSql.P("v", version)) != 1) throw Conflict();
            await audit.RecordAsync("dimension.value.delete", $"{typeKey}:{code}", new { code, nameTh = x.NameTh, active = x.Active }, null, ct);
            await tx.CommitAsync(ct);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    // ---------------------------------------------------------------- account rules

    static Dictionary<string, string> Parse(string? json) => json is null ? [] : JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];

    public async Task<AccountRulesList> ListRulesAsync(CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        return new(await Q.ManyAsync(db, "SELECT code, name_th, version, dimension_rules::text FROM teas.accounts WHERE company_id = @c AND postable AND active ORDER BY code::int",
            r => new AccountRuleRow(r.GetString(0), r.GetString(1), r.GetInt32(2), Parse(r.IsDBNull(3) ? null : r.GetString(3))), ct, TxSql.P("c", Company)));
    }

    /// <summary>Replaces one account's rules. Only required / forbidden are stored (optional = no rule). The engine judges them at issue and revise, never retroactively.</summary>
    public async Task<AccountRuleRow> SetRulesAsync(string accountCode, AccountRulesBody b, CancellationToken ct)
    {
        Invalid.RequireVersion(b.Version);
        static TeasException Bad(string m) => new("dimension.rule_invalid", m);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await LockAsync(ct);
            // the row, FOR UPDATE, in a statement of its own; its facts in a new one
            await Q.ExecAsync(db, "SELECT 1 FROM teas.accounts WHERE company_id = @c AND code = @k FOR UPDATE", ct, TxSql.P("c", Company), TxSql.P("k", accountCode));
            var a = await Q.OneAsync(db, "SELECT name_th, postable, version, dimension_rules::text FROM teas.accounts WHERE company_id = @c AND code = @k",
                r => new Acct(r.GetString(0), r.GetBoolean(1), r.GetInt32(2), Parse(r.IsDBNull(3) ? null : r.GetString(3))), ct, TxSql.P("c", Company), TxSql.P("k", accountCode));
            if (a is null || !a.Postable) throw Bad($"บัญชี {accountCode} ไม่มีในผังบัญชีหรือเป็นบัญชีหมวด กำหนดกฎมิติไม่ได้");
            if (b.Version != a.Version) throw new TeasException("record.version_conflict", "บัญชีนี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก");
            if (b.Rules is null) throw Bad("ข้อมูลกฎมิติไม่ถูกต้อง");
            var types = (await TypesAsync(ct)).Select(t => t.Key).ToHashSet();
            var next = new Dictionary<string, string>();
            foreach (var (k, r) in b.Rules)
            {
                if (!types.Contains(k)) throw Bad($"ไม่พบประเภทมิติ {k}");
                if (r is not ("required" or "optional" or "forbidden")) throw Bad($"กฎมิติต้องเป็น ต้องระบุ / ไม่บังคับ / ห้ามระบุ (ได้ {r})");
                if (r != "optional") next[k] = r;
            }
            await Q.ExecAsync(db, "UPDATE teas.accounts SET dimension_rules = @r::jsonb, version = version + 1 WHERE company_id = @c AND code = @k", ct,
                TxSql.P("r", JsonSerializer.Serialize(next)), TxSql.P("c", Company), TxSql.P("k", accountCode));
            await audit.RecordAsync("dimension.rules.update", accountCode, a.Rules, next, ct);
            await tx.CommitAsync(ct);
            return new(accountCode, a.Name, a.Version + 1, next);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }
}
