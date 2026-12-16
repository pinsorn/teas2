// size-reason: one test class per route family (rules, preview, RBAC, races) plus the shared L4 helper; split when SP4.2 adds its own helpers
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.Api.Routing;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Ledger.Dimensions;
using Teas.App.Ledger.ExpenseCategories;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Rights;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>What the SP4.1 L4 test classes share: a seeded company (thai-sme chart, rules, categories, dimensions) with a signed-in accountant and admin, and real postings through the kernel.</summary>
static class L4
{
    public sealed record Co(Guid Company, string Accountant, string Admin, Guid User, Guid AdminUser);

    public static async Task<Co> NewAsync(AuthHost h)
    {
        var (company, _, adminToken, _) = await P8.AdminAsync(h);
        await h.Db.AsAppAsync(new ScopeState(company, null, false), (c, t) => LedgerSeed.InsertAsync(c, t, company, 2026, CancellationToken.None), commit: true);
        var (u, accountant, _) = await P8.MemberAsync(h, company, "accountant");
        var (admin, _, _) = await P8.MemberAsync(h, company, "admin", login: false);
        return new(company, accountant, adminToken, u.Id, admin.Id);
    }

    public static async Task<Res> Send(AuthHost h, HttpMethod m, string path, object? body, string token)
    {
        var r = await h.SendAsync(m, path, body, token);
        if ((int)r.Status >= 500) Assert.Fail($"{m} {path}: {(int)r.Status} {r.Raw}\n{string.Join("\n", h.Logs.Lines.Where(l => l.Contains("Error") || l.Contains("Critical") || l.Contains("Exception")).TakeLast(3))}");
        return r;
    }

    public static string Enc(string s) => Uri.EscapeDataString(s);

    public static void Is(HttpStatusCode status, string? code, Res r) => Assert.True((status, code) == (r.Status, r.Code), $"expected {status} {code}, got {r.Status} {r.Raw}");
    public static string Detail(Res r) => r.Json.GetProperty("detail").GetString()!;
    public static string Field(Res r, string f) => r.Json.GetProperty("fieldErrors").GetProperty(f)[0].GetString()!;

    public static TenantScope NewScope(AuthHost h, Co c, out TeasDbContext ctx)
    {
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, h.Db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        ctx = new TeasDbContext(options.Options);
        return scope;
    }

    /// <summary>A strict entry through the real kernel (own scope and transaction; <paramref name="beforeCommit"/> holds it open for a race test).</summary>
    public static async Task PostAsync(AuthHost h, Co c, IntentLine[] lines, Func<Task>? beforeCommit = null)
    {
        var scope = NewScope(h, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, h.Clock, new PostingResolver(ctx), new PeriodGate(ctx, h.Clock, []));
        await kernel.PostAsync(LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, lines), CancellationToken.None);
        if (beforeCommit is not null) await beforeCommit();
        await tx.CommitAsync();
    }

    /// <summary>Dr Cash / Cr WhtPayable (the keyless default, or the form's key): posts on the Cash and the WhtPayable control accounts.</summary>
    public static Task PostRolesAsync(AuthHost h, Co c, WhtForm? form = null, Func<Task>? beforeCommit = null) =>
        PostAsync(h, c, [new RoleLine(AccountingRole.Cash, 10000, 0, LedgerHost.NoCtx), new RoleLine(AccountingRole.WhtPayable, 0, 10000, new ResolveContext(WhtForm: form))], beforeCommit);

    /// <summary>One request through another factory (a test with its own registrations), as a signed-in member.</summary>
    public static async Task<Res> Via(HttpClient client, HttpMethod m, string path, object? body, string token)
    {
        using var req = new HttpRequestMessage(m, "/internal/v1" + path) { Content = body is null ? null : System.Net.Http.Json.JsonContent.Create(body) };
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={token}");
        using var res = await client.SendAsync(req);
        return new Res(res, await res.Content.ReadAsStringAsync());
    }

    /// <summary>A middleware that lets a request through as an agent whose owner is the header's user (x-test-agent: owner,company), as MeAndCompanyTests does.</summary>
    public sealed class AgentHook : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (http, go) =>
            {
                if (!http.Request.Headers.TryGetValue("x-test-agent", out var v)) { await go(); return; }
                var parts = v.ToString().Split(',');
                var sp = http.RequestServices;
                var audit = sp.GetRequiredService<AuditContext>();
                audit.Actor = new AuditActor("agent", Guid.NewGuid().ToString(), "Agent", parts[0], "Owner");
                audit.Client = "api";
                sp.GetRequiredService<ActorScopes>().Values = ["party.read"];
                using var _ = sp.GetRequiredService<TenantScope>().Enter(Guid.Parse(parts[1]), Guid.Parse(parts[0]));
                await go();
            });
            next(app);
        };
    }
}

