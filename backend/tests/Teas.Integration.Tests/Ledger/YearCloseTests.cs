// size-reason: one scenario class per year-close behaviour, sharing the raw-books oracle (YearBooks) and the tamper helpers
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.App.Ledger;
using Teas.App.Ledger.Periods;
using Teas.App.Platform;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>A year-close guard (SP4.8's "CIT record not booked" in miniature) the test can switch off.</summary>
sealed class StubCloseGuard : IYearCloseGuard
{
    public bool Refuse { get; set; } = true;
    public Task<YearCloseRefusal?> RefuseAsync(Guid company, int year, CancellationToken ct) =>
        Task.FromResult<YearCloseRefusal?>(Refuse ? new YearCloseRefusal($"ยังไม่ได้บันทึกภาษีเงินได้นิติบุคคลของปี {year}", $"/tax/cit?tab=pnd50&period={year}") : null);
}

sealed class StubReopenGuard : IYearReopenGuard
{
    public Task<string?> RefuseAsync(Guid company, int year, CancellationToken ct) => Task.FromResult<string?>($"ภ.ง.ด.50 ปีบัญชี {year + 543} ยื่นแล้ว เปิดปีบัญชีไม่ได้");
}

/// <summary>The books of the year-close tests and L-I19 as a checker over the stored rows (so a tamper of one fact is named).</summary>
static class YearBooks
{
    public const string SweepRule = "ปิดบัญชีสิ้นปี: ปิดบัญชีรายได้/ค่าใช้จ่ายเข้าบัญชีกำไรขาดทุน";
    public const string ExpenseRule = "ปิดบัญชีสิ้นปี: ค่าใช้จ่ายรวม";
    public const string RevenueRule = "ปิดบัญชีสิ้นปี: รายได้รวม";
    public const string NetRule = "ปิดบัญชีสิ้นปี: โอนกำไร(ขาดทุน)สุทธิ";
    public const string RetainedRule = "ปิดบัญชีสิ้นปี: โอนกำไร(ขาดทุน)สุทธิเข้ากำไรสะสม";

    /// <summary>The test's own books: every line it posted (committed), by company. The oracle reads THIS, never the production SQL: a P&amp;L account is one whose template code starts with 4 or 5 (3xxx is equity).</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, List<(string Date, string Code, long Dr, long Cr)>> Ledger = new();
    static bool IsPl(string code) => code[0] is '4' or '5';
    public static void Note(Guid company, string date, params (string Code, long Dr, long Cr)[] lines)
    {
        var l = Ledger.GetOrAdd(company, _ => []);
        lock (l) foreach (var x in lines) l.Add((date, x.Code, x.Dr, x.Cr));
    }

    /// <summary>The balance (debit - credit, satang) of every P&amp;L account over the year, from the test's own postings.</summary>
    public static Dictionary<string, long> Expected(Guid company, int year)
    {
        var l = Ledger.GetOrAdd(company, _ => []);
        lock (l) return l.Where(x => x.Date.StartsWith(year + "-", StringComparison.Ordinal) && IsPl(x.Code)).GroupBy(x => x.Code).ToDictionary(g => g.Key, g => g.Sum(x => x.Dr - x.Cr)).Where(kv => kv.Value != 0).ToDictionary(kv => kv.Key, kv => kv.Value);
    }

    public static Task PostOnAsync(AuthHost h, L4.Co c, string date, params IntentLine[] lines) => PostOnAsync(h, c, date, Placement.Strict, lines);

    public static Task PostOnAsync(AuthHost h, L4.Co c, string date, Placement placement, params IntentLine[] lines) => PostOnAsync(h, c, date, placement, null, lines);

    /// <summary>As above; <paramref name="beforeCommit"/> runs after the kernel took its locks and before the commit (a post held in flight).</summary>
    public static async Task PostOnAsync(AuthHost h, L4.Co c, string date, Placement placement, Func<Task>? beforeCommit, IntentLine[] lines)
    {
        var scope = L4.NewScope(h, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, h.Clock, new PostingResolver(ctx), new PeriodGate(ctx, h.Clock, []));
        await kernel.PostAsync(LedgerHost.Intent(date, placement, EntryKind.Original, null, ManualScope.None, lines), CancellationToken.None);
        if (beforeCommit is not null) await beforeCommit();
        await tx.CommitAsync();
        Note(c.Company, date, lines.OfType<AccountLine>().Select(a => (a.AccountCode, a.DebitSatang, a.CreditSatang)).ToArray());
    }

    static Task PairAsync(AuthHost h, L4.Co c, string date, string dr, string cr, long satang) =>
        PostOnAsync(h, c, date, new AccountLine(dr, satang, 0, "test dr"), new AccountLine(cr, 0, satang, "test cr"));

    /// <summary>A company with 2025 rows and the books of that year: revenue 4100 100.00 and 4200 40.00, a contra 4110 Dr 10.00, expenses 5110 30.00, 5100 25.50, other-expense 5170 12.00, finance-cost 5700 8.00 (an account added here: the template has none), income-tax 5600 6.00, and a dividend Dr 3200 20.00. Net 48.50.</summary>
    public static async Task<L4.Co> Books2025Async(AuthHost h)
    {
        var c = await L4.NewAsync(h);
        await L5.SeedYearAsync(h, c, 2025);
        await h.ExecAsync("INSERT INTO teas.accounts (company_id, code, name_th, postable, class, sub_class) VALUES (@c, '5700', 'ดอกเบี้ยจ่าย', true, 'finance-cost', 'expense')", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        await PairAsync(h, c, "2025-03-10", "1110", "4100", 10000);
        await PairAsync(h, c, "2025-04-10", "1110", "4200", 4000);
        await PairAsync(h, c, "2025-05-10", "5110", "1110", 3000);
        await PairAsync(h, c, "2025-06-10", "5100", "1110", 2550);
        await PairAsync(h, c, "2025-07-10", "4110", "1110", 1000);
        await PairAsync(h, c, "2025-08-10", "5170", "1110", 1200);
        await PairAsync(h, c, "2025-08-11", "5700", "1110", 800);
        await PairAsync(h, c, "2025-08-12", "5600", "1110", 600);
        await PairAsync(h, c, "2025-09-10", "3200", "1110", 2000);   // a dividend: moves 3200 in the year, and is not a year-close figure
        return c;
    }

    public static async Task<List<T>> RowsAsync<T>(AuthHost h, Guid company, string sql, Func<NpgsqlDataReader, T> map, params (string, object)[] ps) =>
        await h.Db.AsAppAsync(new ScopeState(company, null, false), async (conn, tx) =>
        {
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("c", company);
            foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
            await using var r = await cmd.ExecuteReaderAsync();
            var list = new List<T>();
            while (await r.ReadAsync()) list.Add(map(r));
            return list;
        }, commit: false);

    /// <summary>The balance of a code over the year as stored (every entry of the year, the year-close ones included or not).</summary>
    public static async Task<decimal> BalanceAsync(AuthHost h, Guid company, string code, int year, bool withYearClose) =>
        (await RowsAsync(h, company, """
            SELECT coalesce(sum(l.debit - l.credit), 0) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
            WHERE l.company_id = @c AND l.account_code = @a AND e.date BETWEEN @f AND @t AND (@all OR e.source_kind <> 'year_close')
            """, r => r.GetDecimal(0), ("a", code), ("f", new DateOnly(year, 1, 1)), ("t", new DateOnly(year, 12, 31)), ("all", withYearClose))).Single();

    /// <summary>The honest closing lines for P&amp;L balances (satang, Dr - Cr), as spec 4.7 states them: the tamper tests start from these and break ONE fact.</summary>
    public static List<(string Code, long Dr, long Cr)> HonestLines(Dictionary<string, long> v)
    {
        var lines = v.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => (kv.Key, kv.Value < 0 ? -kv.Value : 0, kv.Value > 0 ? kv.Value : 0)).ToList();
        long dr = v.Values.Where(x => x < 0).Sum(x => -x), cr = v.Values.Where(x => x > 0).Sum(), net = dr - cr;
        if (cr > 0) lines.Add(("3300", cr, 0));
        if (dr > 0) lines.Add(("3300", 0, dr));
        if (net != 0) { lines.Add(("3300", Math.Max(net, 0), Math.Max(-net, 0))); lines.Add(("3200", Math.Max(-net, 0), Math.Max(net, 0))); }
        return lines;
    }

    /// <summary>A stored entry plus its year_closes row, written raw (the way no route would): the tamper tests' honest start and each single fault.</summary>
    public static Task RawCloseAsync(AuthHost h, Guid company, int year, List<(string Code, long Dr, long Cr)> lines, long netSatang,
        List<(string Code, long Dr, long Cr)>? reversal = null, string? reversalDate = null, string? entryDate = null) =>
        h.Db.AsAppAsync(new ScopeState(company, null, false), async (conn, tx) =>
        {
            async Task Run(string sql, params (string, object)[] ps)
            {
                await using var cmd = new NpgsqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("c", company);
                foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
                await cmd.ExecuteNonQueryAsync();
            }
            async Task Entry(Guid id, Guid source, int seq, string kind, string date, Guid? reverses, List<(string Code, long Dr, long Cr)> ls)
            {
                await Run("INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count, reverses_entry_id) VALUES (@c, @i, 'year_close', @s, @q, @k, @d, now(), 'year_close', @n, @rv)",
                    ("i", id), ("s", source), ("q", seq), ("k", kind), ("d", DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture)), ("n", ls.Count), ("rv", (object?)reverses ?? DBNull.Value));
                var no = 0;
                foreach (var (code, dr, cr) in ls)
                    await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, @n, id, code, name_th, @dr, @cr, 'raw' FROM teas.accounts WHERE company_id = @c AND code = @k",
                        ("i", id), ("n", ++no), ("dr", dr / 100m), ("cr", cr / 100m), ("k", code));
            }
            Guid close = Guid.NewGuid(), rev = Guid.NewGuid(), source = Guid.NewGuid();
            var end = $"{year}-12-31";
            await Entry(close, source, 1, "original", entryDate ?? end, null, lines);
            if (reversal is not null) await Entry(rev, source, 2, "reversal", reversalDate ?? end, close, reversal);
            await Run("INSERT INTO teas.year_closes (company_id, id, year, date, net, entry_id, closed_at, closed_by, reopened_at, reopen_reason, reopened_by, reversal_entry_id) VALUES (@c, @id, @y, @d, @n, @e, now(), '{\"name\":\"t\"}', @ra, @rr, @rb::jsonb, @re)",
                ("id", source), ("y", year), ("d", DateOnly.Parse(end, System.Globalization.CultureInfo.InvariantCulture)), ("n", netSatang / 100m), ("e", close),
                ("ra", reversal is null ? DBNull.Value : h.Clock.GetUtcNow()), ("rr", reversal is null ? DBNull.Value : "tamper"), ("rb", reversal is null ? DBNull.Value : "{\"name\":\"t\"}"), ("re", reversal is null ? DBNull.Value : rev));
            return 0;
        }, commit: true);

    /// <summary>L-I19, read from the stored rows against the test's OWN postings. Empty = the invariant holds for every year close of the year.</summary>
    public static async Task<List<string>> ViolationsAsync(AuthHost h, Guid company, int year)
    {
        var bad = new List<string>();
        var closes = await RowsAsync(h, company, "SELECT id, date, net, entry_id, reopened_at IS NOT NULL, reversal_entry_id FROM teas.year_closes WHERE company_id = @c AND year = @y ORDER BY closed_at",
            r => (Id: r.GetGuid(0), Date: r.GetFieldValue<DateOnly>(1), Net: r.GetDecimal(2), Entry: r.GetGuid(3), Reopened: r.GetBoolean(4), Reversal: r.IsDBNull(5) ? (Guid?)null : r.GetGuid(5)), ("y", year));
        if (closes.Count(x => !x.Reopened) > 1) bad.Add("more than one live year close");
        var expected = Expected(company, year);
        async Task<List<(string Code, decimal Dr, decimal Cr)>> LinesOf(Guid entry) =>
            await RowsAsync(h, company, "SELECT account_code, debit, credit FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e ORDER BY line_no", r => (r.GetString(0), r.GetDecimal(1), r.GetDecimal(2)), ("e", entry));
        foreach (var yc in closes)
        {
            var lines = await LinesOf(yc.Entry);
            var entryDate = (await RowsAsync(h, company, "SELECT date FROM teas.journal_entries WHERE company_id = @c AND id = @e", r => r.GetFieldValue<DateOnly>(0), ("e", yc.Entry))).Single();   // the entry's own date, not the year_closes copy (L5 review N8)
            if (entryDate != new DateOnly(year, 12, 31)) bad.Add($"dated {entryDate}, not Dec 31");
            if (yc.Reopened)
            {
                var mirror = await LinesOf(yc.Reversal!.Value);
                if (!mirror.SequenceEqual(lines.Select(l => (l.Code, l.Cr, l.Dr)))) bad.Add("the reversal is not the exact mirror");
                var rev = await RowsAsync(h, company, "SELECT date, kind FROM teas.journal_entries WHERE company_id = @c AND id = @e", r => (r.GetFieldValue<DateOnly>(0), r.GetString(1)), ("e", yc.Reversal.Value));
                if (rev.Single() != (new DateOnly(year, 12, 31), "reversal")) bad.Add("the reversal is not dated Dec 31");
                continue;
            }
            if (await RowsAsync(h, company, "SELECT count(*) FROM teas.periods WHERE company_id = @c AND month LIKE @m AND status = 'closed'", r => r.GetInt64(0), ("m", year + "-%")) is not [12]) bad.Add("its twelve months are not all closed");
            decimal Net(string code) => lines.Where(l => l.Code == code).Sum(l => l.Dr - l.Cr);
            foreach (var (code, v) in expected)
                if (Net(code) * 100m != -v) bad.Add($"line of {code} is {Net(code)} but the balance of the other entries is {v / 100m}");
            foreach (var l in lines.Where(l => !expected.ContainsKey(l.Code) && l.Code is not ("3200" or "3300"))) bad.Add($"sweeps {l.Code}, which has no balance");
            var net = -expected.Values.Sum() / 100m;
            if (-Net("3200") != net) bad.Add($"the 3200 line is {-Net("3200")} but Σ revenue − Σ expense is {net}");
            if (yc.Net != net) bad.Add($"the stored net {yc.Net} is not Σ revenue − Σ expense {net}");
            foreach (var code in expected.Keys.Append("3300"))
                if (await BalanceAsync(h, company, code, year, withYearClose: true) != 0) bad.Add($"{code} still has a balance after the year close");
        }
        return bad;
    }

    public static (string Code, string Dr, string Cr, string Rule)[] Lines(Res r) =>
        [.. r.Json.GetProperty("yearClose").GetProperty("lines").EnumerateArray().Select(l => (l.GetProperty("accountCode").GetString()!, l.GetProperty("debit").GetString()!, l.GetProperty("credit").GetString()!, l.GetProperty("rule").GetString()!))];
}


