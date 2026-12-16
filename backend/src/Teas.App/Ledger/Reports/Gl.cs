using Npgsql;
using NpgsqlTypes;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.Reports;

public sealed partial class ReportService
{
    static readonly ReportColumn[] GlColumns =
    [
        new("date", "reports.gl.date", Kind: "date"), new("doc", "reports.gl.doc", Kind: "text"), new("desc", "reports.gl.desc", Kind: "text"), new("party", "reports.gl.party", Kind: "text"),
        new("debit", "reports.tb.debit", Align: "end", Kind: "money"), new("credit", "reports.tb.credit", Align: "end", Kind: "money"), new("balance", "reports.gl.balance", Align: "end", Kind: "money"),
    ];

    sealed record GlLine(DateOnly Date, DateTimeOffset PostedAt, string Label, int Seq, Guid EntryId, int LineNo, string EntryKind, long Debit, long Credit, string Rule, string? PartyName);

    /// <summary>
    /// One account's lines in date order with a running balance computed here, framed by the opening (every entry before <paramref name="fromRaw"/>, year closes included) and the closing, on the account's
    /// NATURAL side (debit for assets and expenses, credit for the rest). A party (an id) / dimension filter filters the opening the same way. Unfiltered, the closing is checked against the trial balance of the account.
    /// </summary>
    public Task<ReportModel> GeneralLedgerAsync(string? accountRaw, string? fromRaw, string? toRaw, string? partyRaw, string? dimension, CancellationToken ct)
    {
        var company = Company;
        var from = ReportKit.Date(fromRaw); var to = ReportKit.Date(toRaw);   // the handler's order: bad dates (422) before any builder check
        var code = accountRaw?.Trim() ?? "";
        if (code == "") throw ReportKit.BadParam("ต้องระบุบัญชี");
        var key = partyRaw?.Trim() ?? "";
        var parts = (dimension ?? "").Split([':', '=']);
        var (dimType, dimValue) = (parts[0], string.Join(":", parts.Skip(1)));
        var filtered = key != "" || dimType != "";
        return ReportKit.SnapshotAsync(db, async () =>
        {
            var cls = await Q.ScalarAsync<string>(db, "SELECT class FROM teas.accounts WHERE company_id = @c AND code = @a", ct, TxSql.P("c", company), TxSql.P("a", code))
                ?? throw new TeasException("ledger.account_not_found", $"ไม่พบบัญชี {code} ในผังบัญชีของบริษัท");
            // the builder's order of refusals: account, the range, the party, the dimension
            if (from > to) throw ReportKit.BadParam("วันที่เริ่มต้นต้องไม่หลังวันที่สิ้นสุด");
            Guid? party = null;
            if (key != "")
                party = Guid.TryParse(key, out var pid) && await Q.ScalarAsync<int>(db, "SELECT 1 FROM teas.parties WHERE company_id = @c AND id = @p", ct, TxSql.P("c", company), TxSql.P("p", pid)) == 1 ? pid
                    : throw new TeasException("party.not_found", "ไม่พบคู่ค้านี้ในบริษัท");
            if (!string.IsNullOrEmpty(dimension) && (dimType == "" || dimValue == "")) throw ReportKit.BadParam("ตัวกรองมิติ (dimension) ต้องอยู่ในรูป ประเภท:ค่า เช่น project:P-A");
            var natural = AccountClasses.Group(cls) is "asset" or "expense" ? 1 : -1;
            var all = await Q.ManyAsync(db, """
                SELECT e.date, e.posted_at, e.source_kind, e.source_id, e.seq, e.id, l.line_no, e.kind, l.debit, l.credit, l.rule, l.party_name
                FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
                WHERE l.company_id = @c AND l.account_code = @a AND (@p IS NULL OR l.party_id = @p) AND (@dt = '' OR l.dimensions ->> @dt = @dv) AND (@to IS NULL OR e.date <= @to)
                """, r => new GlLine(r.GetFieldValue<DateOnly>(0), r.GetFieldValue<DateTimeOffset>(1), SourceLabels.Of(r.GetString(2), r.GetGuid(3), r.GetFieldValue<DateOnly>(0)), r.GetInt32(4), r.GetGuid(5), r.GetInt32(6), r.GetString(7),
                    ReportKit.Sat(r.GetDecimal(8)), ReportKit.Sat(r.GetDecimal(9)), r.GetString(10), r.IsDBNull(11) ? null : r.GetString(11)), ct,
                TxSql.P("c", company), TxSql.P("a", code), Q.N("p", NpgsqlDbType.Uuid, party), TxSql.P("dt", dimType), TxSql.P("dv", dimValue), Q.N("to", NpgsqlDbType.Date, to));
            long open = all.Where(l => from is { } f && l.Date < f).Sum(l => l.Debit - l.Credit) * natural;
            var lines = all.Where(l => from is not { } f || l.Date >= f)
                .OrderBy(l => l.Date).ThenBy(l => l.PostedAt).ThenBy(l => l.Label, StringComparer.Ordinal).ThenBy(l => l.Seq).ThenBy(l => l.EntryId).ThenBy(l => l.LineNo).ToList();
            long run = open, dr = 0, cr = 0;
            var rows = new List<ReportRow>();
            foreach (var l in lines)
            {
                run += natural * (l.Debit - l.Credit); dr += l.Debit; cr += l.Credit;
                var suffix = l.EntryKind == "reversal" ? " (กลับรายการ)" : l.EntryKind == "correction" ? " (แก้ไข)" : "";   // the mock adds it to the rule a reversal already carries: replicated as is
                rows.Add(new ReportRow(0, "row", new Dictionary<string, string>
                {
                    ["date"] = ReportKit.Iso(l.Date), ["doc"] = l.Label, ["desc"] = l.Rule + suffix, ["party"] = l.PartyName ?? "",
                    ["debit"] = l.Debit != 0 ? ReportKit.M(l.Debit) : "", ["credit"] = l.Credit != 0 ? ReportKit.M(l.Credit) : "", ["balance"] = ReportKit.M(run),
                }));
            }
            if (rows.Count > 0 || open != 0)
            {
                rows.Insert(0, new ReportRow(0, "group", new Dictionary<string, string> { ["date"] = "", ["doc"] = "", ["desc"] = "ยอดยกมา", ["party"] = "", ["debit"] = "", ["credit"] = "", ["balance"] = ReportKit.M(open) }));
                rows.Add(new ReportRow(0, "total", new Dictionary<string, string> { ["date"] = "", ["doc"] = "", ["desc"] = "ยอดยกไป", ["party"] = "", ["debit"] = ReportKit.M(dr), ["credit"] = ReportKit.M(cr), ["balance"] = ReportKit.M(run) }));
            }
            // unfiltered, the closing is the trial balance of the account: checked against the other statement, not against itself
            var tie = new List<TieOut>();
            if (rows.Count > 0 && !filtered)
            {
                var tb = ReportKit.Sat(await Q.ScalarAsync<decimal>(db, """
                    SELECT coalesce(sum(l.debit - l.credit), 0) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
                    WHERE l.company_id = @c AND l.account_code = @a AND (@to IS NULL OR e.date <= @to)
                    """, ct, TxSql.P("c", company), TxSql.P("a", code), Q.N("to", NpgsqlDbType.Date, to))) * natural;
                tie.Add(new("reports.gl.tie", Money.Of(run / 100m), Money.Of(tb / 100m), Money.Of((run - tb) / 100m)));
            }
            var p = new Dictionary<string, string> { ["account"] = code };
            foreach (var (k, v) in new[] { ("from", fromRaw), ("to", toRaw), ("party", partyRaw), ("dimension", dimension) }) if (!string.IsNullOrEmpty(v)) p[k] = v;
            return new ReportModel("general-ledger", "reports.gl.title", p, GlColumns, rows, null, tie, filtered ? ["ยอดยกมาและยอดยกไปคำนวณจากรายการที่ตรงกับตัวกรอง (คู่ค้า / มิติ) เท่านั้น"] : null);
        }, ct);
    }
}
