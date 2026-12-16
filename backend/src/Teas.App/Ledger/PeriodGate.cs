using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger;

/// <summary>SP4.1 4.8: a later earliest date for an entry touching an account (SP4.5: a bank GL's go-live). Returns null when the entry has no floor. Runs on the command's transaction.</summary>
public interface IPlacementFloor
{
    Task<BusinessDate?> FloorAsync(Guid company, IReadOnlyCollection<string> accountCodes, CancellationToken ct);
}

/// <summary>Where an entry lands: the date, and whether a closed month or a floor moved it ("แก้ไขย้อนหลัง").</summary>
public readonly record struct PlacedDate(BusinessDate Date, bool Late);

/// <summary>
/// SP4.1 4.3 (placement) and 4.6 (locks). Advisory locks are transaction-scoped, key = hashtextextended(company_id || '|' || k, 0), k = 'Y'||year or the month 'YYYY-MM':
/// posters take the year key SHARED then the month key SHARED, closers the year key SHARED then the month key EXCLUSIVE, a year close the year key EXCLUSIVE; always year → month.
/// The period commands (L5) add the chain key 'P' EXCLUSIVE first, and a year close the posting-config key (SHARED) before that: posting-config → P → year → month (posters never take P).
/// The lock is its own statement and the period state is read AFTER it (READ COMMITTED: a later statement sees what the holder committed), so a poster either sees the
/// month closed or commits before the closer proceeds (L-I7).
/// </summary>
public sealed class PeriodGate(TeasDbContext db, TimeProvider clock, IEnumerable<IPlacementFloor> floors)
{
    static readonly string[] MonthsTh = ["ม.ค.", "ก.พ.", "มี.ค.", "เม.ย.", "พ.ค.", "มิ.ย.", "ก.ค.", "ส.ค.", "ก.ย.", "ต.ค.", "พ.ย.", "ธ.ค."];
    static string MonthLabelTh(string month) => $"{MonthsTh[int.Parse(month[5..7]) - 1]} {int.Parse(month[..4]) + 543}";

