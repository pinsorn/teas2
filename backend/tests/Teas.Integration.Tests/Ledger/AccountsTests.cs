using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.Api.Routing;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Ledger.Accounts;
using Teas.App.Platform;
using Teas.Domain.Ledger;
using Teas.Domain.Platform;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L3 (spec 4.5, 5.3 routes 1-7, 7): the chart of accounts over the real API host (sessions, RLS, the kernel for "used" accounts).
public sealed partial class AccountsTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    static NpgsqlParameter P(string n, object? v) => P8.P(n, v);
    sealed record Co(Guid Company, string Token, Guid User);

    /// <summary>A company with the thai-sme chart (the initializer's own routine) and a signed-in accountant (holds every ledger code).</summary>
    async Task<Co> NewAsync(string role = "accountant")
    {
        var (company, _, _, _) = await P8.AdminAsync(H);
        await H.Db.AsAppAsync(new ScopeState(company, null, false), (c, t) => LedgerSeed.InsertAsync(c, t, company, 2026, CancellationToken.None), commit: true);
        var (u, token, _) = await P8.MemberAsync(H, company, role);
        return new Co(company, token, u.Id);
    }

    async Task<Res> Send(HttpMethod m, string path, object? body, string token, string? key = null)
    {
        using var req = new HttpRequestMessage(m, "/internal/v1" + path);
        if (body is not null) req.Content = JsonContent.Create(body);
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={token}");
        if (key is not null) req.Headers.Add("Idempotency-Key", key);
        using var message = await H.Client.SendAsync(req);
        var res = new Res(message, await message.Content.ReadAsStringAsync());
        if ((int)res.Status >= 500) Assert.Fail($"{m} {path}: {(int)res.Status}\n{string.Join("\n", H.Logs.Lines.Where(l => l.Contains("Error") || l.Contains("Critical")).TakeLast(2))}");
        return res;
    }

    Task<Res> Get(string path, string token) => Send(HttpMethod.Get, path, null, token);
    Task<Res> Create(Co c, object body, string? key = null) => Send(HttpMethod.Post, "/records/account", body, c.Token, key ?? Guid.NewGuid().ToString());

    static object Acc(string code, string name = "บัญชีทดสอบ", string? parent = "5000", string cls = "selling-admin-expense", string sub = "expense", bool? postable = null) =>
        new Dictionary<string, object?> { ["code"] = code, ["nameTh"] = name, ["parent"] = parent, ["class"] = cls, ["subClass"] = sub, ["postable"] = postable };

    async Task<JsonElement> RowAsync(Co c, string code) =>
        (await Get($"/records/account?active=all&limit=100&q={code}", c.Token)).Json.GetProperty("items").EnumerateArray().First(x => x.GetProperty("code").GetString() == code).Clone();

    /// <summary>PUT with the row's own values (as the form sends them), the given members replaced, and the row's version.</summary>
    async Task<Res> Put(Co c, string code, Dictionary<string, object?>? over = null, int? version = null)
    {
        var row = await RowAsync(c, code);
        var body = new Dictionary<string, object?>();
        foreach (var k in new[] { "code", "nameTh", "nameEn", "parent", "postable", "class", "subClass", "dbdLine", "pnd50Box" })
            if (row.TryGetProperty(k, out var v)) body[k] = v;
        foreach (var (k, v) in over ?? []) body[k] = v;
        body["version"] = version ?? row.GetProperty("version").GetInt32();
        return await Send(HttpMethod.Put, $"/records/account/{row.GetProperty("id").GetString()}", body, c.Token);
    }

    async Task<Res> SetActive(Co c, string code, bool active, int? version = null)
    {
        var row = await RowAsync(c, code);
        return await Send(HttpMethod.Post, $"/records/account/{row.GetProperty("id").GetString()}/active", new { active, version = version ?? row.GetProperty("version").GetInt32() }, c.Token);
    }

    /// <summary>A posted entry through the real kernel (own scope, COMMIT before the scope goes): Dr <paramref name="dr"/> / Cr <paramref name="cr"/>.</summary>
    async Task PostAsync(Co c, string dr, string cr, long satang = 10000, Func<Task>? beforeCommit = null)
    {
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, H.Db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        await using var ctx = new TeasDbContext(options.Options);
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, H.Clock, new PostingResolver(ctx), new PeriodGate(ctx, H.Clock, []));
        await kernel.PostAsync(LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, new AccountLine(dr, satang, 0, "t"), new AccountLine(cr, 0, satang, "t")), CancellationToken.None);
        if (beforeCommit is not null) await beforeCommit();   // a race test holds the posting open here: lines inserted, locks held, not committed
        await tx.CommitAsync();
    }

    static string Detail(Res r) => r.Json.GetProperty("detail").GetString()!;
    static string Field(Res r, string f) => r.Json.GetProperty("fieldErrors").GetProperty(f)[0].GetString()!;
    static void Ok(Res r) => Assert.True(r.Status == HttpStatusCode.OK, r.Raw);
    static void Is(HttpStatusCode status, string? code, Res r) => Assert.True((status, code) == (r.Status, r.Code), $"expected {status} {code}, got {r.Status} {r.Raw}");

    /// <summary>A used account (5190, an expense) and its counter account (4291): both new, nothing maps them.</summary>
    async Task<Co> UsedAsync()
    {
        var c = await NewAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5190", "ค่าทดสอบ"))).Status);
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("4291", "รายได้ทดสอบ", "4000", "other-income", "other-income"))).Status);
        await PostAsync(c, "5190", "4291");
        return c;
    }

    // ---------------------------------------------------------------- routes 1-2: read

    [Fact]
    public async Task TheListIsNumericByCodeActiveOnlyByDefaultPagedWithATotalAndSearchable()
    {
        var c = await NewAsync();
        var all = await Get("/records/account?limit=100", c.Token);
        Assert.Equal(HttpStatusCode.OK, all.Status);
        var items = all.Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(69, all.Json.GetProperty("total").GetInt32());
        Assert.Equal(69, items.Count);
        Assert.False(all.Json.TryGetProperty("nextCursor", out _));
        var codes = items.Select(x => x.GetProperty("code").GetString()!).ToList();
        Assert.Equal(codes.OrderBy(long.Parse).ToList(), codes);
        var row = items.First(x => x.GetProperty("code").GetString() == "5110");
        Assert.True(Guid.TryParse(row.GetProperty("id").GetString(), out _));
        Assert.Equal((1, true, false, false, "5000", "selling-admin-expense", "expense"),
            (row.GetProperty("version").GetInt32(), row.GetProperty("active").GetBoolean(), row.GetProperty("inUse").GetBoolean(), row.GetProperty("postable").GetBoolean() ? false : true,
             row.GetProperty("parent").GetString(), row.GetProperty("class").GetString(), row.GetProperty("subClass").GetString()));
        Assert.Equal(row.GetProperty("nameTh").GetString(), row.GetProperty("name").GetString());
        Assert.False(items.First(x => x.GetProperty("code").GetString() == "1000").TryGetProperty("parent", out _));   // absent, not null
        Assert.False(items.First(x => x.GetProperty("code").GetString() == "1000").GetProperty("postable").GetBoolean());

        var p1 = await Get("/records/account?limit=30", c.Token);
        var p2 = await Get("/records/account?limit=30&cursor=" + Uri.EscapeDataString(p1.Str("nextCursor")!), c.Token);
        var p3 = await Get("/records/account?limit=30&cursor=" + Uri.EscapeDataString(p2.Str("nextCursor")!), c.Token);
        Assert.Equal([30, 30, 9], new[] { p1, p2, p3 }.Select(p => p.Json.GetProperty("items").GetArrayLength()));
        Assert.False(p3.Json.TryGetProperty("nextCursor", out _));
        Assert.Equal(codes, new[] { p1, p2, p3 }.SelectMany(p => p.Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()!)));

        Assert.Equal(["1130"], (await Get("/records/account?limit=100&q=" + Uri.EscapeDataString("ลูกหนี้"), c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).Where(x => x == "1130"));
        await SetActive(c, "2120", false);
        Assert.Equal(68, (await Get("/records/account?limit=100", c.Token)).Json.GetProperty("total").GetInt32());
        Assert.Equal(69, (await Get("/records/account?limit=100&active=all", c.Token)).Json.GetProperty("total").GetInt32());
        Assert.Equal(["2120"], (await Get("/records/account?limit=100&active=false", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task OneAccountByIdAndAnUnknownMalformedOrForeignIdIs404()
    {
        var c = await NewAsync();
        var other = await NewAsync();
        var id = (await RowAsync(c, "5110")).GetProperty("id").GetString()!;
        var one = await Get("/records/account/" + id, c.Token);
        Assert.Equal((HttpStatusCode.OK, "5110"), (one.Status, one.Str("code")));
        Is(HttpStatusCode.NotFound, "record.not_found", await Get("/records/account/" + Guid.NewGuid(), c.Token));
        Is(HttpStatusCode.NotFound, "record.not_found", await Get("/records/account/5110", c.Token));
        Is(HttpStatusCode.NotFound, "record.not_found", await Get("/records/account/" + id, other.Token));   // RLS: another company's row does not exist here
    }

    // ---------------------------------------------------------------- route 3: create

    [Fact]
    public async Task ACreateIsIdempotentAuditedAndEveryShapeRuleRefusesWithItsFieldText()
    {
        var c = await NewAsync();
        var key = Guid.NewGuid().ToString();
        var body = Acc("5190", "  ค่าทดสอบ  ");
        var made = await Create(c, body, key);
        Assert.Equal(HttpStatusCode.Created, made.Status);
        Assert.Equal(("5190", "ค่าทดสอบ", "5000", true, false, 1), (made.Str("code"), made.Str("nameTh"), made.Str("parent"), made.Json.GetProperty("postable").GetBoolean(), made.Json.GetProperty("inUse").GetBoolean(), made.Json.GetProperty("version").GetInt32()));
        var replay = await Create(c, body, key);
        Assert.Equal((HttpStatusCode.Created, made.Raw), (replay.Status, replay.Raw));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "record.account.create"));
        Assert.Equal(1, await H.ScalarAsync<long>("SELECT count(*) FROM teas.accounts WHERE company_id = @c AND code = '5190'", P("c", c.Company)));
        Is(HttpStatusCode.UnprocessableEntity, "idempotency.key_reused", await Create(c, Acc("5191"), key));
        Is(HttpStatusCode.BadRequest, "idempotency.key_required", await Send(HttpMethod.Post, "/records/account", Acc("5192"), c.Token));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.accounts WHERE company_id = @c AND code IN ('5191','5192')", P("c", c.Company)));

        var before = await P8.AuditAll(H, c.Company);
        foreach (var (field, text, bad) in new (string, string, object)[]
        {
            ("code", "รหัสบัญชีต้องเป็นตัวเลข 4–6 หลัก", Acc("12")),
            ("code", "รหัสบัญชีต้องเป็นตัวเลข 4–6 หลัก", Acc("12a4")),
            ("code", "รหัสบัญชีนี้ใช้แล้ว", Acc("1130", parent: "1100", cls: "current-asset", sub: "receivable")),
            ("nameTh", "ต้องระบุชื่อบัญชี", Acc("5191", " ")),
            ("class", "ต้องเลือกหมวดบัญชี", Acc("5191", cls: "")),
            ("class", "ต้องเลือกหมวดบัญชี", Acc("5191", cls: "nope")),
            ("subClass", "ต้องเลือกประเภทย่อย", Acc("5191", sub: "nope")),
            ("subClass", "ประเภทย่อยนี้ไม่ใช่ของหมวดบัญชีที่เลือก", Acc("5191", sub: "cash")),
            ("parent", "ไม่พบบัญชีหมวดนี้", Acc("5191", parent: "9999")),
            ("parent", "ต้องเลือกบัญชีหมวด (ไม่ใช่บัญชีที่ลงรายการได้)", Acc("5191", parent: "5110")),
            ("parent", "ย้ายไปไว้ใต้บัญชีหมวดของหมวดอื่นไม่ได้ (หมวดรายได้ ≠ หมวดค่าใช้จ่าย)", Acc("5191", parent: "4000")),
            ("parent", "บัญชีที่ลงรายการได้ต้องอยู่ใต้บัญชีหมวด", Acc("5191", parent: null)),
            ("dbdLine", "ไม่พบบรรทัดงบการเงิน (DBD) นี้", new Dictionary<string, object?> { ["code"] = "5191", ["nameTh"] = "x", ["parent"] = "5000", ["class"] = "selling-admin-expense", ["subClass"] = "expense", ["dbdLine"] = "bs-nope" }),
            ("pnd50Box", "ไม่พบช่อง ภ.ง.ด.50 นี้", new Dictionary<string, object?> { ["code"] = "5191", ["nameTh"] = "x", ["parent"] = "5000", ["class"] = "selling-admin-expense", ["subClass"] = "expense", ["pnd50Box"] = "p50-nope" }),
        })
        {
            var r = await Create(c, bad);
            Assert.True((r.Status, r.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid") && Field(r, field) == text, $"{field}: {r.Status} {r.Raw}");
        }
        var header = await Create(c, Acc("5900", "หมวดทดสอบ", null, sub: "header", postable: false));   // a header needs no parent; a body can set neither control_role nor active / version
        Assert.Equal((HttpStatusCode.Created, false), (header.Status, header.Json.GetProperty("postable").GetBoolean()));
        Assert.Equal(before + 1, await P8.AuditAll(H, c.Company));
        Assert.Null(await H.ScalarAsync<string>("SELECT control_role FROM teas.accounts WHERE company_id = @c AND code = '5190'", P("c", c.Company)));
    }

    // ---------------------------------------------------------------- route 4: update (404 -> 409 -> 422)

    [Fact]
    public async Task AnUpdateAnswers404Then409ThenTheRulesAndWritesOneAuditRowWithBeforeAndAfter()
    {
        var c = await NewAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5190"))).Status);
        var row = await RowAsync(c, "5190");
        var id = row.GetProperty("id").GetString();
        var good = new Dictionary<string, object?> { ["code"] = "5190", ["nameTh"] = "ชื่อใหม่", ["nameEn"] = "New", ["parent"] = "5000", ["class"] = "selling-admin-expense", ["subClass"] = "expense", ["version"] = 1 };
        Is(HttpStatusCode.NotFound, "record.not_found", await Send(HttpMethod.Put, "/records/account/" + Guid.NewGuid(), new Dictionary<string, object?>(good), c.Token));
        var staleAndBad = new Dictionary<string, object?>(good) { ["version"] = 9, ["nameTh"] = "" };
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Send(HttpMethod.Put, "/records/account/" + id, staleAndBad, c.Token));   // 409 before the 422 rules
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "record.account.update"));
        var bad = await Send(HttpMethod.Put, "/records/account/" + id, new Dictionary<string, object?>(good) { ["nameTh"] = "" }, c.Token);
        Assert.True((bad.Status, bad.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid") && Field(bad, "nameTh") == "ต้องระบุชื่อบัญชี", bad.Raw);

        var ok = await Send(HttpMethod.Put, "/records/account/" + id, good, c.Token);
        Assert.Equal((HttpStatusCode.OK, "ชื่อใหม่", "New", 2), (ok.Status, ok.Str("nameTh"), ok.Str("nameEn"), ok.Json.GetProperty("version").GetInt32()));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "record.account.update"));
        Assert.Contains("\"version\": 1", await P8.AuditJson(H, c.Company, "record.account.update", "before") ?? "");
        Assert.Contains("\"version\": 2", await P8.AuditJson(H, c.Company, "record.account.update", "after") ?? "");
        // a cleared field is gone, not stale
        var cleared = await Put(c, "5190", new() { ["nameEn"] = null });
        Assert.False(cleared.Json.TryGetProperty("nameEn", out _));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Put(c, "5190", null, version: 1));
    }

    [Fact]
    public async Task AUsedAccountFreezesCodeClassSubClassPostableAndTheParentClassButNotTheNameOrTheStatutoryMapping()
    {
        var c = await UsedAsync();
        Assert.True((await RowAsync(c, "5190")).GetProperty("inUse").GetBoolean());
        const string tail = " ไม่ได้ เพราะมีรายการบัญชีแล้ว (แก้ชื่อและการจับคู่งบการเงินได้ ถ้าต้องการเปลี่ยนให้เปิดบัญชีใหม่แล้วโอนยอดด้วยสมุดรายวัน)";
        async Task Frozen(string what, Dictionary<string, object?> over)
        {
            var r = await Put(c, "5190", over);
            Assert.True((r.Status, r.Code) == (HttpStatusCode.UnprocessableEntity, "account.in_use") && Detail(r) == $"แก้{what}ของบัญชี 5190{tail}", $"{what}: {r.Status} {r.Raw}");
        }
        await Frozen("รหัส", new() { ["code"] = "5191" });
        await Frozen("หมวดบัญชี", new() { ["class"] = "other-expense" });
        await Frozen("ประเภทย่อย", new() { ["subClass"] = "payroll-expense" });
        await Frozen("การลงรายการ", new() { ["postable"] = false });
        await Frozen("รหัส / หมวดบัญชี", new() { ["code"] = "5191", ["class"] = "other-expense" });
    }

    [Fact]
    public async Task AUsedAccountMovesOnlyUnderAHeaderOfItsPresentParentClass()
    {
        var c = await UsedAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5900", "หมวดค่าใช้จ่ายอื่น", null, sub: "header", postable: false))).Status);
        Ok(await Put(c, "5190", new() { ["nameTh"] = "เปลี่ยนชื่อได้", ["dbdLine"] = "pl-administrative-expenses", ["pnd50Box"] = "p50-sga-other" }));
        var same = await Put(c, "5190", new() { ["parent"] = "5900" });   // a header of the same class: allowed
        Assert.True((same.Status, same.Str("parent")) == (HttpStatusCode.OK, "5900"), same.Raw);
        var other = await Put(c, "5190", new() { ["parent"] = "1000" });
        Assert.True((other.Status, other.Code) == (HttpStatusCode.UnprocessableEntity, "account.in_use") && Detail(other).StartsWith("แก้บัญชีหมวดที่อยู่ภายใต้ (ย้ายข้ามหมวดบัญชี)ของบัญชี 5190"), other.Raw);
    }

    [Fact]
    public async Task AControlledAccountNeverChangesClassOrSubClassEvenUnusedAndUnmapped()
    {
        var c = await NewAsync();
        foreach (var (code, over) in new (string, Dictionary<string, object?>)[]
        {
            ("1171", new() { ["subClass"] = "current-asset" }),   // tax-asset: a tax control account by sub-class
            ("1123", new() { ["subClass"] = "current-asset" }),   // a bank account by sub-class
            ("1171", new() { ["class"] = "non-current-asset", ["subClass"] = "fixed-asset" }),
        })
        {
            var r = await Put(c, code, over);
            Assert.True((r.Status, r.Code) == (HttpStatusCode.UnprocessableEntity, "account.controlled") && Detail(r).StartsWith($"แก้หมวดบัญชี/ประเภทย่อยของบัญชี {code} ไม่ได้ เพราะเป็นบัญชีควบคุมที่เอกสารหรือหน้าจอเฉพาะเป็นเจ้าของ ("), $"{code}: {r.Raw}");
        }
        Ok(await Put(c, "1171", new() { ["nameTh"] = "ชื่ออื่น" }));   // the name stays free
    }

    [Fact]
    public async Task ACodeChangeIsRefusedWhileARuleOrAControlRoleClaimsItAndSubAccountsFollowAHeadersNewCode()
    {
        var c = await NewAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5191", "ถูกกฎอ้าง"))).Status);
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5192", "บทบาทควบคุม"))).Status);
        await H.ExecAsync("INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT company_id, 'category', 'x1', 'Expense', id FROM teas.accounts WHERE company_id = @c AND code = '5191'",
            new ScopeState(c.Company, null, false), P("c", c.Company));
        await H.ExecAsync("UPDATE teas.accounts SET control_role = 'VatCarryForward' WHERE company_id = @c AND code = '5192'", new ScopeState(c.Company, null, false), P("c", c.Company));
        var byRule = await Put(c, "5191", new() { ["code"] = "5199" });
        Assert.True((byRule.Status, byRule.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid")
            && Field(byRule, "code") == "เปลี่ยนรหัสไม่ได้ ถูกกำหนดในกฎการลงบัญชี “Expense” (x1) แก้ที่ ตั้งค่า → การลงบัญชี (ชี้กฎไปบัญชีอื่นก่อน)", byRule.Raw);
        var byRole = await Put(c, "5192", new() { ["code"] = "5198" });
        Assert.True((byRole.Status, byRole.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid")
            && Field(byRole, "code") == "เปลี่ยนรหัสไม่ได้ เป็นบัญชีควบคุมของบทบาท “VatCarryForward” แก้ที่ ตั้งค่า → การลงบัญชี", byRole.Raw);
        Ok(await Put(c, "5191", new() { ["nameTh"] = "ชื่อใหม่" }));

        // an unused, unclaimed header keeps its sub-accounts under it when its code changes
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5900", "หมวดย่อย", null, sub: "header", postable: false))).Status);
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5901", "ลูก", "5900"))).Status);
        var moved = await Put(c, "5900", new() { ["code"] = "5950" });
        Assert.Equal((HttpStatusCode.OK, "5950"), (moved.Status, moved.Str("code")));
        Assert.Equal("5950", (await RowAsync(c, "5901")).GetProperty("parent").GetString());
        Assert.Equal(0, (await Get("/records/account?q=5900&active=all", c.Token)).Json.GetProperty("items").GetArrayLength());   // the old code is gone
    }

    [Fact]
    public async Task AHeaderWithSubAccountsStaysAHeaderOfItsGroupAndRenamingHeader1100KeepsTheCashAndBankAccountsListed()
    {
        var c = await NewAsync();
        var post = await Put(c, "1100", new() { ["postable"] = true });
        Assert.True((post.Status, post.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid") && Field(post, "postable") == "บัญชีหมวดที่มีบัญชีย่อยเปลี่ยนเป็นบัญชีที่ลงรายการได้ไม่ได้", post.Raw);
        var group = await Put(c, "1100", new() { ["class"] = "current-liability", ["subClass"] = "current-liability", ["parent"] = "2000" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, group.Status);
        var ob = async (string q) => (await Get("/accounting/journal-accounts?for=" + q, c.Token)).Json.EnumerateArray().Select(x => x.GetProperty("code").GetString()!).ToList();
        var inline = async () => (await Get("/finance/postable-accounts", c.Token)).Json.EnumerateArray().Select(x => x.GetProperty("code").GetString()!).ToList();
        var (before, beforeJv, beforeInline) = (await ob("OB"), await ob("JV"), await inline());
        var renamed = await Put(c, "1100", new() { ["code"] = "1105", ["nameTh"] = "สินทรัพย์หมุนเวียนอื่น (เปลี่ยนชื่อ)" });   // the CODE moves, not only the name
        Assert.Equal(HttpStatusCode.OK, renamed.Status);
        Assert.Equal("1105", (await Get("/records/account/" + (await RowAsync(c, "1105")).GetProperty("id").GetString(), c.Token)).Str("code"));
        Assert.Equal(before, await ob("OB"));
        Assert.Equal(beforeJv, await ob("JV"));
        Assert.Equal(beforeInline, await inline());
        Assert.Contains("1121", before);   // the bank accounts are found by their sub-class, never by the header's code or name (L-F8)
        Assert.Contains("1110", before);
    }

    // ---------------------------------------------------------------- route 5: activate / deactivate

    [Fact]
    public async Task DeactivateRefusesClaimsFirstThenLiveChildrenThenABalanceAndAnAlreadyThereCallWritesNothing()
    {
        var c = await UsedAsync();
        // a rule claim beats the balance the same account holds
        await H.ExecAsync("INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT company_id, 'category', 'x1', 'Expense', id FROM teas.accounts WHERE company_id = @c AND code = '5190'",
            new ScopeState(c.Company, null, false), P("c", c.Company));
        var mapped = await SetActive(c, "5190", false);
        Assert.True((mapped.Status, mapped.Code) == (HttpStatusCode.Conflict, "account.mapped")
            && Detail(mapped) == "ปิดใช้งานบัญชี 5190 ค่าทดสอบ ไม่ได้: ถูกกำหนดในกฎการลงบัญชี “Expense” (x1) แก้ที่ ตั้งค่า → การลงบัญชี (ชี้กฎไปบัญชีอื่นก่อน)", mapped.Raw);
        await H.ExecAsync("DELETE FROM teas.posting_rules WHERE company_id = @c AND key = 'x1'", new ScopeState(c.Company, null, false), P("c", c.Company));
        // children
        var kids = await SetActive(c, "5000", false);
        Assert.True((kids.Status, kids.Code) == (HttpStatusCode.Conflict, "account.has_children") && Detail(kids).StartsWith("ปิดใช้งานบัญชี 5000 ") && Detail(kids).Contains("ยังมีบัญชีย่อยที่ใช้งานอยู่ ") && Detail(kids).EndsWith(" ย้ายหรือปิดบัญชีย่อยก่อน"), kids.Raw);
        // a balance on a plain account: the exit is a journal voucher
        var plain = await SetActive(c, "5190", false);
        Assert.True((plain.Status, plain.Code) == (HttpStatusCode.Conflict, "account.has_balance")
            && Detail(plain) == "ปิดใช้งานบัญชี 5190 ค่าทดสอบ ไม่ได้: ยังมียอดคงเหลือ 100.00 บาท (เดบิต) โอนยอดออกด้วยสมุดรายวัน", plain.Raw);
        // a balance on a CONTROLLED account: the exit names its owner
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("1139", "ลูกหนี้ย่อย", "1100", "current-asset", "receivable"))).Status);
        await PostAsync(c, "4291", "1139", 2500);
        var controlled = await SetActive(c, "1139", false);
        Assert.True((controlled.Status, controlled.Code) == (HttpStatusCode.Conflict, "account.has_balance")
            && Detail(controlled) == "ปิดใช้งานบัญชี 1139 ลูกหนี้ย่อย ไม่ได้: ยังมียอดคงเหลือ 25.00 บาท (เครดิต) ล้างยอดที่ต้นทาง: บัญชีลูกหนี้/เงินรับล่วงหน้า ใช้ใบเสร็จรับเงิน (RC)", controlled.Raw);

        // zero balance (a used account with a reversing entry): off, then on again; a repeated call writes nothing
        await PostAsync(c, "4291", "5190");
        var off = await SetActive(c, "5190", false);
        Assert.Equal((HttpStatusCode.OK, false, 2), (off.Status, off.Json.GetProperty("active").GetBoolean(), off.Json.GetProperty("version").GetInt32()));
        var again = await SetActive(c, "5190", false);
        Assert.Equal((HttpStatusCode.OK, 2), (again.Status, again.Json.GetProperty("version").GetInt32()));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "record.account.deactivate"));
        var on = await SetActive(c, "5190", true);
        Assert.Equal((HttpStatusCode.OK, true, 3), (on.Status, on.Json.GetProperty("active").GetBoolean(), on.Json.GetProperty("version").GetInt32()));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "record.account.activate"));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await SetActive(c, "5190", false, version: 1));
        var id = (await RowAsync(c, "5190")).GetProperty("id").GetString();
        Is(HttpStatusCode.NotFound, "record.not_found", await Send(HttpMethod.Post, $"/records/account/{Guid.NewGuid()}/active", new { active = false, version = 1 }, c.Token));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Send(HttpMethod.Post, $"/records/account/{id}/active", new { version = 3 }, c.Token)).Status);
    }

    // ---------------------------------------------------------------- routes 6-7: the pickers

    async Task<List<(string Code, string Name, string Class)>> Picker(string path, string token) =>
        [.. (await Get(path, token)).Json.EnumerateArray().Select(x => (x.GetProperty("code").GetString()!, x.GetProperty("nameTh").GetString()!, x.GetProperty("class").GetString()!))];

    /// <summary>Every account's ControlExit by the domain rule, the roles taken from the stored chart and rules.</summary>
    async Task<List<(AccountFacts A, string? Jv, string? Inline)>> ExitsAsync(Co c) => await H.Db.AsAppAsync(new ScopeState(c.Company, null, false), async (conn, tx) =>
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT a.id, a.code, a.name_th, a.class, a.sub_class, a.control_role, a.postable, a.active,
                   coalesce((SELECT array_agg(r.role) FROM teas.posting_rules r WHERE r.company_id = a.company_id AND r.account_id = a.id), '{}')
            FROM teas.accounts a ORDER BY a.code
            """, conn, tx);
        var list = new List<(AccountFacts, string?, string?)>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            var a = new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7));
            var roles = r.GetFieldValue<string[]>(8).Select(Enum.Parse<AccountingRole>).ToList();
            if (a.ControlRole is not null) roles.Add(Enum.Parse<AccountingRole>(a.ControlRole));
            list.Add((a, ControlExit.Of(a, roles, ManualScope.Jv), ControlExit.Of(a, roles, ManualScope.Inline)));
        }
        return list;
    });

    [Fact]
    public async Task TheJournalPickerLeavesOutEveryJvControlledAccountAndTheObPickerOnlyTheSystemOnes()
    {
        var c = await NewAsync();
        await SetActive(c, "2120", false);
        var exits = await ExitsAsync(c);
        var jv = (await Picker("/accounting/journal-accounts?for=JV", c.Token)).Select(x => x.Code).ToList();
        Assert.Equal(exits.Where(e => e.A.Postable && e.A.Code != "2120" && e.Jv is null).Select(e => e.A.Code), jv);
        foreach (var owned in new[] { "1130", "2160", "3300", "3900", "1121", "1210", "1181", "2155" }) Assert.DoesNotContain(owned, jv);
        Assert.Contains("5110", jv);
        Assert.DoesNotContain("1100", jv);   // a header
        Assert.DoesNotContain("2120", jv);   // inactive
        Assert.Equal(jv, (await Picker("/accounting/journal-accounts", c.Token)).Select(x => x.Code));   // no `for` = JV
        var ob = (await Picker("/accounting/journal-accounts?for=OB", c.Token)).Select(x => x.Code).ToList();
        Assert.DoesNotContain("3300", ob);
        Assert.DoesNotContain("3900", ob);
        Assert.Contains("1130", ob);
        Assert.Equal(exits.Where(e => e.A.Postable && e.A.Active && e.A.Code != "2120" && e.A.SubClass is not ("opening" or "current-year")).Select(e => e.A.Code), ob);
        var first = (await Picker("/accounting/journal-accounts?for=OB", c.Token))[0];
        Assert.Equal(("1110", "current-asset"), (first.Code, first.Class));
        Assert.False(string.IsNullOrEmpty(first.Name));
    }

    [Fact]
    public async Task TheInlinePickerLeavesOutEveryInlineControlledAccount()
    {
        var c = await NewAsync();
        var exits = await ExitsAsync(c);
        var inline = (await Picker("/finance/postable-accounts", c.Token)).Select(x => x.Code).ToList();
        Assert.Equal(exits.Where(e => e.A.Postable && e.A.Active && e.Inline is null).Select(e => e.A.Code), inline);
        Assert.Contains("5110", inline);
        foreach (var owned in new[] { "1130", "2110", "1120", "1121", "3200", "1180" }) Assert.DoesNotContain(owned, inline);
    }

    // ---------------------------------------------------------------- RBAC, agents, the declared surface

    [Fact]
    public async Task EveryAccountRouteIsRefusedWith403ForARoleWithoutItsPermissionAndLeavesOneRejectedRowEach()
    {
        var c = await NewAsync();
        var (_, op, _) = await P8.MemberAsync(H, c.Company, "operator");
        var (_, admin, _) = await P8.MemberAsync(H, c.Company, "admin");
        var jvOnly = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "JV เท่านั้น", "doc.JV.create")).ToString())).token;
        var obOnly = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "OB เท่านั้น", "doc.OB.create")).ToString())).token;
        var reader = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "อ่านบัญชี", "ledger.read", "bank.reconcile")).ToString())).token;
        var id = (await RowAsync(c, "5110")).GetProperty("id").GetString();
        var read = new (HttpMethod, string)[] { (HttpMethod.Get, "/records/account"), (HttpMethod.Get, $"/records/account/{id}") };
        var write = new (HttpMethod, string, object)[]
        {
            (HttpMethod.Post, "/records/account", Acc("5199")), (HttpMethod.Put, $"/records/account/{id}", new { version = 1 }), (HttpMethod.Post, $"/records/account/{id}/active", new { active = false, version = 1 }),
        };
        var refused = 0;
        async Task Refuse(Res r, string perm) { refused++; Assert.True((r.Status, r.Code) == (HttpStatusCode.Forbidden, "auth.forbidden") && Detail(r).Contains(perm), r.Raw); }
        foreach (var token in new[] { op, admin, jvOnly, obOnly, reader })
            foreach (var (m, p, b) in write) await Refuse(await Send(m, p, b, token, m == HttpMethod.Post ? Guid.NewGuid().ToString() : null), "ledger.coa.manage");
        foreach (var token in new[] { op, admin, jvOnly, obOnly })
            foreach (var (m, p) in read) await Refuse(await Send(m, p, null, token), "ledger.read");
        foreach (var (m, p) in read) Assert.Equal(HttpStatusCode.OK, (await Send(m, p, null, reader)).Status);
        // route 6: the permission follows ?for=
        Assert.Equal(HttpStatusCode.OK, (await Get("/accounting/journal-accounts", jvOnly)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Get("/accounting/journal-accounts?for=JV", jvOnly)).Status);
        await Refuse(await Get("/accounting/journal-accounts?for=OB", jvOnly), "doc.OB.create");
        Assert.Equal(HttpStatusCode.OK, (await Get("/accounting/journal-accounts?for=OB", obOnly)).Status);
        await Refuse(await Get("/accounting/journal-accounts", obOnly), "doc.JV.create");
        await Refuse(await Get("/accounting/journal-accounts", op), "doc.JV.create");
        await Refuse(await Get("/accounting/journal-accounts?for=OB", op), "doc.OB.create");
        // route 7
        Assert.Equal(HttpStatusCode.OK, (await Get("/finance/postable-accounts", reader)).Status);
        await Refuse(await Get("/finance/postable-accounts", jvOnly), "bank.reconcile");
        await Refuse(await Get("/finance/postable-accounts", op), "bank.reconcile");
        Assert.Equal(refused, await H.ScalarAsync<long>("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected'", P("c", c.Company)));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.accounts WHERE company_id = @c AND code = '5199'", P("c", c.Company)));   // no refused create wrote
    }

    [Fact]
    public void TheSevenRoutesAreDeclaredAsTheSpecTableSaysAndTheAccountWritesAreNotAgentRoutes()
    {
        var specs = H.Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Select(e => (spec: e.Metadata.GetMetadata<RouteSpec>(), alt: e.Metadata.GetMetadata<PermissionByQuery>())).Where(x => x.spec is not null)
            .Where(x => x.spec!.Path.StartsWith("/records/account") || x.spec.Path is "/accounting/journal-accounts" or "/finance/postable-accounts").ToList();
        var by = specs.ToDictionary(x => $"{x.spec!.Method} {x.spec.Path}");
        Assert.Equal(7, by.Count);
        void Expect(string route, string perm, bool agent, string concurrency = "none", string? audit = null, bool idem = false)
        {
            var s = by[route].spec!;
            Assert.True((s.Auth, s.Permission, s.Agent, s.Concurrency, s.Audit, s.IdempotencyRequired) == ("session", perm, agent, concurrency, audit, idem), route);
            Assert.Null(RouteDeclaration.Problem(s));
            Assert.Null(RouteDeclaration.AuditProblem(s));
        }
        Expect("GET /records/account", "ledger.read", true);
        Expect("GET /records/account/{id}", "ledger.read", true);
        Expect("POST /records/account", "ledger.coa.manage", false, audit: "record.account.create", idem: true);
        Expect("PUT /records/account/{id}", "ledger.coa.manage", false, "version-body", "record.account.update");
        Expect("POST /records/account/{id}/active", "ledger.coa.manage", false, "version-body", "record.account.activate | record.account.deactivate");
        Expect("GET /accounting/journal-accounts", "doc.JV.create", true);
        Expect("GET /finance/postable-accounts", "bank.reconcile", true);
        Assert.Equal(new PermissionByQuery("for", "OB", "doc.OB.create"), by["GET /accounting/journal-accounts"].alt);
        Assert.Contains("doc.OB.create", PermissionCatalog.CodeSet);
        Assert.All(by.Where(x => x.Key != "GET /accounting/journal-accounts"), x => Assert.Null(x.Value.alt));
    }

    [Fact]
    public void TheChartVocabularyEqualsTheFrozenContract()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "global.json"))) d = d.Parent;
        var ts = File.ReadAllText(Path.Combine(d!.Parent!.FullName, "frontend", "src", "contract", "ledger.ts"));
        static List<string> Array(string ts, string name)
        {
            var from = ts[ts.IndexOf($"export const {name}", StringComparison.Ordinal)..];
            return [.. Regex.Matches(from[..from.IndexOf("] as const", StringComparison.Ordinal)], @"'([a-z0-9-]+)'").Select(m => m.Groups[1].Value)];
        }
        Assert.Equal(Array(ts, "ACCOUNT_CLASSES"), ChartVocabulary.Classes);
        Assert.Equal(Array(ts, "DBD_LINES"), ChartVocabulary.DbdLines);
        Assert.Equal(Array(ts, "PND50_BOXES"), ChartVocabulary.Pnd50Boxes);
        var sub = ts[ts.IndexOf("export const SUB_CLASS_GROUP", StringComparison.Ordinal)..];
        var pairs = Regex.Matches(sub[..sub.IndexOf("};", StringComparison.Ordinal)], @"(?:'([a-z-]+)'|\b([a-z]+)):\s*'([a-z]+)'").Select(m => (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value, m.Groups[3].Value)).ToList();
        Assert.Equal(pairs, ChartVocabulary.SubClassGroup.Select(kv => (kv.Key, kv.Value)));
    }

    // ---------------------------------------------------------------- review round 1: edges the mock pins

    [Fact]
    public async Task ALimitOfZeroIsThe25OfTheMockAndAnyCursorWeDidNotIssueIsA422()
    {
        var c = await NewAsync();
        Assert.Equal(25, (await Get("/records/account?limit=0", c.Token)).Json.GetProperty("items").GetArrayLength());
        foreach (var bad in new[] { "=====", "!!", "bm90LWEtbnVtYmVy", Convert.ToBase64String("-3"u8.ToArray()), Convert.ToBase64String("1.5"u8.ToArray()) })
        {
            var r = await Get("/records/account?cursor=" + Uri.EscapeDataString(bad), c.Token);
            Is(HttpStatusCode.UnprocessableEntity, "record.invalid", r);
        }
    }

    [Fact]
    public async Task AnotherCompanysAccountCannotBeUpdatedOrSwitchedAndTheForQueryMatchesExactlyOB()
    {
        var c = await NewAsync();
        var other = await NewAsync();
        var row = await RowAsync(c, "5110");
        var id = row.GetProperty("id").GetString();
        Is(HttpStatusCode.NotFound, "record.not_found", await Send(HttpMethod.Put, $"/records/account/{id}", new { code = "5110", nameTh = "x", parent = "5000", @class = "selling-admin-expense", subClass = "expense", version = 1 }, other.Token));
        Is(HttpStatusCode.NotFound, "record.not_found", await Send(HttpMethod.Post, $"/records/account/{id}/active", new { active = false, version = 1 }, other.Token));
        Assert.True((await RowAsync(c, "5110")).GetProperty("active").GetBoolean());
        // pinned as built: only the exact string OB is the opening-balance picker; anything else (case, a second value) is the JV picker
        var codes = async (string q) => (await Get("/accounting/journal-accounts" + q, c.Token)).Json.EnumerateArray().Select(x => x.GetProperty("code").GetString()!).ToList();
        var (jv, ob) = (await codes("?for=JV"), await codes("?for=OB"));
        Assert.NotEqual(jv, ob);
        Assert.Equal(jv, await codes("?for=ob"));
        Assert.Equal(jv, await codes("?for=OB&for=JV"));
    }
}
