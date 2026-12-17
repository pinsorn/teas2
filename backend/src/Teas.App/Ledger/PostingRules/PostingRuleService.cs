using Npgsql;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.App.Platform.Roles;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.PostingRules;

/// <summary>Contract <c>PostingRuleBody</c>. level / role are plain strings on the wire (checked here with the mock's field texts) so a wrong value is a field error, not a binding failure.</summary>
public sealed record PostingRuleBody(string Level, string Role, string AccountCode, string? Key = null);

/// <summary>Contract <c>PostingRuleRow</c>: <see cref="Id"/> = <c>level|key|role</c> (opaque to the frontend); <see cref="Required"/> = the keyless default of a role (never deleted).</summary>
public sealed record PostingRuleRow(string Id, string Level, string Role, string AccountCode, string AccountName, int Version, bool Required, string? Key = null);

public sealed record RoleAccepts(string Role, string Accepts, IReadOnlyList<string> AccountCodes);
public sealed record RuleAccount(string Code, string NameTh);

/// <summary>Contract <c>PostingRulesView</c>: the rules, plus what the form needs: every role with the accounts the very check a save runs accepts.</summary>
public sealed record PostingRulesView(IReadOnlyList<PostingRuleRow> Items, IReadOnlyList<RoleAccepts> Roles, IReadOnlyList<RuleAccount> Accounts);

/// <summary>
/// Whether an item / a bank account of the company exists, for the keys of a rule (SP4.1 4.8). SP4.2 registers it (items, bank accounts); until then those keys are
/// <c>posting.key_invalid</c>. Runs inside the command's transaction.
/// </summary>
public interface IPostingKeyDirectory
{
    Task<bool> HasItemAsync(TeasDbContext db, Guid company, string itemId, CancellationToken ct);
    Task<bool> HasBankAccountAsync(TeasDbContext db, Guid company, string bankAccountId, CancellationToken ct);
}

/// <summary>What the rule and category writes share: the per-company lock, the shared account read, the role check of the mock's <c>roleProblem</c>, and the permanence of a control account.</summary>
internal static class PostingConfig
{
    /// <summary>Every posting rule / category write of a company runs under this one lock (a rule and its category are one fact; the unique key and the duplicate answer cannot interleave).</summary>
    public static Task LockAsync(TeasDbContext db, Guid company, CancellationToken ct) =>
        Q.ExecAsync(db, "SELECT pg_advisory_xact_lock(hashtextextended(@k, 0))", ct, TxSql.P("k", Key(company)));

    /// <summary>The same key taken SHARED: every <c>Post</c> holds it (to commit) in a statement of its own before it resolves, so a rule / category write (exclusive) waits for in-flight postings and reads "posted" after them.</summary>
    public static Task LockSharedAsync(TeasDbContext db, Guid company, CancellationToken ct) =>
        Q.ExecAsync(db, "SELECT pg_advisory_xact_lock_shared(hashtextextended(@k, 0))", ct, TxSql.P("k", Key(company)));

    static string Key(Guid company) => "posting-config:" + company;