    public static string YearKey(int year) => "Y" + year;
    public static string MonthKey(BusinessDate d) => d.Value.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>The one place the lock key is built. Month close / reopen (L5) and the tests' stand-in closer take their locks through here too.</summary>
    public static async Task LockAsync(NpgsqlTransaction tx, Guid company, string key, bool exclusive, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(
            $"SELECT pg_advisory_xact_lock{(exclusive ? "" : "_shared")}(hashtextextended(@c::text || '|' || @k, 0))", tx.Connection, tx);
        cmd.Parameters.AddWithValue("c", company);
        cmd.Parameters.AddWithValue("k", key);
        try { await cmd.ExecuteScalarAsync(ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw Deadlock(); }
    }

    /// <summary>A PG deadlock (40P01) between two lockers is a retry, never a 500 (§4.6).</summary>
    public static TeasException Deadlock() => new("record.version_conflict", "another command holds the period lock the other way round; retry");

    /// <summary>The command's transaction. The lock-then-read barrier needs a fresh snapshot per statement, so the EFFECTIVE isolation must be read committed (§4.6).</summary>
    async Task<NpgsqlTransaction> TxAsync(CancellationToken ct)
    {
        var tx = (NpgsqlTransaction)(db.Database.CurrentTransaction?.GetDbTransaction()
            ?? throw new InvalidOperationException("the ledger runs inside the command's transaction (db.Database.BeginTransactionAsync), or no RLS context is set"));
        await using var cmd = new NpgsqlCommand("SHOW transaction_isolation", tx.Connection, tx);
        if ((string?)await cmd.ExecuteScalarAsync(ct) != "read committed")
            throw new InvalidOperationException("the ledger needs a READ COMMITTED transaction (the period-lock barrier reads a fresh snapshot after the lock)");
        return tx;
    }

    /// <summary>Shared year key, then shared month key, of each date.</summary>
    public async Task LockSharedAsync(Guid company, IEnumerable<BusinessDate> dates, CancellationToken ct)
    {
        foreach (var d in dates.Distinct())
        {
            var tx = await TxAsync(ct);
            await LockAsync(tx, company, YearKey(d.Value.Year), exclusive: false, ct);
            await LockAsync(tx, company, MonthKey(d), exclusive: false, ct);
        }
    }

    async Task<(HashSet<string> Months, HashSet<int> Years, string? Floor)> StateAsync(Guid company, CancellationToken ct)
    {
        var months = new HashSet<string>();
        var years = new HashSet<int>();
        await using (var cmd = TxSql.Cmd(db, "SELECT month FROM teas.periods WHERE company_id = @c AND status = 'closed'", TxSql.P("c", company)))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) months.Add(r.GetString(0));
        await using (var cmd = TxSql.Cmd(db, "SELECT year FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", TxSql.P("c", company)))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) years.Add(r.GetInt32(0));
        // the first row: nothing is dated before it (L5b). It only ever moves DOWN (rows are never deleted; EnsureYear adds first-1), so a stale read can only refuse, never strand a line: no lock is needed.
        string? floor;
        await using (var cmd = TxSql.Cmd(db, "SELECT min(month) FROM teas.periods WHERE company_id = @c", TxSql.P("c", company)))
            floor = await cmd.ExecuteScalarAsync(ct) as string;
        return (months, years, floor);
    }

    /// <summary>First day of the earliest month ≥ the business date's month whose period row is not closed (a month without a row is open).</summary>
    BusinessDate FirstOpenDate(HashSet<string> closed)
    {
        var today = BusinessDate.Today(clock).Value;
        var m = new DateOnly(today.Year, today.Month, 1);
        for (var i = 0; i < 1200; i++, m = m.AddMonths(1))
            if (!closed.Contains(m.ToString("yyyy-MM", CultureInfo.InvariantCulture))) return new BusinessDate(m);
        return new BusinessDate(today);
    }

    static TeasException YearClosed(BusinessDate d) =>
        new("period.year_closed", $"ปีบัญชี {d.Value.Year + 543} ปิดแล้ว ลงรายการ แก้ไข หรือกลับรายการที่ลงวันที่ {d} ไม่ได้ ทางออก: เปิดปีบัญชีอีกครั้ง (หน้าปิดงวดบัญชี)");

    /// <summary>422 period.year_closed when the date's year has a live year close. The caller holds the year lock.</summary>
    public async Task RefuseYearClosedAsync(Guid company, BusinessDate d, CancellationToken ct)
    {
        if ((await StateAsync(company, ct)).Years.Contains(d.Value.Year)) throw YearClosed(d);
    }

    public async Task<bool> MonthClosedAsync(Guid company, BusinessDate d, CancellationToken ct) => (await StateAsync(company, ct)).Months.Contains(MonthKey(d));

    /// <summary>First day of the earliest month at or after <paramref name="from"/> that is not closed; the date itself when its month is open (never earlier than <paramref name="from"/>).</summary>
    static BusinessDate FirstOpenOnOrAfter(BusinessDate from, HashSet<string> closed)
    {
        if (!closed.Contains(MonthKey(from))) return from;
        var m = new DateOnly(from.Value.Year, from.Value.Month, 1).AddMonths(1);
        while (closed.Contains(m.ToString("yyyy-MM", CultureInfo.InvariantCulture))) m = m.AddMonths(1);
        return new BusinessDate(m);
    }

    async Task<PlacedDate> ComputeAsync(Guid company, Placement placement, BusinessDate asked, IReadOnlyCollection<string> codes, bool late, SourceKind source, CancellationToken ct)
    {
        var (closed, years, firstRow) = await StateAsync(company, ct);
        if (placement == Placement.YearClose && (source != SourceKind.YearClose || asked.Value.Month != 12 || asked.Value.Day != 31))
            throw new TeasException("ledger.invariant", "the year-close placement belongs to the year close (source year_close, dated Dec 31)");   // the kernel verifies the exemption itself (4.3)
        if (placement != Placement.YearClose && years.Contains(asked.Value.Year)) throw YearClosed(asked);   // the D-10 exemption ends at a closed year (AC6)
        // L5b: no entry before the first period row, whatever the placement; the one exemption is the opening balance posted AtDate (its AtOriginalExempt reversal is the same pair)
        var exempt = source == SourceKind.Opening && placement == Placement.AtDate;
        if (!exempt && firstRow is null)
            throw new TeasException("period.closed", "ยังไม่มีงวดบัญชีของบริษัทนี้ ลงรายการไม่ได้ ทางออก: เปิดหน้างวดบัญชี ระบบจะสร้างปีบัญชีปัจจุบันให้");   // the books have no periods yet: route 26 makes the business year
        if (!exempt && firstRow is not null && string.CompareOrdinal(MonthKey(asked), firstRow) < 0)
            throw new TeasException("period.closed",
                $"งวดบัญชี {MonthLabelTh(MonthKey(asked))} อยู่ก่อนงวดแรกของบัญชี ({MonthLabelTh(firstRow)}) ลงรายการลงวันที่ก่อนงวดแรกไม่ได้ ทางออก: เปลี่ยนวันที่เป็น {new BusinessDate(new DateOnly(int.Parse(firstRow[..4]), int.Parse(firstRow[5..7]), 1))} เป็นต้นไป"
                + (closed.Count == 0 ? $" หรือปิดงวด ม.ค. {int.Parse(firstRow[..4]) - 1 + 543} (ตราบที่ยังไม่มีงวดใดปิด ระบบจะสร้างปีนั้นให้)" : ""));
        switch (placement)
        {
            case Placement.Strict when closed.Contains(MonthKey(asked)):
                throw new TeasException("period.closed",
                    $"งวดบัญชี {MonthLabelTh(MonthKey(asked))} ปิดแล้ว ออกเอกสารลงวันที่ในงวดนี้ไม่ได้ ให้เปลี่ยนวันที่เป็น {FirstOpenDate(closed)} เป็นต้นไป หรือขอเปิดงวดอีกครั้ง");
            case Placement.Late:
                // shift → floor → shift (mock `placed`): a floor that lands in a closed month moves on to an open one
                var date = asked;
                if (closed.Contains(MonthKey(date))) { date = FirstOpenDate(closed); late = true; }
                foreach (var f in floors)
                    if (await f.FloorAsync(company, codes, ct) is { } floor && floor.Value > date.Value) { date = floor; late = true; }
                if (closed.Contains(MonthKey(date))) { date = FirstOpenOnOrAfter(date, closed); late = true; }   // ruling 2026-12-16: never earlier than the floor
                return new PlacedDate(date, late);
            default:   // Strict in an open month; AtDate: the date as asked in any month state; YearClose: its months are closed by precondition
                return new PlacedDate(asked, false);
        }
    }

    /// <summary>
    /// The date the entry lands on. With <paramref name="locks"/> the shared year and month locks of the landing date are held before the state is read; a shift into another
    /// month locks that month too and reads again, until the landing month is one we hold (so L-I7 holds for the month the entry really lands in).
    /// </summary>
    public async Task<PlacedDate> PlaceAsync(Guid company, Placement placement, BusinessDate asked, IReadOnlyCollection<string> accountCodes, SourceKind source, bool locks, CancellationToken ct, bool lateAlready = false)
    {
        var held = new HashSet<string>();
        var want = asked;
        for (var pass = 0; pass < 8; pass++)
        {
            if (locks && held.Add(MonthKey(want))) await LockSharedAsync(company, [want], ct);
            var placed = await ComputeAsync(company, placement, asked, accountCodes, lateAlready, source, ct);
            if (!locks || held.Contains(MonthKey(placed.Date))) return placed;
            want = placed.Date;
        }
        throw new TeasException("record.version_conflict", "the period state kept changing while the entry was being placed; retry");
    }
}
