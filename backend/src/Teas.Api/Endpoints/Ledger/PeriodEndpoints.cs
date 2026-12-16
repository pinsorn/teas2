using Teas.Api.Routing;
using Teas.App.Ledger.Periods;

namespace Teas.Api.Endpoints.Ledger;

/// <summary>SP4.1 5.3 routes 26-31: the period view, the checklist, close / reopen of a month and of a year. Handlers only translate HTTP to the services.</summary>
public static class PeriodEndpoints
{
    public static void MapPeriodRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("GET", "/periods", "session", "ledger.read", Agent: true),
            (int? year, HttpContext h) => Ep.Svc<PeriodService>(h).ViewAsync(year, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("GET", "/periods/checklist", "session", "ledger.read", Agent: true),
            (string? month, HttpContext h) => Ep.Svc<PeriodService>(h).ChecklistAsync(month, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/periods/{month}/close", "session", "ledger.period.close", Audit: "period.close"),
            (string month, ClosePeriodBody? b, HttpContext h) => Ep.Svc<PeriodService>(h).CloseAsync(month, b ?? new(), Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/periods/{month}/reopen", "session", "ledger.period.reopen", Audit: "period.reopen"),
            (string month, ReasonBody? b, HttpContext h) => Ep.Svc<PeriodService>(h).ReopenAsync(month, b ?? new(), Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/periods/year/{year}/close", "session", "ledger.period.close", Audit: "period.year_close"),
            (string year, HttpContext h) => Ep.Svc<YearCloseService>(h).CloseAsync(year, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/periods/year/{year}/reopen", "session", "ledger.period.reopen", Audit: "period.year_reopen"),
            (string year, ReasonBody? b, HttpContext h) => Ep.Svc<YearCloseService>(h).ReopenAsync(year, b ?? new(), Ep.Ct(h)));
    }
}
