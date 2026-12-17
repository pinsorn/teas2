using Npgsql;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;

namespace Teas.App.Masters;

/// <summary>Contract <c>Page&lt;PartySummary&gt;</c> / <c>Page&lt;ItemSummary&gt;</c>: no total, no cursor.</summary>
public sealed record LookupPage(IReadOnlyList<Row> Items);

/// <summary>
/// The document types' screens: base path (frontend/src/descriptors/*.ts) and VAT scope (contract DOC_TYPES.vat). A static copy until the descriptor registry lands (D4); MastersTables compares it with the TS.
/// A doc hit's href is <c>{basePath}/{id}</c> (contract routesOf.view); a page's list href is the basePath, only for a type available to the company.
/// </summary>
public static class DocScreens
{
    // type -> (basePath, vat scope); a type with no screens is absent (its doc hit has no href, its page hit is dropped)
    public static readonly IReadOnlyDictionary<string, (string BasePath, string Vat)> Types = new Dictionary<string, (string, string)>
    {
        ["TI"] = ("/sales/tax-invoices", "vat-only"), ["QT"] = ("/sales/quotations", "both"), ["SO"] = ("/sales/sales-orders", "both"), ["DO"] = ("/sales/delivery-orders", "both"),
        ["IV"] = ("/sales/invoices", "non-vat-only"), ["BL"] = ("/sales/billing-statements", "both"), ["RC"] = ("/sales/receipts", "both"), ["CN"] = ("/sales/credit-notes", "vat-only"),
        ["DN"] = ("/sales/debit-notes", "vat-only"), ["PO"] = ("/purchases/purchase-orders", "both"), ["PB"] = ("/purchases/bills", "both"), ["PCN"] = ("/purchases/vendor-notes", "both"),
        ["PDN"] = ("/purchases/vendor-debit-notes", "both"), ["PV"] = ("/purchases/payment-vouchers", "both"), ["EX"] = ("/purchases/expense-claims", "both"),
        ["JV"] = ("/accounting/journal-vouchers", "both"), ["FA"] = ("/accounting/fixed-assets", "both"), ["DP"] = ("/accounting/depreciation-runs", "both"),
        ["OB"] = ("/accounting/opening-balances", "both"), ["WT"] = ("/tax/wht-certificates", "both"), ["PR"] = ("/payroll/runs", "both"),
    };

    /// <summary>The contract's <c>isTypeAvailable</c>.</summary>
    public static bool Available(string type, bool vatRegistered) =>
        Types.TryGetValue(type, out var t) && (t.Vat == "both" || (t.Vat == "vat-only") == vatRegistered);
}

/// <summary>Routes 6-8: the type-ahead lookups (active records only) and the global search.</summary>
public sealed class LookupService(TeasDbContext db, TenantScope scope)
{
    Guid Company => scope.Current.CompanyId ?? throw new TeasException("auth.forbidden");

    static int Take(int? limit) => limit is > 0 ? Math.Min(limit.Value, 200) : 50;
    static string? Text(string? q) => string.IsNullOrWhiteSpace(q) ? null : q.Trim().ToLowerInvariant();

    /// <summary>Route 6. <c>kind</c> = customer | vendor | employee, anything else matches nothing.</summary>
    public async Task<LookupPage> PartiesAsync(string? kind, string? q, int? limit, CancellationToken ct)
    {
        var text = Text(q);
        var ps = new List<NpgsqlParameter> { TxSql.P("c", Company), TxSql.P("l", Take(limit)) };
        if (kind is not null) ps.Add(TxSql.P("k", kind));
        if (text is not null) ps.Add(TxSql.P("q", text));
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var rows = await Q.ManyAsync(db, $"""
            SELECT p.id, p.kind, p.code, p.name, p.tax_id, p.branch_code, p.vat_status, p.address, p.payment_term_days, p.default_wht_type_code, p.usual_item_ids, p.entity_kind, p.name_en, p.notes,
                   p.party_group, p.phone, p.email, p.vat_d_registered, p.bank_name, p.bank_account_no, p.bank_account_name
            FROM teas.parties p WHERE p.company_id = @c AND p.active {(kind is null ? "" : "AND p.kind = @k")}
              {(text is null ? "" : "AND strpos(lower(p.name || ' ' || p.code || ' ' || coalesce(p.tax_id, '')), @q) > 0")}
            ORDER BY p.code COLLATE teas.code_natural, p.id LIMIT @l
            """, Party, ct, [.. ps]);
        return new(rows);
    }

    static Row Party(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        var vendor = r.GetString(1) == "vendor";
        var row = new Row { ["id"] = r.GetGuid(0).ToString(), ["kind"] = r.GetString(1), ["code"] = r.GetString(2), ["name"] = r.GetString(3), ["vatStatus"] = r.GetString(6), ["paymentTermDays"] = r.IsDBNull(8) ? 0 : r.GetInt32(8) };
        row.Opt("taxId", S(4)).Opt("branchCode", S(5)).Opt("address", S(7)).Opt("defaultWhtTypeCode", S(9)).Opt("entityKind", S(11)).Opt("nameEn", S(12)).Opt("notes", S(13)).Opt("partyGroup", S(14));
        if (S(15) is { } || S(16) is { }) row["contact"] = new Row().Opt("phone", S(15)).Opt("email", S(16));
        if (vendor)
        {
            row["usualItemIds"] = r.GetFieldValue<Guid[]>(10).Select(g => g.ToString()).ToArray();
            row["vatDRegistered"] = r.GetBoolean(17);
            if (S(18) is { } || S(19) is { } || S(20) is { }) row["bankAccount"] = new Row().Opt("bankName", S(18)).Opt("accountNo", S(19)).Opt("accountName", S(20));
        }
        return row;
    }

