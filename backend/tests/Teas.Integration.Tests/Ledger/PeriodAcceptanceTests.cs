// size-reason: blind acceptance suite for SP4.1 L5 (spec 4.5-4.7, 5.3 rows 26-31, L-I19, L-I27, section 7 period rows): one class, one fixture, shared SQL / HTTP helpers
using System.Globalization;
using System.Net;
using System.Text.Json;
using Npgsql;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Teas.App.Ledger;
using Teas.App.Ledger.Periods;
using Teas.App.Platform;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>One real API host whose clock is 2028-01-05 (Thailand), so the calendar years 2026 and 2027 have ended and 2028 has not.</summary>
public sealed class PeriodFixture : IAsyncLifetime
{
    public AuthHost Host { get; private set; } = null!;
    public async Task InitializeAsync()
    {
        Host = await AuthHost.StartAsync();
        Host.Clock.SetUtcNow(DateTimeOffset.Parse("2028-01-05T03:00:00Z"));
    }
    public async Task DisposeAsync() => await Host.DisposeAsync();
}

/// <summary>
/// Written from spec SP4.1 only (4.5 / 4.6 / 4.7, 5.3 routes 26-31, 6 L-I19 + L-I27, 7 period rows, 13 Task L5), never from the implementation.
/// Every test goes through the real routes (state changes) and reads the ledger back with SQL (the invariants are stated on the stored entry).
/// </summary>
public sealed class PeriodAcceptanceTests(PeriodFixture fx) : IClassFixture<PeriodFixture>
{
    AuthHost H => fx.Host;
    static readonly object NoAck = new { acknowledge = Array.Empty<object>() };

    // ------------------------------------------------------------------ plumbing

    Task<L4.Co> NewCo() => L4.NewAsync(H);
    Task<Res> View(L4.Co c, int? year = null) => L4.Send(H, HttpMethod.Get, "/periods" + (year is null ? "" : $"?year={year}"), null, c.Accountant);
    Task<Res> Checklist(L4.Co c, string month) => L4.Send(H, HttpMethod.Get, $"/periods/checklist?month={month}", null, c.Accountant);
    Task<Res> Close(L4.Co c, string month, object? ack = null) => L4.Send(H, HttpMethod.Post, $"/periods/{month}/close", ack ?? NoAck, c.Accountant);
    Task<Res> Reopen(L4.Co c, string month, string? reason) => L4.Send(H, HttpMethod.Post, $"/periods/{month}/reopen", new { reason }, c.Accountant);
    Task<Res> CloseYear(L4.Co c, int year) => L4.Send(H, HttpMethod.Post, $"/periods/year/{year}/close", new { }, c.Accountant);
    Task<Res> ReopenYear(L4.Co c, int year, string? reason) => L4.Send(H, HttpMethod.Post, $"/periods/year/{year}/reopen", new { reason }, c.Accountant);
    static void Is(HttpStatusCode s, string? code, Res r) => L4.Is(s, code, r);
    static string Txt(Res r) => (r.Str("title") ?? "") + " | " + (r.Str("detail") ?? "") + " | " + r.Raw;
    static NpgsqlParameter P(string n, object v) => new(n, v);
    static decimal Dec(JsonElement e) => e.ValueKind == JsonValueKind.String ? decimal.Parse(e.GetString()!, CultureInfo.InvariantCulture) : e.GetDecimal();

