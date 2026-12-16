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
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.ExpenseCategories;

/// <summary>Contract <c>ExpenseCategoryBody</c>. <see cref="RecoverableVat"/> is nullable only so its absence is a field error (the mock's text), not a binding failure; the update body is the same without the code.</summary>
public sealed record ExpenseCategoryBody(string Code, string NameTh, bool? RecoverableVat, string? AccountCode = null, bool? Capex = null, string? AssetClass = null,
    string? DefaultWhtType = null, string? Parent = null, bool? Active = null);

/// <summary>Contract <c>ExpenseCategoryItem</c>. <see cref="AccountCode"/> is the category-level Expense rule's account (one fact); a capex category has none.</summary>
public sealed record ExpenseCategoryItem(string Code, string NameTh, bool RecoverableVat, bool Capex, bool Active, int Version, bool InUse,
    string? AccountCode = null, string? AssetClass = null, string? DefaultWhtType = null, string? Parent = null);

public sealed record ExpenseCategoriesView(IReadOnlyList<ExpenseCategoryItem> Items, IReadOnlyList<string> AssetClasses);

/// <summary>Whether a document line or an item of the company carries the category (SP4.2 / SP4.4 register it). A child category is the ledger's own check. Runs inside the command's transaction.</summary>
public interface ICategoryUsage
{
    Task<bool> InUseAsync(TeasDbContext db, Guid company, string categoryCode, CancellationToken ct);
}

/// <summary>The withholding-tax types of the company (SP4.4 registers them). A category's <c>defaultWhtType</c> must name one; until then none exists, so none is accepted.</summary>
public interface IWhtTypeDirectory
{
    Task<bool> HasAsync(TeasDbContext db, Guid company, string whtType, CancellationToken ct);
}

/// <summary>
/// SP4.1 L4 (routes 13-16): expense categories (mock records/expense-categories.ts verbatim). A category is keyed by its code (documents store it on their lines), so the code never changes.
/// The category's account IS its category-level Expense posting rule (one fact: this service writes the rule; a rule edit shows here); a capex category has no Expense rule, it capitalises to its asset class.
/// An edit applies to the NEXT posting only. Writes run under the company's posting-config lock; the account is read FOR SHARE (4.5).
/// </summary>
public sealed partial class ExpenseCategoryService(TeasDbContext db, TenantScope scope, IAudit audit, IEnumerable<ICategoryUsage> usage, IEnumerable<IWhtTypeDirectory> whtTypes)
{
    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    [GeneratedRegex("^[a-z][a-z0-9-]{0,29}$")] private static partial Regex CodeRule();

    sealed record Cat(string Code, string NameTh, bool RecoverableVat, bool Capex, string? AssetClass, string? DefaultWht, string? Parent, bool Active, int Version, string? AccountCode)
    {
        public object Shape => new { code = Code, nameTh = NameTh, accountCode = AccountCode, recoverableVat = RecoverableVat, capex = Capex, assetClass = AssetClass, defaultWhtType = DefaultWht, parent = Parent, active = Active };
    }

    const string Select = """
        SELECT k.code, k.name_th, k.recoverable_vat, k.capex, k.asset_class, k.default_wht_type, k.parent_code, k.active, k.version,
               (SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id
                WHERE r.company_id = k.company_id AND r.level = 'category' AND r.key = k.code AND r.role = 'Expense' AND NOT k.capex)
        FROM teas.expense_categories k
        """;

    static Cat Read(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        return new(r.GetString(0), r.GetString(1), r.GetBoolean(2), r.GetBoolean(3), S(4), S(5), S(6), r.GetBoolean(7), r.GetInt32(8), S(9));
    }

    async Task<Cat?> ByCodeAsync(string code, CancellationToken ct) =>
        await Q.OneAsync(db, Select + " WHERE k.company_id = @c AND k.code = @k", Read, ct, TxSql.P("c", Company), TxSql.P("k", code));

    async Task<ExpenseCategoryItem> ItemAsync(Cat c, CancellationToken ct) => new(c.Code, c.NameTh, c.RecoverableVat, c.Capex, c.Active, c.Version, await InUseAsync(c.Code, ct),
        c.AccountCode, c.AssetClass, c.DefaultWht, c.Parent);

    async Task<bool> InUseAsync(string code, CancellationToken ct)
    {
        if (await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.expense_categories WHERE company_id = @c AND parent_code = @k)", ct, TxSql.P("c", Company), TxSql.P("k", code))) return true;
        foreach (var u in usage) if (await u.InUseAsync(db, Company, code, ct)) return true;
        return false;
    }

