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

// SP4.1 Task L2 BLIND acceptance tests. Written from docs/specs/SP4.1-ledger.md only (4.2-4.4, 4.6 locks, 4.9, 6), before reading any L2 implementation or test.
// Invariants: L-I1, L-I3, L-I7, L-I8, L-I22, L-I23, L-I26 (L-I30 is in Teas.Domain.Tests/Ledger/L2AcceptanceTests.cs).
// Everything is observed through the public kernel API (ILedgerKernel) and the stored rows, never through internals.
public sealed partial class L2AcceptanceTests : IAsyncLifetime
{
    DbClone _db = null!;
    public async Task InitializeAsync() => _db = await TestDb.CloneAsync();
    public async Task DisposeAsync() => await _db.DisposeAsync();

    // 2026-12-16 05:00 UTC = 12:00 in Thailand: business date 2026-12-16, business year 2026 (periods 2026-01 .. 2026-12 are created open).
    static readonly FakeTimeProvider Clock = new(DateTimeOffset.Parse("2026-12-16T05:00:00Z"));
    const string MirrorSuffix = " (กลับรายการ)";   // spec 4.3
    static readonly ResolveContext NoCtx = new();

    static ScopeState In(Guid company) => new(company, null, false);

    /// <summary>One command: Enter(company), BEGIN, kernel work, optional probe, COMMIT before the scope is disposed (spec 4.9).</summary>
    async Task<T> InKernel<T>(Guid company, Func<ILedgerKernel, Task<T>> work, TimeProvider? clock = null, Func<Task>? beforeCommit = null, bool commit = true, IPlacementFloor[]? floors = null)
    {
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, _db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        await using var ctx = new TeasDbContext(options.Options);
        using var entered = scope.Enter(company, null);
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var c = clock ?? Clock;
        var result = await work(new LedgerKernel(ctx, scope, c, new PostingResolver(ctx), new PeriodGate(ctx, c, floors ?? [])));
        if (beforeCommit is not null) await beforeCommit();
        if (commit) await tx.CommitAsync();
        return result;
    }

    Task<PostedEntry> Post(Guid co, PostingIntent i, TimeProvider? clock = null, IPlacementFloor[]? floors = null) => InKernel(co, k => k.PostAsync(i, default), clock, floors: floors);
    Task<PostedEntry> Reverse(Guid co, Guid entry, ReversalWhen when, TimeProvider? clock = null) => InKernel(co, k => k.ReverseAsync(entry, when, default), clock);
    static readonly FakeTimeProvider LaterClock = new(DateTimeOffset.Parse("2026-12-16T06:00:00Z"));   // after the default closed_at (05:30)

    sealed class TestFloor(BusinessDate? floor) : IPlacementFloor
    {
        public IReadOnlyCollection<string>? Seen;
        public Task<BusinessDate?> FloorAsync(Guid company, IReadOnlyCollection<string> accountCodes, CancellationToken ct) { Seen = accountCodes; return Task.FromResult(floor); }
    }

    static (ResolveContext ctx, string? docTypeKey) Ctx(string? item = null, string? category = null, string? assetClass = null, string? group = null, string? bank = null, bool docType = false) =>
        (new ResolveContext(docType ? DocType.IV : null, item, category, assetClass, group, bank), docType ? "IV" : null);

    // ================= company, setup and read helpers =================

