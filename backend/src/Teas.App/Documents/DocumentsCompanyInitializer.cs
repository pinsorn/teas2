using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Teas.App.Platform.Companies;
using Teas.Domain.Platform;

namespace Teas.App.Documents;

/// <summary>What one company got (spec 4.15): one approval rule per approvable type, and its settlement tolerance.</summary>
public sealed record DocumentsSeedCounts(int ApprovalRules, int ToleranceRows)
{
    public override string ToString() => $"approval rules {ApprovalRules}, settlement tolerance {ToleranceRows}";
}

/// <summary>
/// The one routine that writes a company's documents starting rows: used by <see cref="DocumentsCompanyInitializer"/> (inside the company-create transaction)
/// and by the migrator's <c>seed-documents</c> verb (per company, in its own transaction). The caller's transaction must already carry the company's RLS scope:
/// an insert before it fails WITH CHECK (42501). <c>ON CONFLICT DO NOTHING</c> makes a second run insert nothing.
/// </summary>
public static class DocumentsSeed
{
    /// <summary>Q-D2: every document type with an approve right (<c>doc.&lt;T&gt;.approve</c> in the permission catalog) gets a rule row, OFF, self-approval on (the mock's default).
    /// Every company gets ALL of them ("one approval row per approvable type for every company"): D5's read filters to the types the company can use now, so a later
    /// change of VAT registration needs no new rows.</summary>
    public static IReadOnlyList<string> ApprovableTypes { get; } = PermissionCatalog.All
        .Select(p => Regex.Match(p.Code, @"^doc\.([A-Z]+)\.approve$"))
        .Where(m => m.Success).Select(m => m.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToList();

    /// <summary>P-09 / D-F22: a new company starts at rounding 1.00 and small write-off 100.00.</summary>
    public static async Task<DocumentsSeedCounts> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, Guid company, CancellationToken ct)
    {
        async Task<int> Run(string sql, Action<NpgsqlCommand> bind)
        {
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("c", company);
            bind(cmd);
            return await cmd.ExecuteNonQueryAsync(ct);
        }
        var rules = await Run("""
            INSERT INTO teas.approval_rules (company_id, doc_type, enabled, self_approval)
            SELECT @c, t, false, true FROM unnest(@t) AS t ON CONFLICT DO NOTHING
            """, cmd => cmd.Parameters.AddWithValue("t", ApprovableTypes.ToArray()));
        var tolerance = await Run("INSERT INTO teas.settlement_tolerance (company_id, rounding, small_write_off) VALUES (@c, 1.00, 100.00) ON CONFLICT DO NOTHING", _ => { });
        return new DocumentsSeedCounts(rules, tolerance);
    }
}

/// <summary>Spec 4.15, Order 200: documents start a company after the ledger (Order 100) with its approval rules and settlement tolerance.</summary>
public sealed class DocumentsCompanyInitializer(TeasDbContext db) : ICompanyInitializer
{
    public int Order => 200;

    public async Task InitAsync(Guid companyId, CancellationToken ct)
    {
        var tx = (NpgsqlTransaction)(db.Database.CurrentTransaction?.GetDbTransaction()
            ?? throw new InvalidOperationException("a company initializer runs inside the company-create transaction"));
        var n = await DocumentsSeed.InsertAsync((NpgsqlConnection)tx.Connection!, tx, companyId, ct);
        if (n.ApprovalRules != DocumentsSeed.ApprovableTypes.Count || n.ToleranceRows != 1)
            throw new InvalidOperationException($"documents seed of company {companyId} inserted {n}, expected {DocumentsSeed.ApprovableTypes.Count} approval rules and 1 tolerance row");
    }
}
