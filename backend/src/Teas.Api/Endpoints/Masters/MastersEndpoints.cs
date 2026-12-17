using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Teas.Api.Routing;
using Teas.App.Masters;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Idempotency;
using Teas.App.Platform.Rights;
using Teas.Domain;
using Teas.Domain.Platform;

namespace Teas.Api.Endpoints.Masters;

/// <summary>SP4.2 5.3 routes 1-9: the masters. Handlers only translate HTTP to the Masters services.</summary>
public static class MastersEndpoints
{
    // kind -> its right family (contract KIND_RIGHT)

    static TeasException Unknown() => new("record.kind_unknown");

    /// <summary>The caller's rights in the current company (an agent: its scopes within its owner's rights), as RouteAuthorization reads them.</summary>
    static async Task<IReadOnlySet<string>> HeldAsync(HttpContext h)
    {
        IReadOnlySet<string> none = new HashSet<string>();
        if (Ep.Svc<Teas.App.Platform.TenantScope>(h).Current.CompanyId is null) throw new TeasException("auth.forbidden");   // no active company: the rights below are a company's
        var who = Ep.Svc<AuditContext>(h).Actor;
        var rights = Ep.Svc<EffectiveRights>(h);
        if (who is null) return none;
        if (who.Kind == "agent")
            return AgentRules.AgentRights(Ep.Svc<ActorScopes>(h).Values ?? [], Guid.TryParse(who.OwnerId, out var owner) ? await rights.ForUserAsync(owner, Ep.Ct(h)) : none);
        return Guid.TryParse(who.Id, out var user) ? await rights.ForUserAsync(user, Ep.Ct(h)) : none;
    }

    static void MapKind<TRow>(IEndpointRouteBuilder g, string k, string right)
    {
        g.MapRoute(new RouteSpec("GET", $"/records/{k}", "session", $"{right}.read", Agent: true),
            async ([FromQuery] string? q, [FromQuery] string? active, [FromQuery] int? limit, [FromQuery] string? cursor, HttpContext h) =>
                Results.Ok(await Ep.Svc<RecordService>(h).ListAsync(k, q, active, limit, cursor, Ep.Ct(h)))).Produces<Page<TRow>>(200);

        g.MapRoute(new RouteSpec("GET", $"/records/{k}/{{id}}", "session", $"{right}.read", Agent: true),
            async (string id, HttpContext h) => Results.Ok(await Ep.Svc<RecordService>(h).GetAsync(k, id, Ep.Ct(h)))).Produces<TRow>(200);

        g.MapRoute(new RouteSpec("POST", $"/records/{k}", "session", $"{right}.manage", IdempotencyRequired: true, Audit: $"record.{k}.create"),
            async (JsonElement b, HttpContext h) =>
            {
                var key = Idempotency.ParseKey(h.Request.Headers["Idempotency-Key"].FirstOrDefault());
                var request = $"{h.Request.Method} {h.Request.Path}{h.Request.QueryString}";
                var json = h.RequestServices.GetRequiredService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>().Value.SerializerOptions;
                var res = await Ep.Svc<IdempotencyRunner>(h).RunAsync(key, request, Idempotency.Hash(request, JsonSerializer.SerializeToUtf8Bytes(b, json)),
                    async ct => new StoredResponse(201, JsonSerializer.Serialize(await Ep.Svc<RecordService>(h).CreateAsync(k, b, ct), json)), Ep.Ct(h));
                return Results.Text(res.Body, "application/json", statusCode: res.Status);
            }).Produces<TRow>(201);

        g.MapRoute(new RouteSpec("PUT", $"/records/{k}/{{id}}", "session", $"{right}.manage", Concurrency: "version-body", Audit: $"record.{k}.update"),
            async (string id, JsonElement b, HttpContext h) => Results.Ok(await Ep.Svc<RecordService>(h).UpdateAsync(k, id, b, Ep.Ct(h)))).Produces<TRow>(200);

        g.MapRoute(new RouteSpec("POST", $"/records/{k}/{{id}}/active", "session", $"{right}.manage", Concurrency: "version-body", Audit: $"record.{k}.activate | record.{k}.deactivate"),
            async (string id, ActiveBody b, HttpContext h) => Results.Ok(await Ep.Svc<RecordService>(h).SetActiveAsync(k, id, b.Version, b.Active, Ep.Ct(h)))).Produces<TRow>(200);
    }

    public static void MapMastersRoutes(this IEndpointRouteBuilder g)
    {
        // Routes 1-5 once per kind, as literal paths with their own static permission (literal segments win over the {kind} fallbacks below, so an unknown kind is a 404 before any 403)
        MapKind<CustomerRow>(g, "customer", "party");
        MapKind<VendorRow>(g, "vendor", "party");
        MapKind<ItemRow>(g, "item", "item");
        MapKind<BankAccountRow>(g, "bank-account", "bank");

        // the {kind} fallbacks: any other kind (employee, account's own routes aside) answers 404 record.kind_unknown; not documented, not audited (they never write)
        g.MapRoute(new RouteSpec("GET", "/records/{kind}", "session", Agent: true), (string kind, HttpContext h) => Task.FromException<object>(Unknown())).ExcludeFromDescription();
        g.MapRoute(new RouteSpec("GET", "/records/{kind}/{id}", "session", Agent: true), (string kind, string id, HttpContext h) => Task.FromException<object>(Unknown())).ExcludeFromDescription();
        g.MapRoute(new RouteSpec("POST", "/records/{kind}", "session", IdempotencyRequired: true), (string kind, HttpContext h) => Task.FromException<object>(Unknown())).ExcludeFromDescription();
        g.MapRoute(new RouteSpec("PUT", "/records/{kind}/{id}", "session", Concurrency: "version-body"), (string kind, string id, HttpContext h) => Task.FromException<object>(Unknown())).ExcludeFromDescription();
        g.MapRoute(new RouteSpec("POST", "/records/{kind}/{id}/active", "session", Concurrency: "version-body"), (string kind, string id, HttpContext h) => Task.FromException<object>(Unknown())).ExcludeFromDescription();

        g.MapRoute(new RouteSpec("GET", "/parties", "session", "party.read", Agent: true),
            async ([FromQuery] string? kind, [FromQuery] string? q, [FromQuery] int? limit, HttpContext h) => Results.Ok(await Ep.Svc<LookupService>(h).PartiesAsync(kind, q, limit, Ep.Ct(h)))).Produces<Page<PartySummary>>(200);

        g.MapRoute(new RouteSpec("GET", "/items", "session", "item.read", Agent: true),
            async ([FromQuery] string? q, [FromQuery] string? usage, [FromQuery] int? limit, HttpContext h) => Results.Ok(await Ep.Svc<LookupService>(h).ItemsAsync(q, usage, limit, Ep.Ct(h)))).Produces<Page<ItemSummary>>(200);

        // any member: the doc / party hits are filtered by the rights the caller holds
        g.MapRoute(new RouteSpec("GET", "/search", "session", Agent: true),
            async ([FromQuery] string? q, HttpContext h) => Results.Ok(await Ep.Svc<LookupService>(h).SearchAsync(q, await HeldAsync(h), Ep.Ct(h)))).Produces<SearchResult>(200);

        g.MapRoute(new RouteSpec("GET", "/finance/bank-gl-accounts", "session", "bank.read", Agent: true),
            async (HttpContext h) => Results.Ok(await Ep.Svc<BankGlService>(h).ListAsync(Ep.Ct(h)))).Produces<BankGlAccount[]>(200);
    }
}
