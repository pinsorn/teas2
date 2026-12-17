// size-reason: one fixture and one helper set for the three reports and their CSV (the golden comparison, the tie-outs, the rights, the dates and the export share the same posted books)
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>What the SP4.1 L6 tests share: entries put in through the real kernel (verbatim, one entry per call, the fake clock one second later each time), and the report routes.</summary>
static class L6
{
    public static decimal Sat(string money) => decimal.Parse(money, CultureInfo.InvariantCulture) * 100m;

    public static AccountLine Line(string code, string debit, string credit, string rule, Guid? party = null, Guid? openItem = null, IReadOnlyDictionary<string, string>? dims = null) =>
        new(code, (long)Sat(debit), (long)Sat(credit), rule, party, openItem, dims);

    /// <summary>A balanced pair Dr <paramref name="dr"/> / Cr <paramref name="cr"/> of <paramref name="satang"/>.</summary>
    public static AccountLine[] Pair(string dr, string cr, long satang, string rule = "t") => [new AccountLine(dr, satang, 0, rule), new AccountLine(cr, 0, satang, rule)];

    public static async Task<Guid> PostAsync(AuthHost h, L4.Co c, SourceKind kind, Guid source, string date, Placement placement, IEnumerable<AccountLine> lines, EntryKind entry = EntryKind.Original, int? revision = null)
    {
        h.Clock.Advance(TimeSpan.FromSeconds(1));   // posted_at orders entries that share a date
        var scope = L4.NewScope(h, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, h.Clock, new PostingResolver(ctx), new PeriodGate(ctx, h.Clock, []));
        var posted = await kernel.PostAsync(new PostingIntent(new PostingSource(kind, source), entry, new BusinessDate(DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture)), placement, revision, ManualScope.None, [.. lines], Verbatim: true), CancellationToken.None);
        await tx.CommitAsync();
        return posted.EntryId;
    }

    public static async Task ReverseAsync(AuthHost h, L4.Co c, Guid entry)
    {
        h.Clock.Advance(TimeSpan.FromSeconds(1));
        var scope = L4.NewScope(h, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, h.Clock, new PostingResolver(ctx), new PeriodGate(ctx, h.Clock, []));
        await kernel.ReverseAsync(entry, ReversalWhen.Original, CancellationToken.None);
        await tx.CommitAsync();
    }

    public static Task PartyAsync(AuthHost h, Guid company, Guid id, string kind, string code, string name) =>
        h.ExecAsync("INSERT INTO teas.parties (company_id, id, kind, code, name, vat_status, entity_kind) VALUES (@c, @i, @k, @d, @n, 'unknown', 'individual')", new ScopeState(company, null, false),
            P8.P("c", company), P8.P("i", id), P8.P("k", kind), P8.P("d", code), P8.P("n", name));

    public static Task<Res> Get(AuthHost h, string token, string path) => L4.Send(h, HttpMethod.Get, path, null, token);

    /// <summary>A request with the session AND a locale cookie; the body as bytes (a BOM is not visible in a string).</summary>
    public static async Task<(HttpResponseMessage Res, byte[] Body)> RawAsync(AuthHost h, string token, string path, string? locale)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "/internal/v1" + path);
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={token}" + (locale is null ? "" : $"; locale={locale}"));
        var res = await h.Client.SendAsync(req);
        return (res, await res.Content.ReadAsByteArrayAsync());
    }

    public static IEnumerable<JsonElement> Rows(Res r) => r.Json.GetProperty("rows").EnumerateArray();
    public static string Cell(JsonElement row, string key) => row.GetProperty("cells").GetProperty(key).GetString()!;

    // ---- the golden comparison: the mock's model against ours. The ONLY normalisation is the file's own `divergences` list (written, with the reason, by the vitest generator): label suffixes of the mock and the
    // keys a ledger without source tables cannot fill. A difference that is not listed fails.
    static JsonNode? Norm(JsonNode? n, string kind, JsonNode div, bool mock)
    {
        switch (n)
        {
            case JsonObject o:
                var copy = new JsonObject();
                var ignore = div["ignoreKeys"]!;
                var ignored = ignore["kinds"]!.AsArray().Any(x => (string?)x == kind) ? ignore["keys"]!.AsArray().Select(x => (string)x!).ToHashSet() : [];
                foreach (var (k, v) in o) if (!ignored.Contains(k)) copy[k] = Norm(v, kind, div, mock);
                return copy;
            case JsonArray a: return new JsonArray([.. a.Select(x => Norm(x, kind, div, mock))]);
            case JsonValue v when mock && v.TryGetValue<string>(out var s):
                foreach (var d in div["labelSuffixes"]!.AsArray()) s = s.Replace((string)d!["mock"]!, (string)d["ours"]!, StringComparison.Ordinal);
                return JsonValue.Create(s);
            default: return n?.DeepClone();
        }
    }

    public static string Canon(JsonNode? n) => n switch
    {
        JsonObject o => "{" + string.Join(",", o.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => JsonSerializer.Serialize(p.Key) + ":" + Canon(p.Value))) + "}",
        JsonArray a => "[" + string.Join(",", a.Select(Canon)) + "]",
        null => "null",
        _ => n.ToJsonString(),
    };

    public static string? FirstDiff(JsonNode? want, JsonNode? got, string path)
    {
        if (want is JsonObject w && got is JsonObject g)
        {
            foreach (var k in w.Select(p => p.Key).Union(g.Select(p => p.Key)).Order(StringComparer.Ordinal))
                if (FirstDiff(w[k], g[k], path + "." + k) is { } d) return d;
            return null;
        }
        if (want is JsonArray wa && got is JsonArray ga)
        {
            for (var i = 0; i < Math.Max(wa.Count, ga.Count); i++)
                if (FirstDiff(i < wa.Count ? wa[i] : null, i < ga.Count ? ga[i] : null, $"{path}[{i}]") is { } d) return d;
            return null;
        }
        return Canon(want) == Canon(got) ? null : $"{path}: mock {Canon(want)} / ours {Canon(got)}";
    }

    public static string? Compare(string kind, JsonNode want, JsonNode got, JsonNode div) => FirstDiff(Norm(want, kind, div, true), Norm(got, kind, div, false), "$");

    public static string GoldenFile()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
        {
            var f = Path.Combine(d.FullName, "backend", "tests", "Teas.Integration.Tests", "Ledger", "ledger-golden.json");
            if (File.Exists(f)) return f;
        }
        throw new FileNotFoundException("ledger-golden.json (regenerate: UPDATE_GOLDEN=1 corepack pnpm vitest run src/mocks/engine/reports/ledger-golden.test.ts)");
    }
}

