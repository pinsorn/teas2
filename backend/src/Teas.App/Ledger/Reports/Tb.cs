using Npgsql;
using NpgsqlTypes;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;

namespace Teas.App.Ledger.Reports;

/// <summary>
/// SP4.1 L6 (routes 32-35): the trial balance, the general ledger and the general journal, read from the stored lines (mock engine/reports/trial-balance.ts, general-ledger.ts, journal.ts generalJournal).
/// Readers key on what the entry STORES (its placement, its source kind), never on a source's current state (4.3, L-F14): a year-close entry posts into a closed month by design and is read like any other.
/// Each report reads inside one REPEATABLE READ transaction, so its figures and its tie-out come from one snapshot. The tie-out is a second sum, stated and never forced (L-I28).
/// ponytail: the GL / GJ load the matching lines into memory; a keyset page or an SQL window is the upgrade if one account's year no longer fits.
/// </summary>
public sealed partial class ReportService(TeasDbContext db, TenantScope scope, TimeProvider clock)
{
    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    static readonly ReportColumn[] TbColumns =
    [
        new("code", "reports.tb.code", Kind: "text"), new("name", "reports.tb.name", Kind: "text"),
        new("debit", "reports.tb.debit", Align: "end", Kind: "money"), new("credit", "reports.tb.credit", Align: "end", Kind: "money"),
    ];

    sealed class Acc { public string Name = ""; public long Sat; public readonly Dictionary<string, long> Per = []; }

    public Task<ReportModel> TrialBalanceAsync(string? asOfRaw, string? dimension, string? includeZero, string? groupBy, CancellationToken ct)
    {
        var company = Company;
        var asOf = ReportKit.Date(asOfRaw) ?? BusinessDate.Today(clock).Value;
        var asOfText = ReportKit.Iso(asOf);
        var (dimType, dimValue) = SplitFirst(dimension ?? "");
        var by = groupBy?.Trim() ?? "";
        return ReportKit.SnapshotAsync(db, async () =>
        {
            var names = (await Q.ManyAsync(db, "SELECT code, name_th, postable FROM teas.accounts WHERE company_id = @c", r => (Code: r.GetString(0), Name: r.GetString(1), Postable: r.GetBoolean(2)), ct, TxSql.P("c", company))).ToList();
            var live = names.ToDictionary(a => a.Code, a => a.Name);
            var net = new Dictionary<string, Acc>(StringComparer.Ordinal);
            if (includeZero == "true") foreach (var a in names.Where(a => a.Postable)) net[a.Code] = new Acc { Name = a.Name };
            var sums = await Q.ManyAsync(db, """
                SELECT l.account_code, CASE WHEN @gb = '' THEN '' ELSE coalesce(l.dimensions ->> @gb, '') END, sum(l.debit - l.credit), max(l.account_name)
                FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
                WHERE l.company_id = @c AND e.date <= @d AND (@dt = '' OR l.dimensions ->> @dt = @dv)
                GROUP BY 1, 2
                """, r => (Code: r.GetString(0), Dim: r.GetString(1), Net: ReportKit.Sat(r.GetDecimal(2)), Stored: r.GetString(3)), ct,
                TxSql.P("c", company), TxSql.P("d", asOf), TxSql.P("gb", by), TxSql.P("dt", dimType), TxSql.P("dv", dimValue));
            foreach (var s in sums)
            {
                if (!net.TryGetValue(s.Code, out var acc)) net[s.Code] = acc = new Acc { Name = live.GetValueOrDefault(s.Code, s.Stored) };
                acc.Sat += s.Net;
                if (by != "") acc.Per[s.Dim] = acc.Per.GetValueOrDefault(s.Dim) + s.Net;
            }
            // one signed net column per value of the dimension type ("ไม่ระบุ" last, for lines without it); their sum is the row's debit - credit
            var vals = net.Values.SelectMany(a => a.Per.Keys).Distinct().OrderBy(v => v == "" ? 1 : 0).ThenBy(v => v, StringComparer.Ordinal).ToList();
            static string DimKey(string v) => v == "" ? "dimNone" : "dim:" + v;
            var colTotal = new Dictionary<string, long>();
            long dr = 0, cr = 0, colSum = 0;
            var rows = new List<ReportRow>();
            foreach (var (code, a) in net.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                var d = Math.Max(a.Sat, 0); var c = Math.Max(-a.Sat, 0);
                dr += d; cr += c;
                var cells = new Dictionary<string, string> { ["code"] = code, ["name"] = a.Name, ["debit"] = ReportKit.M(d), ["credit"] = ReportKit.M(c) };
                foreach (var x in vals) { var v = a.Per.GetValueOrDefault(x); cells[DimKey(x)] = ReportKit.M(v); colTotal[x] = colTotal.GetValueOrDefault(x) + v; colSum += v; }
                rows.Add(new ReportRow(0, "row", cells, ReportKit.GlLink(code, null, asOfText, string.IsNullOrEmpty(dimension) ? null : dimension),
                    by == "" ? null : vals.Where(x => x != "").ToDictionary(DimKey, x => ReportKit.GlLink(code, null, asOfText, $"{by}:{x}"))));
            }
            if (rows.Count > 0)
            {
                var cells = new Dictionary<string, string> { ["code"] = "", ["name"] = "", ["debit"] = ReportKit.M(dr), ["credit"] = ReportKit.M(cr) };
                foreach (var x in vals) cells[DimKey(x)] = ReportKit.M(colTotal.GetValueOrDefault(x));
                rows.Add(new ReportRow(0, "total", cells));
            }
            var p = new Dictionary<string, string> { ["asOf"] = asOfText };
            if (!string.IsNullOrEmpty(dimension)) p["dimension"] = dimension;
            if (!string.IsNullOrEmpty(includeZero)) p["includeZero"] = includeZero;
            if (by != "") p["groupBy"] = by;
            var tie = new List<TieOut> { new("reports.tb.balanced", Money.Of(dr / 100m), Money.Of(cr / 100m), Money.Of((dr - cr) / 100m)) };
            // left = what the rendered column cells add up to; right = debit - credit from the account totals: two separate accumulations
            if (by != "") tie.Add(new("reports.tb.columns", Money.Of(colSum / 100m), Money.Of((dr - cr) / 100m), Money.Of((colSum - (dr - cr)) / 100m)));
            return new ReportModel("trial-balance", "reports.tb.title", p,
                [.. TbColumns, .. vals.Select(x => new ReportColumn(DimKey(x), "reports.tb.net", x == "" ? "ไม่ระบุ" : x, "end", "money"))], rows, asOfText, tie);
        }, ct);
    }

    /// <summary>"type:value" split at the FIRST colon; no colon = the whole text is the type (the mock's behaviour).</summary>
    static (string Type, string Value) SplitFirst(string s) => s.IndexOf(':') is var i && i >= 0 ? (s[..i], s[(i + 1)..]) : (s, "");
}