// SP4.1 L4 (spec 4.4, routes 8-11): posting rules over the real API host. The rules and their texts are the mock's (records/posting-rules.ts).
public sealed class PostingRulesTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    Task<L4.Co> NewAsync() => L4.NewAsync(H);
    Task<Res> Send(HttpMethod m, string path, object? body, string token) => L4.Send(H, m, path, body, token);
    Task<Res> Create(L4.Co c, string level, string? key, string role, string account) =>
        Send(HttpMethod.Post, "/settings/posting/rules", new { level, key, role, accountCode = account }, c.Accountant);
    Task<Res> Update(L4.Co c, string id, string account, int version) => Send(HttpMethod.Put, "/settings/posting/rules/" + L4.Enc(id), new { accountCode = account, version }, c.Accountant);
    Task<Res> Delete(L4.Co c, string id, int version) => Send(HttpMethod.Delete, $"/settings/posting/rules/{L4.Enc(id)}?version={version}", null, c.Accountant);
    static void Is(HttpStatusCode s, string? code, Res r) => L4.Is(s, code, r);
    static string Detail(Res r) => L4.Detail(r);

    async Task<JsonElement> RuleAsync(L4.Co c, string id) =>
        (await Send(HttpMethod.Get, "/settings/posting/rules", null, c.Accountant)).Json.GetProperty("items").EnumerateArray().First(x => x.GetProperty("id").GetString() == id).Clone();

    Task<long> RuleCount(L4.Co c) => H.ScalarAsync<long>("SELECT count(*) FROM teas.posting_rules WHERE company_id = @c", P8.P("c", c.Company));

    // ---------------------------------------------------------------- the view

    [Fact]
    public async Task TheViewIsTheMocksOrderWithRequiredOnTheKeylessDefaultsAndEveryRoleListsTheAccountsItAccepts()
    {
        var c = await NewAsync();
        var v = await Send(HttpMethod.Get, "/settings/posting/rules", null, c.Accountant);
        Assert.Equal(HttpStatusCode.OK, v.Status);
        var items = v.Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(54, items.Count);
        var order = new[] { "item", "category", "partyGroup", "docType", "default" };
        var levels = items.Select(x => Array.IndexOf(order, x.GetProperty("level").GetString())).ToList();
        Assert.Equal(levels.Order().ToList(), levels);   // level order first
        var cats = items.Where(x => x.GetProperty("level").GetString() == "category").Select(x => (x.GetProperty("key").GetString()!, x.GetProperty("role").GetString()!)).ToList();
        Assert.Equal(cats.OrderBy(x => x.Item1, StringComparer.InvariantCulture).ThenBy(x => x.Item2, StringComparer.InvariantCulture).ToList(), cats);   // then key, then role
        var ar = items.Single(x => x.GetProperty("id").GetString() == "default||AR");
        Assert.Equal(("default", "AR", "1130", true, 1), (ar.GetProperty("level").GetString(), ar.GetProperty("role").GetString(), ar.GetProperty("accountCode").GetString(), ar.GetProperty("required").GetBoolean(), ar.GetProperty("version").GetInt32()));
        Assert.False(ar.TryGetProperty("key", out _));   // absent, not null
        var keyed = items.Single(x => x.GetProperty("id").GetString() == "default|PND53|WhtPayable");
        Assert.False(keyed.GetProperty("required").GetBoolean());
        Assert.Equal("PND53", keyed.GetProperty("key").GetString());
        var roles = v.Json.GetProperty("roles").EnumerateArray().ToList();
        Assert.Equal(Enum.GetNames<AccountingRole>(), roles.Select(r => r.GetProperty("role").GetString()!));   // ACCOUNTING_ROLES order
        var arAccepts = roles.Single(r => r.GetProperty("role").GetString() == "AR");
        Assert.Equal(RoleFit.Th(AccountingRole.AR), arAccepts.GetProperty("accepts").GetString());
        var codes = arAccepts.GetProperty("accountCodes").EnumerateArray().Select(x => x.GetString()).ToList();
        Assert.Contains("1130", codes);
        Assert.DoesNotContain("1181", codes);   // another role's control account
        Assert.DoesNotContain("1000", codes);   // a header
        Assert.DoesNotContain("5110", codes);   // wrong class
        var accounts = v.Json.GetProperty("accounts").EnumerateArray().Select(x => x.GetProperty("code").GetString()!).ToList();
        Assert.Contains("5110", accounts);
        Assert.DoesNotContain("1000", accounts);
    }

    // ---------------------------------------------------------------- create

    [Fact]
    public async Task ACreateStoresTheRuleReturnsItWith201AndAuditsItsShape()
    {
        var c = await NewAsync();
        var r = await Create(c, "docType", "IV", "Revenue", "4100");
        Assert.Equal(HttpStatusCode.Created, r.Status);
        Assert.Equal(("docType|IV|Revenue", "docType", "IV", "Revenue", "4100", 1, false), (r.Str("id"), r.Str("level"), r.Str("key"), r.Str("role"), r.Str("accountCode"), r.Json.GetProperty("version").GetInt32(), r.Json.GetProperty("required").GetBoolean()));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "posting.rule.create"));
        Assert.Equal("""{"key": "IV", "role": "Revenue", "level": "docType", "accountCode": "4100"}""", await P8.AuditJson(H, c.Company, "posting.rule.create", "after"));
        Assert.Equal("Revenue:docType:IV", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'posting.rule.create'", P8.P("c", c.Company)));
        // a keyed default of a non-control role, with the mock's key forms
        Assert.Equal(HttpStatusCode.Created, (await Create(c, "default", "loss", "BankFee", "5200")).Status);
        Is(HttpStatusCode.UnprocessableEntity, "posting.duplicate", await Create(c, "docType", "IV", "Revenue", "4100"));
    }

    [Fact]
    public async Task TheDuplicateAndTheKeyRulesAnswerWithTheMocksTexts()
    {
        var c = await NewAsync();
        var dup = await Create(c, "docType", "IV", "Revenue", "4100");
        Assert.Equal(HttpStatusCode.Created, dup.Status);
        var d = await Create(c, "docType", "IV", "Revenue", "4100");
        Is(HttpStatusCode.UnprocessableEntity, "posting.duplicate", d);
        Assert.Equal("มีกฎของระดับ กุญแจ และบทบาทนี้อยู่แล้ว แก้บัญชีของกฎเดิมแทน", Detail(d));
        var before = await RuleCount(c);
        var cases = new (string Level, string? Key, string Text)[]
        {
            ("partyGroup", "bogus", "ไม่พบ bogus ในระดับนี้ของบริษัท"), ("docType", "ZZ", "ไม่พบ ZZ ในระดับนี้ของบริษัท"), ("category", "nope", "ไม่พบ nope ในระดับนี้ของบริษัท"),
            ("item", "some-item", "ไม่พบ some-item ในระดับนี้ของบริษัท"),   // no IPostingKeyDirectory registered yet (SP4.2)
            ("docType", null, "ต้องระบุกุญแจของกฎ"), ("category", "  ", "ต้องระบุกุญแจของกฎ"),
            ("default", "PND9", "กุญแจของค่าเริ่มต้นต้องเป็นแบบ ภ.ง.ด. บัญชีธนาคาร หรือ loss"),
        };
        foreach (var (level, key, text) in cases)
        {
            var r = await Create(c, level, key, "Revenue", "4100");
            Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", r);
            Assert.Equal(text, Detail(r));
        }
        Assert.Equal(before, await RuleCount(c));
        // the good key forms: a category code of the company, an asset-class key (a category-level rule key), a party group, a doc type, a WHT form
        foreach (var (level, key, role, acc) in new[] { ("category", "rent", "Revenue", "4100"), ("category", "equipment", "Revenue", "4100"), ("partyGroup", "foreign", "Revenue", "4100"), ("docType", "TI", "Revenue", "4100"), ("default", "PND3", "WhtPayable", "2131") })
            Assert.Equal(HttpStatusCode.Created, (await Create(c, level, key, role, acc)).Status);
    }

    [Fact]
    public async Task ABadLevelOrRoleIsAFieldErrorAndTheRoleChecksRefuseWithTheirOwnCodesAndTexts()
    {
        var c = await NewAsync();
        var f = await Send(HttpMethod.Post, "/settings/posting/rules", new { level = "nope", role = "Nope", accountCode = "4100" }, c.Accountant);
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", f);
        Assert.Equal("ระดับของกฎไม่ถูกต้อง", L4.Field(f, "level"));
        Assert.Equal("บทบาทบัญชีไม่ถูกต้อง", L4.Field(f, "role"));
        var missing = await Create(c, "docType", "IV", "Revenue", "9999");
        Is(HttpStatusCode.UnprocessableEntity, "posting.account_invalid", missing);
        Assert.Equal("บัญชี 9999 ไม่มีในผังบัญชี", Detail(missing));
        Assert.Equal("บัญชี 5000 เป็นบัญชีหมวด ลงรายการไม่ได้", Detail(await Create(c, "docType", "IV", "Expense", "5000")));
        var cls = await Create(c, "docType", "IV", "Revenue", "5110");
        Is(HttpStatusCode.UnprocessableEntity, "posting.class_mismatch", cls);
        Assert.StartsWith($"บทบาท Revenue ต้องใช้บัญชีหมวด{RoleFit.Th(AccountingRole.Revenue)} แต่ 5110 ", Detail(cls));
        Assert.EndsWith(" เป็นบัญชีหมวดอื่น", Detail(cls));
        var ctl = await Create(c, "docType", "IV", "Expense", "5170");   // InputVatUnclaimed's control account
        Is(HttpStatusCode.UnprocessableEntity, "posting.control_account", ctl);
        Assert.Contains("เป็นบัญชีคุมของบทบาท InputVatUnclaimed ใช้กับบทบาท Expense ไม่ได้", Detail(ctl));
        var lvl = await Create(c, "docType", "IV", "AR", "1130");
        Is(HttpStatusCode.UnprocessableEntity, "posting.control_level", lvl);
        Assert.Equal("บทบาท AR เป็นบัญชีคุม ตั้งได้เฉพาะค่าเริ่มต้นของบริษัท", Detail(lvl));
        await H.ExecAsync("UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '4120'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        Assert.Equal("บัญชี 4120 ปิดใช้งานแล้ว", Detail(await Create(c, "docType", "IV", "Revenue", "4120")));
    }

    // ---------------------------------------------------------------- update

    [Fact]
    public async Task AnUpdateRepointsTheRuleBumpsTheVersionAuditsBeforeAndAfterAndTheSameAccountWritesNothing()
    {
        var c = await NewAsync();
        var r = await Update(c, "category|rent|Expense", "5120", 1);
        Ok(r);
        Assert.Equal(("5120", 2), (r.Str("accountCode"), r.Json.GetProperty("version").GetInt32()));
        Assert.Equal("""{"key": "rent", "role": "Expense", "level": "category", "accountCode": "5110"}""", await P8.AuditJson(H, c.Company, "posting.rule.update", "before"));
        Assert.Equal("""{"key": "rent", "role": "Expense", "level": "category", "accountCode": "5120"}""", await P8.AuditJson(H, c.Company, "posting.rule.update", "after"));
        // the category and its category-level Expense rule are ONE fact
        var cats = await Send(HttpMethod.Get, "/settings/expense-categories", null, c.Accountant);
        Assert.Equal("5120", cats.Json.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("code").GetString() == "rent").GetProperty("accountCode").GetString());
        var same = await Update(c, "category|rent|Expense", "5120", 2);
        Ok(same);
        Assert.Equal(2, same.Json.GetProperty("version").GetInt32());
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "posting.rule.update"));   // no write, no audit
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Update(c, "category|rent|Expense", "5130", 1));
        Is(HttpStatusCode.NotFound, "posting.rule_not_found", await Update(c, "docType|IV|Revenue", "4100", 1));
        Is(HttpStatusCode.NotFound, "posting.rule_not_found", await Update(c, "garbage", "4100", 1));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Put, "/settings/posting/rules/" + L4.Enc("category|rent|Expense"), new { accountCode = "5130" }, c.Accountant));   // no version
        Is(HttpStatusCode.UnprocessableEntity, "posting.class_mismatch", await Update(c, "category|rent|Expense", "4100", 2));
    }

    static void Ok(Res r) => Assert.True(r.Status == HttpStatusCode.OK, r.Raw);

    // ---------------------------------------------------------------- ST2 / ST2b / ST2c: the control roles

    [Fact]
    public async Task AControlRoleRuleCannotBeRepointedOrDeletedOnceItsAccountHoldsPostingsWithTheNewText()
    {
        var c = await NewAsync();
        Ok(await Update(c, "default||Cash", "1121", 1));   // not posted yet: allowed
        Ok(await Update(c, "default||Cash", "1120", 2));
        await L4.PostRolesAsync(H, c);   // Dr 1120 Cash, Cr 2131 WhtPayable
        var expected = (string role, string code) => $"เปลี่ยนหรือลบกฎของบทบาท {role} ไม่ได้ เพราะบัญชี {code} มีรายการลงบัญชีแล้ว (ทะเบียนลูกหนี้ เจ้าหนี้ และแบบภาษีอ่านยอดจากบัญชีของบทบาทนี้) การผูกบทบาทกับบัญชีถาวรเมื่อมีรายการลงบัญชีแล้ว ทางออก: เปลี่ยนชื่อบัญชีหรือแก้การจับคู่รายการตามกฎหมายได้ที่ผังบัญชี";
        var old = await Update(c, "default||Cash", "1121", 3);   // the OLD account is posted
        Is(HttpStatusCode.Conflict, "posting.control_in_use", old);
        Assert.Equal(expected("Cash", "1120"), Detail(old));
        var toPosted = await Update(c, "default||WhtPayable", "2132", 1);   // the keyless WhtPayable's old account 2131 is posted
        Is(HttpStatusCode.Conflict, "posting.control_in_use", toPosted);
        Assert.Equal(expected("WhtPayable", "2131"), Detail(toPosted));
        Assert.Equal("1120", (await RuleAsync(c, "default||Cash")).GetProperty("accountCode").GetString());   // nothing moved
        Assert.Equal(2, await P8.AuditCount(H, c.Company, "posting.rule.update"));
    }

    [Fact]
    public async Task AKeyedControlDefaultCreateIsRefusedWhileTheKeylessAccountHoldsPostingsAndAllowedBefore()
    {
        var c = await NewAsync();
        var fresh = await NewAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(fresh, "default", "PND3", "WhtPayable", "2131")).Status);   // nothing posted: allowed
        await L4.PostRolesAsync(H, c);
        var r = await Create(c, "default", "PND3", "WhtPayable", "2133");
        Is(HttpStatusCode.Conflict, "posting.control_in_use", r);
        Assert.Contains("บัญชี 2131 มีรายการลงบัญชีแล้ว", Detail(r));   // the KEYLESS account it would take over from
        Assert.Equal(54L, await RuleCount(c));
        var toPosted = await Create(c, "default", "PND3", "WhtPayable", "2131");   // the new rule's own account is posted
        Is(HttpStatusCode.Conflict, "posting.control_in_use", toPosted);
    }

    [Fact]
    public async Task ADeleteRefusesTheKeylessDefaultTheCategoryExpenseRuleAndAPostedControlAccountAndOtherwiseDeletes()
    {
        var c = await NewAsync();
        var d = await Delete(c, "default||AR", 1);
        Is(HttpStatusCode.Conflict, "posting.default_required", d);
        Assert.StartsWith("ลบกฎค่าเริ่มต้นของบทบาท AR ไม่ได้", Detail(d));
        Assert.Contains("ทางออก: แก้บัญชีแทนการลบ", Detail(d));
        var cat = await Delete(c, "category|rent|Expense", 1);
        Is(HttpStatusCode.Conflict, "posting.category_rule", cat);
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Delete(c, "default|PND2|WhtPayable", 7));
        Is(HttpStatusCode.NotFound, "posting.rule_not_found", await Delete(c, "docType|IV|Revenue", 1));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Delete, "/settings/posting/rules/" + L4.Enc("default|PND2|WhtPayable"), null, c.Accountant));   // no version
        await L4.PostRolesAsync(H, c, WhtForm.PND2);   // 2135 (PND2's account) now holds a posting
        var posted = await Delete(c, "default|PND2|WhtPayable", 1);
        Is(HttpStatusCode.Conflict, "posting.control_in_use", posted);
        Assert.Contains("บัญชี 2135", Detail(posted));
        var ok = await Delete(c, "default|PND1|WhtPayable", 1);
        Assert.True(ok.Status == HttpStatusCode.OK && ok.Json.GetProperty("ok").GetBoolean(), ok.Raw);
        Assert.Equal("""{"key": "PND1", "role": "WhtPayable", "level": "default", "accountCode": "2133"}""", await P8.AuditJson(H, c.Company, "posting.rule.delete", "before"));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "posting.rule.delete"));
        // a category-level rule of a category that is gone (an asset-class key) deletes freely
        Assert.Equal(HttpStatusCode.OK, (await Delete(c, "category|vehicle|FixedAsset", 1)).Status);
    }

    // ---------------------------------------------------------------- L-I29: nothing stored moves

    [Fact]
    public async Task LI29RepointingARuleChangesNoStoredLineAndNoReportFigureAndTheNextPostingUsesTheNewAccount()
    {
        var c = await NewAsync();
        var post = () => L4.PostAsync(H, c, [new RoleLine(AccountingRole.Expense, 5000, 0, new ResolveContext(ExpenseCategory: "rent")), new RoleLine(AccountingRole.Cash, 0, 5000, LedgerHost.NoCtx)]);
        await post();
        Task<string?> Snapshot() => H.ScalarAsync<string>("""
            SELECT coalesce(string_agg(account_code || ':' || debit || ':' || credit || ':' || account_name || ':' || coalesce(rule, ''), ',' ORDER BY entry_id, line_no), '')
            FROM teas.journal_lines WHERE company_id = @c
            """, P8.P("c", c.Company));
        var lines0 = await Snapshot();
        Assert.Contains("5110:50.00:0.00", lines0);
        Ok(await Update(c, "category|rent|Expense", "5120", 1));
        Assert.Equal(lines0, await Snapshot());   // every stored line is unchanged
        await post();
        var lines1 = await Snapshot();
        Assert.Contains("5120:50.00:0.00", lines1);   // the NEXT posting uses the new account
        Assert.Contains("5110:50.00:0.00", lines1);   // and the old line is still on 5110
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_lines WHERE company_id = @c AND account_code = '5110'", P8.P("c", c.Company)));
    }

    // ---------------------------------------------------------------- the preview (route 12)

    sealed class SampleBuilder(Func<PostingPreviewRequest, PreviewSample> make) : IPostingPreviewBuilder
    {
        public DocType DocType => DocType.PB;
        public Task<PreviewSample> BuildAsync(PostingPreviewRequest request, Guid company, CancellationToken ct) => Task.FromResult(make(request));
    }

    [Fact]
    public async Task ThePreviewWithNoBuilderIs422PreviewTypeAndAnUnknownTypeToo()
    {
        var c = await NewAsync();
        foreach (var t in new[] { "PB", "TI", "NOPE", "" })
        {
            var r = await Send(HttpMethod.Post, "/settings/posting/preview", new { docType = t }, c.Accountant);
            Is(HttpStatusCode.UnprocessableEntity, "posting.preview_type", r);
            Assert.Equal("เลือกประเภทเอกสารที่ลงบัญชี", Detail(r));
        }
    }

    [Fact]
    public async Task ARegisteredBuilderPreviewsThroughTheKernelWithWinnersCarryingLevelAndKeyFromTheTraceAndWritesNothingAnywhere()
    {
        var c = await NewAsync();
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddScoped<IPostingPreviewBuilder>(_ => new SampleBuilder(r => new PreviewSample(
            LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None,
                new RoleLine(AccountingRole.Expense, 1000, 0, new ResolveContext(ExpenseCategory: r.ExpenseCategory)),
                new RoleLine(AccountingRole.Cash, 0, 1000, LedgerHost.NoCtx)), [])))));
        using var client = f.CreateClient();
        async Task<Res> Post(object body)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/settings/posting/preview") { Content = JsonContent(body) };
            req.Headers.Add("Cookie", $"{AuthHost.CookieName}={c.Accountant}");
            using var m = await client.SendAsync(req);
            return new Res(m, await m.Content.ReadAsStringAsync());
        }
        var tables = await H.ScalarAsync<string>("SELECT string_agg(t, ',' ORDER BY t) FROM (SELECT table_name t FROM information_schema.columns WHERE table_schema = 'teas' AND column_name = 'company_id' AND table_name NOT IN ('audit_log')) x");
        async Task<string> Counts()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var t in tables!.Split(','))
                sb.Append(t).Append('=').Append(await H.ScalarAsync<long>($"SELECT count(*) FROM teas.{t} WHERE company_id = @c", P8.P("c", c.Company))).Append(';');
            return sb.ToString();
        }
        var before = await Counts();
        var auditBefore = await P8.AuditAll(H, c.Company);
        var r1 = await Post(new { docType = "PB", expenseCategory = "rent" });
        Assert.Equal(HttpStatusCode.OK, r1.Status);
        var winners = r1.Json.GetProperty("winners").EnumerateArray().ToList();
        Assert.Equal(["Expense", "Cash"], winners.Select(w => w.GetProperty("role").GetString()!));
        var w0 = winners[0];
        Assert.Equal(("5110", "ค่าเช่า", "category", "rent"), (w0.GetProperty("accountCode").GetString(), w0.GetProperty("accountName").GetString(), w0.GetProperty("level").GetString(), w0.GetProperty("key").GetString()));
        Assert.NotEmpty(w0.GetProperty("rule").GetString()!);
        var w1 = winners[1];
        Assert.Equal(("1120", "default"), (w1.GetProperty("accountCode").GetString(), w1.GetProperty("level").GetString()));
        Assert.False(w1.TryGetProperty("key", out _));   // a keyless default has no key
        var entry = r1.Json.GetProperty("journal").GetProperty("entries")[0];
        Assert.Equal("original", entry.GetProperty("kind").GetString());
        Assert.Equal(["5110", "1120"], entry.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("accountCode").GetString()!));
        Assert.Empty(r1.Json.GetProperty("missing").EnumerateArray());
        // re-point the rule: the next preview explains the NEW account (the winners are the trace of the same call)
        Ok(await Update(c, "category|rent|Expense", "5120", 1));
        var r2 = await Post(new { docType = "PB", expenseCategory = "rent" });
        Assert.Equal("5120", r2.Json.GetProperty("winners")[0].GetProperty("accountCode").GetString());
        var r3 = await Post(new { docType = "PB", expenseCategory = "not-a-category" });   // falls through to the default: level default
        Assert.Equal(("5100", "default"), (r3.Json.GetProperty("winners")[0].GetProperty("accountCode").GetString(), r3.Json.GetProperty("winners")[0].GetProperty("level").GetString()));
        Assert.Equal(before, await Counts());   // no row anywhere
        Assert.Equal(auditBefore + 1, await P8.AuditAll(H, c.Company));   // only the re-point above (the previews audit nothing)
    }

    static HttpContent JsonContent(object body) => System.Net.Http.Json.JsonContent.Create(body);

    [Fact]
    public async Task ASampleThatDoesNotResolveReturnsItsReasonInMissingInsteadOfFailing()
    {
        var c = await NewAsync();
        await H.ExecAsync("DELETE FROM teas.posting_rules WHERE company_id = @c AND level = 'default' AND key IS NULL AND role = 'Cash'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddScoped<IPostingPreviewBuilder>(_ => new SampleBuilder(_ =>
            new PreviewSample(LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, new RoleLine(AccountingRole.Cash, 1000, 0, LedgerHost.NoCtx), new RoleLine(AccountingRole.Revenue, 0, 1000, LedgerHost.NoCtx)), [])))));
        using var client = f.CreateClient();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/settings/posting/preview") { Content = JsonContent(new { docType = "PB" }) };
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={c.Accountant}");
        using var m = await client.SendAsync(req);
        var r = new Res(m, await m.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, r.Status);
        Assert.Empty(r.Json.GetProperty("winners").EnumerateArray());
        Assert.Single(r.Json.GetProperty("missing").EnumerateArray());
    }

    // ---------------------------------------------------------------- RBAC, agents, audit, declared surface

    [Fact]
    public async Task EveryPostingRoute_IsRefused403ToARoleWithoutItsRightAndOnlyTheAccountantHoldsIt_WithOneRejectedRowEach()
    {
        var c = await NewAsync();
        var (_, op, _) = await P8.MemberAsync(H, c.Company, "operator");
        var admin = c.Admin;   // holds settings.manage, not ledger.posting.manage
        var calls = new (HttpMethod, string, object?)[]
        {
            (HttpMethod.Get, "/settings/posting/rules", null), (HttpMethod.Post, "/settings/posting/rules", new { level = "docType", key = "IV", role = "Revenue", accountCode = "4100" }),
            (HttpMethod.Put, "/settings/posting/rules/" + L4.Enc("category|rent|Expense"), new { accountCode = "5120", version = 1 }), (HttpMethod.Delete, "/settings/posting/rules/" + L4.Enc("default|PND1|WhtPayable") + "?version=1", null),
            (HttpMethod.Post, "/settings/posting/preview", new { docType = "PB" }),
            (HttpMethod.Post, "/settings/expense-categories", new { code = "x-new", nameTh = "ใหม่", recoverableVat = true, accountCode = "5110" }),
            (HttpMethod.Put, "/settings/expense-categories/rent", new { nameTh = "ค่าเช่า", recoverableVat = true, accountCode = "5120", version = 1 }), (HttpMethod.Delete, "/settings/expense-categories/rent?version=1", null),
        };
        var refused = 0;
        foreach (var token in new[] { op, admin })
            foreach (var (m, p, b) in calls)
            {
                var r = await Send(m, p, b, token);
                refused++;
                Assert.True((r.Status, r.Code) == (HttpStatusCode.Forbidden, "auth.forbidden") && Detail(r).Contains("ledger.posting.manage"), $"{m} {p}: {r.Raw}");
            }
        Assert.Equal(refused, await H.ScalarAsync<long>("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected'", P8.P("c", c.Company)));
        Assert.Equal(54L, await RuleCount(c));
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Get, "/settings/posting/rules", null, c.Accountant)).Status);
        // the two GETs of "any member" need no right at all
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Get, "/settings/expense-categories", null, op)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Get, "/settings/dimensions", null, op)).Status);
    }

    [Fact]
    public async Task AnAgentIsRefusedOnEveryWriteRouteOfTheTaskBeforeTheBodyIsReadAndTheTwoAnyMemberReadsAreAllowed()
    {
        var c = await NewAsync();
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IStartupFilter>(new L4.AgentHook())));
        using var client = f.CreateClient();
        async Task<Res> As(HttpMethod m, string path, string raw)
        {
            using var req = new HttpRequestMessage(m, "/internal/v1" + path) { Content = new StringContent(raw, System.Text.Encoding.UTF8, "application/json") };
            req.Headers.Add("x-test-agent", $"{c.User},{c.Company}");
            using var res = await client.SendAsync(req);
            return new Res(res, await res.Content.ReadAsStringAsync());
        }
        var routes = new (HttpMethod, string)[]
        {
            (HttpMethod.Get, "/settings/posting/rules"), (HttpMethod.Post, "/settings/posting/rules"), (HttpMethod.Put, "/settings/posting/rules/x"), (HttpMethod.Delete, "/settings/posting/rules/x?version=1"),
            (HttpMethod.Post, "/settings/posting/preview"), (HttpMethod.Post, "/settings/expense-categories"), (HttpMethod.Put, "/settings/expense-categories/rent"), (HttpMethod.Delete, "/settings/expense-categories/rent?version=1"),
            (HttpMethod.Post, "/settings/dimensions"), (HttpMethod.Put, "/settings/dimensions/department"), (HttpMethod.Delete, "/settings/dimensions/department?version=1"), (HttpMethod.Post, "/settings/dimensions/department/values"),
            (HttpMethod.Put, "/settings/dimensions/department/values/D-01"), (HttpMethod.Delete, "/settings/dimensions/department/values/D-01?version=1"), (HttpMethod.Get, "/settings/dimensions/account-rules"),
            (HttpMethod.Put, "/settings/dimensions/account-rules/5110"),
        };
        foreach (var (m, p) in routes)
        {
            var r = await As(m, p, "{ this is not json");
            Assert.True((HttpStatusCode.Forbidden, "agent.forbidden_setting") == (r.Status, r.Code), $"{m} {p}: {r.Status} {r.Raw}");   // 403, never the 422 of a bad body
        }
        Assert.Equal(routes.Length, await H.ScalarAsync<long>("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected' AND actor_kind = 'agent'", P8.P("c", c.Company)));
        Assert.Equal(54L, await RuleCount(c));
        Assert.Equal(HttpStatusCode.OK, (await As(HttpMethod.Get, "/settings/expense-categories", "")).Status);
        Assert.Equal(HttpStatusCode.OK, (await As(HttpMethod.Get, "/settings/dimensions", "")).Status);
    }

    [Fact]
    public void TheRoutesAreDeclaredAsTheSpecTableSaysAndOnlyThePreviewIsAnUnauditedPost()
    {
        var by = H.Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().Select(e => e.Metadata.GetMetadata<RouteSpec>()).OfType<RouteSpec>()
            .Where(s => s.Path.StartsWith("/settings/posting") || s.Path.StartsWith("/settings/expense-categories") || s.Path.StartsWith("/settings/dimensions")).ToDictionary(s => $"{s.Method} {s.Path}");
        Assert.Equal(18, by.Count);
        void Expect(string route, string? perm, bool agent, string conc = "none", string? audit = null)
        {
            var s = by[route];
            Assert.True(("session", perm, agent, conc, audit, false) == (s.Auth, s.Permission, s.Agent, s.Concurrency, s.Audit, s.IdempotencyRequired), route);
            Assert.Null(RouteDeclaration.Problem(s));
            Assert.Null(RouteDeclaration.AuditProblem(s));
        }
        const string P = "ledger.posting.manage", S = "settings.manage";
        Expect("GET /settings/posting/rules", P, false); Expect("POST /settings/posting/rules", P, false, audit: "posting.rule.create");
        Expect("PUT /settings/posting/rules/{id}", P, false, "version-body", "posting.rule.update"); Expect("DELETE /settings/posting/rules/{id}", P, false, "version-query", "posting.rule.delete");
        Expect("POST /settings/posting/preview", P, false);
        Expect("GET /settings/expense-categories", null, true); Expect("POST /settings/expense-categories", P, false, audit: "category.create");
        Expect("PUT /settings/expense-categories/{code}", P, false, "version-body", "category.update"); Expect("DELETE /settings/expense-categories/{code}", P, false, "version-query", "category.delete");
        Expect("GET /settings/dimensions", null, true); Expect("POST /settings/dimensions", S, false, audit: "dimension.type.create");
        Expect("PUT /settings/dimensions/{key}", S, false, "version-body", "dimension.type.update"); Expect("DELETE /settings/dimensions/{key}", S, false, "version-query", "dimension.type.delete");
        Expect("POST /settings/dimensions/{key}/values", S, false, audit: "dimension.value.create"); Expect("PUT /settings/dimensions/{key}/values/{code}", S, false, "version-body", "dimension.value.update");
        Expect("DELETE /settings/dimensions/{key}/values/{code}", S, false, "version-query", "dimension.value.delete");
        Expect("GET /settings/dimensions/account-rules", S, false); Expect("PUT /settings/dimensions/account-rules/{code}", S, false, "version-body", "dimension.rules.update");
        Assert.Contains("POST /settings/posting/preview", RouteDeclaration.NotAudited);
    }

    // ---------------------------------------------------------------- review round: the posting-config lock, the NEW-account side, registered fakes

    [Fact]
    public async Task AFirstPostingInFlightHoldsTheConfigLockSharedSoARepointWaitsAndThenEndsInControlInUse()
    {
        var c = await NewAsync();
        var inserted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var posting = Task.Run(() => L4.PostRolesAsync(H, c, null, async () => { inserted.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(30)); }));   // Cr 2131, uncommitted
        try
        {
            await inserted.Task.WaitAsync(TimeSpan.FromSeconds(30));
            var repoint = Update(c, "default||WhtPayable", "2132", 1);
            await Task.Delay(1000);
            Assert.False(repoint.IsCompleted, "the re-point must wait for the in-flight posting (the posting holds the posting-config lock shared)");
            release.SetResult();
            await posting;
            var r = await repoint.WaitAsync(TimeSpan.FromSeconds(30));
            Is(HttpStatusCode.Conflict, "posting.control_in_use", r);
            Assert.Equal("2131", (await RuleAsync(c, "default||WhtPayable")).GetProperty("accountCode").GetString());
        }
        finally { release.TrySetResult(); }
    }

    [Fact]
    public async Task APostingStartedWhileARuleWriterHoldsTheConfigLockWaitsAndThenPostsOnTheNewAccount()
    {
        var c = await NewAsync();
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // what a rule write does: the exclusive config lock first, then the re-point (keyless WhtPayable 2131 -> 2132), uncommitted
        var writer = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            await using (var lk = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended(@k, 0))", conn, tx)) { lk.Parameters.AddWithValue("k", "posting-config:" + c.Company); await lk.ExecuteNonQueryAsync(); }
            await using (var up = new NpgsqlCommand("UPDATE teas.posting_rules SET account_id = (SELECT id FROM teas.accounts WHERE company_id = @c AND code = '2132') WHERE company_id = @c AND level = 'default' AND key IS NULL AND role = 'WhtPayable'", conn, tx))
            { up.Parameters.AddWithValue("c", c.Company); await up.ExecuteNonQueryAsync(); }
            locked.SetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return 0;
        }, commit: true);
        try
        {
            await locked.Task.WaitAsync(TimeSpan.FromSeconds(30));
            var posting = Task.Run(() => L4.PostRolesAsync(H, c));
            await Task.Delay(1000);
            Assert.False(posting.IsCompleted, "the posting must wait for the writer's exclusive config lock");
            release.SetResult();
            await writer;
            await posting.WaitAsync(TimeSpan.FromSeconds(30));
            Assert.Equal("2132", await H.ScalarAsync<string>("SELECT account_code FROM teas.journal_lines WHERE company_id = @c AND role = 'WhtPayable'", P8.P("c", c.Company)));
        }
        finally { release.TrySetResult(); }
    }

    [Fact]
    public async Task TheNewAccountSideOfControlInUseIsCheckedOnAnUpdateAndOnAKeyedCreate()
    {
        var c = await NewAsync();
        await L4.PostRolesAsync(H, c, WhtForm.PND2);   // 2135 holds a posting; the keyless 2131 does not
        var up = await Update(c, "default||WhtPayable", "2135", 1);
        Is(HttpStatusCode.Conflict, "posting.control_in_use", up);
        Assert.Contains("บัญชี 2135 มีรายการลงบัญชีแล้ว", Detail(up));
        var created = await Create(c, "default", "PND3", "WhtPayable", "2135");
        Is(HttpStatusCode.Conflict, "posting.control_in_use", created);
        Assert.Contains("บัญชี 2135 มีรายการลงบัญชีแล้ว", Detail(created));
        Assert.Equal(54L, await RuleCount(c));
    }

    sealed class KeyDirectory : IPostingKeyDirectory
    {
        public Task<bool> HasItemAsync(TeasDbContext db, Guid company, string itemId, CancellationToken ct) => Task.FromResult(itemId == "ITEM-1");
        public Task<bool> HasBankAccountAsync(TeasDbContext db, Guid company, string bankAccountId, CancellationToken ct) => Task.FromResult(bankAccountId == "bank-1");
    }

    [Fact]
    public async Task ARegisteredKeyDirectoryMakesItsItemAndBankKeysValid()
    {
        var c = await NewAsync();
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IPostingKeyDirectory>(new KeyDirectory())));
        using var client = f.CreateClient();
        Task<Res> Post(string level, string key, string role, string account) => L4.Via(client, HttpMethod.Post, "/settings/posting/rules", new { level, key, role, accountCode = account }, c.Accountant);
        Assert.Equal(HttpStatusCode.Created, (await Post("item", "ITEM-1", "Revenue", "4100")).Status);
        Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", await Post("item", "ITEM-2", "Revenue", "4100"));
        Assert.Equal(HttpStatusCode.Created, (await Post("default", "bank-1", "Cash", "1121")).Status);
        Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", await Post("default", "bank-2", "Cash", "1121"));
    }

    [Fact]
    public async Task APreviewSampleThatTheKernelRefusesAsAnInvariantStaysA500WithNoInternalText()
    {
        var c = await NewAsync();
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddScoped<IPostingPreviewBuilder>(_ => new SampleBuilder(_ =>
            new PreviewSample(LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, new RoleLine(AccountingRole.Cash, 1000, 0, LedgerHost.NoCtx)), [])))));
        using var client = f.CreateClient();
        var r = await L4.Via(client, HttpMethod.Post, "/settings/posting/preview", new { docType = "PB" }, c.Accountant);
        Assert.Equal(HttpStatusCode.InternalServerError, r.Status);
        Assert.Equal("ledger.invariant", r.Code);   // the registered 500: its code and the fixed title, nothing of the sample or the kernel
        Assert.False(r.Json.TryGetProperty("detail", out _), r.Raw);
        Assert.False(r.Json.TryGetProperty("missing", out _));
    }

    // ---------------------------------------------------------------- races

    [Fact]
    public async Task ARuleCreateWaitingOnAnAccountDeactivationInFlightIsRefusedAsInactiveAndWritesNoRule()
    {
        var c = await NewAsync();
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var off = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            await using (var cmd = new NpgsqlCommand("UPDATE teas.accounts SET active = false, version = version + 1 WHERE company_id = @c AND code = '4120'", conn, tx))
            { cmd.Parameters.AddWithValue("c", c.Company); await cmd.ExecuteNonQueryAsync(); }
            locked.SetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return 0;
        }, commit: true);
        await locked.Task.WaitAsync(TimeSpan.FromSeconds(30));
        var create = Create(c, "docType", "IV", "Revenue", "4120");
        await Task.Delay(1000);
        Assert.False(create.IsCompleted, "the rule save must wait for the account's lock (it reads the account FOR SHARE)");
        release.SetResult();
        await off;
        var r = await create.WaitAsync(TimeSpan.FromSeconds(30));
        Is(HttpStatusCode.UnprocessableEntity, "posting.account_invalid", r);
        Assert.Equal("บัญชี 4120 ปิดใช้งานแล้ว", Detail(r));
        Assert.Equal(54L, await RuleCount(c));
    }

    [Fact]
    public async Task AnAccountWriteWaitingOnARuleSaveInFlightWaitsForItsShareLock()
    {
        var c = await NewAsync();
        var scope = L4.NewScope(H, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        // what the save does between its validation and its insert: the account row held FOR SHARE, uncommitted
        await using (var cmd = new NpgsqlCommand("SELECT id FROM teas.accounts WHERE company_id = @c AND code = '4100' FOR SHARE", (NpgsqlConnection)ctx.Database.GetDbConnection(), (NpgsqlTransaction)ctx.Database.CurrentTransaction!.GetDbTransaction()))
        { cmd.Parameters.AddWithValue("c", c.Company); await cmd.ExecuteScalarAsync(); }
        var deactivate = Send(HttpMethod.Post, $"/records/account/{await AccountId(c, "4100")}/active", new { active = false, version = 1 }, c.Accountant);
        await Task.Delay(1000);
        Assert.False(deactivate.IsCompleted, "the account write must wait for the rule save's FOR SHARE");
        await tx.RollbackAsync();
        var r = await deactivate.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True(r.Status is HttpStatusCode.OK or HttpStatusCode.Conflict, r.Raw);
    }

    async Task<string> AccountId(L4.Co c, string code) => (await H.ScalarAsync<Guid>("SELECT id FROM teas.accounts WHERE company_id = @c AND code = @k", P8.P("c", c.Company), P8.P("k", code))).ToString();

    [Fact]
    public async Task TwoConcurrentCreatesOfTheSameRuleLeaveOneRuleAndAnswer201AndDuplicate()
    {
        var c = await NewAsync();
        var results = await Task.WhenAll(Create(c, "docType", "IV", "Revenue", "4100"), Create(c, "docType", "IV", "Revenue", "4100"), Create(c, "docType", "IV", "Revenue", "4100"));
        Assert.Equal(1, results.Count(r => r.Status == HttpStatusCode.Created));
        Assert.Equal(2, results.Count(r => r.Code == "posting.duplicate"));
        Assert.Equal(55L, await RuleCount(c));
    }
}
