// size-reason: the period route scenarios, their races and the shared L5 helpers live together (one fixture, one set of helpers)
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.App.Ledger.Periods;
using Teas.App.Platform;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>A checklist provider with a count the test can change after the close (the stored acknowledgement must not follow it).</summary>
sealed class StubProvider(string code, string severity, int count, string href) : IChecklistProvider
{
    public int Count { get; set; } = count;
    public string Code => code;
    public string Severity => severity;
    public Task<int> CountAsync(Guid company, string month, CancellationToken ct) => Task.FromResult(Count);
    public Task<string> HrefAsync(Guid company, string month, CancellationToken ct) => Task.FromResult(href);
}

/// <summary>What the SP4.1 L5 test classes share: the period routes, driven through the real API (every state is reached by the action that makes it).</summary>
static class L5
{
    public static Task<Res> Close(AuthHost h, string token, string month, params (string Code, int Count)[] ack) =>
        L4.Send(h, HttpMethod.Post, $"/periods/{month}/close", new { acknowledge = ack.Select(a => new { code = a.Code, count = a.Count }).ToArray() }, token);
    public static Task<Res> Reopen(AuthHost h, string token, string month, string? reason) => L4.Send(h, HttpMethod.Post, $"/periods/{month}/reopen", new { reason }, token);
    public static Task<Res> CloseYear(AuthHost h, string token, int year) => L4.Send(h, HttpMethod.Post, $"/periods/year/{year}/close", new { }, token);
    public static Task<Res> ReopenYear(AuthHost h, string token, int year, string? reason) => L4.Send(h, HttpMethod.Post, $"/periods/year/{year}/reopen", new { reason }, token);
    public static Task<Res> View(AuthHost h, string token, int? year = null) => L4.Send(h, HttpMethod.Get, "/periods" + (year is null ? "" : "?year=" + year), null, token);

    /// <summary>Closes months 01..<paramref name="through"/> of the year, each through the route (each must answer 200).</summary>
    public static async Task CloseMonthsAsync(AuthHost h, string token, int year, int through = 12)
    {
        for (var m = 1; m <= through; m++)
        {
            var r = await Close(h, token, $"{year}-{m:00}");
            Assert.True(r.Status == HttpStatusCode.OK, $"close {year}-{m:00}: {r.Raw}");
        }
    }

    /// <summary>The twelve open rows of a calendar year (a company starts with its business year's; another year's rows are seeded the way company creation seeds them).</summary>
    public static Task SeedYearAsync(AuthHost h, L4.Co c, int year) =>
        h.ExecAsync("INSERT INTO teas.periods (company_id, month, status) SELECT @c, @y || '-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) m",
            new ScopeState(c.Company, null, false), P8.P("c", c.Company), P8.P("y", year.ToString()));

    /// <summary>A balanced two-line entry written raw: a state production can no longer reach (an entry dated before the company's first period row, L5b), kept for the tests that need one to exist.</summary>
    public static Task RawEntryAsync(AuthHost h, Guid company, string date, string dr, string cr, long satang, string placement = "strict") =>
        h.Db.AsAppAsync(new ScopeState(company, null, false), async (conn, tx) =>
        {
            var id = Guid.NewGuid();   // one transaction: the line-count check runs at its end
            async Task Run(string sql, params (string, object)[] ps)
            {
                await using var cmd = new NpgsqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("c", company);
                foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
                await cmd.ExecuteNonQueryAsync();
            }
            await Run("INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count) VALUES (@c, @i, 'test', @s, 1, 'original', @d, now(), @p, 2)",
                ("i", id), ("s", Guid.NewGuid()), ("d", DateOnly.Parse(date)), ("p", placement));
            foreach (var (no, code, d, c) in new[] { (1, dr, satang / 100m, 0m), (2, cr, 0m, satang / 100m) })
                await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, @n, id, code, name_th, @dr, @cr, 'raw' FROM teas.accounts WHERE company_id = @c AND code = @k",
                    ("i", id), ("n", no), ("dr", d), ("cr", c), ("k", code));
            return 0;
        }, commit: true);

    public static string[] Months(Res r) => r.Json.GetProperty("months").EnumerateArray().Select(m => m.GetProperty("status").GetString()!).ToArray();
}

