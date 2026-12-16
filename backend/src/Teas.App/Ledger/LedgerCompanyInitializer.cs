using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Platform.Companies;
using Teas.Domain;

namespace Teas.App.Ledger;

/// <summary>What one company got from the template (spec 12: 69 / 54 / 9 / 2 / 5 / 12 for thai-sme v1).</summary>
public sealed record LedgerSeedCounts(int Accounts, int PostingRules, int Categories, int DimensionTypes, int DimensionValues, int Periods)
{
    public override string ToString() =>
        $"accounts {Accounts}, posting rules {PostingRules}, categories {Categories}, dimension types {DimensionTypes}, dimension values {DimensionValues}, periods {Periods}";
}

/// <summary>
/// The one routine that writes a company's ledger starting rows from the <c>thai-sme</c> catalog row: used by <see cref="LedgerCompanyInitializer"/> (inside the
/// company-create transaction) and by the migrator's <c>seed-ledger</c> verb (per company, in its own transaction). The caller's transaction must already
/// carry the company's RLS scope: an insert before it fails WITH CHECK (42501). Every statement's row count is checked against the template, so a
/// missing catalog row or a rule that names an unknown account throws instead of leaving a company with a half chart.
/// </summary>
public static class LedgerSeed
{
    public const string TemplateCode = "thai-sme";

    public static async Task<LedgerSeedCounts> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, Guid company, int year, CancellationToken ct)
    {
        string body;
        await using (var q = new NpgsqlCommand("SELECT body::text FROM teas.ledger_templates WHERE code = @k ORDER BY version DESC LIMIT 1", conn, tx))
        {
            q.Parameters.AddWithValue("k", TemplateCode);
            body = await q.ExecuteScalarAsync(ct) as string
                ?? throw new InvalidOperationException($"ledger template '{TemplateCode}' is missing from teas.ledger_templates (run the migrator)");
        }
        using var doc = JsonDocument.Parse(body);
        int Expect(string array) => doc.RootElement.GetProperty(array).GetArrayLength();

        async Task<int> Run(string what, int expected, string sql)
        {
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("c", company);
            cmd.Parameters.Add(new NpgsqlParameter("t", NpgsqlDbType.Jsonb) { Value = body });
            cmd.Parameters.AddWithValue("y", year.ToString());
            var n = await cmd.ExecuteNonQueryAsync(ct);
            if (n != expected) throw new InvalidOperationException($"ledger seed of company {company}: {what} inserted {n}, the template has {expected}");
            return n;
        }

        // parents are looked up by code inside the same statement; the generated ids are shared by both sides of the join (the CTE is materialized: it is volatile)
        var accounts = await Run("accounts", Expect("accounts"), """
            WITH src AS (
              SELECT gen_random_uuid() AS id, a.* FROM jsonb_to_recordset(@t -> 'accounts')
                AS a(code text, "nameTh" text, "nameEn" text, class text, "subClass" text, parent text, postable boolean,
                     "controlRole" text, "dbdLine" text, "pnd50Box" text, "dimensionRules" jsonb))
            INSERT INTO teas.accounts (company_id, id, code, name_th, name_en, parent_id, postable, class, sub_class, control_role, dbd_line, pnd50_box, dimension_rules)
            SELECT @c, s.id, s.code, s."nameTh", s."nameEn", p.id, s.postable, s.class, s."subClass", s."controlRole", s."dbdLine", s."pnd50Box", coalesce(s."dimensionRules", '{}'::jsonb)
            FROM src s LEFT JOIN src p ON p.code = s.parent
            WHERE s.parent IS NULL OR p.id IS NOT NULL
            """);
        var rules = await Run("posting rules", Expect("postingRules"), """
            INSERT INTO teas.posting_rules (company_id, level, key, role, account_id)
            SELECT @c, r.level, r.key, r.role, a.id
            FROM jsonb_to_recordset(@t -> 'postingRules') AS r(level text, key text, role text, "accountCode" text)
            JOIN teas.accounts a ON a.company_id = @c AND a.code = r."accountCode"
            """);   // the category-level Expense rule is the category's account: one fact, no column on expense_categories
        var categories = await Run("categories", Expect("expenseCategories"), """
            INSERT INTO teas.expense_categories (company_id, code, name_th, recoverable_vat, capex, asset_class)
            SELECT @c, k.code, k."nameTh", k."recoverableVat", coalesce(k.capex, false), k."assetClass"
            FROM jsonb_to_recordset(@t -> 'expenseCategories') AS k(code text, "nameTh" text, "recoverableVat" boolean, capex boolean, "assetClass" text)
            """);
        var types = await Run("dimension types", Expect("dimensionTypes"), """
            INSERT INTO teas.dimension_types (company_id, key, name_th)
            SELECT @c, d.key, d."nameTh" FROM jsonb_to_recordset(@t -> 'dimensionTypes') AS d(key text, "nameTh" text)
            """);
        var values = await Run("dimension values", Expect("dimensionValues"), """
            INSERT INTO teas.dimension_values (company_id, type_key, code, name_th, active)
            SELECT @c, v."typeKey", v.code, v."nameTh", coalesce(v.active, true)
            FROM jsonb_to_recordset(@t -> 'dimensionValues') AS v("typeKey" text, code text, "nameTh" text, active boolean)
            """);
        var periods = await Run("periods", 12, """
            INSERT INTO teas.periods (company_id, month, status)
            SELECT @c, @y || '-' || lpad(m::text, 2, '0'), 'open' FROM generate_series(1, 12) AS m
            """);
        return new LedgerSeedCounts(accounts, rules, categories, types, values, periods);
    }
}

/// <summary>Spec 4.8, Order 100: the ledger starts a company with the thai-sme chart, posting rules, categories, dimensions and the business year's twelve periods.</summary>
public sealed class LedgerCompanyInitializer(TeasDbContext db, TimeProvider clock) : ICompanyInitializer
{
    public int Order => 100;

    public async Task InitAsync(Guid companyId, CancellationToken ct)
    {
        var tx = (NpgsqlTransaction)(db.Database.CurrentTransaction?.GetDbTransaction()
            ?? throw new InvalidOperationException("a company initializer runs inside the company-create transaction"));
        await LedgerSeed.InsertAsync((NpgsqlConnection)tx.Connection!, tx, companyId, BusinessDate.Today(clock).Value.Year, ct);
    }
}
