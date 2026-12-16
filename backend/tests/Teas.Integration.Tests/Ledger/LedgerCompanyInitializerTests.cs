using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Integration.Tests.Harness;
using Teas.Migrator;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L1 (spec 4.8, 4.10, 12): the template catalog row, the ICompanyInitializer seam inside CompanyFactory, and the seed-ledger verb.
public sealed class LedgerCompanyInitializerTests : IAsyncLifetime
{
    DbClone _db = null!;
    public async Task InitializeAsync() => _db = await TestDb.CloneAsync();
    public async Task DisposeAsync() => await _db.DisposeAsync();

    // 2026-12-31 20:00 UTC is 2027-01-01 03:00 in Thailand: the periods follow the BUSINESS year
    static readonly FakeTimeProvider Clock = new(DateTimeOffset.Parse("2026-12-31T20:00:00Z"));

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

    /// <summary>Every call builds its own scope and context, like a request does.</summary>
    Task<Guid> CreateAsync(Guid admin, params ICompanyInitializer[] initializers)
    {
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        return new CompanyFactory(ctx, scope, initializers).CreateAsync("บริษัท ทดสอบ จำกัด", admin);
    }

    static ICompanyInitializer Ledger(TeasDbContext ctx) => new LedgerCompanyInitializer(ctx, Clock);

    Task<long> CountAsync(string table, Guid company, string? and = null) =>
        PlatformTestHost.CountAsync(_db, table, $"company_id = '{company}'" + (and is null ? "" : " AND " + and));

    /// <summary>Counts the accounts visible to the creating transaction at the moment it runs.</summary>
    sealed class Probe(TeasDbContext ctx, int order) : ICompanyInitializer
    {
        public int Order { get; } = order;
        public long AccountsSeen = -1;
        public async Task InitAsync(Guid companyId, CancellationToken ct)
        {
            var tx = (NpgsqlTransaction)ctx.Database.CurrentTransaction!.GetDbTransaction();
            await using var cmd = new NpgsqlCommand("SELECT count(*) FROM teas.accounts", tx.Connection, tx);
            AccountsSeen = (long)(await cmd.ExecuteScalarAsync(ct))!;
        }
    }

    sealed class Thrower : ICompanyInitializer
    {
        public int Order => 200;
        public Task InitAsync(Guid companyId, CancellationToken ct) => throw new InvalidOperationException("an initializer failed");
    }

    // ---- the catalog row