// SP4.1 L5 (routes 26-29, L-I27): the period view, the checklist, close / reopen of a month. Mock engine/close.ts is the reference for texts, order and refusals.
public sealed class PeriodOrderTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;

    [Fact]
    public async Task TheViewDefaultsToTheYearOfTheFirstOpenRowAndAnotherYearIsCreatedOnlyAsTheBusinessYearOrTheNextOne()
    {
        var c = await L4.NewAsync(H);
        var v = await L5.View(H, c.Accountant);
        Assert.Equal(HttpStatusCode.OK, v.Status);
        Assert.Equal((2026, 12), (v.Json.GetProperty("year").GetInt32(), v.Json.GetProperty("months").GetArrayLength()));
        Assert.Equal([2026], v.Json.GetProperty("years").EnumerateArray().Select(x => x.GetInt32()));
        var first = v.Json.GetProperty("months")[0];
        Assert.Equal(("2026-01", "open", false), (first.GetProperty("month").GetString(), first.GetProperty("status").GetString(), first.GetProperty("inClosedYear").GetBoolean()));
        Assert.Equal(0, first.GetProperty("acknowledged").GetArrayLength());
        Assert.Equal("2026-01", v.Json.GetProperty("next").GetProperty("close").GetString());
        Assert.False(v.Json.GetProperty("next").TryGetProperty("reopen", out _));
        Assert.False(v.Json.GetProperty("next").GetProperty("closeYear").GetBoolean() || v.Json.GetProperty("next").GetProperty("reopenYear").GetBoolean());
        Assert.False(v.Json.TryGetProperty("yearClose", out _));
        Assert.Equal(0, v.Json.GetProperty("yearReopened").GetArrayLength());
        // the next year is made on request (EnsureYear, idempotent); any other year is not (it would put open rows before closed ones)
        var next = await L5.View(H, c.Accountant, 2027);
        Assert.Equal(12, next.Json.GetProperty("months").GetArrayLength());
        Assert.Equal([2026, 2027], next.Json.GetProperty("years").EnumerateArray().Select(x => x.GetInt32()));
        Assert.Equal(12, (await L5.View(H, c.Accountant, 2027)).Json.GetProperty("months").GetArrayLength());
        Assert.Equal(24, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c", P8.P("c", c.Company)));
        Assert.Equal(0, (await L5.View(H, c.Accountant, 2035)).Json.GetProperty("months").GetArrayLength());
        Assert.Equal(24, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c", P8.P("c", c.Company)));
        L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L5.View(H, c.Admin));   // the admin role holds no ledger right
    }

    [Fact]
    public async Task ClosingGoesInOrderAndTheClosedMonthsAreAPrefixOfTheRows()
    {
        var c = await L4.NewAsync(H);
        var skip = await L5.Close(H, c.Accountant, "2026-03");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.order", skip);
        Assert.Equal("ต้องปิดงวดบัญชีตามลำดับ ปิดงวด ม.ค. 2569 ก่อน", L4.Detail(skip));
        var ok = await L5.Close(H, c.Accountant, "2026-01");
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        Assert.Equal(["closed", .. Enumerable.Repeat("open", 11)], L5.Months(ok));
        var m = ok.Json.GetProperty("months")[0];
        Assert.False(string.IsNullOrEmpty(m.GetProperty("closedBy").GetString()));
        Assert.True(m.TryGetProperty("closedAt", out _));
        Assert.Equal(("2026-02", "2026-01"), (ok.Json.GetProperty("next").GetProperty("close").GetString(), ok.Json.GetProperty("next").GetProperty("reopen").GetString()));
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-02")).Status);
        var again = await L5.Close(H, c.Accountant, "2026-01");
        L4.Is(HttpStatusCode.Conflict, "period.already_closed", again);
        Assert.Equal("งวดบัญชี ม.ค. 2569 ปิดแล้ว", L4.Detail(again));
        foreach (var bad in new[] { "x", "2026-13", "2026-1", "2030-01" })   // malformed, or no row (a month without a row is not a month of the books)
            L4.Is(HttpStatusCode.NotFound, "period.not_found", await L5.Close(H, c.Accountant, bad));
        Assert.Equal(2, await P8.AuditCount(H, c.Company, "period.close"));
        var before = await P8.AuditJson(H, c.Company, "period.close", "before");
        var after = await P8.AuditJson(H, c.Company, "period.close", "after");
        Assert.Contains("\"open\"", before);
        Assert.Contains("\"closed\"", after);
        Assert.Contains("\"acknowledged\": []", after);
        Assert.Equal("2026-02", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'period.close' ORDER BY id DESC LIMIT 1", P8.P("c", c.Company)));
        Assert.Equal(2, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c AND status = 'closed' AND closed_by IS NOT NULL AND closed_at IS NOT NULL", P8.P("c", c.Company)));
        L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L5.Close(H, c.Admin, "2026-03"));
    }

    [Fact]
    public async Task TheChecklistAlwaysHasTheSixCodesInOrderAndAnUnregisteredOneAnswersZeroWithTheMocksNote()
    {
        var c = await L4.NewAsync(H);
        var r = await L4.Send(H, HttpMethod.Get, "/periods/checklist?month=2026-03", null, c.Accountant);
        Assert.Equal(HttpStatusCode.OK, r.Status);
        var items = r.Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(["drafts_in_month", "unreconciled_bank_lines", "depreciation_not_run", "schedules_not_run", "filings_not_finalized", "ob_difference_open"], items.Select(i => i.GetProperty("code").GetString()));
        Assert.Equal(["warning", "warning", "blocking", "warning", "warning", "warning"], items.Select(i => i.GetProperty("severity").GetString()));
        Assert.All(items, i => Assert.Equal((0, "ยังไม่เปิดใช้ (SP4.x)"), (i.GetProperty("count").GetInt32(), i.GetProperty("note").GetString())));
        Assert.Equal("/accounting/depreciation-runs/new", items[2].GetProperty("href").GetString());
        Assert.Equal("ยังไม่ได้คิดค่าเสื่อมราคาของงวดนี้ (สินทรัพย์ที่ต้องคิด)", items[2].GetProperty("labelTh").GetString());
        Assert.Equal("/tax/vat?period=2026-03", items[4].GetProperty("href").GetString());
        foreach (var bad in new[] { "", "2026-13", "abc" })
            L4.Is(HttpStatusCode.UnprocessableEntity, "period.invalid", await L4.Send(H, HttpMethod.Get, "/periods/checklist?month=" + bad, null, c.Accountant));
        // a registered provider shows its own count / severity / href and no note; the other five stay as they were
        var depreciation = new StubProvider("depreciation_not_run", "blocking", 2, "/dep/run");
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IChecklistProvider>(depreciation)));
        var with = (await L4.Via(f.CreateClient(), HttpMethod.Get, "/periods/checklist?month=2026-03", null, c.Accountant)).Json.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(6, with.Count);
        Assert.Equal((2, "/dep/run", false), (with[2].GetProperty("count").GetInt32(), with[2].GetProperty("href").GetString(), with[2].TryGetProperty("note", out _)));
        Assert.True(with[1].TryGetProperty("note", out _));
    }

    [Fact]
    public async Task ABlockingItemRefusesTheCloseNamingEachItemAndItsHrefAndWritesNothing()
    {
        var c = await L4.NewAsync(H);
        var dep = new StubProvider("depreciation_not_run", "blocking", 2, "/accounting/depreciation-runs/new");
        var bank = new StubProvider("unreconciled_bank_lines", "warning", 4, "/finance/bank-accounts");
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => { s.AddSingleton<IChecklistProvider>(dep); s.AddSingleton<IChecklistProvider>(bank); }));
        var client = f.CreateClient();
        var r = await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", new { acknowledge = new[] { new { code = "unreconciled_bank_lines", count = 4 } } }, c.Accountant);
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.blocked", r);
        Assert.Equal("ปิดงวดบัญชี ม.ค. 2569 ไม่ได้: ยังไม่ได้คิดค่าเสื่อมราคาของงวดนี้ (สินทรัพย์ที่ต้องคิด) 2 รายการ (ทางออก: /accounting/depreciation-runs/new)", L4.Detail(r));   // blocking first; the acknowledged warning is not what refused
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c AND status = 'closed'", P8.P("c", c.Company)));
        Assert.Equal(0, await P8.AuditCount(H, c.Company, "period.close"));
        dep.Count = 0;   // the exit is taken: the month closes
        Assert.Equal(HttpStatusCode.OK, (await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", new { acknowledge = new[] { new { code = "unreconciled_bank_lines", count = 4 } } }, c.Accountant)).Status);
    }

    [Fact]
    public async Task WarningsMustBeAcknowledgedExactlyAndWhatWasAcknowledgedIsFrozenOnThePeriod()
    {
        var c = await L4.NewAsync(H);
        var drafts = new StubProvider("drafts_in_month", "warning", 3, "/sales/invoices");
        var bank = new StubProvider("unreconciled_bank_lines", "warning", 0, "/finance/bank-accounts");
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => { s.AddSingleton<IChecklistProvider>(drafts); s.AddSingleton<IChecklistProvider>(bank); }));
        var client = f.CreateClient();
        Task<Res> Close(string month, params (string Code, int Count)[] ack) =>
            L4.Via(client, HttpMethod.Post, $"/periods/{month}/close", new { acknowledge = ack.Select(a => new { code = a.Code, count = a.Count }).ToArray() }, c.Accountant);
        var none = await Close("2026-01");   // a warning that nobody acknowledged
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", none);
        Assert.Equal("ปิดงวดบัญชี ม.ค. 2569 ต้องรับทราบข้อควรระวังก่อน: เอกสารฉบับร่างที่ยังไม่ออกในงวดนี้ 3 รายการ (ทางออก: /sales/invoices)", L4.Detail(none));
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", await Close("2026-01", ("drafts_in_month", 2)));   // the count changed since the closer looked
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", await Close("2026-01", ("drafts_in_month", 3), ("unreconciled_bank_lines", 1)));   // an extra one
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", await Close("2026-01", ("unreconciled_bank_lines", 0)));   // a code that is not a warning right now
        bank.Count = 1;   // a warning that appeared since: the old list no longer matches
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", await Close("2026-01", ("drafts_in_month", 3)));
        bank.Count = 0;
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c AND status = 'closed'", P8.P("c", c.Company)));
        var ok = await Close("2026-01", ("drafts_in_month", 3));
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        var ack = ok.Json.GetProperty("months")[0].GetProperty("acknowledged").EnumerateArray().ToList();
        Assert.Equal(("drafts_in_month", 3, "warning", "/sales/invoices"), (ack[0].GetProperty("code").GetString(), ack[0].GetProperty("count").GetInt32(), ack[0].GetProperty("severity").GetString(), ack[0].GetProperty("href").GetString()));
        Assert.Single(ack);
        Assert.Contains("drafts_in_month:3", await P8.AuditJson(H, c.Company, "period.close", "after"));
        drafts.Count = 9;   // a provider's count changes after the close: the stored list does not follow it
        var view = await L5.View(H, c.Accountant);
        Assert.Equal(3, view.Json.GetProperty("months")[0].GetProperty("acknowledged")[0].GetProperty("count").GetInt32());
        Assert.Equal("drafts_in_month", await H.ScalarAsync<string>("SELECT acknowledged -> 0 ->> 'code' FROM teas.periods WHERE company_id = @c AND month = '2026-01'", P8.P("c", c.Company)));
    }

    [Fact]
    public async Task OnlyTheLatestClosedMonthReopensWithAReasonAndTheHistoryKeepsEveryReopen()
    {
        var c = await L4.NewAsync(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2026, 3);
        // the mock's order of refusals: not_closed → reason → year_closed → reopen_order
        var open = await L5.Reopen(H, c.Accountant, "2026-05", "");
        L4.Is(HttpStatusCode.Conflict, "period.not_closed", open);
        Assert.Equal("งวดบัญชี พ.ค. 2569 ยังเปิดอยู่", L4.Detail(open));
        var noReason = await L5.Reopen(H, c.Accountant, "2026-01", "  ");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", noReason);
        Assert.Equal("ต้องระบุเหตุผลที่เปิดงวดบัญชี", L4.Detail(noReason));
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.reason_required", await L5.Reopen(H, c.Accountant, "2026-03", null));
        var order = await L5.Reopen(H, c.Accountant, "2026-01", "แก้ไข");
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.reopen_order", order);
        Assert.Equal("เปิดงวดย้อนหลังได้ครั้งละงวดล่าสุดเท่านั้น เปิดงวด มี.ค. 2569 ก่อน", L4.Detail(order));
        L4.Is(HttpStatusCode.NotFound, "period.not_found", await L5.Reopen(H, c.Accountant, "2030-01", "x"));
        var ok = await L5.Reopen(H, c.Accountant, "2026-03", "  ลงบิลตกหล่น  ");
        Assert.True(ok.Status == HttpStatusCode.OK, ok.Raw);
        Assert.Equal(["closed", "closed", .. Enumerable.Repeat("open", 10)], L5.Months(ok));
        var m = ok.Json.GetProperty("months")[2];
        Assert.False(m.TryGetProperty("closedAt", out _) || m.TryGetProperty("closedBy", out _));
        Assert.Equal(0, m.GetProperty("acknowledged").GetArrayLength());
        Assert.Equal("ลงบิลตกหล่น", m.GetProperty("reopened")[0].GetProperty("reason").GetString());
        Assert.False(string.IsNullOrEmpty(m.GetProperty("reopened")[0].GetProperty("by").GetString()));
        Assert.Equal(("2026-03", "2026-02"), (ok.Json.GetProperty("next").GetProperty("close").GetString(), ok.Json.GetProperty("next").GetProperty("reopen").GetString()));
        Assert.Equal(1, await H.ScalarAsync<long>("SELECT count(*) FROM teas.period_reopens WHERE company_id = @c AND month = '2026-03'", P8.P("c", c.Company)));
        Assert.Equal(1, await P8.AuditCount(H, c.Company, "period.reopen"));
        Assert.Equal("2026-03", await H.ScalarAsync<string>("SELECT target FROM teas.audit_log WHERE company_id = @c AND command = 'period.reopen'", P8.P("c", c.Company)));
        Assert.Contains("ลงบิลตกหล่น", await P8.AuditJson(H, c.Company, "period.reopen", "after"));
        // close again and reopen again: the history keeps both reopens
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-03")).Status);
        H.Clock.SetUtcNow(H.Clock.GetUtcNow().AddSeconds(2));   // the fake clock is frozen: two reopens at one instant would have no defined history order
        var second = await L5.Reopen(H, c.Accountant, "2026-03", "อีกครั้ง");
        Assert.Equal(["ลงบิลตกหล่น", "อีกครั้ง"], second.Json.GetProperty("months")[2].GetProperty("reopened").EnumerateArray().Select(x => x.GetProperty("reason").GetString()));
        L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", await L5.Reopen(H, c.Admin, "2026-02", "x"));
    }

    [Fact]
    public async Task TheCompanySettingsFiscalYearIsLockedWhileAnyPeriodIsClosed()
    {
        var c = await L4.NewAsync(H);
        async Task<bool> Locked() => (await L4.Send(H, HttpMethod.Get, $"/settings/companies/{c.Company}", null, c.Admin)).Json.GetProperty("fiscalYearLocked").GetBoolean();
        Assert.False(await Locked());
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-01")).Status);
        Assert.True(await Locked());
        var put = await L4.Send(H, HttpMethod.Put, $"/settings/companies/{c.Company}/fiscal", new { version = 1, fiscalYearStartMonth = 4 }, c.Admin);
        L4.Is(HttpStatusCode.Conflict, "company.fiscal_year_locked", put);   // the mock's order: locked before unsupported
        Assert.Equal(HttpStatusCode.OK, (await L5.Reopen(H, c.Accountant, "2026-01", "ทดสอบ")).Status);
        Assert.False(await Locked());
        L4.Is(HttpStatusCode.UnprocessableEntity, "company.fiscal_year_unsupported", await L4.Send(H, HttpMethod.Put, $"/settings/companies/{c.Company}/fiscal", new { version = 1, fiscalYearStartMonth = 4 }, c.Admin));
    }

    [Fact]
    public async Task TwoClosesOfTheSameMonthAtOnceGiveOneOkAndOneConflictAcrossTwelveRaces()
    {
        var c = await L4.NewAsync(H);
        for (var m = 1; m <= 12; m++)
        {
            var month = $"2026-{m:00}";
            var barrier = new AsyncBarrier(2);
            async Task<Res> One() { await barrier.ArriveAsync(); return await L5.Close(H, c.Accountant, month); }
            var rs = await Task.WhenAll(One(), One());
            Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], rs.Select(r => r.Status).Order());
            L4.Is(HttpStatusCode.Conflict, "period.already_closed", rs.Single(r => r.Status == HttpStatusCode.Conflict));
        }
        Assert.Equal(12, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c AND status = 'closed'", P8.P("c", c.Company)));
        Assert.Equal(12, await P8.AuditCount(H, c.Company, "period.close"));
    }

    [Fact]
    public async Task ClosingTheNextMonthAndReopeningTheLatestAtOnceNeverLeavesAnOpenMonthBeforeAClosedOne()
    {
        // L-I27 under a race: close(M+1) and reopen(M) each pass their order check on the other's uncommitted state unless the period commands serialize
        var c = await L4.NewAsync(H);
        var closed = 1;   // months 01..closed are closed
        await L5.CloseMonthsAsync(H, c.Accountant, 2026, closed);
        for (var i = 0; i < 8; i++)
        {
            var barrier = new AsyncBarrier(2);
            var next = $"2026-{closed + 1:00}";
            var last = $"2026-{closed:00}";
            async Task<Res> Close() { await barrier.ArriveAsync(); return await L5.Close(H, c.Accountant, next); }
            async Task<Res> Reopen() { await barrier.ArriveAsync(); return await L5.Reopen(H, c.Accountant, last, "แข่งกัน"); }
            var rs = await Task.WhenAll(Close(), Reopen());
            Assert.Equal(1, rs.Count(r => r.Status == HttpStatusCode.OK));   // never both
            Assert.Equal(1, rs.Count(r => r.Status == HttpStatusCode.UnprocessableEntity));
            var status = await H.QueryAsync("SELECT string_agg(CASE WHEN status = 'closed' THEN 'c' ELSE 'o' END, '' ORDER BY month) FROM teas.periods WHERE company_id = @c",
                r => r.GetString(0), P8.P("c", c.Company));
            Assert.Matches("^c*o*$", status);   // a prefix
            closed = status.Count(ch => ch == 'c');
            if (closed == 0) { Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-01")).Status); closed = 1; }
        }
    }

    [Fact]
    public async Task EveryPeriodRouteIsRefusedWith403ForARoleWithoutItsPermissionAndLeavesOneRejectedRowEach()
    {
        var c = await L4.NewAsync(H);
        var (_, admin, _) = await P8.MemberAsync(H, c.Company, "admin");
        var reader = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "อ่านบัญชี", "ledger.read")).ToString())).token;
        var closer = (await P8.MemberAsync(H, c.Company, (await P8.RoleAsync(H, c.Company, "ปิดงวด", "ledger.period.close")).ToString())).token;
        var refused = 0;
        async Task Refuse(Res r, string perm) { refused++; L4.Is(HttpStatusCode.Forbidden, "auth.forbidden", r); Assert.Contains(perm, L4.Detail(r)); }
        var reads = new[] { "/periods", "/periods/checklist?month=2026-01" };
        foreach (var path in reads)
        {
            await Refuse(await L4.Send(H, HttpMethod.Get, path, null, admin), "ledger.read");
            await Refuse(await L4.Send(H, HttpMethod.Get, path, null, closer), "ledger.read");
            Assert.Equal(HttpStatusCode.OK, (await L4.Send(H, HttpMethod.Get, path, null, reader)).Status);
        }
        foreach (var token in new[] { admin, reader })
        {
            await Refuse(await L5.Close(H, token, "2026-01"), "ledger.period.close");
            await Refuse(await L5.CloseYear(H, token, 2025), "ledger.period.close");
        }
        foreach (var token in new[] { admin, reader, closer })
        {
            await Refuse(await L5.Reopen(H, token, "2026-01", "x"), "ledger.period.reopen");
            await Refuse(await L5.ReopenYear(H, token, 2025, "x"), "ledger.period.reopen");
        }
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, closer, "2026-01")).Status);   // the right alone is enough: it closes, and only that
        Assert.Equal(refused, await H.ScalarAsync<long>("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected'", P8.P("c", c.Company)));
        Assert.Equal("closed", await H.ScalarAsync<string>("SELECT status FROM teas.periods WHERE company_id = @c AND month = '2026-01'", P8.P("c", c.Company)));
        Assert.Equal(14, refused);
    }

    // ---------------------------------------------------------------- L5 review round 1: S3 (a), N2, EnsureYear below the first year

    [Fact]
    public async Task ACloseWaitsForAnInFlightStrictPostIntoTheMonthAndThePostIsInTheMonthItClosed()
    {
        var c = await L4.NewAsync(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2026, 9);
        Task<Res>? close = null;
        await L4.PostAsync(H, c, [new Teas.Domain.Ledger.AccountLine("5110", 4200, 0, "x"), new Teas.Domain.Ledger.AccountLine("1110", 0, 4200, "y")], async () =>
        {
            close = L5.Close(H, c.Accountant, "2026-10");
            await Task.Delay(800);
            Assert.False(close.IsCompleted, "the close must wait for the poster holding the month's shared lock");
        });
        var r = await close!;
        Assert.True(r.Status == HttpStatusCode.OK, r.Raw);
        Assert.Equal(1, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND date = '2026-10-20' AND placement = 'strict'", P8.P("c", c.Company)));
    }

    [Fact]
    public async Task AStrictPostRacingTheCloseOfItsMonthIsRefusedOrWasInTheMonthBeforeItClosed()
    {
        for (var i = 0; i < 6; i++)
        {
            var c = await L4.NewAsync(H);
            await L5.CloseMonthsAsync(H, c.Accountant, 2026, 9);
            var gate = new TaskCompletionSource();
            var post = Task.Run(async () =>
            {
                await gate.Task;
                try { await L4.PostAsync(H, c, [new Teas.Domain.Ledger.AccountLine("5110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("1110", 0, 100, "y")]); return null; }
                catch (Teas.Domain.TeasException e) { return e.Code; }
            });
            var close = Task.Run(async () => { await gate.Task; return await L5.Close(H, c.Accountant, "2026-10"); });
            gate.SetResult();
            var (refused, closed) = (await post, await close);
            Assert.Equal(HttpStatusCode.OK, closed.Status);
            Assert.True(refused is null or "period.closed", $"run {i}: {refused}");
            // the entry, if it was written, is the one the close saw: the closed month holds no entry the close did not wait for (written count = 1 - refused)
            Assert.Equal(refused is null ? 1 : 0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND date = '2026-10-20' AND placement = 'strict'", P8.P("c", c.Company)));
        }
    }

    [Fact]
    public async Task ADuplicatedAcknowledgementIsNotTheWarningSetAndIsRefused()
    {
        var c = await L4.NewAsync(H);
        await using var f = H.Factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton<IChecklistProvider>(new StubProvider("drafts_in_month", "warning", 3, "/sales/invoices"))));
        var client = f.CreateClient();
        var dup = await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", new { acknowledge = new[] { new { code = "drafts_in_month", count = 3 }, new { code = "drafts_in_month", count = 3 } } }, c.Accountant);   // the mock's key() joins both: it differs from the one warning
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.warnings", dup);
        Assert.Equal(HttpStatusCode.OK, (await L4.Via(client, HttpMethod.Post, "/periods/2026-01/close", new { acknowledge = new[] { new { code = "drafts_in_month", count = 3 } } }, c.Accountant)).Status);
    }

    // L5 review B3 / N6 / G1: the rows below the first year, who may make them, and what a closed month before the first row means
    async Task<long> RowsAsync(Guid company) => await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c", P8.P("c", company));

    [Fact]
    public async Task AReadNeverMakesAYearBelowTheFirstSoTheFirstMonthStillCloses()
    {
        var c = await L4.NewAsync(H);
        Assert.Equal(0, (await L5.View(H, c.Accountant, 1980)).Json.GetProperty("months").GetArrayLength());
        Assert.Equal(0, (await L5.View(H, c.Accountant, 2025)).Json.GetProperty("months").GetArrayLength());   // not even the year just below: only close / reopen make it
        Assert.Equal(12, await RowsAsync(c.Company));
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-01")).Status);
    }

    [Fact]
    public async Task ACloseMakesExactlyTheYearJustBelowTheFirstWhileNoMonthIsClosedAndNothingFurtherBack()
    {
        var c = await L4.NewAsync(H);
        Assert.NotEqual(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2024-01")).Status);   // two below: no rows, refused
        Assert.Equal(12, await RowsAsync(c.Company));
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2025-01")).Status);   // first - 1: its twelve rows, nothing more
        Assert.Equal(24, await RowsAsync(c.Company));
        Assert.Equal(12, await H.ScalarAsync<long>("SELECT count(*) FROM teas.periods WHERE company_id = @c AND month LIKE '2025-%'", P8.P("c", c.Company)));
        Assert.NotEqual(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2024-01")).Status);   // a month is closed now: an earlier year would break the closed prefix
        Assert.Equal(24, await RowsAsync(c.Company));
    }

    [Fact]
    public async Task ARefusedReadDoesNotWaitBehindTheChainKeyOfARunningYearClose()
    {
        var c = await L4.NewAsync(H);
        var done = new TaskCompletionSource();
        var held = H.Db.AsAppAsync(new ScopeState(c.Company, null, false), async (conn, tx) =>
        {
            await using (var cmd = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended(@c::text || '|P', 0))", conn, tx)) { cmd.Parameters.AddWithValue("c", c.Company); await cmd.ExecuteScalarAsync(); }
            var read = L5.View(H, c.Accountant, 1980);   // P is held exclusive; a read that will not insert must not queue behind it
            Assert.True(await Task.WhenAny(read, Task.Delay(5000)) == read, "the refused read waited for the chain key");
            Assert.Equal(0, (await read).Json.GetProperty("months").GetArrayLength());
            return 0;
        });
        await held;
    }

    // ---------------------------------------------------------------- L5b: nothing is dated before the first period row

    static readonly Teas.Domain.Ledger.IntentLine[] Pair = [new Teas.Domain.Ledger.AccountLine("5110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("1110", 0, 100, "y")];

    async Task<Guid> KernelPostAsync(L4.Co c, Teas.Domain.Ledger.SourceKind kind, string date, Teas.Domain.Ledger.Placement placement, params Teas.Domain.Ledger.IntentLine[] lines)
    {
        var scope = L4.NewScope(H, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new Teas.App.Ledger.LedgerKernel(ctx, scope, H.Clock, new Teas.App.Ledger.PostingResolver(ctx), new Teas.App.Ledger.PeriodGate(ctx, H.Clock, []));
        var posted = await kernel.PostAsync(new Teas.Domain.Ledger.PostingIntent(new Teas.Domain.Ledger.PostingSource(kind, Guid.NewGuid()), Teas.Domain.Ledger.EntryKind.Original,
            new Teas.Domain.BusinessDate(DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), placement, null, Teas.Domain.Ledger.ManualScope.None, lines), CancellationToken.None);
        await tx.CommitAsync();
        return posted.EntryId;
    }

    async Task ReverseAsync(L4.Co c, Guid entry, Teas.Domain.Ledger.ReversalWhen when)
    {
        var scope = L4.NewScope(H, c, out var ctx);
        await using var _c = ctx;
        using var _ = scope.Enter(c.Company, c.User);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var kernel = new Teas.App.Ledger.LedgerKernel(ctx, scope, H.Clock, new Teas.App.Ledger.PostingResolver(ctx), new Teas.App.Ledger.PeriodGate(ctx, H.Clock, []));
        await kernel.ReverseAsync(entry, when, CancellationToken.None);
        await tx.CommitAsync();
    }

    static readonly Teas.Domain.Ledger.Placement[] AllPlacements = [Teas.Domain.Ledger.Placement.Strict, Teas.Domain.Ledger.Placement.Late, Teas.Domain.Ledger.Placement.AtDate];

    async Task EveryPlacementBeforeTheFirstRowIsRefusedAsync(L4.Co c)
    {
        foreach (var p in AllPlacements)
        {
            var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2025-06-10", p, Pair));
            Assert.Equal("period.closed", e.Code);
            Assert.Contains("ม.ค. 2569", e.Message);   // names the first month
            Assert.Contains("ทางออก", e.Message);
        }
        // a CIT-style entry with a 5600 line
        var cit = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2025-06-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("5600", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("1110", 0, 100, "y")));
        Assert.Equal("period.closed", cit.Code);
    }

    [Fact]
    public async Task EveryPlacementDatedBeforeTheFirstRowIsRefusedWhetherOrNotAnyRowIsClosed()
    {
        var c = await L4.NewAsync(H);
        await EveryPlacementBeforeTheFirstRowIsRefusedAsync(c);
        Assert.Equal(HttpStatusCode.OK, (await L5.Close(H, c.Accountant, "2026-01")).Status);
        await EveryPlacementBeforeTheFirstRowIsRefusedAsync(c);
        await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2026-02-10", Teas.Domain.Ledger.Placement.AtDate, Pair);   // the first row's own year: not before it
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c AND date < '2026-01-01'", P8.P("c", c.Company)));
    }

    [Fact]
    public async Task AReversalDatedBeforeTheFirstRowIsRefused()
    {
        var c = await L4.NewAsync(H);
        var id = Guid.NewGuid();   // an entry that predates the rule, written raw (no route can make one any more)
        await H.Db.AsAppAsync(new ScopeState(c.Company, null, false), async (conn, tx) =>
        {
            async Task Run(string sql, params (string, object)[] ps)
            {
                await using var cmd = new NpgsqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("c", c.Company);
                foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
                await cmd.ExecuteNonQueryAsync();
            }
            await Run("INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count) VALUES (@c, @i, 'test', @s, 1, 'original', '2025-06-10', now(), 'at_date', 2)", ("i", id), ("s", Guid.NewGuid()));
            await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, 1, id, code, name_th, 1, 0, 'raw' FROM teas.accounts WHERE company_id = @c AND code = '5110'", ("i", id));
            await Run("INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule) SELECT @c, @i, 2, id, code, name_th, 0, 1, 'raw' FROM teas.accounts WHERE company_id = @c AND code = '1110'", ("i", id));
            return 0;
        }, commit: true);
        foreach (var when in new[] { Teas.Domain.Ledger.ReversalWhen.Original, Teas.Domain.Ledger.ReversalWhen.AtOriginalExempt })
        {
            var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => ReverseAsync(c, id, when));
            Assert.Equal("period.closed", e.Code);
        }
    }

    [Fact]
    public async Task TheOpeningBalanceAndItsReversalMayPredateTheFirstRowButNotWithARevenueOrExpenseLine()
    {
        var c = await L4.NewAsync(H);
        var opening = await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2025-06-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("3200", 0, 100, "y"));
        await ReverseAsync(c, opening, Teas.Domain.Ledger.ReversalWhen.AtOriginalExempt);   // its reversal is exempt too
        var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2025-06-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("4100", 0, 100, "y")));
        Assert.Equal("ledger.invariant", e.Code);
        // inside the rows a mid-year opening balance may carry year-to-date P&L (L5b review B4); the same entry before the first row may not
        await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2026-02-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("4100", 0, 100, "x"), new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "y"));
        var e2 = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2025-06-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("4100", 0, 100, "x"), new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "y")));
        Assert.Equal("ledger.invariant", e2.Code);
    }

    [Fact]
    public async Task AThaiHostCultureDoesNotTurnTheMonthKeyIntoABuddhistYearSoAClosedMonthStaysClosed()
    {
        var c = await L4.NewAsync(H);
        await L5.CloseMonthsAsync(H, c.Accountant, 2026, 6);   // 2026-01 .. 2026-06
        var (cur, ui) = (System.Globalization.CultureInfo.CurrentCulture, System.Globalization.CultureInfo.CurrentUICulture);
        try
        {
            var th = new System.Globalization.CultureInfo("th-TH");
            System.Globalization.CultureInfo.CurrentCulture = th; System.Globalization.CultureInfo.CurrentUICulture = th;
            Assert.Equal("2569-06", new DateOnly(2026, 6, 15).ToString("yyyy-MM"));   // the premise: this host culture really formats a Buddhist year
            var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2026-06-15", Teas.Domain.Ledger.Placement.Strict, Pair));
            Assert.Equal("period.closed", e.Code);
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = cur; System.Globalization.CultureInfo.CurrentUICulture = ui; }
    }

    [Fact]
    public async Task OnlyTheOpeningAtDateAndItsAtOriginalExemptReversalPredateTheFirstRow()   // L5b review S7
    {
        var c = await L4.NewAsync(H);
        var opening = new Teas.Domain.Ledger.IntentLine[] { new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("3200", 0, 100, "y") };
        var strict = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2025-06-10", Teas.Domain.Ledger.Placement.Strict, opening));
        Assert.Equal("period.closed", strict.Code);
        var id = await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2025-06-10", Teas.Domain.Ledger.Placement.AtDate, opening);
        foreach (var when in new[] { Teas.Domain.Ledger.ReversalWhen.Original, Teas.Domain.Ledger.ReversalWhen.Today })
            if (when == Teas.Domain.Ledger.ReversalWhen.Original)
                Assert.Equal("period.closed", (await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => ReverseAsync(c, id, when))).Code);
        await ReverseAsync(c, id, Teas.Domain.Ledger.ReversalWhen.AtOriginalExempt);
    }

    [Fact]
    public async Task TheExitTextNeverSaysReopenAndNamesTheCloseOfTheYearBelow()   // L5b review S8
    {
        var c = await L4.NewAsync(H);
        var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2025-06-10", Teas.Domain.Ledger.Placement.Strict, Pair));
        Assert.DoesNotContain("เปิดงวด", e.Message);
        Assert.Contains("ปิดงวด ม.ค. 2568", e.Message);   // only January of first-1 can close first
        Assert.Contains("2026-01-01", e.Message);   // the first month's first day, whatever the culture
    }

    [Fact]
    public async Task ACompanyWithNoPeriodRowsRefusesEveryPostButTheOpeningBalance()
    {
        var c = await L4.NewAsync(H);
        await using (var conn = await H.Db.OpenMigratorAsync())
        await using (var tx = await conn.BeginTransactionAsync())
        {
            await TenantScope.ApplyAsync(conn, tx, new ScopeState(c.Company, null, false));
            await using var cmd = new NpgsqlCommand("DELETE FROM teas.periods WHERE company_id = @c", conn, tx);
            cmd.Parameters.AddWithValue("c", c.Company);
            await cmd.ExecuteNonQueryAsync();
            await tx.CommitAsync();
        }
        foreach (var p in AllPlacements)
        {
            var e = await Assert.ThrowsAsync<Teas.Domain.TeasException>(() => KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2026-03-10", p, Pair));
            Assert.Equal("period.closed", e.Code);
            Assert.Contains("ยังไม่มีงวดบัญชี", e.Message);   // the books have no periods yet
        }
        await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Opening, "2026-03-10", Teas.Domain.Ledger.Placement.AtDate,
            new Teas.Domain.Ledger.AccountLine("1110", 100, 0, "x"), new Teas.Domain.Ledger.AccountLine("3200", 0, 100, "y"));
    }

    [Fact]
    public async Task APostBeforeTheFirstRowRacingTheFirstCloseOrTheMakingOfTheYearBelowNeverStrandsALine()
    {
        for (var i = 0; i < 8; i++)
        {
            var c = await L4.NewAsync(H);
            var gate = new TaskCompletionSource();
            var post = Task.Run(async () =>
            {
                await gate.Task;
                try { await KernelPostAsync(c, Teas.Domain.Ledger.SourceKind.Test, "2025-06-10", Teas.Domain.Ledger.Placement.Strict, Pair); return null; }
                catch (Teas.Domain.TeasException e) { return e.Code; }
            });
            var close = Task.Run(async () => { await gate.Task; return await L5.Close(H, c.Accountant, i % 2 == 0 ? "2026-01" : "2025-01"); });   // the first close, or the one that makes the year below
            gate.SetResult();
            var (refused, closed) = (await post, await close);
            Assert.Equal(HttpStatusCode.OK, closed.Status);
            Assert.True(refused is null or "period.closed", $"run {i}: {refused}");
            Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries e WHERE e.company_id = @c AND e.date < (SELECT min(month) || '-01' FROM teas.periods WHERE company_id = @c)::date", P8.P("c", c.Company)));
        }
    }
}

