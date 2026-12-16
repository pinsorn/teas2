using Teas.Domain.Ledger;

namespace Teas.Domain.Tests.Ledger;

// SP4.1 L2 step 1 (domain half): merge / drop-zero / opposite side / order (mock ledgerFor vectors), the exact mirror, 1.005 refused before SQL,
// role fit over all 39 roles, the control exit texts. Pure: no database.
public class KernelMathTests
{
    static readonly Guid A = Guid.NewGuid(), B = Guid.NewGuid();

    static LedgerLine L(string code, long dr, long cr, string rule = "r", Guid? party = null, Guid? item = null, Dictionary<string, string>? dims = null) =>
        new(Guid.Empty, code, "n" + code, dr, cr, null, rule, null, null, party, party is null ? null : "p", item, dims, null, null);

    [Fact]
    public void MergeSumsTheSameKeyAndKeepsFirstAppearanceOrder()
    {
        var m = JournalMath.Merge([L("1130", 1070, 0), L("4100", 0, 1000), L("1130", 100, 0), L("2130", 0, 70), L("4100", 0, 500), L("2130", 0, 100)]);
        Assert.Equal(["1130", "4100", "2130"], m.Select(x => x.Code));
        Assert.Equal([(1170L, 0L), (0L, 1500L), (0L, 170L)], m.Select(x => (x.Debit, x.Credit)));
    }

    [Fact]
    public void AZeroNetLineIsDroppedAndANegativeNetPostsOnTheOtherSide()
    {
        // a CN line with a NEGATIVE VAT: Cr 70 and Dr 100 on the same key net to Dr 30; a Dr 50 / Cr 50 pair vanishes
        var m = JournalMath.Merge([L("2130", 0, 70), L("2130", 100, 0), L("5100", 50, 0), L("5100", 0, 50), L("1130", 0, 9)]);
        Assert.Equal(["2130", "1130"], m.Select(x => x.Code));
        Assert.Equal((30L, 0L), (m[0].Debit, m[0].Credit));
        Assert.Equal((0L, 9L), (m[1].Debit, m[1].Credit));   // a single credit stays a credit; never a negative amount
        Assert.All(m, x => Assert.True(x.Debit >= 0 && x.Credit >= 0 && (x.Debit > 0) != (x.Credit > 0)));
    }

    [Fact]
    public void ANegativeInputIsFlippedToTheOtherSideNeverRefused()
    {
        // the mock `ledgerFor` vector: a CN line with a negative VAT (credit -70) posts as a debit 70; signed inputs are the contract (2026-12-16 ruling)
        var m = JournalMath.Merge([L("2130", 0, -70), L("1130", -100, 0)]);
        Assert.Equal([(70L, 0L), (0L, 100L)], m.Select(x => (x.Debit, x.Credit)));
    }

    [Fact]
    public void RuleParticipatesInTheKeyButDimensionKeyOrderDoesNot()
    {
        Assert.Equal(2, JournalMath.Merge([L("5100", 10, 0, "a"), L("5100", 10, 0, "b")]).Count);
        var m = JournalMath.Merge([L("5100", 10, 0, dims: new() { ["project"] = "P-A", ["department"] = "D-01" }), L("5100", 5, 0, dims: new() { ["department"] = "D-01", ["project"] = "P-A" })]);
        Assert.Equal(15L, Assert.Single(m).Debit);   // the mock's JSON.stringify(dims) key order decided this (L-F9)
        Assert.Equal(2, JournalMath.Merge([L("5100", 10, 0, dims: new() { ["department"] = "D-01" }), L("5100", 10, 0, dims: new() { ["department"] = "D-02" })]).Count);
        Assert.Equal(2, JournalMath.Merge([L("5100", 10, 0), L("5100", 10, 0, dims: new() { ["department"] = "D-01" })]).Count);
        Assert.Equal("{\"department\":\"D-01\",\"project\":\"P-A\"}", JournalMath.CanonicalDimensions(new Dictionary<string, string> { ["project"] = "P-A", ["department"] = "D-01" }));
        Assert.Equal("{}", JournalMath.CanonicalDimensions(null));
    }

