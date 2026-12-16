using Microsoft.AspNetCore.Mvc;
using Teas.Api.Routing;
using Teas.App.Ledger.Reports;
using Teas.Domain;

namespace Teas.Api.Endpoints.Ledger;

/// <summary>SP4.1 5.3 routes 32-35: trial balance, general ledger, general journal and their CSV. Handlers only translate HTTP to <see cref="ReportService"/> / <see cref="Csv"/>.</summary>
public static class LedgerReportEndpoints
{
    const string CsvType = "text/csv; charset=utf-8";

    static IResult CsvOf(HttpContext h, ReportModel m)
    {
        h.Response.Headers.ContentDisposition = $"attachment; filename=\"{m.Kind}.csv\"";
        return Results.Bytes(System.Text.Encoding.UTF8.GetBytes(Csv.Build(m, h.Request.Cookies["locale"] == "en" ? "en" : "th")), CsvType);   // UTF8 without a preamble: the BOM is the first character of the text
    }

    static ReportService Svc(HttpContext h) => Ep.Svc<ReportService>(h);

    public static void MapLedgerReportRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("GET", "/reports/trial-balance", "session", "report.read", Agent: true),
            ([FromQuery] string? asOf, [FromQuery] string? dimension, [FromQuery] string? includeZero, [FromQuery] string? groupBy, HttpContext h) =>
                Svc(h).TrialBalanceAsync(asOf, dimension, includeZero, groupBy, Ep.Ct(h)));
        g.MapRoute(new RouteSpec("GET", "/reports/general-ledger", "session", "report.read", Agent: true),
            ([FromQuery] string? account, [FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? party, [FromQuery] string? dimension, HttpContext h) =>
                Svc(h).GeneralLedgerAsync(account, from, to, party, dimension, Ep.Ct(h)));
        g.MapRoute(new RouteSpec("GET", "/reports/general-journal", "session", "ledger.read", Agent: true),
            ([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? account, [FromQuery] string? source, HttpContext h) =>
                Svc(h).GeneralJournalAsync(from, to, account, source, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("GET", "/reports/trial-balance/export", "session", "report.read", Agent: true),
            async ([FromQuery] string? asOf, [FromQuery] string? dimension, [FromQuery] string? includeZero, [FromQuery] string? groupBy, HttpContext h) =>
                CsvOf(h, await Svc(h).TrialBalanceAsync(asOf, dimension, includeZero, groupBy, Ep.Ct(h)))).Produces<string>(200, "text/csv");
        g.MapRoute(new RouteSpec("GET", "/reports/general-ledger/export", "session", "report.read", Agent: true),
            async ([FromQuery] string? account, [FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? party, [FromQuery] string? dimension, HttpContext h) =>
                CsvOf(h, await Svc(h).GeneralLedgerAsync(account, from, to, party, dimension, Ep.Ct(h)))).Produces<string>(200, "text/csv");
        g.MapRoute(new RouteSpec("GET", "/reports/general-journal/export", "session", "ledger.read", Agent: true),
            async ([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? account, [FromQuery] string? source, HttpContext h) =>
                CsvOf(h, await Svc(h).GeneralJournalAsync(from, to, account, source, Ep.Ct(h)))).Produces<string>(200, "text/csv");

        // every other report kind is not built yet (SP4.3+); the report right first, then the 404, as the mock answers
        g.MapRoute(new RouteSpec("GET", "/reports/{kind}", "session", "report.read"), (string kind) => NotBuilt()).ExcludeFromDescription();
        g.MapRoute(new RouteSpec("GET", "/reports/{kind}/export", "session", "report.read"), (string kind) => NotBuilt()).ExcludeFromDescription();
    }

    static IResult NotBuilt() => throw new TeasException("report.not_built", "รายงานนี้ยังไม่เปิดให้ใช้งาน");
}
