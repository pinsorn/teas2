using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Ledger.PostingRules;
using Teas.App.Masters;
using Teas.App.Platform;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Masters;

// SP4.2 D2 (spec 4.12, routes 1-9): bank / cash accounts and the Cash rule through SP4.1, the lookups, the search and the bank GL list.
public sealed class BankAndLookupTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    MastersHost M => new(H);
    static NpgsqlParameter P(string n, object? v) => P8.P(n, v);

    static Dictionary<string, object?> Bank(string accountCode, string name = "บัญชีทดสอบ", string no = "123-4-56789-0") =>
        new() { ["kind"] = "bank", ["bankName"] = "kbank", ["accountNo"] = no, ["accountName"] = name, ["accountCode"] = accountCode };

    static Dictionary<string, object?> Cash(string accountCode) => new() { ["kind"] = "cash", ["accountName"] = "เงินสดย่อย", ["accountCode"] = accountCode };

    /// <summary>A posted entry through the real kernel (as Ledger/AccountsTests): Dr / Cr, committed.</summary>
    async Task PostAsync(MastersHost.Co c, string dr, string cr, Func<Task>? beforeCommit = null)
    {
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, H.Db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        await using var ctx = new TeasDbContext(options.Options);
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, H.Clock, new PostingResolver(ctx), new PeriodGate(ctx, H.Clock, []));
        await kernel.PostAsync(LedgerHost.Intent("2026-10-20", Placement.Strict, EntryKind.Original, null, ManualScope.None, new AccountLine(dr, 10000, 0, "t"), new AccountLine(cr, 0, 10000, "t")), CancellationToken.None);
        if (beforeCommit is not null) await beforeCommit();
        await tx.CommitAsync();
    }

    // ---------------------------------------------------------------- FN1: the field rules

    [Fact]
    public async Task EveryBankFieldRuleAnswersItsThaiFieldError()
    {
        var c = await M.NewAsync(chart: true);
        var empty = await M.Create("bank-account", new { }, c.Token);
        Assert.Equal("ต้องเลือกประเภทบัญชี", MastersHost.Field(empty, "kind"));
        Assert.Equal("ต้องระบุชื่อบัญชี", MastersHost.Field(empty, "accountName"));
        Assert.Equal("ต้องเลือกบัญชีแยกประเภท", MastersHost.Field(empty, "accountCode"));
        var bare = await M.Create("bank-account", new { kind = "bank", accountName = "x", accountCode = "1121" }, c.Token);
        Assert.Equal("ต้องเลือกธนาคาร", MastersHost.Field(bare, "bankName"));
        Assert.Equal("ต้องระบุเลขที่บัญชี", MastersHost.Field(bare, "accountNo"));
        MastersHost.Invalid(await M.Create("bank-account", Bank("1121").With("bankName", "nope"), c.Token), "bankName", "ต้องเลือกธนาคาร");
        foreach (var no in new[] { "12345", "1234567890A", "1-2-3-4-5-6-7-8-9-0-1-2-3-4-5-6" })
            MastersHost.Invalid(await M.Create("bank-account", Bank("1121", no: no), c.Token), "accountNo", "เลขที่บัญชีต้องเป็นตัวเลข 10–15 หลัก (ใส่ขีดได้)");
        MastersHost.Invalid(await M.Create("bank-account", Bank("9999"), c.Token), "accountCode", "ต้องเป็นบัญชีสินทรัพย์หมุนเวียนที่ลงรายการได้ (เงินสด/เงินฝากธนาคาร)");
        MastersHost.Invalid(await M.Create("bank-account", Bank("1110"), c.Token), "accountCode", "บัญชีธนาคารต้องใช้บัญชีหมวดเงินฝากธนาคาร");
        MastersHost.Invalid(await M.Create("bank-account", Cash("1121"), c.Token), "accountCode", "บัญชีเงินสดต้องใช้บัญชีหมวดเงินสด");
        // the 1130 gap: a receivable control account is no cash / bank GL account; the sub-class field rule answers first (ruling 2)
        MastersHost.Invalid(await M.Create("bank-account", Bank("1130"), c.Token), "accountCode", "ต้องเป็นบัญชีสินทรัพย์หมุนเวียนที่ลงรายการได้ (เงินสด/เงินฝากธนาคาร)");
        var ok = await M.Create("bank-account", Bank("1121"), c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, ok);
        MastersHost.Invalid(await M.Create("bank-account", Bank("1122", no: "1234567890"), c.Token), "accountNo", "เลขที่บัญชีนี้ใช้แล้ว");   // the same digits, however typed
    }

    [Fact]
    public async Task OneBankPerGlAccount_AClaimedAccountIsRefusedWithItsHolder_APostedOneWithItsDocument()
    {
        var c = await M.NewAsync(chart: true);
        MastersHost.Is(HttpStatusCode.Created, null, await M.Create("bank-account", Bank("1121"), c.Token));
        MastersHost.Invalid(await M.Create("bank-account", Bank("1121", no: "999-9-99999-9"), c.Token), "accountCode", "บัญชีแยกประเภทนี้ผูกกับบัญชีอื่นแล้ว (หนึ่งบัญชีธนาคารต่อหนึ่งบัญชีแยกประเภท)");
        MastersHost.Invalid(await M.Create("bank-account", Bank("1120", no: "999-9-99999-9"), c.Token), "accountCode", "บัญชีแยกประเภทนี้ถูกใช้โดยกฎการลงบัญชี “Cash” (ค่าเริ่มต้น) แล้ว");   // the keyless Cash default
        await PostAsync(c, "1123", "4200");
        var posted = await M.Create("bank-account", Bank("1123", no: "999-9-99999-9"), c.Token);
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "record.invalid", posted);
        Assert.StartsWith("มีรายการบัญชีลงที่บัญชีแยกประเภทนี้แล้ว (เอกสาร ", MastersHost.Field(posted, "accountCode"));
        Assert.EndsWith(" ผูกกับบัญชีธนาคารไม่ได้", MastersHost.Field(posted, "accountCode"));
    }

    [Fact]
    public async Task TheGlAccountIsFrozenOnceItHoldsPostings_AndMovesWithTheBankBeforeThat()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        var moved = await M.Update("bank-account", b.Json, new() { ["accountCode"] = "1122" }, c.Token);
        MastersHost.Is(HttpStatusCode.OK, null, moved);
        Assert.Equal("1122", moved.Str("accountCode"));
        Assert.Equal("1122", await H.ScalarAsync<string>("SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE r.company_id = @c AND r.role = 'Cash' AND r.key = @k", P("c", c.Company), P("k", b.Str("id"))));
        await PostAsync(c, "1122", "4200");
        var row = (await M.Get($"/records/bank-account/{b.Str("id")}", c.Token)).Json;
        Assert.True(row.GetProperty("inUse").GetBoolean());
        MastersHost.Invalid(await M.Update("bank-account", row, new() { ["accountCode"] = "1123" }, c.Token), "accountCode", "แก้ไม่ได้หลังจากมีรายการบัญชีแล้ว");
        MastersHost.Is(HttpStatusCode.OK, null, await M.Update("bank-account", row, new() { ["accountName"] = "ชื่อใหม่" }, c.Token));
    }

    [Fact]
    public async Task ABankIsBoundThroughItsOwnCashRule_ItsAccountIsHeldAgainstDeactivation_AndRuleKeysNowValidate()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        Assert.Equal(("1121", false, true), (b.Str("code"), b.Json.GetProperty("default").GetBoolean(), b.Json.GetProperty("active").GetBoolean()));
        Assert.Equal("1121", b.Str("accountCode"));
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT count(*) FROM teas.posting_rules WHERE company_id = @c AND level = 'default' AND role = 'Cash' AND key = @k", P("c", c.Company), P("k", b.Str("id"))));
        var cash = await M.Create("bank-account", Cash("1110"), c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, cash);
        Assert.False(cash.Json.TryGetProperty("bankName", out _) || cash.Json.TryGetProperty("accountNo", out _));
        // SP4.1: the account of a bank cannot be deactivated (account.bank_bound, order 20, before the rules)
        var acc = (await M.Get("/records/account?q=1121", c.Token)).Json.GetProperty("items")[0];
        MastersHost.Is(HttpStatusCode.Conflict, "account.bank_bound", await M.Send(HttpMethod.Post, $"/records/account/{acc.GetProperty("id").GetString()}/active", new { active = false, version = acc.GetProperty("version").GetInt32() }, c.Token));
        // SP4.1: a bank-keyed rule and an item-level rule now name real keys (posting.key_invalid is gone for them)
        var item = await M.Create("item", MastersHost.Item(), c.Token);
        Task<Res> Rule(string level, string key, string role, string account) => M.Send(HttpMethod.Post, "/settings/posting/rules", new { level, key, role, accountCode = account }, c.Token);
        MastersHost.Is(HttpStatusCode.Created, null, await Rule("item", item.Str("id")!, "Revenue", "4100"));
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "posting.duplicate", await Rule("default", cash.Str("id")!, "Cash", "1110"));   // the key is a real bank account (its own Cash rule exists already), never posting.key_invalid
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", await Rule("item", Guid.NewGuid().ToString(), "Revenue", "4100"));
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", await Rule("item", "ITEM-2", "Revenue", "4100"));
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "posting.key_invalid", await Rule("default", Guid.NewGuid().ToString(), "Cash", "1122"));
    }

    [Fact]
    public async Task BindBankOnAControlAccountIsRefusedPostingControlAccount_AtTheServiceLevel()
    {
        var c = await M.NewAsync(chart: true);
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, H.Db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        await using var ctx = new TeasDbContext(options.Options);
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var rules = new PostingRuleService(ctx, scope, null!, []);   // BindBank writes no audit row of its own
        var e = await Assert.ThrowsAsync<TeasException>(() => rules.BindBankAsync(Guid.NewGuid(), "1130", CancellationToken.None));
        Assert.Equal("posting.control_account", e.Code);
        Assert.Equal("posting.account_invalid", (await Assert.ThrowsAsync<TeasException>(() => rules.BindBankAsync(Guid.NewGuid(), "9999", CancellationToken.None))).Code);
        await rules.BindBankAsync(Guid.NewGuid(), "1122", CancellationToken.None);   // an ordinary bank account stands behind Cash
    }

    [Fact]
    public async Task TheDefaultBankAccountCannotBeDeactivated_RecordInUse409_TheOthersCan()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        var other = await M.Create("bank-account", Bank("1122", no: "999-9-99999-9"), c.Token);
        await H.ExecAsync("UPDATE teas.bank_accounts SET is_default = true WHERE company_id = @c AND id = @i", new ScopeState(c.Company, null, false), P("c", c.Company), P("i", Guid.Parse(b.Str("id")!)));   // no setter in SP4.2 (Q-D5)
        var denied = await M.SetActive("bank-account", (await M.Get($"/records/bank-account/{b.Str("id")}", c.Token)).Json, false, c.Token);
        MastersHost.Is(HttpStatusCode.Conflict, "record.in_use", denied);
        Assert.Equal("เป็นบัญชีตั้งต้นของเอกสารรับ/จ่ายเงินของบริษัท ปิดใช้งานไม่ได้", MastersHost.Detail(denied));
        Assert.Equal("ปิดใช้งานไม่ได้", denied.Json.GetProperty("title").GetString());   // the mock's title
        Assert.True((await M.Get($"/records/bank-account/{b.Str("id")}", c.Token)).Json.GetProperty("active").GetBoolean());
        Assert.Equal(0L, await P8.AuditCount(H, c.Company, "record.bank-account.deactivate"));
        MastersHost.Is(HttpStatusCode.OK, null, await M.SetActive("bank-account", other.Json, false, c.Token));
        Assert.Equal(1L, await P8.AuditCount(H, c.Company, "record.bank-account.deactivate"));
        // the default flag is server-owned: a body never sets it, an edit keeps it
        var kept = await M.Update("bank-account", (await M.Get($"/records/bank-account/{b.Str("id")}", c.Token)).Json, new() { ["default"] = false, ["accountName"] = "ใหม่" }, c.Token);
        Assert.True(kept.Json.GetProperty("default").GetBoolean());
    }

    // ---------------------------------------------------------------- route 9: the bank GL accounts

    [Fact]
    public async Task TheBankGlListNamesTheCashAndBankAccountsAndWhichAreTaken()
    {
        var c = await M.NewAsync(chart: true);
        async Task<Dictionary<string, (string Sub, bool Taken)>> List() =>
            (await M.Get("/finance/bank-gl-accounts", c.Token)).Json.EnumerateArray().ToDictionary(x => x.GetProperty("code").GetString()!, x => (x.GetProperty("subClass").GetString()!, x.GetProperty("taken").GetBoolean()));
        var before = await List();
        Assert.Equal(("cash", false), before["1110"]);
        Assert.Equal(("bank", true), before["1120"]);   // claimed by the keyless Cash rule
        Assert.Equal(("bank", false), before["1121"]);
        Assert.DoesNotContain("1130", before.Keys);
        Assert.Equal(new[] { "1110", "1120", "1121", "1122", "1123" }, before.Keys.Order().ToArray());
        await M.Create("bank-account", Bank("1121"), c.Token);
        Assert.Equal(("bank", true), (await List())["1121"]);
        await PostAsync(c, "1123", "4200");
        Assert.True((await List())["1123"].Taken);   // posted for something else
        var op = await M.NewAsync(role: "operator");
        MastersHost.Is(HttpStatusCode.OK, null, await M.Get("/finance/bank-gl-accounts", op.Token));   // bank.read is enough
    }

    // ---------------------------------------------------------------- routes 6-8

    [Fact]
    public async Task PartiesAndItemsExcludeInactiveRecords_FilterAndSearch_AndAnItemUsageOutsideSalesOrPurchaseIs422()
    {
        var c = await M.NewAsync();
        var a = await M.Create("customer", MastersHost.Customer("C-1", name: "ร้านก"), c.Token);
        var v = await M.Create("vendor", MastersHost.Customer("V-1", name: "ร้านข").With("taxId", P8.Tin("110170000002")).With("bankName", "kbank"), c.Token);
        var off = await M.Create("customer", MastersHost.Customer("C-2", name: "ร้านปิด"), c.Token);
        await M.SetActive("customer", off.Json, false, c.Token);
        var all = (await M.Get("/parties", c.Token)).Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(new[] { "C-1", "V-1" }, all.Select(x => x.GetProperty("code").GetString()).ToArray());
        Assert.Equal("vendor", (await M.Get("/parties?kind=vendor", c.Token)).Json.GetProperty("items")[0].GetProperty("kind").GetString());
        Assert.Single((await M.Get("/parties?q=" + P8.Tin("110170000002"), c.Token)).Json.GetProperty("items").EnumerateArray());   // q reaches the taxId
        Assert.Single((await M.Get("/parties?limit=1", c.Token)).Json.GetProperty("items").EnumerateArray());
        var vrow = all[1];
        Assert.Equal(("no", 0), (vrow.GetProperty("vatStatus").GetString(), vrow.GetProperty("paymentTermDays").GetInt32()));
        Assert.True(vrow.TryGetProperty("usualItemIds", out _));

        await M.Create("item", MastersHost.Item("I-1"), c.Token);
        await M.Create("item", MastersHost.Item("I-2").With("usageSales", false).With("usagePurchase", true), c.Token);
        var i3 = await M.Create("item", MastersHost.Item("I-3"), c.Token);
        await M.SetActive("item", i3.Json, false, c.Token);
        Assert.Equal(new[] { "I-1", "I-2" }, (await M.Get("/items", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
        Assert.Equal(new[] { "I-2" }, (await M.Get("/items?usage=purchase", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
        Assert.Equal(new[] { "I-1" }, (await M.Get("/items?usage=sales", c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToArray());
        var one = (await M.Get("/items?q=i-2", c.Token)).Json.GetProperty("items")[0];
        Assert.Equal(("purchase", false, true, "0.00"), ("purchase", one.GetProperty("usage").GetProperty("sales").GetBoolean(), one.GetProperty("usage").GetProperty("purchase").GetBoolean(), one.GetProperty("unitPrice").GetString()));
        var bad = await M.Get("/items?usage=x", c.Token);
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "items.invalid_usage", bad);
        var op = await M.NewAsync(role: "operator");
        MastersHost.Is(HttpStatusCode.OK, null, await M.Get("/items", op.Token));
        Assert.Equal(HttpStatusCode.OK, (await M.Get("/parties", op.Token)).Status);
    }

    [Fact]
    public async Task SearchMixesDocumentsPartiesAndPages_WithHrefsFromTheTypeTable_AndDropsWhatTheCompanyCannotUse()
    {
        var c = await M.NewAsync();
        var cust = await M.Create("customer", MastersHost.Customer("C-1", name: "ลูกค้าตัวอย่าง"), c.Token);
        var scope = new ScopeState(c.Company, null, false);
        var docId = Guid.NewGuid();
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, number, status, correction_class, document_date, created_by, created_by_kind, party_id, party) VALUES (@c, @i, 'JV', 'JV-2026-0001', 'issued', 'L', DATE '2026-01-15', '{}', 'user', @p, '{\"name\":\"ชื่อตอนออกเอกสาร\"}'::jsonb)",
            scope, P("c", c.Company), P("i", docId), P("p", Guid.Parse(cust.Str("id")!)));
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, number, status, correction_class, document_date, created_by, created_by_kind, header) VALUES (@c, gen_random_uuid(), 'JV', 'JV-2026-OB1', 'issued', 'L', DATE '2026-01-15', '{}', 'user', '{\"obBatchId\":\"b\"}')",
            scope, P("c", c.Company));
        async Task<List<JsonElement>> Hits(string q, string? token = null) => [.. (await M.Get("/search?q=" + Uri.EscapeDataString(q), token ?? c.Token)).Json.GetProperty("items").EnumerateArray().Select(x => x.Clone())];
        Assert.Empty(await Hits(""));
        var docs = await Hits("jv-2026");
        Assert.Single(docs);   // an opening-balance batch is never a hit
        Assert.Equal(("doc", docId.ToString(), "JV-2026-0001 · ชื่อตอนออกเอกสาร", $"/accounting/journal-vouchers/{docId}"),
            (docs[0].GetProperty("kind").GetString(), docs[0].GetProperty("id").GetString(), docs[0].GetProperty("label").GetString(), docs[0].GetProperty("href").GetString()));
        var mixed = await Hits("ลูกค้า");
        Assert.Equal(new[] { "party", "page" }, mixed.Select(x => x.GetProperty("kind").GetString()).ToArray());
        Assert.Equal($"/master/customers/{cust.Str("id")}", mixed[0].GetProperty("href").GetString());
        Assert.Equal(("/master/customers", "/master/customers"), (mixed[1].GetProperty("id").GetString(), mixed[1].GetProperty("href").GetString()));
        Assert.Equal("/sales/tax-invoices", (await Hits("ใบกำกับ")).Single().GetProperty("href").GetString());   // a VAT company: TI is available
        Assert.Equal("/", (await Hits("หน้าหลัก")).Single().GetProperty("href").GetString());
        var nv = await M.NewAsync(vat: false);
        Assert.Empty(await Hits("ใบกำกับ", nv.Token));   // TI is vat-only: dropped for a non-VAT company
        Assert.Equal("/sales/receipts", (await Hits("ใบเสร็จ", nv.Token)).Single().GetProperty("href").GetString());
        var op = await M.NewAsync(role: "operator");   // no doc.JV.read: another company anyway, the party hit needs party.read (held)
        Assert.Empty(await Hits("jv-2026", op.Token));
    }

    // ---------------------------------------------------------------- review round 1 (opus REJECT): B1, S2, S3, S4, S5, S6

    /// <summary>A posting in flight (shared posting-config lock held, lines on the GL account, uncommitted); <paramref name="act"/> runs while it is open and must not finish; then it commits and the result is returned.</summary>
    async Task<Res> WaitsForAnInFlightPostingAsync(MastersHost.Co c, string glCode, Func<Task<Res>> act)
    {
        var inserted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var posting = Task.Run(() => PostAsync(c, glCode, "4200", async () => { inserted.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(30)); }));
        try
        {
            await inserted.Task.WaitAsync(TimeSpan.FromSeconds(30));
            var write = act();
            await Task.Delay(1000);
            Assert.False(write.IsCompleted, "the bank write must wait for the in-flight posting (the posting holds the posting-config lock shared)");
            release.SetResult();
            await posting;
            return await write.WaitAsync(TimeSpan.FromSeconds(30));
        }
        finally { release.TrySetResult(); }
    }

    [Fact]
    public async Task B1_ABankCreateTakesTheConfigLockFirst_SoItWaitsForAnInFlightPostingAndThenSeesTheGlAccountPosted()
    {
        var c = await M.NewAsync(chart: true);
        var r = await WaitsForAnInFlightPostingAsync(c, "1123", () => M.Create("bank-account", Bank("1123"), c.Token));
        MastersHost.Is(HttpStatusCode.UnprocessableEntity, "record.invalid", r);
        Assert.StartsWith("มีรายการบัญชีลงที่บัญชีแยกประเภทนี้แล้ว (เอกสาร ", MastersHost.Field(r, "accountCode"));
    }

    [Fact]
    public async Task B1_ABankUpdateTakesTheConfigLockFirst_SoItWaitsForAnInFlightPostingAndThenFreezesTheGlAccount()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        var r = await WaitsForAnInFlightPostingAsync(c, "1121", () => M.Update("bank-account", b.Json, new() { ["accountCode"] = "1122" }, c.Token));
        MastersHost.Invalid(r, "accountCode", "แก้ไม่ได้หลังจากมีรายการบัญชีแล้ว");
    }

    [Fact]
    public async Task B1_ADeactivateTakesTheConfigLockToo()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        var r = await WaitsForAnInFlightPostingAsync(c, "1121", () => M.SetActive("bank-account", b.Json, false, c.Token));
        MastersHost.Is(HttpStatusCode.OK, null, r);
    }

    [Fact]
    public async Task S3_TwoConcurrentCreatesOnOneGlAccountOrOneAccountNumber_ExactlyOneWins_TheOtherIsAFieldError_Never500()
    {
        var c = await M.NewAsync(chart: true);
        var sameGl = await Task.WhenAll(M.Create("bank-account", Bank("1121", no: "111-1-11111-1"), c.Token), M.Create("bank-account", Bank("1121", no: "222-2-22222-2"), c.Token));
        Assert.Equal(1, sameGl.Count(x => x.Status == HttpStatusCode.Created));
        var lost = sameGl.Single(x => x.Status != HttpStatusCode.Created);
        MastersHost.Invalid(lost, "accountCode", "บัญชีแยกประเภทนี้ผูกกับบัญชีอื่นแล้ว (หนึ่งบัญชีธนาคารต่อหนึ่งบัญชีแยกประเภท)");
        var sameNo = await Task.WhenAll(M.Create("bank-account", Bank("1122", no: "333-3-33333-3"), c.Token), M.Create("bank-account", Bank("1123", no: "3333333333"), c.Token));
        Assert.Equal(1, sameNo.Count(x => x.Status == HttpStatusCode.Created));
        MastersHost.Invalid(sameNo.Single(x => x.Status != HttpStatusCode.Created), "accountNo", "เลขที่บัญชีนี้ใช้แล้ว");
    }

    [Fact]
    public async Task S5a_EveryBankUpdateReassertsItsKeyedCashRule_EvenWhenTheGlAccountIsUnchanged()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121"), c.Token);
        var sql = "SELECT count(*) FROM teas.posting_rules WHERE company_id = @c AND level = 'default' AND role = 'Cash' AND key = @k";
        await H.ExecAsync("DELETE FROM teas.posting_rules WHERE company_id = @c AND key = @k", new ScopeState(c.Company, null, false), P("c", c.Company), P("k", b.Str("id")));
        Assert.Equal(0L, await H.ScalarAsync<long>(sql, P("c", c.Company), P("k", b.Str("id"))));
        MastersHost.Is(HttpStatusCode.OK, null, await M.Update("bank-account", b.Json, new() { ["accountName"] = "ชื่อใหม่" }, c.Token));
        Assert.Equal(1L, await H.ScalarAsync<long>(sql, P("c", c.Company), P("k", b.Str("id"))));
        Assert.Equal("1121", await H.ScalarAsync<string>("SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE r.company_id = @c AND r.key = @k", P("c", c.Company), P("k", b.Str("id"))));
        var again = await M.Update("bank-account", (await M.Get($"/records/bank-account/{b.Str("id")}", c.Token)).Json, new() { ["accountName"] = "ชื่อสาม" }, c.Token);
        MastersHost.Is(HttpStatusCode.OK, null, again);
        Assert.Equal(1L, await H.ScalarAsync<long>("SELECT version FROM teas.posting_rules WHERE company_id = @c AND key = @k", P("c", c.Company), P("k", b.Str("id"))));   // an unchanged rule is not rewritten
    }

    [Fact]
    public async Task S5b_PostingRoutes10And11RefuseABankKeyedCashRule_409ControlInUse_FixItOnTheBankAccount()
    {
        var c = await M.NewAsync(chart: true);
        var b = await M.Create("bank-account", Bank("1121", name: "บัญชีออมทรัพย์"), c.Token);
        var id = Uri.EscapeDataString($"default|{b.Str("id")}|Cash");
        var put = await M.Send(HttpMethod.Put, $"/settings/posting/rules/{id}", new { accountCode = "1122", version = 1 }, c.Token);
        MastersHost.Is(HttpStatusCode.Conflict, "posting.control_in_use", put);
        Assert.Equal("กฎบัญชีนี้เป็นของบัญชีธนาคาร บัญชีออมทรัพย์ — แก้ที่หน้าบัญชีธนาคาร", MastersHost.Detail(put));
        var del = await M.Send(HttpMethod.Delete, $"/settings/posting/rules/{id}?version=1", null, c.Token);
        MastersHost.Is(HttpStatusCode.Conflict, "posting.control_in_use", del);
        Assert.Equal("กฎบัญชีนี้เป็นของบัญชีธนาคาร บัญชีออมทรัพย์ — แก้ที่หน้าบัญชีธนาคาร", MastersHost.Detail(del));
        Assert.Equal("1121", await H.ScalarAsync<string>("SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE r.company_id = @c AND r.key = @k", P("c", c.Company), P("k", b.Str("id"))));
    }

    [Fact]
    public async Task S4_NegativeRightsOnRoutes6_7_9_AndSearchHitsFollowTheCallersRightsInOneCompany()
    {
        var c = await M.NewAsync(chart: true);
        var none = await P8.RoleAsync(H, c.Company, "ไม่มีสิทธิ์", "settings.manage");   // a member holding none of party / item / bank / doc.JV rights
        var (_, noneToken, _) = await P8.MemberAsync(H, c.Company, none.ToString());
        foreach (var path in new[] { "/parties", "/items", "/finance/bank-gl-accounts" })
            MastersHost.Is(HttpStatusCode.Forbidden, "auth.forbidden", await M.Get(path, noneToken));
        // search: any member may call it, the hits are filtered by what the caller holds
        var cust = await M.Create("customer", MastersHost.Customer("C-1", name: "ลูกค้าตัวอย่าง"), c.Token);
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, number, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, gen_random_uuid(), 'JV', 'JV-2026-0009', 'issued', 'L', DATE '2026-01-15', '{}', 'user')", new ScopeState(c.Company, null, false), P("c", c.Company));
        async Task<string[]> Kinds(string token, string q) => [.. (await M.Get("/search?q=" + Uri.EscapeDataString(q), token)).Json.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("kind").GetString()!)];
        Assert.Equal(new[] { "doc" }, await Kinds(c.Token, "jv-2026-0009"));
        Assert.Equal(new[] { "party", "page" }, await Kinds(c.Token, "ลูกค้า"));
        Assert.Empty(await Kinds(noneToken, "jv-2026-0009"));
        Assert.Equal(new[] { "page" }, await Kinds(noneToken, "ลูกค้า"));   // no party.read: the party hit is gone, the page stays
        var docOnly = await P8.RoleAsync(H, c.Company, "เอกสารอย่างเดียว", "doc.JV.read");
        var (_, docToken, _) = await P8.MemberAsync(H, c.Company, docOnly.ToString());
        Assert.Equal(new[] { "doc" }, await Kinds(docToken, "jv-2026-0009"));
        var partyOnly = await P8.RoleAsync(H, c.Company, "คู่ค้าอย่างเดียว", "party.read");
        var (_, partyToken, _) = await P8.MemberAsync(H, c.Company, partyOnly.ToString());
        Assert.Empty(await Kinds(partyToken, "jv-2026-0009"));
        Assert.Equal(new[] { "party", "page" }, await Kinds(partyToken, "ลูกค้า"));
        Assert.NotNull(cust.Str("id"));
    }

    [Fact]
    public async Task S4_TheAuditRowsCarryTheBeforeAndAfterOfACreateAnUpdateAndADeactivate()
    {
        var c = await M.NewAsync();
        var r = await M.Create("customer", MastersHost.Customer("C-1", name: "ก่อน"), c.Token);
        Assert.Null(await P8.AuditJson(H, c.Company, "record.customer.create", "before"));
        Assert.Contains("\"name\": \"ก่อน\"", await P8.AuditJson(H, c.Company, "record.customer.create", "after") ?? "");
        var upd = await M.Update("customer", r.Json, new() { ["name"] = "หลัง" }, c.Token);
        Assert.Contains("\"name\": \"ก่อน\"", await P8.AuditJson(H, c.Company, "record.customer.update", "before") ?? "");
        Assert.Contains("\"name\": \"หลัง\"", await P8.AuditJson(H, c.Company, "record.customer.update", "after") ?? "");
        await M.SetActive("customer", upd.Json, false, c.Token);
        Assert.Contains("\"active\": true", await P8.AuditJson(H, c.Company, "record.customer.deactivate", "before") ?? "");
        Assert.Contains("\"active\": false", await P8.AuditJson(H, c.Company, "record.customer.deactivate", "after") ?? "");
    }

    // ---------------------------------------------------------------- the copied tables equal the frontend's

    static string Frontend(string rel)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "global.json"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d!.Parent!.FullName, "frontend", "src", rel));
    }

    [Fact]
    public void TheCopiedBankWhtAndScreenTablesEqualTheFrontendFiles()
    {
        Assert.Equal(Regex.Matches(Regex.Match(Frontend("records/bank-accounts.ts"), @"export const BANKS = \[(.*?)\];").Groups[1].Value, "'([^']+)'").Select(m => m.Groups[1].Value), MasterLists.Banks);
        Assert.Equal(Regex.Matches(Frontend("mocks/fixtures/wht-types.ts"), @"^\s*\['([A-Z-]+)', '[^']*', \d+, '", RegexOptions.Multiline).Select(m => m.Groups[1].Value), MasterLists.WhtTypes);
        var contract = Frontend("contract/documents.ts");
        var block = contract[contract.IndexOf("export const DOC_TYPES", StringComparison.Ordinal)..];
        block = block[..block.IndexOf("};", StringComparison.Ordinal)];
        var vat = Regex.Matches(block, @"(\w+): \{ class: '.', vat: '([a-z-]+)'").ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var dir = Path.Combine(new DirectoryInfo(AppContext.BaseDirectory).Parent!.FullName);
        var paths = new Dictionary<string, string>();
        var root = AppContext.BaseDirectory;
        var d = new DirectoryInfo(root);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "global.json"))) d = d.Parent;
        foreach (var f in Directory.GetFiles(Path.Combine(d!.Parent!.FullName, "frontend", "src", "descriptors"), "*.ts").Where(f => !f.EndsWith("index.ts") && !f.EndsWith(".test.ts")))
        {
            var ts = File.ReadAllText(f);
            paths[Regex.Match(ts, @"type: '(\w+)'").Groups[1].Value] = Regex.Match(ts, @"basePath: '([^']+)'").Groups[1].Value;
        }
        Assert.Equal(21, paths.Count);
        Assert.Equal(paths.Select(p => (p.Key, p.Value, vat[p.Key])).Order(), DocScreens.Types.Select(p => (p.Key, p.Value.BasePath, p.Value.Vat)).Order());
        Assert.NotNull(dir);
    }
}