    [Fact]
    public void PartyAndOpenItemSeparateLines()
    {
        Assert.Equal(2, JournalMath.Merge([L("1130", 10, 0, party: A, item: A), L("1130", 10, 0, party: B, item: A)]).Count);
        Assert.Equal(2, JournalMath.Merge([L("1130", 10, 0, party: A, item: A), L("1130", 10, 0, party: A, item: B)]).Count);
        Assert.Single(JournalMath.Merge([L("1130", 10, 0, party: A, item: A), L("1130", 10, 0, party: A, item: A)]));
    }

    [Fact]
    public void TheMirrorSwapsSidesAppendsTheSuffixKeepsEverythingElseAndTheOrder()
    {
        var original = new[] { L("1130", 107, 0, "ลูกหนี้", A, B, new() { ["department"] = "D-01" }), L("4100", 0, 107, "รายได้") };
        var mirrored = JournalMath.Mirror(original);
        Assert.Equal(["1130", "4100"], mirrored.Select(x => x.Code));
        Assert.Equal([(0L, 107L), (107L, 0L)], mirrored.Select(x => (x.Debit, x.Credit)));
        Assert.Equal(["ลูกหนี้ (กลับรายการ)", "รายได้ (กลับรายการ)"], mirrored.Select(x => x.Rule));
        Assert.Equal((original[0].PartyId, original[0].OpenItemId, original[0].Dimensions, original[0].AccountId), (mirrored[0].PartyId, mirrored[0].OpenItemId, mirrored[0].Dimensions, mirrored[0].AccountId));
        Assert.True(JournalMath.Balanced(original));
        Assert.True(JournalMath.Balanced(mirrored));
        Assert.False(JournalMath.Balanced([L("1130", 10, 0), L("4100", 0, 9)]));
    }

    [Fact]
    public void AThirdDecimalIsRefusedBeforeAnySql()
    {
        Assert.Equal(100L, Satang.Parse("1.00"));
        Assert.Equal(6420000L, Satang.Parse("64200.00"));
        var e = Assert.Throws<TeasException>(() => Satang.Parse("1.005"));   // numeric(18,2) would round it to 1.01 silently (L-F5)
        Assert.Equal("record.invalid", e.Code);
        Assert.Throws<TeasException>(() => Satang.Parse("1.0"));
        Assert.Equal(107.25m, Satang.ToMoney(10725).Value);
    }

    [Fact]
    public void ThereAre39RolesAndEveryOneHasAFitAnd23AreControlRoles()
    {
        Assert.Equal(39, Enum.GetValues<AccountingRole>().Length);
        Assert.Equal(39, RoleFit.Count);
        foreach (var r in Enum.GetValues<AccountingRole>()) Assert.False(string.IsNullOrWhiteSpace(RoleFit.Th(r)), r.ToString());
        Assert.Equal(23, ControlRoles.Control.Count);
        Assert.Equal(4, ControlRoles.Item.Count);
    }

    static AccountFacts Acc(string cls, string sub, string? control = null) => new(Guid.Empty, "0000", "n", cls, sub, control, true, true);

