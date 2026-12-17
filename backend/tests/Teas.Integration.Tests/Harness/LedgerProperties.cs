using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.Integration.Tests.Harness;

/// <summary>SP4.1 L2: one company with the thai-sme chart on its own cloned database, and a way to run the kernel exactly as a command does (own scope, own transaction, COMMIT before the scope is disposed).</summary>
public sealed class LedgerHost : IAsyncDisposable
{
    public DbClone Db { get; private set; } = null!;
    public Guid Company { get; private set; }
    public Guid Admin { get; private set; }
    public FakeTimeProvider Clock { get; } = new(DateTimeOffset.Parse("2026-12-10T03:00:00Z"));   // 2026-12-10 10:00 in Thailand

    public static async Task<LedgerHost> CreateAsync()
    {
        var h = new LedgerHost { Db = await TestDb.CloneAsync() };
        h.Admin = await h.Db.AsAppAsync(ScopeState.None, async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("INSERT INTO teas.users (email, display_name) VALUES (@e, 'Founder') RETURNING id", c, t);
            cmd.Parameters.AddWithValue("e", $"f-{Guid.NewGuid()}@example.test");
            return (Guid)(await cmd.ExecuteScalarAsync())!;
        }, commit: true);
        h.Company = await h.NewCompanyAsync();
        return h;
    }

    /// <summary>Another company with the full chart (same clock), for cross-company checks.</summary>
    public async Task<Guid> NewCompanyAsync()
    {
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        return await new CompanyFactory(ctx, scope, [new LedgerCompanyInitializer(ctx, Clock)]).CreateAsync("บริษัท ทดสอบ จำกัด", Admin);
    }

    public TeasDbContext NewContext(TenantScope scope)
    {
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, Db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        return new TeasDbContext(options.Options);
    }

    /// <summary>One command: Enter(company), BEGIN, the work, COMMIT (before the scope goes), like a request. An exception rolls back.</summary>
    public T Run<T>(Func<SyncKernel, T> work, Guid? company = null, IPlacementFloor[]? floors = null, TimeProvider? clock = null, bool commit = true) =>
        Run((kernel, _) => work(kernel), company, floors, clock, commit);

    public T Run<T>(Func<SyncKernel, TeasDbContext, T> work, Guid? company = null, IPlacementFloor[]? floors = null, TimeProvider? clock = null, bool commit = true)
    {
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        using var _ = scope.Enter(company ?? Company, Admin);
        using var tx = ctx.Database.BeginTransaction();
        var c = clock ?? Clock;
        var result = work(new SyncKernel(new LedgerKernel(ctx, scope, c, new PostingResolver(ctx), new PeriodGate(ctx, c, floors ?? []))), ctx);
        if (commit) tx.Commit();
        return result;
    }

    /// <summary>Raw SQL as teas_app under the company's scope, committed (test seeding: the close commands arrive in L5, so closed months and years are seeded here).</summary>
    public Task<T> SqlAsync<T>(Func<NpgsqlConnection, NpgsqlTransaction, Task<T>> work, Guid? company = null, bool commit = true) =>
        Db.AsAppAsync(new ScopeState(company ?? Company, Admin, false), work, commit);

    public Task ExecAsync(string sql, params (string, object)[] ps) => SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("c", Company);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        return await cmd.ExecuteNonQueryAsync();
    });

    public Task<T> ScalarAsync<T>(string sql, params (string, object)[] ps) => SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("c", Company);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        return (T)(await cmd.ExecuteScalarAsync())!;
    }, commit: false);

    public Task CloseMonthAsync(string month, DateTimeOffset? at = null) =>
        ExecAsync("UPDATE teas.periods SET status = 'closed', closed_at = @at, closed_by = '{}' WHERE company_id = @c AND month = @m", ("m", month), ("at", at ?? Clock.GetUtcNow()));

    /// <summary>A live year close for <paramref name="year"/>: its empty closing entry through the kernel, then the year_closes row (the L5 command does the same).</summary>
    public async Task<Guid> CloseYearAsync(int year)
    {
        var entry = Run(k => k.Post(new PostingIntent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), EntryKind.Original, new BusinessDate(new DateOnly(year, 12, 31)),
            Placement.YearClose, null, ManualScope.None, []))).EntryId;
        await ExecAsync("INSERT INTO teas.year_closes (company_id, year, date, net, entry_id, closed_by) VALUES (@c, @y, @d, 0, @e, '{}')",
            ("y", year), ("d", new DateOnly(year, 12, 31)), ("e", entry));
        return entry;
    }

    public async Task<Guid> NewPartyAsync(string name = "ลูกค้า ก")
    {
        var id = Guid.NewGuid();
        await ExecAsync("INSERT INTO teas.parties (company_id, id, kind, code, name, vat_status, entity_kind) VALUES (@c, @i, 'customer', @k, @n, 'unknown', 'individual')", ("i", id), ("k", "C-" + id.ToString("N")[..8]), ("n", name));
        return id;
    }

    public async ValueTask DisposeAsync() => await Db.DisposeAsync();

    // ---- intents

    public static BusinessDate D(string iso) => new(DateOnly.ParseExact(iso, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    public static readonly ResolveContext NoCtx = new();

    public static PostingIntent Intent(string date, Placement placement, EntryKind kind = EntryKind.Original, Guid? source = null, ManualScope manual = ManualScope.None, params IntentLine[] lines) =>
        new(new PostingSource(SourceKind.Test, source ?? Guid.NewGuid()), kind, D(date), placement, null, manual, lines);

    /// <summary>A plain balanced pair on two postable accounts nobody owns: Dr 5110 / Cr 4200 (neither is an item control account).</summary>
    public static PostingIntent Simple(string date, Placement placement, long satang = 10000, Guid? source = null, EntryKind kind = EntryKind.Original) =>
        Intent(date, placement, kind, source, ManualScope.None, new AccountLine("5110", satang, 0, "test dr"), new AccountLine("4200", 0, satang, "test cr"));
}

/// <summary>The kernel as a blocking call, so a test reads like the command it checks; the async kernel is what runs underneath.</summary>
public sealed class SyncKernel(ILedgerKernel kernel)
{
    public PostedEntry Post(PostingIntent i) => kernel.PostAsync(i, CancellationToken.None).GetAwaiter().GetResult();
    public JournalEntryPreview Preview(PostingIntent i) => PreviewFull(i).Entry;
    public PostingPreview PreviewFull(PostingIntent i) => kernel.PreviewAsync(i, CancellationToken.None).GetAwaiter().GetResult();
    public PostedEntry Reverse(Guid id, ReversalWhen when) => kernel.ReverseAsync(id, when, CancellationToken.None).GetAwaiter().GetResult();
}

/// <summary>The property-test harness (spec 6): what later modules' ties read. Every method reads as teas_app under the company's scope.</summary>
public static class LedgerProperties
{
    static Task<T> Scalar<T>(LedgerHost h, Guid company, string sql, params (string, object)[] ps) => h.SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("c", company);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        return (T)(await cmd.ExecuteScalarAsync())!;
    }, company, commit: false);

    /// <summary>Σ(debit − credit) of the account over every entry whose source_kind is NOT in <paramref name="excludeSourceKinds"/> (L-F4: a document tie subtracts what 'opening' posted).</summary>
    public static Task<decimal> GlBySource(LedgerHost h, Guid company, string accountCode, params string[] excludeSourceKinds) => Scalar<decimal>(h, company, """
        SELECT coalesce(sum(l.debit - l.credit), 0) FROM teas.journal_lines l JOIN teas.journal_entries e ON e.company_id = l.company_id AND e.id = l.entry_id
        WHERE l.company_id = @c AND l.account_code = @a AND NOT (e.source_kind = ANY(@x))
        """, ("a", accountCode), ("x", excludeSourceKinds));

    /// <summary>L-F6: the item control accounts = the keyless default rule's account of each item role, plus accounts whose control_role is an item role.</summary>
    public static async Task<IReadOnlyList<string>> ControlAccounts(LedgerHost h, Guid company) => await h.SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT a.code FROM teas.accounts a WHERE a.company_id = @c AND (a.control_role = ANY(@r)
              OR a.id IN (SELECT account_id FROM teas.posting_rules WHERE company_id = @c AND level = 'default' AND key IS NULL AND role = ANY(@r))) ORDER BY a.code
            """, c, t);
        cmd.Parameters.AddWithValue("c", company);
        cmd.Parameters.AddWithValue("r", ControlRoles.Item.Select(x => x.ToString()).ToArray());
        var list = new List<string>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(r.GetString(0));
        return list;
    }, company, commit: false);

    /// <summary>The balance (debit − credit) of the lines tagged with an open item.</summary>
    public static Task<decimal> TaggedBalance(LedgerHost h, Guid company, Guid openItemId) =>
        Scalar<decimal>(h, company, "SELECT coalesce(sum(debit - credit), 0) FROM teas.journal_lines WHERE company_id = @c AND open_item_id = @o", ("o", openItemId));
}
