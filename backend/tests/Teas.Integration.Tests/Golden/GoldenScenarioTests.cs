using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Golden;

/// <summary>
/// Which ops of fixtures/golden/scenarios.json run through the API yet. An op is live only when its owner's live-switch task adds it to <see cref="Live"/>
/// and the owner to <see cref="LiveModules"/>; until then a scenario that uses it is reported as skipped, naming the op and its owner.
/// </summary>
public static class GoldenOps
{
    public static readonly IReadOnlySet<string> LiveModules = new HashSet<string> { "SP4.1" };

    /// <summary>Steps and captures that run. P1: the journal capture (route 34) only.</summary>
    public static readonly IReadOnlySet<string> Live = new HashSet<string> { "journal" };

    /// <summary>Op or capture → the module that makes it live (SP4.1 L9 table; the capture split among SP4.3 / 4.4 / 4.7 / 4.8 is this task's choice).</summary>
    public static readonly IReadOnlyDictionary<string, string> Owner = new Dictionary<string, string>
    {
        ["create-and-post"] = "SP4.3", ["receipt-for"] = "SP4.3", ["cancel-and-reissue"] = "SP4.3", ["credit-note"] = "SP4.3", ["billing-note-issue"] = "SP4.3",
        ["standalone-receipt"] = "SP4.3", ["invoice-issue"] = "SP4.3", ["customer-deposit"] = "SP4.5",
        ["vendor-invoice-and-post"] = "SP4.4", ["payment-voucher-for"] = "SP4.4", ["payment-voucher"] = "SP4.4", ["expense-claim-pay"] = "SP4.4", ["vendor-advance"] = "SP4.5",
        ["netting"] = "SP4.5",
        ["asset-acquire"] = "SP4.6", ["depreciation-run"] = "SP4.6", ["asset-dispose"] = "SP4.6", ["tax-depreciation"] = "SP4.8",
        ["payroll-run"] = "SP4.7",
        ["preview-filings"] = "SP4.8", ["cit-year"] = "SP4.8", ["pnd51"] = "SP4.8", ["pnd50-pay"] = "SP4.8",
        ["journal"] = "SP4.1",
        ["output-vat-register"] = "SP4.3", ["input-vat-register"] = "SP4.3", ["wht-receivable-register"] = "SP4.3", ["document-totals"] = "SP4.3",
        ["wht-certificate"] = "SP4.4", ["pnd1"] = "SP4.7", ["sso"] = "SP4.7",
        ["pp36"] = "SP4.8", ["pnd30"] = "SP4.8", ["pnd3"] = "SP4.8", ["pnd53"] = "SP4.8", ["pnd54"] = "SP4.8", ["cit-computation"] = "SP4.8",
    };

    /// <summary>Handlers of live step ops, added by each module's live-switch task (none in P1).</summary>
    public static readonly Dictionary<string, Func<GoldenClient, JsonNode, Task>> Steps = [];

    /// <summary>The first step op or capture of the scenario that is not live: the reason it is skipped. Null = every op is live.</summary>
    public static (string Op, string Owner)? FirstNotLive(JsonNode scenario)
    {
        var ops = (scenario["steps"] as JsonArray ?? []).Select(s => s!["op"]!.GetValue<string>()).Concat((scenario["capture"] as JsonArray ?? []).Select(c => c!.GetValue<string>()));
        foreach (var op in ops)
            if (!Live.Contains(op)) return (op, Owner.TryGetValue(op, out var owner) ? owner : throw new InvalidOperationException($"op '{op}' has no owner in GoldenOps.Owner"));
        return null;
    }

    /// <summary>The `journal` capture of the golden files from the general journal report (route 34): one entry per group row, one line per detail row.</summary>
    public static JsonArray JournalFrom(JsonNode report)
    {
        var entries = new JsonArray();
        foreach (var row in report["rows"]!.AsArray())
        {
            var cells = row!["cells"]!;
            switch (row["kind"]!.GetValue<string>())
            {
                case "group":
                    entries.Add(new JsonObject { ["docDate"] = cells["date"]!.GetValue<string>(), ["status"] = "Posted", ["lines"] = new JsonArray() });
                    break;
                case "row":
                    var line = (JsonArray)entries[^1]!["lines"]!;
                    line.Add(new JsonObject
                    {
                        ["lineNo"] = line.Count + 1, ["accountCode"] = cells["entry"]!.GetValue<string>().Split(' ')[0],
                        ["debit"] = Money(cells["debit"]!.GetValue<string>()), ["credit"] = Money(cells["credit"]!.GetValue<string>()),
                    });
                    break;
            }
        }
        return entries;
    }

