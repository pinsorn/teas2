using Microsoft.AspNetCore.Mvc;
using Teas.Api.Routing;
using Teas.App.Ledger;
using Teas.App.Ledger.ExpenseCategories;
using Teas.App.Ledger.PostingRules;

namespace Teas.Api.Endpoints.Ledger;

public sealed record UpdatePostingRuleBody(string AccountCode, int Version);
/// <summary>Contract <c>UpdateExpenseCategoryBody</c> = ExpenseCategoryBody without the code (it is the path), plus version.</summary>
public sealed record UpdateExpenseCategoryBody(string NameTh, bool? RecoverableVat, int Version, string? AccountCode = null, bool? Capex = null, string? AssetClass = null,
    string? DefaultWhtType = null, string? Parent = null, bool? Active = null)
{
    public ExpenseCategoryBody ToBody(string code) => new(code, NameTh, RecoverableVat, AccountCode, Capex, AssetClass, DefaultWhtType, Parent, Active);
}

/// <summary>SP4.1 5.3 routes 8-16: posting rules, the preview, expense categories. Handlers only translate HTTP to the services.</summary>
public static class PostingEndpoints
{
    public static void MapPostingRoutes(this IEndpointRouteBuilder g)
    {
        g.MapRoute(new RouteSpec("GET", "/settings/posting/rules", "session", "ledger.posting.manage"),
            (HttpContext h) => Ep.Svc<PostingRuleService>(h).ViewAsync(Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/settings/posting/rules", "session", "ledger.posting.manage", Audit: "posting.rule.create"),
            async (PostingRuleBody b, HttpContext h) => Results.Json(await Ep.Svc<PostingRuleService>(h).CreateAsync(b, Ep.Ct(h)), statusCode: 201))
            .Produces<PostingRuleRow>(201);

        g.MapRoute(new RouteSpec("PUT", "/settings/posting/rules/{id}", "session", "ledger.posting.manage", Concurrency: "version-body", Audit: "posting.rule.update"),
            (string id, UpdatePostingRuleBody b, HttpContext h) => Ep.Svc<PostingRuleService>(h).UpdateAsync(id, b.Version, b.AccountCode, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("DELETE", "/settings/posting/rules/{id}", "session", "ledger.posting.manage", Concurrency: "version-query", Audit: "posting.rule.delete"),
            async (string id, [FromQuery] int version, HttpContext h) =>
            {
                await Ep.Svc<PostingRuleService>(h).DeleteAsync(id, version, Ep.Ct(h));
                return new OkTrueBody(true);
            });

        // a read-only POST: it writes no row anywhere, so it declares no audit command (RouteDeclaration.NotAudited)
        g.MapRoute(new RouteSpec("POST", "/settings/posting/preview", "session", "ledger.posting.manage"),
            (PostingPreviewRequest b, HttpContext h) => Ep.Svc<PostingPreviewService>(h).PreviewAsync(b, Ep.Ct(h)));

        g.MapRoute(new RouteSpec("GET", "/settings/expense-categories", "session", Agent: true),
            (HttpContext h) => Ep.Svc<ExpenseCategoryService>(h).ViewAsync(Ep.Ct(h)));

        g.MapRoute(new RouteSpec("POST", "/settings/expense-categories", "session", "ledger.posting.manage", Audit: "category.create"),
            async (ExpenseCategoryBody b, HttpContext h) => Results.Json(await Ep.Svc<ExpenseCategoryService>(h).CreateAsync(b, Ep.Ct(h)), statusCode: 201))
            .Produces<ExpenseCategoryItem>(201);

        g.MapRoute(new RouteSpec("PUT", "/settings/expense-categories/{code}", "session", "ledger.posting.manage", Concurrency: "version-body", Audit: "category.update"),
            (string code, UpdateExpenseCategoryBody b, HttpContext h) => Ep.Svc<ExpenseCategoryService>(h).UpdateAsync(code, b.Version, b.ToBody(code), Ep.Ct(h)));

        g.MapRoute(new RouteSpec("DELETE", "/settings/expense-categories/{code}", "session", "ledger.posting.manage", Concurrency: "version-query", Audit: "category.delete"),
            async (string code, [FromQuery] int version, HttpContext h) =>
            {
                await Ep.Svc<ExpenseCategoryService>(h).DeleteAsync(code, version, Ep.Ct(h));
                return new OkTrueBody(true);
            });
    }
}
