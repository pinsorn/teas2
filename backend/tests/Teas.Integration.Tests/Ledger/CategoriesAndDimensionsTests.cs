// size-reason: the L4 rule, category and dimension scenarios with their races and the frozen-after-posting checks share one fixture and one set of helpers
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.App;
using Teas.App.Platform;
using Teas.Domain;
using Teas.App.Ledger;
using Teas.App.Ledger.Dimensions;
using Teas.App.Ledger.ExpenseCategories;
using Teas.App.Ledger.PostingRules;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L4 (routes 13-16): expense categories. A category and its category-level Expense rule are ONE fact (mock records/expense-categories.ts).
public sealed class ExpenseCategoriesTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    Task<Res> Send(HttpMethod m, string path, object? body, string token) => L4.Send(H, m, path, body, token);
    static void Is(HttpStatusCode s, string? code, Res r) => L4.Is(s, code, r);

    static Dictionary<string, object?> Body(string code, string name = "หมวดทดสอบ", string? account = "5110", bool recoverable = true, bool? capex = null, string? assetClass = null, string? parent = null, string? wht = null, bool? active = null) =>
        new() { ["code"] = code, ["nameTh"] = name, ["accountCode"] = account, ["recoverableVat"] = recoverable, ["capex"] = capex, ["assetClass"] = assetClass, ["parent"] = parent, ["defaultWhtType"] = wht, ["active"] = active };

    Task<Res> Create(L4.Co c, Dictionary<string, object?> b) => Send(HttpMethod.Post, "/settings/expense-categories", b, c.Accountant);
    Task<Res> Put(L4.Co c, string code, Dictionary<string, object?> b, int version) { var x = new Dictionary<string, object?>(b) { ["version"] = version }; x.Remove("code"); return Send(HttpMethod.Put, "/settings/expense-categories/" + code, x, c.Accountant); }
    Task<Res> Delete(L4.Co c, string code, int version) => Send(HttpMethod.Delete, $"/settings/expense-categories/{code}?version={version}", null, c.Accountant);
    async Task<JsonElement> View(L4.Co c, string code) =>
        (await Send(HttpMethod.Get, "/settings/expense-categories", null, c.Accountant)).Json.GetProperty("items").EnumerateArray().First(x => x.GetProperty("code").GetString() == code).Clone();
    Task<long> Rules(L4.Co c, string key) => H.ScalarAsync<long>("SELECT count(*) FROM teas.posting_rules WHERE company_id = @c AND level = 'category' AND key = @k AND role = 'Expense'", P8.P("c", c.Company), P8.P("k", key));

    [Fact]
    public async Task TheViewHasTheSeededCategoriesTheirAccountsAndTheAssetClassesOfTheFixedAssetRules()
    {
        var c = await L4.NewAsync(H);
        var v = await Send(HttpMethod.Get, "/settings/expense-categories", null, c.Accountant);
        var items = v.Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(9, items.Count);
        var rent = items.Single(x => x.GetProperty("code").GetString() == "rent");
        Assert.Equal(("ค่าเช่า", "5110", true, false, true, 1, false), (rent.GetProperty("nameTh").GetString(), rent.GetProperty("accountCode").GetString(), rent.GetProperty("recoverableVat").GetBoolean(),
            rent.GetProperty("capex").GetBoolean(), rent.GetProperty("active").GetBoolean(), rent.GetProperty("version").GetInt32(), rent.GetProperty("inUse").GetBoolean()));
        var capex = items.Single(x => x.GetProperty("code").GetString() == "capex-equipment");
        Assert.True(capex.GetProperty("capex").GetBoolean());
        Assert.Equal("equipment", capex.GetProperty("assetClass").GetString());
        Assert.False(capex.TryGetProperty("accountCode", out _));   // a capex category capitalises to its asset class: no Expense rule, no account
        Assert.Equal(["equipment", "vehicle"], v.Json.GetProperty("assetClasses").EnumerateArray().Select(x => x.GetString()!));
    }

    [Fact]
    public async Task ACreateWritesTheCategoryAndItsExpenseRuleAsOneFactAndTheCodeAndFieldsAreValidatedWithTheMocksTexts()
    {
        var c = await L4.NewAsync(H);
        var made = await Create(c, Body("software", "ซอฟต์แวร์", "5120", parent: "services"));
        Assert.Equal(HttpStatusCode.Created, made.Status);
        Assert.Equal(("software", "5120", "services", true, 1, false), (made.Str("code"), made.Str("accountCode"), made.Str("parent"), made.Json.GetProperty("active").GetBoolean(), made.Json.GetProperty("version").GetInt32(), made.Json.GetProperty("inUse").GetBoolean()));
        Assert.Equal(1, await Rules(c, "software"));   // its category-level Expense rule exists
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "category.create"));
        Assert.Equal("software", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'category.create'", P8.P("c", c.Company)));
        Assert.True((await View(c, "services")).GetProperty("inUse").GetBoolean());   // a child makes the parent "in use"
        // a capex category writes no Expense rule
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Body("machines", "เครื่องจักร", null, capex: true, assetClass: "vehicle"))).Status);
        Assert.Equal(0, await Rules(c, "machines"));
        var codeBad = await Create(c, Body("Bad Code"));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", codeBad);
        Assert.Equal("รหัสหมวดใช้ตัวอักษรอังกฤษพิมพ์เล็ก ตัวเลข และ - ไม่เกิน 30 ตัว ขึ้นต้นด้วยตัวอักษร", L4.Field(codeBad, "code"));
        Assert.Equal("รหัสหมวดนี้มีอยู่แล้ว", L4.Field(await Create(c, Body("rent")), "code"));
        var f = await Create(c, new() { ["code"] = "x1", ["nameTh"] = " ", ["recoverableVat"] = null, ["accountCode"] = null, ["parent"] = "nope", ["defaultWhtType"] = "WHT3" });
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", f);
        Assert.Equal("ต้องระบุชื่อหมวด", L4.Field(f, "nameTh"));
        Assert.Equal("ต้องระบุว่าภาษีซื้อขอคืนได้หรือไม่", L4.Field(f, "recoverableVat"));
        Assert.Equal("ต้องระบุบัญชีค่าใช้จ่าย", L4.Field(f, "accountCode"));
        Assert.Equal("ไม่พบหมวดแม่", L4.Field(f, "parent"));
        Assert.Equal("ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้", L4.Field(f, "defaultWhtType"));   // no WHT type exists until SP4.4
        Assert.Equal("ต้องเลือกประเภทสินทรัพย์ที่มีอยู่ในระบบ", L4.Field(await Create(c, Body("x2", capex: true, assetClass: "ship", account: null)), "assetClass"));
        Assert.Equal("ชื่อหมวดยาวเกิน 60 ตัวอักษร", L4.Field(await Create(c, Body("x3", new string('ก', 61))), "nameTh"));
        Is(HttpStatusCode.UnprocessableEntity, "posting.class_mismatch", await Create(c, Body("x4", account: "1120")));
        Is(HttpStatusCode.UnprocessableEntity, "posting.account_invalid", await Create(c, Body("x5", account: "9999")));
        Is(HttpStatusCode.UnprocessableEntity, "posting.control_account", await Create(c, Body("x6", account: "5170")));
    }

    [Fact]
    public async Task AnUpdateRepointsTheRuleWithTheCategoryNeverMovesTheCodeAndAWalkUpCycleIsRefused()
    {
        var c = await L4.NewAsync(H);
        var u = await Put(c, "rent", Body("rent", "ค่าเช่าสำนักงาน", "5120", recoverable: false), 1);
        Assert.True(u.Status == HttpStatusCode.OK, u.Raw);
        Assert.Equal(("ค่าเช่าสำนักงาน", "5120", false, 2), (u.Str("nameTh"), u.Str("accountCode"), u.Json.GetProperty("recoverableVat").GetBoolean(), u.Json.GetProperty("version").GetInt32()));
        var viaRule = (await Send(HttpMethod.Get, "/settings/posting/rules", null, c.Accountant)).Json.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("id").GetString() == "category|rent|Expense");
        Assert.Equal("5120", viaRule.GetProperty("accountCode").GetString());   // the rule shows the same account
        Assert.Equal(2, viaRule.GetProperty("version").GetInt32());
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Put(c, "rent", Body("rent"), 1));
        Is(HttpStatusCode.NotFound, "category.not_found", await Put(c, "nope", Body("nope"), 1));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Put, "/settings/expense-categories/rent", new { nameTh = "x", recoverableVat = true, accountCode = "5110" }, c.Accountant));   // no version
        Assert.Equal(HttpStatusCode.OK, (await Put(c, "services", Body("services", "ค่าบริการ", "5120", parent: "rent"), 1)).Status);
        var cycle = await Put(c, "rent", Body("rent", "ค่าเช่า", "5120", parent: "services"), 2);
        Is(HttpStatusCode.UnprocessableEntity, "category.cycle", cycle);
        Assert.Equal("ตั้งหมวดแม่เป็นตัวเองหรือหมวดลูกของตัวเองไม่ได้ (เป็นวงกลม)", L4.Detail(cycle));
        Is(HttpStatusCode.UnprocessableEntity, "category.cycle", await Put(c, "rent", Body("rent", "ค่าเช่า", "5120", parent: "rent"), 2));
        // capex flips drop the rule; back again writes it
        Assert.Equal(HttpStatusCode.OK, (await Put(c, "supplies", Body("supplies", "วัสดุ", null, capex: true, assetClass: "equipment"), 1)).Status);
        Assert.Equal(0, await Rules(c, "supplies"));
        Assert.Equal(HttpStatusCode.OK, (await Put(c, "supplies", Body("supplies", "วัสดุ", "5160"), 2)).Status);
        Assert.Equal(1, await Rules(c, "supplies"));
        Assert.Equal(4, await P8.AuditCount(H, c.Company, "category.update"));
    }

    [Fact]
    public async Task ADeleteRemovesTheCategoryAndItsExpenseRuleAndIsRefusedWhileAChildOrAUsageHoldsIt()
    {
        var c = await L4.NewAsync(H);
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Body("software", "ซอฟต์แวร์", "5120", parent: "services"))).Status);
        var held = await Delete(c, "services", 1);
        Is(HttpStatusCode.Conflict, "category.in_use", held);
        Assert.StartsWith("ลบหมวด ค่าบริการ ไม่ได้", L4.Detail(held));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Delete(c, "software", 9));
        Is(HttpStatusCode.NotFound, "category.not_found", await Delete(c, "nope", 1));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Delete, "/settings/expense-categories/software", null, c.Accountant));
        var ok = await Delete(c, "software", 1);
        Assert.True(ok.Status == HttpStatusCode.OK && ok.Json.GetProperty("ok").GetBoolean(), ok.Raw);
        Assert.Equal(0, await Rules(c, "software"));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "category.delete"));
        Assert.Equal(HttpStatusCode.OK, (await Delete(c, "services", 1)).Status);   // the child is gone
    }
}

