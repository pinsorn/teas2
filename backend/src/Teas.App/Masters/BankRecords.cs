using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Ledger.Accounts;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;

namespace Teas.App.Masters;

/// <summary>FN1: bank / cash accounts. Each is bound to one GL account of the matching sub-class; the binding IS the bank's own Cash posting rule (<see cref="PostingRuleService.BindBankAsync"/>).</summary>
internal sealed record GlFacts(string Sub, bool Ok);
internal sealed record RuleRef(string Role, string? Key);
internal sealed record Poster(string Kind, string Number);

internal sealed partial class BankOps(TeasDbContext db, Guid company, PostingRuleService posting) : KindOps(db, company)
{
    public override string Table => "bank_accounts";
    public override string BaseWhere => "x.company_id = @c";
    public override string[] QColumns => ["a.code", "x.name_th"];
    public override string Order => "a.code COLLATE teas.code_natural, x.id";

    public override string Select => """
        SELECT x.id, x.version, x.active, EXISTS (SELECT 1 FROM teas.journal_lines l WHERE l.company_id = x.company_id AND l.account_code = a.code),
               a.code, x.name_th, x.kind, x.is_default, x.bank_name, x.account_no
        FROM teas.bank_accounts x JOIN teas.accounts a ON a.company_id = x.company_id AND a.id = x.account_id
        """;

    public override Rec Map(NpgsqlDataReader r)
    {
        var row = new Row
        {
            ["id"] = r.GetGuid(0).ToString(), ["version"] = r.GetInt32(1), ["active"] = r.GetBoolean(2), ["inUse"] = r.GetBoolean(3), ["code"] = r.GetString(4), ["name"] = r.GetString(5),
            ["kind"] = r.GetString(6), ["accountName"] = r.GetString(5), ["accountCode"] = r.GetString(4), ["default"] = r.GetBoolean(7),
        };
        row.Opt("bankName", r.IsDBNull(8) ? null : r.GetString(8)).Opt("accountNo", r.IsDBNull(9) ? null : r.GetString(9));
        return new(r.GetGuid(0), r.GetInt32(1), r.GetBoolean(2), row);
    }

    static string Digits(string s) => NonDigit().Replace(s, "");
    [GeneratedRegex(@"\D")] private static partial Regex NonDigit();
    [GeneratedRegex(@"^[\d-]+$")] private static partial Regex AccountNo();

    /// <summary>SP4.1 4.4: every bank write holds the posting-config lock (exclusive) before its first read, so GlUsed / GlClaim / the account-number check read what a committed posting left (a Post holds it shared to commit).</summary>
    public override Task LockAsync(CancellationToken ct) => PostingConfig.LockAsync(Db, Company, ct);

    public override (string Field, string Text) UniqueField => ("accountCode", "บัญชีแยกประเภทนี้ผูกกับบัญชีอื่นแล้ว (หนึ่งบัญชีธนาคารต่อหนึ่งบัญชีแยกประเภท)");

    public override async Task<List<(string, string)>> ValidateAsync(Body v, Rec? prev, CancellationToken ct)
    {
        var e = new List<(string, string)>();
        var kind = v.Str("kind") ?? "";
        if (kind is not ("bank" or "cash")) e.Add(("kind", "ต้องเลือกประเภทบัญชี"));
        if (v.Str("accountName") is null) e.Add(("accountName", "ต้องระบุชื่อบัญชี"));
        if (kind == "bank")
        {
            if (v.Str("bankName") is not { } bank || !MasterLists.Banks.Contains(bank)) e.Add(("bankName", "ต้องเลือกธนาคาร"));
            var no = v.Str("accountNo");
            if (no is null) e.Add(("accountNo", "ต้องระบุเลขที่บัญชี"));
            else if (!AccountNo().IsMatch(no) || Digits(no).Length is < 10 or > 15) e.Add(("accountNo", "เลขที่บัญชีต้องเป็นตัวเลข 10–15 หลัก (ใส่ขีดได้)"));
            else if (await TakenAsync("bank_accounts", "x.id IS DISTINCT FROM @i AND x.account_no IS NOT NULL AND regexp_replace(x.account_no, '\\D', '', 'g') = @d", ct, Q.N("i", NpgsqlDbType.Uuid, prev?.Id), TxSql.P("d", Digits(no))))
                e.Add(("accountNo", "เลขที่บัญชีนี้ใช้แล้ว"));
            // the 5-digit freeze after a statement import belongs to SP4.5 (bank imports do not exist yet)
        }
        var code = v.Str("accountCode");
        var gl = code is null ? null : await Q.OneAsync(Db, "SELECT sub_class, postable AND active AND class = 'current-asset' AND sub_class IN ('cash', 'bank') FROM teas.accounts WHERE company_id = @c AND code = @k",
            r => new GlFacts(r.GetString(0), r.GetBoolean(1)), ct, TxSql.P("c", Company), TxSql.P("k", code));
        var prevCode = prev is null ? null : prev.Row.S("accountCode");
        if (code is null) e.Add(("accountCode", "ต้องเลือกบัญชีแยกประเภท"));
        else if (gl is not { Ok: true }) e.Add(("accountCode", "ต้องเป็นบัญชีสินทรัพย์หมุนเวียนที่ลงรายการได้ (เงินสด/เงินฝากธนาคาร)"));
        else if (kind is "bank" or "cash" && gl.Sub != kind) e.Add(("accountCode", kind == "cash" ? "บัญชีเงินสดต้องใช้บัญชีหมวดเงินสด" : "บัญชีธนาคารต้องใช้บัญชีหมวดเงินฝากธนาคาร"));
        else if (await Q.ScalarAsync<bool>(Db, "SELECT EXISTS (SELECT 1 FROM teas.bank_accounts x JOIN teas.accounts a ON a.company_id = x.company_id AND a.id = x.account_id WHERE x.company_id = @c AND a.code = @k AND x.id IS DISTINCT FROM @i)",
                     ct, TxSql.P("c", Company), TxSql.P("k", code), Q.N("i", NpgsqlDbType.Uuid, prev?.Id)))
            e.Add(("accountCode", "บัญชีแยกประเภทนี้ผูกกับบัญชีอื่นแล้ว (หนึ่งบัญชีธนาคารต่อหนึ่งบัญชีแยกประเภท)"));
        else if (code != prevCode && await GlClaimAsync(Db, Company, code, ct) is { } claim) e.Add(("accountCode", claim));
        else if (prev is not null && code != prevCode && await GlUsedAsync(Db, Company, prevCode!, ct)) e.Add(("accountCode", "แก้ไม่ได้หลังจากมีรายการบัญชีแล้ว"));
        return e;
    }

