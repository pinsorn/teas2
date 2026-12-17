using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Teas.Integration.Tests.Golden;

/// <summary>
/// Document numbers as the golden files write them: `{SERIES}#n`, numbered by first appearance in a series, restarting in each file. One instance per file.
/// </summary>
public sealed class GoldenNumbering
{
    readonly Dictionary<string, List<string>> _series = [];

    public string Register(string series, string number)
    {
        if (!_series.TryGetValue(series, out var list)) _series[series] = list = [];
        var i = list.IndexOf(number);
        if (i < 0) { list.Add(number); i = list.Count - 1; }
        return "{" + series + "}#" + (i + 1).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>The node with every string that is a registered number replaced by its placeholder.</summary>
    public JsonNode? Normalise(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject o:
                foreach (var (k, v) in o.ToList()) if (Normalise(v) is { } n && !ReferenceEquals(n, v)) o[k] = n;
                return o;
            case JsonArray a:
                for (var i = 0; i < a.Count; i++) if (Normalise(a[i]) is { } n && !ReferenceEquals(n, a[i])) a[i] = n;
                return a;
            case JsonValue v when v.TryGetValue<string>(out var s):
                foreach (var (series, list) in _series)
                    if (list.IndexOf(s) is var i and >= 0) return JsonValue.Create("{" + series + "}#" + (i + 1).ToString(CultureInfo.InvariantCulture));
                return node;
            default: return node;
        }
    }
}

/// <summary>
/// Compares a golden expected file (fixtures/golden/teas1 or teas2-expected) with the outputs of a run. Rules: fixtures/golden/README.md.
/// The expected side drives: each expected key is compared, a key only the actual output has is not; arrays must have the same length.
/// Dates and months are only ever built from their parts or the invariant culture (a th-TH host formats 2026 as 2569).
/// </summary>
public static partial class GoldenComparator
{
    static readonly HashSet<string> FreeText = ["description", "accountNameTh", "remark"];

    [GeneratedRegex(@"^D([+-])(\d+)$", RegexOptions.CultureInvariant)] private static partial Regex RelativeDate();
    [GeneratedRegex(@"\[(\d+)\]", RegexOptions.CultureInvariant)] private static partial Regex Index();

    /// <param name="expectedFile">the whole file: `outputs`, and `held`, `layoutInterim`, `layoutGross` when it has them</param>
    /// <param name="actual">the run's outputs (the file's `outputs` shape), numbers already normalised to placeholders</param>
    /// <param name="roleCodes">the company's keyless default rule per role (+ `Bank` = the scenario's bank account): a line with a role and no code matches by it</param>
    /// <returns>the differences; empty = equal</returns>
    public static List<string> Compare(JsonNode expectedFile, JsonNode? actual, DateOnly runDay, IReadOnlyDictionary<string, string>? roleCodes = null)
    {
        var c = new Run(expectedFile, runDay, roleCodes);
        c.Walk("outputs", expectedFile["outputs"], actual);
        return c.Diffs;
    }

    sealed class Run
    {
        public readonly List<string> Diffs = [];
        readonly DateOnly _day;
        readonly IReadOnlyDictionary<string, string>? _roles;
        readonly HashSet<string> _held, _interim, _gross;

        public Run(JsonNode file, DateOnly day, IReadOnlyDictionary<string, string>? roles)
        {
            _day = day; _roles = roles;
            _held = [.. (file["held"] as JsonArray ?? []).Select(h => h!["path"]!.GetValue<string>())];
            _interim = [.. (file["layoutInterim"] as JsonArray ?? []).Select(p => p!.GetValue<string>())];
            _gross = [.. (file["layoutGross"] as JsonArray ?? []).Select(p => p!.GetValue<string>())];
        }

        void Diff(string path, string what) => Diffs.Add(path + ": " + what);