// SP4.1 L4 (routes 17-25): dimensions and the account rules (mock records/dimensions.ts).
public sealed class DimensionsTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    Task<Res> Send(HttpMethod m, string path, object? body, string token) => L4.Send(H, m, path, body, token);
    static void Is(HttpStatusCode s, string? code, Res r) => L4.Is(s, code, r);

    Task<Res> View(L4.Co c) => Send(HttpMethod.Get, "/settings/dimensions", null, c.Admin);
    async Task<JsonElement> Type(L4.Co c, string key) => (await View(c)).Json.GetProperty("types").EnumerateArray().First(x => x.GetProperty("key").GetString() == key).Clone();
    Task<Res> NewType(L4.Co c, string key, string name) => Send(HttpMethod.Post, "/settings/dimensions", new { key, nameTh = name }, c.Admin);
    Task<Res> Rules(L4.Co c, string code, object rules, int version) => Send(HttpMethod.Put, "/settings/dimensions/account-rules/" + code, new { rules, version }, c.Admin);
    async Task<JsonElement> AccountRow(L4.Co c, string code) =>
        (await Send(HttpMethod.Get, "/settings/dimensions/account-rules", null, c.Admin)).Json.GetProperty("items").EnumerateArray().First(x => x.GetProperty("code").GetString() == code).Clone();

    static IntentLine[] Tagged(string account, Dictionary<string, string>? tags, long satang = 10000) =>
        [new AccountLine(account, satang, 0, "t", Dimensions: tags), new AccountLine("1120", 0, satang, "t")];

    [Fact]
    public async Task TheViewListsTheTypesAndValuesWithMaxTypesAndInUseFollowsAStoredTag()
    {
        var c = await L4.NewAsync(H);
        var v = await View(c);
        Assert.Equal(HttpStatusCode.OK, v.Status);
        Assert.Equal(4, v.Json.GetProperty("maxTypes").GetInt32());
        var types = v.Json.GetProperty("types").EnumerateArray().ToList();
        Assert.Equal(["department", "project"], types.Select(t => t.GetProperty("key").GetString()!));
        var dep = types[0];
        Assert.Equal(("แผนก", 1, false), (dep.GetProperty("nameTh").GetString(), dep.GetProperty("version").GetInt32(), dep.GetProperty("inUse").GetBoolean()));
        Assert.Equal(["D-01", "D-02", "D-03"], dep.GetProperty("values").EnumerateArray().Select(x => x.GetProperty("code").GetString()!));
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Get, "/settings/dimensions", null, c.Accountant)).Status);   // any member
        await L4.PostAsync(H, c, Tagged("5200", new() { ["department"] = "D-01" }));
        var after = await Type(c, "department");
        Assert.True(after.GetProperty("inUse").GetBoolean());
        var vals = after.GetProperty("values").EnumerateArray().ToDictionary(x => x.GetProperty("code").GetString()!, x => x.GetProperty("inUse").GetBoolean());
        Assert.Equal((true, false), (vals["D-01"], vals["D-02"]));
        Assert.False((await Type(c, "project")).GetProperty("inUse").GetBoolean());
    }

    [Fact]
    public async Task TypeRulesCreateUpdateAndTheCapOfFourWithTheMocksTexts()
    {
        var c = await L4.NewAsync(H);
        var made = await NewType(c, "region", "ภาค");
        Assert.Equal(HttpStatusCode.Created, made.Status);
        Assert.Equal(("region", "ภาค", 1, false), (made.Str("key"), made.Str("nameTh"), made.Json.GetProperty("version").GetInt32(), made.Json.GetProperty("inUse").GetBoolean()));
        Assert.Empty(made.Json.GetProperty("values").EnumerateArray());
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "dimension.type.create"));
        var bad = await NewType(c, "Bad-Key", new string('ก', 41));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", bad);
        Assert.Equal("รหัสประเภทมิติใช้ตัวอักษรอังกฤษพิมพ์เล็ก ตัวเลข และ _ ไม่เกิน 20 ตัว ขึ้นต้นด้วยตัวอักษร", L4.Field(bad, "key"));
        Assert.Equal("ชื่อมิติยาวเกิน 40 ตัวอักษร", L4.Field(bad, "nameTh"));
        var dup = await NewType(c, "department", "อื่น");
        Is(HttpStatusCode.UnprocessableEntity, "dimension.duplicate", dup);
        Assert.Equal("มีมิติรหัสหรือชื่อนี้อยู่แล้ว", L4.Detail(dup));
        Is(HttpStatusCode.UnprocessableEntity, "dimension.duplicate", await NewType(c, "other", "แผนก"));
        Assert.Equal(HttpStatusCode.Created, (await NewType(c, "branch", "สาขา")).Status);   // 4th
        var cap = await NewType(c, "fifth", "ที่ห้า");
        Is(HttpStatusCode.UnprocessableEntity, "dimension.max_types", cap);
        Assert.Equal("มิติมีได้ไม่เกิน 4 ประเภท ทางออก: ปิดใช้งานหรือลบประเภทที่ไม่ใช้ก่อน", L4.Detail(cap));
        // update
        var u = await Send(HttpMethod.Put, "/settings/dimensions/region", new { nameTh = "ภูมิภาค", version = 1 }, c.Admin);
        Assert.True(u.Status == HttpStatusCode.OK && u.Json.GetProperty("version").GetInt32() == 2 && u.Str("nameTh") == "ภูมิภาค", u.Raw);
        Assert.Equal("""{"key": "region", "nameTh": "ภาค"}""", await P8.AuditJson(H, c.Company, "dimension.type.update", "before"));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Send(HttpMethod.Put, "/settings/dimensions/region", new { nameTh = "x", version = 1 }, c.Admin));
        Is(HttpStatusCode.UnprocessableEntity, "dimension.duplicate", await Send(HttpMethod.Put, "/settings/dimensions/region", new { nameTh = "แผนก", version = 2 }, c.Admin));
        Is(HttpStatusCode.NotFound, "dimension.not_found", await Send(HttpMethod.Put, "/settings/dimensions/nope", new { nameTh = "x", version = 1 }, c.Admin));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Put, "/settings/dimensions/region", new { nameTh = "" , version = 2 }, c.Admin));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Put, "/settings/dimensions/region", new { nameTh = "x" }, c.Admin));   // no version
    }

    [Fact]
    public async Task ValueRulesCreateDeactivateDeleteAndAValueInUseCannotBeDeleted()
    {
        var c = await L4.NewAsync(H);
        var v = await Send(HttpMethod.Post, "/settings/dimensions/department/values", new { code = "D-04", nameTh = "บัญชี" }, c.Admin);
        Assert.Equal(HttpStatusCode.Created, v.Status);
        Assert.Equal(("D-04", "บัญชี", true, 1, false), (v.Str("code"), v.Str("nameTh"), v.Json.GetProperty("active").GetBoolean(), v.Json.GetProperty("version").GetInt32(), v.Json.GetProperty("inUse").GetBoolean()));
        var bad = await Send(HttpMethod.Post, "/settings/dimensions/department/values", new { code = "bad code", nameTh = "" }, c.Admin);
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", bad);
        Assert.Equal("รหัสค่ามิติใช้ตัวอักษรอังกฤษ ตัวเลข - และ _ ไม่เกิน 20 ตัว", L4.Field(bad, "code"));
        Assert.Equal("ต้องระบุชื่อค่ามิติ", L4.Field(bad, "nameTh"));
        Assert.Equal("รหัสนี้มีอยู่แล้วในมิตินี้", L4.Field(await Send(HttpMethod.Post, "/settings/dimensions/department/values", new { code = "D-01", nameTh = "ซ้ำ" }, c.Admin), "code"));
        Is(HttpStatusCode.NotFound, "dimension.not_found", await Send(HttpMethod.Post, "/settings/dimensions/nope/values", new { code = "X", nameTh = "x" }, c.Admin));
        var off = await Send(HttpMethod.Put, "/settings/dimensions/department/values/D-04", new { active = false, version = 1 }, c.Admin);
        Assert.True(off.Status == HttpStatusCode.OK && !off.Json.GetProperty("active").GetBoolean() && off.Json.GetProperty("version").GetInt32() == 2 && off.Str("nameTh") == "บัญชี", off.Raw);   // nameTh absent = unchanged
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Send(HttpMethod.Put, "/settings/dimensions/department/values/D-04", new { active = true, version = 1 }, c.Admin));
        Is(HttpStatusCode.NotFound, "dimension.not_found", await Send(HttpMethod.Put, "/settings/dimensions/department/values/NOPE", new { active = true, version = 1 }, c.Admin));
        Is(HttpStatusCode.NotFound, "dimension.not_found", await Send(HttpMethod.Put, "/settings/dimensions/nope/values/D-01", new { active = true, version = 1 }, c.Admin));
        await L4.PostAsync(H, c, Tagged("5200", new() { ["department"] = "D-01" }));
        var held = await Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-01?version=1", null, c.Admin);
        Is(HttpStatusCode.Conflict, "dimension.in_use", held);
        Assert.Equal("ลบค่ามิตินี้ไม่ได้ เพราะมีเอกสารหรือรายการลงบัญชีใช้อยู่ ทางออก: ปิดใช้งานแทนการลบ", L4.Detail(held));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-04?version=7", null, c.Admin));
        var del = await Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-04?version=2", null, c.Admin);
        Assert.True(del.Status == HttpStatusCode.OK && del.Json.GetProperty("ok").GetBoolean(), del.Raw);
        Assert.Equal("""{"code": "D-04", "active": false, "nameTh": "บัญชี"}""", await P8.AuditJson(H, c.Company, "dimension.value.delete", "before"));
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/department/values/D-01", new { active = false, version = 1 }, c.Admin)).Status);   // deactivating a used value is fine
    }

    [Fact]
    public async Task ATypeDeleteStripsItsKeyFromTheAccountRulesKeepsThemInTheAuditBeforeAndIsRefusedWhileATagIsStored()
    {
        var c = await L4.NewAsync(H);
        Assert.Equal(HttpStatusCode.OK, (await Rules(c, "5110", new { project = "required", department = "forbidden" }, 1)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Rules(c, "5120", new { project = "forbidden" }, 1)).Status);
        var accountVersion = (await AccountRow(c, "5110")).GetProperty("version").GetInt32();
        await L4.PostAsync(H, c, Tagged("5200", new() { ["department"] = "D-01" }));
        var held = await Send(HttpMethod.Delete, "/settings/dimensions/department?version=1", null, c.Admin);
        Is(HttpStatusCode.Conflict, "dimension.in_use", held);
        Assert.Equal("ลบประเภทมิตินี้ไม่ได้ เพราะมีเอกสารหรือรายการลงบัญชีใช้อยู่ ทางออก: ปิดใช้งานแทนการลบ", L4.Detail(held));
        Assert.Equal(("forbidden", "required"), (await AccountRow(c, "5110")).GetProperty("rules") is var r ? (r.GetProperty("department").GetString()!, r.GetProperty("project").GetString()!) : default);   // refused: the rules stayed
        var ok = await Send(HttpMethod.Delete, "/settings/dimensions/project?version=1", null, c.Admin);
        Assert.True(ok.Status == HttpStatusCode.OK && ok.Json.GetProperty("ok").GetBoolean(), ok.Raw);
        var row = await AccountRow(c, "5110");
        Assert.False(row.GetProperty("rules").TryGetProperty("project", out _));
        Assert.Equal("forbidden", row.GetProperty("rules").GetProperty("department").GetString());
        Assert.Equal(accountVersion, row.GetProperty("version").GetInt32());   // no account version bump
        Assert.Equal("""{"key": "project", "nameTh": "โปรเจกต์", "accountRules": {"5110": "required", "5120": "forbidden"}}""", await P8.AuditJson(H, c.Company, "dimension.type.delete", "before"));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.dimension_values WHERE company_id = @c AND type_key = 'project'", P8.P("c", c.Company)));
        Is(HttpStatusCode.NotFound, "dimension.not_found", await Send(HttpMethod.Delete, "/settings/dimensions/project?version=1", null, c.Admin));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Send(HttpMethod.Delete, "/settings/dimensions/department?version=5", null, c.Admin));
    }

    [Fact]
    public async Task AccountRulesStoreOnlyRequiredAndForbiddenBumpTheAccountVersionAndRefuseWithTheMocksTexts()
    {
        var c = await L4.NewAsync(H);
        var list = (await Send(HttpMethod.Get, "/settings/dimensions/account-rules", null, c.Admin)).Json.GetProperty("items").EnumerateArray().ToList();
        Assert.DoesNotContain(list, x => x.GetProperty("code").GetString() == "1000");   // a header is not listed
        var codes = list.Select(x => x.GetProperty("code").GetString()!).ToList();
        Assert.Equal(codes.Order().ToList(), codes);
        var r = await Rules(c, "5110", new { department = "required", project = "optional" }, 1);
        Assert.True(r.Status == HttpStatusCode.OK && r.Json.GetProperty("version").GetInt32() == 2, r.Raw);
        Assert.False(r.Json.GetProperty("rules").TryGetProperty("project", out _));   // optional = no rule
        Assert.Equal("required", r.Json.GetProperty("rules").GetProperty("department").GetString());
        Assert.Equal("{}", await P8.AuditJson(H, c.Company, "dimension.rules.update", "before"));
        Assert.Equal("""{"department": "required"}""", await P8.AuditJson(H, c.Company, "dimension.rules.update", "after"));
        Assert.Equal("5110", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'dimension.rules.update'", P8.P("c", c.Company)));
        Assert.Equal(HttpStatusCode.OK, (await Rules(c, "5110", new { }, 2)).Status);   // empty: all optional
        Assert.Equal("{}", (await AccountRow(c, "5110")).GetProperty("rules").GetRawText());
        Assert.Equal("ไม่พบประเภทมิติ nope", L4.Detail(await Rules(c, "5110", new { nope = "required" }, 3)));
        Assert.Equal("กฎมิติต้องเป็น ต้องระบุ / ไม่บังคับ / ห้ามระบุ (ได้ maybe)", L4.Detail(await Rules(c, "5110", new { department = "maybe" }, 3)));
        var header = await Rules(c, "5000", new { department = "required" }, 1);
        Is(HttpStatusCode.UnprocessableEntity, "dimension.rule_invalid", header);
        Assert.Equal("บัญชี 5000 ไม่มีในผังบัญชีหรือเป็นบัญชีหมวด กำหนดกฎมิติไม่ได้", L4.Detail(header));
        Is(HttpStatusCode.UnprocessableEntity, "dimension.rule_invalid", await Rules(c, "9999", new { }, 1));
        Is(HttpStatusCode.Conflict, "record.version_conflict", await Rules(c, "5110", new { }, 1));
        Assert.Equal("ข้อมูลกฎมิติไม่ถูกต้อง", L4.Detail(await Send(HttpMethod.Put, "/settings/dimensions/account-rules/5110", new { rules = (object?)null, version = 3 }, c.Admin)));
        Is(HttpStatusCode.UnprocessableEntity, "record.invalid", await Send(HttpMethod.Put, "/settings/dimensions/account-rules/5110", new { rules = new { } }, c.Admin));   // no version
    }
}