/// <summary>A host of its own: the gap test moves its clock.</summary>
public sealed class GapFixture : IAsyncLifetime
{
    public AuthHost Host { get; private set; } = null!;
    public async Task InitializeAsync() => Host = await AuthHost.StartAsync();
    public async Task DisposeAsync() => await Host.DisposeAsync();
}

// SP4.1 L5 review B1: a year skipped by the old EnsureYear could never be closed (its months had no rows, and the next year closed over it).
public sealed class PeriodGapTests(GapFixture fx) : IClassFixture<GapFixture>
{
    AuthHost H => fx.Host;

    [Fact]
    public async Task TheDefaultViewMakesTheYearAfterTheLatestSoNoYearIsSkippedAndTheNextYearCannotCloseOverIt()
    {
        H.Clock.SetUtcNow(DateTimeOffset.Parse("2026-10-27T03:00:00Z"));
        var c = await L4.NewAsync(H);   // made in 2026: its rows are 2026's
        H.Clock.SetUtcNow(DateTimeOffset.Parse("2029-01-05T03:00:00Z"));   // three years later (the business year is 2029); the old session is gone, so sign in again
        var tok = (await P8.MemberAsync(H, c.Company, "accountant")).token;
        await L5.CloseMonthsAsync(H, tok, 2026);
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, tok, 2026)).Status);
        var v = await L5.View(H, tok);   // no first open row: the year after the latest (2027), not the business year 2029
        Assert.Equal((2027, 12), (v.Json.GetProperty("year").GetInt32(), v.Json.GetProperty("months").GetArrayLength()));
        await L5.CloseMonthsAsync(H, tok, 2027);
        await L5.CloseMonthsAsync(H, tok, 2028);   // close calls EnsureYear: 2028 is made (2028 <= business year + 1)
        var r = await L5.CloseYear(H, tok, 2028);   // 2027 is not year-closed
        L4.Is(HttpStatusCode.UnprocessableEntity, "period.year_order", r);
        Assert.Equal("ปิดปีบัญชี 2571 ไม่ได้ ปีบัญชี 2570 ยังไม่ได้ปิดบัญชีสิ้นปี ทางออก: ปิดปีบัญชี 2570 ก่อน", L4.Detail(r));
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, tok, 2027)).Status);
        Assert.Equal(HttpStatusCode.OK, (await L5.CloseYear(H, tok, 2028)).Status);
    }
}
