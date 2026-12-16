using Npgsql;
using Teas.App.Platform;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L1 (spec 4.9, L-I1 DB side, L-I2). Raw SQL as teas_app: the posting kernel is L2, so nothing else can write a journal row yet.
public sealed class LedgerSchemaTests : IAsyncLifetime
{
    DbClone _db = null!;
    public async Task InitializeAsync() => _db = await TestDb.CloneAsync();
    public async Task DisposeAsync() => await _db.DisposeAsync();

    static ScopeState In(Guid company) => new(company, null, false);

    static async Task<int> Sql(NpgsqlConnection c, NpgsqlTransaction t, string sql, params (string, object)[] ps)
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
        return await cmd.ExecuteNonQueryAsync();
    }

    static async Task<string> StateOfAsync(NpgsqlConnection c, NpgsqlTransaction t, string sql, params (string, object)[] ps) =>
        (await Assert.ThrowsAsync<PostgresException>(() => Sql(c, t, sql, ps))).SqlState;

    /// <summary>A company with one row in each ledger table the tests touch (the same rows S9 uses).</summary>
    async Task<Guid> SeedAsync()
    {
        var company = await PlatformTestHost.NewCompanyAsync(_db);
        await _db.AsAppAsync(In(company), async (c, t) =>
        {
            foreach (var table in new[] { "accounts", "journal_entries", "journal_lines", "periods", "period_reopens", "year_closes" })
                await TenantRowFactory.Inserts[table](c, t, company);   // journal_entries: entry id = company id, 2 lines; journal_lines: another entry with 2 lines
            return 0;
        }, commit: true);
        return company;
    }

    /// <summary>An entry (id <paramref name="entry"/>) with one debit and one credit line on the account whose id is the company id.</summary>
    static Task EntryAsync(NpgsqlConnection c, NpgsqlTransaction t, Guid company, Guid entry, decimal dr, decimal cr, string placement = "strict", bool late = false) => Sql(c, t, """
        INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, placement, late, line_count)
          VALUES (@c, @e, 'test', gen_random_uuid(), 1, 'original', DATE '2026-01-15', @p, @l, 2);
        INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
          VALUES (@c, @e, 1, @c, '1110', 'เงินสด', @dr, 0, 't'), (@c, @e, 2, @c, '1110', 'เงินสด', 0, @cr, 't')
        """, ("c", company), ("e", entry), ("p", placement), ("l", late), ("dr", dr), ("cr", cr));

    // ---- L-I2: append-only for the app role AND the owner

    public static TheoryData<string, string> Statements() => new()
    {
        { "journal_entries", "UPDATE teas.journal_entries SET kind = 'x'" },
        { "journal_entries", "DELETE FROM teas.journal_entries" },
        { "journal_entries", "TRUNCATE teas.journal_entries" },
        { "journal_entries", "TRUNCATE teas.journal_entries CASCADE" },
        { "journal_lines", "UPDATE teas.journal_lines SET rule = 'x'" },
        { "journal_lines", "DELETE FROM teas.journal_lines" },
        { "journal_lines", "TRUNCATE teas.journal_lines" },
        { "period_reopens", "UPDATE teas.period_reopens SET reason = 'x'" },
        { "period_reopens", "DELETE FROM teas.period_reopens" },
        { "period_reopens", "TRUNCATE teas.period_reopens" },
    };

    [Theory]
    [MemberData(nameof(Statements))]
    public async Task L_I2_UpdateDeleteTruncateAreRefusedForTheAppRole(string table, string sql)
    {
        Assert.Contains(table, sql);
        var company = await SeedAsync();
        Assert.Equal("42501", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, sql)));   // no UPDATE / DELETE / TRUNCATE grant
        Assert.True(await PlatformTestHost.CountAsync(_db, table) >= 1);
    }

    [Theory]
    [MemberData(nameof(Statements))]
    public async Task L_I2_UpdateDeleteTruncateRaiseForTheOwnerToo(string table, string sql)
    {
        Assert.Contains(table, sql);
        var company = await SeedAsync();
        await using var c = await _db.OpenMigratorAsync();
        await using var tx = await c.BeginTransactionAsync();
        await TenantScope.ApplyAsync(c, tx, In(company));   // FORCE RLS applies to the owner: without the scope no row is visible
        var state = await StateOfAsync(c, tx, sql);
        // 23001 = forbid_modify(). A plain TRUNCATE of journal_entries is stopped one step earlier by the foreign keys that point at it (0A000); CASCADE reaches journal_lines' trigger.
        Assert.True(state == "23001" || (state == "0A000" && sql == "TRUNCATE teas.journal_entries"), $"{sql} gave {state}");
        Assert.True(await PlatformTestHost.CountAsync(_db, table) >= 1);
    }

    // ---- L-I1 (DB side): an unbalanced entry fails at COMMIT; the balanced twin commits

    [Fact]
    public async Task L_I1_ABalancedEntryCommitsAndAnUnbalancedOneFailsAtCommit()
    {
        var company = await SeedAsync();
        var good = Guid.NewGuid();
        await _db.AsAppAsync(In(company), async (c, t) => { await EntryAsync(c, t, company, good, 100.00m, 100.00m); return 0; }, commit: true);
        Assert.Equal(2, await PlatformTestHost.CountAsync(_db, "journal_lines", $"entry_id = '{good}'"));

        var bad = Guid.NewGuid();
        var e = await Assert.ThrowsAsync<PostgresException>(() =>
            _db.AsAppAsync(In(company), async (c, t) => { await EntryAsync(c, t, company, bad, 100.00m, 90.00m); return 0; }, commit: true));   // every statement succeeds; COMMIT refuses
        Assert.Contains("ledger.invariant", e.MessageText);
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "journal_entries", $"id = '{bad}'"));
        Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "journal_lines", $"entry_id = '{bad}'"));
    }

    [Fact]
    public async Task L_I1_ALineMustCarryExactlyOneSideAndNeverNegative()
    {
        var company = await SeedAsync();
        foreach (var (dr, cr) in new[] { (0m, 0m), (5m, 5m), (-5m, 0m), (0m, -5m) })
            Assert.Equal("23514", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, """
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                VALUES (@c, @c, 9, @c, '1110', 'เงินสด', @dr, @cr, 't')
                """, ("c", company), ("dr", dr), ("cr", cr))));
    }

    // ---- the balance guard also watches the LINES (spec 4.9, amended after the L1 review): a stored entry never changes

    static Task LineAsync(NpgsqlConnection c, NpgsqlTransaction t, Guid company, Guid entry, int no, decimal dr, decimal cr) => Sql(c, t, """
        INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
        VALUES (@c, @e, @n, @c, '1110', 'เงินสด', @dr, @cr, 't')
        """, ("c", company), ("e", entry), ("n", no), ("dr", dr), ("cr", cr));

    [Fact]
    public async Task L_I1_ALineAppendedToACommittedEntryFailsAtCommit()
    {
        var company = await SeedAsync();   // entry id = company id, 2 balanced lines
        var e = await Assert.ThrowsAsync<PostgresException>(() =>
            _db.AsAppAsync(In(company), async (c, t) => { await LineAsync(c, t, company, company, 3, 5m, 0m); return 0; }, commit: true));
        Assert.Contains("ledger.invariant", e.MessageText);
        Assert.Equal(2, await PlatformTestHost.CountAsync(_db, "journal_lines", $"entry_id = '{company}'"));
    }

    [Fact]
    public async Task L_I2_ABalancedPairAppendedToACommittedEntryFailsAtCommit()
    {
        var company = await SeedAsync();
        var e = await Assert.ThrowsAsync<PostgresException>(() =>
            _db.AsAppAsync(In(company), async (c, t) => { await LineAsync(c, t, company, company, 3, 5m, 0m); await LineAsync(c, t, company, company, 4, 0m, 5m); return 0; }, commit: true));
        Assert.Contains("ledger.invariant", e.MessageText);
        Assert.Equal(2, await PlatformTestHost.CountAsync(_db, "journal_lines", $"entry_id = '{company}'"));
    }

    // A deferred trigger runs under the GUC current AT COMMIT: a balanced entry committed outside its company's scope is refused, not trusted to RLS.
    [Fact]
    public async Task L_I1_TheCheckFailsClosedWhenTheScopeChangesBeforeCommit()
    {
        var company = await SeedAsync();
        var other = await PlatformTestHost.NewCompanyAsync(_db);
        foreach (var after in new[] { ScopeState.None, In(other) })
        {
            var id = Guid.NewGuid();
            var e = await Assert.ThrowsAsync<PostgresException>(() => _db.AsAppAsync(In(company), async (c, t) =>
            {
                await EntryAsync(c, t, company, id, 10m, 10m);   // balanced
                await TenantScope.ApplyAsync(c, t, after, force: true);
                return 0;
            }, commit: true));
            Assert.Contains("outside its company scope", e.MessageText);
            Assert.Equal(0, await PlatformTestHost.CountAsync(_db, "journal_entries", $"id = '{id}'"));
        }
    }

    [Fact]
    public async Task L_I1_ABalancedEntryStillCommitsUnderTheSystemScope()
    {
        var company = await SeedAsync();
        var id = Guid.NewGuid();
        await _db.AsAppAsync(In(company), async (c, t) =>
        {
            await EntryAsync(c, t, company, id, 10m, 10m);
            await TenantScope.ApplyAsync(c, t, new ScopeState(null, null, true), force: true);   // e.g. a scope restored to a system outer scope before COMMIT
            return 0;
        }, commit: true);
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "journal_entries", $"id = '{id}'"));
    }

    [Fact]
    public async Task L_I1_AnEntryWithNoLinesFails()
    {
        var company = await SeedAsync();
        const string insert = "INSERT INTO teas.journal_entries (company_id, source_kind, source_id, seq, kind, date, placement, line_count) VALUES (@c, @k, gen_random_uuid(), 1, 'original', DATE '2026-01-15', @p, @n)";
        // it claims two lines, has none
        var e = await Assert.ThrowsAsync<PostgresException>(() => _db.AsAppAsync(In(company), async (c, t) => { await Sql(c, t, insert, ("c", company), ("k", "test"), ("p", "strict"), ("n", 2)); return 0; }, commit: true));
        Assert.Contains("ledger.invariant", e.MessageText);
        // claiming none is refused too, except as the year close (the twin)
        Assert.Equal("23514", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, insert, ("c", company), ("k", "test"), ("p", "strict"), ("n", 0))));
        Assert.Equal("23514", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, insert, ("c", company), ("k", "test"), ("p", "strict"), ("n", 1))));
        await _db.AsAppAsync(In(company), async (c, t) => { await Sql(c, t, insert, ("c", company), ("k", "year_close"), ("p", "year_close"), ("n", 0)); return 0; }, commit: true);
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "journal_entries", "placement = 'year_close' AND line_count = 0 AND source_kind = 'year_close'"));
    }

    [Fact]
    public async Task L_I1_SetConstraintsImmediateCannotSkipTheCheck()
    {
        var company = await SeedAsync();
        var state = await _db.AsAppAsync(In(company), async (c, t) =>
        {
            await Sql(c, t, "SET CONSTRAINTS ALL IMMEDIATE");
            return await StateOfAsync(c, t, """
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                VALUES (@c, @c, 3, @c, '1110', 'เงินสด', 5, 0, 't')
                """, ("c", company));
        });
        Assert.Equal("P0001", state);   // the line's own trigger fires at once and refuses
    }

    [Theory]
    [InlineData("Test", "original")]
    [InlineData("test", "Original")]
    [InlineData("bogus", "original")]
    [InlineData("test", "bogus")]
    public async Task SourceKindAndKindTakeOnlyTheirWireValues(string source, string kind)
    {
        var company = await SeedAsync();
        Assert.Equal("23514", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t,
            "INSERT INTO teas.journal_entries (company_id, source_kind, source_id, seq, kind, date, placement, line_count) VALUES (@c, @s, gen_random_uuid(), 9, @k, DATE '2026-01-15', 'strict', 2)",
            ("c", company), ("s", source), ("k", kind))));
    }

    // ---- placement (R4): four values only; `late` only with the late placement

    [Theory]
    [InlineData("strict", false)]
    [InlineData("late", false)]
    [InlineData("late", true)]
    [InlineData("at_date", false)]
    [InlineData("year_close", false)]
    public async Task PlacementOfTheFourValuesCommits(string placement, bool late)
    {
        var company = await SeedAsync();
        var id = Guid.NewGuid();
        await _db.AsAppAsync(In(company), async (c, t) => { await EntryAsync(c, t, company, id, 10m, 10m, placement, late); return 0; }, commit: true);
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "journal_entries", $"id = '{id}' AND placement = '{placement}' AND late = {late.ToString().ToLowerInvariant()}"));
    }

    [Theory]
    [InlineData("bogus", false)]
    [InlineData("Strict", false)]
    [InlineData("strict", true)]       // late = true only with placement = late
    [InlineData("year_close", true)]
    public async Task APlacementOutsideTheFourValuesOrALateFlagWithoutTheLatePlacementFailsTheCheck(string placement, bool late)
    {
        var company = await SeedAsync();
        Assert.Equal("23514", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t,
            "INSERT INTO teas.journal_entries (company_id, source_kind, source_id, seq, kind, date, placement, late, line_count) VALUES (@c, 'test', gen_random_uuid(), 7, 'original', DATE '2026-01-15', @p, @l, 2)",
            ("c", company), ("p", placement), ("l", late))));
    }

    // ---- year_closes: only the reopen columns, once

    const string Reopen = "UPDATE teas.year_closes SET reopened_at = now(), reopen_reason = 'r', reopened_by = '{}', reversal_entry_id = company_id WHERE reopened_at IS NULL";

    [Fact]
    public async Task YearCloseRefusesAnUpdateOfAnyColumnButTheReopenOnes()
    {
        var company = await SeedAsync();
        foreach (var set in new[] { "net = 5", "year = 2027", "date = DATE '2026-12-30'", "entry_id = gen_random_uuid()", "closed_by = '{\"x\":1}'", "closed_at = now()" })
            Assert.Equal("23001", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, $"UPDATE teas.year_closes SET {set}")));   // a column that is not a reopen column
    }

    [Theory]
    [InlineData("reopened_at = now()")]
    [InlineData("reopened_at = now(), reopen_reason = 'r', reopened_by = '{}'")]                                   // no reversal entry
    [InlineData("reopened_at = now(), reopened_by = '{}', reversal_entry_id = company_id")]                        // no reason
    [InlineData("reopen_reason = 'r', reopened_by = '{}', reversal_entry_id = company_id")]                        // no reopened_at
    public async Task YearCloseRefusesAPartialReopen(string set)
    {
        var company = await SeedAsync();
        Assert.Equal("23001", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, $"UPDATE teas.year_closes SET {set}")));
    }

    [Fact]
    public async Task YearCloseReopenIsAllowedFromLiveThenFrozen()
    {
        var company = await SeedAsync();
        Assert.Equal(1, await _db.AsAppAsync(In(company), (c, t) => Sql(c, t, Reopen), commit: true));   // the twin: the allowed update goes through
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "year_closes", "reopened_at IS NOT NULL AND reopen_reason = 'r' AND reversal_entry_id IS NOT NULL"));
        Assert.Equal("23001", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, "UPDATE teas.year_closes SET reopen_reason = 'again'")));
        Assert.Equal("23001", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, "UPDATE teas.year_closes SET reopened_at = NULL")));
        Assert.Equal("42501", await _db.AsAppAsync(In(company), (c, t) => StateOfAsync(c, t, "DELETE FROM teas.year_closes")));
    }

    // ---- the catalog is read-only for the app role

    [Fact]
    public async Task TheTemplateCatalogIsReadableAndNotWritableByTheAppRole()
    {
        Assert.Equal(1, await _db.AsAppAsync(ScopeState.None, async (c, t) => (long)(await new NpgsqlCommand("SELECT count(*) FROM teas.ledger_templates WHERE code = 'thai-sme' AND version = 1", c, t).ExecuteScalarAsync())!));
        foreach (var sql in new[] { "UPDATE teas.ledger_templates SET version = 2", "DELETE FROM teas.ledger_templates", "INSERT INTO teas.ledger_templates VALUES ('x', 1, '{}', sha256('x'))" })
            Assert.Equal("42501", await _db.AsAppAsync(ScopeState.None, (c, t) => StateOfAsync(c, t, sql)));   // a failed statement aborts its transaction: one each
    }
}