    /// <summary>Route 7. <c>usage</c> = sales | purchase (else 422 items.invalid_usage); no usage = every active item.</summary>
    public async Task<LookupPage> ItemsAsync(string? q, string? usage, int? limit, CancellationToken ct)
    {
        if (usage is not null && usage is not ("sales" or "purchase")) throw new TeasException("items.invalid_usage");
        var text = Text(q);
        var ps = new List<NpgsqlParameter> { TxSql.P("c", Company), TxSql.P("l", Take(limit)) };
        if (text is not null) ps.Add(TxSql.P("q", text));
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var rows = await Q.ManyAsync(db, $"""
            SELECT i.id, i.code, i.name, i.kind, i.unit, i.unit_price, i.tax_code, i.wht_type_code, i.usage_sales, i.usage_purchase, i.expense_category, i.active
            FROM teas.items i WHERE i.company_id = @c AND i.active {(usage == "sales" ? "AND i.usage_sales" : usage == "purchase" ? "AND i.usage_purchase" : "")}
              {(text is null ? "" : "AND strpos(lower(i.name || ' ' || i.code), @q) > 0")}
            ORDER BY i.code COLLATE teas.code_natural, i.id LIMIT @l
            """, Item, ct, [.. ps]);
        return new(rows);
    }

    static Row Item(NpgsqlDataReader r)
    {
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        return new Row
        {
            ["id"] = r.GetGuid(0).ToString(), ["code"] = r.GetString(1), ["name"] = r.GetString(2), ["kind"] = r.GetString(3), ["unit"] = r.GetString(4),
            ["unitPrice"] = (r.IsDBNull(5) ? 0m : r.GetDecimal(5)).ToString("F2", System.Globalization.CultureInfo.InvariantCulture), ["taxCode"] = S(6) ?? "EX",
            ["usage"] = new Row { ["sales"] = r.GetBoolean(8), ["purchase"] = r.GetBoolean(9) }, ["active"] = r.GetBoolean(11),
        }.Opt("whtTypeCode", S(7)).Opt("expenseCategory", S(10));
    }

    static readonly (string Label, string? Href, string? Type)[] Pages =
    [
        ("หน้าหลัก", "/", null), ("ใบกำกับภาษี", null, "TI"), ("ใบเสนอราคา", null, "QT"), ("ใบเสร็จรับเงิน", null, "RC"), ("ลูกค้า", "/master/customers", null), ("สินค้าและบริการ", "/master/items", null),
    ];

    /// <summary>Route 8. <paramref name="held"/> = the caller's rights (doc hits need <c>doc.&lt;T&gt;.read</c>, party hits <c>party.read</c>). Empty q = no hits.</summary>
    public async Task<LookupPage> SearchAsync(string? q, IReadOnlySet<string> held, CancellationToken ct)
    {
        var text = Text(q);
        if (text is null) return new([]);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var hits = new List<Row>();
        var readable = DocScreens.Types.Keys.Where(t => held.Contains($"doc.{t}.read")).ToArray();
        if (readable.Length > 0)
            foreach (var d in await Q.ManyAsync(db, """
                SELECT d.id, d.type, d.number, d.party ->> 'name' FROM teas.documents d
                WHERE d.company_id = @c AND d.number IS NOT NULL AND (d.header ->> 'obBatchId') IS NULL AND lower(d.number) LIKE @p AND d.type = ANY(@t)
                ORDER BY d.number LIMIT 5
                """, r => (Id: r.GetGuid(0).ToString(), Type: r.GetString(1), Number: r.GetString(2), Party: r.IsDBNull(3) ? "" : r.GetString(3)), ct,
                TxSql.P("c", Company), TxSql.P("p", Like(text) + "%"), TxSql.P("t", readable)))
                hits.Add(new Row { ["kind"] = "doc", ["id"] = d.Id, ["label"] = $"{d.Number} · {d.Party}" }.Opt("href", DocScreens.Types.TryGetValue(d.Type, out var t) ? $"{t.BasePath}/{d.Id}" : null));
        if (held.Contains("party.read"))
            foreach (var p in await Q.ManyAsync(db, """
                SELECT id, kind, name FROM teas.parties WHERE company_id = @c AND strpos(lower(name), @q) > 0 ORDER BY name LIMIT 5
                """, r => (Id: r.GetGuid(0).ToString(), Kind: r.GetString(1), Name: r.GetString(2)), ct, TxSql.P("c", Company), TxSql.P("q", text)))
                hits.Add(new Row { ["kind"] = "party", ["id"] = p.Id, ["label"] = p.Name }.Opt("href", p.Kind == "employee" ? null : $"/master/{(p.Kind == "customer" ? "customers" : "vendors")}/{p.Id}"));
        var vat = await Q.ScalarAsync<bool>(db, "SELECT vat_registered FROM teas.companies WHERE id = @c", ct, TxSql.P("c", Company));
        foreach (var (label, href, type) in Pages.Where(p => p.Label.ToLowerInvariant().Contains(text)))
        {
            var h = type is null ? href : DocScreens.Available(type, vat) ? DocScreens.Types[type].BasePath : null;
            if (h is not null) hits.Add(new Row { ["kind"] = "page", ["id"] = h, ["label"] = label, ["href"] = h });
        }
        return new(hits);
    }

    static string Like(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