// SP4.1 L4 (spec 4.4): the dimension rules of a document, judged as the mock's dimensionProblems over the real kernel preview.
public sealed class DimensionJudgeTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    async Task<IReadOnlyList<DimensionProblem>> Judge(L4.Co c, JudgedDocument now, JudgedDocument? before = null)
    {
        var scope = L4.NewScope(H, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, H.Clock, new PostingResolver(ctx), new PeriodGate(ctx, H.Clock, []));
        return await new DimensionJudge(ctx, kernel, scope).ProblemsAsync(now, before, CancellationToken.None);
    }

    static PostingIntent Entry(params IntentLine[] lines) => LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, lines);

    /// <summary>One document line: Dr the account / Cr cash, its tags on the Dr line.</summary>
    static JudgedLine Line(string id, string content, string account, Dictionary<string, string>? tags = null) =>
        new(id, content, tags, Entry(new AccountLine(account, 10000, 0, "t", Dimensions: tags), new AccountLine("1120", 0, 10000, "t")));

    static JudgedDocument Doc(DocType type, Dictionary<string, string>? header, params JudgedLine[] lines) =>
        new(type, header, lines, Entry([.. lines.SelectMany(l => l.Intent.Lines)]));

    async Task<L4.Co> WithRulesAsync()
    {
        var c = await L4.NewAsync(H);
        await H.ExecAsync("UPDATE teas.accounts SET dimension_rules = '{\"department\": \"required\", \"project\": \"forbidden\"}' WHERE company_id = @c AND code = '5110'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        return c;
    }

    [Fact]
    public async Task RequiredAndForbiddenAreJudgedPerDocumentLineWithTheMocksTextsAndAKeyedFaultIsOnceNotPerLine()
    {
        var c = await WithRulesAsync();
        var missing = await Judge(c, Doc(DocType.PB, null, Line("l1", "a", "5110")));
        Assert.Equal([new DimensionProblem("header.dimensions", "บัญชี 5110 ต้องระบุแผนก ทางออก: ระบุมิติที่หัวเอกสาร")], missing);
        Assert.Empty(await Judge(c, Doc(DocType.PB, null, Line("l1", "a", "5110", new() { ["department"] = "D-01" }))));
        var forbidden = await Judge(c, Doc(DocType.PB, null, Line("l1", "a", "5110", new() { ["department"] = "D-01", ["project"] = "P-A" })));
        Assert.Equal(["บัญชี 5110 ห้ามระบุโปรเจกต์ ทางออก: เอาโปรเจกต์ออกจากเอกสาร"], forbidden.Select(x => x.Message));
        Assert.Equal("dimension.rule", forbidden[0].Code);
        var two = await Judge(c, Doc(DocType.PB, null, Line("l1", "a", "5110"), Line("l2", "b", "5110")));
        Assert.Equal(2, two.Count);   // each document line is its own fault
    }

    [Fact]
    public async Task ARuleMadeStricterLaterNeverBlocksAnUnchangedLineAnEditedLineIsJudgedInFullAndAnInactiveValueIsRefusedForNewUseOnly()
    {
        var c = await WithRulesAsync();
        var old = Doc(DocType.PB, null, Line("l1", "a", "5110"));
        Assert.Single(await Judge(c, old));   // as stored today it fails the rule...
        Assert.Empty(await Judge(c, old, before: old));   // ...but changing nothing introduces nothing (not retroactive: a note edit on an old document)
        var edited = Doc(DocType.PB, null, Line("l1", "a-edited", "5110"));
        Assert.Single(await Judge(c, edited, before: old));   // an edited line is a new key: judged in full
        var added = Doc(DocType.PB, null, Line("l1", "a", "5110"), Line("l2", "b", "5110"));
        Assert.Single(await Judge(c, added, before: old));   // a new line is judged, the unchanged one keeps its pass
        // an inactive value: refused for new use, tolerated where the document already carries it
        await H.ExecAsync("UPDATE teas.dimension_values SET active = false WHERE company_id = @c AND type_key = 'department' AND code = 'D-02'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var tagged = Doc(DocType.PB, new() { ["department"] = "D-02" }, Line("l1", "a", "5110", new() { ["department"] = "D-01" }));
        var fresh = await Judge(c, tagged);
        Assert.Equal(["ค่ามิติ แผนก D-02 การตลาด ปิดใช้งานแล้ว ทางออก: เลือกค่าอื่น"], fresh.Select(x => x.Message));
        Assert.Empty(await Judge(c, tagged, before: tagged));
        var unknown = await Judge(c, Doc(DocType.PB, new() { ["department"] = "D-99", ["zone"] = "Z" }, Line("l1", "a", "5110", new() { ["department"] = "D-01" })));
        Assert.Equal(["มิติ department = D-99 ไม่มีในมิติของบริษัทนี้ ทางออก: เลือกค่ามิติจากรายการ", "มิติ zone = Z ไม่มีในมิติของบริษัทนี้ ทางออก: เลือกค่ามิติจากรายการ"], unknown.Select(x => x.Message));
    }

    [Fact]
    public async Task OpeningTypesAreExemptAndNotesAdjustingTypesAreJudgedOnTheirTagsOnly()
    {
        var c = await WithRulesAsync();
        var bad = Line("l1", "a", "5110", new() { ["department"] = "D-99" });
        Assert.Empty(await Judge(c, Doc(DocType.OB, null, bad)));
        Assert.Empty(await Judge(c, Doc(DocType.FA, null, bad)));
        var cn = await Judge(c, Doc(DocType.CN, null, Line("l1", "a", "5110")));
        Assert.Empty(cn);   // exempt from the ACCOUNT rules (it mirrors the invoice)
        Assert.Single(await Judge(c, Doc(DocType.CN, null, bad)));   // but the tags are the company's
    }

    [Fact]
    public async Task APostingNoDocumentLineStandsBehindIsCheckedUnderTheDocKeyAndAHalfFilledLineThatDoesNotResolveIsLeftToTheMissingList()
    {
        var c = await WithRulesAsync();
        var l1 = Line("l1", "a", "5200", new() { ["department"] = "D-01" });
        // the whole entry also posts 5110, which no line produced: judged under the "doc" key
        var whole = Entry(new AccountLine("5200", 10000, 0, "t", Dimensions: new Dictionary<string, string> { ["department"] = "D-01" }), new AccountLine("5110", 500, 0, "tax"), new AccountLine("1120", 0, 10500, "t"));
        var doc = new JudgedDocument(DocType.PB, null, [l1], whole);
        Assert.Equal(["บัญชี 5110 ต้องระบุแผนก ทางออก: ระบุมิติที่หัวเอกสาร"], (await Judge(c, doc)).Select(x => x.Message));
        Assert.Empty(await Judge(c, doc, before: doc));
        // a line whose entry does not resolve (unbalanced) is skipped; the whole entry is still judged
        var broken = new JudgedLine("l2", "half", null, Entry(new AccountLine("5110", 10000, 0, "t")));
        Assert.Equal(["บัญชี 5110 ต้องระบุแผนก ทางออก: ระบุมิติที่หัวเอกสาร"], (await Judge(c, new JudgedDocument(DocType.PB, null, [l1, broken], whole))).Select(x => x.Message));
        // the whole entry does not resolve either: only the tag faults remain
        var none = new JudgedDocument(DocType.PB, new Dictionary<string, string> { ["department"] = "D-99" }, [broken], Entry(new AccountLine("5110", 10000, 0, "t")));
        Assert.Equal(["มิติ department = D-99 ไม่มีในมิติของบริษัทนี้ ทางออก: เลือกค่ามิติจากรายการ"], (await Judge(c, none)).Select(x => x.Message));
    }
}

// SP4.1 L4 L-I25: a dimension tag on a stored line names a type AND a value of that company, active or not; account rules are NOT judged on stored lines.
public sealed class DimensionTagTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    Task<Res> Send(HttpMethod m, string path, object? body, string token) => L4.Send(H, m, path, body, token);
    static IntentLine[] Tagged(string account, string dept) =>
        [new AccountLine(account, 10000, 0, "t", Dimensions: new Dictionary<string, string> { ["department"] = dept }), new AccountLine("1120", 0, 10000, "t")];

    [Fact]
    public async Task ADeactivatedValueAndAStricterAccountRuleLeaveStoredLinesValidAndUnjudged()
    {
        var c = await L4.NewAsync(H);
        await L4.PostAsync(H, c, Tagged("5200", "D-01"));
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/department/values/D-01", new { active = false, version = 1 }, c.Admin)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/account-rules/5200", new { rules = new { department = "forbidden", project = "required" }, version = 1 }, c.Admin)).Status);
        Assert.Equal(1L, await H.ScalarAsync<long>("""
            SELECT count(*) FROM teas.journal_lines l WHERE l.company_id = @c AND l.dimensions ? 'department'
              AND EXISTS (SELECT 1 FROM teas.dimension_values v WHERE v.company_id = l.company_id AND v.type_key = 'department' AND v.code = l.dimensions ->> 'department')
            """, P8.P("c", c.Company)));
        Assert.Equal("""{"department": "D-01"}""", await H.ScalarAsync<string>("SELECT dimensions::text FROM teas.journal_lines WHERE company_id = @c AND account_code = '5200'", P8.P("c", c.Company)));
    }

    [Fact]
    public async Task ADeleteOfATaggedValueOrTypeIsRefusedAndTheStoredTagStillNamesAValueAndAType()
    {
        var c = await L4.NewAsync(H);
        await L4.PostAsync(H, c, Tagged("5200", "D-02"));
        Assert.Equal(HttpStatusCode.Conflict, (await Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-02?version=1", null, c.Admin)).Status);
        Assert.Equal(HttpStatusCode.Conflict, (await Send(HttpMethod.Delete, "/settings/dimensions/department?version=1", null, c.Admin)).Status);
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.dimension_values WHERE company_id = @c AND type_key = 'department' AND code = 'D-02'", P8.P("c", c.Company)));
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-03?version=1", null, c.Admin)).Status);   // an unused sibling goes
    }

    [Fact]
    public async Task AValueDeleteWaitingOnAPostingThatTagsItInFlightSeesTheTagAndIsRefused()
    {
        var c = await L4.NewAsync(H);
        var inserted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var posting = Task.Run(() => L4.PostAsync(H, c, Tagged("5200", "D-03"), async () => { inserted.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(30)); }));
        await Task.WhenAny(inserted.Task, posting).WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True(inserted.Task.IsCompleted, "the posting failed before inserting: " + (posting.IsFaulted ? posting.Exception?.GetBaseException().Message : ""));
        var del = Send(HttpMethod.Delete, "/settings/dimensions/department/values/D-03?version=1", null, c.Admin);
        await Task.Delay(1000);
        Assert.False(del.IsCompleted, "the delete must wait for the posting's FOR SHARE on the value");
        release.SetResult();
        await posting;
        var r = await del.WaitAsync(TimeSpan.FromSeconds(30));
        L4.Is(HttpStatusCode.Conflict, "dimension.in_use", r);
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.dimension_values WHERE company_id = @c AND type_key = 'department' AND code = 'D-03'", P8.P("c", c.Company)));
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_lines WHERE company_id = @c AND dimensions ->> 'department' = 'D-03'", P8.P("c", c.Company)));
    }

    [Fact]
    public async Task APostingWaitingOnAValueDeleteInFlightIsRefusedAndLeavesNoLine()
    {
        var c = await L4.NewAsync(H);
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deletion = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            await using (var cmd = new NpgsqlCommand("DELETE FROM teas.dimension_values WHERE company_id = @c AND type_key = 'department' AND code = 'D-03'", conn, tx))
            { cmd.Parameters.AddWithValue("c", c.Company); await cmd.ExecuteNonQueryAsync(); }
            locked.SetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return 0;
        }, commit: true);
        await locked.Task.WaitAsync(TimeSpan.FromSeconds(30));
        var posting = Task.Run(() => L4.PostAsync(H, c, Tagged("5200", "D-03")));
        await Task.Delay(1000);
        Assert.False(posting.IsCompleted, "the posting must wait for the delete's lock on the value");
        release.SetResult();
        await deletion;
        var e = await Assert.ThrowsAsync<TeasException>(() => posting.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal("ledger.invariant", e.Code);
        Assert.Equal(0L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_lines WHERE company_id = @c AND dimensions ->> 'department' = 'D-03'", P8.P("c", c.Company)));
    }
}