    [Fact]
    public void RoleFitFollowsTheMockTableAndTheCitRolesFitOnlyTheirTaxSubClass()
    {
        Assert.True(RoleFit.Fits(AccountingRole.AR, Acc("current-asset", "receivable")));
        Assert.False(RoleFit.Fits(AccountingRole.AR, Acc("current-liability", "payable")));
        Assert.True(RoleFit.Fits(AccountingRole.Expense, Acc("current-asset", "prepayment")));   // a category may land on the prepaid account (AC4)
        Assert.True(RoleFit.Fits(AccountingRole.Expense, Acc("selling-admin-expense", "expense")));
        Assert.False(RoleFit.Fits(AccountingRole.Expense, Acc("current-asset", "cash")));
        Assert.True(RoleFit.Fits(AccountingRole.Revenue, Acc("other-income", "other-income")));
        Assert.True(RoleFit.Fits(AccountingRole.DisposalGainLoss, Acc("other-expense", "expense")));
        Assert.True(RoleFit.Fits(AccountingRole.PrepaidCit, Acc("current-asset", "tax-asset", "PrepaidCit")));
        Assert.False(RoleFit.Fits(AccountingRole.PrepaidCit, Acc("current-asset", "current-asset")));   // review S1: re-pointing to a fresh account cannot bypass the JV lock
        Assert.True(RoleFit.Fits(AccountingRole.CitPayable, Acc("current-liability", "tax-liability")));
        Assert.False(RoleFit.Fits(AccountingRole.CitPayable, Acc("current-liability", "current-liability")));
        Assert.True(RoleFit.Fits(AccountingRole.BonusExpense, Acc("selling-admin-expense", "payroll-expense")));
        Assert.True(RoleFit.Fits(AccountingRole.VatPaymentRounding, Acc("other-income", "other-income")));
    }

    // The accounts the spec names for ManualScope.Jv, as the thai-sme template has them
    public static TheoryData<string, string, string, string?, AccountingRole[], string> JvRefusals => new()
    {
        { "1130", "current-asset", "receivable", "AR", [AccountingRole.AR], "ลูกหนี้" },
        { "2160", "current-liability", "payroll-liability", null, [AccountingRole.SsoPayable], "เจ้าหนี้เงินเดือน" },
        { "3300", "equity", "current-year", null, [], "ปิดบัญชีสิ้นปี" },
        { "3900", "equity", "opening", "OpeningBalanceEquity", [AccountingRole.OpeningBalanceEquity], "ยอดยกมา" },
        { "1121", "current-asset", "bank", null, [], "เงินสด/ธนาคาร" },
        { "1210", "non-current-asset", "fixed-asset", null, [], "ทะเบียนสินทรัพย์" },
        { "1181", "current-asset", "tax-asset", "PrepaidCit", [AccountingRole.PrepaidCit], "บัญชีควบคุมภาษี" },
        { "2155", "current-liability", "tax-liability", "CitPayable", [AccountingRole.CitPayable], "บัญชีควบคุมภาษี" },
    };

    [Theory]
    [MemberData(nameof(JvRefusals))]
    public void AJvIsRefusedOnEveryAccountSomethingElseOwnsWithTheOwnersText(string code, string cls, string sub, string? control, AccountingRole[] roles, string owner)
    {
        var text = ControlExit.Of(new AccountFacts(Guid.Empty, code, "n", cls, sub, control, true, true), roles, ManualScope.Jv);
        Assert.NotNull(text);
        Assert.Contains(owner, text);
    }

    [Fact]
    public void JvStillPostsOnSalesRevenueEquityAndCitExpenseButInlineDoesNot()
    {
        var revenue = Acc("sales-revenue", "sales");
        Assert.Null(ControlExit.Of(revenue, [AccountingRole.Revenue], ManualScope.Jv));   // the accountant's to post (AC1)
        Assert.NotNull(ControlExit.Of(revenue, [AccountingRole.Revenue], ManualScope.Inline));
        var retained = Acc("equity", "retained");
        Assert.Null(ControlExit.Of(retained, [AccountingRole.RetainedEarnings], ManualScope.Jv));
        Assert.NotNull(ControlExit.Of(retained, [], ManualScope.Inline));   // class equity
        Assert.Null(ControlExit.Of(Acc("income-tax", "expense"), [AccountingRole.CitExpense], ManualScope.Jv));   // 5600: the approved JV way until SP4.8 adds its line (4.4)
        Assert.Null(ControlExit.Of(Acc("selling-admin-expense", "expense"), [AccountingRole.Expense], ManualScope.Inline));
        Assert.Contains("ลูกหนี้", ControlExit.Of(Acc("current-asset", "current-asset"), [AccountingRole.AR], ManualScope.Inline));   // a rule pointing at the account makes it owned, whatever its sub-class
    }
}