// SP4.1 L6: the golden models. The mock's fixed ledger (frontend/src/mocks/engine/reports/ledger-golden.test.ts) is posted through the kernel, every report case is asked through the route, the model must equal the mock's.
public sealed class ReportGoldenTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    [Fact]
    public async Task EveryCaseOfTheMocksFixedLedgerComesBackAsTheMocksModel()
    {
        var golden = JsonNode.Parse(await File.ReadAllTextAsync(L6.GoldenFile()))!;
        var c = await L4.NewAsync(H);
        foreach (var p in golden["parties"]!.AsArray())
            await L6.PartyAsync(H, c.Company, Guid.Parse((string)p!["id"]!), (string)p["kind"]!, (string)p["code"]!, (string)p["name"]!);
        var ids = new List<Guid>();
        foreach (var e in golden["entries"]!.AsArray())
        {
            var source = (SourceKind)Enum.Parse(typeof(SourceKind), (string)e!["source"]!["kind"]!);
            var sid = Guid.Parse((string)e["source"]!["id"]!);
            if (e["reverses"] is { } r) { await L6.ReverseAsync(H, c, ids[(int)r]); ids.Add(Guid.Empty); continue; }
            var lines = e["lines"]!.AsArray().Select(l => L6.Line((string)l!["accountCode"]!, (string)l["debit"]!, (string)l["credit"]!, (string)l["rule"]!,
                l["partyId"] is { } pid ? Guid.Parse((string)pid!) : null, l["openItemId"] is { } oid ? Guid.Parse((string)oid!) : null,
                l["dimensions"]?.AsObject().ToDictionary(x => x.Key, x => (string)x.Value!)));
            ids.Add(await L6.PostAsync(H, c, source, sid, (string)e["date"]!, Enum.Parse<Placement>((string)e["placement"]!), lines, EntryKindOf((string)e["kind"]!), (int?)e["revision"]));
        }
        var failures = new List<string>();
        foreach (var k in golden["cases"]!.AsArray())
        {
            var res = await L6.Get(H, c.Accountant, (string)k!["url"]!);
            if (res.Status != HttpStatusCode.OK) { failures.Add($"{k["name"]}: {(int)res.Status} {res.Raw}"); continue; }
            if (golden["divergences"]!["emptyCases"]![(string)k["name"]!] is not null)   // a listed divergence: no source directory yet, so the filter finds nothing
            { if (L6.Rows(res).Any()) failures.Add($"{k["name"]}: expected no rows (divergence), got {res.Raw}"); continue; }
            if (L6.Compare((string)k["kind"]!, k["model"]!, JsonNode.Parse(res.Raw)!, golden["divergences"]!) is { } diff) failures.Add($"{k["name"]} {k["url"]}: {diff}");
        }
        Assert.True(failures.Count == 0, string.Join("\n", failures));
    }

    static EntryKind EntryKindOf(string s) => s == "correction" ? EntryKind.Correction : EntryKind.Original;
}

