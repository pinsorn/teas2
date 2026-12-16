using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger;

/// <summary>The account a role resolved to, and the rule that decided it (stored on the line as role / rule / rule_level / rule_key).</summary>
public sealed record Resolved(Guid AccountId, string Code, string Name, string Rule, PostingLevel Level, string? Key);

/// <summary>
/// SP4.1 4.4: first match wins over item (key = item id), category (expense category, then asset class), party group, document type, then company default with the keys
/// tried in order WHT form, bank account, disposal outcome, then keyless (mock <c>resolveRole</c>). Runs on the command's transaction. Only <see cref="LedgerKernel"/> calls it
/// (architecture test): a stored line is never re-resolved from today's rules (L-F10).
/// </summary>
public sealed class PostingResolver(TeasDbContext db)
{
    sealed record RuleRow(string Level, string? Key, Guid AccountId, string Code, string Name, bool Postable);

    public async Task<Resolved> ResolveAsync(Guid company, AccountingRole role, ResolveContext ctx, CancellationToken ct)
    {
        var rows = new List<RuleRow>();
        await using (var cmd = TxSql.Cmd(db, """
            SELECT r.level, r.key, a.id, a.code, a.name_th, a.postable
            FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id
            WHERE r.company_id = @c AND r.role = @r
            """, TxSql.P("c", company), TxSql.P("r", role.ToString())))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) rows.Add(new RuleRow(r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1), r.GetGuid(2), r.GetString(3), r.GetString(4), r.GetBoolean(5)));

        var tiers = new (PostingLevel Level, string?[] Keys)[]
        {
            (PostingLevel.Item, [ctx.ItemId]),
            (PostingLevel.Category, [ctx.ExpenseCategory, ctx.AssetClass]),
            (PostingLevel.PartyGroup, [ctx.PartyGroup]),
            (PostingLevel.DocType, [ctx.DocType?.ToString()]),
            (PostingLevel.Default, [ctx.WhtForm?.ToString(), ctx.BankAccountId, ctx.Outcome?.ToString().ToLowerInvariant(), null]),
        };
        foreach (var (level, keys) in tiers)
        {
            var tried = keys.Where(k => k is not null).ToList();   // a missing key is skipped; only the default tier ends on its keyless rule
            if (level == PostingLevel.Default) tried.Add(null);
            foreach (var key in tried)
            {
                var hit = rows.Find(x => x.Level == level.Db() && x.Key == key);
                if (hit is null) continue;
                if (!hit.Postable)
                    throw new TeasException("posting.invalid_rule", $"กฎบัญชี {JournalMath.LevelLabel(level, hit.Key)}: {role} → {hit.Code} ชี้ไปยังบัญชีที่ไม่มีหรือลงบัญชีไม่ได้");
                return new Resolved(hit.AccountId, hit.Code, hit.Name, JournalMath.RuleText(level, hit.Key, role, hit.Code), level, hit.Key);
            }
        }
        throw new TeasException("posting.unresolved", $"ไม่พบบัญชีสำหรับบทบาท {role} (บริษัท {company}, เอกสาร {ctx.DocType})");
    }
}
