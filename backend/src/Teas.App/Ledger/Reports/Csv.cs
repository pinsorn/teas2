using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Teas.Domain;

namespace Teas.App.Ledger.Reports;

// SP4.1 L6: the report model of the contract (ledger.ts ReportModel; the mock's engine/reports/*), the CSV of any model (mock reportCsv), and what the three readers share.
// Members the serializer leaves out when null are the contract's `?:` members.

public sealed record ReportColumn(string Key, string LabelKey, string? Label = null, string? Align = null, string? Kind = null);
public sealed record ReportRow(int Level, string Kind, IReadOnlyDictionary<string, string> Cells, string? Href = null, IReadOnlyDictionary<string, string>? Links = null);
/// <summary>diff = left - right, stated by the server and never forced to zero (a corrupt ledger shows).</summary>
public sealed record TieOut(string LabelKey, Money Left, Money Right, Money Diff);
public sealed record ReportModel(string Kind, string TitleKey, IReadOnlyDictionary<string, string> Params, IReadOnlyList<ReportColumn> Columns, IReadOnlyList<ReportRow> Rows,
    string? AsOf = null, IReadOnlyList<TieOut>? TieOuts = null, IReadOnlyList<string>? Notes = null);

/// <summary>What TB, GL and GJ share. Dates and numbers are built from their parts / the invariant culture, never from the host's culture (a th-TH host formats 2026 as 2569).</summary>
internal static class ReportKit
{
    public static TeasException BadParam(string title) => new("report.bad_param", title);

    /// <summary>Satang as the plain 2-dp money text.</summary>
    public static string M(long satang) => Money.Of(satang / 100m).ToString();

    public static long Sat(decimal amount) => (long)decimal.Round(amount * 100m);

    public static string Iso(DateOnly d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    static readonly Regex DateShape = new(@"^[0-9]{4}-[0-9]{2}-[0-9]{2}$", RegexOptions.CultureInvariant);

    /// <summary>A real calendar date (2026-02-30 is not one). Blank = not given.</summary>
    public static DateOnly? Date(string? v)
    {
        if (string.IsNullOrEmpty(v)) return null;
        if (DateShape.IsMatch(v) && DateOnly.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d;
        throw BadParam("วันที่ไม่ถูกต้อง");
    }

    /// <summary>One query string of the way the frontend writes it (URLSearchParams: space as +, the rest percent-encoded in UTF-8).</summary>
    public static string GlLink(string account, string? from, string? to, string? dimension)
    {
        static string E(string s) => string.Concat(Encoding.UTF8.GetBytes(s).Select(b => b is >= (byte)'A' and <= (byte)'Z' or >= (byte)'a' and <= (byte)'z' or >= (byte)'0' and <= (byte)'9' or (byte)'*' or (byte)'-' or (byte)'.' or (byte)'_' ? ((char)b).ToString() : b == (byte)' ' ? "+" : "%" + b.ToString("X2", CultureInfo.InvariantCulture)));
        var q = new List<string> { "tab=gl", "account=" + E(account) };
        if (!string.IsNullOrEmpty(from)) q.Add("from=" + E(from));
        if (!string.IsNullOrEmpty(to)) q.Add("to=" + E(to));
        if (!string.IsNullOrEmpty(dimension)) q.Add("dimension=" + E(dimension));
        return "/reports/financial-statements?" + string.Join("&", q);
    }

    /// <summary>One snapshot for the whole report: the figures and the tie-out are read from the same state, so a post that commits between two statements cannot show as a difference.</summary>
    public static async Task<T> SnapshotAsync<T>(TeasDbContext db, Func<Task<T>> read, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead, ct);
        return await read();
    }
}

/// <summary>text/csv of a model: a UTF-8 BOM (Excel reads Thai), CRLF line ends (RFC 4180, L-F12), headers in the caller's language, money as the server's plain decimal text.</summary>
public static partial class Csv
{
    static readonly Dictionary<string, (string Th, string En)> Messages = new()
    {
        ["reports.total"] = ("รวม", "Total"),
        ["reports.tb.code"] = ("รหัสบัญชี", "Account code"), ["reports.tb.name"] = ("ชื่อบัญชี", "Account name"), ["reports.tb.debit"] = ("เดบิต", "Debit"), ["reports.tb.credit"] = ("เครดิต", "Credit"),
        ["reports.tb.net"] = ("ยอดสุทธิ (เดบิต +)", "Net (debit +)"),
        ["reports.gl.date"] = ("วันที่", "Date"), ["reports.gl.doc"] = ("เอกสาร", "Document"), ["reports.gl.desc"] = ("คำอธิบาย", "Description"), ["reports.gl.party"] = ("คู่ค้า", "Party"), ["reports.gl.balance"] = ("ยอดคงเหลือ", "Balance"),
        ["reports.gj.entry"] = ("รายการ / บัญชี", "Entry / account"), ["reports.gj.date"] = ("วันที่", "Date"), ["reports.gj.rule"] = ("คำอธิบาย", "Description"),
    };

    static string Msg(string locale, string key) => Messages.TryGetValue(key, out var m) ? (locale == "en" ? m.En : m.Th) : key;

    [GeneratedRegex(@"^[=+\-@\t\r]")] private static partial Regex Formula();
    [GeneratedRegex(@"^-[0-9]+\.[0-9]{2}$")] private static partial Regex NegativeMoney();

    /// <summary>A cell a spreadsheet would run as a formula (= + - @ tab CR) gets a leading apostrophe; a plain negative number in a money column stays a number.</summary>
    static string Cell(string v, bool money = false)
    {
        var safe = Formula().IsMatch(v) && !(money && NegativeMoney().IsMatch(v)) ? "'" + v : v;
        return safe.IndexOfAny(['"', ',', '\r', '\n']) >= 0 ? "\"" + safe.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : safe;
    }

    /// <summary>A total / subtotal row is named in the first text column when that cell is empty.</summary>
    public static string Build(ReportModel m, string locale)
    {
        var label = m.Columns.ToList().FindIndex(c => c.Kind is null or "text");
        var sb = new StringBuilder("\uFEFF");
        sb.Append(string.Join(",", m.Columns.Select(c => Cell(c.Label ?? Msg(locale, c.LabelKey))))).Append("\r\n");
        foreach (var r in m.Rows)
            sb.Append(string.Join(",", m.Columns.Select((c, i) =>
                r.Cells.GetValueOrDefault(c.Key, "") is { Length: 0 } && i == label && r.Kind is "total" or "subtotal" ? Cell(Msg(locale, "reports.total")) : Cell(r.Cells.GetValueOrDefault(c.Key, ""), c.Kind == "money")))).Append("\r\n");
        return sb.ToString();
    }
}
