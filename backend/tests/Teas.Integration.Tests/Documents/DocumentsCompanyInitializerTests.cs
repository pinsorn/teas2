using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Documents;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Integration.Tests.Harness;
using Teas.Migrator;

namespace Teas.Integration.Tests.Documents;

// SP4.2 D1 (spec 4.15, 12): DocumentsCompanyInitializer (Order 200) inside CompanyFactory, and the seed-documents verb.
public sealed class DocumentsCompanyInitializerTests : IAsyncLifetime
{
    DbClone _db = null!;
    public async Task InitializeAsync() => _db = await TestDb.CloneAsync();
    public async Task DisposeAsync() => await _db.DisposeAsync();

    static readonly FakeTimeProvider Clock = new(DateTimeOffset.Parse("2026-12-10T03:00:00Z"));

    // the types with a doc.<T>.approve right, typed here so a change of the catalog is seen
    static readonly string[] Approvable = ["BL", "CN", "DN", "DO", "EX", "IV", "JV", "PB", "PCN", "PDN", "PO", "PV", "QT", "RC", "SO", "TI"];

    TeasDbContext NewContext(TenantScope scope)
    {
        var options = new DbContextOptionsBuilder<TeasDbContext>();
        TeasDbContext.Configure(options, _db.AppCs);
        options.AddInterceptors(new TenantInterceptor(scope));
        return new TeasDbContext(options.Options);
    }

