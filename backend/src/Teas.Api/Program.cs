using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.RateLimiting;
using Npgsql;
using Teas.Api.Endpoints;
using Teas.Api.Endpoints.Ledger;
using Teas.Api.Endpoints.Masters;
using Teas.Api.Machine;
using Teas.Api.OpenApi;
using Teas.Api.Problems;
using Teas.Api.Routing;
using Teas.Api.Startup;
using Teas.App;
using Teas.App.Platform.Auth;
using Teas.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTeasOpenApi().AddTeasProblems();
// A link token travels in the request path: the hosting "Request starting" line would write it, and at any level below None the hosting layer opens a
// log scope (RequestPath) that a scope-including provider prints on every line (SP3 S2, P10). None creates neither. The console never includes scopes.
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
builder.Logging.AddSimpleConsole(o => o.IncludeScopes = false);
// With the hosting logger silenced ASP.NET no longer creates the request Activity by itself (it did so only because that logger was enabled), and every audit row
// would get trace_id NULL (AuditTests failed on CI, which has no other subscriber). Listen to the hosting ActivitySource ourselves; no exporter, nothing is sent anywhere.
System.Diagnostics.ActivitySource.AddActivityListener(new System.Diagnostics.ActivityListener
{
    ShouldListenTo = s => s.Name == "Microsoft.AspNetCore",
    Sample = (ref System.Diagnostics.ActivityCreationOptions<System.Diagnostics.ActivityContext> _) => System.Diagnostics.ActivitySamplingResult.AllData,
});
// An expected failure (a TeasException: 401 / 404 / 429 ...) is not an Error log with a stack trace; a real 500 is logged by ProblemHandling.
builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware", LogLevel.None);

// SP3 4.4: TOTP secrets are encrypted with Data Protection (purpose teas.totp.v1); the key ring is on the volume TEAS_DP_KEYS_DIR, backed up apart from the database.
var dataProtection = builder.Services.AddDataProtection().SetApplicationName("teas");
if (!string.IsNullOrWhiteSpace(builder.Configuration["TEAS_DP_KEYS_DIR"])) dataProtection.PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration["TEAS_DP_KEYS_DIR"]!));
builder.Services.AddSingleton<ISecretProtector, DataProtectionSecretProtector>();

// SP3 4.4: 20 requests / minute per IP on /auth/* (TEAS_AUTH_RATE_LIMIT overrides the number; tests only). Over the limit = 429 http.rate_limited.
// The IP is the browser's: the BFF forwards it in X-Teas-Client-Ip and BffSecretMiddleware applies it only after the secret check.
// P10: /api/v1 and /mcp (machine routes, no BFF) are limited per peer too, 300 / minute shared by the two (TEAS_MACHINE_RATE_LIMIT). Behind Traefik the peer is the
// proxy: set ASPNETCORE_FORWARDEDHEADERS_ENABLED=true there (the framework then takes the client from X-Forwarded-For, so Traefik must overwrite what a client sends).
var authLimit = int.TryParse(builder.Configuration["TEAS_AUTH_RATE_LIMIT"], out var configured) && configured > 0 ? configured : 20;
var machineLimit = int.TryParse(builder.Configuration["TEAS_MACHINE_RATE_LIMIT"], out var machineConfigured) && machineConfigured > 0 ? machineConfigured : 300;
builder.Services.AddRateLimiter(o =>
{
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
    {
        var ip = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (http.Request.Path.StartsWithSegments("/internal/v1/auth") && !(HttpMethods.IsGet(http.Request.Method) && http.Request.Path.Value!.TrimEnd('/').Equals("/internal/v1/auth/session", StringComparison.OrdinalIgnoreCase)))   // the expiry dialog polls GET /auth/session
            return RateLimitPartition.GetFixedWindowLimiter("auth:" + ip, _ => new FixedWindowRateLimiterOptions { PermitLimit = authLimit, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 });
        if (http.Request.Path.StartsWithSegments("/api/v1") || http.Request.Path.StartsWithSegments("/mcp"))
            return RateLimitPartition.GetFixedWindowLimiter("machine:" + ip, _ => new FixedWindowRateLimiterOptions { PermitLimit = machineLimit, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 });
        return RateLimitPartition.GetNoLimiter("none");
    });
    o.OnRejected = (_, _) => throw new TeasException("http.rate_limited");   // rendered by UseTeasProblems, which is earlier in the pipeline
});

