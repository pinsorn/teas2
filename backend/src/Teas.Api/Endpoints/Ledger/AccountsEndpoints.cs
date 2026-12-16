using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Teas.Api.Routing;
using Teas.App.Ledger.Accounts;
using Teas.App.Platform.Idempotency;

namespace Teas.Api.Endpoints.Ledger;

/// <summary>Contract <c>UpdateAccountBody</c> = AccountBody + version (flat on the wire).</summary>
public sealed record UpdateAccountBody(string Code, string NameTh, string Class, string SubClass, int Version, string? NameEn = null, string? Parent = null, bool? Postable = null,
    string? DbdLine = null, string? Pnd50Box = null)
{
    public AccountBody ToBody() => new(Code, NameTh, Class, SubClass, NameEn, Parent, Postable, DbdLine, Pnd50Box);
}

/// <summary>SP4.1 5.3 routes 1-7: the chart of accounts. Handlers only translate HTTP to <see cref="AccountService"/>.</summary>
public static class AccountsEndpoints
{
    public static void MapAccountsRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("GET", "/records/account", "session", "ledger.read", Agent: true),
            ([FromQuery] string? q, [FromQuery] string? active, [FromQuery] int? limit, [FromQuery] string? cursor, HttpContext h) =>
                Ep.Svc<AccountService>(h).ListAsync(q, active, limit, cursor, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("GET", "/records/account/{id}", "session", "ledger.read", Agent: true),
            (string id, HttpContext h) => Ep.Svc<AccountService>(h).GetAsync(id, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/records/account", "session", "ledger.coa.manage", IdempotencyRequired: true, Audit: "record.account.create"),
            async (AccountBody b, HttpContext h) =>
            {
                var key = Idempotency.ParseKey(h.Request.Headers["Idempotency-Key"].FirstOrDefault());
                var request = $"{h.Request.Method} {h.Request.Path}{h.Request.QueryString}";
                var json = h.RequestServices.GetRequiredService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>().Value.SerializerOptions;
                var res = await Ep.Svc<IdempotencyRunner>(h).RunAsync(key, request, Idempotency.Hash(request, JsonSerializer.SerializeToUtf8Bytes(b, json)),
                    async ct => new StoredResponse(201, JsonSerializer.Serialize(await Ep.Svc<AccountService>(h).CreateAsync(b, ct), json)), Ep.Ct(h));
                return Results.Text(res.Body, "application/json", statusCode: res.Status);
            }).Produces<AccountRow>(201);

        g.MapRoute(new RouteSpec("PUT", "/records/account/{id}", "session", "ledger.coa.manage", Concurrency: "version-body", Audit: "record.account.update"),
            (string id, UpdateAccountBody b, HttpContext h) => Ep.Svc<AccountService>(h).UpdateAsync(id, b.Version, b.ToBody(), Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/records/account/{id}/active", "session", "ledger.coa.manage", Concurrency: "version-body", Audit: "record.account.activate | record.account.deactivate"),
            (string id, ActiveBody b, HttpContext h) => Ep.Svc<AccountService>(h).SetActiveAsync(id, b.Version, b.Active, Ep.Ct(h)));

        // ?for=OB needs doc.OB.create instead (RouteAuthorization reads PermissionByQuery)
        g.MapRoute(new RouteSpec("GET", "/accounting/journal-accounts", "session", "doc.JV.create", Agent: true),
            ([FromQuery(Name = "for")] string? forDoc, HttpContext h) => Ep.Svc<AccountService>(h).JournalAccountsAsync(forDoc, Ep.Ct(h)))
            .WithMetadata(new PermissionByQuery("for", "OB", "doc.OB.create"));

        g.MapRoute(new RouteSpec("GET", "/finance/postable-accounts", "session", "bank.reconcile", Agent: true),
            (HttpContext h) => Ep.Svc<AccountService>(h).InlineAccountsAsync(Ep.Ct(h)));
    }
}
