using System.Text.Json;

namespace Teas.Domain.Ledger;

/// <summary>One journal line as the kernel holds it, before it is written and after it is read back: amounts in satang, the account and the party already snapshotted.</summary>
public sealed record LedgerLine(Guid AccountId, string Code, string Name, long Debit, long Credit, string? Role, string Rule, string? RuleLevel, string? RuleKey,
    Guid? PartyId, string? PartyName, Guid? OpenItemId, IReadOnlyDictionary<string, string>? Dimensions, string? SourceLineId, string? Description);

/// <summary>Money meets satang at exactly one place. A text with a third decimal is refused before any SQL (L-F5): <c>numeric(18,2)</c> would silently round it.</summary>
public static class Satang
{
    public static long Of(Money m) => checked((long)(m.Value * 100m));
    public static Money ToMoney(long satang) => Money.Of(satang / 100m);
    public static long Parse(string money) =>
        Money.TryParse(money, out var m) ? Of(m) : throw new TeasException("record.invalid", $"'{money}' is not an amount with exactly two decimals");
}

/// <summary>Spec 4.2 steps 3 and 5 and the reversal mirror (4.3), pure: merge, mirror, balance, and the Thai rule text.</summary>
public static class JournalMath
{
    public const string MirrorSuffix = " (กลับรายการ)";

    static readonly Dictionary<PostingLevel, string> LevelTh = new()
    {
        [PostingLevel.Item] = "สินค้า/บริการ", [PostingLevel.Category] = "หมวด", [PostingLevel.PartyGroup] = "กลุ่มคู่ค้า",
        [PostingLevel.DocType] = "ประเภทเอกสาร", [PostingLevel.Default] = "ค่าเริ่มต้นบริษัท",
    };

    public static string LevelLabel(PostingLevel level, string? key) => key is null ? LevelTh[level] : $"{LevelTh[level]} {key}";

    /// <summary>"&lt;level Thai&gt;[ &lt;key&gt;]: &lt;Role&gt; → &lt;code&gt;" — the text a line stores in <c>rule</c>; nothing ever parses it (the columns carry level and key).</summary>
    public static string RuleText(PostingLevel level, string? key, AccountingRole role, string code) => $"{LevelLabel(level, key)}: {role} → {code}";

    /// <summary>The dimensions as the canonical (sorted-key) JSON object that is both the merge key and the stored jsonb (L-F9). {} when there are none.</summary>
    public static string CanonicalDimensions(IReadOnlyDictionary<string, string>? dims) =>
        dims is null || dims.Count == 0 ? "{}"
            : "{" + string.Join(",", dims.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => JsonSerializer.Serialize(kv.Key) + ":" + JsonSerializer.Serialize(kv.Value))) + "}";

    /// <summary>Merge by (code, rule, partyId, openItemId, canonical dimensions) summing debit − credit; a net 0 line is dropped; a negative net posts on the credit side
    /// (never a negative amount); line order = first appearance of each key. The first line of a key keeps its other columns.</summary>
    public static List<LedgerLine> Merge(IEnumerable<LedgerLine> lines)
    {
        var order = new List<string>();
        var first = new Dictionary<string, LedgerLine>();
        var net = new Dictionary<string, long>();
        foreach (var l in lines)
        {
            var key = $"{l.Code}\u001f{l.Rule}\u001f{l.PartyId}\u001f{l.OpenItemId}\u001f{CanonicalDimensions(l.Dimensions)}";
            if (first.TryAdd(key, l)) { order.Add(key); net[key] = 0; }
            net[key] = checked(net[key] + l.Debit - l.Credit);
        }
        return order.Where(k => net[k] != 0)
            .Select(k => first[k] with { Debit = Math.Max(net[k], 0), Credit = Math.Max(-net[k], 0) }).ToList();
    }

    /// <summary>The exact mirror: debit and credit swapped, rule + " (กลับรายการ)", every other column copied, same order.</summary>
    public static List<LedgerLine> Mirror(IEnumerable<LedgerLine> lines) =>
        lines.Select(l => l with { Debit = l.Credit, Credit = l.Debit, Rule = l.Rule + MirrorSuffix }).ToList();

    public static bool Balanced(IEnumerable<LedgerLine> lines) => lines.Sum(l => l.Debit) == lines.Sum(l => l.Credit);
}
