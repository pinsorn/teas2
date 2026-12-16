using System.Globalization;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger.Periods;

/// <summary>A refusal of a year close: the Thai text and the screen that fixes it (422 <c>period.blocked</c>).</summary>
public readonly record struct YearCloseRefusal(string Text, string Href);

/// <summary>SP4.1 4.8: refuses a year close after the four ledger checks and before the closing entry is built (SP4.8: the CIT record of the year is not booked). Runs on the command's transaction under the year lock.</summary>
public interface IYearCloseGuard
{
    Task<YearCloseRefusal?> RefuseAsync(Guid company, int year, CancellationToken ct);
}

/// <summary>SP4.1 4.8: refuses a year reopen (SP4.8: the ภ.พ.50 of the year is filed). Returns the Thai text of a 409 <c>filing.locked</c>; null = no objection.</summary>
public interface IYearReopenGuard
{
    Task<string?> RefuseAsync(Guid company, int year, CancellationToken ct);
}

/// <summary>
/// SP4.1 L5 (routes 30-31, mock <c>closeYear</c> / <c>reopenYear</c>; spec 4.7). The closing entry sweeps every revenue and expense account of the year into 3300 and 3300 into 3200 (the net is STATED on the entry
/// and on <c>year_closes.net</c>, L-I19: never the change of 3200, which a dividend also moves). The base is every entry dated in the year but the year-close ones, so a re-close ignores a reversed one.
/// Locks: the posting-config key SHARED (as every poster takes it), then the chain and year keys of <see cref="PeriodService"/>, then a fresh read.
/// </summary>
public sealed class YearCloseService(TeasDbContext db, PeriodService periods, ILedgerKernel kernel, IAudit audit, TimeProvider clock,
    IEnumerable<IYearCloseGuard> closeGuards, IEnumerable<IYearReopenGuard> reopenGuards)
{
    const string SweepRule = "ปิดบัญชีสิ้นปี: ปิดบัญชีรายได้/ค่าใช้จ่ายเข้าบัญชีกำไรขาดทุน";
    const string PlClasses = "('sales-revenue','other-income','cost-of-sales','selling-admin-expense','other-expense','finance-cost','income-tax')";

    static bool TryYear(string s, out int year) => int.TryParse(s, out year) && s.Length == 4 && year >= 1000;

    sealed record Head(Guid Id, Guid Entry);

    /// <summary>Route 30.</summary>
    public Task<PeriodsView> CloseAsync(string yearText, CancellationToken ct)
    {
        var company = periods.Company;
        if (!TryYear(yearText, out var year)) throw new TeasException("period.not_found", $"ไม่พบปีบัญชี {yearText}");
        var be = year + 543;
        return periods.InTxAsync(async () =>
        {
            try { await PostingConfig.LockSharedAsync(db, company, ct); }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }
            await periods.LockAsync(company, year, null, ct);
            var rows = await Q.ManyAsync(db, "SELECT month, status FROM teas.periods WHERE company_id = @c ORDER BY month", r => (Month: r.GetString(0), Status: r.GetString(1)), ct, TxSql.P("c", company));
            var live = (await Q.ManyAsync(db, "SELECT year FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", r => r.GetInt32(0), ct, TxSql.P("c", company))).ToHashSet();
            var mine = rows.Where(r => r.Month.StartsWith(year + "-", StringComparison.Ordinal)).ToList();
            if (mine.Count != 12) throw new TeasException("period.not_found", $"ไม่พบปีบัญชี {year}");
            if (live.Contains(year)) throw new TeasException("period.year_already_closed", $"ปีบัญชี {be} ปิดแล้ว");
            if (mine.Where(r => r.Status != "closed").Select(r => r.Month).FirstOrDefault() is { } open)
                throw new TeasException("period.year_months_open", $"ปิดปีบัญชี {be} ไม่ได้ ต้องปิดครบ 12 งวดก่อน (ยังเปิดอยู่: {PeriodService.Label(open)})");
            var end = new DateOnly(year, 12, 31);
            if (end > BusinessDate.Today(clock).Value) throw new TeasException("period.year_not_ended", $"ปีบัญชี {be} ยังไม่สิ้นสุด (ปิดบัญชีสิ้นปีได้เมื่อพ้น {end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})");
            var prior = rows.Select(r => int.Parse(r.Month[..4])).Where(y => y < year && !live.Contains(y)).Distinct().Order().Cast<int?>().FirstOrDefault();
            if (prior is { } p) throw new TeasException("period.year_order", $"ปิดปีบัญชี {be} ไม่ได้ ปีบัญชี {p + 543} ยังไม่ได้ปิดบัญชีสิ้นปี ทางออก: ปิดปีบัญชี {p + 543} ก่อน");
            foreach (var g in closeGuards)
                if (await g.RefuseAsync(company, year, ct) is { } no) throw new TeasException("period.blocked", $"ปิดปีบัญชี {be} ไม่ได้: {no.Text} (ทางออก: {no.Href})");

            // the sweep: v = debit - credit of every P&L account over the year's other entries
            var balances = await Q.ManyAsync(db, $"""
                SELECT l.account_code, sum(l.debit - l.credit) FROM teas.journal_lines l
                JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
                JOIN teas.accounts a ON a.company_id = l.company_id AND a.id = l.account_id
                WHERE l.company_id = @c AND e.date BETWEEN @f AND @t AND e.source_kind <> 'year_close' AND a.class IN {PlClasses}
                GROUP BY l.account_code HAVING sum(l.debit - l.credit) <> 0 ORDER BY l.account_code COLLATE "C"
                """, r => (Code: r.GetString(0), V: r.GetDecimal(1)), ct, TxSql.P("c", company), TxSql.P("f", new DateOnly(year, 1, 1)), TxSql.P("t", end));
            var lines = new List<IntentLine>();
            long Sat(decimal d) => (long)(d * 100m);
            foreach (var (code, v) in balances) lines.Add(new AccountLine(code, v < 0 ? Sat(-v) : 0, v > 0 ? Sat(v) : 0, SweepRule));
            var dr = balances.Where(b => b.V < 0).Sum(b => -b.V);   // revenue closed
            var cr = balances.Where(b => b.V > 0).Sum(b => b.V);    // expense (and contra-revenue) closed
            var net = dr - cr;
            if (balances.Count > 0)
            {
                // the first postable account of the sub-class BY CODE, active or not: an inactive one is named below, never skipped for the next
                async Task<string> AccountAsync(string sub) => await Q.ScalarAsync<string>(db, "SELECT code FROM teas.accounts WHERE company_id = @c AND sub_class = @s AND postable ORDER BY code COLLATE \"C\" LIMIT 1", ct,
                    TxSql.P("c", company), TxSql.P("s", sub)) ?? throw new TeasException("period.blocked", $"ปิดปีบัญชี {be} ไม่ได้: ไม่มีบัญชีที่ลงรายการได้ประเภท {sub} (ทางออก: เพิ่มบัญชีที่ลงรายการได้ประเภท {sub} ในผังบัญชี)");
                var currentYear = await AccountAsync("current-year");
                if (cr > 0) lines.Add(new AccountLine(currentYear, Sat(cr), 0, "ปิดบัญชีสิ้นปี: ค่าใช้จ่ายรวม"));
                if (dr > 0) lines.Add(new AccountLine(currentYear, 0, Sat(dr), "ปิดบัญชีสิ้นปี: รายได้รวม"));
                if (net != 0)
                {
                    var retained = await AccountAsync("retained");
                    lines.Add(new AccountLine(currentYear, Sat(Math.Max(net, 0)), Sat(Math.Max(-net, 0)), "ปิดบัญชีสิ้นปี: โอนกำไร(ขาดทุน)สุทธิ"));
                    lines.Add(new AccountLine(retained, Sat(Math.Max(-net, 0)), Sat(Math.Max(net, 0)), "ปิดบัญชีสิ้นปี: โอนกำไร(ขาดทุน)สุทธิเข้ากำไรสะสม"));
                }
            }
            // every account the entry uses must take a line (the kernel would refuse with ledger.account_invalid, which route 30 never answers); held FOR SHARE to commit so a deactivation waits
            var used = lines.OfType<AccountLine>().Select(l => l.AccountCode).Distinct().ToArray();
            await Q.ExecAsync(db, "SELECT 1 FROM teas.accounts WHERE company_id = @c AND code = ANY(@u) ORDER BY code COLLATE \"C\" FOR SHARE", ct, TxSql.P("c", company), TxSql.P("u", used));
            if (used.Length > 0 && (await Q.ManyAsync(db, "SELECT code, active FROM teas.accounts WHERE company_id = @c AND code = ANY(@u) AND NOT (active AND postable) ORDER BY code COLLATE \"C\" LIMIT 1", r => (Code: r.GetString(0), Active: r.GetBoolean(1)), ct, TxSql.P("c", company), TxSql.P("u", used))).FirstOrDefault() is { Code: not null } off)
                throw new TeasException("period.blocked", off.Active
                    ? $"ปิดปีบัญชี {be} ไม่ได้: บัญชี {off.Code} เป็นบัญชีหมวด ลงรายการไม่ได้ (ทางออก: ตั้งบัญชี {off.Code} ให้ลงรายการได้ก่อน)"
                    : $"ปิดปีบัญชี {be} ไม่ได้: บัญชี {off.Code} ปิดใช้งานอยู่ (ทางออก: เปิดใช้งานบัญชี {off.Code} ก่อน)");
            var id = Guid.NewGuid();
            var posted = await kernel.PostAsync(new PostingIntent(new PostingSource(SourceKind.YearClose, id), EntryKind.Original, new BusinessDate(end), Placement.YearClose, null, ManualScope.None, lines), ct);
            await Q.ExecAsync(db, "INSERT INTO teas.year_closes (company_id, id, year, date, net, entry_id, closed_at, closed_by) VALUES (@c, @id, @y, @d, @n, @e, @at, @by)", ct,
                TxSql.P("c", company), TxSql.P("id", id), TxSql.P("y", year), TxSql.P("d", end), TxSql.P("n", net), TxSql.P("e", posted.EntryId), TxSql.P("at", clock.GetUtcNow()),
                Q.N("by", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(periods.ActorJson(), JsonSerializerOptions.Web)));
            await audit.RecordAsync("period.year_close", year.ToString(), new { }, new { id, net = Money.Of(net), lines = posted.Entry.Lines.Count }, ct);
            return await periods.BuildViewAsync(company, year, ct);
        }, ct);
    }

    /// <summary>Route 31.</summary>
    public Task<PeriodsView> ReopenAsync(string yearText, ReasonBody body, CancellationToken ct)
    {
        var company = periods.Company;
        if (!TryYear(yearText, out var year)) throw new TeasException("period.year_not_closed", $"ปีบัญชี {yearText} ยังไม่ได้ปิด");   // route 31 declares no 404
        var be = year + 543;
        return periods.InTxAsync(async () =>
        {
            await periods.LockAsync(company, year, null, ct);
            var live = await Q.ManyAsync(db, "SELECT year, id, entry_id FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", r => (Year: r.GetInt32(0), Head: new Head(r.GetGuid(1), r.GetGuid(2))), ct, TxSql.P("c", company));
            if (live.All(l => l.Year != year)) throw new TeasException("period.year_not_closed", $"ปีบัญชี {be} ยังไม่ได้ปิด");
            foreach (var g in reopenGuards)
                if (await g.RefuseAsync(company, year, ct) is { } locked) throw new TeasException("filing.locked", locked);
            var reason = body.Reason?.Trim();
            if (string.IsNullOrEmpty(reason)) throw new TeasException("period.reason_required", "ต้องระบุเหตุผลที่เปิดปีบัญชี");
            if (live.Where(l => l.Year > year).Select(l => (int?)l.Year).Max() is { } later)
                throw new TeasException("period.year_order", $"เปิดปีบัญชี {be} ไม่ได้ ปีบัญชี {later + 543} ยังปิดอยู่ ทางออก: เปิดปีบัญชี {later + 543} ก่อน");
            var head = live.Single(l => l.Year == year).Head;
            var reversal = await kernel.ReverseAsync(head.Entry, ReversalWhen.YearEnd, ct);
            await Q.ExecAsync(db, "UPDATE teas.year_closes SET reopened_at = @at, reopen_reason = @r, reopened_by = @by, reversal_entry_id = @e WHERE company_id = @c AND id = @id", ct,
                TxSql.P("c", company), TxSql.P("id", head.Id), TxSql.P("at", clock.GetUtcNow()), TxSql.P("r", reason), TxSql.P("e", reversal.EntryId),
                Q.N("by", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(periods.ActorJson(), JsonSerializerOptions.Web)));
            await audit.RecordAsync("period.year_reopen", year.ToString(), new { id = head.Id }, new { reason, reversalEntryId = reversal.EntryId }, ct);
            return await periods.BuildViewAsync(company, year, ct);
        }, ct);
    }
}