    static string Money(string cell) => cell == "" ? "0.00" : cell;
}

/// <summary>
/// The golden runner's client: a signed-in user on the real API host (clock fixed at the run day), an Idempotency-Key per command, the numbering of one file.
/// A company's creator is its admin and holds no ledger right (L8 ruling ก: the owner makes a role of their own), so the ledger routes run as an accountant member
/// the harness adds to each company, the way every other ledger test does.
/// </summary>
public sealed class GoldenClient(AuthHost host, string creator)
{
    /// <summary>D+0 of a run: 2026-12-10 10:00 Bangkok (README, Task 10 run model).</summary>
    public static readonly DateOnly RunDay = new(2026, 12, 10);

    readonly Dictionary<Guid, string> _accountants = [];
    string? _current;

    public AuthHost Host => host;
    public GoldenNumbering Numbering { get; private set; } = new();

    public static async Task<GoldenClient> SignInAsync(AuthHost host)
    {
        host.Clock.SetUtcNow(new DateTimeOffset(2026, 12, 10, 3, 0, 0, TimeSpan.Zero));
        return new GoldenClient(host, await host.LoginAsync(await host.CreateUserAsync()));
    }

    /// <summary>Each golden file starts its own numbering.</summary>
    public void StartFile() => Numbering = new GoldenNumbering();

    /// <summary>Work in a company made earlier (the shared company of a key).</summary>
    public void Use(Guid company) => _current = _accountants[company];

    public async Task<Res> SendAsync(HttpMethod method, string path, object? body = null, bool asCreator = false)
    {
        using var req = new HttpRequestMessage(method, "/internal/v1" + path);
        if (body is not null) req.Content = JsonContent.Create(body);
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={(asCreator ? creator : _current ?? creator)}");
        if (method != HttpMethod.Get) req.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        using var message = await host.Client.SendAsync(req);
        return new Res(message, await message.Content.ReadAsStringAsync());
    }

    /// <summary>Route 36 with the identity of the company in companies.json; the client then works in it as an accountant member.</summary>
    public async Task<Guid> CreateCompanyAsync(JsonNode company)
    {
        var created = await SendAsync(HttpMethod.Post, "/companies", new Dictionary<string, object?>
        {
            ["legalNameTh"] = company["legalNameTh"]!.GetValue<string>(), ["taxId"] = company["taxId"]!.GetValue<string>(), ["branchCode"] = company["branchCode"]!.GetValue<string>(),
            ["address"] = company["address"]!.GetValue<string>(), ["vatRegistered"] = company["vatRegistered"]!.GetValue<bool>(),
            ["fiscalYearStartMonth"] = company["fiscalYearStartMonth"]!.GetValue<int>(), ["template"] = "thai-sme",
        }, asCreator: true);
        Assert.True(created.Status == HttpStatusCode.Created, $"create company: {created.Status} {created.Raw}");
        var id = Guid.Parse(created.Json.GetProperty("companyId").GetString()!);
        _accountants[id] = (await P8.MemberAsync(host, id, "accountant")).token;
        Use(id);
        return id;
    }

    /// <summary>The golden `journal` capture, filtered by source (the scenario's), through route 34.</summary>
    public async Task<JsonArray> JournalAsync(string? source = null)
    {
        var r = await SendAsync(HttpMethod.Get, "/reports/general-journal" + (source is null ? "" : "?source=" + Uri.EscapeDataString(source)));
        Assert.True(r.Status == HttpStatusCode.OK, $"general journal: {r.Status} {r.Raw}");
        return GoldenOps.JournalFrom(JsonNode.Parse(r.Raw)!);
    }

