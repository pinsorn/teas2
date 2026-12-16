using System.Security.Cryptography;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;

namespace Teas.Migrator;

/// <summary>
/// SP4.1 4.5 / 4.9: the chart-of-accounts template catalog (one GLOBAL row per code and version, filled from the embedded
/// <c>Catalog/ledger-template.thai-sme.v1.json</c> on every migrate) and the operator verb <c>seed-ledger</c> that gives a company created before the
/// ledger shipped its starting rows. The file is the single source; the frontend vitest <c>ledger-template.test.ts</c> proves it equals the mock fixtures.
/// </summary>
public static class LedgerCatalog
{
    const string Resource = "ledger-template.thai-sme.v1.json";

    static byte[] Bytes()
    {
        using var s = typeof(LedgerCatalog).Assembly.GetManifestResourceStream(Resource) ?? throw new InvalidOperationException("embedded resource " + Resource + " is missing");
        using var m = new MemoryStream();
        s.CopyTo(m);
        return m.ToArray();
    }

    /// <summary>sha256 of the file's bytes, as stored in <c>ledger_templates.sha256</c> and printed by <c>migrate</c> (deploy probe step 1).</summary>
    public static string Sha256Hex => Convert.ToHexStringLower(SHA256.HashData(Bytes()));

    /// <summary>Idempotent. A published (code, version) is never replaced: a changed file needs a new version, so a company seeded earlier can be told apart from a later one.</summary>
    public static async Task SyncAsync(string migratorConnectionString)
    {
        var bytes = Bytes();
        using var doc = JsonDocument.Parse(bytes);
        var code = doc.RootElement.GetProperty("code").GetString()!;
        var version = doc.RootElement.GetProperty("version").GetInt32();
        var hash = SHA256.HashData(bytes);
        await using var conn = new NpgsqlConnection(migratorConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO teas.ledger_templates (code, version, body, sha256) VALUES (@c, @v, @b, @h) ON CONFLICT (code, version) DO NOTHING;
            SELECT sha256 FROM teas.ledger_templates WHERE code = @c AND version = @v
            """, conn);
        cmd.Parameters.AddWithValue("c", code);
        cmd.Parameters.AddWithValue("v", version);
        cmd.Parameters.Add(new NpgsqlParameter("b", NpgsqlDbType.Jsonb) { Value = System.Text.Encoding.UTF8.GetString(bytes) });
        cmd.Parameters.AddWithValue("h", hash);
        var stored = (byte[])(await cmd.ExecuteScalarAsync())!;
        if (!stored.AsSpan().SequenceEqual(hash))
            throw new InvalidOperationException($"ledger template {code} v{version} is already published with another hash: change the file's version, never its content under the same version");
    }

    /// <summary>The business year (Thailand, UTC+7, no DST) of a database clock reading. Pure, so it does not depend on the session TimeZone.</summary>
    public static int BusinessYear(DateTimeOffset databaseNow) => databaseNow.ToOffset(TimeSpan.FromHours(7)).Year;

    /// <summary><c>seed-ledger --company &lt;id&gt; | --all-missing</c>. Only a company with 0 accounts is seeded, so a second run inserts nothing.</summary>
    public static async Task<int> SeedAsync(string[] args, string connectionString, TextWriter output, TextWriter error)
    {
        string? Opt(string name) { var i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1].Trim() : null; }
        var all = args.Contains("--all-missing");
        Guid? only = null;
        if (Opt("--company") is { } text)
        {
            if (!Guid.TryParse(text, out var g)) { error.WriteLine("seed-ledger: --company needs a company id"); return 2; }
            only = g;
        }
        if (all == only.HasValue) { error.WriteLine("seed-ledger: give exactly one of --company <id> | --all-missing"); return 2; }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        int seeded = 0, skipped = 0, matched = 0;
        // the business year: the database clock (the CLI has no TimeProvider, like AuthCli)
        int year;
        await using (var q = new NpgsqlCommand("SELECT now()", conn))
        await using (var r = await q.ExecuteReaderAsync()) { await r.ReadAsync(); year = BusinessYear(r.GetFieldValue<DateTimeOffset>(0)); }
        await TenantScope.ForEachCompanyAsync(conn, async (id, tx) =>
        {
            if (only is { } o && o != id) return 0;
            matched++;
            await using (var has = new NpgsqlCommand("SELECT count(*) FROM teas.accounts", conn, tx))   // RLS: this company's rows only
                if ((long)(await has.ExecuteScalarAsync())! > 0) { skipped++; output.WriteLine($"seed-ledger: {id}: has accounts, skipped"); return 0; }
            var counts = await LedgerSeed.InsertAsync(conn, tx, id, year, CancellationToken.None);
            seeded++;
            output.WriteLine($"seed-ledger: {id}: {counts}");
            return counts.Accounts + counts.PostingRules + counts.Categories + counts.DimensionTypes + counts.DimensionValues + counts.Periods;
        });
        if (only.HasValue && matched == 0) { error.WriteLine($"seed-ledger: no company {only}"); return 1; }
        output.WriteLine($"seed-ledger: {seeded} seeded, {skipped} skipped");
        return 0;
    }
}
