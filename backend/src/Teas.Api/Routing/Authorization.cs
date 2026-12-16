using Microsoft.AspNetCore.RateLimiting;
using Teas.Api.Startup;
using Teas.App.Platform;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Rights;
using Teas.Domain;
using Teas.Domain.Platform;

namespace Teas.Api.Routing;

/// <summary>Endpoint metadata: a health / version probe, the only endpoints allowed to have no <see cref="RouteSpec"/>.</summary>
public sealed class Probe
{
    public static readonly Probe Marker = new();
}

/// <summary>SP3 4.6 / 4.5: what a route must declare.</summary>
public static class RouteDeclaration
{
    /// <summary>Exactly one of: public, session, a permission. Null = well declared, else why not.</summary>
    public static string? Problem(RouteSpec? spec) => spec switch
    {
        null => "no RouteSpec (an undeclared route)",
        { Auth: not ("public" or "session" or "session-or-expired" or "key") } => $"unknown auth '{spec.Auth}'",
        { Auth: "public", Permission: not null } => "public and a permission together",
        { Auth: "public", Agent: true } => "a public route cannot be an agent route",
        { Permission: not null } when !PermissionCatalog.CodeSet.Contains(spec.Permission) => $"permission '{spec.Permission}' is not in the catalog",
        { Agent: true, Permission: not null } when AgentRules.AgentForbidden(spec.Permission) => $"an agent route cannot require '{spec.Permission}': no agent ever holds it",
        _ => null,
    };

    /// <summary>Non-GET routes that write no audit row by design: a session heartbeat (the frozen contract has no audit command for it), the MCP JSON-RPC transport (its tools are the audited routes) and the posting preview (a read-only POST: it writes no row anywhere).</summary>
    public static readonly IReadOnlySet<string> NotAudited = new HashSet<string> { "POST /auth/session/extend", "POST /mcp", "POST /settings/posting/preview" };

    /// <summary>SP3 4.7 coverage: every route with a method other than GET declares the audit command it writes (checked over the registered routes by a test, not at request time).</summary>
    public static string? AuditProblem(RouteSpec spec) =>
        spec.Method != "GET" && spec.Audit is null && !NotAudited.Contains($"{spec.Method} {spec.Path}") ? $"{spec.Method} {spec.Path} declares no Audit command" : null;
}

/// <summary>Route metadata: the permission the route needs instead of its <see cref="RouteSpec.Permission"/> when the query string has <c>Key=Value</c> (SP4.1 route 6: <c>?for=OB</c> needs <c>doc.OB.create</c>).</summary>
public sealed record PermissionByQuery(string Key, string Value, string Permission);

public static class RouteGuards
{
    /// <summary>The BFF secret check, then the rate limiter (after the secret, so a client-IP header set by the BFF can be trusted: P10), then session authentication, then API-key authentication of the machine surface (each fills the actor and the company scope), then RouteAuthorization. All decided by endpoint metadata, never by path.</summary>
    public static IApplicationBuilder UseTeasRouteGuards(this IApplicationBuilder app) =>
        app.UseMiddleware<BffSecretMiddleware>().UseRateLimiter().UseMiddleware<Teas.Api.Endpoints.SessionAuthentication>().UseMiddleware<Teas.Api.Auth.ApiKeyAuthentication>().UseMiddleware<RouteAuthorization>();
}

/// <summary>
/// Runs after authentication (which enters the company scope and fills <see cref="AuditContext.Actor"/>) and BEFORE the endpoint:
/// the body is not read, nothing is claimed in IdempotencyRunner. Fails closed, by metadata: an endpoint with a <see cref="RouteSpec"/>
/// is enforced wherever it is mapped; an endpoint with none is refused (500, a programming error) unless it is a <see cref="Probe"/>.
/// A refusal writes one 'rejected' audit row (inside the company scope, outside any transaction) and answers 403, the detail naming the
/// missing permission. A caller that is neither a user nor an agent, or that cannot be told apart, is 401 auth.unauthenticated.
/// Without the rights services (no connection string) every non-public endpoint is 401.
/// </summary>
public sealed class RouteAuthorization(RequestDelegate next)
{
    static readonly IReadOnlySet<string> None = new HashSet<string>();

