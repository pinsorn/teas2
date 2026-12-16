using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L2 blind acceptance tests (part of L2AcceptanceTests; helpers in L2AcceptanceTests.cs).
public sealed partial class L2AcceptanceTests
{
    // =====================================================================================================
    // L-I22  PartyLineTests (4.2 step 2)
    // =====================================================================================================

    [Fact]
    public async Task L_I22_ALineNamingAPartyStoresThePartyIdAndTheNameAsItIsNowAndLaterRenamesDoNotChangeIt()
    {
        var co = await NewCompanyAsync();
        var party = await NewPartyAsync(co, "ผู้ขาย เอ");
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0, party: party), A("1110", 0, 100)]));
        var l = (await Lines(co, posted.EntryId)).Single(x => x.PartyId is not null);
        Assert.Equal(party, l.PartyId);
        Assert.Equal("ผู้ขาย เอ", l.PartyName);
        Assert.Null((await Lines(co, posted.EntryId)).Single(x => x.Code == "1110").PartyId);

        await Setup(co, "UPDATE teas.parties SET name = 'ผู้ขาย บี' WHERE company_id = @c AND id = @p", ("p", party));
        Assert.Equal("ผู้ขาย เอ", (await Lines(co, posted.EntryId)).Single(x => x.PartyId is not null).PartyName);
        var again = await Post(co, Intent(Src(), "2026-03-11", Placement.Strict, [A("5110", 100, 0, party: party), A("1110", 0, 100)]));
        Assert.Equal("ผู้ขาย บี", (await Lines(co, again.EntryId)).Single(x => x.PartyId is not null).PartyName);   // "the party's name NOW"
    }

    [Fact]
    public async Task L_I22_APartyOfAnotherCompanyIsLedgerInvariant500AndNothingIsWritten()
    {
        var co = await NewCompanyAsync();
        var other = await NewCompanyAsync();
        var foreign = await NewPartyAsync(other);
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0, party: foreign), A("1110", 0, 100)])));
        AssertRefused(e, "ledger.invariant", 500);
        Assert.Equal(0, await EntryCount(co));
        var unknown = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0, party: Guid.NewGuid()), A("1110", 0, 100)])));
        Assert.Equal("ledger.invariant", unknown.Code);
        Assert.Equal(0, await EntryCount(co));
    }

    // =====================================================================================================
    // L-I23  OpenItemTagTests (4.2 step 5; 4.4 item control accounts)
    // =====================================================================================================

    [Theory]
    [InlineData(AccountingRole.AR)]
    [InlineData(AccountingRole.AP)]
    [InlineData(AccountingRole.CustomerDeposit)]
    [InlineData(AccountingRole.VendorPrepayment)]
    public async Task L_I23_ARoleLineOnAnItemControlAccountNeedsBothPartyIdAndOpenItemId(AccountingRole role)
    {
        var co = await NewCompanyAsync();
        var party = await NewPartyAsync(co);
        IntentLine[] Lines2(Guid? p, Guid? oi) => [R(role, 10000, 0, NoCtx, p, oi), A("1110", 0, 10000)];

        foreach (var (p, oi) in new (Guid?, Guid?)[] { (null, null), (party, null), (null, Guid.NewGuid()) })
        {
            var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, Lines2(p, oi))));
            AssertRefused(e, "ledger.invariant", 500);
        }
        Assert.Equal(0, await EntryCount(co));
        var item = Guid.NewGuid();
        var ok = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, Lines2(party, item)));
        var line = (await Lines(co, ok.EntryId)).Single(l => l.Role == role.ToString());
        Assert.Equal(party, line.PartyId);
        Assert.Equal(item, line.OpenItem);
    }

    [Theory]
    [InlineData("AR")]
    [InlineData("AP")]
    [InlineData("CustomerDeposit")]
    [InlineData("VendorPrepayment")]
    public async Task L_I23_AnAccountLineOnTheKeylessDefaultAccountOfAnItemRoleIsTreatedTheSameWay(string role)
    {
        var co = await NewCompanyAsync();
        var code = await ControlAccountOf(co, role);
        var party = await NewPartyAsync(co);
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A(code, 100, 0), A("1110", 0, 100)])));
        AssertRefused(e, "ledger.invariant", 500);
        var ok = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A(code, 100, 0, party: party, oi: Guid.NewGuid()), A("1110", 0, 100)]));
        Assert.Equal(2, (await Lines(co, ok.EntryId)).Count);
    }

    [Fact]
    public async Task L_I23_ALineOnANonItemAccountNeedsNoTags()
    {
        var co = await NewCompanyAsync();
        var posted = await PostPair(co, "2026-03-10", Placement.Strict);
        Assert.All(await Lines(co, posted.EntryId), l => { Assert.Null(l.PartyId); Assert.Null(l.OpenItem); });
    }

    // =====================================================================================================
    // L-I26  PostedAccountTests (4.2 step 1)
    // =====================================================================================================

    [Fact]
    public async Task L_I26_AccountBySourceLineEqualsTheAccountTheStoredLineOfThatSourceLineCarries()
    {
        var co = await NewCompanyAsync();
        var (posted, _, _) = await RichOriginal(co);
        var lines = await Lines(co, posted.EntryId);
        Assert.Equal(new[] { "L1", "L2" }, posted.AccountBySourceLine.Keys.OrderBy(x => x));
        foreach (var (sourceLine, code) in posted.AccountBySourceLine)
            Assert.Equal(code, lines.Single(l => l.SourceLine == sourceLine).Code);
        Assert.Equal(await Scalar<string>(co, "SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE r.company_id = @c AND r.level = 'category' AND r.key = 'rent' AND r.role = 'Expense'"), posted.AccountBySourceLine["L1"]);
    }

    [Fact]
    public async Task L_I26_ARuleChangedAfterPostingChangesTheNextResolutionOnlyNeverTheStoredLine()
    {
        var co = await NewCompanyAsync();
        var (cat, _) = Ctx(category: "rent");
        var peer = (await PeerExpenseCodes(co))[0];
        var first = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0, cat, sl: "X"), A("1110", 0, 100)]));
        await Setup(co, "UPDATE teas.posting_rules SET account_id = (SELECT id FROM teas.accounts WHERE company_id = @c AND code = @code) WHERE company_id = @c AND level = 'category' AND key = 'rent' AND role = 'Expense'", ("code", peer));
        var second = await Post(co, Intent(Src(), "2026-03-11", Placement.Strict, [R(AccountingRole.Expense, 100, 0, cat, sl: "X"), A("1110", 0, 100)]));
        Assert.Equal("5110", first.AccountBySourceLine["X"]);
        Assert.Equal(peer, second.AccountBySourceLine["X"]);
        Assert.Equal("5110", (await Lines(co, first.EntryId)).Single(l => l.SourceLine == "X").Code);   // "one resolution": stored equals returned, and never re-read
    }

    // =====================================================================================================
    // Resolver (4.4) — behaviour behind L-I26 and the role lines of every entry
    // =====================================================================================================

    Task AddRule(Guid co, string level, string? key, string role, string accountCode) =>
        Setup(co, "INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT @c, @l, @k, @r, id FROM teas.accounts WHERE company_id = @c AND code = @code",
            ("l", level), ("k", (object?)key ?? DBNull.Value), ("r", role), ("code", accountCode));

    async Task<string> ResolveExpense(Guid co, ResolveContext ctx)
    {
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0, ctx, sl: "S"), A("1110", 0, 100)]));
        return posted.AccountBySourceLine["S"];
    }

    [Fact]
    public async Task Resolver_PrecedenceIsItemThenCategoryThenPartyGroupThenDocTypeThenDefault_AndExpenseCategoryBeatsAssetClass()
    {
        var co = await NewCompanyAsync();
        var peers = await PeerExpenseCodes(co);
        Assert.True(peers.Count >= 5, "need 6 distinct expense accounts for 6 rule levels (5110 plus 5 peers)");
        var p = new[] { "5110" }.Concat(peers).Take(6).ToArray();
        await Setup(co, "DELETE FROM teas.posting_rules WHERE company_id = @c AND role = 'Expense'");

        var (all, docTypeKey) = Ctx(item: "item-1", category: "cat-1", assetClass: "ac-1", group: "grp-1", docType: true);

        await AddRule(co, "default", null, "Expense", p[0]);
        Assert.Equal(p[0], await ResolveExpense(co, all));
        await AddRule(co, "docType", docTypeKey, "Expense", p[1]);
        Assert.Equal(p[1], await ResolveExpense(co, all));
        await AddRule(co, "partyGroup", "grp-1", "Expense", p[2]);
        Assert.Equal(p[2], await ResolveExpense(co, all));
        await AddRule(co, "category", "ac-1", "Expense", p[3]);                  // the asset-class key of the category level
        Assert.Equal(p[3], await ResolveExpense(co, all));
        await AddRule(co, "category", "cat-1", "Expense", p[4]);                 // "expenseCategory, then assetClass"
        Assert.Equal(p[4], await ResolveExpense(co, all));
        await AddRule(co, "item", "item-1", "Expense", p[5]);
        Assert.Equal(p[5], await ResolveExpense(co, all));

        // a context that only carries the lower keys falls through to them
        Assert.Equal(p[4], await ResolveExpense(co, Ctx(category: "cat-1", group: "grp-1").ctx));
        Assert.Equal(p[3], await ResolveExpense(co, Ctx(assetClass: "ac-1", group: "grp-1").ctx));
        Assert.Equal(p[2], await ResolveExpense(co, Ctx(group: "grp-1").ctx));
        Assert.Equal(p[0], await ResolveExpense(co, NoCtx));
    }

    [Fact]
    public async Task Resolver_AnItemRuleBeatsTheKeylessDefault_AndTheLineStoresRoleRuleLevelAndKey()
    {
        var co = await NewCompanyAsync();
        var peer = (await PeerExpenseCodes(co))[0];
        await AddRule(co, "item", "SV-02", "Expense", peer);   // SV-02 item rule beats the default (ST2c r4)
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0, Ctx(item: "SV-02").ctx, sl: "S"), A("1110", 0, 100)]));
        var l = (await Lines(co, posted.EntryId)).Single(x => x.SourceLine == "S");
        Assert.Equal(peer, l.Code);
        Assert.Equal("Expense", l.Role);
        Assert.Equal("item", l.RuleLevel);
        Assert.Equal("SV-02", l.RuleKey);
        Assert.Contains("→ " + peer, l.Rule);        // rule text: "<level Thai>[ <key>]: <Role> → <code>"
        Assert.Contains("Expense", l.Rule);
    }

    [Fact]
    public async Task Resolver_ABankKeyedCashDefaultBeatsTheKeylessOne_AndAnotherBankFallsBackToIt()
    {
        var co = await NewCompanyAsync();
        var cashPeers = new List<string> { "1120" };   // the bank account of the template: a Cash-role account other than 1110
        await AddRule(co, "default", "bank-1", "Cash", cashPeers[0]);
        async Task<string> Resolve(string? bank)
        {
            var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Cash, 100, 0, Ctx(bank: bank).ctx, sl: "S"), A("5110", 0, 100)]));
            return posted.AccountBySourceLine["S"];
        }
        Assert.Equal(cashPeers[0], await Resolve("bank-1"));
        Assert.Equal(await ControlAccountOf(co, "Cash"), await Resolve("bank-2"));
        Assert.Equal(await ControlAccountOf(co, "Cash"), await Resolve(null));
    }

    [Fact]
    public async Task Resolver_NoRuleIsPostingUnresolved422_AndNothingIsWritten()
    {
        var co = await NewCompanyAsync();
        await Setup(co, "DELETE FROM teas.posting_rules WHERE company_id = @c AND role = 'Expense'");
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0), A("1110", 0, 100)])));
        AssertRefused(e, "posting.unresolved", 422);
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task Resolver_ARuleThatPointsAtANonPostableAccountIsPostingInvalidRule422()
    {
        var co = await NewCompanyAsync();
        await Setup(co, "DELETE FROM teas.posting_rules WHERE company_id = @c AND role = 'Expense'");
        await AddRule(co, "default", null, "Expense", "1100");   // a header
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0), A("1110", 0, 100)])));
        AssertRefused(e, "posting.invalid_rule", 422);
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task Resolver_AResolvedAccountThatDoesNotFitTheRoleIsPostingClassMismatch422()
    {
        var co = await NewCompanyAsync();
        await Setup(co, "DELETE FROM teas.posting_rules WHERE company_id = @c AND role = 'Expense'");
        await AddRule(co, "default", null, "Expense", "1110");   // an asset account behind the Expense role
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [R(AccountingRole.Expense, 100, 0), A("1110", 0, 100)])));
        AssertRefused(e, "posting.class_mismatch", 422);
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task Resolver_AnAccountLineIsTakenAsWrittenWithoutAFitCheck()
    {
        var co = await NewCompanyAsync();
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("1110", 100, 0, "manual rule text"), A("5110", 0, 100, "manual rule text")]));
        var lines = await Lines(co, posted.EntryId);
        Assert.Equal("manual rule text", lines[0].Rule);
        Assert.Null(lines[0].Role);
        Assert.Empty(posted.AccountBySourceLine);
    }

    // =====================================================================================================
    // ManualScope / controlExit (4.2 step 5; L2 Step 1 list) — the exits users see
    // =====================================================================================================

    [Theory]
    [InlineData("1130")]
    [InlineData("2160")]
    [InlineData("3300")]
    [InlineData("3900")]
    [InlineData("1121")]
    [InlineData("1210")]
    [InlineData("1181")]
    [InlineData("2155")]
    public async Task ManualScopeJv_OnAControlAccountIsLedgerControlAccount422WithTheOwnersThaiText(string code)
    {
        var co = await NewCompanyAsync();
        var party = await NewPartyAsync(co);
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
            [A("5110", 100, 0), A(code, 0, 100, party: party, oi: Guid.NewGuid())], ManualScope.Jv)));
        AssertRefused(e, "ledger.control_account", 422);
        Assert.NotEqual("ledger.control_account", e.Message);                        // message = the ControlExit text, not the code
        Assert.Matches("[฀-๿]", e.Message);                                 // Thai
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task ManualScopeInline_OnAControlAccountIsRefusedToo_ButTheKernelOwnedPathWithManualNonePostsIt()
    {
        var co = await NewCompanyAsync();
        var party = await NewPartyAsync(co);
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
            [A("5110", 100, 0), A("1130", 0, 100, party: party, oi: Guid.NewGuid())], ManualScope.Inline)));
        AssertRefused(e, "ledger.control_account", 422);
        var ok = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
            [A("5110", 100, 0), A("1130", 0, 100, party: party, oi: Guid.NewGuid())], ManualScope.None));
        Assert.Equal(2, (await Lines(co, ok.EntryId)).Count);
    }

    [Fact]
    public async Task ManualScopeJv_OnOrdinaryAccountsPosts_AndRoleLinesAreNotJudgedByTheScope()
    {
        var co = await NewCompanyAsync();
        var peer = (await PeerExpenseCodes(co))[0];
        var ok = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0), A(peer, 0, 100)], ManualScope.Jv));
        Assert.Equal(2, (await Lines(co, ok.EntryId)).Count);

        // "an AccountLine with Manual != None": a RoleLine on the AR control account is the builder's own line
        var party = await NewPartyAsync(co);
        var roleOnControl = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
            [R(AccountingRole.AR, 100, 0, NoCtx, party, Guid.NewGuid()), A((await PeerExpenseCodes(co))[0], 0, 100)], ManualScope.Jv));
        Assert.Equal(2, (await Lines(co, roleOnControl.EntryId)).Count);
    }
}