    /// <summary>The asset classes a capex category can capitalise to: the keys of the category-level FixedAsset rules.</summary>
    Task<List<string>> AssetClassesAsync(CancellationToken ct) =>
        Q.ManyAsync(db, "SELECT DISTINCT key FROM teas.posting_rules WHERE company_id = @c AND level = 'category' AND role = 'FixedAsset' AND key IS NOT NULL ORDER BY key", r => r.GetString(0), ct, TxSql.P("c", Company));

    public async Task<ExpenseCategoriesView> ViewAsync(CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var cats = await Q.ManyAsync(db, Select + " WHERE k.company_id = @c ORDER BY k.code", Read, ct, TxSql.P("c", Company));
        var items = new List<ExpenseCategoryItem>();
        foreach (var c in cats) items.Add(await ItemAsync(c, ct));
        return new(items, await AssetClassesAsync(ct));
    }

    // ---------------------------------------------------------------- validation (mock validate)

    sealed record Clean(string NameTh, string? AccountCode, bool RecoverableVat, bool Capex, string? AssetClass, string? Wht, string? Parent, bool? Active, AccountFacts? Account);

    async Task<Clean> ValidateAsync(ExpenseCategoryBody v, string selfCode, CancellationToken ct)
    {
        var errors = new List<(string, string)>();
        var nameTh = PostingConfig.Clean(v.NameTh) ?? ""; var capex = v.Capex == true; var accountCode = PostingConfig.Clean(v.AccountCode);
        var assetClass = PostingConfig.Clean(v.AssetClass); var wht = PostingConfig.Clean(v.DefaultWhtType); var parent = PostingConfig.Clean(v.Parent);
        if (nameTh.Length == 0) errors.Add(("nameTh", "ต้องระบุชื่อหมวด")); else if (nameTh.Length > 60) errors.Add(("nameTh", "ชื่อหมวดยาวเกิน 60 ตัวอักษร"));
        if (v.RecoverableVat is null) errors.Add(("recoverableVat", "ต้องระบุว่าภาษีซื้อขอคืนได้หรือไม่"));
        if (capex) { if (assetClass is null || !(await AssetClassesAsync(ct)).Contains(assetClass)) errors.Add(("assetClass", "ต้องเลือกประเภทสินทรัพย์ที่มีอยู่ในระบบ")); }
        else if (accountCode is null) errors.Add(("accountCode", "ต้องระบุบัญชีค่าใช้จ่าย"));
        if (wht is not null)
        {
            var found = false;
            foreach (var d in whtTypes) found |= await d.HasAsync(db, Company, wht, ct);
            if (!found) errors.Add(("defaultWhtType", "ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้"));
        }
        if (parent is not null && await ByCodeAsync(parent, ct) is null) errors.Add(("parent", "ไม่พบหมวดแม่"));
        if (errors.Count > 0) throw Invalid.Fields(errors);
        AccountFacts? account = null;
        if (!capex)
        {
            account = await PostingConfig.AccountSharedAsync(db, Company, accountCode!, ct);
            if (PostingConfig.RoleProblem(AccountingRole.Expense, accountCode!, account) is { } bad) throw bad;
        }
        var seen = 0;
        for (var p = parent; p is not null; p = (await ByCodeAsync(p, ct))?.Parent)   // walking up from the parent must never meet this category
            if (p == selfCode || ++seen > 50) throw new TeasException("category.cycle", "ตั้งหมวดแม่เป็นตัวเองหรือหมวดลูกของตัวเองไม่ได้ (เป็นวงกลม)");
        return new(nameTh, capex ? null : accountCode, v.RecoverableVat!.Value, capex, capex ? assetClass : null, wht, parent, v.Active, account);
    }

    /// <summary>The category's account and its category-level Expense rule are one fact: write the rule (or drop it for a capex category, which capitalises to its asset class).</summary>
    async Task SyncRuleAsync(string code, Clean c, CancellationToken ct)
    {
        if (c.Account is null)
        {
            await Q.ExecAsync(db, "DELETE FROM teas.posting_rules WHERE company_id = @c AND level = 'category' AND key = @k AND role = 'Expense'", ct, TxSql.P("c", Company), TxSql.P("k", code));
            return;
        }
        if (await Q.ExecAsync(db, "UPDATE teas.posting_rules SET account_id = @a, version = version + 1 WHERE company_id = @c AND level = 'category' AND key = @k AND role = 'Expense'", ct,
                TxSql.P("a", c.Account.Id), TxSql.P("c", Company), TxSql.P("k", code)) == 0)
            await Q.ExecAsync(db, "INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) VALUES (@c, 'category', @k, 'Expense', @a)", ct, TxSql.P("c", Company), TxSql.P("k", code), TxSql.P("a", c.Account.Id));
    }