public sealed class ReportTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    static readonly Guid Src1 = Guid.Parse("00000000-0000-0000-0000-000000000a01");

    [Fact]
    public async Task TheTrialBalanceTiesOutFromTwoSeparateSumsAndNeverForcesTheDifference()
    {
        var c = await L4.NewAsync(H);
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-05-01", Placement.Strict, L6.Pair("1110", "4200", 12345));
        var ok = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-05-31");
        Assert.Equal(HttpStatusCode.OK, ok.Status);
        var tie = ok.Json.GetProperty("tieOuts")[0];
        Assert.Equal(("123.45", "123.45", "0.00", "reports.tb.balanced"), (tie.GetProperty("left").GetString(), tie.GetProperty("right").GetString(), tie.GetProperty("diff").GetString(), tie.GetProperty("labelKey").GetString()));
        Assert.Equal(("1110", "123.45", "0.00"), (L6.Cell(L6.Rows(ok).First(), "code"), L6.Cell(L6.Rows(ok).First(), "debit"), L6.Cell(L6.Rows(ok).First(), "credit")));
        // a corrupted ledger (the commit-time balance guard switched off by the owner, one entry written 10.00 out) shows as a non-zero difference, on the TB and on the general journal
        await using var m = await H.Db.OpenMigratorAsync();
        async Task Raw(string sql) { await using var cmd = new NpgsqlCommand(sql, m); await cmd.ExecuteNonQueryAsync(); }
        await Raw("ALTER TABLE teas.journal_entries DISABLE TRIGGER journal_entry_balanced; ALTER TABLE teas.journal_lines DISABLE TRIGGER journal_line_balanced");
        try
        {
            var id = Guid.NewGuid();
            await H.Db.AsAppAsync(new ScopeState(c.Company, null, false), async (conn, tx) =>
            {
                async Task Run(string sql, params (string, object)[] ps)
                {
                    await using var cmd = new NpgsqlCommand(sql, conn, tx);
                    cmd.Parameters.AddWithValue("c", c.Company);
                    foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
                    await cmd.ExecuteNonQueryAsync();
                }
                await Run("INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count) VALUES (@c, @i, 'test', @s, 1, 'original', '2026-05-02', now(), 'strict', 2)", ("i", id), ("s", Guid.NewGuid()));
                foreach (var (no, code, d, cr) in new[] { (1, "5110", 100m, 0m), (2, "4200", 0m, 90m) })
                    await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, @n, id, code, name_th, @dr, @cr, 'raw' FROM teas.accounts WHERE company_id = @c AND code = @k",
                        ("i", id), ("n", no), ("dr", d), ("cr", cr), ("k", code));
                return 0;
            }, commit: true);
            var bad = (await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-05-31")).Json.GetProperty("tieOuts")[0];
            Assert.Equal(("223.45", "213.45", "10.00"), (bad.GetProperty("left").GetString(), bad.GetProperty("right").GetString(), bad.GetProperty("diff").GetString()));
            var gj = await L6.Get(H, c.Accountant, "/reports/general-journal");
            Assert.Equal("10.00", gj.Json.GetProperty("tieOuts")[0].GetProperty("diff").GetString());
        }
        finally { await Raw("ALTER TABLE teas.journal_entries ENABLE TRIGGER journal_entry_balanced; ALTER TABLE teas.journal_lines ENABLE TRIGGER journal_line_balanced"); }
    }

    [Fact]
    public async Task TheGroupedTrialBalanceHasASecondTieOutAndTheGeneralLedgerClosingEqualsTheTrialBalanceOfTheAccount()
    {
        var c = await L4.NewAsync(H);
        var dims = new Dictionary<string, string> { ["project"] = "P-A" };
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-03-01", Placement.Strict, [new AccountLine("1110", 5000, 0, "r", Dimensions: dims), new AccountLine("4200", 0, 5000, "r")]);
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-03-02", Placement.Strict, L6.Pair("5110", "1110", 700));
        var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-12-31&groupBy=project");
        Assert.Equal(["reports.tb.balanced", "reports.tb.columns"], tb.Json.GetProperty("tieOuts").EnumerateArray().Select(t => t.GetProperty("labelKey").GetString()));
        Assert.Equal("0.00", tb.Json.GetProperty("tieOuts")[1].GetProperty("diff").GetString());
        var columns = tb.Json.GetProperty("columns").EnumerateArray().Select(x => x.GetProperty("key").GetString()).ToList();
        Assert.Equal(["code", "name", "debit", "credit", "dim:P-A", "dimNone"], columns);
        var gl = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110");
        var closing = gl.Json.GetProperty("tieOuts")[0];
        Assert.Equal(("43.00", "43.00", "0.00"), (closing.GetProperty("left").GetString(), closing.GetProperty("right").GetString(), closing.GetProperty("diff").GetString()));
        Assert.Equal("43.00", L6.Cell(L6.Rows(gl).Last(), "balance"));   // the total row: Σdr 50.00 - Σcr 7.00 on the natural (debit) side
    }

    [Fact]
    public async Task TheGeneralLedgerNamesAPartyByItsIdAndKeepsTheNameItWasPostedWith()
    {
        var c = await L4.NewAsync(H);
        var ann = Guid.NewGuid();
        await L6.PartyAsync(H, c.Company, ann, "vendor", "V-9", "แอน");
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-04-01", Placement.Strict, [new AccountLine("5110", 900, 0, "r", ann), new AccountLine("1110", 0, 900, "r")]);
        await H.ExecAsync("UPDATE teas.parties SET name = 'บี' WHERE company_id = @c AND id = @i", new ScopeState(c.Company, null, false), P8.P("c", c.Company), P8.P("i", ann));   // the master is renamed afterwards
        await H.ExecAsync("UPDATE teas.accounts SET name_th = 'ค่าเช่าใหม่' WHERE company_id = @c AND code = '5110'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var gl = await L6.Get(H, c.Accountant, $"/reports/general-ledger?account=5110&party={ann}");
        Assert.Equal(["แอน"], L6.Rows(gl).Where(r => r.GetProperty("kind").GetString() == "row").Select(r => L6.Cell(r, "party")));
        Assert.Equal("reports.gl.title", gl.Json.GetProperty("titleKey").GetString());
        Assert.Equal(["ยอดยกมาและยอดยกไปคำนวณจากรายการที่ตรงกับตัวกรอง (คู่ค้า / มิติ) เท่านั้น"], gl.Json.GetProperty("notes").EnumerateArray().Select(n => n.GetString()));
        Assert.Equal(0, gl.Json.GetProperty("tieOuts").GetArrayLength());   // a filtered ledger is not the account's trial balance
        var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-12-31");
        Assert.Equal("ค่าเช่าใหม่", L6.Cell(L6.Rows(tb).First(r => L6.Cell(r, "code") == "5110"), "name"));   // the TB shows the live account name
        var gj = await L6.Get(H, c.Accountant, "/reports/general-journal");
        Assert.Contains(L6.Rows(gj), r => L6.Cell(r, "entry") == "5110 ค่าเช่า · แอน");   // the journal keeps what was stored
        L4.Is(HttpStatusCode.NotFound, "party.not_found", await L6.Get(H, c.Accountant, $"/reports/general-ledger?account=5110&party={Guid.NewGuid()}"));
        L4.Is(HttpStatusCode.NotFound, "party.not_found", await L6.Get(H, c.Accountant, "/reports/general-ledger?account=5110&party=not-an-id"));
        var other = await L4.NewAsync(H);   // a party of another company is not a party of this one
        L4.Is(HttpStatusCode.NotFound, "party.not_found", await L6.Get(H, other.Accountant, $"/reports/general-ledger?account=5110&party={ann}"));
    }

    [Fact]
    public async Task TheGeneralJournalLabelsItsSourcesAndFiltersByThemOrderedByDateThenPostingTime()
    {
        var c = await L4.NewAsync(H);
        var late = Guid.Parse("00000000-0000-0000-0000-000000000b02");
        await L6.PostAsync(H, c, SourceKind.BankJournal, late, "2026-05-10", Placement.Strict, L6.Pair("1121", "5200", 100));
        await L6.PostAsync(H, c, SourceKind.Settlement, Src1, "2026-05-10", Placement.Strict, L6.Pair("1110", "5200", 200));
        await L6.PostAsync(H, c, SourceKind.Document, Guid.Parse("00000000-0000-0000-0000-000000000c03"), "2026-05-09", Placement.Strict, L6.Pair("1110", "4200", 300));
        await L6.PostAsync(H, c, SourceKind.YearClose, Guid.NewGuid(), "2026-12-31", Placement.YearClose, L6.Pair("4200", "3200", 300));
        var all = await L6.Get(H, c.Accountant, "/reports/general-journal");
        var heads = L6.Rows(all).Where(r => r.GetProperty("kind").GetString() == "group").Select(r => (L6.Cell(r, "date"), L6.Cell(r, "entry"))).ToList();
        Assert.Equal([("2026-05-09", "00000000-0000-0000-0000-000000000c03 · เอกสาร"), ("2026-05-10", $"{late} · เอกสาร"), ("2026-05-10", $"{Src1.ToString().ToUpperInvariant()} · เอกสาร"), ("2026-12-31", "ปิดบัญชีสิ้นปี 2569")], heads);
        Assert.Equal(4, L6.Rows(all).Count(r => r.GetProperty("kind").GetString() == "group"));
        foreach (var (source, n) in new[] { ("BANK", 1), ("STL", 1), ("YC", 1), ("JV", 0), ("IV", 0), ("OB", 0), ("PP30", 0), ("zz", 0) })
            Assert.Equal(n, L6.Rows(await L6.Get(H, c.Accountant, "/reports/general-journal?source=" + source)).Count(r => r.GetProperty("kind").GetString() == "group"));
        // an account prefix keeps the entries that touch it, shows only those lines, and ties out over the whole entries shown
        var five = await L6.Get(H, c.Accountant, "/reports/general-journal?account=52");
        Assert.Equal(2, L6.Rows(five).Count(r => r.GetProperty("kind").GetString() == "group"));
        Assert.Equal(2, L6.Rows(five).Count(r => r.GetProperty("kind").GetString() == "row"));
        Assert.Equal(("3.00", "3.00", "0.00"), (five.Json.GetProperty("tieOuts")[0].GetProperty("left").GetString(), five.Json.GetProperty("tieOuts")[0].GetProperty("right").GetString(), five.Json.GetProperty("tieOuts")[0].GetProperty("diff").GetString()));
        Assert.Equal(("0.00", "3.00"), (L6.Cell(L6.Rows(five).Last(), "debit"), L6.Cell(L6.Rows(five).Last(), "credit")));   // the total row adds the lines shown
    }

    [Fact]
    public async Task ReportsReadEveryStoredEntryWhateverItsPlacementOrTheStateOfItsMonth()
    {
        var c = await L4.NewAsync(H);
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-01-15", Placement.Strict, L6.Pair("1110", "4200", 1000));
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-01")).Status);
        await L6.PostAsync(H, c, SourceKind.Opening, Guid.NewGuid(), "2026-01-20", Placement.AtDate, L6.Pair("1110", "3100", 500));   // into the closed month by its placement
        await L6.PostAsync(H, c, SourceKind.YearClose, Guid.NewGuid(), "2026-12-31", Placement.YearClose, L6.Pair("4200", "3200", 1000));
        var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-12-31");
        Assert.Equal(("15.00", "15.00", "0.00"), (tb.Json.GetProperty("tieOuts")[0].GetProperty("left").GetString(), tb.Json.GetProperty("tieOuts")[0].GetProperty("right").GetString(), tb.Json.GetProperty("tieOuts")[0].GetProperty("diff").GetString()));
        Assert.Equal(["1110", "3100", "3200", "4200"], L6.Rows(tb).Where(r => r.GetProperty("kind").GetString() == "row").Select(r => L6.Cell(r, "code")));   // 4200 is there with a zero net: the year close is read
        var gj = await L6.Get(H, c.Accountant, "/reports/general-journal");
        Assert.Equal(3, L6.Rows(gj).Count(r => r.GetProperty("kind").GetString() == "group"));
        var gl = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&from=2026-01-18");   // the opening counts the entries before `from`
        Assert.Equal("10.00", L6.Cell(L6.Rows(gl).First(), "balance"));
    }

    // ---------------------------------------------------------------- dates and parameters

    [Fact]
    public async Task ADateThatIsNotARealCalendarDateIsRefusedBadParamOnEveryReportAndExport()
    {
        var c = await L4.NewAsync(H);
        foreach (var path in new[] { "/reports/trial-balance?asOf=", "/reports/general-ledger?account=1110&from=", "/reports/general-ledger?account=1110&to=", "/reports/general-journal?from=", "/reports/general-journal?to=" })
            foreach (var bad in new[] { "2026-02-30", "2026-13-01", "26-01-01", "2026-1-1", "yesterday", "2026-02-29" })
            {
                var r = await L6.Get(H, c.Accountant, path + bad);
                L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", r);
                Assert.Equal("วันที่ไม่ถูกต้อง", L4.Detail(r));
                L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", await L6.Get(H, c.Accountant, path.Replace("?", "/export?", StringComparison.Ordinal) + bad));
            }
        Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2028-02-29")).Status);   // a leap day is a date
        Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=")).Status);   // blank = not given: the business date
        var today = (await L6.Get(H, c.Accountant, "/reports/trial-balance")).Json.GetProperty("asOf").GetString();
        Assert.Equal("2026-10-27", today);   // the fake clock's business date
    }

    [Fact]
    public async Task TheGeneralLedgerNeedsAnAccountOfTheCompanyAnOrderedRangeAndAWellFormedDimension()
    {
        var c = await L4.NewAsync(H);
        var none = await L6.Get(H, c.Accountant, "/reports/general-ledger");
        L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", none);
        Assert.Equal("ต้องระบุบัญชี", L4.Detail(none));
        L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", await L6.Get(H, c.Accountant, "/reports/general-ledger?account=9999&from=2026-02-30"));   // bad dates come before the account lookup
        var missing = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=9999");
        L4.Is(HttpStatusCode.NotFound, "ledger.account_not_found", missing);
        Assert.Equal("ไม่พบบัญชี 9999 ในผังบัญชีของบริษัท", L4.Detail(missing));
        var order = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&from=2026-05-02&to=2026-05-01");
        L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", order);
        Assert.Equal("วันที่เริ่มต้นต้องไม่หลังวันที่สิ้นสุด", L4.Detail(order));
        foreach (var bad in new[] { "project", "project:", ":P-A", ":" })
            L4.Is(HttpStatusCode.UnprocessableEntity, "report.bad_param", await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&dimension=" + Uri.EscapeDataString(bad)));
        Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&dimension=project%3DP-A")).Status);   // "=" is the other separator
        Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1100")).Status);   // a header account exists: an empty ledger
    }

    // ---------------------------------------------------------------- rights, other kinds

    [Fact]
    public async Task TheTrialBalanceAndGeneralLedgerNeedReportReadTheGeneralJournalNeedsLedgerRead()
    {
        var c = await L4.NewAsync(H);
        var (_, op, _) = await P8.MemberAsync(H, c.Company, "operator");   // neither right
        var (_, admin, _) = await P8.MemberAsync(H, c.Company, "admin");   // report.read, no ledger.read
        var ledgerOnly = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "สมุดรายวันเท่านั้น", "ledger.read")).ToString())).token;
        var reportOnly = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "รายงานเท่านั้น", "report.read")).ToString())).token;
        var tb = new[] { "/reports/trial-balance", "/reports/trial-balance/export", "/reports/general-ledger?account=1110", "/reports/general-ledger/export?account=1110" };
        var gj = new[] { "/reports/general-journal", "/reports/general-journal/export" };
        async Task Refused(string token, string path, string perm) { var r = await L6.Get(H, token, path); L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", r); Assert.Contains(perm, L4.Detail(r)); }
        foreach (var p in tb) { await Refused(op, p, "report.read"); await Refused(ledgerOnly, p, "report.read"); Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, admin, p)).Status); Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, reportOnly, p)).Status); Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, p)).Status); }
        foreach (var p in gj) { await Refused(op, p, "ledger.read"); await Refused(admin, p, "ledger.read"); await Refused(reportOnly, p, "ledger.read"); Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, ledgerOnly, p)).Status); Assert.Equal(HttpStatusCode.OK, (await L6.Get(H, c.Accountant, p)).Status); }
        var noCompany = await H.LoginAsync(await H.CreateUserAsync());   // signed in, no company
        foreach (var p in tb.Concat(gj)) L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L6.Get(H, noCompany, p));
        Assert.Equal(HttpStatusCode.Unauthorized, (await L6.Get(H, "", "/reports/trial-balance")).Status);
    }

    [Fact]
    public async Task AnyOtherReportKindIsNotBuiltYet404AndNeedsTheReportRight()
    {
        var c = await L4.NewAsync(H);
        var (_, op, _) = await P8.MemberAsync(H, c.Company, "operator");
        foreach (var kind in new[] { "profit-loss", "balance-sheet", "ar-aging", "audit-log", "vat-output-register", "nonsense" })
        {
            var r = await L6.Get(H, c.Accountant, "/reports/" + kind);
            L4.Is(HttpStatusCode.NotFound, "report.not_built", r);
            L4.Is(HttpStatusCode.NotFound, "report.not_built", await L6.Get(H, c.Accountant, $"/reports/{kind}/export"));
            L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L6.Get(H, op, "/reports/" + kind));
        }
    }

    // ---------------------------------------------------------------- CSV (L-F12)

    [Fact]
    public async Task TheCsvHasABomCrLfLineEndsTheLocalesHeadersAnApostropheBeforeAFormulaAndKeepsANegativeMoneyAsANumber()
    {
        var c = await L4.NewAsync(H);
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-02-01", Placement.Strict,
            [new AccountLine("5110", 100000, 0, "=HYPERLINK(\"x\")"), new AccountLine("5120", 5000, 0, "+1"), new AccountLine("5130", 700, 0, "ค่า, \"คำพูด\""), new AccountLine("1110", 0, 105700, "-note")]);
        var (res, bytes) = await L6.RawAsync(H, c.Accountant, "/reports/general-ledger/export?account=1110", null);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("text/csv; charset=utf-8", res.Content.Headers.ContentType!.ToString());
        Assert.Equal("attachment; filename=\"general-ledger.csv\"", res.Content.Headers.ContentDisposition!.ToString());
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        var text = Encoding.UTF8.GetString(bytes)[1..];
        Assert.EndsWith("\r\n", text);
        Assert.DoesNotContain("\n", text.Replace("\r\n", ""));   // CRLF, never a bare LF
        var lines = text.Split("\r\n");
        Assert.Equal("วันที่,เอกสาร,คำอธิบาย,คู่ค้า,เดบิต,เครดิต,ยอดคงเหลือ", lines[0]);   // the locale defaults to th
        Assert.Equal(",,ยอดยกมา,,,,0.00", lines[1]);
        Assert.Contains(",'-note,", lines[2]);   // a text cell that a spreadsheet would run is prefixed
        Assert.EndsWith(",1057.00,-1057.00", lines[2]);   // a plain negative money stays a number: no apostrophe
        Assert.Equal(",รวม,ยอดยกไป,,0.00,1057.00,-1057.00", lines[3]);   // a total row is named in the first text column (the document column here)
        // headers in the cookie's language; a total row is named in the first text column
        var en = Encoding.UTF8.GetString((await L6.RawAsync(H, c.Accountant, "/reports/general-ledger/export?account=1110", "en")).Body)[1..].Split("\r\n");
        Assert.Equal("Date,Document,Description,Party,Debit,Credit,Balance", en[0]);
        var tb = Encoding.UTF8.GetString((await L6.RawAsync(H, c.Accountant, "/reports/trial-balance/export?asOf=2026-12-31", "en")).Body)[1..].Split("\r\n");
        Assert.Equal("Account code,Account name,Debit,Credit", tb[0]);
        Assert.Equal("Total,,1057.00,1057.00", tb[^2]);
        var gj = Encoding.UTF8.GetString((await L6.RawAsync(H, c.Accountant, "/reports/general-journal/export", "en")).Body)[1..].Split("\r\n");
        Assert.Equal("Entry / account,Date,Description,Debit,Credit", gj[0]);
        Assert.Contains(gj, l => l.Contains("\"ค่า, \"\"คำพูด\"\"\""));   // a comma or a quote: quoted, the quote doubled
        Assert.Contains(gj, l => l.Contains("\"'=HYPERLINK(\"\"x\"\")\""));   // a formula is prefixed, then quoted because it holds quotes
        var dim = Encoding.UTF8.GetString((await L6.RawAsync(H, c.Accountant, "/reports/trial-balance/export?asOf=2026-12-31&groupBy=project", "th")).Body)[1..].Split("\r\n");
        Assert.Equal("รหัสบัญชี,ชื่อบัญชี,เดบิต,เครดิต,ไม่ระบุ", dim[0]);   // a dimension column's header is its data label, not a message
    }
}

