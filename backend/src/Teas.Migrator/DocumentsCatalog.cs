using Npgsql;
using Teas.App;
using Teas.App.Documents;
using Teas.App.Platform;

namespace Teas.Migrator;

/// <summary>
/// SP4.2 4.15: the operator verb <c>seed-documents --company &lt;id&gt; | --all-missing</c> gives a company created before SP4.2 deployed the rows the
/// <see cref="DocumentsCompanyInitializer"/> writes (run once when D1 deploys, after <c>seed-ledger --all-missing</c>). Number counters are created at first
/// allocation, so nothing else is missing. A second run inserts nothing.
/// </summary>
public static class DocumentsCatalog
{
    public static async Task<int> SeedAsync(string[] args, string connectionString, TextWriter output, TextWriter error)
    {
        string? Opt(string name) { var i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1].Trim() : null; }
        var all = args.Contains("--all-missing");
        Guid? only = null;
        if (Opt("--company") is { } text)
        {
            if (!Guid.TryParse(text, out var g)) { error.WriteLine("seed-documents: --company needs a company id"); return 2; }
            only = g;
        }
        if (all == only.HasValue) { error.WriteLine("seed-documents: give exactly one of --company <id> | --all-missing"); return 2; }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        int seeded = 0, skipped = 0, matched = 0;
        await TenantScope.ForEachCompanyAsync(conn, async (id, tx) =>
        {
            if (only is { } o && o != id) return 0;
            matched++;
            var counts = await DocumentsSeed.InsertAsync(conn, tx, id, CancellationToken.None);   // RLS: this company's rows only; existing rows are kept
            await using (var check = new NpgsqlCommand("SELECT (SELECT count(*) FROM teas.approval_rules), (SELECT count(*) FROM teas.settlement_tolerance)", conn, tx))   // §4.15: the verb asserts the counts
            await using (var r = await check.ExecuteReaderAsync())
            {
                await r.ReadAsync();
                if (r.GetInt64(0) < DocumentsSeed.ApprovableTypes.Count || r.GetInt64(1) != 1)
                    throw new InvalidOperationException($"seed-documents: company {id} has {r.GetInt64(0)} approval rules (need {DocumentsSeed.ApprovableTypes.Count}) and {r.GetInt64(1)} tolerance rows (need 1) after seeding");
            }
            if (counts.ApprovalRules + counts.ToleranceRows == 0) { skipped++; output.WriteLine($"seed-documents: {id}: nothing missing, skipped"); return 0; }
            seeded++;
            output.WriteLine($"seed-documents: {id}: {counts}");
            return counts.ApprovalRules + counts.ToleranceRows;
        });
        if (only.HasValue && matched == 0) { error.WriteLine($"seed-documents: no company {only}"); return 1; }
        output.WriteLine($"seed-documents: {seeded} seeded, {skipped} skipped");
        return 0;
    }
}