// SP4.1 L4 L-I29: changing a posting rule, category, dimension rule or name after posting leaves every stored line and every figure unchanged.
public sealed class FrozenAfterPostingTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    Task<Res> Send(HttpMethod m, string path, object? body, string token) => L4.Send(H, m, path, body, token);

    [Fact]
    public async Task EditingACategoryItsAccountDimensionRulesAndTheTypeNameChangesNoStoredLineAndNoTrialBalanceFigure()
    {
        var c = await L4.NewAsync(H);
        await L4.PostAsync(H, c, [new RoleLine(AccountingRole.Expense, 5000, 0, new ResolveContext(ExpenseCategory: "rent"), Dimensions: new Dictionary<string, string> { ["department"] = "D-01" }),
            new RoleLine(AccountingRole.Cash, 0, 5000, LedgerHost.NoCtx, Dimensions: new Dictionary<string, string> { ["department"] = "D-01" })]);
        Task<string?> Snapshot() => H.ScalarAsync<string>("""
            SELECT string_agg(account_code || ':' || debit || ':' || credit || ':' || account_name || ':' || coalesce(rule, '') || ':' || coalesce(dimensions::text, ''), ',' ORDER BY entry_id, line_no)
            FROM teas.journal_lines WHERE company_id = @c
            """, P8.P("c", c.Company));
        Task<string?> Tb() => H.ScalarAsync<string>("SELECT string_agg(a || '=' || s, ',' ORDER BY a) FROM (SELECT account_code a, sum(debit) - sum(credit) s FROM teas.journal_lines WHERE company_id = @c GROUP BY account_code) x", P8.P("c", c.Company));
        var (lines, tb) = (await Snapshot(), await Tb());
        Assert.Contains("5110:50.00:0.00", lines);
        // SP4.1 L6: the three reports read the stored lines, so their figures stand through the same edits
        async Task<string> Reports() => string.Join("\n", await Task.WhenAll(
            new[] { "/reports/trial-balance?groupBy=department", "/reports/general-ledger?account=5110", "/reports/general-journal" }.Select(async p => (await Send(HttpMethod.Get, p, null, c.Accountant)).Raw)));
        foreach (var p in new[] { "/reports/trial-balance?groupBy=department", "/reports/general-ledger?account=5110", "/reports/general-journal" })
        {
            var r = await Send(HttpMethod.Get, p, null, c.Accountant);
            Assert.Equal(HttpStatusCode.OK, r.Status);
            Assert.Contains("50.00", r.Raw);   // each report shows the posted 50.00 on its own
        }
        var reports = await Reports();
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/expense-categories/rent", new { nameTh = "ค่าเช่าใหม่", recoverableVat = false, accountCode = "5120", version = 1 }, c.Accountant)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/account-rules/5110", new { rules = new { department = "forbidden" }, version = 1 }, c.Admin)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/department", new { nameTh = "ฝ่าย", version = 1 }, c.Admin)).Status);
        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Put, "/settings/dimensions/department/values/D-01", new { nameTh = "ออกแบบใหม่", active = false, version = 1 }, c.Admin)).Status);
        Assert.Equal(lines, await Snapshot());
        Assert.Equal(tb, await Tb());
        Assert.Equal(reports, await Reports());
    }
}