    /// <summary>
    /// The account a rule names, read <c>FOR SHARE</c> (held to commit) in a statement of its own: an account write (code / class / postable freeze, deactivation) locks the row FOR UPDATE, so it
    /// cannot slip in between this validation and the insert. Facts are then read in a NEW statement (READ COMMITTED: a locking statement that waited returns its pre-wait snapshot).
    /// </summary>
    public static async Task<AccountFacts?> AccountSharedAsync(TeasDbContext db, Guid company, string code, CancellationToken ct)
    {
        var id = await Q.ScalarAsync<Guid?>(db, "SELECT id FROM teas.accounts WHERE company_id = @c AND code = @k FOR SHARE", ct, TxSql.P("c", company), TxSql.P("k", code));
        return id is null ? null : await Q.OneAsync(db,
            "SELECT id, code, name_th, class, sub_class, control_role, postable, active FROM teas.accounts WHERE company_id = @c AND id = @i",
            r => new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7)), ct,
            TxSql.P("c", company), TxSql.P("i", id.Value));
    }

    /// <summary>Why <paramref name="code"/> cannot stand behind <paramref name="role"/> (mock <c>roleProblem</c>, texts verbatim); null = it can.</summary>
    public static TeasException? RoleProblem(AccountingRole role, string code, AccountFacts? a)
    {
        if (a is null || !a.Postable || !a.Active)
            return new("posting.account_invalid", $"บัญชี {code} {(a is null ? "ไม่มีในผังบัญชี" : !a.Postable ? "เป็นบัญชีหมวด ลงรายการไม่ได้" : "ปิดใช้งานแล้ว")}");
        if (!RoleFit.Fits(role, a))
            return new("posting.class_mismatch", $"บทบาท {role} ต้องใช้บัญชีหมวด{RoleFit.Th(role)} แต่ {code} {a.Name} เป็นบัญชีหมวดอื่น");
        // ST2b M1: the chart marks the control account of a role (AR 1130, ...): it may stand behind THAT role only
        if (a.ControlRole is { } cr && cr != role.ToString())
            return new("posting.control_account", $"บัญชี {code} {a.Name} เป็นบัญชีคุมของบทบาท {cr} ใช้กับบทบาท {role} ไม่ได้");
        return null;
    }

    /// <summary>True when any posted line of the company stands on the account (L-F15: "any line EVER", not a balance).</summary>
    public static Task<bool> PostedAsync(TeasDbContext db, Guid company, string code, CancellationToken ct) =>
        Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.journal_lines WHERE company_id = @c AND account_code = @k)", ct, TxSql.P("c", company), TxSql.P("k", code));

    public static TeasException InUse(AccountingRole role, string code) => new("posting.control_in_use",
        $"เปลี่ยนหรือลบกฎของบทบาท {role} ไม่ได้ เพราะบัญชี {code} มีรายการลงบัญชีแล้ว (ทะเบียนลูกหนี้ เจ้าหนี้ และแบบภาษีอ่านยอดจากบัญชีของบทบาทนี้) การผูกบทบาทกับบัญชีถาวรเมื่อมีรายการลงบัญชีแล้ว ทางออก: เปลี่ยนชื่อบัญชีหรือแก้การจับคู่รายการตามกฎหมายได้ที่ผังบัญชี");

    public static TeasException Crossed() => new("record.version_conflict", "another command holds the same rows the other way round; retry");

    public static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

/// <summary>
/// SP4.1 L4 (spec 4.4, routes 8-11): posting rules. The rules are the mock's (frontend/src/mocks/records/posting-rules.ts) verbatim, text included. Every write is one transaction under the
/// company's posting-config lock; the account a rule names is read FOR SHARE (4.5 Concurrency), so an account write and a rule save serialize both ways. Nothing here re-reads a stored line:
/// a change applies to the NEXT posting only (L-I29).
/// </summary>
public sealed class PostingRuleService(TeasDbContext db, TenantScope scope, IAudit audit, IEnumerable<IPostingKeyDirectory> directories)
{
    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    static readonly string[] Levels = ["item", "category", "partyGroup", "docType", "default"];
    static readonly string[] WhtForms = ["PND1", "PND2", "PND3", "PND53", "PND54"];
    static readonly string[] PartyGroups = ["general", "major", "government", "foreign"];

    sealed record Rule(Guid Id, string Level, string? Key, AccountingRole Role, string AccountCode, string AccountName, int Version)
    {
        public string RuleId => $"{Level}|{Key}|{Role}";
        public PostingRuleRow ToRow() => new(RuleId, Level, Role.ToString(), AccountCode, AccountName, Version, Level == "default" && Key is null, Key);
        public object Shape => new { role = Role.ToString(), level = Level, key = Key, accountCode = AccountCode };
        public string Target => $"{Role}:{Level}:{Key}";
    }

    const string Select = """
        SELECT r.id, r.level, r.key, r.role, a.code, a.name_th, r.version
        FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id
        """;

    static Rule Read(NpgsqlDataReader r) => new(r.GetGuid(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2), Enum.Parse<AccountingRole>(r.GetString(3)), r.GetString(4), r.GetString(5), r.GetInt32(6));

