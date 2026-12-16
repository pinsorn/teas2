using System.Globalization;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;

namespace Teas.App.Ledger.Reports;

/// <summary>
/// What a source is called in the journal and the ledger. The ledger holds a source's KIND and id only: a document's number and title, a bank journal's text, a settlement's number and a filing's form come with the
/// source tables of SP4.2 / SP4.5 / SP4.8, which each provide a source directory entry that this reads; none may re-derive a label from editable data. Until then every source but a year close is `{id} · เอกสาร`
/// (a settlement id upper-cased, as the mock), and a year close is named by its fiscal year (Buddhist era) from its entry date.
/// </summary>
internal static class SourceLabels
{
    public static string Of(string kind, Guid id, DateOnly date) => kind switch
    {
        "year_close" => $"ปิดบัญชีสิ้นปี {(date.Year + 543).ToString(CultureInfo.InvariantCulture)}",
        "settlement" => $"{id.ToString().ToUpperInvariant()} · เอกสาร",
        _ => $"{id} · เอกสาร",
    };

    /// <summary>The report's source filter as the stored source kinds it covers. A document type or a filing form needs the source directory, so it (and any unknown value) covers nothing yet.</summary>
    public static string[] KindsOf(string source) =>
        source switch { "BANK" => ["bank_journal", "payroll_payment"], "STL" => ["settlement"], "YC" => ["year_close"], "OB" => ["opening"], _ => [] };
}

public sealed partial class ReportService
{
    static readonly ReportColumn[] GjColumns =
    [
        new("entry", "reports.gj.entry", Kind: "text"), new("date", "reports.gj.date", Kind: "date"), new("rule", "reports.gj.rule", Kind: "text"),
        new("debit", "reports.tb.debit", Align: "end", Kind: "money"), new("credit", "reports.tb.credit", Align: "end", Kind: "money"),
    ];

    sealed record GjLine(string Code, string Name, string? Party, long Debit, long Credit, string Rule);
    sealed record GjEntry(Guid Id, string Label, string EntryKind, DateOnly Date, DateTimeOffset PostedAt, int Seq, bool Late, bool IsYearClose, List<GjLine> Lines);

    /// <summary>Every entry of the company in date order, each with its source and its lines. The tie-out is Σ debit = Σ credit over ALL lines of the entries kept (not only the lines shown), never forced.</summary>
    public Task<ReportModel> GeneralJournalAsync(string? fromRaw, string? toRaw, string? accountRaw, string? source, CancellationToken ct)
    {
        var company = Company;
        var from = ReportKit.Date(fromRaw); var to = ReportKit.Date(toRaw);
        var account = accountRaw?.Trim() ?? "";
        return ReportKit.SnapshotAsync(db, async () =>
        {
            var rowsIn = await Q.ManyAsync(db, """
                SELECT e.id, e.source_kind, e.source_id, e.seq, e.kind, e.date, e.posted_at, e.late, l.line_no, l.account_code, l.account_name, l.party_name, l.debit, l.credit, l.rule
                FROM teas.journal_entries e LEFT JOIN teas.journal_lines l ON l.company_id = e.company_id AND l.entry_id = e.id
                WHERE e.company_id = @c AND (@from IS NULL OR e.date >= @from) AND (@to IS NULL OR e.date <= @to) AND (@sk IS NULL OR e.source_kind = ANY(@sk))
                ORDER BY e.id, l.line_no
                """, r => (E: new GjEntry(r.GetGuid(0), SourceLabels.Of(r.GetString(1), r.GetGuid(2), r.GetFieldValue<DateOnly>(5)), r.GetString(4), r.GetFieldValue<DateOnly>(5), r.GetFieldValue<DateTimeOffset>(6), r.GetInt32(3), r.GetBoolean(7), r.GetString(1) == "year_close", []),
                    L: r.IsDBNull(8) ? null : new GjLine(r.GetString(9), r.GetString(10), r.IsDBNull(11) ? null : r.GetString(11), ReportKit.Sat(r.GetDecimal(12)), ReportKit.Sat(r.GetDecimal(13)), r.GetString(14))), ct,
                TxSql.P("c", company), Q.N("from", NpgsqlDbType.Date, from), Q.N("to", NpgsqlDbType.Date, to),
                Q.N("sk", NpgsqlDbType.Array | NpgsqlDbType.Text, string.IsNullOrEmpty(source) ? null : SourceLabels.KindsOf(source)));
            var entries = new List<GjEntry>();
            foreach (var (e, l) in rowsIn)
            {
                if (entries.Count == 0 || entries[^1].Id != e.Id) entries.Add(e);
                if (l is not null) entries[^1].Lines.Add(l);
            }
            var kept = entries.Where(e => account == "" || e.Lines.Any(l => l.Code.StartsWith(account, StringComparison.Ordinal)))
                .OrderBy(e => e.Date).ThenBy(e => e.PostedAt).ThenBy(e => e.Label, StringComparer.Ordinal).ThenBy(e => e.Seq).ThenBy(e => e.Id).ToList();
            long dr = 0, cr = 0, shownDr = 0, shownCr = 0;
            var rows = new List<ReportRow>();
            foreach (var e in kept)
            {
                var suffix = e.EntryKind == "reversal" ? " (กลับรายการ)" : e.EntryKind == "correction" ? " (แก้ไข)" : "";
                rows.Add(new ReportRow(0, "group", new Dictionary<string, string> { ["entry"] = e.Label + suffix, ["date"] = ReportKit.Iso(e.Date), ["rule"] = e.Late ? "แก้ไขย้อนหลัง" : "", ["debit"] = "", ["credit"] = "" },
                    e.IsYearClose ? "/accounting/period-close" : null));
                foreach (var l in e.Lines)
                {
                    dr += l.Debit; cr += l.Credit;
                    if (account != "" && !l.Code.StartsWith(account, StringComparison.Ordinal)) continue;
                    shownDr += l.Debit; shownCr += l.Credit;
                    rows.Add(new ReportRow(1, "row", new Dictionary<string, string>
                    {
                        ["entry"] = $"{l.Code} {l.Name}" + (string.IsNullOrEmpty(l.Party) ? "" : $" · {l.Party}"), ["date"] = "", ["rule"] = l.Rule,
                        ["debit"] = l.Debit != 0 ? ReportKit.M(l.Debit) : "", ["credit"] = l.Credit != 0 ? ReportKit.M(l.Credit) : "",
                    }));
                }
            }
            if (rows.Count > 0) rows.Add(new ReportRow(0, "total", new Dictionary<string, string> { ["entry"] = "", ["date"] = "", ["rule"] = "", ["debit"] = ReportKit.M(shownDr), ["credit"] = ReportKit.M(shownCr) }));
            var p = new Dictionary<string, string>();
            foreach (var (k, v) in new[] { ("from", fromRaw), ("to", toRaw), ("account", account), ("source", source) }) if (!string.IsNullOrEmpty(v)) p[k] = v;
            return new ReportModel("general-journal", "reports.gj.title", p, GjColumns, rows, null, [new("reports.gj.balanced", Money.Of(dr / 100m), Money.Of(cr / 100m), Money.Of((dr - cr) / 100m))]);
        }, ct);
    }
}
