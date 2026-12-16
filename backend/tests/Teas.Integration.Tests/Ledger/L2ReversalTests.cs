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
    // L-I3  ReversalMirrorTests (4.3, 4.2 Reverse)
    // =====================================================================================================

    async Task<(PostedEntry posted, Guid source, Guid party)> RichOriginal(Guid co, string date = "2026-03-10", Placement placement = Placement.Strict)
    {
        var party = await NewPartyAsync(co);
        var dim = (await Rows(co, "SELECT type_key, code FROM teas.dimension_values WHERE company_id = @c ORDER BY type_key, code LIMIT 1"))[0];
        var dims = new Dictionary<string, string> { [(string)dim[0]!] = (string)dim[1]! };
        var (cat, _) = Ctx(category: "rent");
        var src = Guid.NewGuid();
        var posted = await Post(co, Intent(Src(src), date, placement,
        [
            R(AccountingRole.Expense, 10000, 0, cat, sl: "L1", dims: dims),
            R(AccountingRole.AP, 0, 10000, NoCtx, party, Guid.NewGuid(), sl: "L2"),
        ]));
        return (posted, src, party);
    }

    static void AssertExactMirror(List<Ln> original, List<Ln> mirror)
    {
        Assert.Equal(original.Count, mirror.Count);
        for (var i = 0; i < original.Count; i++)
        {
            var (o, m) = (original[i], mirror[i]);
            Assert.Equal(o.Code, m.Code);
            Assert.Equal(o.Dr, m.Cr);                          // sides swapped
            Assert.Equal(o.Cr, m.Dr);
            Assert.Equal(o.Rule + MirrorSuffix, m.Rule);       // rule + " (กลับรายการ)"
            Assert.Equal(o.Role, m.Role);                      // "every other column copied"
            Assert.Equal(o.RuleLevel, m.RuleLevel);
            Assert.Equal(o.RuleKey, m.RuleKey);
            Assert.Equal(o.PartyId, m.PartyId);
            Assert.Equal(o.PartyName, m.PartyName);
            Assert.Equal(o.OpenItem, m.OpenItem);
            Assert.Equal(o.SourceLine, m.SourceLine);
            Assert.Equal(o.Dims, m.Dims);
        }
    }

    [Theory]
    [InlineData(ReversalWhen.Today)]
    [InlineData(ReversalWhen.Original)]
    [InlineData(ReversalWhen.AtOriginalExempt)]
    public async Task L_I3_AReversalIsTheExactMirrorOfItsOriginalSameSourceNextSeqAndTheOriginalIsUntouched(ReversalWhen when)
    {
        var co = await NewCompanyAsync();
        var (orig, source, party) = await RichOriginal(co, placement: when == ReversalWhen.AtOriginalExempt ? Placement.AtDate : Placement.Strict);   // 4.3: AtOriginalExempt reverses only an at_date entry
        var origLines = await Lines(co, orig.EntryId);
        var origEntry = await Entry(co, orig.EntryId);
        Assert.Equal(party, origLines[1].PartyId);

        var rev = await Reverse(co, orig.EntryId, when);

        var revEntry = await Entry(co, rev.EntryId);
        Assert.Equal("reversal", revEntry.Kind);
        Assert.Equal(orig.EntryId, revEntry.Reverses);
        Assert.Equal(origEntry.SourceKind, revEntry.SourceKind);
        Assert.Equal(source, revEntry.SourceId);
        Assert.Equal(2, revEntry.Seq);
        Assert.Equal(origEntry.LineCount, revEntry.LineCount);
        AssertExactMirror(origLines, await Lines(co, rev.EntryId));
        var all = await Lines(co, rev.EntryId);
        Assert.Equal(all.Sum(l => l.Dr), all.Sum(l => l.Cr));

        // a stored entry never changes (L-I2 as seen through the kernel)
        Assert.Equal(origLines, await Lines(co, orig.EntryId));
        Assert.Equal(origEntry, await Entry(co, orig.EntryId));
        Assert.Equal(new[] { orig.EntryId, rev.EntryId }, await EntriesOfSource(co, source));
    }

    [Fact]
    public async Task L_I3_TheMirrorKeepsThePartyNameFrozenEvenAfterTheRename()
    {
        var co = await NewCompanyAsync();
        var (orig, _, party) = await RichOriginal(co);
        await Setup(co, "UPDATE teas.parties SET name = 'ชื่อใหม่' WHERE company_id = @c AND id = @p", ("p", party));
        var rev = await Reverse(co, orig.EntryId, ReversalWhen.Today);
        Assert.Equal("ลูกค้า ทดสอบ", (await Lines(co, rev.EntryId)).Single(l => l.PartyId == party).PartyName);
    }

    [Fact]
    public async Task L_I3_ASecondReversalOfTheSameEntryIsLedgerInvariant500AndWritesNothing()
    {
        var co = await NewCompanyAsync();
        var original = await PostPair(co, "2026-03-10", Placement.Strict);
        await Reverse(co, original.EntryId, ReversalWhen.Today);
        var before = await EntryCount(co);
        var e = await Refused(() => Reverse(co, original.EntryId, ReversalWhen.Original));
        AssertRefused(e, "ledger.invariant", 500);
        Assert.Equal(before, await EntryCount(co));
    }

    [Fact]
    public async Task L_I3_AMirrorOfAMergedEntryMirrorsTheStoredMergedLinesNotTheIntent()
    {
        var co = await NewCompanyAsync();
        var original = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0), A("5110", 50, 0), A("1110", 0, 150)]));
        var rev = await Reverse(co, original.EntryId, ReversalWhen.Today);
        var lines = await Lines(co, rev.EntryId);
        Assert.Equal(2, lines.Count);
        Assert.Equal((0L, 150L), (lines[0].Dr, lines[0].Cr));
    }

    // ---- reversal dates and placement (4.3 table)

    [Fact]
    public async Task L_I3_ReverseTodayInAnOpenMonthLandsOnTheBusinessDateWithLatePlacementAndLateFalse()
    {
        var co = await NewCompanyAsync();
        var original = await PostPair(co, "2026-03-10", Placement.Strict);
        var rev = await Entry(co, (await Reverse(co, original.EntryId, ReversalWhen.Today)).EntryId);
        Assert.Equal("2026-12-16", rev.Date);        // the business date of the clock
        Assert.Equal("late", rev.Placement);
        Assert.False(rev.Late);                       // late = true only when the date was moved
    }

    [Fact]
    public async Task L_I3_ReverseOriginalUsesTheOriginalsDate_AndShiftsToTheFirstOpenDateWithLateTrueWhenItsMonthIsClosed()
    {
        var co = await NewCompanyAsync();
        var open = await PostPair(co, "2026-05-10", Placement.Strict);
        var revOpen = await Entry(co, (await Reverse(co, open.EntryId, ReversalWhen.Original)).EntryId);
        Assert.Equal(("2026-05-10", "late", false), (revOpen.Date, revOpen.Placement, revOpen.Late));

        var closing = await PostPair(co, "2026-03-10", Placement.Strict);
        await CloseMonth(co, "2026-03");
        var rev = await Entry(co, (await Reverse(co, closing.EntryId, ReversalWhen.Original)).EntryId);
        Assert.Equal("2026-12-01", rev.Date);         // FirstOpenDate(company) = first open month >= the business-date (today) month, spec 4.3
        Assert.Equal("late", rev.Placement);
        Assert.True(rev.Late);
        Assert.Equal(0, await L7Violations(co));
    }

    [Fact]
    public async Task L_I3_ReverseAtOriginalExemptLandsOnTheOriginalsDateInAClosedMonthWithAtDatePlacement()
    {
        var co = await NewCompanyAsync();
        var original = await PostPair(co, "2026-03-10", Placement.AtDate);   // 4.3: AtOriginalExempt reverses only an at_date entry
        await CloseMonth(co, "2026-03");
        var rev = await Entry(co, (await Reverse(co, original.EntryId, ReversalWhen.AtOriginalExempt, LaterClock)).EntryId);
        Assert.Equal("2026-03-10", rev.Date);
        Assert.Equal("at_date", rev.Placement);
        Assert.False(rev.Late);
        Assert.True(rev.PostedAt > (await Scalar<DateTime>(co, "SELECT closed_at FROM teas.periods WHERE company_id = @c AND month = '2026-03'")));   // posted after the close: only the stored placement exempts it
        Assert.Equal(0, await L7Violations(co));
    }

    [Fact]
    public async Task L_I3_ReverseYearEndOfAYearEntryLandsOnDec31WithYearClosePlacement()
    {
        var co = await NewCompanyAsync();
        var yc = await Post(co, Intent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), "2026-12-31", Placement.YearClose, Pair()));
        var rev = await Entry(co, (await Reverse(co, yc.EntryId, ReversalWhen.YearEnd)).EntryId);
        Assert.Equal("2026-12-31", rev.Date);
        Assert.Equal("year_close", rev.Placement);
        Assert.Equal("reversal", rev.Kind);
        Assert.Equal("year_close", rev.SourceKind);
    }

    [Theory]
    [InlineData(ReversalWhen.Today)]
    [InlineData(ReversalWhen.Original)]
    [InlineData(ReversalWhen.AtOriginalExempt)]
    public async Task L_I3_EveryReversalExceptYearEndRefusesAnOriginalDatedInAClosedYear(ReversalWhen when)
    {
        var co = await NewCompanyAsync();
        await Setup(co, "INSERT INTO teas.periods (company_id, month, status) SELECT @c, '2025-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) m");   // 2025 has rows (nothing predates the first row)
        var original = await PostPair(co, "2025-06-10", when == ReversalWhen.AtOriginalExempt ? Placement.AtDate : Placement.Strict);   // 2025 has rows (seeded above), none closed yet
        await CloseYear(co, 2025);
        var before = await EntryCount(co);
        var e = await Refused(() => Reverse(co, original.EntryId, when));
        AssertRefused(e, "period.year_closed", 422);
        Assert.Equal(before, await EntryCount(co));
    }

    [Fact]
    public async Task L_I3_YearEndStillReversesAYearEntryOfAClosedYear()
    {
        var co = await NewCompanyAsync();
        await Setup(co, "INSERT INTO teas.periods (company_id, month, status) SELECT @c, '2025-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) m");   // 2025 has rows (nothing predates the first row)
        var yc = await Post(co, Intent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), "2025-12-31", Placement.YearClose, Pair()));
        await Setup(co, "INSERT INTO teas.year_closes (company_id, year, date, net, entry_id, closed_by) VALUES (@c, 2025, DATE '2025-12-31', 0, @e, '{}'::jsonb)", ("e", yc.EntryId));
        var rev = await Entry(co, (await Reverse(co, yc.EntryId, ReversalWhen.YearEnd)).EntryId);
        Assert.Equal("2025-12-31", rev.Date);
        Assert.Equal("year_close", rev.Placement);
    }


    // OBSERVATION (spec 4.3 `Today`: "unless the original's month is closed -> FirstOpenDate, late"): the date is not asserted, only recorded.
    [Fact]
    public async Task Observation_ReverseTodayWhenTheOriginalsMonthIsClosed()
    {
        var co = await NewCompanyAsync();
        var original = await PostPair(co, "2026-03-10", Placement.Strict);
        await CloseMonth(co, "2026-03");
        var rev = await Entry(co, (await Reverse(co, original.EntryId, ReversalWhen.Today)).EntryId);
        Assert.Equal("late", rev.Placement);
    }
}
