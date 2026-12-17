using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Rights;
using Teas.Api.Routing;
using Teas.Api.Startup;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

/// <summary>Test initializer (Order 300, after the ledger's): can fail, or hold the creating transaction open so a duplicate has to wait on the company's primary key.</summary>
sealed class GateInitializer : ICompanyInitializer
{
    public int Order => 300;
    public volatile bool Throw;
    public volatile int DelayMs;
    public async Task InitAsync(Guid companyId, CancellationToken ct)
    {
        if (Throw) throw new InvalidOperationException("test initializer failed");
        if (DelayMs > 0) await Task.Delay(DelayMs, ct);
    }
}

/// <summary>Makes every POST /internal/v1/companies wait for its twin at the very start of the pipeline.</summary>
sealed class CompanyRaceStartup(AsyncBarrier barrier) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (ctx, nx) =>
        {
            if (ctx.Request.Method == "POST" && ctx.Request.Path.Value == "/internal/v1/companies") await barrier.ArriveAsync();
            await nx();
        });
        next(app);
    };
}

/// <summary>An agent actor in front of the REAL pipeline (the AgentHook pattern of MeAndCompanyTests): header x-test-agent = owner user id, company id.</summary>
sealed class AgentHook : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (http, go) =>
        {
            if (!http.Request.Headers.TryGetValue("x-test-agent", out var v)) { await go(); return; }
            var parts = v.ToString().Split(',');
            var sp = http.RequestServices;
            var audit = sp.GetRequiredService<AuditContext>();
            audit.Actor = new AuditActor("agent", parts[2], "Agent", parts[0], "Owner");
            audit.Client = "api";
            sp.GetRequiredService<ActorScopes>().Values = ["party.read"];
            using var _ = sp.GetRequiredService<TenantScope>().Enter(Guid.Parse(parts[1]), Guid.Parse(parts[0]));
            await go();
        });
        next(app);
    };
}

// SP4.1 L8 (spec 4.10, 4.10a, 5.3 route 36, 12): a company is created through the API by any signed-in user, who becomes its admin; no superuser seed.
public sealed class CompanyCreateTests(AuthFixture fx) : IClassFixture<AuthFixture>
{
    AuthHost H => fx.Host;
    static NpgsqlParameter P(string n, object? v) => P8.P(n, v);
    const string Secret = "0123456789abcdef0123456789abcdef";   // PlatformTestHost's BFF secret

    static Dictionary<string, object?> Body(string name = "บริษัท ใหม่ จำกัด") => new()
    {
        ["legalNameTh"] = name, ["taxId"] = P8.Tin("010556905678"), ["branchCode"] = "00000", ["address"] = "1 ถ.สุขุมวิท กรุงเทพฯ",
        ["vatRegistered"] = true, ["fiscalYearStartMonth"] = 1, ["template"] = "thai-sme",
    };

    static Dictionary<string, object?> With(string k, object? v) { var b = Body(); b[k] = v; return b; }