    // ---------------------------------------------------------------- writes

    public async Task<ExpenseCategoryItem> CreateAsync(ExpenseCategoryBody v, CancellationToken ct)
    {
        var code = PostingConfig.Clean(v.Code) ?? "";
        if (!CodeRule().IsMatch(code)) throw Invalid.Fields(("code", "รหัสหมวดใช้ตัวอักษรอังกฤษพิมพ์เล็ก ตัวเลข และ - ไม่เกิน 30 ตัว ขึ้นต้นด้วยตัวอักษร"));
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            if (await ByCodeAsync(code, ct) is not null) throw Invalid.Fields(("code", "รหัสหมวดนี้มีอยู่แล้ว"));
            var clean = await ValidateAsync(v, code, ct);
            await Q.ExecAsync(db, """
                INSERT INTO teas.expense_categories (company_id, code, name_th, recoverable_vat, capex, asset_class, default_wht_type, parent_code, active)
                VALUES (@c, @k, @n, @r, @x, @ac, @w, @p, @a)
                """, ct, TxSql.P("c", Company), TxSql.P("k", code), TxSql.P("n", clean.NameTh), TxSql.P("r", clean.RecoverableVat), TxSql.P("x", clean.Capex),
                Q.N("ac", NpgsqlDbType.Text, clean.AssetClass), Q.N("w", NpgsqlDbType.Text, clean.Wht), Q.N("p", NpgsqlDbType.Text, clean.Parent), TxSql.P("a", clean.Active ?? true));
            await SyncRuleAsync(code, clean, ct);
            var made = await ByCodeAsync(code, ct) ?? throw new InvalidOperationException("the category just inserted is not visible");
            await audit.RecordAsync("category.create", code, null, made.Shape, ct);
            var item = await ItemAsync(made, ct);
            await tx.CommitAsync(ct);
            return item;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    static TeasException NotFound() => new("category.not_found", "ไม่พบหมวดค่าใช้จ่าย");
    static TeasException Conflict() => new("record.version_conflict", "หมวดค่าใช้จ่ายนี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก");

    public async Task<ExpenseCategoryItem> UpdateAsync(string code, int version, ExpenseCategoryBody v, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            var cur = await ByCodeAsync(code, ct) ?? throw NotFound();
            if (version != cur.Version) throw Conflict();
            var clean = await ValidateAsync(v, code, ct);
            if (await Q.ExecAsync(db, """
                UPDATE teas.expense_categories SET name_th = @n, recoverable_vat = @r, capex = @x, asset_class = @ac, default_wht_type = @w, parent_code = @p, active = @a, version = version + 1
                WHERE company_id = @c AND code = @k AND version = @v
                """, ct, TxSql.P("n", clean.NameTh), TxSql.P("r", clean.RecoverableVat), TxSql.P("x", clean.Capex), Q.N("ac", NpgsqlDbType.Text, clean.AssetClass), Q.N("w", NpgsqlDbType.Text, clean.Wht),
                Q.N("p", NpgsqlDbType.Text, clean.Parent), TxSql.P("a", clean.Active ?? cur.Active), TxSql.P("c", Company), TxSql.P("k", code), TxSql.P("v", version)) != 1)
                throw Conflict();
            await SyncRuleAsync(code, clean, ct);
            var after = await ByCodeAsync(code, ct) ?? throw new InvalidOperationException("the category just updated is not visible");
            await audit.RecordAsync("category.update", code, cur.Shape, after.Shape, ct);
            var item = await ItemAsync(after, ct);
            await tx.CommitAsync(ct);
            return item;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    public async Task DeleteAsync(string code, int version, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            var cur = await ByCodeAsync(code, ct) ?? throw NotFound();
            if (version != cur.Version) throw Conflict();
            if (await InUseAsync(code, ct))
                throw new TeasException("category.in_use", $"ลบหมวด {cur.NameTh} ไม่ได้ เพราะมีเอกสาร สินค้า/บริการ หรือหมวดลูกใช้อยู่ ทางออก: ปิดใช้งานแทนการลบ");
            await Q.ExecAsync(db, "DELETE FROM teas.posting_rules WHERE company_id = @c AND level = 'category' AND key = @k AND role = 'Expense'", ct, TxSql.P("c", Company), TxSql.P("k", code));
            if (await Q.ExecAsync(db, "DELETE FROM teas.expense_categories WHERE company_id = @c AND code = @k AND version = @v", ct, TxSql.P("c", Company), TxSql.P("k", code), TxSql.P("v", version)) != 1) throw Conflict();
            await audit.RecordAsync("category.delete", code, cur.Shape, null, ct);
            await tx.CommitAsync(ct);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }
}