// SP4.1 L6 L-I28: the general ledger and the trial balance are two sums of the same stored lines; for every account the closing of one equals the row of the other.
public sealed class TbGlTieTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    static decimal D(string s) => decimal.Parse(s, CultureInfo.InvariantCulture);
    static int Natural(string code) => code[0] is '1' or '5' ? 1 : -1;   // the Thai SME chart: assets and expenses debit, the rest credit

    async Task<L4.Co> BookAsync()
    {
        var c = await L4.NewAsync(H);
        await L6.PostAsync(H, c, SourceKind.Opening, Guid.NewGuid(), "2026-01-01", Placement.AtDate, L6.Pair("1110", "3100", 5000));
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-03-10", Placement.Strict, L6.Pair("1110", "4200", 700));
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-03-15", Placement.Strict, L6.Pair("5110", "1110", 300));   // dated exactly on the GL's `from` below
        var e4 = await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-04-01", Placement.Strict, L6.Pair("1110", "4200", 1100));
        await L6.ReverseAsync(H, c, e4);
        await L6.PostAsync(H, c, SourceKind.YearClose, Guid.NewGuid(), "2026-12-31", Placement.YearClose, L6.Pair("4200", "3200", 700));
        return c;
    }

    [Fact]
    public async Task ForEveryAccountTheLedgerClosingEqualsItsTrialBalanceRowAndTheTrialBalanceBalances()
    {
        var c = await BookAsync();
        var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-12-31&includeZero=true");
        var total = L6.Rows(tb).Single(r => r.GetProperty("kind").GetString() == "total");
        Assert.Equal(L6.Cell(total, "debit"), L6.Cell(total, "credit"));
        Assert.Equal("0.00", tb.Json.GetProperty("tieOuts")[0].GetProperty("diff").GetString());
        var accounts = L6.Rows(tb).Where(r => r.GetProperty("kind").GetString() == "row").ToList();
        Assert.Contains(accounts, r => L6.Cell(r, "code") == "1110");
        foreach (var row in accounts)
        {
            var code = L6.Cell(row, "code");
            var gl = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=" + code);
            var closing = L6.Rows(gl).Where(r => r.GetProperty("kind").GetString() == "total").Select(r => L6.Cell(r, "balance")).SingleOrDefault() ?? "0.00";
            Assert.Equal(Natural(code) * (D(L6.Cell(row, "debit")) - D(L6.Cell(row, "credit"))), D(closing));
        }
    }

    [Fact]
    public async Task AnEntryDatedOnFromIsInThePeriodAndEarlierAtDateAndYearCloseEntriesAreInTheOpening()
    {
        var c = await BookAsync();
        var gl = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&from=2026-03-15&to=2026-03-31");
        var rows = L6.Rows(gl).ToList();
        Assert.Equal("57.00", L6.Cell(rows[0], "balance"));   // the opening: the at-date opening 50.00 and the 03-10 entry 7.00, not the entry on `from`
        Assert.Equal(["2026-03-15"], rows.Where(r => r.GetProperty("kind").GetString() == "row").Select(r => L6.Cell(r, "date")));
        Assert.Equal("54.00", L6.Cell(rows[^1], "balance"));
        var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-03-31");
        Assert.Equal("54.00", L6.Cell(L6.Rows(tb).Single(r => r.GetProperty("kind").GetString() == "row" && L6.Cell(r, "code") == "1110"), "debit"));
        Assert.Equal("0.00", gl.Json.GetProperty("tieOuts")[0].GetProperty("diff").GetString());
        var open3100 = L6.Rows(await L6.Get(H, c.Accountant, "/reports/general-ledger?account=3100&from=2026-02-01")).First();
        Assert.Equal(("ยอดยกมา", "50.00"), (L6.Cell(open3100, "desc"), L6.Cell(open3100, "balance")));   // an at-date entry before `from`
        var open3200 = L6.Rows(await L6.Get(H, c.Accountant, "/reports/general-ledger?account=3200&from=2027-01-01")).First();
        Assert.Equal(("ยอดยกมา", "7.00"), (L6.Cell(open3200, "desc"), L6.Cell(open3200, "balance")));   // the year close, posted into December, is read like any entry
    }
}