        public void Walk(string path, JsonNode? e, JsonNode? a)
        {
            if (_held.Contains(path)) return;
            if (_interim.Contains(path)) { Layout(path, e, a); return; }
            switch (e)
            {
                case null:
                    if (a is not null) Diff(path, $"expected null, got {a.ToJsonString()}");
                    break;
                case JsonObject eo:
                    if (a is not JsonObject ao) { Diff(path, "expected an object"); break; }
                    foreach (var (k, v) in eo)
                    {
                        if (FreeText.Contains(k) || (k == "warnings" && path.Contains(".pnd30", StringComparison.Ordinal))) continue;
                        Walk(path + "." + k, v, ao[k]);
                    }
                    break;
                case JsonArray ea:
                    if (a is not JsonArray aa || aa.Count != ea.Count) { Diff(path, $"expected an array of {ea.Count}"); break; }
                    for (var i = 0; i < ea.Count; i++) Walk($"{path}[{i}]", ea[i], aa[i]);
                    break;
                default: Scalar(path, (JsonValue)e, a); break;
            }
        }

        static bool IsNumber(JsonNode? n) => n is JsonValue v && v.TryGetValue<JsonElement>(out var je) && je.ValueKind == JsonValueKind.Number;

        static decimal? Dec(JsonNode? n)
        {
            if (n is not JsonValue v) return null;
            if (v.TryGetValue<JsonElement>(out var je) && je.ValueKind == JsonValueKind.Number) return je.TryGetDecimal(out var d) ? d : null;
            return v.TryGetValue<string>(out var s) && decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var x) ? x : null;
        }

        string DateOf(string s)
        {
            var m = RelativeDate().Match(s);
            if (!m.Success) return s;
            var n = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) * (m.Groups[1].Value == "-" ? -1 : 1);
            return _day.AddDays(n).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        void Scalar(string path, JsonValue e, JsonNode? a)
        {
            var got = a?.ToJsonString() ?? "nothing";
            if (IsNumber(e) || IsNumber(a))
            {
                var (x, y) = (Dec(e), Dec(a));
                if (x is null || y is null || x != y) Diff(path, $"expected {e.ToJsonString()}, got {got}");
            }
            else if (e.TryGetValue<string>(out var es))
            {
                if (a is not JsonValue av || !av.TryGetValue<string>(out var s) || DateOf(es) != s) Diff(path, $"expected {es}, got {got}");
            }
            else if (a is null || e.ToJsonString() != a.ToJsonString()) Diff(path, $"expected {e.ToJsonString()}, got {got}");
        }

        // ---------------------------------------------------------------- layoutInterim

        string KeyOf(JsonNode? line)
        {
            if (line?["accountCode"]?.GetValue<string>() is { } code) return code;
            var role = line?["role"]?.GetValue<string>() ?? "";
            return _roles is not null && _roles.TryGetValue(role, out var c) ? c : role;
        }

        static IEnumerable<JsonNode?> Lines(JsonNode? entry) => entry?["lines"] as JsonArray ?? [];

        void Drop(HashSet<string> dropped, JsonNode? line)
        {
            dropped.Add(KeyOf(line));
            if (line?["role"]?.GetValue<string>() is { } role) { dropped.Add(role); if (_roles is not null && _roles.TryGetValue(role, out var c)) dropped.Add(c); }
        }

        /// <summary>Gross debit and credit per account key over the entries.</summary>
        Dictionary<string, (decimal Dr, decimal Cr)> Totals(JsonArray entries)
        {
            var t = new Dictionary<string, (decimal, decimal)>();
            foreach (var l in entries.SelectMany(Lines))
            {
                var key = KeyOf(l);
                var (dr, cr) = t.GetValueOrDefault(key);
                t[key] = (dr + (Dec(l?["debit"]) ?? 0), cr + (Dec(l?["credit"]) ?? 0));
            }
            return t;
        }

        static string F(decimal d) => d.ToString(CultureInfo.InvariantCulture);