    [Fact]
    public async Task TheTemplateIsOneGlobalRowWhoseHashIsTheFilesAndMigratingAgainChangesNothing()
    {
        var file = Path.Combine(Path.GetDirectoryName(RlsTests.AllowListPath())!, "Catalog", "ledger-template.thai-sme.v1.json");
        var expected = Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(file)));
        Assert.Equal(expected, LedgerCatalog.Sha256Hex);   // the embedded copy is the file
        async Task<(long rows, string? hash)> Row() => await _db.AsAppAsync(ScopeState.None, async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT count(*), max(encode(sha256, 'hex')) FROM teas.ledger_templates WHERE code = 'thai-sme' AND version = 1", c, t);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            return (r.GetInt64(0), r.IsDBNull(1) ? null : r.GetString(1));
        });
        Assert.Equal((1L, expected), await Row());
        await MigratorRunner.MigrateAsync(_db.MigratorCs);
        Assert.Equal((1L, expected), await Row());
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "ledger_templates"));
    }

    // ---- CompanyFactory + the seam

    [Fact]
    public async Task CompanyFactoryGivesAFreshCompanyTheTemplateRows()
    {
        var admin = await NewAdminAsync();
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        var company = await new CompanyFactory(ctx, scope, [Ledger(ctx)]).CreateAsync("บริษัท ใหม่ จำกัด", admin);

        Assert.Equal(69, await CountAsync("accounts", company));
        Assert.Equal(54, await CountAsync("posting_rules", company));
        Assert.Equal(37, await CountAsync("posting_rules", company, "level = 'default' AND key IS NULL"));
        Assert.Equal(9, await CountAsync("expense_categories", company));
        Assert.Equal(2, await CountAsync("dimension_types", company));
        Assert.Equal(5, await CountAsync("dimension_values", company));
        Assert.Equal(12, await CountAsync("periods", company, "month BETWEEN '2027-01' AND '2027-12' AND status = 'open' AND version = 1"));   // the business year, not 2026
        Assert.Equal(0, await CountAsync("journal_entries", company));
        // the chart is wired, not just counted
        Assert.Equal(8, await CountAsync("accounts", company, "parent_id IS NULL OR NOT postable"));   // eight headers: 1000 / 2000 / 3000 / 4000 / 5000 are tops, 1100 / 1200 / 2100 are headers under them
        Assert.Equal(1, await CountAsync("accounts", company, "code = '1110' AND parent_id = (SELECT id FROM teas.accounts p WHERE p.company_id = accounts.company_id AND p.code = '1100')"));
        Assert.Equal(1, await CountAsync("posting_rules", company, "level = 'category' AND key = 'rent' AND role = 'Expense' AND account_id = (SELECT id FROM teas.accounts a WHERE a.company_id = posting_rules.company_id AND a.code = '5110')"));
        Assert.Equal(1, await CountAsync("accounts", company, "code = '1181' AND control_role = 'PrepaidCit' AND sub_class = 'tax-asset'"));
        Assert.Equal(1, await CountAsync("company_members", company, "role_id = 'admin'"));   // the factory's own rows are still there
    }

    [Fact]
    public async Task InitializersRunInOrderAfterTheMemberInsertInsideTheCreatingTransaction()
    {
        var admin = await NewAdminAsync();
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        Probe before = new(ctx, 50), after = new(ctx, 150);
        // registered out of order on purpose; the ledger initializer is Order 100
        var company = await new CompanyFactory(ctx, scope, [after, Ledger(ctx), before]).CreateAsync("บริษัท ลำดับ จำกัด", admin);
        Assert.Equal(0, before.AccountsSeen);    // Order 50 ran first: nothing yet, and it SAW the uncommitted company row's scope without error
        Assert.Equal(69, after.AccountsSeen);    // Order 150 ran after the ledger's, in the same transaction (nothing was committed in between)
        Assert.Equal(69, await CountAsync("accounts", company));
    }

    [Fact]
    public async Task AnInitializerThatThrowsLeavesNoCompanyAndNoRows()
    {
        var admin = await NewAdminAsync();
        var companies = await PlatformTestHost.CountAsync(_db, "companies");
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        var e = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CompanyFactory(ctx, scope, [new Thrower(), Ledger(ctx)]).CreateAsync("บริษัท ล้ม จำกัด", admin));   // the ledger ran (100) before the thrower (200)
        Assert.Equal("an initializer failed", e.Message);
        Assert.Equal(companies, await PlatformTestHost.CountAsync(_db, "companies"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "accounts"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "periods"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "company_members"));
    }

    // An initializer that ran BEFORE Enter(newCompany) would fail WITH CHECK, not silently insert nothing: this is what makes the ordering observable.
    [Fact]
    public async Task AnInitializerRunWithoutTheNewCompanysScopeFailsWithCheck()
    {
        var company = Guid.NewGuid();
        foreach (var scopeOf in new Func<TenantScope, IDisposable?>[] { _ => null, s => s.Enter(Guid.NewGuid(), null) })   // no scope at all; another company's
        {
            var scope = new TenantScope();
            var ctx = NewContext(scope);
            using var _ = scopeOf(scope);
            await using var tx = await ctx.Database.BeginTransactionAsync();
            var e = await Assert.ThrowsAsync<PostgresException>(() => Ledger(ctx).InitAsync(company, default));
            Assert.Equal("42501", e.SqlState);
        }
    }

    [Fact]
    public async Task AMissingCatalogRowFailsTheCreationInsteadOfMakingAnEmptyChart()
    {
        var admin = await NewAdminAsync();
        await using (var m = await _db.OpenMigratorAsync())
        await using (var cmd = new NpgsqlCommand("DELETE FROM teas.ledger_templates", m))
            await cmd.ExecuteNonQueryAsync();
        var scope = new TenantScope();
        var ctx = NewContext(scope);
        var e = await Assert.ThrowsAsync<InvalidOperationException>(() => new CompanyFactory(ctx, scope, [Ledger(ctx)]).CreateAsync("บริษัท ไม่มีแบบ จำกัด", admin));
        Assert.Contains("thai-sme", e.Message);
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "companies"));
    }

    // ---- seed-ledger

    [Fact]
    public async Task SeedLedgerAllMissingSeedsEachCompanyOnceAndASecondRunInsertsNothing()
    {
        Guid a = await PlatformTestHost.NewCompanyAsync(_db), b = await PlatformTestHost.NewCompanyAsync(_db);   // made as the old superuser seed did: no ledger rows
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "accounts"));

        var first = new StringWriter();
        Assert.Equal(0, await LedgerCatalog.SeedAsync(["--all-missing"], _db.MigratorCs, first, TextWriter.Null));
        Assert.Contains("2 seeded, 0 skipped", first.ToString());
        Assert.Contains("accounts 69, posting rules 54, categories 9, dimension types 2, dimension values 5, periods 12", first.ToString());
        foreach (var company in new[] { a, b })
        {
            Assert.Equal(69, await CountAsync("accounts", company));
            Assert.Equal(54, await CountAsync("posting_rules", company));
            Assert.Equal(12, await CountAsync("periods", company));
        }

        var second = new StringWriter();
        Assert.Equal(0, await LedgerCatalog.SeedAsync(["--all-missing"], _db.MigratorCs, second, TextWriter.Null));
        Assert.Contains("0 seeded, 2 skipped", second.ToString());
        Assert.Equal(138, await PlatformTestHost.CountAsync(_db, "accounts"));
        Assert.Equal(108, await PlatformTestHost.CountAsync(_db, "posting_rules"));
    }

    [Fact]
    public async Task SeedLedgerCompanyTakesOnlyThatCompanyAndRefusesAnUnknownOrMissingTarget()
    {
        Guid a = await PlatformTestHost.NewCompanyAsync(_db), b = await PlatformTestHost.NewCompanyAsync(_db);
        Assert.Equal(0, await LedgerCatalog.SeedAsync(["--company", a.ToString()], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(69, await CountAsync("accounts", a));
        Assert.Equal(0, await CountAsync("accounts", b));
        var error = new StringWriter();
        Assert.Equal(1, await LedgerCatalog.SeedAsync(["--company", Guid.NewGuid().ToString()], _db.MigratorCs, TextWriter.Null, error));
        Assert.Contains("no company", error.ToString());
        Assert.Equal(2, await LedgerCatalog.SeedAsync([], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(2, await LedgerCatalog.SeedAsync(["--all-missing", "--company", a.ToString()], _db.MigratorCs, TextWriter.Null, TextWriter.Null));
        Assert.Equal(69, await PlatformTestHost.CountAsync(_db, "accounts"));
    }

    // ---- review round 1

    [Fact]
    public async Task ATemplateWhoseHashChangedUnderTheSameVersionIsRefusedNotReplaced()
    {
        await using (var m = await _db.OpenMigratorAsync())
        await using (var cmd = new NpgsqlCommand("UPDATE teas.ledger_templates SET sha256 = sha256('other') WHERE code = 'thai-sme'", m))
            await cmd.ExecuteNonQueryAsync();
        var e = await Assert.ThrowsAsync<InvalidOperationException>(() => LedgerCatalog.SyncAsync(_db.MigratorCs));
        Assert.Contains("version", e.Message);
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "ledger_templates", "sha256 = sha256('other')"));   // untouched
    }

    // the business year is the database clock at UTC+7, whatever the session TimeZone says
    [Theory]
    [InlineData("2026-12-31T12:00:00Z", 2026)]   // 19:00 in Thailand
    [InlineData("2026-12-31T17:00:00Z", 2027)]   // 00:00 on 1 January in Thailand
    [InlineData("2027-01-01T00:00:00+07:00", 2027)]
    public void TheSeedYearIsTheThaiBusinessYear(string now, int year) =>
        Assert.Equal(year, LedgerCatalog.BusinessYear(DateTimeOffset.Parse(now)));
}