// The th-TH host culture formats 2026 as 2569. These two tests set it on the WHOLE process (the TestServer does not flow the test's execution context), so they run alone: nothing else runs beside them.
[CollectionDefinition("ThaiCulture", DisableParallelization = true)]
public sealed class ThaiCultureCollection;

[Collection("ThaiCulture")]
public sealed class ThaiHostCultureTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    static async Task ThaiAsync(Func<Task> body)
    {
        var (cur, ui, def, defUi) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture, CultureInfo.DefaultThreadCurrentCulture, CultureInfo.DefaultThreadCurrentUICulture);
        try
        {
            var th = new CultureInfo("th-TH");
            CultureInfo.CurrentCulture = th; CultureInfo.CurrentUICulture = th; CultureInfo.DefaultThreadCurrentCulture = th; CultureInfo.DefaultThreadCurrentUICulture = th;
            Assert.Equal("2569-06", new DateOnly(2026, 6, 15).ToString("yyyy-MM"));   // the premise: this host really formats a Buddhist year
            await body();
        }
        finally { CultureInfo.CurrentCulture = cur; CultureInfo.CurrentUICulture = ui; CultureInfo.DefaultThreadCurrentCulture = def; CultureInfo.DefaultThreadCurrentUICulture = defUi; }
    }

    [Fact]
    public async Task AThaiHostCultureDoesNotTurnTheMonthKeyIntoABuddhistYearSoAClosedMonthStaysClosed()   // L5b
    {
        var c = await L4.NewAsync(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2026, 6);   // 2026-01 .. 2026-06
        await ThaiAsync(async () =>
        {
            var e = await Assert.ThrowsAsync<TeasException>(() => L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-06-15", Placement.Strict, L6.Pair("5110", "1110", 100)));
            Assert.Equal("period.closed", e.Code);
        });
    }

    [Fact]
    public async Task TheReportsAnswerGregorianIsoDatesAndPlainNumbersOnAThaiHost()
    {
        var c = await L4.NewAsync(H);
        await L6.PostAsync(H, c, SourceKind.Test, Guid.NewGuid(), "2026-06-15", Placement.Strict, L6.Pair("1110", "4200", 123456));
        await ThaiAsync(async () =>
        {
            var gl = await L6.Get(H, c.Accountant, "/reports/general-ledger?account=1110&from=2026-06-01&to=2026-06-30");
            Assert.Equal(("2026-06-15", "1234.56"), (L6.Cell(L6.Rows(gl).ElementAt(1), "date"), L6.Cell(L6.Rows(gl).ElementAt(1), "balance")));
            Assert.Equal("2026-06-30", gl.Json.GetProperty("params").GetProperty("to").GetString());
            var tb = await L6.Get(H, c.Accountant, "/reports/trial-balance?asOf=2026-06-30");
            Assert.Equal("2026-06-30", tb.Json.GetProperty("asOf").GetString());
            Assert.Contains("to=2026-06-30", L6.Rows(tb).First().GetProperty("href").GetString());
            Assert.Equal("2026-10-27", (await L6.Get(H, c.Accountant, "/reports/trial-balance")).Json.GetProperty("asOf").GetString());   // the default is today's business date
            var gj = await L6.Get(H, c.Accountant, "/reports/general-journal");
            Assert.Contains(L6.Rows(gj), r => L6.Cell(r, "date") == "2026-06-15");
            var csv = Encoding.UTF8.GetString((await L6.RawAsync(H, c.Accountant, "/reports/general-ledger/export?account=1110", "th")).Body);
            Assert.Contains("1234.56", csv);
            Assert.Contains("2026-06-15", csv);
        });
    }
}