    Task<Rule?> ByIdAsync(Guid id, CancellationToken ct) =>
        Q.OneAsync(db, Select + " WHERE r.company_id = @c AND r.id = @i", Read, ct, TxSql.P("c", Company), TxSql.P("i", id));

    /// <summary>The id of the posting rule / category rule route: <c>level|key|role</c>.</summary>
    async Task<Rule> FindAsync(string id, CancellationToken ct)
    {
        var parts = id.Split('|');
        var found = parts.Length == 3 && Enum.TryParse<AccountingRole>(parts[2], out _)
            ? await Q.OneAsync(db, Select + " WHERE r.company_id = @c AND r.level = @l AND r.key IS NOT DISTINCT FROM @k AND r.role = @r", Read, ct,
                TxSql.P("c", Company), TxSql.P("l", parts[0]), Q.N("k", NpgsqlTypes.NpgsqlDbType.Text, parts[1].Length == 0 ? null : parts[1]), TxSql.P("r", parts[2]))
            : null;
        return found ?? throw new TeasException("posting.rule_not_found", "ไม่พบกฎการลงบัญชี");
    }

    // ---------------------------------------------------------------- read

    public async Task<PostingRulesView> ViewAsync(CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var rules = (await Q.ManyAsync(db, Select + " WHERE r.company_id = @c", Read, ct, TxSql.P("c", Company)))
            .OrderBy(r => Array.IndexOf(Levels, r.Level)).ThenBy(r => r.Key ?? "", StringComparer.InvariantCulture).ThenBy(r => r.Role.ToString(), StringComparer.InvariantCulture).ToList();
        var accounts = await Q.ManyAsync(db, """
            SELECT id, code, name_th, class, sub_class, control_role, postable, active FROM teas.accounts WHERE company_id = @c AND postable AND active ORDER BY code::int
            """, r => new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7)), ct, TxSql.P("c", Company));
        return new([.. rules.Select(r => r.ToRow())],
            [.. Enum.GetValues<AccountingRole>().Select(role => new RoleAccepts(role.ToString(), RoleFit.Th(role), [.. accounts.Where(a => PostingConfig.RoleProblem(role, a.Code, a) is null).Select(a => a.Code)]))],
            [.. accounts.Select(a => new RuleAccount(a.Code, a.Name))]);
    }

    // ---------------------------------------------------------------- key check

    /// <summary>The key a level takes (mock <c>keyProblem</c>): a default rule may be keyless; its keyed forms are the WHT form, a bank account or the loss side of a disposal.</summary>
    async Task<string?> KeyProblemAsync(string level, string? key, CancellationToken ct)
    {
        if (level == "default")
            return key is null || WhtForms.Contains(key) || key == "loss" || await AnyAsync(d => d.HasBankAccountAsync(db, Company, key, ct)) ? null : "กุญแจของค่าเริ่มต้นต้องเป็นแบบ ภ.ง.ด. บัญชีธนาคาร หรือ loss";
        if (key is null) return "ต้องระบุกุญแจของกฎ";
        var ok = level switch
        {
            "item" => await AnyAsync(d => d.HasItemAsync(db, Company, key, ct)),
            "category" => await Q.ScalarAsync<bool>(db, """
                SELECT EXISTS (SELECT 1 FROM teas.expense_categories WHERE company_id = @c AND code = @k)
                    OR EXISTS (SELECT 1 FROM teas.posting_rules WHERE company_id = @c AND level = 'category' AND key = @k)
                """, ct, TxSql.P("c", Company), TxSql.P("k", key)),   // an asset class is a category-level key
            "partyGroup" => PartyGroups.Contains(key),
            _ => Enum.GetNames<Teas.Domain.Ledger.DocType>().Contains(key),
        };
        return ok ? null : $"ไม่พบ {key} ในระดับนี้ของบริษัท";
    }

    async Task<bool> AnyAsync(Func<IPostingKeyDirectory, Task<bool>> ask)
    {
        foreach (var d in directories) if (await ask(d)) return true;
        return false;
    }

    // ---------------------------------------------------------------- writes

    public async Task<PostingRuleRow> CreateAsync(PostingRuleBody b, CancellationToken ct)
    {
        var errors = new List<(string, string)>();
        var level = PostingConfig.Clean(b.Level); var key = PostingConfig.Clean(b.Key);
        if (level is null || !Levels.Contains(level)) errors.Add(("level", "ระดับของกฎไม่ถูกต้อง"));
        if (!Enum.TryParse<AccountingRole>(b.Role, out var role) || !Enum.GetNames<AccountingRole>().Contains(b.Role)) errors.Add(("role", "บทบาทบัญชีไม่ถูกต้อง"));
        if (errors.Count > 0) throw Invalid.Fields(errors);
        var code = b.AccountCode ?? "";
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            if (await KeyProblemAsync(level!, key, ct) is { } kp) throw new TeasException("posting.key_invalid", kp);
            var account = await PostingConfig.AccountSharedAsync(db, Company, code, ct);
            if (PostingConfig.RoleProblem(role, code, account) is { } bad) throw bad;
            if (ControlRoles.Control.Contains(role) && level != "default") throw new TeasException("posting.control_level", $"บทบาท {role} เป็นบัญชีคุม ตั้งได้เฉพาะค่าเริ่มต้นของบริษัท");
            if (ControlRoles.Control.Contains(role))
            {   // a new keyed default re-routes its key: refused while the account it takes over (the keyless one) or the new one holds postings
                var keyless = await Q.ScalarAsync<string>(db, """
                    SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id
                    WHERE r.company_id = @c AND r.level = 'default' AND r.key IS NULL AND r.role = @r
                    """, ct, TxSql.P("c", Company), TxSql.P("r", role.ToString()));
                foreach (var c in new[] { keyless, code })
                    if (c is not null && await PostingConfig.PostedAsync(db, Company, c, ct)) throw PostingConfig.InUse(role, c);
            }
            if (await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.posting_rules WHERE company_id = @c AND level = @l AND key IS NOT DISTINCT FROM @k AND role = @r)", ct,
                    TxSql.P("c", Company), TxSql.P("l", level!), Q.N("k", NpgsqlTypes.NpgsqlDbType.Text, key), TxSql.P("r", role.ToString())))
                throw new TeasException("posting.duplicate", "มีกฎของระดับ กุญแจ และบทบาทนี้อยู่แล้ว แก้บัญชีของกฎเดิมแทน");
            var id = await Q.ScalarAsync<Guid>(db, "INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) VALUES (@c, @l, @k, @r, @a) RETURNING id", ct,
                TxSql.P("c", Company), TxSql.P("l", level!), Q.N("k", NpgsqlTypes.NpgsqlDbType.Text, key), TxSql.P("r", role.ToString()), TxSql.P("a", account!.Id));
            var rule = await ByIdAsync(id, ct) ?? throw new InvalidOperationException("the rule just inserted is not visible");
            await audit.RecordAsync("posting.rule.create", rule.Target, null, rule.Shape, ct);
            await tx.CommitAsync(ct);
            return rule.ToRow();
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    /// <summary>
    /// SP4.2 D2: a bank / cash account's own Cash rule (default level, keyed by the bank account id). Not a route, no audit row of its own (the record command writes one),
    /// no transaction (runs inside the caller's). It must pass <c>RoleProblem(Cash)</c> but is NOT the keyed-default re-route of <see cref="CreateAsync"/>: no control-in-use check (a second bank
    /// may be bound after the keyless Cash account holds postings).
    /// </summary>
    public async Task BindBankAsync(Guid bankAccountId, string accountCode, CancellationToken ct)
    {
        await PostingConfig.LockAsync(db, Company, ct);   // re-entrant: the bank write already holds it (an advisory transaction lock stacks within one transaction)
        var account = await PostingConfig.AccountSharedAsync(db, Company, accountCode, ct);
        if (PostingConfig.RoleProblem(AccountingRole.Cash, accountCode, account) is { } bad) throw bad;
        await Q.ExecAsync(db, """
            INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) VALUES (@c, 'default', @k, 'Cash', @a)
            ON CONFLICT (company_id, level, key, role) DO UPDATE SET account_id = EXCLUDED.account_id, version = teas.posting_rules.version + 1
            WHERE teas.posting_rules.account_id <> EXCLUDED.account_id
            """, ct, TxSql.P("c", Company), TxSql.P("k", bankAccountId.ToString()), TxSql.P("a", account!.Id));
    }

    /// <summary>A bank account's own Cash rule is changed on the bank account (its write re-binds it), never through routes 10 / 11.</summary>
    async Task RefuseBankRuleAsync(Rule rule, CancellationToken ct)
    {
        if (rule is { Level: "default", Role: AccountingRole.Cash } && Guid.TryParse(rule.Key, out var bank)
            && await Q.ScalarAsync<string>(db, "SELECT name_th FROM teas.bank_accounts WHERE company_id = @c AND id = @i", ct, TxSql.P("c", Company), TxSql.P("i", bank)) is { } name)
            throw new TeasException("posting.control_in_use", $"กฎบัญชีนี้เป็นของบัญชีธนาคาร {name} — แก้ที่หน้าบัญชีธนาคาร");
    }

    public async Task<PostingRuleRow> UpdateAsync(string id, int version, string? accountCode, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            var rule = await FindAsync(id, ct);
            if (version != rule.Version) throw new TeasException("record.version_conflict", "กฎนี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก");
            await RefuseBankRuleAsync(rule, ct);
            var code = accountCode ?? "";
            var account = await PostingConfig.AccountSharedAsync(db, Company, code, ct);
            if (PostingConfig.RoleProblem(rule.Role, code, account) is { } bad) throw bad;
            if (code == rule.AccountCode) return rule.ToRow();
            if (ControlRoles.Control.Contains(rule.Role))
                foreach (var c in new[] { rule.AccountCode, code })   // the old account holds this role's postings, the new one would take in other roles'
                    if (await PostingConfig.PostedAsync(db, Company, c, ct)) throw PostingConfig.InUse(rule.Role, c);
            await VersionedUpdate.UpdateAsync(db, "posting_rules", "account_id = @a", rule.Id, version, TxSql.P("a", account!.Id));
            var after = await ByIdAsync(rule.Id, ct) ?? throw new InvalidOperationException("the rule just updated is not visible");
            await audit.RecordAsync("posting.rule.update", after.Target, rule.Shape, after.Shape, ct);
            await tx.CommitAsync(ct);
            return after.ToRow();
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }

    public async Task DeleteAsync(string id, int version, CancellationToken ct)
    {
        Invalid.RequireVersion(version);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await PostingConfig.LockAsync(db, Company, ct);
            var rule = await FindAsync(id, ct);
            if (version != rule.Version) throw new TeasException("record.version_conflict", "กฎนี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก");
            await RefuseBankRuleAsync(rule, ct);
            if (rule.Level == "default" && rule.Key is null)
                throw new TeasException("posting.default_required", $"ลบกฎค่าเริ่มต้นของบทบาท {rule.Role} ไม่ได้ ทุกบทบาทต้องมีบัญชีค่าเริ่มต้นของบริษัท ทางออก: แก้บัญชีแทนการลบ");
            if (ControlRoles.Control.Contains(rule.Role) && await PostingConfig.PostedAsync(db, Company, rule.AccountCode, ct)) throw PostingConfig.InUse(rule.Role, rule.AccountCode);   // a keyed default: its postings would fall through to the keyless account
            if (rule is { Level: "category", Role: AccountingRole.Expense } && await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.expense_categories WHERE company_id = @c AND code = @k)", ct, TxSql.P("c", Company), TxSql.P("k", rule.Key!)))
                throw new TeasException("posting.category_rule", $"ลบกฎบัญชีของหมวด {rule.Key} ไม่ได้ ทางออก: แก้บัญชีของหมวดแทนการลบ");
            if (await Q.ExecAsync(db, "DELETE FROM teas.posting_rules WHERE company_id = @c AND id = @i AND version = @v", ct, TxSql.P("c", Company), TxSql.P("i", rule.Id), TxSql.P("v", version)) != 1)
                throw new TeasException("record.version_conflict");
            await audit.RecordAsync("posting.rule.delete", rule.Target, rule.Shape, null, ct);
            await tx.CommitAsync(ct);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PostingConfig.Crossed(); }
    }
}
