using System.Diagnostics;
using Npgsql;
using Teas.App.Ledger;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;
using Xunit.Abstractions;
using static Teas.Integration.Tests.Harness.LedgerHost;

namespace Teas.Integration.Tests.Ledger;

/// <summary>Real time, strictly increasing: a poster's posted_at and a closer's closed_at order like the commits that produced them (a frozen fake clock would tie).</summary>
sealed class MonotonicClock(DateTimeOffset start) : TimeProvider
{
    readonly Stopwatch _sw = Stopwatch.StartNew();
    public override DateTimeOffset GetUtcNow() => start + _sw.Elapsed;
}

/// <summary>A floor that dawdles after the period state was read: widens the window between the read and the commit.</summary>
sealed class SlowFloor : IPlacementFloor
{
    public async Task<BusinessDate?> FloorAsync(Guid company, IReadOnlyCollection<string> accountCodes, CancellationToken ct) { await Task.Delay(25, ct); return null; }
}

// SP4.1 L2: L-I7 under a real race. 50 runs, each its own month, a fresh two-party barrier, close-of-M against post-into-M.
public sealed class ClosedPeriodRaceTests(ITestOutputHelper output) : LedgerTestBase
{
    const int Runs = 50;

    [Fact]
    public async Task NoEntryIsPostedIntoAMonthAfterItsCloseAcrossFiftyRaces()
    {
        var clock = new MonotonicClock(DateTimeOffset.Parse("2030-01-01T00:00:00Z"));
        await H.ExecAsync("INSERT INTO teas.periods (company_id, month, status) SELECT @c, to_char(date '2030-01-01' + (g || ' month')::interval, 'YYYY-MM'), 'open' FROM generate_series(0, 59) g ON CONFLICT DO NOTHING");
        var posted = 0;
        var refused = 0;
        for (var i = 0; i < Runs; i++)
        {
            var month = new DateOnly(2030, 1, 1).AddMonths(i);
            var key = month.ToString("yyyy-MM");
            var barrier = new AsyncBarrier(2);   // a fresh barrier per run: a reused one is already open
            var jitter = i % 7;
            var late = i % 2 == 1;   // spreads the two sides over their whole overlap window

            var poster = Task.Run(async () =>
            {
                await barrier.ArriveAsync();
                try
                {
                    var p = H.Run(k => k.Post(Simple(key + "-05", late ? Placement.Late : Placement.Strict)), clock: clock);   // odd runs post Late: a shift into another month must lock that month too
                    return (Ok: true, p.Entry.Date, Code: "");
                }
                catch (TeasException e) { return (false, default, e.Code); }
            });
            var closer = Task.Run(async () =>
            {
                await barrier.ArriveAsync();
                if (jitter > 3) await Task.Delay(jitter - 3);
                // the L5 close command's locking, through the same key code the kernel uses: year shared, month EXCLUSIVE, then the state change, stamped after the lock is held
                await H.SqlAsync(async (c, t) =>
                {
                    await PeriodGate.LockAsync(t, H.Company, PeriodGate.YearKey(month.Year), exclusive: false, CancellationToken.None);
                    await PeriodGate.LockAsync(t, H.Company, key, exclusive: true, CancellationToken.None);
                    await using var cmd = new NpgsqlCommand("UPDATE teas.periods SET status = 'closed', closed_at = @at, closed_by = '{}' WHERE company_id = @c AND month = @m", c, t);
                    cmd.Parameters.AddWithValue("c", H.Company);
                    cmd.Parameters.AddWithValue("m", key);
                    cmd.Parameters.AddWithValue("at", clock.GetUtcNow());
                    return await cmd.ExecuteNonQueryAsync();
                });
            });
            await Task.WhenAll(poster, closer);
            var r = await poster;
            if (r.Ok) posted++;
            else
            {
                refused++;
                Assert.False(late, "a Late post is never refused for a closed month");
                Assert.Equal("period.closed", r.Code);   // the only legitimate refusal: the close won
            }
        }
        output.WriteLine($"race outcomes over {Runs} runs: posted-before-close={posted}, refused-after-close={refused}");

        // L-I7: no strict entry sits in a closed month with a posted_at at or after that month's closed_at
        var violations = await H.ScalarAsync<long>("""
            SELECT count(*) FROM teas.journal_entries e JOIN teas.periods p ON p.company_id = e.company_id AND p.month = to_char(e.date, 'YYYY-MM')
            WHERE e.company_id = @c AND p.status = 'closed' AND e.posted_at >= p.closed_at
            """);
        Assert.Equal(0, violations);
        Assert.Equal(posted, await CountEntriesAsync());
        Assert.Equal(Runs, posted + refused);
    }

    [Fact]
    public async Task ALateEntryShiftedIntoAnotherMonthHoldsThatMonthsLockToo()
    {
        // run i: month 0 is closed, months 0..i-1 too; a Late post asks for month 0 and is shifted to the first open month, i, while a closer closes month i
        var clock = new MonotonicClock(DateTimeOffset.Parse("2030-01-01T00:00:00Z"));
        await H.ExecAsync("INSERT INTO teas.periods (company_id, month, status) SELECT @c, to_char(date '2030-01-01' + (g || ' month')::interval, 'YYYY-MM'), 'open' FROM generate_series(0, 59) g ON CONFLICT DO NOTHING");
        await H.ExecAsync("UPDATE teas.periods SET status = 'closed', closed_at = @at, closed_by = '{}' WHERE company_id = @c AND month = '2030-01'", ("at", clock.GetUtcNow()));
        for (var i = 1; i <= Runs; i++)
        {
            var month = new DateOnly(2030, 1, 1).AddMonths(i);
            var key = month.ToString("yyyy-MM");
            var barrier = new AsyncBarrier(2);
            var poster = Task.Run(async () => { await barrier.ArriveAsync(); return H.Run(k => k.Post(Simple("2030-01-05", Placement.Late)), clock: clock, floors: [new SlowFloor()]); });
            var closer = Task.Run(async () =>
            {
                await barrier.ArriveAsync();
                if (i % 5 > 2) await Task.Delay(i % 5 - 2);
                await H.SqlAsync(async (c, t) =>
                {
                    await PeriodGate.LockAsync(t, H.Company, PeriodGate.YearKey(month.Year), exclusive: false, CancellationToken.None);
                    await PeriodGate.LockAsync(t, H.Company, key, exclusive: true, CancellationToken.None);
                    await using var cmd = new NpgsqlCommand("UPDATE teas.periods SET status = 'closed', closed_at = @at, closed_by = '{}' WHERE company_id = @c AND month = @m", c, t);
                    cmd.Parameters.AddWithValue("c", H.Company);
                    cmd.Parameters.AddWithValue("m", key);
                    cmd.Parameters.AddWithValue("at", clock.GetUtcNow());
                    return await cmd.ExecuteNonQueryAsync();
                });
            });
            await Task.WhenAll(poster, closer);
            Assert.True((await poster).Entry.Late);
        }
        Assert.Equal(0, await H.ScalarAsync<long>("""
            SELECT count(*) FROM teas.journal_entries e JOIN teas.periods p ON p.company_id = e.company_id AND p.month = to_char(e.date, 'YYYY-MM')
            WHERE e.company_id = @c AND p.status = 'closed' AND e.posted_at >= p.closed_at
            """));
        Assert.Equal(Runs, await CountEntriesAsync());
    }
}