// SP4.1 L4 review round: registered usage / directory fakes, the type-delete race, the deadlock mapping, a session without a company.
public sealed class LedgerReviewRoundTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    sealed class CategoryUsage : ICategoryUsage { public Task<bool> InUseAsync(TeasDbContext db, Guid company, string code, CancellationToken ct) => Task.FromResult(code == "rent"); }
    sealed class WhtTypes : IWhtTypeDirectory { public Task<bool> HasAsync(TeasDbContext db, Guid company, string t, CancellationToken ct) => Task.FromResult(t == "WHT3"); }
    sealed class DimUsage : IDimensionUsage
    {
        public Task<bool> InUseAsync(TeasDbContext db, Guid company, string typeKey, string? valueCode, CancellationToken ct) => Task.FromResult(typeKey == "department" && (valueCode is null || valueCode == "D-02"));
    }

    [Fact]
    public async Task RegisteredCategoryUsageAndWhtTypeDirectoryAreAskedByTheCategoryService()
    {
        var c = await L4.NewAsync(H);
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => { s.AddSingleton<ICategoryUsage>(new CategoryUsage()); s.AddSingleton<IWhtTypeDirectory>(new WhtTypes()); }));
        using var client = f.CreateClient();
        var held = await L4.Via(client, HttpMethod.Delete, "/settings/expense-categories/rent?version=1", null, c.Accountant);
        L4.Is(HttpStatusCode.Conflict, "category.in_use", held);
        var view = await L4.Via(client, HttpMethod.Get, "/settings/expense-categories", null, c.Accountant);
        Assert.True(view.Json.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("code").GetString() == "rent").GetProperty("inUse").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, (await L4.Via(client, HttpMethod.Delete, "/settings/expense-categories/supplies?version=1", null, c.Accountant)).Status);
        object Body(string code, string wht) => new { code, nameTh = "ทดสอบ", recoverableVat = true, accountCode = "5120", defaultWhtType = wht };
        Assert.Equal(HttpStatusCode.Created, (await L4.Via(client, HttpMethod.Post, "/settings/expense-categories", Body("wht-ok", "WHT3"), c.Accountant)).Status);
        var bad = await L4.Via(client, HttpMethod.Post, "/settings/expense-categories", Body("wht-bad", "WHT9"), c.Accountant);
        Assert.Equal("ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้", L4.Field(bad, "defaultWhtType"));
    }

    [Fact]
    public async Task ARegisteredDimensionUsageBlocksTheValueAndTheTypeDeleteAndShowsInUse()
    {
        var c = await L4.NewAsync(H);
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IDimensionUsage>(new DimUsage())));
        using var client = f.CreateClient();
        L4.Is(HttpStatusCode.Conflict, "dimension.in_use", await L4.Via(client, HttpMethod.Delete, "/settings/dimensions/department/values/D-02?version=1", null, c.Admin));
        L4.Is(HttpStatusCode.Conflict, "dimension.in_use", await L4.Via(client, HttpMethod.Delete, "/settings/dimensions/department?version=1", null, c.Admin));
        var view = await L4.Via(client, HttpMethod.Get, "/settings/dimensions", null, c.Admin);
        var dep = view.Json.GetProperty("types").EnumerateArray().Single(t => t.GetProperty("key").GetString() == "department");
        Assert.True(dep.GetProperty("inUse").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, (await L4.Via(client, HttpMethod.Delete, "/settings/dimensions/department/values/D-03?version=1", null, c.Admin)).Status);
    }

    static IntentLine[] Tagged(string account, Dictionary<string, string> tags) =>
        [new AccountLine(account, 10000, 0, "t", Dimensions: tags), new AccountLine("1120", 0, 10000, "t")];

    [Fact]
    public async Task ATypeDeleteWaitingOnAPostingThatTagsItsValueInFlightSeesTheTagAndIsRefused()
    {
        var c = await L4.NewAsync(H);
        var inserted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var posting = Task.Run(() => L4.PostAsync(H, c, Tagged("5200", new() { ["department"] = "D-03" }), async () => { inserted.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(30)); }));
        try
        {
            await inserted.Task.WaitAsync(TimeSpan.FromSeconds(30));
            var del = L4.Send(H, HttpMethod.Delete, "/settings/dimensions/department?version=1", null, c.Admin);
            await Task.Delay(1000);
            Assert.False(del.IsCompleted, "the type delete must wait for the posting's share lock on its value");
            release.SetResult();
            await posting;
            L4.Is(HttpStatusCode.Conflict, "dimension.in_use", await del.WaitAsync(TimeSpan.FromSeconds(30)));
            Assert.Equal(3L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.dimension_values WHERE company_id = @c AND type_key = 'department'", P8.P("c", c.Company)));
        }
        finally { release.TrySetResult(); }
    }

    [Fact]
    public async Task APostingChosenAsTheDeadlockVictimOnItsTaggedValuesAnswersTheRetryConflict()
    {
        var c = await L4.NewAsync(H);
        var project = await H.ScalarAsync<string>("SELECT code FROM teas.dimension_values WHERE company_id = @c AND type_key = 'project' ORDER BY code LIMIT 1", P8.P("c", c.Company));
        var xLocked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var xGo = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // X holds the project value FOR UPDATE, later wants the department value the posting already holds FOR SHARE
        var x = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            async Task Lock(string type, string code)
            {
                await using var cmd = new NpgsqlCommand("SELECT 1 FROM teas.dimension_values WHERE company_id = @c AND type_key = @t AND code = @k FOR UPDATE", conn, tx);
                cmd.Parameters.AddWithValue("c", c.Company); cmd.Parameters.AddWithValue("t", type); cmd.Parameters.AddWithValue("k", code);
                await cmd.ExecuteNonQueryAsync();
            }
            await Lock("project", project!);
            xLocked.SetResult();
            await xGo.Task.WaitAsync(TimeSpan.FromSeconds(30));
            try { await Lock("department", "D-01"); } catch (PostgresException) { }   // the victim is the posting (it waited first); if it were X the posting would simply pass
            return 0;
        }, commit: true);
        await xLocked.Task.WaitAsync(TimeSpan.FromSeconds(30));
        var posting = Task.Run(() => L4.PostAsync(H, c, Tagged("5200", new() { ["department"] = "D-01", ["project"] = project! })));
        await Task.Delay(500);
        xGo.SetResult();
        var e = await Assert.ThrowsAsync<TeasException>(() => posting.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal("record.version_conflict", e.Code);
        await x;
    }

    [Fact]
    public async Task ASessionWithNoCompanyIsRefusedForbiddenOnTheTwoReadRoutesNot500()
    {
        var u = await H.CreateUserAsync();
        var token = await H.LoginAsync(u);
        foreach (var path in new[] { "/settings/expense-categories", "/settings/dimensions" })
            L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L4.Send(H, HttpMethod.Get, path, null, token));
    }
}