        void Layout(string path, JsonNode? e, JsonNode? a)
        {
            if (e is not JsonArray ea || a is not JsonArray aa) { Diff(path, "expected an array of entries"); return; }

            // what a held path inside this array removes: accounts (on both sides) and entry dates
            var dropped = new HashSet<string>();
            var heldDate = new HashSet<int>();
            foreach (var h in _held.Where(h => h.StartsWith(path + "[", StringComparison.Ordinal)))
            {
                var m = Index().Matches(h[path.Length..]);
                var entry = int.Parse(m[0].Groups[1].Value, CultureInfo.InvariantCulture);
                var rest = h[(path.Length + m[0].Length)..];
                if (entry >= ea.Count) continue;
                if (rest == "") { heldDate.Add(entry); foreach (var l in Lines(ea[entry])) Drop(dropped, l); }
                else if (rest == ".docDate") heldDate.Add(entry);
                else if (rest == ".lines") foreach (var l in Lines(ea[entry])) Drop(dropped, l);
                else if (m.Count > 1 && rest.StartsWith(".lines[", StringComparison.Ordinal))
                {
                    var tail = rest[(".lines".Length + m[1].Length)..];
                    var j = int.Parse(m[1].Groups[1].Value, CultureInfo.InvariantCulture);
                    if (tail is "" or ".debit" or ".credit" or ".accountCode" or ".role" && Lines(ea[entry]).ElementAtOrDefault(j) is { } line) Drop(dropped, line);
                }
            }

            // a role label with no account behind it cannot be compared: say so (a held one is an open value, dropped like a held code)
            foreach (var role in ea.SelectMany(Lines).Where(l => l?["accountCode"] is null && l?["role"] is not null).Select(l => l!["role"]!.GetValue<string>()).Distinct())
                if (!dropped.Contains(role) && (_roles is null || !_roles.ContainsKey(role))) Diff(path, $"role {role} has no account mapping");

            var exp = Totals(ea);
            var act = Totals(aa);
            foreach (var d in dropped) { exp.Remove(d); act.Remove(d); }

            // gross-listed names (a code or a role) as account keys
            var gross = new HashSet<string>(_gross);
            foreach (var l in ea.SelectMany(Lines))
                if (_gross.Contains(l?["accountCode"]?.GetValue<string>() ?? "") || _gross.Contains(l?["role"]?.GetValue<string>() ?? "")) gross.Add(KeyOf(l));
            foreach (var g in _gross) if (_roles is not null && _roles.TryGetValue(g, out var code)) gross.Add(code);

            foreach (var key in exp.Keys.Union(act.Keys).Order(StringComparer.Ordinal))
            {
                var (ed, ec) = exp.GetValueOrDefault(key);
                var (ad, ac) = act.GetValueOrDefault(key);
                if (!exp.ContainsKey(key)) { if (ad - ac != 0) Diff(path, $"account {key} only in the actual output, net {F(ad - ac)}"); }
                else if (gross.Contains(key)) { if (ed != ad || ec != ac) Diff(path, $"account {key}: expected Dr {F(ed)} Cr {F(ec)}, got Dr {F(ad)} Cr {F(ac)}"); }
                else if (ed - ec != ad - ac) Diff(path, $"account {key}: expected net {F(ed - ec)}, got {F(ad - ac)}");
            }

            var expDates = ea.Select((x, i) => (x, i)).Where(t => !heldDate.Contains(t.i)).Select(t => DateOf(t.x?["docDate"]?.GetValue<string>() ?? "")).ToHashSet(StringComparer.Ordinal);
            var actDates = aa.Select(x => x?["docDate"]?.GetValue<string>() ?? "").ToHashSet(StringComparer.Ordinal);
            if (!expDates.IsSubsetOf(actDates) || actDates.Count > expDates.Count + heldDate.Count)   // only a held entry's own date may be unlisted
                Diff(path, $"entry dates: expected {string.Join(",", expDates.Order(StringComparer.Ordinal))}, got {string.Join(",", actDates.Order(StringComparer.Ordinal))}");
        }
    }
}