    async Task<Guid> NewAdminAsync() => await _db.AsAppAsync(ScopeState.None, async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("INSERT INTO teas.users (email, display_name) VALUES (@e, 'Founder') RETURNING id", c, t);
        cmd.Parameters.AddWithValue("e", $"f-{Guid.NewGuid()}@example.test");
        return (Guid)(await cmd.ExecuteScalarAsync())!;
    }, commit: true);

    /// <summary>A real company with the template chart, rules and 2026 periods, made the way route 36 makes it.</summary>
    async Task<Guid> NewCompanyAsync()
    {
        var admin = await NewAdminAsync();
        var scope = new TenantScope();
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, _db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        var ctx = new TeasDbContext(options.Options);
        return await new CompanyFactory(ctx, scope, [new LedgerCompanyInitializer(ctx, Clock)]).CreateAsync("บริษัท ทดสอบ จำกัด", admin);
    }

    /// <summary>Setup SQL as the owner under the company's scope (FORCE RLS applies); committed.</summary>
    async Task Setup(Guid co, string sql, params (string, object)[] ps)
    {
        await using var c = await _db.OpenMigratorAsync();
        await using var tx = await c.BeginTransactionAsync();
        await TenantScope.ApplyAsync(c, tx, In(co));
        await using var cmd = new NpgsqlCommand(sql, c, tx);
        cmd.Parameters.AddWithValue("c", co);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }

    async Task<List<object?[]>> Rows(Guid co, string sql, params (string, object)[] ps)
    {
        await using var c = await _db.OpenMigratorAsync();
        await using var tx = await c.BeginTransactionAsync();
        await TenantScope.ApplyAsync(c, tx, In(co));
        await using var cmd = new NpgsqlCommand(sql, c, tx);
        cmd.Parameters.AddWithValue("c", co);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        var list = new List<object?[]>();
        await using (var r = await cmd.ExecuteReaderAsync())
        {
            while (await r.ReadAsync())
            {
                var a = new object?[r.FieldCount];
                for (var i = 0; i < a.Length; i++) a[i] = r.IsDBNull(i) ? null : r.GetValue(i);
                list.Add(a);
            }
        }
        await tx.CommitAsync();
        return list;
    }

    async Task<T> Scalar<T>(Guid co, string sql, params (string, object)[] ps) => (T)(await Rows(co, sql, ps))[0][0]!;

    Task<long> EntryCount(Guid co) => PlatformTestHost.CountAsync(_db, "journal_entries", $"company_id = '{co}'");
    Task<long> LineCount(Guid co) => PlatformTestHost.CountAsync(_db, "journal_lines", $"company_id = '{co}'");

    sealed record Ent(Guid Id, string SourceKind, Guid SourceId, int Seq, string Kind, string Date, DateTimeOffset PostedAt, string Placement, int LineCount, bool Late, int? Revision, Guid? Reverses);
    sealed record Ln(int No, string Code, long Dr, long Cr, string Rule, string? Role, string? RuleLevel, string? RuleKey, Guid? PartyId, string? PartyName, Guid? OpenItem, string? SourceLine, string Dims);

    async Task<Ent> Entry(Guid co, Guid id)
    {
        var r = (await Rows(co, "SELECT id, source_kind, source_id, seq, kind, date::text, posted_at, placement, line_count, late, revision, reverses_entry_id FROM teas.journal_entries WHERE company_id = @c AND id = @e", ("e", id)))[0];
        return new((Guid)r[0]!, (string)r[1]!, (Guid)r[2]!, (int)r[3]!, (string)r[4]!, (string)r[5]!, new DateTimeOffset((DateTime)r[6]!), (string)r[7]!, (int)r[8]!, (bool)r[9]!, (int?)r[10], (Guid?)r[11]);
    }

    async Task<List<Ln>> Lines(Guid co, Guid entry) =>
        (await Rows(co, "SELECT line_no, account_code, debit, credit, rule, role, rule_level, rule_key, party_id, party_name, open_item_id, source_line_id, dimensions::text FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e ORDER BY line_no", ("e", entry)))
        .Select(r => new Ln((int)r[0]!, (string)r[1]!, (long)((decimal)r[2]! * 100), (long)((decimal)r[3]! * 100), (string)r[4]!, (string?)r[5], (string?)r[6], (string?)r[7], (Guid?)r[8], (string?)r[9], (Guid?)r[10], (string?)r[11], (string)r[12]!)).ToList();

    async Task<List<Guid>> EntriesOfSource(Guid co, Guid source) =>
        (await Rows(co, "SELECT id FROM teas.journal_entries WHERE company_id = @c AND source_id = @s ORDER BY seq", ("s", source))).Select(r => (Guid)r[0]!).ToList();

    Task CloseMonth(Guid co, string month, string closedAt = "2026-12-16T05:30:00Z") =>
        Setup(co, "UPDATE teas.periods SET status = 'closed', closed_at = @t, closed_by = '{}'::jsonb WHERE company_id = @c AND month = @m", ("m", month), ("t", DateTimeOffset.Parse(closedAt)));

    /// <summary>A real year close for the test: an empty YearClose entry (allowed, 4.2 step 5) and the live year_closes row that points at it.</summary>
    async Task CloseYear(Guid co, int year)
    {
        var e = await Post(co, Intent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), $"{year}-12-31", Placement.YearClose, [], kind: EntryKind.Original));
        await Setup(co, "INSERT INTO teas.year_closes (company_id, year, date, net, entry_id, closed_by) VALUES (@c, @y, @d, 0, @e, '{}'::jsonb)", ("y", year), ("d", new DateOnly(year, 12, 31)), ("e", e.EntryId));
    }

    // ================= intent builders (4.2 code block, exactly) =================

    static PostingSource Src(Guid? id = null) => new(SourceKind.Test, id ?? Guid.NewGuid());

    static PostingIntent Intent(PostingSource s, string date, Placement p, IEnumerable<IntentLine> lines, ManualScope m = ManualScope.None, EntryKind kind = EntryKind.Original, int? revision = null) =>
        new(s, kind, new BusinessDate(DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture)), p, revision, m, lines.ToList());

    static AccountLine A(string code, long dr, long cr, string rule = "test", Guid? party = null, Guid? oi = null, Dictionary<string, string>? dims = null, string? sl = null) =>
        new(code, dr, cr, rule, party, oi, dims, sl, null);

    static RoleLine R(AccountingRole role, long dr, long cr, ResolveContext? ctx = null, Guid? party = null, Guid? oi = null, string? sl = null, Dictionary<string, string>? dims = null) =>
        new(role, dr, cr, ctx ?? NoCtx, party, oi, dims, sl);

    /// <summary>Dr rent expense / Cr cash, 100.00 each: two ordinary accounts of the template, no tags needed.</summary>
    static IntentLine[] Pair(long satang = 10000) => [A("5110", satang, 0), A("1110", 0, satang)];

    Task<PostedEntry> PostPair(Guid co, string date, Placement p, PostingSource? s = null) => Post(co, Intent(s ?? Src(), date, p, Pair()));

    static async Task<TeasException> Refused(Func<Task> f) => await Assert.ThrowsAsync<TeasException>(f);

    static void AssertRefused(TeasException e, string code, int status)
    {
        Assert.Equal(code, e.Code);
        Assert.Equal(status, e.Status);
    }

    async Task<Guid> NewPartyAsync(Guid co, string name = "ลูกค้า ทดสอบ")
    {
        var code = "P-" + Guid.NewGuid().ToString("N")[..8];
        return await Scalar<Guid>(co, "INSERT INTO teas.parties (company_id, kind, code, name, vat_status, entity_kind) VALUES (@c, 'customer', @code, @n, 'unknown', 'individual') RETURNING id", ("code", code), ("n", name));
    }

    async Task<List<string>> PeerExpenseCodes(Guid co) =>
        (await Rows(co, "SELECT code FROM teas.accounts WHERE company_id = @c AND postable AND active AND control_role IS NULL AND class = (SELECT class FROM teas.accounts WHERE company_id = @c AND code = '5110') AND sub_class = (SELECT sub_class FROM teas.accounts WHERE company_id = @c AND code = '5110') AND code <> '5110' ORDER BY code"))
        .Select(r => (string)r[0]!).ToList();

    async Task<string> ControlAccountOf(Guid co, string role) =>
        await Scalar<string>(co, "SELECT a.code FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE r.company_id = @c AND r.level = 'default' AND r.key IS NULL AND r.role = @r", ("r", role));

    /// <summary>L-I7 as written in spec 6: every strict / late entry dated in a closed month was posted at or before that month's closed_at.</summary>
    async Task<long> L7Violations(Guid co) => await Scalar<long>(co, """
        SELECT count(*) FROM teas.journal_entries e JOIN teas.periods p ON p.company_id = e.company_id AND p.month = to_char(e.date, 'YYYY-MM')
        WHERE e.company_id = @c AND p.status = 'closed' AND e.placement IN ('strict', 'late') AND e.posted_at > p.closed_at
        """);

}
