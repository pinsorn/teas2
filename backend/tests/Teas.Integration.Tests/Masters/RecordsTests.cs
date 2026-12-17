using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.Integration.Tests.Harness;
using Teas.Integration.Tests.Ledger;

namespace Teas.Integration.Tests.Masters;

/// <summary>Shared by the Masters tests: a signed-in member of a fresh company and the HTTP verbs the routes need.</summary>
sealed class MastersHost(AuthHost h)
{
    public sealed record Co(Guid Company, string Token, Guid User);

    public async Task<Co> NewAsync(string role = "accountant", bool chart = false, bool vat = true)
    {
        var (company, _, _, _) = await P8.AdminAsync(h);
        if (chart) await h.Db.AsAppAsync(new ScopeState(company, null, false), (c, t) => LedgerSeed.InsertAsync(c, t, company, 2026, CancellationToken.None), commit: true);
        await h.ExecAsync("UPDATE teas.companies SET vat_registered = @v WHERE id = @c", new ScopeState(company, null, false), P8.P("v", vat), P8.P("c", company));
        var (u, token, _) = await P8.MemberAsync(h, company, role);
        return new Co(company, token, u.Id);
    }

    public async Task<Res> Send(HttpMethod m, string path, object? body, string token, string? key = null)
    {
        using var req = new HttpRequestMessage(m, "/internal/v1" + path);
        if (body is not null) req.Content = JsonContent.Create(body);
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={token}");
        if (key is not null) req.Headers.Add("Idempotency-Key", key);
        using var message = await h.Client.SendAsync(req);
        var res = new Res(message, await message.Content.ReadAsStringAsync());
        if ((int)res.Status >= 500) Assert.Fail($"{m} {path}: {(int)res.Status}\n{string.Join("\n", h.Logs.Lines.Where(l => l.Contains("Error") || l.Contains("Critical")).TakeLast(2))}");
        return res;
    }

    public Task<Res> Get(string path, string token) => Send(HttpMethod.Get, path, null, token);
    public Task<Res> Create(string kind, object body, string token, string? key = null) => Send(HttpMethod.Post, $"/records/{kind}", body, token, key ?? Guid.NewGuid().ToString());

    public async Task<Res> Update(string kind, JsonElement row, Dictionary<string, object?> over, string token, int? version = null)
    {
        var body = new Dictionary<string, object?>();
        foreach (var p in row.EnumerateObject().Where(p => p.Name is not ("id" or "version" or "active" or "inUse"))) body[p.Name] = p.Value.Clone();
        foreach (var (k, v) in over) body[k] = v;
        body["version"] = version ?? row.GetProperty("version").GetInt32();
        return await Send(HttpMethod.Put, $"/records/{kind}/{row.GetProperty("id").GetString()}", body, token);
    }

    public Task<Res> SetActive(string kind, JsonElement row, bool active, string token, int? version = null) =>
        Send(HttpMethod.Post, $"/records/{kind}/{row.GetProperty("id").GetString()}/active", new { active, version = version ?? row.GetProperty("version").GetInt32() }, token);

    public static Dictionary<string, object?> Customer(string code = "C-1", string vatStatus = "no", string entityKind = "individual", string name = "ลูกค้าทดสอบ") =>
        new() { ["entityKind"] = entityKind, ["code"] = code, ["name"] = name, ["vatStatus"] = vatStatus };

    public static Dictionary<string, object?> Item(string code = "I-1", string kind = "good") =>
        new() { ["kind"] = kind, ["code"] = code, ["name"] = "สินค้าทดสอบ", ["unit"] = "ชิ้น", ["usageSales"] = true };

    public static string Detail(Res r) => r.Json.GetProperty("detail").GetString()!;
    public static string Field(Res r, string f) => r.Json.GetProperty("fieldErrors").GetProperty(f)[0].GetString()!;
    public static void Is(HttpStatusCode status, string? code, Res r) => Assert.True(status == r.Status && (code is null || code == r.Code), $"expected {status} {code}, got {r.Status} {r.Raw}");
    public static void Invalid(Res r, string field, string text)
    {
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", r);
        Assert.Equal(text, Field(r, field));
    }
}