    public async Task InvokeAsync(HttpContext http)
    {
        // only routes are decided: the framework's own endpoints (405 for a wrong method, a CORS preflight) pass through, they run no handler
        if (http.GetEndpoint() is not RouteEndpoint endpoint) { await next(http); return; }
        if (endpoint.Metadata.GetMetadata<RouteSpec>() is not { } spec)
        {
            if (endpoint.Metadata.GetMetadata<Probe>() is not null) { await next(http); return; }
            throw new InvalidOperationException($"{endpoint.DisplayName}: no RouteSpec and not a probe (an undeclared route)");
        }
        if (RouteDeclaration.Problem(spec) is { } bad) throw new InvalidOperationException($"{endpoint.DisplayName}: {bad}");
        if (spec.Auth == "public") { await next(http); return; }

        var sp = http.RequestServices;
        if (sp.GetService<AuditContext>() is not { } actor || sp.GetService<TenantScope>() is not { } scope || sp.GetService<EffectiveRights>() is not { } rights
            || sp.GetService<ActorScopes>() is not { } scopes || sp.GetService<IAudit>() is not { } audit)
            throw new TeasException("auth.unauthenticated");

        var who = actor.Actor ?? throw new TeasException("auth.unauthenticated");
        if (who.Kind is not ("user" or "agent")) throw new TeasException("auth.unauthenticated");
        var isAgent = who.Kind == "agent";
        if (isAgent && !spec.Agent)
            await RefuseAsync(http, spec, scope, audit, spec.Path.StartsWith("/settings", StringComparison.Ordinal) ? "agent.forbidden_setting" : "agent.forbidden_action", null);
        if ((endpoint.Metadata.GetMetadata<PermissionByQuery>() is { } alt && http.Request.Query[alt.Key] == alt.Value ? alt.Permission : spec.Permission) is { } needed)
        {
            var held = None;
            if (scope.Current.CompanyId is not null)
            {
                if (isAgent)
                    held = AgentRules.AgentRights(scopes.Values ?? [], Guid.TryParse(who.OwnerId, out var owner) ? await rights.ForUserAsync(owner, http.RequestAborted) : None);
                else if (Guid.TryParse(who.Id, out var user))
                    held = await rights.ForUserAsync(user, http.RequestAborted);
            }
            if (!held.Contains(needed)) await RefuseAsync(http, spec, scope, audit, "auth.forbidden", needed);
        }
        await next(http);
    }

    static async Task RefuseAsync(HttpContext http, RouteSpec spec, TenantScope scope, IAudit audit, string code, string? missing)
    {
        // a row needs a company; a request with none (no membership yet) is refused without one
        if (scope.Current.CompanyId is not null) await audit.RecordRejectedAsync(AuditCommand(spec, http.Request.RouteValues), RequestTarget(spec, http.Request.RouteValues));
        throw new TeasException(code, missing is null ? null : $"missing permission: {missing}");
    }

    /// <summary>
    /// The path as the contract writes it (no /internal/v1 prefix), built from the route template: a parameter is filled only when it is safe to store (a canonical GUID,
    /// or a known company section), otherwise it stays as the template wrote it ("{id}"): what the caller typed is never copied into the log. At most 256 characters.
    /// </summary>
    internal static string RequestTarget(RouteSpec spec, RouteValueDictionary values) =>
        Truncate(System.Text.RegularExpressions.Regex.Replace(spec.Path, @"\{(\w+)\}", m => Safe(values[m.Groups[1].Value] as string) ?? m.Value));

    static string? Safe(string? v) =>
        v is not null && (Guid.TryParse(v, out var g) && g.ToString() == v || Teas.Api.Endpoints.CompanySettingsEndpoints.Sections.Contains(v)) ? v : null;

    static string Truncate(string s) => s.Length <= 256 ? s : s[..256];

    /// <summary>
    /// The command a rejected row carries. spec.Audit may hold a template ("company.update.&lt;section&gt;": filled only with a known section) or alternatives ("a | b", "a + b"):
    /// the one whose last word is the route's last path segment (".../rotate") when exactly one is, otherwise the declared alternatives verbatim (a refused request body is
    /// never read, so "user.activate | user.deactivate" cannot be told apart). No Audit: "METHOD path".
    /// </summary>
    internal static string AuditCommand(RouteSpec spec, RouteValueDictionary values)
    {
        if (spec.Audit is not { } audit) return $"{spec.Method} {spec.Path}";
        var last = spec.Path[(spec.Path.LastIndexOf('/') + 1)..];
        var alternatives = audit.Split([" | ", " + "], StringSplitOptions.TrimEntries);
        var one = alternatives.Length == 1 ? audit : alternatives.SingleOrDefault(a => a[(a.LastIndexOf('.') + 1)..] == last) ?? audit;
        return Truncate(System.Text.RegularExpressions.Regex.Replace(one, @"<(\w+)>", m => Safe(values[m.Groups[1].Value] as string) ?? m.Value));
    }
}