    /// <summary>The company's keyless default rule per role (route GET /settings/posting/rules), for a line that names a role and no code.</summary>
    public async Task<Dictionary<string, string>> RoleCodesAsync()
    {
        var r = await SendAsync(HttpMethod.Get, "/settings/posting/rules");
        Assert.True(r.Status == HttpStatusCode.OK, $"posting rules: {r.Status} {r.Raw}");
        var roles = r.Json.GetProperty("items").EnumerateArray().Where(x => x.GetProperty("level").GetString() == "default" && !x.TryGetProperty("key", out _))
            .ToDictionary(x => x.GetProperty("role").GetString()!, x => x.GetProperty("accountCode").GetString()!);
        // TODO(SP4.2 D2, SP4.8 live switch for S-31): the label `Bank` is the GL code of the scenario's bank account (spec 4.4a). No bank account exists before SP4.2 D2
        // adds the bank-account route, so `Bank` is left unmapped here and the comparator reports it by name; SP4.2 D2 provides the lookup, the SP4.8 live switch (S-31) wires it in.
        return roles;
    }
}

/// <summary>SP4.1 L9: every golden scenario through the real API host. In P1 none passes end to end (each uses an op of SP4.3 or later): all 43 are reported, each skip names its op and owner, 0 fail.</summary>
public sealed class GoldenScenarioTests
{
    static string Fixtures => Path.Combine(AppContext.BaseDirectory, "fixtures", "golden");

    static JsonNode Load(string file) => JsonNode.Parse(File.ReadAllText(Path.Combine(Fixtures, file)))!;

    /// <summary>The file the scenario's outputs are compared with: TEAS 2's where there is one, else the TEAS 1 capture.</summary>
    static JsonNode? ExpectedOf(string id) =>
        File.Exists(Path.Combine(Fixtures, "teas2-expected", id + ".json")) ? Load(Path.Combine("teas2-expected", id + ".json"))
        : File.Exists(Path.Combine(Fixtures, "teas1", id + ".json")) ? Load(Path.Combine("teas1", id + ".json")) : null;

