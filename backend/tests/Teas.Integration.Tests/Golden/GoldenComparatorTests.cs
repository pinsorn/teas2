using System.Globalization;
using System.Text.Json.Nodes;

namespace Teas.Integration.Tests.Golden;

/// <summary>SP4.1 L9 step 1: one self-test per rule of fixtures/golden/README.md (and Task 10's notes). Each rule passes on an equal pair and fails on one tampered value.</summary>
public sealed class GoldenComparatorTests
{
    static readonly DateOnly RunDay = new(2026, 12, 10);

    static List<string> Cmp(string expectedFile, string actualOutputs, Dictionary<string, string>? roles = null) =>
        GoldenComparator.Compare(JsonNode.Parse(expectedFile)!, JsonNode.Parse(actualOutputs), RunDay, roles);

    static void Passes(string expected, string actual, Dictionary<string, string>? roles = null)
    {
        var d = Cmp(expected, actual, roles);
        Assert.True(d.Count == 0, "expected no difference, got: " + string.Join(" | ", d));
    }

    static void Fails(string expected, string actual, Dictionary<string, string>? roles = null) =>
        Assert.True(Cmp(expected, actual, roles).Count > 0, "expected a difference, got none");

    const string Plain = """
        { "outputs": { "journal": [ { "docDate": "D+0", "reference": "{TI}#1", "description": "TI {TI}#1", "status": "Posted",
            "lines": [ { "lineNo": 1, "accountCode": "1130", "accountNameTh": "ลูกหนี้", "debit": 64200, "credit": 0, "description": "AR" },
                       { "lineNo": 2, "accountCode": "4000", "accountNameTh": "รายได้", "debit": 0, "credit": 64200, "description": "Sales" } ] } ],
          "pnd30": { "total": 4200, "warnings": ["a"], "remark": "r" } } }
        """;

    const string PlainActual = """
        { "journal": [ { "docDate": "2026-12-10", "reference": "{TI}#1", "description": "other", "status": "Posted",
            "lines": [ { "lineNo": 1, "accountCode": "1130", "accountNameTh": "x", "debit": "64200.00", "credit": "0.00", "description": "y" },
                       { "lineNo": 2, "accountCode": "4000", "accountNameTh": "z", "debit": "0.00", "credit": "64200.00", "description": "w" } ] } ],
          "pnd30": { "total": "4200.00", "warnings": ["b", "c"], "remark": "other" } }
        """;

    [Fact]
    public void AnEqualPairPasses_AndFreeTextMoneyScaleAndRelativeDatesDoNotMatter() => Passes(Plain, PlainActual);

    [Fact]
    public void FreeTextIsIgnored_ButEveryOtherValueIsCompared()
    {
        Passes(Plain, PlainActual.Replace("\"other\"", "\"changed again\""));   // description, remark
        Fails(Plain, PlainActual.Replace("\"status\": \"Posted\"", "\"status\": \"Draft\""));
        Fails(Plain, PlainActual.Replace("\"accountCode\": \"4000\"", "\"accountCode\": \"4100\""));
        Fails(Plain, PlainActual.Replace("\"reference\": \"{TI}#1\"", "\"reference\": \"{TI}#2\""));   // a document number
    }

    [Fact]
    public void MoneyIsComparedAsDecimals_NotAsText()
    {
        Passes(Plain, PlainActual.Replace("64200.00", "64200"));
        Fails(Plain, PlainActual.Replace("\"credit\": \"64200.00\"", "\"credit\": \"64200.01\""));
        Fails(Plain, PlainActual.Replace("\"total\": \"4200.00\"", "\"total\": \"4200.01\""));
    }

    [Fact]
    public void ADatePinnedByIsoAndARelativeDateBothResolveFromTheRunDay()
    {
        Passes(Plain.Replace("\"D+0\"", "\"D+21\""), PlainActual.Replace("2026-12-10", "2026-12-31"));
        Passes(Plain.Replace("\"D+0\"", "\"2026-12-10\""), PlainActual);
        Fails(Plain.Replace("\"D+0\"", "\"D+1\""), PlainActual);
    }

    [Fact]
    public void ADateOrMonthStringDoesNotDependOnTheHostCulture()
    {
        var saved = (Thread.CurrentThread.CurrentCulture, Thread.CurrentThread.CurrentUICulture);
        try
        {
            Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("th-TH");   // Buddhist years
            Passes(Plain, PlainActual);
            Fails(Plain.Replace("\"D+0\"", "\"D+1\""), PlainActual);
        }
        finally { (Thread.CurrentThread.CurrentCulture, Thread.CurrentThread.CurrentUICulture) = saved; }
    }