    async Task<List<object[]>> Q(string sql, params NpgsqlParameter[] ps) => await H.Db.AsAppAsync(new ScopeState(null, null, true), async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        cmd.Parameters.AddRange(ps);
        await using var r = await cmd.ExecuteReaderAsync();
        var rows = new List<object[]>();
        while (await r.ReadAsync()) { var row = new object[r.FieldCount]; r.GetValues(row); rows.Add(row); }
        return rows;
    });

    async Task<long> Count(string sql, params NpgsqlParameter[] ps) => Convert.ToInt64((await Q(sql, ps))[0][0]);

    /// <summary>Makes the twelve rows of each year exist (route 26 creates them) and returns nothing; used to set up a multi-year company.</summary>
    async Task Ensure(L4.Co c, params int[] years) { foreach (var y in years) { var r = await View(c, y); Is(HttpStatusCode.OK, null, r); Assert.True(12 == r.Json.GetProperty("months").GetArrayLength(), $"GET /periods?year={y}: {r.Raw}"); } }

    async Task CloseThrough(L4.Co c, string last)
    {
        var open = (await Q("SELECT month FROM teas.periods WHERE company_id = @c AND status = 'open' AND month <= @l ORDER BY month", P("c", c.Company), P("l", last))).Select(r => ((string)r[0]).Trim()).ToList();
        foreach (var m in open) Is(HttpStatusCode.OK, null, await Close(c, m));
    }

    async Task<List<(string Month, string Status)>> Rows(L4.Co c) =>
        (await Q("SELECT month, status FROM teas.periods WHERE company_id = @c ORDER BY month", P("c", c.Company))).Select(r => (((string)r[0]).Trim(), (string)r[1])).ToList();

    /// <summary>L-I27 stated on the stored rows: the closed months are a prefix of the company's period rows.</summary>
    async Task AssertPrefix(L4.Co c)
    {
        var rows = await Rows(c);
        var firstOpen = rows.FindIndex(r => r.Status == "open");
        if (firstOpen >= 0) Assert.True(rows.Skip(firstOpen).All(r => r.Status == "open"), "closed month after an open one: " + string.Join(",", rows.Select(r => r.Month + ":" + r.Status)));
    }

    async Task<bool> Locked(L4.Co c) => (await L4.Send(H, HttpMethod.Get, $"/settings/companies/{c.Company}", null, c.Admin)).Json.GetProperty("fiscalYearLocked").GetBoolean();

    /// <summary>A strict entry through the real kernel (own scope, own transaction, committed), exactly as a document or JV command posts it.</summary>
    async Task Post(L4.Co c, string date, string dr, string cr, long satang, ManualScope manual = ManualScope.None)
    {
        var scope = L4.NewScope(H, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new LedgerKernel(ctx, scope, H.Clock, new PostingResolver(ctx), new PeriodGate(ctx, H.Clock, []));
        await kernel.PostAsync(LedgerHost.Intent(date, Placement.Strict, EntryKind.Original, null, manual, new AccountLine(dr, satang, 0, "acc dr"), new AccountLine(cr, 0, satang, "acc cr")), CancellationToken.None);
        await tx.CommitAsync();
    }

    /// <summary>Balance (debit - credit) of every revenue / expense account (codes 4xxx / 5xxx) of the calendar year; zero balances omitted.</summary>
    async Task<SortedDictionary<string, decimal>> Pl(Guid co, int y, bool includeYearClose)
    {
        var rows = await Q($"""
            SELECT l.account_code, sum(l.debit - l.credit) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
            WHERE e.company_id = @c AND e.date >= make_date(@y, 1, 1) AND e.date <= make_date(@y, 12, 31) AND l.account_code ~ '^[45]' {(includeYearClose ? "" : "AND e.source_kind <> 'year_close'")}
            GROUP BY 1 HAVING sum(l.debit - l.credit) <> 0
            """, P("c", co), P("y", y));
        return new(rows.ToDictionary(r => (string)r[0], r => (decimal)r[1]));
    }

    async Task<decimal> YearBalance(Guid co, int y, string code) =>
        (decimal)(await Q("""
            SELECT coalesce(sum(l.debit - l.credit), 0) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
            WHERE e.company_id = @c AND l.account_code = @a AND e.date >= make_date(@y, 1, 1) AND e.date <= make_date(@y, 12, 31)
            """, P("c", co), P("y", y), P("a", code)))[0][0];

    /// <summary>Per account: (debit sum, credit sum) of an entry's stored lines.</summary>
    async Task<SortedDictionary<string, (decimal Dr, decimal Cr)>> EntryLines(Guid co, Guid entry) =>
        new((await Q("SELECT account_code, sum(debit), sum(credit) FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e GROUP BY 1", P("c", co), P("e", entry)))
            .ToDictionary(r => (string)r[0], r => ((decimal)r[1], (decimal)r[2])));

    sealed record YearRow(Guid Id, Guid EntryId, decimal Net, bool Reopened, Guid? ReversalEntryId);
    async Task<List<YearRow>> YearRows(Guid co, int y) =>
        (await Q("SELECT id, entry_id, net, reopened_at IS NOT NULL, reversal_entry_id FROM teas.year_closes WHERE company_id = @c AND year = @y ORDER BY closed_at, id", P("c", co), P("y", y)))
            .Select(r => new YearRow((Guid)r[0], (Guid)r[1], (decimal)r[2], (bool)r[3], r[4] is Guid g ? g : null)).ToList();

    /// <summary>L-I19 stated on the stored closing entry itself, against the year's balances taken from the OTHER entries before the close.</summary>
    async Task AssertClosingEntry(L4.Co c, int y, SortedDictionary<string, decimal> baseBalances, Res closeResponse)
    {
        var rows = await YearRows(c.Company, y);
        var live = Assert.Single(rows, r => !r.Reopened);
        var e = (await Q("SELECT date::text, source_kind, placement, kind, line_count FROM teas.journal_entries WHERE company_id = @c AND id = @e", P("c", c.Company), P("e", live.EntryId)))[0];
        Assert.Equal($"{y}-12-31", e[0]);                       // dated Dec 31
        Assert.Equal("year_close", e[1]);
        Assert.Equal("year_close", e[2]);
        Assert.Equal("original", e[3]);

        var lines = await EntryLines(c.Company, live.EntryId);
        Assert.Equal(lines.Sum(l => l.Value.Dr), lines.Sum(l => l.Value.Cr));           // the closing entry balances
        decimal Net(string code) => lines.TryGetValue(code, out var v) ? v.Dr - v.Cr : 0m;

        foreach (var (code, v) in baseBalances) Assert.Equal(-v, Net(code));            // per-account line = -(that account's year balance from the other entries)
        foreach (var code in lines.Keys.Where(k => k[0] is '4' or '5')) Assert.True(baseBalances.ContainsKey(code), $"closing entry sweeps {code}, which has no balance");   // nothing else swept
        Assert.Equal(0m, Net("3300"));                                                  // current-year earnings nets to nothing inside the entry
        Assert.True(lines.Keys.All(k => k[0] is '4' or '5' || k is "3300" or "3200"), "closing entry touches an account that is neither P&L, 3300 nor 3200: " + string.Join(",", lines.Keys));

        var revenue = baseBalances.Where(b => b.Value < 0).Sum(b => -b.Value);
        var expense = baseBalances.Where(b => b.Value > 0).Sum(b => b.Value);
        var net = revenue - expense;
        if (baseBalances.Count > 0)                                                      // expenses closed -> Dr 3300 line, revenue closed -> Cr 3300 line, then the net moves 3300 -> 3200
        {
            Assert.Equal(expense + Math.Max(net, 0), lines["3300"].Dr);
            Assert.Equal(revenue + Math.Max(-net, 0), lines["3300"].Cr);
        }
        Assert.Equal(-net, Net("3200"));                                                 // the 3200 line = sum revenue - sum expense (Cr for a profit, Dr for a loss)
        if (net == 0) Assert.False(lines.ContainsKey("3200"));
        Assert.Equal(net, live.Net);                                                     // stored net
        Assert.Equal(net, Dec(closeResponse.Json.GetProperty("yearClose").GetProperty("net")));

        var shown = closeResponse.Json.GetProperty("yearClose").GetProperty("lines").EnumerateArray()
            .GroupBy(l => l.GetProperty("accountCode").GetString()!).ToDictionary(g => g.Key, g => g.Sum(l => Dec(l.GetProperty("debit")) - Dec(l.GetProperty("credit"))));
        foreach (var (code, v) in lines) Assert.Equal(v.Dr - v.Cr, shown.GetValueOrDefault(code));   // the view shows the stored entry

        Assert.Empty(await Pl(c.Company, y, includeYearClose: true));                    // afterwards every revenue / expense account is 0 for the year
        Assert.Equal(0m, await YearBalance(c.Company, y, "3300"));                       // and so is 3300
        Assert.True((await Rows(c)).Where(r => r.Month.StartsWith($"{y}-")).All(r => r.Status == "closed"));   // its twelve months are closed
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.year_closes WHERE company_id = @c AND year = @y AND reopened_at IS NULL", P("c", c.Company), P("y", y)));   // one live per company-year
    }

    /// <summary>The 2026 books of the standard scenario: two revenue accounts, two expense accounts, a net-zero expense account, a dividend JV on 3200, and entries of other years that must not be swept.</summary>
    async Task SeedYear2026(L4.Co c)
    {
        await Post(c, "2026-03-10", "1110", "4100", 5_000_000);       // revenue 50,000.00
        await Post(c, "2026-06-15", "1110", "4200", 1_234_567);       // other income 12,345.67
        await Post(c, "2026-04-05", "5110", "1110", 2_000_050);       // expense 20,000.50
        await Post(c, "2026-12-31", "5120", "2190", 111_111);         // expense 1,111.11 on the last day of the year
        await Post(c, "2026-05-01", "5130", "1110", 50_000);          // an expense account that nets to zero over the year
        await Post(c, "2026-05-20", "1110", "5130", 50_000);
        await Post(c, "2026-11-20", "3200", "2190", 700_000, ManualScope.Jv);   // dividend: a JV on 3200 inside the year
        await L5.RawEntryAsync(H, c.Company, "2025-12-31", "1110", "4100", 300_000);   // the day before: not this year's (raw: no post can predate the first period row any more)
        await Post(c, "2027-02-10", "1110", "4100", 999_900);         // the year after: not this year's
    }

    // ------------------------------------------------------------------ L-I27: closed months are a prefix

    [Fact]
    public async Task L_I27_CloseInOrder_ReopenOnlyTheLatest_WithinAYear()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        Is(HttpStatusCode.OK, null, await Close(c, "2026-01"));
        Is(HttpStatusCode.OK, null, await Close(c, "2026-02"));
        Is(HttpStatusCode.OK, null, await Close(c, "2026-03"));
        await AssertPrefix(c);

        var skip = await Close(c, "2026-05");                                    // 04 is open: out of order
        Is(HttpStatusCode.UnprocessableEntity, "period.order", skip);
        Assert.Equal("open", (await Rows(c)).Single(r => r.Month == "2026-05").Status);

        Is(HttpStatusCode.Conflict, "period.already_closed", await Close(c, "2026-01"));

        var early = await Reopen(c, "2026-01", "ต้องการแก้ไข");                 // 03 is the latest closed row
        Is(HttpStatusCode.UnprocessableEntity, "period.reopen_order", early);
        Assert.Equal("closed", (await Rows(c)).Single(r => r.Month == "2026-01").Status);

        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-03", "ต้องการแก้ไข"));
        await AssertPrefix(c);
        Is(HttpStatusCode.UnprocessableEntity, "period.order", await Close(c, "2026-04"));   // 03 is open again, so 04 may not close first
        Is(HttpStatusCode.OK, null, await Close(c, "2026-03"));
        Is(HttpStatusCode.OK, null, await Close(c, "2026-04"));
        await AssertPrefix(c);

        var v = await View(c, 2026);
        Assert.Equal(new[] { "closed", "closed", "closed", "closed" }, v.Json.GetProperty("months").EnumerateArray().Take(4).Select(m => m.GetProperty("status").GetString()).ToArray());
        Assert.Equal("2026-05", v.Json.GetProperty("next").GetProperty("close").GetString());      // the next month to close
        Assert.Equal("2026-04", v.Json.GetProperty("next").GetProperty("reopen").GetString());     // the latest closed one may reopen
        var reopened = (await View(c, 2026)).Json.GetProperty("months").EnumerateArray().Single(m => m.GetProperty("month").GetString() == "2026-03").GetProperty("reopened");
        Assert.Equal(1, reopened.GetArrayLength());                                                // the history keeps every reopen
        Assert.Equal("ต้องการแก้ไข", reopened[0].GetProperty("reason").GetString());
    }

    [Fact]
    public async Task L_I27_ClosePrefix_HoldsAcrossAYearBoundary()
    {
        var c = await NewCo();
        await Ensure(c, 2026, 2027);
        Assert.Equal(2026, (await View(c)).Json.GetProperty("year").GetInt32());                  // default year = year of the first open row

        Is(HttpStatusCode.UnprocessableEntity, "period.order", await Close(c, "2027-01"));       // all of 2026 is open
        await CloseThrough(c, "2026-11");
        Is(HttpStatusCode.UnprocessableEntity, "period.order", await Close(c, "2027-01"));       // 2026-12 is still open
        Is(HttpStatusCode.OK, null, await Close(c, "2026-12"));
        Assert.Equal(2027, (await View(c)).Json.GetProperty("year").GetInt32());                  // the first open row is now in 2027
        Is(HttpStatusCode.OK, null, await Close(c, "2027-01"));
        await AssertPrefix(c);

        Is(HttpStatusCode.UnprocessableEntity, "period.reopen_order", await Reopen(c, "2026-12", "ย้อนหลัง"));   // the latest closed row is 2027-01
        Is(HttpStatusCode.OK, null, await Reopen(c, "2027-01", "ย้อนหลัง"));
        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-12", "ย้อนหลัง"));
        await AssertPrefix(c);
        Is(HttpStatusCode.UnprocessableEntity, "period.order", await Close(c, "2027-01"));       // and the order is enforced again
    }

    // ------------------------------------------------------------------ section 7 period rows: refusals, statuses, exits

    [Fact]
    public async Task S7_Close_Refusals_NotFound_AlreadyClosed_Order()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        Is(HttpStatusCode.NotFound, "period.not_found", await Close(c, "2026-13"));              // malformed month
        Is(HttpStatusCode.NotFound, "period.not_found", await Close(c, "garbage"));
        Is(HttpStatusCode.OK, null, await Close(c, "2026-01"));
        var again = await Close(c, "2026-01");
        Is(HttpStatusCode.Conflict, "period.already_closed", again);
        var order = await Close(c, "2026-03");
        Is(HttpStatusCode.UnprocessableEntity, "period.order", order);
        Assert.Contains("ตามลำดับ", Txt(order));                                                  // SPEC-AMBIGUOUS: text taken from the mock close.ts ("close in order"), spec only says "close the earlier month first"
    }

    [Fact]
    public async Task S7_Reopen_Refusals_NotClosed_ReasonRequired_YearClosed_ReopenOrder_WithExits()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        Is(HttpStatusCode.Conflict, "period.not_closed", await Reopen(c, "2026-01", "เหตุผล"));
        Is(HttpStatusCode.NotFound, "period.not_found", await Reopen(c, "2026-13", "เหตุผล"));
        await CloseThrough(c, "2026-12");

        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await Reopen(c, "2026-12", null));
        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await Reopen(c, "2026-12", ""));
        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await Reopen(c, "2026-12", "   "));   // blank is not a reason
        Assert.Equal("closed", (await Rows(c)).Single(r => r.Month == "2026-12").Status);
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.period_reopens WHERE company_id = @c", P("c", c.Company)));   // a refused reopen leaves no history

        var late = await Reopen(c, "2026-06", "ย้อนหลัง");
        Is(HttpStatusCode.UnprocessableEntity, "period.reopen_order", late);

        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        var inYear = await Reopen(c, "2026-12", "ย้อนหลัง");
        Is(HttpStatusCode.UnprocessableEntity, "period.year_closed", inYear);
        Assert.Contains("2569", Txt(inYear));                                                     // the closed fiscal year, in Thai years
        Assert.Contains("เปิดปีบัญชี", Txt(inYear));                                               // SPEC-AMBIGUOUS wording; spec section 7 exit: "reopen the year"
        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await Reopen(c, "2026-12", " "));   // reason is judged before the year (spec order of 4.6)

        Is(HttpStatusCode.OK, null, await ReopenYear(c, 2026, "เหตุผล"));                          // the exit works
        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-12", "เหตุผล"));
        await AssertPrefix(c);
    }

    [Fact]
    public async Task S7_Warnings_AcknowledgementMustEqualCurrentWarnings_AndIsFrozen()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        // SP4.1 registers no checklist provider, so no warning is live: any acknowledged item is an "extra" one
        var extra = await Close(c, "2026-01", new { acknowledge = new[] { new { code = "drafts_in_month", count = 3 } } });
        Is(HttpStatusCode.UnprocessableEntity, "period.warnings", extra);
        var extraZero = await Close(c, "2026-01", new { acknowledge = new[] { new { code = "unreconciled_bank_lines", count = 0 } } });
        Is(HttpStatusCode.UnprocessableEntity, "period.warnings", extraZero);                     // an empty set is not a set holding code:0
        Assert.Equal("open", (await Rows(c)).Single(r => r.Month == "2026-01").Status);           // nothing written
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' AND result = 'ok'", P("c", c.Company)));

        var ok = await Close(c, "2026-01", NoAck);                                                // both empty is equal
        Is(HttpStatusCode.OK, null, ok);
        var m = ok.Json.GetProperty("months").EnumerateArray().Single(x => x.GetProperty("month").GetString() == "2026-01");
        Assert.Equal("closed", m.GetProperty("status").GetString());
        Assert.Equal(0, m.GetProperty("acknowledged").GetArrayLength());                          // acknowledged = the warnings as they were
        Assert.True(m.TryGetProperty("closedAt", out _) && m.TryGetProperty("closedBy", out _));
        var row = (await Q("SELECT closed_at IS NOT NULL, closed_by IS NOT NULL, acknowledged::text FROM teas.periods WHERE company_id = @c AND month = '2026-01'", P("c", c.Company)))[0];
        Assert.True((bool)row[0]);
        Assert.True((bool)row[1]);
        Assert.Equal("[]", ((string)row[2]).Replace(" ", ""));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' AND result = 'ok'", P("c", c.Company)));

        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-01", "แก้ไข"));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.reopen' AND result = 'ok'", P("c", c.Company)));
        var reopenedRow = (await Q("SELECT status, closed_at IS NULL, closed_by IS NULL, acknowledged::text FROM teas.periods WHERE company_id = @c AND month = '2026-01'", P("c", c.Company)))[0];
        Assert.Equal("open", reopenedRow[0]);
        Assert.True((bool)reopenedRow[1]);                                                         // closed_* cleared
        Assert.True((bool)reopenedRow[2]);
        Assert.Equal("[]", ((string)reopenedRow[3]).Replace(" ", ""));                             // acknowledged cleared
        var h = await Q("SELECT reason FROM teas.period_reopens WHERE company_id = @c AND month = '2026-01'", P("c", c.Company));
        Assert.Equal("แก้ไข", Assert.Single(h)[0]);                                                // reopen history appended
    }

    [Fact]
    public async Task S4_7_Checklist_ReturnsAllSixInOrder_WithNoteForUnregisteredProviders()
    {
        var c = await NewCo();
        var r = await Checklist(c, "2026-03");
        Is(HttpStatusCode.OK, null, r);
        var items = r.Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(new[] { "drafts_in_month", "unreconciled_bank_lines", "depreciation_not_run", "schedules_not_run", "filings_not_finalized", "ob_difference_open" },
            items.Select(i => i.GetProperty("code").GetString()).ToArray());
        foreach (var i in items)
        {
            Assert.Equal(0, i.GetProperty("count").GetInt32());
            Assert.StartsWith("ยังไม่เปิดใช้", i.GetProperty("note").GetString());                // "a check that waits for a later group"
            Assert.False(string.IsNullOrWhiteSpace(i.GetProperty("labelTh").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(i.GetProperty("href").GetString()));
        }
        // depreciation_not_run is the only blocking one (SPEC-AMBIGUOUS: spec says severity is "the provider's"; with no provider registered the default is read from the mock)
        Assert.Equal(new[] { "warning", "warning", "blocking", "warning", "warning", "warning" }, items.Select(i => i.GetProperty("severity").GetString()).ToArray());

        Is(HttpStatusCode.UnprocessableEntity, "period.invalid", await Checklist(c, "2026-13"));
        Is(HttpStatusCode.UnprocessableEntity, "period.invalid", await Checklist(c, "garbage"));
    }

    // ------------------------------------------------------------------ L-I19: the year close, stated on the entry itself

    [Fact]
    public async Task L_I19_YearClose_ProfitYear_WithDividendJvOn3200_StatedOnTheEntry()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await SeedYear2026(c);
        var @base = await Pl(c.Company, 2026, includeYearClose: false);
        Assert.Equal(new[] { "4100", "4200", "5110", "5120" }, @base.Keys.ToArray());             // 5130 nets to zero: nothing to sweep there
        var before3200 = await YearBalance(c.Company, 2026, "3200");
        Assert.Equal(700_000m / 100, before3200);                                                   // the dividend is Dr 3200

        await CloseThrough(c, "2026-12");
        var r = await CloseYear(c, 2026);
        Is(HttpStatusCode.OK, null, r);
        await AssertClosingEntry(c, 2026, @base, r);

        // the invariant is on the entry, not on a change of 3200: the dividend also moved 3200, so the year's total change of 3200 is NOT the net
        var net = 41_234.06m;
        Assert.Equal(net, (await YearRows(c.Company, 2026)).Single().Net);
        Assert.Equal(-net + 7_000m, await YearBalance(c.Company, 2026, "3200") * 1m);                // Cr net, Dr dividend: -41,234.06 + 7,000.00
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.year_close' AND result = 'ok'", P("c", c.Company)));

        var v = (await View(c, 2026)).Json;
        Assert.True(v.TryGetProperty("yearClose", out var yc));
        Assert.Equal("2026-12-31", yc.GetProperty("date").GetString());
        Assert.True(v.GetProperty("months").EnumerateArray().All(m => m.GetProperty("inClosedYear").GetBoolean()));
        Assert.True(v.GetProperty("next").GetProperty("reopenYear").GetBoolean());
        Assert.False(v.GetProperty("next").GetProperty("closeYear").GetBoolean());
        Assert.False(v.GetProperty("next").TryGetProperty("reopen", out _));                         // a month of a closed year may not be reopened
    }

    [Fact]
    public async Task L_I19_YearClose_LossYear_Moves3300To3200_AsADebit()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await Post(c, "2026-02-01", "1110", "4100", 100_000);       // revenue 1,000.00
        await Post(c, "2026-08-01", "5110", "1110", 400_000);       // expense 4,000.00
        var @base = await Pl(c.Company, 2026, includeYearClose: false);
        await CloseThrough(c, "2026-12");
        var r = await CloseYear(c, 2026);
        Is(HttpStatusCode.OK, null, r);
        await AssertClosingEntry(c, 2026, @base, r);
        var live = (await YearRows(c.Company, 2026)).Single();
        Assert.Equal(-3_000m, live.Net);                                                            // negative = loss
        var lines = await EntryLines(c.Company, live.EntryId);
        Assert.Equal(3_000m, lines["3200"].Dr);                                                     // retained earnings is debited
        Assert.Equal(0m, lines["3200"].Cr);
    }

    [Fact]
    public async Task L_I19_YearClose_EmptyYear_IsAllowed_WithAnEmptyEntry()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await CloseThrough(c, "2026-12");
        var r = await CloseYear(c, 2026);
        Is(HttpStatusCode.OK, null, r);
        var live = (await YearRows(c.Company, 2026)).Single();
        Assert.Equal(0m, live.Net);
        var e = (await Q("SELECT line_count, date::text, placement FROM teas.journal_entries WHERE company_id = @c AND id = @e", P("c", c.Company), P("e", live.EntryId)))[0];
        Assert.Equal(0, (int)e[0]);
        Assert.Equal("2026-12-31", e[1]);
        Assert.Equal("year_close", e[2]);
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e", P("c", c.Company), P("e", live.EntryId)));
        Assert.Equal(0m, Dec(r.Json.GetProperty("yearClose").GetProperty("net")));
        Assert.Equal(0, r.Json.GetProperty("yearClose").GetProperty("lines").GetArrayLength());
        Is(HttpStatusCode.OK, null, await ReopenYear(c, 2026, "ทดสอบ"));                           // and an empty entry reverses
    }

    [Fact]
    public async Task L_I19_YearClose_OnlyRevenueSweptFromThisYear_NotOtherYears()
    {
        var c = await NewCo();
        await Ensure(c, 2026, 2027);
        await Post(c, "2026-07-01", "1110", "4100", 250_000);
        await Post(c, "2027-07-01", "1110", "4100", 777_700);       // 2027: must survive the close of 2026
        await CloseThrough(c, "2026-12");
        var @base = await Pl(c.Company, 2026, includeYearClose: false);
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        Assert.Equal(-7_777m, (await Pl(c.Company, 2027, includeYearClose: true))["4100"]);
        Assert.Equal(-2_500m, @base["4100"]);
    }

    // ------------------------------------------------------------------ year close / reopen refusals (section 7)

    [Fact]
    public async Task S7_YearClose_Refusals_NotFound_MonthsOpen_NotEnded_Order_AlreadyClosed()
    {
        var c = await NewCo();
        // SPEC-AMBIGUOUS: 4.6 says the year close answers 404 "unless all twelve rows exist"; a far year with no rows is read as that case
        Is(HttpStatusCode.NotFound, "period.not_found", await CloseYear(c, 2040));

        await Ensure(c, 2026, 2027, 2028);
        await CloseThrough(c, "2026-10");
        var open = await CloseYear(c, 2026);
        Is(HttpStatusCode.UnprocessableEntity, "period.year_months_open", open);
        Assert.Contains("ยังเปิดอยู่", Txt(open));                                                  // SPEC-AMBIGUOUS wording: names the first open month
        Assert.Empty(await YearRows(c.Company, 2026));

        await CloseThrough(c, "2028-12");
        var notEnded = await CloseYear(c, 2028);                                                    // 2028-12-31 is after the business date 2028-01-05
        Is(HttpStatusCode.UnprocessableEntity, "period.year_not_ended", notEnded);
        Assert.Empty(await YearRows(c.Company, 2028));

        var order = await CloseYear(c, 2027);                                                       // 2026 has rows but no live close
        Is(HttpStatusCode.UnprocessableEntity, "period.year_order", order);
        Assert.Contains("2569", Txt(order));                                                        // the exit names the earlier year (Thai year of 2026)
        Assert.Empty(await YearRows(c.Company, 2027));

        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2027));
        var dup = await CloseYear(c, 2027);
        Is(HttpStatusCode.Conflict, "period.year_already_closed", dup);
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.year_closes WHERE company_id = @c AND year = 2027", P("c", c.Company)));
    }

    [Fact]
    public async Task S7_YearReopen_Refusals_NotClosed_ReasonRequired_YearOrder()
    {
        var c = await NewCo();
        await Ensure(c, 2026, 2027);
        await CloseThrough(c, "2027-12");
        Is(HttpStatusCode.Conflict, "period.year_not_closed", await ReopenYear(c, 2026, "เหตุผล"));
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2027));

        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await ReopenYear(c, 2026, null));
        Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await ReopenYear(c, 2026, "  "));
        var order = await ReopenYear(c, 2026, "เหตุผล");                                             // 2027 is closed after it
        Is(HttpStatusCode.UnprocessableEntity, "period.year_order", order);
        Assert.Contains("2570", Txt(order));                                                        // the exit names the later year (Thai year of 2027)
        Assert.Equal(2, await Count("SELECT count(*) FROM teas.year_closes WHERE company_id = @c AND reopened_at IS NULL", P("c", c.Company)));

        Is(HttpStatusCode.OK, null, await ReopenYear(c, 2027, "เหตุผล"));
        Is(HttpStatusCode.OK, null, await ReopenYear(c, 2026, "เหตุผล"));
        Is(HttpStatusCode.Conflict, "period.year_not_closed", await ReopenYear(c, 2026, "เหตุผล"));
    }

    // ------------------------------------------------------------------ year reopen: reverses the close, restores every P&L balance

    [Fact]
    public async Task L_I19_YearReopen_ReversesTheClose_AndRestoresEveryPlBalanceExactly_ThenARecloseMakesANewRow()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await SeedYear2026(c);
        var @base = await Pl(c.Company, 2026, includeYearClose: false);
        var dividendBefore = await YearBalance(c.Company, 2026, "3200");
        await CloseThrough(c, "2026-12");
        var closed = await CloseYear(c, 2026);
        Is(HttpStatusCode.OK, null, closed);
        var original = (await YearRows(c.Company, 2026)).Single();
        var originalLines = await EntryLines(c.Company, original.EntryId);

        var reopen = await ReopenYear(c, 2026, "แก้ไขรายการ");
        Is(HttpStatusCode.OK, null, reopen);
        var rows = await YearRows(c.Company, 2026);
        var row = Assert.Single(rows);
        Assert.True(row.Reopened);
        Assert.NotNull(row.ReversalEntryId);

        // the reversal is the exact mirror of the closing entry, on Dec 31
        var rev = (await Q("SELECT date::text, kind, source_kind, reverses_entry_id FROM teas.journal_entries WHERE company_id = @c AND id = @e", P("c", c.Company), P("e", row.ReversalEntryId!.Value)))[0];
        Assert.Equal("2026-12-31", rev[0]);
        Assert.Equal("reversal", rev[1]);
        Assert.Equal(original.EntryId, (Guid)rev[3]);
        var revLines = await EntryLines(c.Company, row.ReversalEntryId!.Value);
        Assert.Equal(originalLines.Keys, revLines.Keys);
        foreach (var (code, v) in originalLines) Assert.Equal((v.Cr, v.Dr), revLines[code]);

        Assert.Equal(@base, await Pl(c.Company, 2026, includeYearClose: true));                     // every P&L balance exactly as before the close
        Assert.Equal(dividendBefore, await YearBalance(c.Company, 2026, "3200"));                   // 3200 back too
        Assert.Equal(0m, await YearBalance(c.Company, 2026, "3300"));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.year_reopen' AND result = 'ok'", P("c", c.Company)));

        var v2 = (await View(c, 2026)).Json;
        Assert.False(v2.TryGetProperty("yearClose", out _));
        Assert.Equal(1, v2.GetProperty("yearReopened").GetArrayLength());
        Assert.Equal("แก้ไขรายการ", v2.GetProperty("yearReopened")[0].GetProperty("reason").GetString());
        Assert.All(v2.GetProperty("months").EnumerateArray(), m => Assert.False(m.GetProperty("inClosedYear").GetBoolean()));

        // month Dec can now be reopened, changed, closed again, and the year closed again: a NEW row; the old one stays reversed
        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-12", "แก้ไขรายการ"));
        await Post(c, "2026-12-15", "1110", "4100", 100_000);                                        // +1,000.00 revenue
        Is(HttpStatusCode.OK, null, await Close(c, "2026-12"));
        var again = await CloseYear(c, 2026);
        Is(HttpStatusCode.OK, null, again);
        var rows2 = await YearRows(c.Company, 2026);
        Assert.Equal(2, rows2.Count);
        Assert.Single(rows2, r => !r.Reopened);
        Assert.Single(rows2, r => r.Reopened);
        await AssertClosingEntry(c, 2026, await Pl(c.Company, 2026, includeYearClose: false), again);
    }

    // ------------------------------------------------------------------ fiscalYearLocked (4.6, last bullet)

    [Fact]
    public async Task FiscalYearLocked_IsTrueWhileAnyPeriodIsClosed_AndAfterAYearClose()
    {
        var c = await NewCo();
        Assert.False(await Locked(c));
        await Ensure(c, 2026);
        Assert.False(await Locked(c));                                                              // rows alone do not lock
        Is(HttpStatusCode.OK, null, await Close(c, "2026-01"));
        Assert.True(await Locked(c));
        Is(HttpStatusCode.OK, null, await Reopen(c, "2026-01", "ทดสอบ"));
        Assert.False(await Locked(c));                                                              // no closed row left

        await CloseThrough(c, "2026-12");
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        Assert.True(await Locked(c));                                                               // after a year close
        Is(HttpStatusCode.OK, null, await ReopenYear(c, 2026, "ทดสอบ"));
        Assert.True(await Locked(c));                                                               // the twelve months are still closed
    }

    // ------------------------------------------------------------------ races

    [Fact]
    public async Task Race_CloseOfTheSameMonth_OneSucceeds_OneConflicts()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        foreach (var month in new[] { "2026-01", "2026-02", "2026-03", "2026-04" })
        {
            var rs = await Task.WhenAll(Close(c, month), Close(c, month));
            Assert.Equal(new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }, rs.Select(r => r.Status).OrderBy(s => (int)s).ToArray());
            Assert.Equal("period.already_closed", rs.Single(r => r.Status == HttpStatusCode.Conflict).Code);
        }
        await AssertPrefix(c);
        Assert.Equal(4, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' AND result = 'ok'", P("c", c.Company)));   // one audit row per close, none for the loser
    }

    [Fact]
    public async Task Race_YearCloseOfTheSameYear_OneSucceeds_OneConflicts_OneEntry()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await Post(c, "2026-03-01", "1110", "4100", 100_000);
        await CloseThrough(c, "2026-12");
        var rs = await Task.WhenAll(CloseYear(c, 2026), CloseYear(c, 2026));
        Assert.Equal(new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }, rs.Select(r => r.Status).OrderBy(s => (int)s).ToArray());
        Assert.Equal("period.year_already_closed", rs.Single(r => r.Status == HttpStatusCode.Conflict).Code);
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND source_kind = 'year_close'", P("c", c.Company)));
        Assert.Empty(await Pl(c.Company, 2026, includeYearClose: true));
    }

    [Fact]
    public async Task L_I7_AfterTheClose_AStrictPostIntoThatMonthIsRefused_AndALaterMonthStillPosts()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        Is(HttpStatusCode.OK, null, await Close(c, "2026-01"));
        var ex = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => Post(c, "2026-01-15", "1110", "4100", 10_000));
        Assert.Equal("period.closed", ex.Code);
        await Post(c, "2026-02-15", "1110", "4100", 10_000);
    }

    // ------------------------------------------------------------------ permissions (5.3 rows 28-31 name ledger.period.close / reopen)

    [Fact]
    public async Task Routes28to31_RequireTheirPermission_ReadsNeedLedgerRead()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        var (_, viewer, _) = await P8.MemberAsync(H, c.Company, "operator");
        var noClose = await L4.Send(H, HttpMethod.Post, "/periods/2026-01/close", NoAck, viewer);
        Assert.Equal(HttpStatusCode.Forbidden, noClose.Status);
        Assert.Equal("auth.forbidden", noClose.Code);
        Assert.Equal("open", (await Rows(c)).Single(r => r.Month == "2026-01").Status);
        var noYear = await L4.Send(H, HttpMethod.Post, "/periods/year/2026/close", new { }, viewer);
        Assert.Equal(HttpStatusCode.Forbidden, noYear.Status);
        var noReopen = await L4.Send(H, HttpMethod.Post, "/periods/2026-01/reopen", new { reason = "x" }, viewer);
        Assert.Equal(HttpStatusCode.Forbidden, noReopen.Status);
        var noYearReopen = await L4.Send(H, HttpMethod.Post, "/periods/year/2026/reopen", new { reason = "x" }, viewer);
        Assert.Equal(HttpStatusCode.Forbidden, noYearReopen.Status);
    }

    // ------------------------------------------------------------------ providers and guards registered by a test host (4.7, 4.6 guards)

    sealed class FakeProvider(string code, string severity, Func<int> count, string href) : IChecklistProvider
    {
        public string Code => code;
        public string Severity => severity;
        public Task<int> CountAsync(Guid company, string month, CancellationToken ct) => Task.FromResult(count());
        public Task<string> HrefAsync(Guid company, string month, CancellationToken ct) => Task.FromResult(href);
    }
    sealed class CloseGuard(string text, string href) : IYearCloseGuard
    {
        public Task<YearCloseRefusal?> RefuseAsync(Guid company, int year, CancellationToken ct) => Task.FromResult<YearCloseRefusal?>(new YearCloseRefusal(text, href));
    }
    sealed class ReopenGuard(string text) : IYearReopenGuard
    {
        public Task<string?> RefuseAsync(Guid company, int year, CancellationToken ct) => Task.FromResult<string?>(text);
    }

    /// <summary>The same host and database with extra registrations (a later module's providers / guards), as SP4.6 / 4.8 will add them.</summary>
    Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> With(Action<IServiceCollection> register) => H.Factory.WithWebHostBuilder(b => b.ConfigureTestServices(register));

    [Fact]
    public async Task S4_7_BlockingItems_RefuseTheClose_NamingEachItemAndItsHref_BeforeWarningsAreJudged()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        var n = 2;
        await using var f = With(s =>
        {
            s.AddSingleton<IChecklistProvider>(new FakeProvider("depreciation_not_run", "blocking", () => n, "/accounting/depreciation-runs/new"));
            s.AddSingleton<IChecklistProvider>(new FakeProvider("schedules_not_run", "blocking", () => 1, "/accounting/schedules-x"));
            s.AddSingleton<IChecklistProvider>(new FakeProvider("drafts_in_month", "warning", () => 3, "/drafts-x"));
        });
        using var client = f.CreateClient();

        var list = await L4.Via(client, HttpMethod.Get, "/periods/checklist?month=2026-01", null, c.Accountant);
        Is(HttpStatusCode.OK, null, list);
        var items = list.Json.GetProperty("items").EnumerateArray().ToDictionary(i => i.GetProperty("code").GetString()!);
        Assert.Equal(6, items.Count);
        Assert.Equal(2, items["depreciation_not_run"].GetProperty("count").GetInt32());
        Assert.Equal("/accounting/depreciation-runs/new", items["depreciation_not_run"].GetProperty("href").GetString());
        Assert.Equal("blocking", items["depreciation_not_run"].GetProperty("severity").GetString());
        Assert.False(items["depreciation_not_run"].TryGetProperty("note", out _));                  // a registered provider answers without the "waits for a later group" note
        Assert.True(items["unreconciled_bank_lines"].TryGetProperty("note", out _));                // one that is not registered still does

        // with the warning NOT acknowledged, the blocking item still wins: period.blocked, not period.warnings
        var blocked = await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", NoAck, c.Accountant);
        Is(HttpStatusCode.UnprocessableEntity, "period.blocked", blocked);
        Assert.Contains("/accounting/depreciation-runs/new", Txt(blocked));
        Assert.Contains("/accounting/schedules-x", Txt(blocked));                                   // "title lists each item and its href"
        Assert.Equal("open", (await Rows(c)).Single(r => r.Month == "2026-01").Status);
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' AND result = 'ok'", P("c", c.Company)));

        n = 0;                                                                                       // the item is cleared: the warning is next
        var afterClear = await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", new { acknowledge = new[] { new { code = "drafts_in_month", count = 3 } } }, c.Accountant);
        Is(HttpStatusCode.UnprocessableEntity, "period.blocked", afterClear);                        // schedules_not_run (blocking, count 1) is still there
    }

    [Fact]
    public async Task S7_Warnings_MustMatchExactly_Appeared_Changed_Extra_Missing_AndTheAcknowledgedSetIsFrozen()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        var drafts = 3; var bank = 0; var ob = 0;
        await using var f = With(s =>
        {
            s.AddSingleton<IChecklistProvider>(new FakeProvider("drafts_in_month", "warning", () => drafts, "/d"));
            s.AddSingleton<IChecklistProvider>(new FakeProvider("unreconciled_bank_lines", "warning", () => bank, "/b"));
            s.AddSingleton<IChecklistProvider>(new FakeProvider("ob_difference_open", "warning", () => ob, "/o"));
        });
        using var client = f.CreateClient();
        Task<Res> CloseWith(string month, params (string code, int count)[] ack) =>
            L4.Via(client, HttpMethod.Post, $"/periods/{month}/close", new { acknowledge = ack.Select(a => new { a.code, a.count }).ToArray() }, c.Accountant);
        async Task Refused(Res r) { Is(HttpStatusCode.UnprocessableEntity, "period.warnings", r); Assert.Equal("open", (await Rows(c)).Single(x => x.Month == "2026-01").Status); }

        await Refused(await CloseWith("2026-01"));                                                   // missing: a warning the closer never saw
        await Refused(await CloseWith("2026-01", ("drafts_in_month", 2)));                           // changed count
        await Refused(await CloseWith("2026-01", ("drafts_in_month", 3), ("ob_difference_open", 1)));   // extra
        await Refused(await CloseWith("2026-01", ("unreconciled_bank_lines", 1)));                   // wrong code
        bank = 2;                                                                                    // appeared since the closer looked
        await Refused(await CloseWith("2026-01", ("drafts_in_month", 3)));
        var ok = await CloseWith("2026-01", ("unreconciled_bank_lines", 2), ("drafts_in_month", 3));   // a set: order does not matter
        Is(HttpStatusCode.OK, null, ok);

        var ack = (await Q("SELECT acknowledged::text FROM teas.periods WHERE company_id = @c AND month = '2026-01'", P("c", c.Company)))[0][0].ToString()!;
        Assert.Contains("drafts_in_month", ack);
        Assert.Contains("unreconciled_bank_lines", ack);
        Assert.DoesNotContain("ob_difference_open", ack);                                            // a zero count is not a warning

        drafts = 99; bank = 0;                                                                       // the world moves on; the stored acknowledgement does not
        var view = await L4.Via(client, HttpMethod.Get, "/periods?year=2026", null, c.Accountant);
        var jan = view.Json.GetProperty("months").EnumerateArray().Single(m => m.GetProperty("month").GetString() == "2026-01");
        var shown = jan.GetProperty("acknowledged").EnumerateArray().ToDictionary(a => a.GetProperty("code").GetString()!, a => a.GetProperty("count").GetInt32());
        Assert.Equal(new Dictionary<string, int> { ["drafts_in_month"] = 3, ["unreconciled_bank_lines"] = 2 }, shown);
        var audit = (await Q("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' AND result = 'ok' AND after::text LIKE '%drafts_in_month:3%'", P("c", c.Company)))[0][0];
        Assert.Equal(1L, audit);                                                                     // audit `after.acknowledged` = ['code:count', ...]
    }

    [Fact]
    public async Task S4_6_YearCloseGuard_RefusesWithPeriodBlocked_TextAndHref_AndNothingIsWritten()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await Post(c, "2026-03-01", "1110", "4100", 100_000);
        await CloseThrough(c, "2026-12");
        var entriesBefore = await Count("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c", P("c", c.Company));
        var auditBefore = await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'ok'", P("c", c.Company));
        await using (var f = With(s => s.AddSingleton<IYearCloseGuard>(new CloseGuard("ยังไม่ได้บันทึกภาษีเงินได้นิติบุคคล", "/tax/cit-guard"))))
        {
            using var client = f.CreateClient();
            var r = await L4.Via(client, HttpMethod.Post, "/periods/year/2026/close", new { }, c.Accountant);
            Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
            Assert.Contains("ยังไม่ได้บันทึกภาษีเงินได้นิติบุคคล", Txt(r));
            Assert.Contains("/tax/cit-guard", Txt(r));
        }
        Assert.Empty(await YearRows(c.Company, 2026));
        Assert.Equal(entriesBefore, await Count("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c", P("c", c.Company)));
        Assert.Equal(auditBefore, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'ok'", P("c", c.Company)));
        Assert.Equal(-1_000m, (await Pl(c.Company, 2026, includeYearClose: true))["4100"]);          // the P&L is untouched
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));                                       // without the guard the same year closes
    }

    [Fact]
    public async Task S4_6_YearReopenGuard_RefusesWithFilingLocked409_AndTheCloseStands()
    {
        var c = await NewCo();
        await Ensure(c, 2026);
        await Post(c, "2026-03-01", "1110", "4100", 100_000);
        await CloseThrough(c, "2026-12");
        Is(HttpStatusCode.OK, null, await CloseYear(c, 2026));
        var entries = await Count("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c", P("c", c.Company));
        await using (var f = With(s => s.AddSingleton<IYearReopenGuard>(new ReopenGuard("ภ.พ.50 ยื่นแล้ว"))))
        {
            using var client = f.CreateClient();
            var r = await L4.Via(client, HttpMethod.Post, "/periods/year/2026/reopen", new { reason = "ต้องการแก้ไข" }, c.Accountant);
            Is(HttpStatusCode.Conflict, "filing.locked", r);
        }
        var row = Assert.Single(await YearRows(c.Company, 2026));
        Assert.False(row.Reopened);
        Assert.Equal(entries, await Count("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c", P("c", c.Company)));   // no reversal written
        Assert.Empty(await Pl(c.Company, 2026, includeYearClose: true));                              // the year stays closed out
    }
}
