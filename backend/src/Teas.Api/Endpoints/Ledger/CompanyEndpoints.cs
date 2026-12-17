using Teas.Api.Routing;
using Teas.App.Platform.Companies;
using Teas.App.Platform.Idempotency;

namespace Teas.Api.Endpoints.Ledger;

/// <summary>SP4.1 5.3 route 36: create a company. Any signed-in user; the caller becomes its admin. The session is unchanged (the client then calls POST /me/active-company).</summary>
public static class CompanyEndpoints
{
    public static void MapCompanyRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("POST", "/companies", "session", IdempotencyRequired: true, Audit: "company.create"),
            async (CreateCompanyBody b, HttpContext h) =>
            {
                var key = Idempotency.ParseKey(h.Request.Headers["Idempotency-Key"].FirstOrDefault());
                var res = await Ep.Svc<CompanyCreate>(h).CreateAsync(Ep.Session(h).UserId, key, b, Ep.Ct(h));
                return Results.Text(res.Body, "application/json", statusCode: res.Status);
            }).Produces<CreatedCompany>(201);
    }
}
