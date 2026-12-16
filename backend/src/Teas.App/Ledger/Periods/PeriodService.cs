using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;
using Microsoft.EntityFrameworkCore.Storage;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Companies;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.Periods;

/// <summary>Contract <c>ClosePeriodBody</c>: the warnings the closer saw. The mock tolerates a missing list (= none), so does this.</summary>
public sealed record AckItem(string Code, int Count);
public sealed record ClosePeriodBody(IReadOnlyList<AckItem>? Acknowledge = null);
/// <summary>Contract <c>ReasonBody</c>; a missing reason is the reason_required answer, not a binding failure (the mock's <c>b.reason ?? ''</c>).</summary>
public sealed record ReasonBody(string? Reason = null);

public sealed record ReopenView(DateTimeOffset At, string Reason, string By);
public sealed record PeriodMonthView(string Month, string Status, IReadOnlyList<ChecklistItem> Acknowledged, IReadOnlyList<ReopenView> Reopened, bool InClosedYear, DateTimeOffset? ClosedAt = null, string? ClosedBy = null);
public sealed record YearCloseView(Guid Id, int Year, BusinessDate Date, DateTimeOffset ClosedAt, string ClosedBy, Money Net, IReadOnlyList<JournalLinePreview> Lines);
public sealed record PeriodNext(bool CloseYear, bool ReopenYear, string? Close = null, string? Reopen = null);
public sealed record PeriodsView(int Year, IReadOnlyList<int> Years, IReadOnlyList<PeriodMonthView> Months, IReadOnlyList<ReopenView> YearReopened, PeriodNext Next, YearCloseView? YearClose = null);
public sealed record ChecklistView(IReadOnlyList<ChecklistItem> Items);

/// <summary>
/// SP4.1 L5 (routes 26-29): the period view, the checklist, close / reopen of a month (mock engine/close.ts; spec 4.6). A command takes its locks in ONE order: the posting-config key
/// (year close only), the period-chain key, the year key, the month key; then it re-reads the state in a NEW statement (READ COMMITTED: a locking statement that waited returns its
/// pre-wait snapshot). The chain key (<c>P</c>, exclusive) is added to the spec's year / month keys: close(M+1) and reopen(M) hold different month keys and each passes its order check
/// on the other's uncommitted state, which would leave an open month before a closed one (L-I27); the same hole exists between a year close and the reopen of the year before it.
/// Posters never take it.
/// </summary>
public sealed partial class PeriodService(TeasDbContext db, TenantScope scope, IAudit audit, AuditContext actor, TimeProvider clock, ChecklistRegistry checklist)
{
    internal Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    [GeneratedRegex(@"^\d{4}-(0[1-9]|1[0-2])$")] private static partial Regex MonthRule();

    static readonly string[] MonthsTh = ["ม.ค.", "ก.พ.", "มี.ค.", "เม.ย.", "พ.ค.", "มิ.ย.", "ก.ค.", "ส.ค.", "ก.ย.", "ต.ค.", "พ.ย.", "ธ.ค."];
    internal static string Label(string month) => $"{MonthsTh[int.Parse(month[5..7]) - 1]} {int.Parse(month[..4]) + 543}";

    internal static TeasException NotFound(string month) => new("period.not_found", $"ไม่พบงวดบัญชี {month}");

    // ---------------------------------------------------------------- locks, transaction

    internal const string ChainKey = "P";

    /// <summary>The chain key EXCLUSIVE, then (month commands) the year key SHARED and the month key EXCLUSIVE, or (year commands) the year key EXCLUSIVE.</summary>
    internal async Task LockAsync(Guid company, int year, string? month, CancellationToken ct)
    {
        var tx = (NpgsqlTransaction)db.Database.CurrentTransaction!.GetDbTransaction();
        await PeriodGate.LockAsync(tx, company, ChainKey, exclusive: true, ct);
        await PeriodGate.LockAsync(tx, company, PeriodGate.YearKey(year), exclusive: month is null, ct);
        if (month is not null) await PeriodGate.LockAsync(tx, company, month, exclusive: true, ct);
    }