    /// <summary>Read-only-after-use (M1): any journal line of the company already posts to the account.</summary>
    public static Task<bool> GlUsedAsync(TeasDbContext db, Guid company, string code, CancellationToken ct) =>
        Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.journal_lines WHERE company_id = @c AND account_code = @k)", ct, TxSql.P("c", company), TxSql.P("k", code));

    /// <summary>
    /// M1: who else claims a GL account no bank account is bound to: a posting rule that is not a bank's own Cash rule (the keyless Cash default included), or journal lines already posted to it
    /// for something else. Binding a bank to it would show those postings as the bank's own balance. Returns the reason (Thai, names the way out), null = free.
    /// </summary>
    public static async Task<string?> GlClaimAsync(TeasDbContext db, Guid company, string code, CancellationToken ct)
    {
        var rule = await Q.OneAsync(db, """
            SELECT r.role, r.key FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id
            WHERE r.company_id = @c AND a.code = @k
              AND NOT (r.role = 'Cash' AND r.level = 'default' AND coalesce(r.key IN (SELECT b.id::text FROM teas.bank_accounts b WHERE b.company_id = r.company_id), false))
            ORDER BY (r.level <> 'default'), (r.key IS NOT NULL), r.role, r.key LIMIT 1
            """, r => new RuleRef(r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1)), ct, TxSql.P("c", company), TxSql.P("k", code));
        if (rule is not null) return $"บัญชีแยกประเภทนี้ถูกใช้โดยกฎการลงบัญชี “{rule.Role}”{(rule.Key is null ? " (ค่าเริ่มต้น)" : $" ({rule.Key})")} แล้ว";
        var poster = await Q.OneAsync(db, """
            SELECT e.source_kind, coalesce(d.number, e.source_id::text) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
            LEFT JOIN teas.documents d ON d.company_id = e.company_id AND d.id = e.source_id AND e.source_kind = 'document'
            WHERE l.company_id = @c AND l.account_code = @k ORDER BY e.posted_at, e.id LIMIT 1
            """, r => new Poster(r.GetString(0), r.GetString(1)), ct, TxSql.P("c", company), TxSql.P("k", code));
        if (poster is null) return null;
        return poster.Kind == "bank_journal" ? "มีรายการบัญชีจากการกระทบยอดธนาคารลงที่บัญชีแยกประเภทนี้แล้ว ผูกกับบัญชีธนาคารไม่ได้"
            : $"มีรายการบัญชีลงที่บัญชีแยกประเภทนี้แล้ว (เอกสาร {poster.Number}) ผูกกับบัญชีธนาคารไม่ได้";
    }

    Task<Guid> AccountIdAsync(string code, CancellationToken ct) =>
        Q.ScalarAsync<Guid>(Db, "SELECT id FROM teas.accounts WHERE company_id = @c AND code = @k", ct, TxSql.P("c", Company), TxSql.P("k", code));

    NpgsqlParameter[] Params(Body v, Guid account)
    {
        var bank = v.Str("kind") == "bank";
        return [TxSql.P("kind", v.Str("kind")!), TxSql.P("nth", v.Str("accountName")!), TxSql.P("acc", account), Q.N("bn", NpgsqlDbType.Text, bank ? v.Str("bankName") : null), Q.N("no", NpgsqlDbType.Text, bank ? v.Str("accountNo") : null)];
    }

    public override async Task<Guid> InsertAsync(Body v, CancellationToken ct)
    {
        var id = await Q.ScalarAsync<Guid>(Db, """
            INSERT INTO teas.bank_accounts (company_id, kind, name_th, account_id, bank_name, account_no) VALUES (@c, @kind, @nth, @acc, @bn, @no) RETURNING id
            """, ct, [TxSql.P("c", Company), .. Params(v, await AccountIdAsync(v.Str("accountCode")!, ct))]);
        await posting.BindBankAsync(id, v.Str("accountCode")!, ct);   // the Cash role posts to this account for this bank (SP4.1 RoleProblem: posting.* when the account cannot stand behind Cash)
        return id;
    }

    public override async Task UpdateAsync(Rec prev, int version, Body v, CancellationToken ct)
    {
        var code = v.Str("accountCode")!;
        await VersionedUpdate.UpdateAsync(Db, "bank_accounts", "kind = @kind, name_th = @nth, account_id = @acc, bank_name = @bn, account_no = @no", prev.Id, version, Params(v, await AccountIdAsync(code, ct)));
        await posting.BindBankAsync(prev.Id, code, ct);   // every update re-asserts the keyed Cash rule (the mock's update does), not only a changed account
    }

    public override Task CanDeactivateAsync(Rec r, CancellationToken ct) =>
        r.Row.B("default") ? throw new TeasException("record.in_use", "เป็นบัญชีตั้งต้นของเอกสารรับ/จ่ายเงินของบริษัท ปิดใช้งานไม่ได้") : Task.CompletedTask;
}