#pragma warning disable RS0030 // composition root: the one place the real clock is created
builder.Services.AddSingleton(TimeProvider.System);
#pragma warning restore RS0030

// ConnectionStrings:Teas = the teas_app login. Without it only a Development host starts (health / version tests).
var cs = builder.Configuration.GetConnectionString("Teas");
if (!string.IsNullOrWhiteSpace(cs))
{
    builder.Services.AddTeasData(cs);
    builder.Services.AddScoped<Teas.App.Ledger.Accounts.AccountService>();   // SP4.1 L3; SP4.2 / SP4.6 add their IAccountClaim next to these
    builder.Services.AddScoped<Teas.App.Ledger.Accounts.IAccountClaim, Teas.App.Masters.BankClaim>();   // SP4.2 D2: a bank / cash account holds its GL account (order 20)
    builder.Services.AddScoped<Teas.App.Ledger.PostingRules.IPostingKeyDirectory, Teas.App.Masters.MasterKeyDirectory>();   // SP4.2 D2: item-level and bank-keyed posting rules
    builder.Services.AddScoped<Teas.App.Masters.RecordService>();
    builder.Services.AddScoped<Teas.App.Masters.LookupService>();
    builder.Services.AddScoped<Teas.App.Masters.BankGlService>();
    builder.Services.AddScoped<Teas.App.Ledger.Accounts.IAccountClaim, Teas.App.Ledger.Accounts.RuleClaim>();
    builder.Services.AddScoped<Teas.App.Ledger.Accounts.IAccountClaim, Teas.App.Ledger.Accounts.ControlRoleClaim>();
    builder.Services.AddScoped<Teas.App.Ledger.PostingRules.PostingRuleService>();   // SP4.1 L4; SP4.2 / SP4.3 / SP4.4 register their IPostingKeyDirectory, IPostingPreviewBuilder, ICategoryUsage, IDimensionUsage, IWhtTypeDirectory
    builder.Services.AddScoped<Teas.App.Ledger.ExpenseCategories.ExpenseCategoryService>();
    builder.Services.AddScoped<Teas.App.Ledger.Dimensions.DimensionService>();
    builder.Services.AddScoped<Teas.App.Ledger.PostingPreviewService>();
    builder.Services.AddScoped<Teas.App.Ledger.DimensionJudge>();
    builder.Services.AddScoped<Teas.App.Ledger.Periods.ChecklistRegistry>();   // SP4.1 L5; SP4.x register their IChecklistProvider / IYearCloseGuard / IYearReopenGuard next to these
    builder.Services.AddScoped<Teas.App.Ledger.Periods.PeriodService>();
    builder.Services.AddScoped<Teas.App.Ledger.Reports.ReportService>();
    builder.Services.AddScoped<Teas.App.Ledger.Periods.YearCloseService>();
    builder.Services.AddSingleton(new Teas.App.Platform.Members.PublicLinkBase(builder.Configuration["TEAS_PUBLIC_URL"] ?? "http://localhost:3000"));   // the base of the invite / reset links
    builder.Services.AddSingleton(new Teas.App.Platform.Files.FileStoreOptions(builder.Configuration["TEAS_FILES_DIR"] ?? "files"));
    if (builder.Configuration["TEAS_JOBS_DISABLED"] != "true") builder.Services.AddHostedService<JobRunnerService>();   // test hosts switch it off
}

// P11a: ASPNETCORE_FORWARDEDHEADERS_ENABLED=true makes the framework trust X-Forwarded-* from ANY peer. TEAS_FORWARDED_KNOWN_NETWORKS (comma separated CIDRs,
// e.g. the Docker network of the proxy) narrows that to peers inside those networks; unset = the framework default. It does not switch the middleware on.
if (builder.Configuration["TEAS_FORWARDED_KNOWN_NETWORKS"] is { } known && !string.IsNullOrWhiteSpace(known))
    builder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(o =>
    {
        o.KnownProxies.Clear();
        o.KnownIPNetworks.Clear();
        foreach (var cidr in known.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(cidr));   // a bad value fails the start
    });