    [Fact]
    public void AHeldPathIsSkipped_AndOnlyThatPath()
    {
        var held = Plain.Replace("\"outputs\":", "\"held\": [ { \"path\": \"outputs.journal[0].lines[1].accountCode\" } ], \"outputs\":");
        var tampered = PlainActual.Replace("\"accountCode\": \"4000\"", "\"accountCode\": \"4100\"");
        Fails(Plain, tampered);
        Passes(held, tampered);
        Fails(held, tampered.Replace("\"accountCode\": \"1130\"", "\"accountCode\": \"1131\""));
    }

    [Fact]
    public void DocumentNumbersAreNumberedByFirstAppearanceInASeries_AndEachFileStartsOver()
    {
        var a = new GoldenNumbering();
        Assert.Equal("{TI}#1", a.Register("TI", "TI2612-0007"));
        Assert.Equal("{TI}#2", a.Register("TI", "TI2612-0008"));
        Assert.Equal("{TI}#1", a.Register("TI", "TI2612-0007"));
        Assert.Equal("{RC}#1", a.Register("RC", "RC2612-0001"));
        var json = a.Normalise(JsonNode.Parse("""{ "docNo": "TI2612-0008", "list": ["TI2612-0007", "x"], "n": 5 }"""))!;
        Assert.Equal("""{"docNo":"{TI}#2","list":["{TI}#1","x"],"n":5}""", json.ToJsonString());
        Assert.Equal("{TI}#1", new GoldenNumbering().Register("TI", "TI2612-0008"));   // a new file restarts
    }

    // ---- layoutInterim

    const string Layout = """
        { "layoutInterim": ["outputs.journal"], "layoutGross": ["2152"],
          "outputs": { "journal": [
            { "docDate": "D+0", "lines": [ { "accountCode": "1110", "debit": 1000, "credit": 0 }, { "accountCode": "2152", "debit": 0, "credit": 100 }, { "accountCode": "1120", "debit": 0, "credit": 900 } ] },
            { "docDate": "2026-12-31", "lines": [ { "role": "CitPayable", "accountCode": null, "debit": 50, "credit": 0 }, { "role": "Bank", "accountCode": null, "debit": 0, "credit": 50 } ] } ] } }
        """;

    // the same movement in another shape: the first entry split in two, lines reordered, a zero side added, an AR leg that nets to 0
    const string LayoutActual = """
        { "journal": [
            { "docDate": "2026-12-31", "lines": [ { "accountCode": "1190", "debit": 0, "credit": 50 }, { "accountCode": "2155", "debit": 50, "credit": 0 } ] },
            { "docDate": "2026-12-10", "lines": [ { "accountCode": "1110", "debit": 400, "credit": 0 }, { "accountCode": "1120", "debit": 0, "credit": 400 }, { "accountCode": "1130", "debit": 7, "credit": 0 }, { "accountCode": "1130", "debit": 0, "credit": 7 } ] },
            { "docDate": "2026-12-10", "lines": [ { "accountCode": "2152", "debit": 0, "credit": 100 }, { "accountCode": "1110", "debit": 600, "credit": 0 }, { "accountCode": "1120", "debit": 0, "credit": 500 } ] } ] }
        """;

    static readonly Dictionary<string, string> Roles = new() { ["CitPayable"] = "2155", ["Bank"] = "1190" };

    [Fact]
    public void ALayoutInterimPathComparesNetMovementPerAccount_NotEntriesLinesOrOrder()
    {
        Passes(Layout, LayoutActual, Roles);
        Fails(Layout, LayoutActual.Replace("\"debit\": 400", "\"debit\": 401"), Roles);          // a net moves
        Fails(Layout, LayoutActual.Replace("\"credit\": 500", "\"credit\": 501"), Roles);
    }

    [Fact]
    public void ARoleWithNoCodeIsMatchedThroughTheCompanysDefaultRule_AndWithoutOneTheRoleIsTheKey()
    {
        Fails(Layout, LayoutActual, new() { ["CitPayable"] = "2156", ["Bank"] = "1190" });      // the rule maps elsewhere
        Fails(Layout, LayoutActual);                                                              // no rule known: key = role, the actual code differs
    }

    [Fact]
    public void ALayoutInterimPathComparesTheSetOfEntryDates()
    {
        Fails(Layout, LayoutActual.Replace("2026-12-31", "2026-12-30"), Roles);
        Fails(Layout, LayoutActual.Replace("2026-12-10", "2026-12-11"), Roles);
    }