/// <summary>SP4.1 4.8 (order 20, before the posting rules): a bank / cash account holds its GL account.</summary>
public sealed class BankClaim : IAccountClaim
{
    public int Order => 20;

    public async Task<AccountClaim?> ClaimAsync(TeasDbContext db, Guid company, Guid account, CancellationToken ct) =>
        await Q.ScalarAsync<string>(db, "SELECT name_th FROM teas.bank_accounts WHERE company_id = @c AND account_id = @a", ct, TxSql.P("c", company), TxSql.P("a", account)) is { } name
            ? new("account.bank_bound", $"ผูกกับบัญชีธนาคาร/เงินสด “{name}” แก้ที่ การเงิน → บัญชีธนาคารและเงินสด (ผูกบัญชีแยกประเภทอื่นให้บัญชีนั้นก่อน)")
            : null;
}

/// <summary>SP4.1 4.4: the keys of item-level and bank-keyed posting rules are real items / bank accounts (ids are uuids; anything else is simply not found).</summary>
public sealed class MasterKeyDirectory : IPostingKeyDirectory
{
    public Task<bool> HasItemAsync(TeasDbContext db, Guid company, string itemId, CancellationToken ct) => Has(db, company, "items", itemId, ct);

    public Task<bool> HasBankAccountAsync(TeasDbContext db, Guid company, string bankAccountId, CancellationToken ct) => Has(db, company, "bank_accounts", bankAccountId, ct);

    static async Task<bool> Has(TeasDbContext db, Guid company, string table, string id, CancellationToken ct) =>
        Guid.TryParse(id, out var g) && await Q.ScalarAsync<bool>(db, $"SELECT EXISTS (SELECT 1 FROM teas.{table} WHERE company_id = @c AND id = @i)", ct, TxSql.P("c", company), TxSql.P("i", g));
}

/// <summary>Route 9: the GL accounts a bank / cash account may be bound to; <c>taken</c> = bound, or claimed by a rule / posting.</summary>
public sealed class BankGlService(TeasDbContext db, TenantScope scope)
{
    public async Task<IReadOnlyList<Row>> ListAsync(CancellationToken ct)
    {
        var company = scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var accounts = await Q.ManyAsync(db, """
            SELECT a.code, a.name_th, a.sub_class, EXISTS (SELECT 1 FROM teas.bank_accounts b WHERE b.company_id = a.company_id AND b.account_id = a.id)
            FROM teas.accounts a WHERE a.company_id = @c AND a.postable AND a.active AND a.class = 'current-asset' AND a.sub_class IN ('cash', 'bank') ORDER BY a.code
            """, r => (Code: r.GetString(0), Name: r.GetString(1), Sub: r.GetString(2), Bound: r.GetBoolean(3)), ct, TxSql.P("c", company));
        var rows = new List<Row>();
        foreach (var a in accounts)
            rows.Add(new Row { ["code"] = a.Code, ["nameTh"] = a.Name, ["subClass"] = a.Sub, ["taken"] = a.Bound || await BankOps.GlClaimAsync(db, company, a.Code, ct) is not null });
        return rows;
    }
}