    static async Task<Res> SendAsync(HttpClient client, string token, object body, string? key)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/companies") { Content = JsonContent.Create(body) };
        req.Headers.Add("Cookie", $"{AuthHost.CookieName}={token}");
        if (key is not null) req.Headers.Add("Idempotency-Key", key);
        if (!client.DefaultRequestHeaders.Contains(BffSecretMiddleware.Header)) req.Headers.Add(BffSecretMiddleware.Header, Secret);
        using var message = await client.SendAsync(req);
        return new Res(message, await message.Content.ReadAsStringAsync());
    }

    Task<Res> Create(string token, object body, string? key) => SendAsync(H.Client, token, body, key);

    static string NewKey() => Guid.NewGuid().ToString();

    async Task<(TestUser User, string Token)> SignedInAsync()
    {
        var u = await H.CreateUserAsync();
        return (u, await H.LoginAsync(u));
    }

    Task<long> Count(string sql, params NpgsqlParameter[] ps) => H.ScalarAsync<long>(sql, ps);

    /// <summary>Every row the command can write, counted over the whole clone (system scope): the "nothing written" check.</summary>
    async Task<long[]> Snapshot() =>
    [
        await Count("SELECT count(*) FROM teas.companies"), await Count("SELECT count(*) FROM teas.company_members"), await Count("SELECT count(*) FROM teas.audit_log WHERE command = 'company.create'"),
        await Count("SELECT count(*) FROM teas.idempotency_records"), await Count("SELECT count(*) FROM teas.accounts"), await Count("SELECT count(*) FROM teas.periods"),
    ];

    static Guid IdOf(Res r) => Guid.Parse(r.Json.GetProperty("companyId").GetString()!);

    static void Is(HttpStatusCode status, string? code, Res r) => Assert.True((status, code) == (r.Status, r.Code), $"expected {status} {code}, got {r.Status} {r.Raw}");

    WebApplicationFactory<Program> WithHost(Action<IServiceCollection> services) => H.Factory.WithWebHostBuilder(b => b.ConfigureServices(services));

    // ---------------------------------------------------------------- the happy path

    [Fact]
    public async Task AUserWithNoMembershipCreatesACompanyAndBecomesItsAdmin_WithTheTemplateRowsOneAuditRowAndOneIdempotencyRow()
    {
        var (user, token) = await SignedInAsync();
        var key = NewKey();
        var r = await Create(token, Body(), key);
        Assert.True(r.Status == HttpStatusCode.Created, r.Raw);
        var id = IdOf(r);
        Assert.Equal(CompanyCreate.CompanyIdFor(user.Id, Guid.Parse(key)), id);

        var me = await H.Get("/me", token);
        var membership = me.Json.GetProperty("memberships").EnumerateArray().Single(m => m.GetProperty("companyId").GetString() == id.ToString());
        Assert.Equal("admin", membership.GetProperty("roleId").GetString());
        Assert.Equal("บริษัท ใหม่ จำกัด", membership.GetProperty("companyName").GetString());

        long Rows(string table) => Count($"SELECT count(*) FROM teas.{table} WHERE company_id = @c", P("c", id)).GetAwaiter().GetResult();
        Assert.Equal((69, 54, 9, 2, 5, 12, 1), (Rows("accounts"), Rows("posting_rules"), Rows("expense_categories"), Rows("dimension_types"), Rows("dimension_values"), Rows("periods"), Rows("company_members")));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.companies WHERE id = @c AND name = 'บริษัท ใหม่ จำกัด' AND vat_registered AND fiscal_year_start_month = 1 AND branch_code = '00000'", P("c", id)));
        Assert.Equal(1, await P8.AuditCount(H, id, "company.create"));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND command = 'company.create' AND result = 'ok' AND actor_id = @u AND idempotency_key = @k::text", P("c", id), P("u", user.Id.ToString()), P("k", key)));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.idempotency_records WHERE company_id = @c AND actor_id = @u AND key = @k AND status_code = 201", P("c", id), P("u", user.Id), P("k", Guid.Parse(key))));
    }

    [Fact]
    public async Task TheSameKeyAndBodyReplaysTheFirstBodyByteForByte_AndWritesNothing()
    {
        var (_, token) = await SignedInAsync();
        var key = NewKey();
        var first = await Create(token, Body(), key);
        Assert.Equal(HttpStatusCode.Created, first.Status);
        var before = await Snapshot();
        var again = await Create(token, Body(), key);
        Assert.Equal(HttpStatusCode.Created, again.Status);
        Assert.Equal(first.Raw, again.Raw);
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task TheSameKeyWithAnotherBodyIs422KeyReused_AndWritesNothing()
    {
        var (_, token) = await SignedInAsync();
        var key = NewKey();
        Assert.Equal(HttpStatusCode.Created, (await Create(token, Body(), key)).Status);
        var before = await Snapshot();
        Is((HttpStatusCode)422, "idempotency.key_reused", await Create(token, Body("บริษัท อื่น จำกัด"), key));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task TwoRequestsOnOneKeyAtTheSameTime_MakeOneCompanyAndAnswerTwoIdentical201s()
    {
        var (user, token) = await SignedInAsync();
        var gate = new GateInitializer { DelayMs = 800 };   // the first one holds the company's primary key while the second waits on it
        using var f = WithHost(s => { s.AddSingleton<ICompanyInitializer>(gate); s.AddSingleton<IStartupFilter>(new CompanyRaceStartup(new AsyncBarrier(2))); });
        var client = f.CreateClient();
        var key = NewKey();
        var both = await Task.WhenAll(SendAsync(client, token, Body(), key), SendAsync(client, token, Body(), key));
        Assert.All(both, r => Assert.True(r.Status == HttpStatusCode.Created, r.Raw));
        Assert.Equal(both[0].Raw, both[1].Raw);
        var id = IdOf(both[0]);
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.company_members WHERE user_id = @u", P("u", user.Id)));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.companies WHERE id = @c", P("c", id)));
        Assert.Equal(1, await P8.AuditCount(H, id, "company.create"));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.idempotency_records WHERE actor_id = @u", P("u", user.Id)));
        Assert.Equal(69, await Count("SELECT count(*) FROM teas.accounts WHERE company_id = @c", P("c", id)));
    }

    // ---------------------------------------------------------------- refusals

    [Fact]
    public async Task AMissingOrMalformedKeyIs400_BeforeAnythingIsWritten()
    {
        var (_, token) = await SignedInAsync();
        var before = await Snapshot();
        Is(HttpStatusCode.BadRequest, "idempotency.key_required", await Create(token, Body(), null));
        Is(HttpStatusCode.BadRequest, "idempotency.key_required", await Create(token, Body(), "not-a-uuid"));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task AnInvalidBodyUnderAUsedKeyIs422RecordInvalid_NotKeyReused_BecauseTheBodyIsValidatedBeforeAnyDatabaseAccess()
    {
        var (_, token) = await SignedInAsync();
        var key = NewKey();
        Assert.Equal(HttpStatusCode.Created, (await Create(token, Body(), key)).Status);
        var before = await Snapshot();
        Is((HttpStatusCode)422, "record.invalid", await Create(token, With("taxId", "1234567890123"), key));
        Is((HttpStatusCode)422, "company.fiscal_year_unsupported", await Create(token, With("fiscalYearStartMonth", 4), key));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task AFiscalYearThatIsNotJanuaryIs422Unsupported_AndWritesNothing()
    {
        var (_, token) = await SignedInAsync();
        var before = await Snapshot();
        Is((HttpStatusCode)422, "company.fiscal_year_unsupported", await Create(token, With("fiscalYearStartMonth", 4), NewKey()));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task ABadBodyIs422WithFieldErrors_AndWritesNothing()
    {
        var (_, token) = await SignedInAsync();
        var before = await Snapshot();
        var tin = await Create(token, With("taxId", "1234567890123"), NewKey());
        Is((HttpStatusCode)422, "record.invalid", tin);
        Assert.NotEmpty(tin.Json.GetProperty("fieldErrors").GetProperty("taxId").EnumerateArray());
        var many = await Create(token, new Dictionary<string, object?> { ["legalNameTh"] = " ", ["taxId"] = P8.Tin("010556905678"), ["branchCode"] = "12", ["address"] = "", ["vatRegistered"] = false, ["fiscalYearStartMonth"] = 1, ["template"] = "sme-th" }, NewKey());
        Is((HttpStatusCode)422, "record.invalid", many);
        var fields = many.Json.GetProperty("fieldErrors");
        foreach (var f in new[] { "legalNameTh", "branchCode", "address", "template" }) Assert.True(fields.TryGetProperty(f, out _), f + " in " + many.Raw);
        var noVat = Body();
        noVat.Remove("vatRegistered");
        Is((HttpStatusCode)422, "record.invalid", await Create(token, noVat, NewKey()));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task AMemberOfOneCompanyCreatesAnother_TheFirstIsUntouchedAndTheSessionStaysOnIt()
    {
        var (a, admin, token, _) = await P8.AdminAsync(H);
        var activeBefore = (await H.Get("/me", token)).Json.GetProperty("activeCompanyId").GetString();
        Assert.Equal(a.ToString(), activeBefore);
        var auditBefore = await P8.AuditAll(H, a);
        var accountsBefore = await Count("SELECT count(*) FROM teas.accounts WHERE company_id = @c", P("c", a));
        var r = await Create(token, Body(), NewKey());
        Assert.True(r.Status == HttpStatusCode.Created, r.Raw);
        var b = IdOf(r);
        Assert.NotEqual(a, b);
        var me = await H.Get("/me", token);
        Assert.Equal(a.ToString(), me.Json.GetProperty("activeCompanyId").GetString());
        var ids = me.Json.GetProperty("memberships").EnumerateArray().Select(m => m.GetProperty("companyId").GetString()).ToList();
        Assert.Contains(a.ToString(), ids);
        Assert.Contains(b.ToString(), ids);
        Assert.Equal(auditBefore, await P8.AuditAll(H, a));
        Assert.Equal(accountsBefore, await Count("SELECT count(*) FROM teas.accounts WHERE company_id = @c", P("c", a)));
        Assert.Equal(1, await P8.AuditCount(H, b, "company.create"));
        Assert.Equal(0, await P8.AuditCount(H, a, "company.create"));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.company_members WHERE company_id = @c AND user_id = @u AND role_id = 'admin'", P("c", b), P("u", admin.Id)));
    }

    [Fact]
    public async Task AnAgentIsRefused403AgentForbiddenActionBeforeTheBody_WithOneRejectedRowInItsCompany()
    {
        using var f = WithHost(s => s.AddSingleton<IStartupFilter>(new AgentHook()));
        var (company, admin, _, _) = await P8.AdminAsync(H);
        var agent = Guid.NewGuid();
        var before = await Snapshot();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/companies") { Content = new StringContent("{ this is not json", System.Text.Encoding.UTF8, "application/json") };
        req.Headers.Add("x-test-agent", $"{admin.Id},{company},{agent}");
        req.Headers.Add("Idempotency-Key", NewKey());
        var client = f.CreateClient();
        if (!client.DefaultRequestHeaders.Contains(BffSecretMiddleware.Header)) req.Headers.Add(BffSecretMiddleware.Header, Secret);
        using var m = await client.SendAsync(req);
        Is(HttpStatusCode.Forbidden, "agent.forbidden_action", new Res(m, await m.Content.ReadAsStringAsync()));   // 403, never the 422 of the bad body
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.audit_log WHERE company_id = @c AND result = 'rejected' AND actor_kind = 'agent' AND actor_id = @a AND command = 'company.create'", P("c", company), P("a", agent.ToString())));
        var after = await Snapshot();
        Assert.Equal(before.Where((_, i) => i != 2), after.Where((_, i) => i != 2));   // only the rejected audit row is new (index 2 counts company.create rows)
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.idempotency_records WHERE actor_id = @a", P("a", admin.Id)));
    }

    // ---------------------------------------------------------------- atomicity and retention

    [Fact]
    public async Task AnInitializerThatThrowsLeavesNoCompanyAndNoIdempotencyRow_AndTheSameKeyThenSucceeds()
    {
        var (user, token) = await SignedInAsync();
        var gate = new GateInitializer { Throw = true };
        using var f = WithHost(s => s.AddSingleton<ICompanyInitializer>(gate));
        var client = f.CreateClient();
        var key = NewKey();
        var id = CompanyCreate.CompanyIdFor(user.Id, Guid.Parse(key));
        var before = await Snapshot();
        var failed = await SendAsync(client, token, Body(), key);
        Assert.Equal(HttpStatusCode.InternalServerError, failed.Status);
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.companies WHERE id = @c", P("c", id)));
        Assert.Equal(0, await Count("SELECT count(*) FROM teas.idempotency_records WHERE actor_id = @u", P("u", user.Id)));
        Assert.Equal(before, await Snapshot());
        gate.Throw = false;
        var ok = await SendAsync(client, token, Body(), key);
        Assert.True(ok.Status == HttpStatusCode.Created, ok.Raw);
        Assert.Equal(id, IdOf(ok));
    }

    [Fact]
    public async Task AfterTheIdempotencyRowIsGone_TheSameKeyAnswers201WithTheSameCompanyId_AndWritesNothing()
    {
        var (user, token) = await SignedInAsync();
        var key = NewKey();
        var first = await Create(token, Body(), key);
        Assert.Equal(HttpStatusCode.Created, first.Status);
        await H.ExecAsync("DELETE FROM teas.idempotency_records WHERE actor_id = @u", new ScopeState(null, null, true), P("u", user.Id));   // the 7-day cleanup
        var before = await Snapshot();
        var again = await Create(token, Body(), key);
        Assert.True(again.Status == HttpStatusCode.Created, again.Raw);
        Assert.Equal(IdOf(first), IdOf(again));
        Assert.Equal(before, await Snapshot());
    }

    [Fact]
    public async Task CompanyFactoryCreateAsyncStillWorksAndStillGetsTheCounts()
    {
        var admin = await H.CreateUserAsync();
        using var scope = H.Factory.Services.CreateScope();
        var id = await scope.ServiceProvider.GetRequiredService<CompanyFactory>().CreateAsync("บริษัท โรงงาน จำกัด", admin.Id);
        Assert.Equal(69, await Count("SELECT count(*) FROM teas.accounts WHERE company_id = @c", P("c", id)));
        Assert.Equal(12, await Count("SELECT count(*) FROM teas.periods WHERE company_id = @c", P("c", id)));
        Assert.Equal(1, await Count("SELECT count(*) FROM teas.company_members WHERE company_id = @c AND user_id = @u AND role_id = 'admin'", P("c", id), P("u", admin.Id)));
    }
}
