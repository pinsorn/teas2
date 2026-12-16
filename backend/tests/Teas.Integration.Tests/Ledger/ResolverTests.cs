using Teas.Domain;
using Teas.Domain.Ledger;
using static Teas.Integration.Tests.Harness.LedgerHost;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L2 step 1: the resolver (4.4): item > category > party group > document type > default (L-F10, SV-02)
public sealed class ResolverTests : LedgerTestBase
{
    Task Rule(string level, string? key, string role, string account) => H.ExecAsync(
        "INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT @c, @l, @k, @r, id FROM teas.accounts WHERE company_id = @c AND code = @a",
        ("l", level), ("k", (object?)key ?? DBNull.Value), ("r", role), ("a", account));

    string AccountOf(ResolveContext ctx, AccountingRole role = AccountingRole.Expense) =>
        H.Run(k => k.Preview(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, new RoleLine(role, 100, 0, ctx), new AccountLine("4200", 0, 100, "c")))).Lines[0].AccountCode;

    string RuleOf(ResolveContext ctx, AccountingRole role = AccountingRole.Expense) =>
        H.Run(k => k.Preview(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, new RoleLine(role, 100, 0, ctx), new AccountLine("4200", 0, 100, "c")))).Lines[0].Rule;

    [Fact]
    public async Task TheFirstMatchingTierWinsInTheOrderItemCategoryPartyGroupDocTypeDefault()
    {
        var all = new ResolveContext(DocType: DocType.PO, ItemId: "ITEM-1", ExpenseCategory: "rent", PartyGroup: "vip");
        Assert.Equal("5110", AccountOf(all));   // the template has a category rule for rent (5110)
        // category rent exists in the template (5110): it beats the default
        Assert.Equal("5110", AccountOf(new ResolveContext(ExpenseCategory: "rent")));
        await Rule("docType", "PO", "Expense", "5160");
        Assert.Equal("5160", AccountOf(new ResolveContext(DocType: DocType.PO)));
        Assert.Equal("5110", AccountOf(new ResolveContext(DocType: DocType.PO, ExpenseCategory: "rent")));   // category beats document type
        await Rule("partyGroup", "vip", "Expense", "5140");
        Assert.Equal("5140", AccountOf(new ResolveContext(DocType: DocType.PO, PartyGroup: "vip")));   // party group beats document type
        Assert.Equal("5110", AccountOf(new ResolveContext(PartyGroup: "vip", ExpenseCategory: "rent")));   // category beats party group
        await Rule("item", "ITEM-1", "Expense", "5130");
        Assert.Equal("5130", AccountOf(all));   // an item rule beats every other tier (SV-02: an item beats the default)
        Assert.Equal("5100", AccountOf(new ResolveContext(ItemId: "OTHER")));
        Assert.Equal("หมวด rent: Expense → 5110", RuleOf(new ResolveContext(ExpenseCategory: "rent")));
        Assert.Equal("สินค้า/บริการ ITEM-1: Expense → 5130", RuleOf(all));
        Assert.Equal("ค่าเริ่มต้นบริษัท: Expense → 5100", RuleOf(NoCtx));
    }

    [Fact]
    public async Task TheDefaultTierTriesWhtFormThenBankAccountThenOutcomeThenTheKeylessRule()
    {
        Assert.Equal("2132", AccountOf(new ResolveContext(WhtForm: WhtForm.PND53), AccountingRole.WhtPayable));
        Assert.Equal("2133", AccountOf(new ResolveContext(WhtForm: WhtForm.PND1), AccountingRole.WhtPayable));
        Assert.Equal("2131", AccountOf(NoCtx, AccountingRole.WhtPayable));   // no form: the keyless default
        Assert.Equal("2131", AccountOf(new ResolveContext(WhtForm: WhtForm.PND3), AccountingRole.WhtPayable));   // a form without its own rule falls through to the keyless one
        Assert.Equal("4210", AccountOf(NoCtx, AccountingRole.DisposalGainLoss));
        Assert.Equal("5500", AccountOf(new ResolveContext(Outcome: DisposalOutcome.Loss), AccountingRole.DisposalGainLoss));
        var bank = Guid.NewGuid().ToString();
        await Rule("default", bank, "Cash", "1121");
        Assert.Equal("1121", AccountOf(new ResolveContext(BankAccountId: bank), AccountingRole.Cash));
        Assert.Equal("1120", AccountOf(NoCtx, AccountingRole.Cash));
    }

    [Fact]
    public async Task ARoleWithNoRuleIsUnresolvedAndARuleOntoAnUnpostableAccountIsInvalid()
    {
        await H.ExecAsync("DELETE FROM teas.posting_rules WHERE company_id = @c AND role = 'Expense' AND level = 'default'");
        var unresolved = Refused(() => AccountOf(NoCtx));
        Assert.Equal("posting.unresolved", unresolved.Code);
        Assert.Contains("Expense", unresolved.Detail);
        await Rule("default", null, "Expense", "5000");   // 5000 is a header
        Assert.Equal("posting.invalid_rule", Refused(() => AccountOf(NoCtx)).Code);
        Assert.Equal(0, await CountEntriesAsync());
    }

    [Fact]
    public async Task PostingStoresTheRoleTheLevelAndTheKeyOfTheRuleThatDecided()
    {
        var posted = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new RoleLine(AccountingRole.Expense, 100, 0, new ResolveContext(ExpenseCategory: "rent")), new RoleLine(AccountingRole.Revenue, 0, 100, NoCtx))));
        Assert.Equal("Expense|category|rent", await H.ScalarAsync<string>("SELECT role || '|' || rule_level || '|' || rule_key FROM teas.journal_lines WHERE entry_id = @e AND account_code = '5110'", ("e", posted.EntryId)));
        Assert.Equal("Revenue|default|", await H.ScalarAsync<string>("SELECT role || '|' || rule_level || '|' || coalesce(rule_key, '') FROM teas.journal_lines WHERE entry_id = @e AND account_code = '4100'", ("e", posted.EntryId)));
    }

    [Fact]
    public async Task TheAssetClassKeyResolvesInTheCategoryTierAndTheExpenseCategoryStillWins()
    {
        Assert.Equal("1210", AccountOf(new ResolveContext(AssetClass: "equipment"), AccountingRole.FixedAsset));
        Assert.Equal("1220", AccountOf(new ResolveContext(AssetClass: "vehicle"), AccountingRole.FixedAsset));
        Assert.Equal("1211", AccountOf(new ResolveContext(AssetClass: "equipment"), AccountingRole.AccumulatedDepreciation));
        await Rule("category", "rent", "FixedAsset", "1220");
        Assert.Equal("1220", AccountOf(new ResolveContext(ExpenseCategory: "rent", AssetClass: "equipment"), AccountingRole.FixedAsset));   // expense category is tried first
    }

    [Fact]
    public async Task ConflictingDefaultKeysAreTriedInTheOrderWhtFormBankAccountOutcome()
    {
        var bank = Guid.NewGuid().ToString();
        await Rule("default", bank, "WhtPayable", "2134");
        Assert.Equal("2132", AccountOf(new ResolveContext(WhtForm: WhtForm.PND53, BankAccountId: bank), AccountingRole.WhtPayable));   // form beats bank
        Assert.Equal("2134", AccountOf(new ResolveContext(BankAccountId: bank), AccountingRole.WhtPayable));
        await Rule("default", bank, "DisposalGainLoss", "5210");
        Assert.Equal("5210", AccountOf(new ResolveContext(BankAccountId: bank, Outcome: DisposalOutcome.Loss), AccountingRole.DisposalGainLoss));   // bank beats outcome
        Assert.Equal("5500", AccountOf(new ResolveContext(Outcome: DisposalOutcome.Loss), AccountingRole.DisposalGainLoss));
    }

    [Fact]
    public async Task PreviewReturnsTheWinningRulePerResolvedRoleLineAndNoneForAnAccountLine()
    {
        var preview = H.Run(k => k.PreviewFull(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new RoleLine(AccountingRole.Expense, 100, 0, new ResolveContext(ExpenseCategory: "rent")), new RoleLine(AccountingRole.Revenue, 0, 100, NoCtx))));
        Assert.Equal([new RuleWinner(AccountingRole.Expense, PostingLevel.Category, "rent", "5110", "ค่าเช่า", "หมวด rent: Expense → 5110"),
            new RuleWinner(AccountingRole.Revenue, PostingLevel.Default, null, "4100", preview.Winners[1].AccountName, "ค่าเริ่มต้นบริษัท: Revenue → 4100")], preview.Winners);
        var plain = H.Run(k => k.PreviewFull(Simple("2026-12-05", Placement.Strict)));
        Assert.Empty(plain.Winners);
        await Task.CompletedTask;
    }
}