    /// <summary>The company identities scenarios.json points at (copied to the output at the same relative path).</summary>
    static JsonNode Companies() => JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Load("scenarios.json")["companies"]!.GetValue<string>())))!;

    [Fact]
    public async Task All()
    {
        var scenarios = Load("scenarios.json")["scenarios"]!.AsArray();
        var companies = Companies();
        var report = new JsonObject();
        var shared = new Dictionary<string, Guid>();
        await using var host = await AuthHost.StartAsync();
        var client = await GoldenClient.SignInAsync(host);

        foreach (var s in scenarios)
        {
            var id = s!["id"]!.GetValue<string>();
            if (GoldenOps.FirstNotLive(s) is { } skip) { report[id] = new JsonObject { ["status"] = "skipped", ["op"] = skip.Op, ["owner"] = skip.Owner }; continue; }

            // every op is live: run it (S-01..S-18 and S-20 share one company per key, the rest get a fresh one)
            var key = s["company"]!.GetValue<string>();
            var company = companies["companies"]!.AsArray().Single(c => c!["key"]!.GetValue<string>() == key)!;
            var sharedRun = string.Compare(id, "S-18", StringComparison.Ordinal) <= 0 || id == "S-20";
            if (!sharedRun || !shared.ContainsKey(key)) { var cid = await client.CreateCompanyAsync(company); if (sharedRun) shared[key] = cid; }
            else client.Use(shared[key]);
            client.StartFile();
            var diffs = new List<string>();
            foreach (var step in s["steps"]!.AsArray())
                if (GoldenOps.Steps.TryGetValue(step!["op"]!.GetValue<string>(), out var run)) await run(client, step);
                else diffs.Add("no handler for live op " + step["op"]);
            var expected = ExpectedOf(id);
            if (expected is null) diffs.Add("no expected file");
            else if (diffs.Count == 0) diffs.AddRange(GoldenComparator.Compare(expected, new JsonObject { ["journal"] = await client.JournalAsync() }, GoldenClient.RunDay, await client.RoleCodesAsync()));
            report[id] = diffs.Count == 0 ? new JsonObject { ["status"] = "pass" } : new JsonObject { ["status"] = "fail", ["diff"] = new JsonArray([.. diffs.Select(d => (JsonNode)d)]) };
        }

        int Count(string status) => report.Where(kv => kv.Value!["status"]!.GetValue<string>() == status).Count();
        var summary = new JsonObject { ["pass"] = Count("pass"), ["skipped"] = Count("skipped"), ["fail"] = Count("fail"), ["total"] = report.Count };
        await File.WriteAllTextAsync(Path.Combine(AppContext.BaseDirectory, "golden-report.json"),
            new JsonObject { ["summary"] = summary, ["scenarios"] = report }.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));

        Assert.Equal(43, scenarios.Count);
        Assert.Equal(scenarios.Select(s => s!["id"]!.GetValue<string>()), report.Select(kv => kv.Key));   // the report lists every scenario
        Assert.True(Count("fail") == 0, string.Join("\n", report.Where(kv => kv.Value!["status"]!.GetValue<string>() == "fail").Select(kv => kv.Key + ": " + kv.Value!["diff"]!.ToJsonString())));
        foreach (var (id, r) in report.Where(kv => kv.Value!["status"]!.GetValue<string>() == "skipped"))
        {
            Assert.False(GoldenOps.Live.Contains(r!["op"]!.GetValue<string>()), $"{id} is skipped on a live op");
            Assert.DoesNotContain(r["owner"]!.GetValue<string>(), GoldenOps.LiveModules);
        }
        // a scenario whose ops are all live must pass: there is none in P1, so none may be reported anything else
        Assert.All(scenarios.Where(s => GoldenOps.FirstNotLive(s!) is null), s => Assert.Equal("pass", report[s!["id"]!.GetValue<string>()]!["status"]!.GetValue<string>()));
    }

    [Fact]
    public async Task TheClientCreatesTheScenarioCompanyThroughRoute36AndCapturesTheEmptyJournalThroughRoute34()
    {
        var companies = Companies();
        await using var host = await AuthHost.StartAsync();
        var client = await GoldenClient.SignInAsync(host);
        Assert.Equal(new DateTimeOffset(2026, 12, 10, 3, 0, 0, TimeSpan.Zero), host.Now);
        await client.CreateCompanyAsync(companies["companies"]!.AsArray().Single(c => c!["key"]!.GetValue<string>() == "vat")!);

        var journal = await client.JournalAsync();
        Assert.Empty(journal);
        Assert.Empty(GoldenComparator.Compare(JsonNode.Parse("""{ "outputs": { "journal": [] } }""")!, new JsonObject { ["journal"] = journal }, GoldenClient.RunDay));
        var roles = await client.RoleCodesAsync();
        Assert.Equal("1130", roles["AR"]);
    }

    [Fact]
    public void TheJournalCaptureTakesOneEntryPerGroupRowAndOneLinePerDetailRow()
    {
        var report = JsonNode.Parse("""
            { "rows": [
              { "level": 0, "kind": "group", "cells": { "entry": "x · เอกสาร", "date": "2026-12-10", "rule": "", "debit": "", "credit": "" } },
              { "level": 1, "kind": "row", "cells": { "entry": "1130 ลูกหนี้การค้า", "date": "", "rule": "r", "debit": "64200.00", "credit": "" } },
              { "level": 1, "kind": "row", "cells": { "entry": "4000 รายได้ · บริษัท", "date": "", "rule": "r", "debit": "", "credit": "64200.00" } },
              { "level": 0, "kind": "total", "cells": { "entry": "", "date": "", "rule": "", "debit": "64200.00", "credit": "64200.00" } } ] }
            """)!;
        var j = GoldenOps.JournalFrom(report);
        Assert.Single(j);
        Assert.Equal("2026-12-10", j[0]!["docDate"]!.GetValue<string>());
        Assert.Equal(["1130", "4000"], j[0]!["lines"]!.AsArray().Select(l => l!["accountCode"]!.GetValue<string>()));
        Assert.Equal("0.00", j[0]!["lines"]![1]!["debit"]!.GetValue<string>());
    }

    [Fact]
    public void EveryOpAndCaptureOfEveryScenarioHasAnOwner_AndTheLiveOnesBelongToALiveModule()
    {
        var scenarios = Load("scenarios.json")["scenarios"]!.AsArray();
        foreach (var s in scenarios)
        {
            Assert.NotNull(s);
            _ = GoldenOps.FirstNotLive(s);   // throws on an op with no owner
        }
        Assert.All(GoldenOps.Live, op => Assert.Contains(GoldenOps.Owner[op], GoldenOps.LiveModules));
    }
}
