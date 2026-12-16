using Microsoft.AspNetCore.Mvc;
using Teas.Api.Routing;
using Teas.App.Ledger.Dimensions;

namespace Teas.Api.Endpoints.Ledger;

/// <summary>SP4.1 5.3 routes 17-25: dimension types, values and the per-account rules. Handlers only translate HTTP to <see cref="DimensionService"/>.</summary>
public static class DimensionEndpoints
{
    public static void MapDimensionRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("GET", "/settings/dimensions", "session", Agent: true),
            (HttpContext h) => Ep.Svc<DimensionService>(h).ViewAsync(Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/settings/dimensions", "session", "settings.manage", Audit: "dimension.type.create"),
            async (DimensionTypeBody b, HttpContext h) => Results.Json(await Ep.Svc<DimensionService>(h).CreateTypeAsync(b, Ep.Ct(h)), statusCode: 201))
            .Produces<DimensionTypeRow>(201);

        g.MapRoute(new RouteSpec("PUT", "/settings/dimensions/{key}", "session", "settings.manage", Concurrency: "version-body", Audit: "dimension.type.update"),
            (string key, UpdateDimensionTypeBody b, HttpContext h) => Ep.Svc<DimensionService>(h).UpdateTypeAsync(key, b, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("DELETE", "/settings/dimensions/{key}", "session", "settings.manage", Concurrency: "version-query", Audit: "dimension.type.delete"),
            async (string key, [FromQuery] int version, HttpContext h) =>
            {
                await Ep.Svc<DimensionService>(h).DeleteTypeAsync(key, version, Ep.Ct(h));
                return new OkTrueBody(true);
            });

        g.MapRoute(new RouteSpec("POST", "/settings/dimensions/{key}/values", "session", "settings.manage", Audit: "dimension.value.create"),
            async (string key, DimensionValueBody b, HttpContext h) => Results.Json(await Ep.Svc<DimensionService>(h).CreateValueAsync(key, b, Ep.Ct(h)), statusCode: 201))
            .Produces<DimensionValueRow>(201);

        g.MapRoute(new RouteSpec("PUT", "/settings/dimensions/{key}/values/{code}", "session", "settings.manage", Concurrency: "version-body", Audit: "dimension.value.update"),
            (string key, string code, UpdateDimensionValueBody b, HttpContext h) => Ep.Svc<DimensionService>(h).UpdateValueAsync(key, code, b, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("DELETE", "/settings/dimensions/{key}/values/{code}", "session", "settings.manage", Concurrency: "version-query", Audit: "dimension.value.delete"),
            async (string key, string code, [FromQuery] int version, HttpContext h) =>
            {
                await Ep.Svc<DimensionService>(h).DeleteValueAsync(key, code, version, Ep.Ct(h));
                return new OkTrueBody(true);
            });

        g.MapRoute(new RouteSpec("GET", "/settings/dimensions/account-rules", "session", "settings.manage"),
            (HttpContext h) => Ep.Svc<DimensionService>(h).ListRulesAsync(Ep.Ct(h)));

        g.MapRoute(new RouteSpec("PUT", "/settings/dimensions/account-rules/{code}", "session", "settings.manage", Concurrency: "version-body", Audit: "dimension.rules.update"),
            (string code, AccountRulesBody b, HttpContext h) => Ep.Svc<DimensionService>(h).SetRulesAsync(code, b, Ep.Ct(h)));
    }
}