    /// <summary>One command: its own transaction, committed before the caller's scope goes; a PG deadlock is the retry answer (409 record.version_conflict).</summary>
    internal async Task<T> InTxAsync<T>(Func<Task<T>> work, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var result = await work();
            await tx.CommitAsync(ct);
            return result;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }
    }

    internal object ActorJson() => actor.Actor is { } a ? new { id = a.Id, name = a.Name } : throw new InvalidOperationException("a period command needs AuditContext.Actor");

    // ---------------------------------------------------------------- reads

    sealed record Row(string Month, string Status, DateTimeOffset? ClosedAt, string? ClosedBy, string Acknowledged);

    Task<List<Row>> RowsAsync(Guid company, CancellationToken ct) =>
        Q.ManyAsync(db, "SELECT month, status, closed_at, closed_by ->> 'name', acknowledged::text FROM teas.periods WHERE company_id = @c ORDER BY month",
            r => new Row(r.GetString(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetFieldValue<DateTimeOffset>(2), r.IsDBNull(3) ? null : r.GetString(3), r.GetString(4)), ct, TxSql.P("c", company));

    /// <summary>
    /// The twelve open rows of a calendar year, idempotently, and the rows stay CONTIGUOUS (spec 4.6): with none, the year; above the latest year, every missing year latest+1 … y while y ≤ business year + 1;
    /// below the first, ONLY first−1 and ONLY for close / reopen (routes 28 / 29), while no month is closed (an earlier open year would break the closed prefix, L-I27); route 26 never makes a year below the first. A year it may not make stays without rows. It decides on an unlocked read and takes the chain key only to insert
    /// (a close of a month of the first year must not interleave), then reads the range in a statement of its own.
    /// </summary>
    internal async Task EnsureYearAsync(Guid company, int year, bool mayMakeBelowFirst, CancellationToken ct)
    {
        if (year is < 1000 or > 9999) return;
        async Task<(int First, int Latest, bool AnyClosed)> RangeAsync() => (await Q.ManyAsync(db,
            "SELECT coalesce(min(substr(month, 1, 4)::int), 0), coalesce(max(substr(month, 1, 4)::int), 0), coalesce(bool_or(status = 'closed'), false) FROM teas.periods WHERE company_id = @c",
            r => (r.GetInt32(0), r.GetInt32(1), r.GetBoolean(2)), ct, TxSql.P("c", company))).Single();
        // The bounds are decided on an unlocked read; P is taken only when rows will be inserted, so a refused read never waits behind a running year close (L5 review N6).
        bool WillInsert(int first, int latest, bool anyClosed) =>
            latest == 0 || (year > latest ? year <= BusinessDate.Today(clock).Value.Year + 1 : year == first - 1 && mayMakeBelowFirst && !anyClosed);
        var (first, latest, anyClosed) = await RangeAsync();
        if (!WillInsert(first, latest, anyClosed)) return;
        await PeriodGate.LockAsync((NpgsqlTransaction)db.Database.CurrentTransaction!.GetDbTransaction(), company, ChainKey, exclusive: true, ct);
        (first, latest, anyClosed) = await RangeAsync();
        if (!WillInsert(first, latest, anyClosed)) return;
        var (from, to) = latest == 0 ? (year, year) : year > latest ? (latest + 1, year) : (year, first - 1);
        await Q.ExecAsync(db, """
            INSERT INTO teas.periods (company_id, month, status)
            SELECT @c, y::text || '-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(@f, @t) AS y, generate_series(1, 12) AS m
            ON CONFLICT DO NOTHING
            """, ct, TxSql.P("c", company), TxSql.P("f", from), TxSql.P("t", to));
    }

    internal async Task<PeriodsView> BuildViewAsync(Guid company, int year, CancellationToken ct)
    {
        var rows = await RowsAsync(company, ct);
        var live = (await Q.ManyAsync(db, "SELECT year FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", r => r.GetInt32(0), ct, TxSql.P("c", company))).ToHashSet();
        var reopens = (await Q.ManyAsync(db, "SELECT month, at, reason, by ->> 'name' FROM teas.period_reopens WHERE company_id = @c AND month LIKE @y || '-%' ORDER BY at, id",
            r => (Month: r.GetString(0), View: new ReopenView(r.GetFieldValue<DateTimeOffset>(1), r.GetString(2), r.GetString(3))), ct, TxSql.P("c", company), TxSql.P("y", year.ToString(CultureInfo.InvariantCulture)))).ToLookup(x => x.Month, x => x.View);
        var months = rows.Where(r => r.Month.StartsWith(year + "-", StringComparison.Ordinal)).Select(r => new PeriodMonthView(r.Month, r.Status,
            JsonSerializer.Deserialize<List<ChecklistItem>>(r.Acknowledged, JsonSerializerOptions.Web)!, reopens[r.Month].ToList(), live.Contains(year), r.ClosedAt, r.ClosedBy)).ToList();

        YearCloseView? yc = null;
        if (live.Contains(year))
        {
            var head = (await Q.ManyAsync(db, "SELECT id, date, closed_at, closed_by ->> 'name', net, entry_id FROM teas.year_closes WHERE company_id = @c AND year = @y AND reopened_at IS NULL",
                r => (Id: r.GetGuid(0), Date: r.GetFieldValue<DateOnly>(1), At: r.GetFieldValue<DateTimeOffset>(2), By: r.GetString(3), Net: r.GetDecimal(4), Entry: r.GetGuid(5)), ct, TxSql.P("c", company), TxSql.P("y", year))).Single();
            var lines = await Q.ManyAsync(db, "SELECT account_code, account_name, debit, credit, rule FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e ORDER BY line_no",
                r => new JournalLinePreview(r.GetString(0), r.GetString(1), Money.Of(r.GetDecimal(2)), Money.Of(r.GetDecimal(3)), r.GetString(4)), ct, TxSql.P("c", company), TxSql.P("e", head.Entry));
            yc = new YearCloseView(head.Id, year, new BusinessDate(head.Date), head.At, head.By, Money.Of(head.Net), lines);
        }
        var yearReopened = await Q.ManyAsync(db, "SELECT reopened_at, reopen_reason, reopened_by ->> 'name' FROM teas.year_closes WHERE company_id = @c AND year = @y AND reopened_at IS NOT NULL ORDER BY reopened_at, id",
            r => new ReopenView(r.GetFieldValue<DateTimeOffset>(0), r.GetString(1), r.GetString(2)), ct, TxSql.P("c", company), TxSql.P("y", year));

        var firstOpen = rows.FirstOrDefault(r => r.Status == "open")?.Month;
        var lastClosed = rows.LastOrDefault(r => r.Status == "closed")?.Month;
        var next = new PeriodNext(
            CloseYear: yc is null && months.Count == 12 && months.All(m => m.Status == "closed") && new DateOnly(year, 12, 31) <= BusinessDate.Today(clock).Value,
            ReopenYear: yc is not null, Close: firstOpen,
            Reopen: lastClosed is not null && !live.Contains(int.Parse(lastClosed[..4])) ? lastClosed : null);
        return new PeriodsView(year, rows.Select(r => int.Parse(r.Month[..4])).Distinct().ToList(), months, yearReopened, next, yc);
    }

    /// <summary>Route 26. Default year = the year of the first open row (else the business year). The year asked for is made if it may be (EnsureYear).</summary>
    public Task<PeriodsView> ViewAsync(int? year, CancellationToken ct) => InTxAsync(async () =>
    {
        var company = Company;
        var all = await RowsAsync(company, ct);   // no year asked: the first open row's year, else the year after the latest, else the business year
        var y = year ?? (all.FirstOrDefault(r => r.Status == "open") is { } o ? int.Parse(o.Month[..4]) : all.Count > 0 ? int.Parse(all[^1].Month[..4]) + 1 : BusinessDate.Today(clock).Value.Year);
        await EnsureYearAsync(company, y, mayMakeBelowFirst: false, ct);
        return await BuildViewAsync(company, y, ct);
    }, ct);

    /// <summary>Route 27.</summary>
    public async Task<ChecklistView> ChecklistAsync(string? month, CancellationToken ct)
    {
        if (month is null || !MonthRule().IsMatch(month)) throw new TeasException("period.invalid", "งวดต้องอยู่ในรูปแบบ ปปปป-ดด");
        var company = Company;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        return new ChecklistView(await checklist.ItemsAsync(company, month, ct));
    }

    // ---------------------------------------------------------------- close / reopen a month

    static string Said(IEnumerable<ChecklistItem> items) => string.Join("; ", items.Select(i => $"{i.LabelTh} {i.Count} รายการ (ทางออก: {i.Href})"));
    static string Key(IEnumerable<(string Code, int Count)> l) => string.Join(",", l.Select(i => $"{i.Code}:{i.Count}").Order(StringComparer.Ordinal));

    /// <summary>Route 28 (mock <c>closePeriod</c>): in order, never with a blocking item, the warnings acknowledged exactly; the warnings are stored as they were.</summary>
    public Task<PeriodsView> CloseAsync(string month, ClosePeriodBody body, CancellationToken ct)
    {
        var company = Company;
        if (!MonthRule().IsMatch(month)) throw NotFound(month);
        return InTxAsync(async () =>
        {
            await EnsureYearAsync(company, int.Parse(month[..4]), mayMakeBelowFirst: true, ct);
            await LockAsync(company, int.Parse(month[..4]), month, ct);
            var rows = await RowsAsync(company, ct);   // after the locks, in a statement of its own
            var row = rows.FirstOrDefault(r => r.Month == month) ?? throw NotFound(month);
            if (row.Status == "closed") throw new TeasException("period.already_closed", $"งวดบัญชี {Label(month)} ปิดแล้ว");
            var first = rows.First(r => r.Status == "open");
            if (string.CompareOrdinal(first.Month, month) < 0) throw new TeasException("period.order", $"ต้องปิดงวดบัญชีตามลำดับ ปิดงวด {Label(first.Month)} ก่อน");
            var items = (await checklist.ItemsAsync(company, month, ct)).Where(i => i.Count > 0).ToList();
            var blocking = items.Where(i => i.Severity == "blocking").ToList();
            var warnings = items.Where(i => i.Severity != "blocking").ToList();
            if (blocking.Count > 0) throw new TeasException("period.blocked", $"ปิดงวดบัญชี {Label(month)} ไม่ได้: {Said(blocking)}");
            var said = (body.Acknowledge ?? []).Select(a => (a.Code, a.Count)).ToList();
            if ((warnings.Count > 0 || said.Count > 0) && Key(said) != Key(warnings.Select(w => (w.Code, w.Count))))
                throw new TeasException("period.warnings", $"ปิดงวดบัญชี {Label(month)} ต้องรับทราบข้อควรระวังก่อน: {Said(warnings)}");
            await Q.ExecAsync(db, "UPDATE teas.periods SET status = 'closed', closed_at = @at, closed_by = @by, acknowledged = @ack, version = version + 1 WHERE company_id = @c AND month = @m", ct,
                TxSql.P("c", company), TxSql.P("m", month), TxSql.P("at", clock.GetUtcNow()), Q.N("by", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(ActorJson(), JsonSerializerOptions.Web)),
                Q.N("ack", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(warnings, JsonSerializerOptions.Web)));
            await audit.RecordAsync("period.close", month, new { status = "open" }, new { status = "closed", acknowledged = warnings.Select(w => $"{w.Code}:{w.Count}") }, ct);
            return await BuildViewAsync(company, int.Parse(month[..4]), ct);
        }, ct);
    }

    /// <summary>Route 29 (mock <c>reopenPeriod</c>): the latest closed month of an open year, with a reason; the history keeps every reopen.</summary>
    public Task<PeriodsView> ReopenAsync(string month, ReasonBody body, CancellationToken ct)
    {
        var company = Company;
        if (!MonthRule().IsMatch(month)) throw NotFound(month);
        return InTxAsync(async () =>
        {
            var year = int.Parse(month[..4]);
            await EnsureYearAsync(company, year, mayMakeBelowFirst: true, ct);
            await LockAsync(company, year, month, ct);
            var rows = await RowsAsync(company, ct);
            var row = rows.FirstOrDefault(r => r.Month == month) ?? throw NotFound(month);
            if (row.Status != "closed") throw new TeasException("period.not_closed", $"งวดบัญชี {Label(month)} ยังเปิดอยู่");
            var reason = body.Reason?.Trim();
            if (string.IsNullOrEmpty(reason)) throw new TeasException("period.reason_required", "ต้องระบุเหตุผลที่เปิดงวดบัญชี");
            if (await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.year_closes WHERE company_id = @c AND year = @y AND reopened_at IS NULL)", ct, TxSql.P("c", company), TxSql.P("y", year)))
                throw new TeasException("period.year_closed", $"งวดบัญชี {Label(month)} อยู่ในปีบัญชี {year + 543} ที่ปิดแล้ว ทางออก: เปิดปีบัญชีอีกครั้งก่อน");
            var last = rows.Last(r => r.Status == "closed");
            if (string.CompareOrdinal(last.Month, month) > 0) throw new TeasException("period.reopen_order", $"เปิดงวดย้อนหลังได้ครั้งละงวดล่าสุดเท่านั้น เปิดงวด {Label(last.Month)} ก่อน");
            var by = Q.N("by", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(ActorJson(), JsonSerializerOptions.Web));
            await Q.ExecAsync(db, "INSERT INTO teas.period_reopens (company_id, month, at, reason, by) VALUES (@c, @m, @at, @r, @by)", ct,
                TxSql.P("c", company), TxSql.P("m", month), TxSql.P("at", clock.GetUtcNow()), TxSql.P("r", reason), by);
            await Q.ExecAsync(db, "UPDATE teas.periods SET status = 'open', closed_at = NULL, closed_by = NULL, acknowledged = '[]', version = version + 1 WHERE company_id = @c AND month = @m", ct,
                TxSql.P("c", company), TxSql.P("m", month));
            await audit.RecordAsync("period.reopen", month, new { status = "closed" }, new { status = "open", reason }, ct);
            return await BuildViewAsync(company, year, ct);
        }, ct);
    }
}

/// <summary>SP4.1 4.6: <c>CompanySettings.fiscalYearLocked</c> = any closed period row of the company (mock <c>fiscalYearLocked</c>). Replaces SP3's interim "false".</summary>
public sealed class LedgerFiscalYearLock(TeasDbContext db) : IFiscalYearLock
{
    public Task<bool> IsLockedAsync(Guid company, CancellationToken ct) =>
        Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.periods WHERE company_id = @c AND status = 'closed')", ct, TxSql.P("c", company));
}
