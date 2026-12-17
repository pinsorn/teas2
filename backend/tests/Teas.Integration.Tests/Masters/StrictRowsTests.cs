using System.Net;
using System.Text.Json;
using Teas.App;
using Teas.App.Masters;
using Teas.App.Platform;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Masters;

// SP4.2 D2 follow-up: every real answer of routes 1-9 is deserialized into its MasterRows record with strict options, so a renamed, extra or missing Row key fails a gate
// (the records are what the OpenAPI document and the TypeScript conformance lines are generated from).
public sealed class StrictRowsTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    MastersHost M => new(H);

    static readonly JsonSerializerOptions Strict = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        // a constructor parameter with no default is a required member (the record's positional members without `= null`)
        TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver
        {
            Modifiers = { ti => { foreach (var p in ti.Properties) if (p.AssociatedParameter is { HasDefaultValue: false }) p.IsRequired = true; } },
        },
    };

    static T Read<T>(Res r, HttpStatusCode status = HttpStatusCode.OK)
    {
        Assert.True(r.Status == status, $"{r.Status}: {r.Raw}");
        return JsonSerializer.Deserialize<T>(r.Raw, Strict) ?? throw new InvalidOperationException("null body: " + r.Raw);
    }

    [Fact]
    public async Task EveryRealAnswerOfRoutes1To9DeserializesIntoItsRecordWithNoMissingAndNoExtraMember()
    {
        var c = await M.NewAsync(chart: true);
        var cat = (await H.ScalarAsync<string>("SELECT code FROM teas.expense_categories WHERE company_id = @c ORDER BY code LIMIT 1", P8.P("c", c.Company)))!;

        // one fully filled row of each kind (every optional member present), then the same row through get / list / update / active
        var item = Read<ItemRow>(await M.Create("item", MastersHost.Item("I-1", "service").With("unitPrice", "1500.50").With("taxCode", "Z0").With("whtTypeCode", "SVC").With("usagePurchase", true).With("expenseCategory", cat), c.Token), HttpStatusCode.Created);
        var customer = Read<CustomerRow>(await M.Create("customer", MastersHost.Customer("C-1", "yes", "juristic").With("nameEn", "Customer").With("taxId", P8.Tin("110170000001")).With("branchCode", "00000")
            .With("address", "กรุงเทพฯ").With("phone", "02").With("email", "a@b.test").With("partyGroup", "major").With("defaultWhtTypeCode", "SVC").With("notes", "n").With("paymentTermDays", 30), c.Token), HttpStatusCode.Created);
        var vendor = Read<VendorRow>(await M.Create("vendor", MastersHost.Customer("V-1", "no", "foreign").With("nameEn", "Vendor").With("phone", "03").With("email", "v@b.test").With("vatDRegistered", true)
            .With("bankName", "ธนาคาร").With("bankAccountNo", "123").With("bankAccountName", "ชื่อบัญชี").With("usualItemIds", new[] { item.Id }), c.Token), HttpStatusCode.Created);
        var bank = Read<BankAccountRow>(await M.Create("bank-account", new Dictionary<string, object?> { ["kind"] = "bank", ["bankName"] = "kbank", ["accountNo"] = "123-4-56789-0", ["accountName"] = "x", ["accountCode"] = "1121" }, c.Token), HttpStatusCode.Created);
        var cash = Read<BankAccountRow>(await M.Create("bank-account", new Dictionary<string, object?> { ["kind"] = "cash", ["accountName"] = "เงินสด", ["accountCode"] = "1110" }, c.Token), HttpStatusCode.Created);
        Assert.Equal(("C-1", "V-1", "I-1", "1121", "1110"), (customer.Code, vendor.Code, item.Code, bank.Code, cash.Code));

        foreach (var (kind, id) in new[] { ("customer", customer.Id), ("vendor", vendor.Id), ("item", item.Id), ("bank-account", bank.Id) })
        {
            var row = (await M.Get($"/records/{kind}/{id}", c.Token)).Json;
            switch (kind)
            {
                case "customer": { Read<CustomerRow>(await M.Get($"/records/{kind}/{id}", c.Token)); Read<Page<CustomerRow>>(await M.Get($"/records/{kind}?active=all", c.Token)); var upd = await M.Update(kind, row, new(), c.Token); Read<CustomerRow>(upd); Read<CustomerRow>(await M.SetActive(kind, upd.Json, false, c.Token)); break; }
                case "vendor": { Read<VendorRow>(await M.Get($"/records/{kind}/{id}", c.Token)); Read<Page<VendorRow>>(await M.Get($"/records/{kind}?active=all", c.Token)); var upd = await M.Update(kind, row, new(), c.Token); Read<VendorRow>(upd); Read<VendorRow>(await M.SetActive(kind, upd.Json, false, c.Token)); break; }
                case "item": { Read<ItemRow>(await M.Get($"/records/{kind}/{id}", c.Token)); Read<Page<ItemRow>>(await M.Get($"/records/{kind}?active=all", c.Token)); var upd = await M.Update(kind, row, new(), c.Token); Read<ItemRow>(upd); Read<ItemRow>(await M.SetActive(kind, upd.Json, false, c.Token)); break; }
                default: { Read<BankAccountRow>(await M.Get($"/records/{kind}/{id}", c.Token)); Read<Page<BankAccountRow>>(await M.Get($"/records/{kind}?active=all", c.Token)); var upd = await M.Update(kind, row, new(), c.Token); Read<BankAccountRow>(upd); Read<BankAccountRow>(await M.SetActive(kind, upd.Json, false, c.Token)); break; }
            }
        }
        // a vendor and a customer with nothing optional filled, and the vendor re-activated for the lookups
        Read<CustomerRow>(await M.Create("customer", MastersHost.Customer("C-2"), c.Token), HttpStatusCode.Created);
        Read<VendorRow>(await M.Create("vendor", MastersHost.Customer("V-2"), c.Token), HttpStatusCode.Created);

        // lookups (active only): re-activate what the loop switched off
        foreach (var (kind, id) in new[] { ("vendor", vendor.Id), ("item", item.Id), ("customer", customer.Id) })
            await M.SetActive(kind, (await M.Get($"/records/{kind}/{id}", c.Token)).Json, true, c.Token);
        var parties = Read<Page<PartySummary>>(await M.Get("/parties", c.Token));
        Assert.Equal(4, parties.Items.Count);
        Assert.NotNull(parties.Items.Single(p => p.Code == "V-1").BankAccount);
        Assert.NotNull(parties.Items.Single(p => p.Code == "V-1").Contact);
        Assert.NotNull(parties.Items.Single(p => p.Code == "C-1").Contact);
        var items = Read<Page<ItemSummary>>(await M.Get("/items", c.Token));
        Assert.Equal("SVC", items.Items.Single().WhtTypeCode);

        // search: a document hit, a party hit and a page hit
        await H.ExecAsync("INSERT INTO teas.documents (company_id, id, type, number, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, gen_random_uuid(), 'JV', 'JV-2026-0001', 'issued', 'L', DATE '2026-01-15', '{}', 'user')",
            new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        Assert.Equal("doc", Read<SearchResult>(await M.Get("/search?q=jv-2026", c.Token)).Items.Single().Kind);
        Assert.Equal(new[] { "page", "party" }, Read<SearchResult>(await M.Get("/search?q=" + Uri.EscapeDataString("ลูกค้า"), c.Token)).Items.Select(h => h.Kind).Distinct().Order().ToArray());

        var gl = Read<BankGlAccount[]>(await M.Get("/finance/bank-gl-accounts", c.Token));
        Assert.Contains(gl, a => a is { Code: "1121", Taken: true });
    }

    [Fact]
    public void TheStrictOptionsReallyRejectAMissingOrAnExtraMember()
    {
        const string good = """{"code":"1121","nameTh":"x","subClass":"bank","taken":false}""";
        Assert.NotNull(JsonSerializer.Deserialize<BankGlAccount>(good, Strict));
        Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize<BankGlAccount>("""{"code":"1121","nameTh":"x","subClass":"bank"}""", Strict));   // a missing member
        Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize<BankGlAccount>("""{"code":"1121","nameTh":"x","subClass":"bank","taken":false,"extra":1}""", Strict));   // a renamed / extra member
    }
}