    async Task<Guid> NewAdminAsync() => await _db.AsAppAsync(ScopeState.None, async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("INSERT INTO teas.users (email, display_name) VALUES (@e, 'Founder') RETURNING id", c, t);
        cmd.Parameters.AddWithValue("e", $"f-{Guid.NewGuid()}@example.test");
        return (Guid)(await cmd.ExecuteScalarAsync())!;
    }, commit: true);

    Task<long> CountAsync(string table, Guid company, string? and = null) =>
        PlatformTestHost.CountAsync(_db, table, $"company_id = '{company}'" + (and is null ? "" : " AND " + and));

    sealed class Thrower : ICompanyInitializer
    {
        public int Order => 300;
        public Task InitAsync(Guid companyId, CancellationToken ct) => throw new InvalidOperationException("an initializer failed");
    }

    // ---- the registration

    [Fact]
    public void TheProductionContainerRegistersBothInitializers()
    {
        var services = new ServiceCollection().AddTeasData("Host=localhost");
        var impls = services.Where(d => d.ServiceType == typeof(ICompanyInitializer)).Select(d => d.ImplementationType).ToList();
        Assert.Contains(typeof(LedgerCompanyInitializer), impls);
        Assert.Contains(typeof(DocumentsCompanyInitializer), impls);
        Assert.Equal(Approvable, DocumentsSeed.ApprovableTypes);
    }

    // ---- CompanyFactory + the seam

    [Fact]
    public async Task CompanyFactoryGivesAFreshCompanyOneApprovalRulePerApprovableTypeAndTheTolerance()
    {
        var admin = await NewAdminAsync();
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        // registered out of order on purpose: documents (200) needs nothing from the ledger, but both must run in Order inside the one transaction
        var company = await new CompanyFactory(ctx, scope, [new DocumentsCompanyInitializer(ctx), new LedgerCompanyInitializer(ctx, Clock)]).CreateAsync("บริษัท ใหม่ จำกัด", admin);

        Assert.Equal(Approvable.Length, await CountAsync("approval_rules", company));
        foreach (var type in Approvable)
            Assert.Equal(1, await CountAsync("approval_rules", company, $"doc_type = '{type}' AND NOT enabled AND min_amount IS NULL AND self_approval AND version = 1"));
        // P-09 / D-F22: 1.00 and 100.00, not the 0.00 the first draft of the spec seeded
        Assert.Equal(1, await CountAsync("settlement_tolerance", company, "rounding = 1.00 AND small_write_off = 100.00 AND version = 1"));
        Assert.Equal(1, await CountAsync("settlement_tolerance", company));
        Assert.Equal(69, await CountAsync("accounts", company));   // the ledger's rows are still there
        Assert.Equal(0, await CountAsync("documents", company));
        Assert.Equal(0, await CountAsync("numbering_configs", company));   // counters and configs are created at first use
        Assert.Equal(0, await CountAsync("series_counters", company));
    }

    [Fact]
    public async Task AnInitializerThatThrowsAfterTheDocumentsOneLeavesNoCompanyAndNoRows()
    {
        var admin = await NewAdminAsync();
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        var e = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CompanyFactory(ctx, scope, [new Thrower(), new DocumentsCompanyInitializer(ctx)]).CreateAsync("บริษัท ล้ม จำกัด", admin));   // documents (200) ran before the thrower (300)
        Assert.Equal("an initializer failed", e.Message);
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "companies"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "approval_rules"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "settlement_tolerance"));
    }

    // Without the new company's scope the insert fails WITH CHECK (42501), it does not silently insert nothing.
    [Fact]
    public async Task TheInitializerRunWithoutTheNewCompanysScopeFailsWithCheck()
    {
        var company = Guid.NewGuid();
        foreach (var scopeOf in new Func<TenantScope, IDisposable?>[] { _ => null, s => s.Enter(Guid.NewGuid(), null) })
        {
            var scope = new TenantScope();
            var ctx = NewContext(scope);
            using var _ = scopeOf(scope);
            await using var tx = await ctx.Database.BeginTransactionAsync();
            var e = await Assert.ThrowsAsync<PostgresException>(() => new DocumentsCompanyInitializer(ctx).InitAsync(company, default));
            Assert.Equal("42501", e.SqlState);
        }
    }

    // ---- seed-documents

    [Fact]
    public async Task SeedDocumentsAllMissingSeedsEachCompanyOnceAndASecondRunInsertsNothing()
    {
        Guid a = await PlatformTestHost.NewCompanyAsync(_db), b = await PlatformTestHost.NewCompanyAsync(_db);   // made as the old superuser seed did: no documents rows
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "approval_rules"));

        var first = new StringWriter();
        Assert.Equal(0, await DocumentsCatalog.SeedAsync(["--all-missing"], _db.MigratorCs, first, TextWriter.Null));
        Assert.Contains("2 seeded, 0 skipped", first.ToString());
        Assert.Contains("approval rules 16, settlement tolerance 1", first.ToString());
        foreach (var company in new[] { a, b })
        {
            Assert.Equal(16, await CountAsync("approval_rules", company, "NOT enabled AND self_approval"));
            Assert.Equal(1, await CountAsync("settlement_tolerance", company, "rounding = 1.00 AND small_write_off = 100.00"));
        }

        // an operator's later edit is not overwritten by a re-run
        await _db.AsAppAsync(new ScopeState(a, null, false), async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("UPDATE teas.approval_rules SET enabled = true, min_amount = 500, version = 2 WHERE doc_type = 'JV'; UPDATE teas.settlement_tolerance SET rounding = 2.00, version = 2", c, t);
            await cmd.ExecuteNonQueryAsync();
            return 0;
        }, commit: true);

        var second = new StringWriter();
        Assert.Equal(0, await DocumentsCatalog.SeedAsync(["--all-missing"], _db.MigratorCs, second, TextWriter.Null));
        Assert.Contains("0 seeded, 2 skipped", second.ToString());
        Assert.Equal(32, await PlatformTestHost.CountAsync(_db, "approval_rules"));
        Assert.Equal(2, await PlatformTestHost.CountAsync(_db, "settlement_tolerance"));
        Assert.Equal(1, await CountAsync("approval_rules", a, "doc_type = 'JV' AND enabled AND min_amount = 500 AND version = 2"));
        Assert.Equal(1, await CountAsync("settlement_tolerance", a, "rounding = 2.00 AND small_write_off = 100.00 AND version = 2"));
    }

    [Fact]
    public async Task SeedDocumentsCompanyTakesOnlyThatCompanyAndRefusesAnUnknownOrMissingTarget()
    {
        Guid a = await PlatformTestHost.NewCompanyAsync(_db), b = await PlatformTestHost.NewCompanyAsync(_db);
        Assert.Equal(0, await DocumentsCatalog.SeedAsync(["--company", a.ToString()], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(16, await CountAsync("approval_rules", a));
        Assert.Equal(0, await CountAsync("approval_rules", b));
        Assert.Equal(0, await CountAsync("settlement_tolerance", b));
        var error = new StringWriter();
        Assert.Equal(1, await DocumentsCatalog.SeedAsync(["--company", Guid.NewGuid().ToString()], _db.MigratorCs, TextWriter.Null, error));
        Assert.Contains("no company", error.ToString());
        Assert.Equal(2, await DocumentsCatalog.SeedAsync([], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(2, await DocumentsCatalog.SeedAsync(["--all-missing", "--company", a.ToString()], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(2, await DocumentsCatalog.SeedAsync(["--company", "not-a-guid"], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(16, await PlatformTestHost.CountAsync(_db, "approval_rules"));
    }
}