// SP4.2 D2 (spec 4.12, routes 1-5): customers, vendors and items over the real API host (sessions, RLS, audit, idempotency).
public sealed class RecordsTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    MastersHost M => new(H);
    static NpgsqlParameter P(string n, object? v) => P8.P(n, v);

    // ---------------------------------------------------------------- M1 / M2: the field rules (D0a)

    [Fact]
    public async Task EveryPartyFieldRuleAnswersItsThaiFieldError()
    {
        var c = await M.NewAsync();
        var empty = await M.Create("customer", new { }, c.Token);
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "record.invalid", empty);
        foreach (var (f, t) in new[] { ("entityKind", "ต้องระบุประเภทคู่ค้า"), ("code", "ต้องระบุรหัส"), ("name", "ต้องระบุชื่อ"), ("vatStatus", "ต้องระบุสถานะจดทะเบียน VAT") })
            Assert.Equal(t, MastersHost.Field(empty, f));
        var bad = MastersHost.Customer("C-2", "maybe");
        MastersHost.Invalid(await M.Create("customer", bad, c.Token), "vatStatus", "ต้องระบุสถานะจดทะเบียน VAT");   // three values only
        MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-2", "no") .With("taxId", "1234567890123"), c.Token), "taxId", "เลขประจำตัวผู้เสียภาษีไม่ถูกต้อง (ตรวจสอบหลักสุดท้าย)");
        var yes = await M.Create("customer", MastersHost.Customer("C-2", "yes"), c.Token);
        Assert.Equal("ต้องระบุเลขประจำตัวผู้เสียภาษี", MastersHost.Field(yes, "taxId"));
        Assert.Equal("ต้องระบุสาขา 5 หลัก", MastersHost.Field(yes, "branchCode"));
        Assert.Equal("ผู้ซื้อที่จดทะเบียน VAT ต้องมีที่อยู่ตามทะเบียน", MastersHost.Field(yes, "address"));
        MastersHost.Invalid(await M.Create("vendor", MastersHost.Customer("V-2", "yes"), c.Token), "address", "ผู้ขายที่จดทะเบียน VAT ต้องมีที่อยู่ตามทะเบียน");
        foreach (var term in new object[] { -1, 1.5, "x" })
            MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-3").With("paymentTermDays", term), c.Token), "paymentTermDays", "ต้องเป็นจำนวนเต็มไม่น้อยกว่า 0");
        MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-3").With("partyGroup", "vip"), c.Token), "partyGroup", "กลุ่มไม่ถูกต้อง");
        MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-3").With("defaultWhtTypeCode", "NOPE"), c.Token), "defaultWhtTypeCode", "ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้");
        MastersHost.Invalid(await M.Create("vendor", MastersHost.Customer("V-3").With("usualItemIds", new[] { Guid.NewGuid().ToString() }), c.Token), "usualItemIds", "มีสินค้าที่ไม่พบในบริษัทนี้");
        // a juristic customer needs the TIN and the branch even when not VAT-registered
        var juristic = await M.Create("customer", MastersHost.Customer("C-4", "no", "juristic"), c.Token);
        Assert.Equal("ต้องระบุเลขประจำตัวผู้เสียภาษี", MastersHost.Field(juristic, "taxId"));
        Assert.Equal("ต้องระบุสาขา 5 หลัก", MastersHost.Field(juristic, "branchCode"));
        MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-4").With("branchCode", "1234"), c.Token), "branchCode", "ต้องระบุสาขา 5 หลัก");   // a branch given is always 5 digits
    }

    [Fact]
    public async Task ThereIsNoBranchDefault_AnIndividualNoWithATaxIdAndNoBranchSaves_AYesWithOneIsRefused_AVendorKeepsItsOwnFields()
    {
        var c = await M.NewAsync();
        var tin = P8.Tin("110170000001");
        var saved = await M.Create("customer", MastersHost.Customer("C-1", "no").With("taxId", tin), c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, saved);
        Assert.False(saved.Json.TryGetProperty("branchCode", out _), saved.Raw);   // never 00000
        Assert.Equal(("no", tin, 0), (saved.Str("vatStatus"), saved.Str("taxId"), saved.Json.GetProperty("paymentTermDays").GetInt32()));
        // a branch is kept only with a taxId
        var noTin = await M.Create("customer", MastersHost.Customer("C-2", "no").With("branchCode", "00001"), c.Token);
        Assert.False(noTin.Json.TryGetProperty("branchCode", out _));
        // a registered buyer types the branch ("00000" for a head office is the user's own entry)
        var yes = await M.Create("customer", MastersHost.Customer("C-3", "yes", "juristic").With("taxId", tin).With("branchCode", "00000").With("address", "กรุงเทพฯ"), c.Token);
        Assert.Equal(("00000", "yes"), (yes.Str("branchCode"), yes.Str("vatStatus")));
        // vendor: the foreign flag, remittance bank and usual items
        var item = await M.Create("item", MastersHost.Item(), c.Token);
        var vendor = await M.Create("vendor", MastersHost.Customer("V-1", "unknown", "foreign").With("vatDRegistered", true).With("bankName", "ธนาคารต่างประเทศ").With("usualItemIds", new[] { item.Str("id") }), c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, vendor);
        Assert.True(vendor.Json.GetProperty("vatDRegistered").GetBoolean());
        Assert.Equal(item.Str("id"), vendor.Json.GetProperty("usualItemIds")[0].GetString());
        var notForeign = await M.Create("vendor", MastersHost.Customer("V-2", "no", "juristic").With("taxId", tin).With("branchCode", "00000").With("vatDRegistered", true), c.Token);
        Assert.False(notForeign.Json.GetProperty("vatDRegistered").GetBoolean());   // only a foreign vendor can be VAT-D registered
        Assert.False((await M.Create("customer", MastersHost.Customer("C-9", "no").With("bankName", "x"), c.Token)).Json.TryGetProperty("bankName", out _));   // a customer has no remittance fields
    }

    [Fact]
    public async Task APayerModeAnEWhtFlagAndATreatyRateInABodyAreNotStored_AdrTen()
    {
        var c = await M.NewAsync();
        var body = MastersHost.Customer("C-1", "no").With("whtMode", "gross-up").With("payerMode", "once").With("ewht", true).With("eWhtFlag", true).With("treatyRate", "10.00").With("id", Guid.NewGuid().ToString()).With("active", false).With("version", 99);
        var r = await M.Create("customer", body, c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, r);
        foreach (var k in new[] { "whtMode", "payerMode", "ewht", "eWhtFlag", "treatyRate" }) Assert.False(r.Json.TryGetProperty(k, out _), k + ": " + r.Raw);
        Assert.NotEqual(body["id"], r.Str("id"));   // server-owned members are the server's own
        Assert.True(r.Json.GetProperty("active").GetBoolean());
        Assert.Equal(1, r.Json.GetProperty("version").GetInt32());
        var got = await M.Get($"/records/customer/{r.Str("id")}", c.Token);
        Assert.DoesNotContain(got.Json.EnumerateObject(), p => p.Name.Contains("treaty", StringComparison.OrdinalIgnoreCase) || p.Name.Contains("wht", StringComparison.OrdinalIgnoreCase) && p.Name != "defaultWhtTypeCode");
    }

    // ---------------------------------------------------------------- code: unique, locked once used

    [Fact]
    public async Task ACodeIsUniquePerKindAndLockedOnceADocumentNamesThePartyOrTheItem()
    {
        var c = await M.NewAsync();
        var scope = new ScopeState(c.Company, null, false);
        var cust = await M.Create("customer", MastersHost.Customer("C-1"), c.Token);
        MastersHost.Invalid(await M.Create("customer", MastersHost.Customer("C-1"), c.Token), "code", "รหัสนี้ใช้แล้ว");
        MastersHost.Is(HttpStatusCode.Created, null, await M.Create("vendor", MastersHost.Customer("C-1"), c.Token));   // the code is per kind
        MastersHost.Is(HttpStatusCode.OK, null, await M.Update("customer", cust.Json, new() { ["code"] = "C-1b" }, c.Token));   // unused: it may change
        var row = (await M.Get($"/records/customer/{cust.Str("id")}", c.Token)).Json;
        Assert.False(row.GetProperty("inUse").GetBoolean());
        // an XN draft naming the party (no engine exists yet: inserted as the schema tests do)
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, status, correction_class, document_date, created_by, created_by_kind, party_id) VALUES (@c, gen_random_uuid(), 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user', @p)",
            scope, P("c", c.Company), P("p", Guid.Parse(cust.Str("id")!)));
        row = (await M.Get($"/records/customer/{cust.Str("id")}", c.Token)).Json;
        Assert.True(row.GetProperty("inUse").GetBoolean());
        MastersHost.Invalid(await M.Update("customer", row, new() { ["code"] = "C-2" }, c.Token), "code", "รหัสแก้ไม่ได้หลังจากใช้ในเอกสารแล้ว");
        MastersHost.Is(HttpStatusCode.OK, null, await M.Update("customer", row, new() { ["name"] = "ชื่อใหม่" }, c.Token));   // anything else may change

        var item = await M.Create("item", MastersHost.Item("I-1"), c.Token);
        MastersHost.Invalid(await M.Create("item", MastersHost.Item("I-1"), c.Token), "code", "รหัสนี้ใช้แล้ว");
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, status, correction_class, document_date, created_by, created_by_kind, lines) VALUES (@c, gen_random_uuid(), 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user', @l::jsonb)",
            scope, P("c", c.Company), P("l", $"[{{\"id\":\"l1\",\"itemId\":\"{item.Str("id")}\"}}]"));
        var irow = (await M.Get($"/records/item/{item.Str("id")}", c.Token)).Json;
        Assert.True(irow.GetProperty("inUse").GetBoolean());
        MastersHost.Invalid(await M.Update("item", irow, new() { ["code"] = "I-2" }, c.Token), "code", "รหัสแก้ไม่ได้หลังจากใช้ในเอกสารแล้ว");
    }

    // ---------------------------------------------------------------- items

    [Fact]
    public async Task EveryItemFieldRuleAnswersItsThaiFieldError_AndANonVatCompanyStoresEx()
    {
        var c = await M.NewAsync(chart: true);
        var cat = (await H.ScalarAsync<string>("SELECT code FROM teas.expense_categories WHERE company_id = @c ORDER BY code LIMIT 1", P("c", c.Company)))!;
        var empty = await M.Create("item", new { }, c.Token);
        foreach (var (f, t) in new[] { ("kind", "ต้องเลือกประเภท"), ("code", "ต้องระบุรหัส"), ("name", "ต้องระบุชื่อ"), ("unit", "ต้องระบุหน่วย"), ("usageSales", "ต้องเลือกอย่างน้อยหนึ่งการใช้งาน") })
            Assert.Equal(t, MastersHost.Field(empty, f));
        foreach (var price in new object[] { "-1", "1.234", "abc", -5 })
            MastersHost.Invalid(await M.Create("item", MastersHost.Item().With("unitPrice", price), c.Token), "unitPrice", "ราคาต่อหน่วยต้องเป็นตัวเลขไม่ติดลบ ทศนิยมไม่เกิน 2 ตำแหน่ง");
        MastersHost.Invalid(await M.Create("item", MastersHost.Item().With("taxCode", "S9"), c.Token), "taxCode", "รหัสภาษีไม่ถูกต้อง");
        MastersHost.Invalid(await M.Create("item", MastersHost.Item(kind: "service").With("whtTypeCode", "NOPE"), c.Token), "whtTypeCode", "ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้");
        MastersHost.Invalid(await M.Create("item", MastersHost.Item().With("usagePurchase", true).With("expenseCategory", "nope"), c.Token), "expenseCategory", "ไม่พบหมวดค่าใช้จ่ายนี้");
        var good = await M.Create("item", MastersHost.Item().With("whtTypeCode", "NOPE").With("expenseCategory", "nope"), c.Token);   // a good carries no WHT type; sales-only carries no category
        MastersHost.Is(HttpStatusCode.Created, null, good);
        Assert.Equal(("0.00", "S7", "sales", true, false), (good.Str("unitPrice"), good.Str("taxCode"), good.Str("usage"), good.Json.GetProperty("usageSales").GetBoolean(), good.Json.GetProperty("usagePurchase").GetBoolean()));
        Assert.False(good.Json.TryGetProperty("whtTypeCode", out _) || good.Json.TryGetProperty("expenseCategory", out _));
        var svc = await M.Create("item", MastersHost.Item("I-2", "service").With("unitPrice", 1500.5).With("whtTypeCode", "SVC").With("usagePurchase", true).With("expenseCategory", cat).With("taxCode", "Z0"), c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, svc);
        Assert.Equal(("1500.50", "Z0", "both", "SVC", cat), (svc.Str("unitPrice"), svc.Str("taxCode"), svc.Str("usage"), svc.Str("whtTypeCode"), svc.Str("expenseCategory")));

        var nv = await M.NewAsync(vat: false);   // a non-VAT company has no VAT code to choose: whatever arrives is ignored
        var stored = await M.Create("item", MastersHost.Item().With("taxCode", "S9"), nv.Token);
        MastersHost.Is(HttpStatusCode.Created, null, stored);
        Assert.Equal("EX", stored.Str("taxCode"));
    }

    // ---------------------------------------------------------------- idempotency, version, active, list

    [Fact]
    public async Task CreateIsIdempotent_SameKeySameRow201_AnotherBodyUnderTheKeyIs422_AMissingKeyIsRefused()
    {
        var c = await M.NewAsync();
        var key = Guid.NewGuid().ToString();
        var a = await M.Create("customer", MastersHost.Customer("C-1"), c.Token, key);
        var b = await M.Create("customer", MastersHost.Customer("C-1"), c.Token, key);
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (a.Status, b.Status));
        Assert.Equal(a.Str("id"), b.Str("id"));
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "idempotency.key_reused", await M.Create("customer", MastersHost.Customer("C-2"), c.Token, key));
        Assert.Equal(1, (await M.Get("/records/customer?active=all", c.Token)).Json.GetProperty("total").GetInt32());
        Assert.Equal(1L, await P8.AuditCount(H, c.Company, "record.customer.create"));
        Assert.True((int)(await M.Send(HttpMethod.Post, "/records/customer", MastersHost.Customer("C-3"), c.Token)).Status is >= 400 and < 500);
    }

    [Fact]
    public async Task UpdateAndActiveAreVersionChecked_AuditedOnce_AndAnInactiveRecordLeavesTheDefaultList()
    {
        var c = await M.NewAsync();
        var r = await M.Create("customer", MastersHost.Customer("C-1"), c.Token);
        var id = r.Str("id")!;
        MastersHost.Is(HttpStatusCode.Conflict, "record.version_conflict", await M.Update("customer", r.Json, new() { ["name"] = "x" }, c.Token, version: 7));
        MastersHost.Invalid(await M.Send(HttpMethod.Put, $"/records/customer/{id}", MastersHost.Customer("C-1"), c.Token), "version", "ต้องระบุเวอร์ชันของข้อมูลที่แก้ไข");
        MastersHost.Is(HttpStatusCode.NotFound, "record.not_found", await M.Send(HttpMethod.Put, $"/records/customer/{Guid.NewGuid()}", MastersHost.Customer("C-1").With("version", 1), c.Token));
        MastersHost.Is(HttpStatusCode.NotFound, "record.not_found", await M.Get("/records/customer/not-a-guid", c.Token));
        var upd = await M.Update("customer", r.Json, new() { ["name"] = "ชื่อใหม่", ["phone"] = "02" }, c.Token);
        Assert.Equal((2, "ชื่อใหม่", "02"), (upd.Json.GetProperty("version").GetInt32(), upd.Str("name"), upd.Str("phone")));
        Assert.Equal(1L, await P8.AuditCount(H, c.Company, "record.customer.update"));
        var off = await M.SetActive("customer", upd.Json, false, c.Token);
        Assert.False(off.Json.GetProperty("active").GetBoolean());
        Assert.Equal(3, off.Json.GetProperty("version").GetInt32());
        var again = await M.SetActive("customer", off.Json, false, c.Token);   // already there: no write, no audit
        Assert.Equal(3, again.Json.GetProperty("version").GetInt32());
        Assert.Equal(1L, await P8.AuditCount(H, c.Company, "record.customer.deactivate"));
        MastersHost.Is(HttpStatusCode.Conflict, "record.version_conflict", await M.SetActive("customer", off.Json, true, c.Token, version: 1));
        Assert.Empty((await M.Get("/records/customer", c.Token)).Json.GetProperty("items").EnumerateArray());
        Assert.Single((await M.Get("/records/customer?active=false", c.Token)).Json.GetProperty("items").EnumerateArray());
        Assert.Single((await M.Get("/records/customer?active=all", c.Token)).Json.GetProperty("items").EnumerateArray());
        await M.SetActive("customer", off.Json, true, c.Token);
        Assert.Equal(1L, await P8.AuditCount(H, c.Company, "record.customer.activate"));
    }

    [Fact]
    public async Task TheListIsSearchableSortedByCodeAndPagedWithATotal()
    {
        var c = await M.NewAsync();
        foreach (var code in new[] { "C-10", "C-2", "C-1" }) await M.Create("customer", MastersHost.Customer(code, name: "ลูกค้า " + code), c.Token);
        await M.Create("customer", MastersHost.Customer("Z-9", name: "อื่น").With("nameEn", "Other Co"), c.Token);
        var all = await M.Get("/records/customer?limit=2", c.Token);
        Assert.Equal(new[] { "C-1", "C-2" }, all.Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
        Assert.Equal(4, all.Json.GetProperty("total").GetInt32());
        var next = await M.Get("/records/customer?limit=2&cursor=" + Uri.EscapeDataString(all.Json.GetProperty("nextCursor").GetString()!), c.Token);
        Assert.Equal(new[] { "C-10", "Z-9" }, next.Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
        Assert.False(next.Json.TryGetProperty("nextCursor", out _));
        Assert.Single((await M.Get("/records/customer?q=other", c.Token)).Json.GetProperty("items").EnumerateArray());   // nameEn
        MastersHost.Invalid(await M.Get("/records/customer?cursor=zzz", c.Token), "cursor", "ตำแหน่งหน้าไม่ถูกต้อง");
        Assert.Empty((await M.Get("/records/vendor", c.Token)).Json.GetProperty("items").EnumerateArray());   // the kind scopes the list
    }

    // ---------------------------------------------------------------- review round 1: S2, S4, S6

    [Fact]
    public async Task S2_WithNoActiveCompanyRoutes1To9AnswerAuthForbidden_Never500()
    {
        var u = await H.CreateUserAsync();
        var token = await H.LoginAsync(u);   // signed in, a member of nothing
        foreach (var path in new[] { "/search?q=a", "/records/customer", "/records/customer/" + Guid.NewGuid(), "/parties", "/items", "/finance/bank-gl-accounts" })
            MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Get(path, token));
        MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Create("customer", MastersHost.Customer(), token));
    }

    [Fact]
    public async Task S6_ListsAreInNaturalCodeOrderAsTheMocksNumericLocaleCompare()
    {
        var c = await M.NewAsync();
        foreach (var code in new[] { "I-10", "I-2", "A-3", "I-1", "b-1", "10", "9" }) await M.Create("item", MastersHost.Item(code), c.Token);
        // localeCompare('en', numeric): digits before letters, case-insensitive letters, numbers by value
        var items = (await M.Get("/records/item?limit=100", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray();
        Assert.Equal(new[] { "9", "10", "A-3", "b-1", "I-1", "I-2", "I-10" }, items);
        Assert.Equal(items, (await M.Get("/items", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
    }

    // ---------------------------------------------------------------- kinds, rights, agents

    [Fact]
    public async Task AnUnknownKindIs404BeforeAnyRightIsChecked_AndEachKindNeedsItsOwnRight()
    {
        var c = await M.NewAsync(role: "admin");   // admin: party.read, item.read, item.manage, bank.manage; no party.manage
        foreach (var (m, p) in new[] { (HttpMethod.Get, "/records/employee"), (HttpMethod.Get, "/records/employee/" + Guid.NewGuid()), (HttpMethod.Post, "/records/employee"), (HttpMethod.Put, "/records/schedule/" + Guid.NewGuid()),
                     (HttpMethod.Post, $"/records/nonsense/{Guid.NewGuid()}/active") })
            MastersHost.Is(HttpStatusCode.NotFound, "record.kind_unknown", await M.Send(m, p, m == HttpMethod.Get ? null : new { version = 1, active = true }, c.Token, "11111111-1111-4111-8111-111111111111"));
        MastersHost.Is(HttpStatusCode.OK, null, await M.Get("/records/customer", c.Token));
        MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Create("customer", MastersHost.Customer(), c.Token));
        MastersHost.Is(HttpStatusCode.Created, null, await M.Create("item", MastersHost.Item(), c.Token));
        var op = await M.NewAsync(role: "operator");   // operator: party.read / manage, item.read; no item.manage, no bank rights
        MastersHost.Is(HttpStatusCode.Created, null, await M.Create("customer", MastersHost.Customer(), op.Token));
        MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Create("item", MastersHost.Item(), op.Token));
        MastersHost.Is(HttpStatusCode.OK, null, await M.Get("/records/bank-account", op.Token));   // bank.read yes, bank.manage no
        MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Create("bank-account", new { }, op.Token));
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected' AND command = 'record.item.create'", P("c", op.Company)));
    }

    [Fact]
    public async Task AnAgentMayReadButIsRefusedOnEveryWrite_403AgentForbiddenAction()
    {
        using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IStartupFilter>(new AgentHook())));
        var c = await M.NewAsync();
        var client = f.CreateClient();
        async Task<Res> As(HttpMethod m, string path, object? body)
        {
            using var req = new HttpRequestMessage(m, "/internal/v1" + path);
            if (body is not null) req.Content = JsonContent.Create(body);
            req.Headers.Add("x-test-agent", $"{c.User},{c.Company},{Guid.NewGuid()}");
            req.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
            if (!client.DefaultRequestHeaders.Contains(Teas.Api.Startup.BffSecretMiddleware.Header)) req.Headers.Add(Teas.Api.Startup.BffSecretMiddleware.Header, "0123456789abcdef0123456789abcdef");
            using var message = await client.SendAsync(req);
            return new Res(message, await message.Content.ReadAsStringAsync());
        }
        MastersHost.Is(HttpStatusCode.OK, null, await As(HttpMethod.Get, "/records/customer", null));   // the agent's scope holds party.read
        MastersHost.Is(HttpStatusCode.Forbidden, "agent.forbidden_action", await As(HttpMethod.Post, "/records/customer", MastersHost.Customer()));
        MastersHost.Is(HttpStatusCode.Forbidden, "agent.forbidden_action", await As(HttpMethod.Put, $"/records/customer/{Guid.NewGuid()}", new { version = 1 }));
        MastersHost.Is(HttpStatusCode.Forbidden, "agent.forbidden_action", await As(HttpMethod.Post, $"/records/customer/{Guid.NewGuid()}/active", new { version = 1, active = false }));
        Assert.Equal(0L, await P8.AuditCount(H, c.Company, "record.customer.create"));
    }

    [Fact]
    public async Task RoutesOneToFiveAreDeclaredOncePerKindWithTheirOwnRight()
    {
        var routes = H.Factory.Services.GetRequiredService<Microsoft.AspNetCore.Routing.EndpointDataSource>().Endpoints.OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>()
            .Select(e => e.Metadata.GetMetadata<Teas.Api.Routing.RouteSpec>()).OfType<Teas.Api.Routing.RouteSpec>().ToList();
        foreach (var (kind, right) in new[] { ("customer", "party"), ("vendor", "party"), ("item", "item"), ("bank-account", "bank") })
        {
            Assert.Equal($"{right}.read", routes.Single(s => s.Method == "GET" && s.Path == $"/records/{kind}").Permission);
            Assert.Equal($"{right}.manage", routes.Single(s => s.Method == "POST" && s.Path == $"/records/{kind}").Permission);
            Assert.Equal($"{right}.read", routes.Single(s => s.Method == "GET" && s.Path == $"/records/{kind}/{{id}}").Permission);
            Assert.Equal($"{right}.manage", routes.Single(s => s.Method == "PUT" && s.Path == $"/records/{kind}/{{id}}").Permission);
            Assert.Equal($"{right}.manage", routes.Single(s => s.Method == "POST" && s.Path == $"/records/{kind}/{{id}}/active").Permission);
            Assert.Equal($"record.{kind}.activate | record.{kind}.deactivate", routes.Single(s => s.Method == "POST" && s.Path == $"/records/{kind}/{{id}}/active").Audit);
        }
        await Task.CompletedTask;
    }
}

static class BodyExt
{
    public static Dictionary<string, object?> With(this Dictionary<string, object?> d, string k, object? v) { d[k] = v; return d; }
}
