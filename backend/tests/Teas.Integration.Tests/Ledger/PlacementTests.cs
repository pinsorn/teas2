using Npgsql;
using Teas.App.Ledger;
using Teas.Domain;
using Teas.Domain.Ledger;
using static Teas.Integration.Tests.Harness.LedgerHost;

namespace Teas.Integration.Tests.Ledger;

/// <summary>A floor that pushes every entry touching the account to a later date (SP4.5's bank go-live, in miniature).</summary>
sealed class TestFloor(string account, string date) : IPlacementFloor
{
    public Task<BusinessDate?> FloorAsync(Guid company, IReadOnlyCollection<string> accountCodes, CancellationToken ct) => Task.FromResult<BusinessDate?>(accountCodes.Contains(account) ? D(date) : null);
}

// SP4.1 L2 step 1: placement, closed months and years, reversal modes (L-I3, L-I7, L-I30; clock fixed at 2026-12-10)
public sealed class PlacementTests : LedgerTestBase
{
    [Fact]
    public async Task StrictInAnOpenMonthKeepsTheDateAndInAClosedMonthIsRefusedNamingTheFirstOpenDate()
    {
        var ok = H.Run(k => k.Post(Simple("2026-09-15", Placement.Strict)));
        Assert.Equal((D("2026-09-15"), false), (ok.Entry.Date, ok.Entry.Late));
        await H.CloseMonthAsync("2026-11");
        await H.CloseMonthAsync("2026-12");
        var e = Refused(() => H.Run(k => k.Post(Simple("2026-11-20", Placement.Strict))));
        Assert.Equal("period.closed", e.Code);
        Assert.Contains("2027-01-01", e.Detail);   // the first open date from the business date's month on
        Assert.Contains("พ.ย. 2569", e.Detail);
        Assert.Equal(1, await CountEntriesAsync());
    }

    [Fact]
    public async Task LateInAClosedMonthLandsOnTheFirstOpenDateAndIsMarkedLate()
    {
        await H.CloseMonthAsync("2026-11");
        var open = H.Run(k => k.Post(Simple("2026-11-20", Placement.Late)));
        Assert.Equal((D("2026-12-01"), true), (open.Entry.Date, open.Entry.Late));   // today is in December (open)
        await H.CloseMonthAsync("2026-12");
        var next = H.Run(k => k.Post(Simple("2026-11-20", Placement.Late)));
        Assert.Equal((D("2027-01-01"), true), (next.Entry.Date, next.Entry.Late));   // December closed too: skips months, never lands in a closed one
        var normal = H.Run(k => k.Post(Simple("2026-10-20", Placement.Late)));
        Assert.Equal((D("2026-10-20"), false), (normal.Entry.Date, normal.Entry.Late));
        Assert.Equal("late", await H.ScalarAsync<string>("SELECT placement FROM teas.journal_entries WHERE id = @e", ("e", normal.EntryId)));
        Assert.True(await H.ScalarAsync<bool>("SELECT late FROM teas.journal_entries WHERE id = @e", ("e", next.EntryId)));
    }

    [Fact]
    public async Task AFloorMovesTheDateLaterThenTheClosedMonthShiftRunsAgain()
    {
        var floor = new TestFloor("5110", "2026-12-20");
        var moved = H.Run(k => k.Post(Simple("2026-12-05", Placement.Late)), floors: [floor]);
        Assert.Equal((D("2026-12-20"), true), (moved.Entry.Date, moved.Entry.Late));
        var untouched = H.Run(k => k.Post(Intent("2026-12-05", Placement.Late, EntryKind.Original, null, ManualScope.None, new AccountLine("5120", 100, 0, "a"), new AccountLine("4200", 0, 100, "b"))), floors: [floor]);
        Assert.Equal((D("2026-12-05"), false), (untouched.Entry.Date, untouched.Entry.Late));
        await H.CloseMonthAsync("2026-12");   // the floor lands in a closed month: shift again to the first open date
        var again = H.Run(k => k.Post(Simple("2026-12-05", Placement.Late)), floors: [floor]);
        Assert.Equal((D("2027-01-01"), true), (again.Entry.Date, again.Entry.Late));
        await H.ExecAsync("UPDATE teas.periods SET status = 'open', closed_at = NULL, closed_by = NULL WHERE company_id = @c AND month = '2026-12'");
        Assert.Equal(D("2026-12-20"), H.Run(k => k.Preview(Simple("2026-12-05", Placement.Late)), floors: [floor]).Date);   // preview = the same placement as the post
    }