    [Fact]
    public void AGrossListedAccountComparesGrossDebitAndCredit_OtherAccountsOnlyTheirNet()
    {
        // 2152: net Cr 100 either way, but Dr 20 + Cr 120 is not Cr 100
        Fails(Layout, LayoutActual.Replace("{ \"accountCode\": \"2152\", \"debit\": 0, \"credit\": 100 }", "{ \"accountCode\": \"2152\", \"debit\": 20, \"credit\": 120 }"), Roles);
        // 1120 is not gross-listed: Dr 30 + Cr 530 has the same net as Cr 500
        Passes(Layout, LayoutActual.Replace("{ \"accountCode\": \"1120\", \"debit\": 0, \"credit\": 500 }", "{ \"accountCode\": \"1120\", \"debit\": 30, \"credit\": 530 }"), Roles);
    }

    [Fact]
    public void AnAccountOnlyInTheActualOutputIsIgnoredWhenItNetsToZero_AndFailsWhenItDoesNot()
    {
        Passes(Layout, LayoutActual, Roles);   // 1130 above nets to 0
        Fails(Layout, LayoutActual.Replace("{ \"accountCode\": \"1130\", \"debit\": 7, \"credit\": 0 }", "{ \"accountCode\": \"1130\", \"debit\": 8, \"credit\": 0 }"), Roles);
    }

    [Fact]
    public void AHeldAmountCodeOrEntryInsideALayoutPathDropsThatAccountOnBothSides_AndAHeldDocDateDropsThatDate()
    {
        const string held = "\"held\": [ { \"path\": \"outputs.journal[0].lines[2].credit\" }, { \"path\": \"outputs.journal[1].docDate\" } ], ";
        var expected = Layout.Replace("\"layoutInterim\"", held + "\"layoutInterim\"");
        var actual = LayoutActual.Replace("\"credit\": 500", "\"credit\": 777");              // the held amount of 1120 (and the matching 1110 side stays)
        Fails(Layout, actual, Roles);
        // 1120 is dropped, but 1110 (Dr 1000) still has to net; tamper it and it fails again
        Passes(expected, actual, Roles);
        Fails(expected, actual.Replace("\"debit\": 600", "\"debit\": 601"), Roles);
        // the held date of entry 1 is dropped from the set, the other date is still required
        Passes(expected, LayoutActual.Replace("2026-12-31", "2027-01-05"), Roles);
        Fails(expected, LayoutActual.Replace("2026-12-10", "2026-12-11"), Roles);
        // a held entry drops every account it touches
        var wholeEntry = Layout.Replace("\"layoutInterim\"", "\"held\": [ { \"path\": \"outputs.journal[1]\" } ], \"layoutInterim\"");
        Passes(wholeEntry, LayoutActual.Replace("\"debit\": 50, \"credit\": 0", "\"debit\": 99, \"credit\": 0"), Roles);
    }

    [Fact]
    public void ARoleLabelWithNoMappingFailsLoudlyNamingTheRole_UnlessItsCodeIsHeld()
    {
        var onlyCit = new Dictionary<string, string> { ["CitPayable"] = "2155" };   // Bank has no account yet
        var d = Cmp(Layout, LayoutActual, onlyCit);
        Assert.Contains(d, x => x.Contains("Bank", StringComparison.Ordinal) && x.Contains("no account", StringComparison.Ordinal));
        // a held code is an open value (as a held code with a known role): no diff for the missing mapping itself
        var held = Layout.Replace("\"layoutInterim\"", "\"held\": [ { \"path\": \"outputs.journal[1].lines[1].accountCode\" } ], \"layoutInterim\"");
        Assert.DoesNotContain(Cmp(held, LayoutActual, onlyCit), x => x.Contains("no account", StringComparison.Ordinal));
    }

    [Fact]
    public void AHeldDocDateDropsOnlyThatDate_AnExtraActualDateStillFails()
    {
        var expected = Layout.Replace("\"layoutInterim\"", "\"held\": [ { \"path\": \"outputs.journal[1].docDate\" } ], \"layoutInterim\"");
        Passes(expected, LayoutActual.Replace("2026-12-31", "2027-01-05"), Roles);
        Fails(expected, LayoutActual.Replace("{ \"journal\": [", "{ \"journal\": [ { \"docDate\": \"2027-02-02\", \"lines\": [] },"), Roles);
    }

    [Fact]
    public void AnExpectedValueTheActualOutputLacksFails()
    {
        Fails(Plain, """{ "journal": [ ], "pnd30": { "total": 4200 } }""");
        Fails(Plain, """{ "journal": [ { "docDate": "2026-12-10", "reference": "{TI}#1", "status": "Posted", "lines": [ ] } ], "pnd30": { "total": 4200 } }""");
        Fails(Plain, PlainActual.Replace("\"total\": \"4200.00\"", "\"other\": 1"));
    }
}