// SP4.1 L5 (routes 30-31, L-I19): the year-end close and its reopen. Mock engine/close.ts is the reference. The year-close tests use 2025 and 2024: the fixture clock (2026-10-27) is shared by the class.
public sealed class YearCloseInvariantTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    [Fact]
    public async Task TheYearCloseSweepsEveryRevenueAndExpenseAccountIntoTheNetAndStatesTheNetOnTheEntryNotAsTheChangeOf3200()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var ok = await L5.CloseYear(H, c.Accountant, 2025);
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        Assert.Equal(
        [
            ("4100", "100.00", "0.00", YearBooks.SweepRule), ("4110", "0.00", "10.00", YearBooks.SweepRule), ("4200", "40.00", "0.00", YearBooks.SweepRule),
            ("5100", "0.00", "25.50", YearBooks.SweepRule), ("5110", "0.00", "30.00", YearBooks.SweepRule), ("5170", "0.00", "12.00", YearBooks.SweepRule),
            ("5600", "0.00", "6.00", YearBooks.SweepRule), ("5700", "0.00", "8.00", YearBooks.SweepRule),
            ("3300", "91.50", "0.00", YearBooks.ExpenseRule), ("3300", "0.00", "140.00", YearBooks.RevenueRule), ("3300", "48.50", "0.00", YearBooks.NetRule), ("3200", "0.00", "48.50", YearBooks.RetainedRule),
        ], YearBooks.Lines(ok));
        var yc = ok.Json.GetProperty("yearClose");
        Assert.Equal(("2025", "48.50", 2025, "2025-12-31"), (yc.GetProperty("date").GetString()![..4], yc.GetProperty("net").GetString(), yc.GetProperty("year").GetInt32(), yc.GetProperty("date").GetString()));
        Assert.False(string.IsNullOrEmpty(yc.GetProperty("closedBy").GetString()));
        Assert.True(ok.Json.GetProperty("months").EnumerateArray().All(m => m.GetProperty("inClosedYear").GetBoolean()));
        var next = ok.Json.GetProperty("next");
        Assert.True(next.GetProperty("reopenYear").GetBoolean() && !next.GetProperty("closeYear").GetBoolean() && !next.TryGetProperty("reopen", out _));
        // the entry: dated Dec 31, placement year_close, source year_close, 12 lines; one row of year_closes, live, with the same net
        var entry = (await YearBooks.RowsAsync(H, c.Company, "SELECT date, placement, source_kind, line_count FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'",
            r => (r.GetFieldValue<DateOnly>(0), r.GetString(1), r.GetString(2), r.GetInt32(3)))).Single();
        Assert.Equal((new DateOnly(2025, 12, 31), "year_close", "year_close", 12), entry);
        Assert.Equal(48.50m, (await YearBooks.RowsAsync(H, c.Company, "SELECT net FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", r => r.GetDecimal(0))).Single());
        // L-I19: the 3200 LINE says 48.50; the dividend moved 3200 too, so its change over the year is not the net
        Assert.Equal(-28.50m, await YearBooks.BalanceAsync(H, c.Company, "3200", 2025, withYearClose: true));
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
        foreach (var code in new[] { "4100", "4110", "4200", "5100", "5110", "5170", "5600", "5700", "3300" }) Assert.Equal(0m, await YearBooks.BalanceAsync(H, c.Company, code, 2025, withYearClose: true));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "period.year_close"));
        Assert.Equal("2025", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'period.year_close'", P8.P("c", c.Company)));
        Assert.Contains("\"net\": \"48.50\"", await P8.AuditJson(H, c.Company, "period.year_close", "after"));
        // closed again → 409; a month of the closed year cannot reopen (the exit is to reopen the year)
        L4.Is(HttpStatusCode.Conflict, "period.year_already_closed", await L5.CloseYear(H, c.Accountant, 2025));
        var month = await L5.Reopen(H, c.Accountant, "2025-12", "แก้ไข");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_closed", month);
        Assert.Equal("งวดบัญชี ธ.ค. 2568 อยู่ในปีบัญชี 2568 ที่ปิดแล้ว ทางออก: เปิดปีบัญชีอีกครั้งก่อน", L4.Detail(month));
        // and nothing can be posted into the closed year
        var posted = await Assert.ThrowsAsync<TeasException>(() => YearBooks.PostOnAsync(H, c, "2025-12-20", new AccountLine("1110", 100, 0, "x"), new AccountLine("4100", 0, 100, "y")));
        Assert.Equal("period.year_closed", posted.Code);
    }

    [Fact]
    public async Task ALossYearFlipsTheTransferSidesAndTheNetIsNegative()
    {
        var c = await L4.NewAsync(H);
        await L5.SeedYearAsync(H, c, 2025);
        await YearBooks.PostOnAsync(H, c, "2025-05-10", new AccountLine("5110", 3000, 0, "x"), new AccountLine("1110", 0, 3000, "y"));
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var ok = await L5.CloseYear(H, c.Accountant, 2025);
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        Assert.Equal(
        [
            ("5110", "0.00", "30.00", YearBooks.SweepRule), ("3300", "30.00", "0.00", YearBooks.ExpenseRule), ("3300", "0.00", "30.00", YearBooks.NetRule), ("3200", "30.00", "0.00", YearBooks.RetainedRule),
        ], YearBooks.Lines(ok));
        Assert.Equal("-30.00", ok.Json.GetProperty("yearClose").GetProperty("net").GetString());
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
    }

    [Fact]
    public async Task AYearWithNothingToSweepClosesWithAnEmptyEntryAndReopensWithAnEmptyReversal()
    {
        var c = await L4.NewAsync(H);
        await L5.SeedYearAsync(H, c, 2025);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var ok = await L5.CloseYear(H, c.Accountant, 2025);
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        Assert.Empty(YearBooks.Lines(ok));
        Assert.Equal("0.00", ok.Json.GetProperty("yearClose").GetProperty("net").GetString());
        Assert.Equal((0, "year_close"), (await YearBooks.RowsAsync(H, c.Company, "SELECT line_count, placement FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", r => (r.GetInt32(0), r.GetString(1)))).Single());
        var re = await L5.ReopenYear(H, c.Accountant, 2025, "ทดสอบ");
        Assert.True(re.Status == HttpStatusCode.OK, re.Raw);
        Assert.Equal(2, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", P8.P("c", c.Company)));
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
    }

    [Fact]
    public async Task TheFourChecksAreAskedInTheMocksOrderEachWithItsTextAndNothingIsWritten()
    {
        var c = await L4.NewAsync(H);
        await L5.SeedYearAsync(H, c, 2025);
        L4.Is(HttpStatusCode.NotFound, "period.not_found", await L5.CloseYear(H, c.Accountant, 2030));   // no twelve rows
        L4.Is(HttpStatusCode.NotFound, "period.not_found", await L4.Send(H, HttpMethod.Post, "/periods/year/abc/close", new { }, c.Accountant));
        await L5.CloseMonthsAsync(H, c.Accountant, 2025, 11);
        var open = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_months_open", open);
        Assert.Equal("ปิดปีบัญชี 2568 ไม่ได้ ต้องปิดครบ 12 งวดก่อน (ยังเปิดอยู่: ธ.ค. 2568)", L4.Detail(open));
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2025-12")).Status);
        // the year of the clock: all twelve months closed, but Dec 31 is still ahead of 2026-10-27
        await L5.CloseMonthsAsync(H, c.Accountant, 2026);
        var early = await L5.CloseYear(H, c.Accountant, 2026);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_not_ended", early);
        Assert.Equal("ปีบัญชี 2569 ยังไม่สิ้นสุด (ปิดบัญชีสิ้นปีได้เมื่อพ้น 2026-12-31)", L4.Detail(early));
        // 2026 would also be out of order (2025 is not closed): the order of the checks decides which is said
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c", P8.P("c", c.Company)));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", P8.P("c", c.Company)));
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "period.year_close"));
        L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L5.CloseYear(H, c.Admin, 2025));
    }

    [Fact]
    public async Task YearsCloseOldestFirstAndReopenNewestFirst()
    {
        var c = await L4.NewAsync(H);
        await L5.SeedYearAsync(H, c, 2024);
        await L5.SeedYearAsync(H, c, 2025);
        await L5.CloseMonthsAsync(H, c.Accountant, 2024);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var order = await L5.CloseYear(H, c.Accountant, 2025);   // 2024 (an earlier year with rows) has no live close
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_order", order);
        Assert.Equal("ปิดปีบัญชี 2568 ไม่ได้ ปีบัญชี 2567 ยังไม่ได้ปิดบัญชีสิ้นปี ทางออก: ปิดปีบัญชี 2567 ก่อน", L4.Detail(order));
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, c.Accountant, 2024)).Status);
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, c.Accountant, 2025)).Status);
        var back = await L5.ReopenYear(H, c.Accountant, 2024, "ย้อน");   // 2025 is closed: it goes first
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_order", back);
        Assert.Equal("เปิดปีบัญชี 2567 ไม่ได้ ปีบัญชี 2568 ยังปิดอยู่ ทางออก: เปิดปีบัญชี 2568 ก่อน", L4.Detail(back));
        Assert.Equal(HttpStatusCode.OK, (await L5.ReopenYear(H, c.Accountant, 2025, "ย้อน")).Status);
        Assert.Equal(HttpStatusCode.OK, (await L5.ReopenYear(H, c.Accountant, 2024, "ย้อน")).Status);
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2024));
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
    }

    [Fact]
    public async Task AReopenReversesTheEntryOnDec31RestoresEveryBalanceAndAReCloseMakesANewRow()
    {
        var c = await YearBooks.Books2025Async(H);
        var codes = new[] { "4100", "4110", "4200", "5100", "5110", "5170", "5600", "5700", "3200", "3300" };
        var before = new Dictionary<string, decimal>();
        foreach (var code in codes) before[code] = await YearBooks.BalanceAsync(H, c.Company, code, 2025, withYearClose: true);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var closed = await L5.CloseYear(H, c.Accountant, 2025);
        Assert.Equal(HttpStatusCode.OK, closed.Status);
        // the refusals, in the mock's order: not_closed (other year) → reason → (year_order is the other test)
        L4.Is(HttpStatusCode.Conflict, "period.year_not_closed", await L5.ReopenYear(H, c.Accountant, 2026, ""));
        var none = await L5.ReopenYear(H, c.Accountant, 2025, " ");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", none);
        Assert.Equal("ต้องระบุเหตุผลที่เปิดปีบัญชี", L4.Detail(none));
        var re = await L5.ReopenYear(H, c.Accountant, 2025, "  ตรวจพบรายการตกหล่น ");
        Assert.True(re.Status == HttpStatusCode.OK, re.Raw);
        Assert.False(re.Json.TryGetProperty("yearClose", out _));
        Assert.Equal("ตรวจพบรายการตกหล่น", re.Json.GetProperty("yearReopened")[0].GetProperty("reason").GetString());
        Assert.False(string.IsNullOrEmpty(re.Json.GetProperty("yearReopened")[0].GetProperty("by").GetString()));
        Assert.True(re.Json.GetProperty("next").GetProperty("closeYear").GetBoolean());
        Assert.Equal("2025-12", re.Json.GetProperty("next").GetProperty("reopen").GetString());   // the months stay closed; the latest may reopen again
        foreach (var code in codes) Assert.Equal(before[code], await YearBooks.BalanceAsync(H, c.Company, code, 2025, withYearClose: true));   // every P&L balance is back, on the books WITH the year-close entries
        var rev = (await YearBooks.RowsAsync(H, c.Company, "SELECT e.date, e.kind, e.placement, e.source_kind FROM teas.year_closes y JOIN teas.journal_entries e ON e.company_id = y.company_id AND e.id = y.reversal_entry_id WHERE y.company_id = @c",
            r => (r.GetFieldValue<DateOnly>(0), r.GetString(1), r.GetString(2), r.GetString(3)))).Single();
        Assert.Equal((new DateOnly(2025, 12, 31), "reversal", "year_close", "year_close"), rev);
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "period.year_reopen"));
        Assert.Contains("ตรวจพบรายการตกหล่น", await P8.AuditJson(H, c.Company, "period.year_reopen", "after"));
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
        L4.Is(HttpStatusCode.Conflict, "period.year_not_closed", await L5.ReopenYear(H, c.Accountant, 2025, "อีก"));
        // a re-close is a NEW row; the old one stays reversed; the sweep ignores both year-close entries
        var again = await L5.CloseYear(H, c.Accountant, 2025);
        Assert.True(again.Status == HttpStatusCode.OK, again.Raw);
        Assert.Equal("48.50", again.Json.GetProperty("yearClose").GetProperty("net").GetString());
        Assert.Equal(12, YearBooks.Lines(again).Length);
        Assert.Equal((2L, 1L), (await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c", P8.P("c", c.Company)),
            await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", P8.P("c", c.Company))));
        Assert.Equal(1, again.Json.GetProperty("yearReopened").GetArrayLength());
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
    }

    [Fact]
    public async Task AYearCloseGuardRefusesWithItsTextAndHrefAndNothingIsWrittenAndAReopenGuardAnswersFilingLocked()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var close = new StubCloseGuard();
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => { s.AddSingleton<IYearCloseGuard>(close); s.AddSingleton<IYearReopenGuard>(new StubReopenGuard()); }));
        var client = f.CreateClient();
        var refused = await L4.Via(client, HttpMethod.Post, "/periods/year/2025/close", new { }, c.Accountant);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", refused);
        Assert.Contains("ยังไม่ได้บันทึกภาษีเงินได้นิติบุคคลของปี 2025", L4.Detail(refused));
        Assert.Contains("/tax/cit?tab=pnd50&period=2025", L4.Detail(refused));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c", P8.P("c", c.Company)));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", P8.P("c", c.Company)));
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "period.year_close"));
        close.Refuse = false;   // the exit is taken
        Assert.Equal(HttpStatusCode.OK, (await L4.Via(client, HttpMethod.Post, "/periods/year/2025/close", new { }, c.Accountant)).Status);
        var locked = await L4.Via(client, HttpMethod.Post, "/periods/year/2025/reopen", new { reason = "x" }, c.Accountant);
        L4.Is(HttpStatusCode.Conflict, "filing.locked", locked);
        Assert.Equal("ภ.ง.ด.50 ปีบัญชี 2568 ยื่นแล้ว เปิดปีบัญชีไม่ได้", L4.Detail(locked));
        Assert.Equal(1, await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", P8.P("c", c.Company)));
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "period.year_reopen"));
        // the guard comes before the reason (the mock's order): no reason with a locked year says filing.locked
        L4.Is(HttpStatusCode.Conflict, "filing.locked", await L4.Via(client, HttpMethod.Post, "/periods/year/2025/reopen", new { reason = "" }, c.Accountant));
    }

    static Task RawEntryAsync(AuthHost h, Guid company, string date, string dr, string cr) =>
        h.Db.AsAppAsync(new ScopeState(company, null, false), async (conn, tx) =>
        {
            var id = Guid.NewGuid();
            async Task Run(string sql, params (string, object)[] ps)
            {
                await using var cmd = new NpgsqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("c", company);
                foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
                await cmd.ExecuteNonQueryAsync();
            }
            await Run("INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count) VALUES (@c, @i, 'test', @i, 1, 'original', @d, now(), 'at_date', 2)",
                ("i", id), ("d", DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture)));
            foreach (var (no, code, d, k) in new[] { (1, dr, 5m, 0m), (2, cr, 0m, 5m) })
                await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, @n, id, code, name_th, @dr, @cr, 'raw' FROM teas.accounts WHERE company_id = @c AND code = @k",
                    ("i", id), ("n", no), ("dr", d), ("cr", k), ("k", code));
            return 0;
        }, commit: true);

    [Fact]
    public async Task EachSingleFaultOfAYearCloseIsNamedByTheInvariantChecker()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, c.Accountant, 2025)).Status);
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));
        // fault 1: a revenue entry lands in the closed year behind the app's back (a raw INSERT): the sweep no longer matches the books
        await RawEntryAsync(H, c.Company, "2025-11-05", "1110", "4100");
        YearBooks.Note(c.Company, "2025-11-05", ("1110", 500, 0), ("4100", 0, 500));
        var v1 = await YearBooks.ViolationsAsync(H, c.Company, 2025);
        Assert.Contains(v1, v => v.Contains("line of 4100"));
        Assert.Contains(v1, v => v.Contains("4100 still has a balance"));
        // fault 2: a month of the closed year is opened behind the app's back
        var d = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, d.Accountant, 2025);
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, d.Accountant, 2025)).Status);
        await H.ExecAsync("UPDATE teas.periods SET status = 'open', closed_at = NULL, closed_by = NULL WHERE company_id = @c AND month = '2025-06'", new ScopeState(d.Company, null, false), P8.P("c", d.Company));
        Assert.Equal(["its twelve months are not all closed"], await YearBooks.ViolationsAsync(H, d.Company, 2025));
    }

    // ---------------------------------------------------------------- L5 review round 1: B2, S1, S3, N1, ruling 9

    sealed class Raw
    {
        public List<(string Code, long Dr, long Cr)> Lines = [];
        public long Net;
        public List<(string Code, long Dr, long Cr)>? Rev;
        public string? RevDate;
        public string? EntryDate;
    }

    /// <summary>Books2025, its months closed, then a year close written RAW from the honest lines with ONE fact broken by <paramref name="fault"/>; what the checker says.</summary>
    async Task<List<string>> TamperAsync(bool reopened, Action<Raw>? fault)
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var v = YearBooks.Expected(c.Company, 2025);
        var raw = new Raw { Lines = YearBooks.HonestLines(v), Net = -v.Values.Sum() };
        if (reopened) raw.Rev = raw.Lines.Select(l => (l.Code, l.Cr, l.Dr)).ToList();
        fault?.Invoke(raw);
        await YearBooks.RawCloseAsync(H, c.Company, 2025, raw.Lines, raw.Net, raw.Rev, raw.RevDate, raw.EntryDate);
        return await YearBooks.ViolationsAsync(H, c.Company, 2025);
    }

    [Fact]
    public async Task TheCheckerAcceptsAnHonestRawCloseLiveAndReopenedSoEachTamperBelowIsOneFact()
    {
        Assert.Empty(await TamperAsync(false, null));
        Assert.Empty(await TamperAsync(true, null));
    }

    [Fact]
    public async Task AStoredNetThatIsNotTheSumIsNamed() =>
        Assert.Contains(await TamperAsync(false, r => r.Net += 100), v => v.Contains("the stored net"));

    [Fact]
    public async Task AWrong3200LineIsNamed() =>
        Assert.Contains(await TamperAsync(false, r =>
        {
            var i = r.Lines.Count - 1;   // the 3200 line, and the 3300 net line before it: both moved by 1.00 so the entry still balances
            r.Lines[i] = (r.Lines[i].Code, r.Lines[i].Dr, r.Lines[i].Cr + 100);
            r.Lines[i - 1] = (r.Lines[i - 1].Code, r.Lines[i - 1].Dr + 100, r.Lines[i - 1].Cr);
        }), v => v.Contains("the 3200 line is"));

    [Fact]
    public async Task AnExtraSweptAccountWithNoBalanceIsNamed() =>
        Assert.Contains(await TamperAsync(false, r => { r.Lines.Insert(0, ("5120", 100, 0)); r.Lines.Insert(1, ("5130", 0, 100)); }), v => v.Contains("sweeps 5120"));

    [Fact]
    public async Task AReversalThatIsNotTheMirrorIsNamed() =>
        Assert.Contains(await TamperAsync(true, r =>
        {
            var d = r.Rev!.FindIndex(l => l.Dr > 0); var k = r.Rev.FindIndex(l => l.Cr > 0);
            r.Rev[d] = (r.Rev[d].Code, r.Rev[d].Dr + 100, 0); r.Rev[k] = (r.Rev[k].Code, 0, r.Rev[k].Cr + 100);
        }), v => v.Contains("not the exact mirror"));

    [Fact]
    public async Task AnEntryNotDatedDec31IsNamedEvenWhenTheYearCloseRowSaysDec31() =>   // L5 review N8: the live close is read from the entry's own date
        Assert.Contains(await TamperAsync(false, r => r.EntryDate = "2025-12-30"), v => v.Contains("not Dec 31"));

    [Fact]
    public async Task AReversalNotDatedDec31IsNamed() =>
        Assert.Contains(await TamperAsync(true, r => r.RevDate = "2025-12-30"), v => v.Contains("not dated Dec 31"));

    async Task NothingWrittenAsync(L4.Co c)
    {
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.year_closes WHERE company_id = @c", P8.P("c", c.Company)));
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", P8.P("c", c.Company)));
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "period.year_close"));
    }

    [Fact]
    public async Task ADeactivatedCurrentYearAccountBlocksTheCloseNamingItAndNothingIsWritten()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        await H.ExecAsync("UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '3300'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var r = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        Assert.Contains("3300", L4.Detail(r));
        Assert.Contains("เปิดใช้งานบัญชี 3300 ก่อน", L4.Detail(r));
        await NothingWrittenAsync(c);
    }

    [Fact]
    public async Task AMissingRetainedEarningsAccountBlocksTheCloseNamingTheSubClassAndNothingIsWritten()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        await H.ExecAsync("UPDATE teas.accounts SET sub_class = 'capital' WHERE company_id = @c AND code = '3200'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var r = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        Assert.Contains("retained", L4.Detail(r));
        await NothingWrittenAsync(c);
    }

    [Fact]
    public async Task ASweptAccountDeactivatedWithAnAllTimeZeroBalanceButABalanceInTheYearBlocksTheClose()
    {
        var c = await L4.NewAsync(H);
        await L5.SeedYearAsync(H, c, 2025);
        await L5.RawEntryAsync(H, c.Company, "2024-12-10", "5170", "1110", 2000);   // raw: no post can predate the first period row any more
        await YearBooks.PostOnAsync(H, c, "2025-03-10", new AccountLine("1110", 2000, 0, "x"), new AccountLine("5170", 0, 2000, "y"));   // 5170: zero over all time, Cr 20.00 in 2025
        await H.ExecAsync("UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '5170'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        var r = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        Assert.Contains("เปิดใช้งานบัญชี 5170 ก่อน", L4.Detail(r));
        await NothingWrittenAsync(c);
    }

    [Fact]
    public async Task ReopeningAYearWithABadOrUnknownYearIsYearNotClosed409()
    {
        var c = await L4.NewAsync(H);
        L4.Is(HttpStatusCode.Conflict, "period.year_not_closed", await L4.Send(H, HttpMethod.Post, "/periods/year/abc/reopen", new { reason = "x" }, c.Accountant));
        L4.Is(HttpStatusCode.Conflict, "period.year_not_closed", await L5.ReopenYear(H, c.Accountant, 1999, "x"));
    }

    [Fact]
    public async Task YearReopenNamesTheLatestClosedLaterYearNotTheEarliest()
    {
        var c = await L4.NewAsync(H);
        foreach (var y in new[] { 2023, 2024, 2025 }) { await L5.SeedYearAsync(H, c, y); await L5.CloseMonthsAsync(H, c.Accountant, y); }
        foreach (var y in new[] { 2023, 2024, 2025 }) Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, c.Accountant, y)).Status);
        var r = await L5.ReopenYear(H, c.Accountant, 2023, "x");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_order", r);
        Assert.Equal("เปิดปีบัญชี 2566 ไม่ได้ ปีบัญชี 2568 ยังปิดอยู่ ทางออก: เปิดปีบัญชี 2568 ก่อน", L4.Detail(r));   // 2025 (the one that can reopen), not 2024
    }

    // ---- races through the real routes

    async Task<L4.Co> TwoClosedYearsAsync()
    {
        var c = await L4.NewAsync(H);
        foreach (var y in new[] { 2024, 2025 }) { await L5.SeedYearAsync(H, c, y); await L5.CloseMonthsAsync(H, c.Accountant, y); }
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, c.Accountant, 2024)).Status);
        return c;
    }

    [Fact]
    public async Task YearCloseOfTheNextYearRacingTheReopenOfThePreviousOneAnswersExactlyOneOk()
    {
        for (var i = 0; i < 12; i++)
        {
            var c = await TwoClosedYearsAsync();
            var gate = new TaskCompletionSource();
            var close = Task.Run(async () => { await gate.Task; return await L5.CloseYear(H, c.Accountant, 2025); });
            var reopen = Task.Run(async () => { await gate.Task; return await L5.ReopenYear(H, c.Accountant, 2024, "ย้อน"); });
            gate.SetResult();
            var statuses = (await Task.WhenAll(close, reopen)).Select(r => r.Status).ToList();
            Assert.True(statuses.Count(s => s == HttpStatusCode.OK) == 1, $"run {i}: {string.Join(",", statuses)}");
            Assert.True(statuses.All(s => (int)s < 500), $"run {i}: {string.Join(",", statuses)}");
        }
    }

    [Fact]
    public async Task YearCloseRacingAnAtDatePostIntoTheYearSweepsTheEntryOrRefusesItYearClosed()
    {
        for (var i = 0; i < 8; i++)
        {
            var c = await YearBooks.Books2025Async(H);
            await L5.CloseMonthsAsync(H, c.Accountant, 2025);
            var gate = new TaskCompletionSource();
            var post = Task.Run(async () =>
            {
                await gate.Task;
                try { await YearBooks.PostOnAsync(H, c, "2025-12-20", Placement.AtDate, new AccountLine("1110", 700, 0, "x"), new AccountLine("4100", 0, 700, "y")); return null; }
                catch (TeasException e) { return e.Code; }
            });
            var close = Task.Run(async () => { await gate.Task; return await L5.CloseYear(H, c.Accountant, 2025); });
            gate.SetResult();
            var (refused, closed) = (await post, await close);
            Assert.Equal(HttpStatusCode.OK, closed.Status);
            Assert.True(refused is null or "period.year_closed", $"run {i}: {refused}");
            Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));   // a swept post is in the books the oracle reads; a refused one never was
        }
    }

    [Fact]
    public async Task YearCloseAPosterHoldingAnAccountAndAnAccountWriterQueuedBehindItNeverAnswer500()
    {
        for (var i = 0; i < 8; i++)
        {
            var c = await YearBooks.Books2025Async(H);
            await L5.CloseMonthsAsync(H, c.Accountant, 2025);
            var acc = (await YearBooks.RowsAsync(H, c.Company, "SELECT id, version FROM teas.accounts WHERE company_id = @c AND code = '5110'", r => (r.GetGuid(0), r.GetInt32(1)))).Single();
            var gate = new TaskCompletionSource();
            var post = Task.Run(async () =>
            {
                await gate.Task;
                try { await YearBooks.PostOnAsync(H, c, "2025-12-21", Placement.AtDate, new AccountLine("5110", 300, 0, "x"), new AccountLine("1110", 0, 300, "y")); return null; }
                catch (TeasException e) { return e.Code; }
            });
            var writer = Task.Run(async () => { await gate.Task; return await L4.Send(H, HttpMethod.Post, $"/records/account/{acc.Item1}/active", new { active = false, version = acc.Item2 }, c.Accountant); });
            var close = Task.Run(async () => { await gate.Task; return await L5.CloseYear(H, c.Accountant, 2025); });
            gate.SetResult();
            var (p, w, k) = (await post, await writer, await close);
            Assert.True((int)k.Status < 500 && (int)w.Status < 500, $"run {i}: close {k.Status} {k.Raw} / writer {w.Status} {w.Raw}");
            Assert.True(p is null or "period.year_closed" or "ledger.account_invalid" or "record.version_conflict", $"run {i}: {p}");
            Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));   // L5 review S6: a swept post is in the oracle's books, a refused one never was
        }
    }

    [Fact]
    public async Task YearCloseWaitsForAnAtDatePostHeldInFlightIntoTheYearAndSweepsItOnceItCommits()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        Task<Res>? close = null;
        await YearBooks.PostOnAsync(H, c, "2025-12-20", Placement.AtDate, async () =>
        {
            close = L5.CloseYear(H, c.Accountant, 2025);
            await Task.Delay(800);
            Assert.False(close.IsCompleted, "the year close must wait for the poster holding the year's shared lock");
        }, [new AccountLine("1110", 700, 0, "x"), new AccountLine("4100", 0, 700, "y")]);
        var r = await close!;
        Assert.True(r.Status == HttpStatusCode.OK, r.Raw);
        Assert.Empty(await YearBooks.ViolationsAsync(H, c.Company, 2025));   // the post committed first, so the entry is in the books the close swept
    }

    [Fact]
    public async Task ASweptAccountMadeAHeaderBlocksTheCloseNamingItAndNothingIsWritten()   // L5 review N7: not postable is refused like not active, never left to the kernel's ledger.account_invalid
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        await H.ExecAsync("UPDATE teas.accounts SET postable = false WHERE company_id = @c AND code = '4100'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var r = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        Assert.Contains("4100", L4.Detail(r));
        await NothingWrittenAsync(c);
    }

    [Fact]
    public async Task A3300MadeAHeaderBeforeTheFirstEverCloseBlocksItAndNothingIsWritten()
    {
        var c = await YearBooks.Books2025Async(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2025);
        await H.ExecAsync("UPDATE teas.accounts SET postable = false WHERE company_id = @c AND code = '3300'", new ScopeState(c.Company, null, false), P8.P("c", c.Company));
        var r = await L5.CloseYear(H, c.Accountant, 2025);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        await NothingWrittenAsync(c);
    }
}