    [Fact]
    public async Task AtDateIsTheExplicitExemptionAndStillRefusesAClosedYear()
    {
        await H.CloseMonthAsync("2026-11");
        var posted = H.Run(k => k.Post(Intent("2026-11-20", Placement.AtDate, EntryKind.Original, null, ManualScope.None, new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 100, "b"))));
        Assert.Equal((D("2026-11-20"), false), (posted.Entry.Date, posted.Entry.Late));
        await H.ExecAsync("INSERT INTO teas.periods (company_id, month, status) SELECT @c, '2025-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) m");   // 2025 has rows (nothing predates the first row)
        await H.CloseYearAsync(2025);
        var e = Refused(() => H.Run(k => k.Post(Intent("2025-06-20", Placement.AtDate, EntryKind.Original, null, ManualScope.None, new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 100, "b")))));
        Assert.Equal("period.year_closed", e.Code);
        foreach (var p in new[] { Placement.Strict, Placement.Late })
            Assert.Equal("period.year_closed", Refused(() => H.Run(k => k.Post(Simple("2025-06-20", p)))).Code);
    }

    static PostingIntent YearCloseIntent(string date, Guid? source = null) => new(new PostingSource(SourceKind.YearClose, source ?? Guid.NewGuid()), EntryKind.Original, D(date),
        Placement.YearClose, null, ManualScope.None, [new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 100, "b")]);

    [Fact]
    public async Task YearClosePlacementChecksNothingAndStoresYearClose()
    {
        await H.CloseMonthAsync("2026-12");
        var posted = H.Run(k => k.Post(YearCloseIntent("2026-12-31")));
        Assert.Equal(D("2026-12-31"), posted.Entry.Date);
        Assert.Equal("year_close", await H.ScalarAsync<string>("SELECT placement FROM teas.journal_entries WHERE id = @e", ("e", posted.EntryId)));
    }

    [Fact]
    public async Task AReversalIsTheExactMirrorOfTheOriginalAndTheDatabaseCountsOneReversalPerEntry()
    {
        var original = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("5110", 10000, 0, "r1"), new AccountLine("5120", 700, 0, "r2"), new AccountLine("4200", 0, 10700, "r3"))));
        var rev = H.Run(k => k.Reverse(original.EntryId, ReversalWhen.Today));
        Assert.Equal((EntryKind.Reversal, D("2026-12-10"), false), (rev.Entry.Kind, rev.Entry.Date, rev.Entry.Late));
        var a = await StoredLinesAsync(original.EntryId);
        var b = await StoredLinesAsync(rev.EntryId);
        Assert.Equal(a.Select(l => (l.Code, Dr: l.Cr, Cr: l.Dr)), b.Select(l => (l.Code, l.Dr, l.Cr)));   // L-I3: swap sides, same accounts, same order
        Assert.All(b, l => Assert.EndsWith(" (กลับรายการ)", l.Rule));
        Assert.Equal(("reversal", original.EntryId, null, 3), await H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT kind, reverses_entry_id, revision, line_count FROM teas.journal_entries WHERE id = @e", c, t);
            cmd.Parameters.AddWithValue("e", rev.EntryId);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            return (r.GetString(0), r.GetGuid(1), r.IsDBNull(2) ? (int?)null : r.GetInt32(2), r.GetInt32(3));
        }, commit: false));
        Assert.Equal(await H.ScalarAsync<Guid>("SELECT source_id FROM teas.journal_entries WHERE id = @e", ("e", original.EntryId)), await H.ScalarAsync<Guid>("SELECT source_id FROM teas.journal_entries WHERE id = @e", ("e", rev.EntryId)));
        // a second reversal of the same entry: refused by the kernel, and the unique index is the backstop
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(original.EntryId, ReversalWhen.Today))).Code);
        Assert.Equal(2, await CountEntriesAsync());
        Assert.Equal(0m, await LedgerPropertiesGl("5110"));   // net zero after the pair
    }

    async Task<decimal> LedgerPropertiesGl(string code) => await Teas.Integration.Tests.Harness.LedgerProperties.GlBySource(H, H.Company, code);

    [Fact]
    public async Task ReversalWhenSelectsTheDateAndPlacement()
    {
        var posted = H.Run(k => k.Post(Simple("2026-10-12", Placement.Strict, 5000)));
        await H.CloseMonthAsync("2026-10");
        await H.CloseMonthAsync("2026-12");
        // Today: the business date's month (Dec) is closed -> first open date, late
        var today = H.Run(k => k.Reverse(posted.EntryId, ReversalWhen.Today));
        Assert.Equal((D("2027-01-01"), true), (today.Entry.Date, today.Entry.Late));

        var p2 = H.Run(k => k.Post(Simple("2026-09-12", Placement.Strict, 5000)));
        var orig = H.Run(k => k.Reverse(p2.EntryId, ReversalWhen.Original));   // September is open: the original's date, not late
        Assert.Equal((D("2026-09-12"), false), (orig.Entry.Date, orig.Entry.Late));

        var p3 = H.Run(k => k.Post(Simple("2026-09-14", Placement.Strict, 5000)));
        await H.CloseMonthAsync("2026-09");
        var late = H.Run(k => k.Reverse(p3.EntryId, ReversalWhen.Original));   // Late placement: the closed original month shifts it
        Assert.True(late.Entry.Late);
        Assert.Equal(D("2027-01-01"), late.Entry.Date);

        var p4 = H.Run(k => k.Post(Simple("2026-08-14", Placement.AtDate, 5000)));   // AtOriginalExempt reverses only an at_date entry
        await H.CloseMonthAsync("2026-08");
        var exempt = H.Run(k => k.Reverse(p4.EntryId, ReversalWhen.AtOriginalExempt));   // lands in the closed month on purpose (D-10)
        Assert.Equal((D("2026-08-14"), false), (exempt.Entry.Date, exempt.Entry.Late));
        Assert.Equal("at_date", await H.ScalarAsync<string>("SELECT placement FROM teas.journal_entries WHERE id = @e", ("e", exempt.EntryId)));

        var p5 = H.Run(k => k.Post(YearCloseIntent("2026-12-31")));   // YearEnd reverses only a year-close entry
        var yearEnd = H.Run(k => k.Reverse(p5.EntryId, ReversalWhen.YearEnd));
        Assert.Equal(D("2026-12-31"), yearEnd.Entry.Date);
        Assert.Equal("year_close", await H.ScalarAsync<string>("SELECT placement FROM teas.journal_entries WHERE id = @e", ("e", yearEnd.EntryId)));
    }

    [Fact]
    public async Task EveryReversalWhenButYearEndRefusesAnOriginalInAClosedYear()
    {
        await H.ExecAsync("INSERT INTO teas.periods (company_id, month, status) SELECT @c, '2025-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) m");   // 2025 has rows (nothing predates the first row)
        var strict = H.Run(k => k.Post(Simple("2025-06-10", Placement.Strict)));
        var atDate = H.Run(k => k.Post(Simple("2025-06-11", Placement.AtDate)));
        var yc = await H.CloseYearAsync(2025);   // the year's own closing entry, source year_close
        Assert.Equal("period.year_closed", Refused(() => H.Run(k => k.Reverse(strict.EntryId, ReversalWhen.Today))).Code);
        Assert.Equal("period.year_closed", Refused(() => H.Run(k => k.Reverse(strict.EntryId, ReversalWhen.Original))).Code);
        Assert.Equal("period.year_closed", Refused(() => H.Run(k => k.Reverse(atDate.EntryId, ReversalWhen.AtOriginalExempt))).Code);
        Assert.Equal(EntryKind.Reversal, H.Run(k => k.Reverse(yc, ReversalWhen.YearEnd)).Entry.Kind);   // the year-close path is the exempt one
    }

    [Fact]
    public async Task ARaisedPeriodStateIsReadFromTheCommittedRowsOnly()
    {
        // a closed month with no period row at all is open; a reopened one (status open) accepts again
        var posted = H.Run(k => k.Post(Simple("2026-03-05", Placement.Strict)));
        await H.CloseMonthAsync("2026-03");
        Assert.Equal("period.closed", Refused(() => H.Run(k => k.Post(Simple("2026-03-05", Placement.Strict)))).Code);
        await H.ExecAsync("UPDATE teas.periods SET status = 'open', closed_at = NULL, closed_by = NULL WHERE company_id = @c AND month = '2026-03'");
        Assert.Equal(D("2026-03-05"), H.Run(k => k.Post(Simple("2026-03-05", Placement.Strict))).Entry.Date);
        Assert.NotEqual(Guid.Empty, posted.EntryId);
    }

    [Fact]
    public async Task TheKernelVerifiesEveryExemptionItselfACallerCannotClaimOne()
    {
        // YearClose placement: only the year close's own source, only Dec 31
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-31", Placement.YearClose, EntryKind.Original, null, ManualScope.None, new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 100, "b"))))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(YearCloseIntent("2026-12-30")))).Code);
        // reversal modes only on the right originals
        var strict = H.Run(k => k.Post(Simple("2026-09-05", Placement.Strict)));
        var yc = H.Run(k => k.Post(YearCloseIntent("2026-12-31")));
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(strict.EntryId, ReversalWhen.YearEnd))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(strict.EntryId, ReversalWhen.AtOriginalExempt))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(yc.EntryId, ReversalWhen.Today))).Code);   // not the line_count CHECK 500
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(yc.EntryId, ReversalWhen.Original))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Reverse(yc.EntryId, ReversalWhen.AtOriginalExempt))).Code);
        Assert.Equal(2, await CountEntriesAsync());
    }

    [Fact]
    public async Task ReverseTodayWithTheOriginalsMonthClosedAndTheBusinessMonthOpenLandsOnTheFirstOfThisMonthLate()
    {
        var posted = H.Run(k => k.Post(Simple("2026-10-12", Placement.Strict)));
        await H.CloseMonthAsync("2026-10");
        var rev = H.Run(k => k.Reverse(posted.EntryId, ReversalWhen.Today));   // business date 2026-12-10, December open
        Assert.Equal((D("2026-12-01"), true), (rev.Entry.Date, rev.Entry.Late));
    }

    [Fact]
    public async Task AnAtDatePostIntoAClosedMonthStoresAtDateAndTheStrictRuleStillHoldsForTheRest()
    {
        await H.CloseMonthAsync("2026-11");
        var posted = H.Run(k => k.Post(Simple("2026-11-20", Placement.AtDate)));
        Assert.Equal("at_date", await H.ScalarAsync<string>("SELECT placement FROM teas.journal_entries WHERE id = @e", ("e", posted.EntryId)));
        Assert.Equal(0L, await H.ScalarAsync<long>("""
            SELECT count(*) FROM teas.journal_entries e JOIN teas.periods p ON p.company_id = e.company_id AND p.month = to_char(e.date, 'YYYY-MM')
            WHERE e.company_id = @c AND p.status = 'closed' AND e.placement IN ('strict', 'late')
            """));   // L-I7: only the stored exemption sits in a closed month
        Assert.Equal("period.closed", Refused(() => H.Run(k => k.Post(Simple("2026-11-20", Placement.Strict)))).Code);
    }
}