var app = builder.Build();
// The build-time OpenAPI generator (ApiDescription.Server) runs this program past Build() with no configuration (tried: moving the
// guards does not help, it stops only at app.Run()), so it is the one caller allowed to skip them.
var generatingDocs = System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";
if (!app.Environment.IsDevelopment() && !generatingDocs)
{
    if (string.IsNullOrWhiteSpace(cs)) throw new StartupGuardException("ConnectionStrings:Teas is not set");
    if ((app.Configuration["TEAS_BFF_SECRET"]?.Length ?? 0) < BffSecretMiddleware.MinLength)
        throw new StartupGuardException($"TEAS_BFF_SECRET must be set and at least {BffSecretMiddleware.MinLength} characters");
    if (string.IsNullOrWhiteSpace(app.Configuration["TEAS_FILES_DIR"]))
        throw new StartupGuardException("TEAS_FILES_DIR must be set (the file volume); a relative default would lose files on redeploy");
    if (string.IsNullOrWhiteSpace(app.Configuration["TEAS_DP_KEYS_DIR"]))
        throw new StartupGuardException("TEAS_DP_KEYS_DIR must be set (the Data Protection key ring); without it every restart makes the stored TOTP secrets unreadable");
}
app.UseTeasProblems();

if (!string.IsNullOrWhiteSpace(cs)) await StartupGuards.RunAsync(cs);
// SP3 4.5 / 4.6 / S8: the BFF secret, then every endpoint decided against its RouteSpec before it runs. Unconditional: with no connection string it
// refuses every non-public endpoint. Authentication (P7 / P8) goes between these and this line is the one it is added in front of.
app.UseTeasRouteGuards();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" })).WithMetadata(Probe.Marker);
app.MapGet("/health/ready", async (CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(cs)) return Results.Json(new { db = "unconfigured" }, statusCode: 503);
    await using var conn = new NpgsqlConnection(cs);
    await conn.OpenAsync(ct);
    var schema = await StartupGuards.SchemaIdAsync(conn, ct);
    if (schema != TeasDbContext.ExpectedSchema) return Results.Json(new { db = "schema-mismatch", schema }, statusCode: 503);
    // SP3 8 step 2: the catalog size the migrator printed (step 1), read back through the app login (both tables are readable by teas_app, no RLS)
    await using var cmd = new NpgsqlCommand("SELECT (SELECT count(*) FROM teas.permissions), (SELECT count(*) FROM teas.role_templates)", conn);
    await using var r = await cmd.ExecuteReaderAsync(ct);
    await r.ReadAsync(ct);
    return Results.Ok(new { db = "ok", schema, catalog = new { permissions = r.GetInt64(0), roleTemplates = r.GetInt64(1) } });
}).WithMetadata(Probe.Marker);
app.MapGet("/version", () => Results.Ok(new { version = app.Configuration["TEAS_VERSION"] ?? "dev" })).WithMetadata(Probe.Marker);

// The BFF-only surface. `ping` is the P2 probe route for S8; the auth routes (1-14) come from P7, the rest from P8 on.
var internalV1 = app.MapGroup("/internal/v1").WithMetadata(BffOnly.Instance);
internalV1.MapRoute(new RouteSpec("GET", "/ping", "public"), () => Results.Ok(new { ok = true })).ExcludeFromDescription(); // a probe, not a contract route
internalV1.MapAuthRoutes();
internalV1.MapMeRoutes();
internalV1.MapCompanySettingsRoutes();
internalV1.MapUsersRoutes();
internalV1.MapRolesRoutes();
internalV1.MapKeysRoutes();
internalV1.MapAccountsRoutes();
internalV1.MapPostingRoutes();
internalV1.MapMastersRoutes();
internalV1.MapDimensionRoutes();
internalV1.MapPeriodRoutes();
internalV1.MapLedgerReportRoutes();
internalV1.MapCompanyRoutes();
// The machine surface: /api/v1 (REST key) and /mcp (MCP key), agent routes only. Not BFF routes: authenticated by key alone.
app.MapMachineRoutes();

app.Run();

public partial class Program;
