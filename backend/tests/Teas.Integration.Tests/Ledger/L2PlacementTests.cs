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
    // L-I7 / L-I8  Placement and period gate (4.3, 4.6)  — PlacementTests / ClosedPeriodPostingTests
    // =====================================================================================================

    [Fact]
    public async Task L_I8_StrictInAnOpenMonthStoresTheDateAsAskedWithPlacementStrictAndLateFalse()
    {
        var co = await NewCompanyAsync();
        var e = await Entry(co, (await PostPair(co, "2026-06-30", Placement.Strict)).EntryId);
        Assert.Equal(("2026-06-30", "strict", false), (e.Date, e.Placement, e.Late));
    }

    [Fact]
    public async Task L_I8_StrictIntoAClosedMonthIsPeriodClosed422NamingTheMonthAndTheFirstOpenDate_AndWritesNothing()
    {
        var co = await NewCompanyAsync();
        await CloseMonth(co, "2026-03");
        await CloseMonth(co, "2026-12");
        var e = await Refused(() => PostPair(co, "2026-03-20", Placement.Strict));
        AssertRefused(e, "period.closed", 422);
        Assert.Matches("[\u0E00-\u0E7F]", e.Message);   // names the month and the date in Thai (format not pinned by the spec)
        Assert.Equal(0, await EntryCount(co));
        // the exit works: FirstOpenDate = 2027-01-01 (December is closed too)
        Assert.Equal("2027-01-01", (await Entry(co, (await PostPair(co, "2027-01-01", Placement.Strict)).EntryId)).Date);
    }

    [Fact]
    public async Task L_I8_ADateInAMonthWithoutAPeriodRowIsOpen_AndPostingNeverCreatesRows()
    {
        var co = await NewCompanyAsync();
        var rowsBefore = await PlatformTestHost.CountAsync(_db, "periods", $"company_id = '{co}'");
        await PostPair(co, "2027-02-10", Placement.Strict);
        Assert.Equal(rowsBefore, await PlatformTestHost.CountAsync(_db, "periods", $"company_id = '{co}'"));   // 4.6: "Posting never creates rows"
    }

    [Fact]
    public async Task L_I8_StrictIntoAClosedYearIsPeriodYearClosed422_AndTheCheckIsMadeBeforeTheMonth()
    {
        var co = await NewCompanyAsync();
        await CloseMonth(co, "2026-03");
        await CloseYear(co, 2026);
        var inClosedMonth = await Refused(() => PostPair(co, "2026-03-20", Placement.Strict));
        AssertRefused(inClosedMonth, "period.year_closed", 422);
        var inOpenMonth = await Refused(() => PostPair(co, "2026-06-20", Placement.Strict));
        AssertRefused(inOpenMonth, "period.year_closed", 422);
        Assert.Equal("2027-01-05", (await Entry(co, (await PostPair(co, "2027-01-05", Placement.Strict)).EntryId)).Date);   // next year unaffected
    }

    [Fact]
    public async Task L_I8_LateInAnOpenMonthKeepsTheDateAndLateFalse()
    {
        var co = await NewCompanyAsync();
        var e = await Entry(co, (await PostPair(co, "2026-06-10", Placement.Late)).EntryId);
        Assert.Equal(("2026-06-10", "late", false), (e.Date, e.Placement, e.Late));
    }

    [Fact]
    public async Task L_I8_LateInAClosedMonthLandsOnTheFirstOpenDateOfALaterMonthWithLateTrue()
    {
        var co = await NewCompanyAsync();
        await CloseMonth(co, "2026-03");
        var e = await Entry(co, (await PostPair(co, "2026-03-20", Placement.Late)).EntryId);
        Assert.Equal(("2026-12-01", "late", true), (e.Date, e.Placement, e.Late));   // spec 4.3: FirstOpenDate(company) = first open month >= the BUSINESS DATE (today) month
        await CloseMonth(co, "2026-12");
        var e2 = await Entry(co, (await PostPair(co, "2026-03-21", Placement.Late)).EntryId);
        Assert.Equal(("2027-01-01", "late", true), (e2.Date, e2.Placement, e2.Late));
        Assert.Equal(0, await L7Violations(co));
    }

    [Fact]
    public async Task L_I8_LateInTheLastClosedMonthOfTheYearShiftsIntoTheNextYearWhichHasNoRows()
    {
        var co = await NewCompanyAsync();
        await CloseMonth(co, "2026-12");
        var e = await Entry(co, (await PostPair(co, "2026-12-20", Placement.Late)).EntryId);
        Assert.Equal(("2027-01-01", true), (e.Date, e.Late));   // a month without a row is open
    }

    [Fact]
    public async Task L_I8_LateIntoAClosedYearIsPeriodYearClosed422()
    {
        var co = await NewCompanyAsync();
        await CloseYear(co, 2026);
        var e = await Refused(() => PostPair(co, "2026-06-10", Placement.Late));
        AssertRefused(e, "period.year_closed", 422);
        Assert.Equal(1, await EntryCount(co));   // only the year-close entry of the setup
    }

    [Fact]
    public async Task L_I8_AtDateIntoAClosedMonthOfAnOpenYearPostsOnTheAskedDateWithAtDatePlacement_AndLI7HoldsByTheStoredPlacement()
    {
        var co = await NewCompanyAsync();
        await CloseMonth(co, "2026-03");
        var e = await Entry(co, (await Post(co, Intent(Src(), "2026-03-31", Placement.AtDate, Pair()), LaterClock)).EntryId);
        Assert.Equal(("2026-03-31", "at_date", false), (e.Date, e.Placement, e.Late));
        Assert.True(e.PostedAt > await Scalar<DateTime>(co, "SELECT closed_at FROM teas.periods WHERE company_id = @c AND month = '2026-03'"));   // really posted after the close ...
        Assert.Equal(0, await L7Violations(co));                                                                                            // ... and L-I7 still holds: it is exempt by placement, not by luck
        Assert.Equal(1L, await Scalar<long>(co, "SELECT count(*) FROM teas.journal_entries e JOIN teas.periods p ON p.company_id = e.company_id AND p.month = to_char(e.date, 'YYYY-MM') WHERE e.company_id = @c AND p.status = 'closed' AND e.posted_at > p.closed_at"));
    }

    [Fact]
    public async Task L_I8_AtDateIntoAClosedYearIsPeriodYearClosed422()
    {
        var co = await NewCompanyAsync();
        await CloseYear(co, 2026);
        var e = await Refused(() => PostPair(co, "2026-03-31", Placement.AtDate));
        AssertRefused(e, "period.year_closed", 422);
    }

    [Fact]
    public async Task L_I8_YearClosePlacementHasNoMonthCheck()
    {
        var co = await NewCompanyAsync();
        for (var m = 1; m <= 12; m++) await CloseMonth(co, $"2026-{m:00}");   // "the year's twelve months are closed by precondition"
        var yc = await Post(co, Intent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), "2026-12-31", Placement.YearClose, Pair()));
        var e = await Entry(co, yc.EntryId);
        Assert.Equal(("2026-12-31", "year_close", false), (e.Date, e.Placement, e.Late));
        Assert.Equal(0, await L7Violations(co));
    }

    [Fact]
    public async Task L_I8_NoLateOrAtDateEntryEverLandsInAClosedYear_AcrossAllPlacements()
    {
        var co = await NewCompanyAsync();
        await PostPair(co, "2026-02-10", Placement.Strict);
        await CloseMonth(co, "2026-03");
        await PostPair(co, "2026-03-10", Placement.Late);        // shifts to April
        await PostPair(co, "2026-03-31", Placement.AtDate);
        await CloseYear(co, 2026);
        foreach (var p in new[] { Placement.Strict, Placement.Late, Placement.AtDate })
            AssertRefused(await Refused(() => PostPair(co, "2026-08-08", p)), "period.year_closed", 422);
        Assert.Equal(0L, await Scalar<long>(co, "SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND date = DATE '2026-08-08'"));
    }

    [Fact]
    public async Task L_I7_EveryEntryHasAPostedAtAndTheClosedPeriodPropertyHoldsAfterAMixOfPlacementsAndLaterCloses()
    {
        var co = await NewCompanyAsync();
        await PostPair(co, "2026-03-05", Placement.Strict);
        await PostPair(co, "2026-03-06", Placement.Late);
        await CloseMonth(co, "2026-03", "2026-12-16T06:00:00Z");   // closed AFTER those two posts (clock 05:00Z)
        await PostPair(co, "2026-03-07", Placement.AtDate);        // posted before this close timestamp? it is exempt either way
        Assert.Equal(0, await L7Violations(co));
        Assert.Equal(0L, await Scalar<long>(co, "SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND posted_at IS NULL"));
    }

    [Fact]
    public async Task L_I7_BarrierRace_CloseOfMonthMParallelToAPostIntoM_EitherThePostFailsPeriodClosedOrItCommittedBeforeClosedAt_50Runs()
    {
        var co = await NewCompanyAsync();
        long committed = 0, refused = 0;
        for (var run = 0; run < 50; run++)
        {
            await Setup(co, "UPDATE teas.periods SET status = 'open', closed_at = NULL, closed_by = NULL WHERE company_id = @c AND month = '2026-03'");
            var barrier = new AsyncBarrier(2);
            var source = Guid.NewGuid();
            var raceClock = new FakeTimeProvider(Clock.GetUtcNow());   // the test clock: the close advances it only AFTER it holds the month lock, so a post that committed first is stamped earlier

            var post = Task.Run(async () =>
            {
                await barrier.ArriveAsync();
                try { await Post(co, Intent(Src(source), "2026-03-15", Placement.Strict, Pair()), raceClock); return (string?)null; }
                catch (TeasException e) { return e.Code; }
            });
            var close = Task.Run(async () =>
            {
                await barrier.ArriveAsync();
                // 4.6: month close takes the year key SHARED, then the month key EXCLUSIVE, then reads and writes the period row; closed_at is the time after the lock
                await _db.AsAppAsync(In(co), async (c, t) =>
                {
                    await using (var locks = new NpgsqlCommand("""
                        SELECT pg_advisory_xact_lock_shared(hashtextextended(@c::text || '|' || 'Y2026', 0));
                        SELECT pg_advisory_xact_lock(hashtextextended(@c::text || '|' || '2026-03', 0))
                        """, c, t))
                    {
                        locks.Parameters.AddWithValue("c", co);
                        await locks.ExecuteNonQueryAsync();
                    }
                    raceClock.Advance(TimeSpan.FromSeconds(1));
                    await using var cmd = new NpgsqlCommand("UPDATE teas.periods SET status = 'closed', closed_at = @t, closed_by = '{}'::jsonb WHERE company_id = @c AND month = '2026-03'", c, t);
                    cmd.Parameters.AddWithValue("c", co);
                    cmd.Parameters.AddWithValue("t", raceClock.GetUtcNow());
                    await cmd.ExecuteNonQueryAsync();
                    return 0;
                }, commit: true);
            });
            var outcome = await post;
            await close;

            var ids = await EntriesOfSource(co, source);
            if (outcome is null)
            {
                committed++;
                var e = await Entry(co, Assert.Single(ids));
                var closedAt = new DateTimeOffset(await Scalar<DateTime>(co, "SELECT closed_at FROM teas.periods WHERE company_id = @c AND month = '2026-03'"));
                Assert.True(e.PostedAt <= closedAt, $"run {run}: posted_at {e.PostedAt:O} is after closed_at {closedAt:O} (L-I7)");
            }
            else
            {
                refused++;
                Assert.Equal("period.closed", outcome);
                Assert.Empty(ids);
            }
            Assert.Equal(0, await L7Violations(co));
        }
        Assert.Equal(50, committed + refused);
    }


    // ---- IPlacementFloor (spec 4.3 Late: shift -> floor -> shift again)

    [Fact]
    public async Task L_I8_ARegisteredFloorMovesALateDateLaterAndSetsLate_AndSeesTheEntrysAccountCodes()
    {
        var co = await NewCompanyAsync();
        var floor = new TestFloor(new BusinessDate(new DateOnly(2026, 8, 15)));
        var e = await Entry(co, (await Post(co, Intent(Src(), "2026-05-10", Placement.Late, Pair()), floors: [floor])).EntryId);
        Assert.Equal(("2026-08-15", "late", true), (e.Date, e.Placement, e.Late));
        Assert.Contains("5110", floor.Seen!);
        Assert.Contains("1110", floor.Seen!);
    }

    [Fact]
    public async Task L_I8_AFloorEarlierThanTheDateChangesNothing_AndStrictIsNeverFloored()
    {
        var co = await NewCompanyAsync();
        var floor = new TestFloor(new BusinessDate(new DateOnly(2026, 2, 1)));
        var late = await Entry(co, (await Post(co, Intent(Src(), "2026-05-10", Placement.Late, Pair()), floors: [floor])).EntryId);
        Assert.Equal(("2026-05-10", false), (late.Date, late.Late));
        var strict = await Entry(co, (await Post(co, Intent(Src(), "2026-05-10", Placement.Strict, Pair()), floors: [new TestFloor(new BusinessDate(new DateOnly(2026, 8, 15)))])).EntryId);
        Assert.Equal(("2026-05-10", false), (strict.Date, strict.Late));
    }

    [Fact]
    public async Task L_I8_TheMockOrderIsShiftThenFloorThenShiftAgain_AFloorLandingInAClosedMonthIsShiftedOn()
    {
        var co = await NewCompanyAsync();
        await Setup(co, "INSERT INTO teas.periods (company_id, month, status, closed_at, closed_by) VALUES (@c, '2027-03', 'closed', @t, '{}'::jsonb)", ("t", DateTimeOffset.Parse("2026-12-16T05:30:00Z")));
        await CloseMonth(co, "2026-03");
        await CloseMonth(co, "2026-12");
        var e = await Entry(co, (await Post(co, Intent(Src(), "2026-03-10", Placement.Late, Pair()), floors: [new TestFloor(new BusinessDate(new DateOnly(2027, 3, 10)))])).EntryId);
        // 03-10 -> 2027-01-01 (shift: December is closed too) -> 2027-03-10 (floor, a closed month) -> shift again: the first open month ON OR AFTER the floored date's month = 2027-04-01, never earlier than the floor (Fable ruling 2026-12-16)
        Assert.Equal(("2027-04-01", true), (e.Date, e.Late));
        Assert.Equal(0, await L7Violations(co));
    }

    [Fact]
    public async Task L_I8_AFloorThatReturnsNothingChangesNothing()
    {
        var co = await NewCompanyAsync();
        var e = await Entry(co, (await Post(co, Intent(Src(), "2026-05-10", Placement.Late, Pair()), floors: [new TestFloor(null)])).EntryId);
        Assert.Equal(("2026-05-10", false), (e.Date, e.Late));
    }
}
