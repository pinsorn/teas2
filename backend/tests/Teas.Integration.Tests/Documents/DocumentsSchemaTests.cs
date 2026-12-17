using Npgsql;
using Teas.Api.Startup;
using Teas.App.Platform;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Documents;

// SP4.2 D1 (spec 4.14 triggers, D-F19). Raw SQL as teas_app (and as the owner for the append-only tables): the engine arrives in D4, so only SQL can write a document row yet.
// Each attempt runs in its own rolled-back transaction under the company's scope, so one failing statement never poisons the next.
public sealed class DocumentsSchemaTests : IAsyncLifetime
{
    DbClone _db = null!;
    public async Task InitializeAsync() => _db = await TestDb.CloneAsync();
    public async Task DisposeAsync() => await _db.DisposeAsync();

    static ScopeState In(Guid company) => new(company, null, false);

    static async Task<int> Sql(NpgsqlConnection c, NpgsqlTransaction t, string sql, params (string, object?)[] ps)
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        return await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>The SQLSTATE the statement fails with after <paramref name="arrange"/>, or null when it succeeds (rolled back either way).</summary>
    async Task<string?> TryAsync(Guid co, Func<NpgsqlConnection, NpgsqlTransaction, Task> arrange, string sql, params (string, object?)[] ps) =>
        await _db.AsAppAsync(In(co), async (c, t) =>
        {
            await arrange(c, t);
            try { await Sql(c, t, sql, ps); return (string?)null; }
            catch (PostgresException e) { return e.SqlState; }
        });

    const string Header = """{"partyId":"p1","notes":"a","reference":"r0","dueDate":"2026-01-31"}""";

    /// <summary>A document with every body column filled, so a test has something to change. company, id, type, class, status, number, header are the parameters.</summary>
    static Task<int> DocAsync(NpgsqlConnection c, NpgsqlTransaction t, Guid co, Guid id, string type = "XT", string cls = "T", string status = "issued", string? number = "XT-202601-0001", string header = Header) => Sql(c, t, """
        INSERT INTO teas.documents (company_id, id, type, number, status, correction_class, document_date, due_date, party_id, total, header, lines, totals, party, seller_snapshot, issue_look,
                                    confirmations, created_by, created_by_kind)
        VALUES (@c, @i, @type, @n, @s, @k, DATE '2026-01-15', DATE '2026-01-31', gen_random_uuid(), 107.00, @h::jsonb, '[{"id":"l1","qty":"1"}]',
                '{"total":"107.00","vat":"7.00","byTaxCode":[{"taxCode":"V7","base":"100.00","vat":"7.00"}],"lineAmounts":[{"id":"l1","net":"100.00","vat":"7.00","total":"107.00"}]}',
                '{"name":"A"}', '{"name":"S"}', '{"logo":"f1"}', '[{"code":"xt.reason","reason":"r"}]', '{}', 'user')
        """, ("c", co), ("i", id), ("type", type), ("n", number), ("s", status), ("k", cls), ("h", header));

    static Task NoArrange(NpgsqlConnection c, NpgsqlTransaction t) => Task.CompletedTask;

    // ---- the generated RLS test (S9, RlsTests) reads the table list from the database and the inserters from TenantRowFactory

    static readonly string[] NewTables =
    [
        "items", "bank_accounts", "numbering_configs", "series_counters", "approval_rules", "settlement_tolerance", "print_templates", "documents",
        "doc_links", "doc_revisions", "doc_activity", "doc_prints", "doc_attachments", "correction_plans", "public_links",
    ];

    [Fact]
    public async Task EveryNewTableIsATenantTableWithForcedRlsAPolicyAndAnInserterForTheGeneratedTest()
    {
        var allow = RlsAllowList.Parse(File.ReadAllLines(RlsTests.AllowListPath()));
        await using var c = await _db.OpenAppAsync();
        foreach (var table in NewTables)
        {
            await using var cmd = new NpgsqlCommand("""
                SELECT c.relrowsecurity AND c.relforcerowsecurity AND EXISTS (SELECT 1 FROM pg_policy p WHERE p.polrelid = c.oid),
                       EXISTS (SELECT 1 FROM pg_attribute a WHERE a.attrelid = c.oid AND a.attname = 'company_id' AND NOT a.attisdropped)
                FROM pg_class c WHERE c.relnamespace = 'teas'::regnamespace AND c.relname = @t
                """, c);
            cmd.Parameters.AddWithValue("t", table);
            await using var r = await cmd.ExecuteReaderAsync();
            Assert.True(await r.ReadAsync(), $"{table} does not exist");
            Assert.True(r.GetBoolean(0), $"{table}: RLS not enabled + forced + a policy");
            Assert.True(r.GetBoolean(1), $"{table}: no company_id");
            Assert.False(allow.Contains("teas." + table), $"{table} is on the allow-list");   // rls-allowlist.txt is unchanged: there is no global table
            Assert.True(TenantRowFactory.Inserts.ContainsKey(table), $"{table}: no TenantRowFactory inserter");
        }
    }

    // ---- documents: number, identity

    [Fact]
    public async Task TheNumberIsSetOnceAndNeverChanged()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        Task Draft(NpgsqlConnection c, NpgsqlTransaction t) => DocAsync(c, t, co, id, "XN", "N", "draft", number: null);
        Task Numbered(NpgsqlConnection c, NpgsqlTransaction t) => DocAsync(c, t, co, id, "XN", "N", "draft", number: "XN-1");
        Assert.Null(await TryAsync(co, Draft, "UPDATE teas.documents SET number = 'XN-1' WHERE id = @i", ("i", id)));   // NULL -> value: the issue step
        Assert.Equal("23001", await TryAsync(co, Numbered, "UPDATE teas.documents SET number = 'XN-2' WHERE id = @i", ("i", id)));
        Assert.Equal("23001", await TryAsync(co, Numbered, "UPDATE teas.documents SET number = NULL WHERE id = @i", ("i", id)));
        Assert.Null(await TryAsync(co, Numbered, "UPDATE teas.documents SET number = 'XN-1', version = version + 1 WHERE id = @i", ("i", id)));   // the same value is no change
    }

    [Fact]
    public async Task TypeAndCorrectionClassAndCompanyNeverChange()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var other = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        Task Arrange(NpgsqlConnection c, NpgsqlTransaction t) => DocAsync(c, t, co, id, "XN", "N", "draft", number: null);
        foreach (var set in new[] { "type = 'XL'", "correction_class = 'T'", "correction_class = 'L'" })
            Assert.Equal("23001", await TryAsync(co, Arrange, $"UPDATE teas.documents SET {set} WHERE id = @i", ("i", id)));
        // the identity guard fires before the row-level policy would refuse the move
        Assert.Equal("23001", await TryAsync(co, Arrange, "UPDATE teas.documents SET company_id = @o WHERE id = @i", ("i", id), ("o", other)));
    }

    [Fact]
    public async Task StatusAndClassAndNumberTakeOnlyTheirWireValuesAndANumberIsUniquePerCompanyAndType()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        Assert.Equal("23514", await TryAsync(co, NoArrange, """
            INSERT INTO teas.documents (company_id, type, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, 'XN', 'Draft', 'N', DATE '2026-01-15', '{}', 'user')
            """, ("c", co)));
        Assert.Equal("23514", await TryAsync(co, NoArrange, """
            INSERT INTO teas.documents (company_id, type, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, 'XN', 'draft', 'X', DATE '2026-01-15', '{}', 'user')
            """, ("c", co)));
        Task One(NpgsqlConnection c, NpgsqlTransaction t) => DocAsync(c, t, co, Guid.NewGuid(), "XN", "N", "issued", "XN-1");
        Assert.Equal("23505", await TryAsync(co, One, """
            INSERT INTO teas.documents (company_id, type, number, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, 'XN', 'XN-1', 'issued', 'N', DATE '2026-01-15', '{}', 'user')
            """, ("c", co)));
        Assert.Null(await TryAsync(co, One, """
            INSERT INTO teas.documents (company_id, type, number, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, 'XL', 'XN-1', 'issued', 'L', DATE '2026-01-15', '{}', 'user')
            """, ("c", co)));   // another type
        Assert.Null(await TryAsync(co, One, """
            INSERT INTO teas.documents (company_id, type, number, status, correction_class, document_date, header, created_by, created_by_kind) VALUES (@c, 'XN', 'XN-1', 'issued', 'N', DATE '2026-01-15', '{"obBatchId":"b1"}', '{}', 'user')
            """, ("c", co)));   // an opening-balance item carries its old document's number
        Assert.Null(await TryAsync(co, One, """
            INSERT INTO teas.documents (company_id, type, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user'), (@c, 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user')
            """, ("c", co)));   // drafts have no number: NULLs repeat
    }

    // ---- teas.doc_status_guard: the lifecycle graph (UPDATE only; an engine-made row may be INSERTed issued)

    static readonly Dictionary<string, string[]> Graph = new()
    {
        ["draft"] = ["pending", "approved", "issued"],
        ["pending"] = ["draft", "approved", "issued"],
        ["approved"] = ["draft", "issued"],
        ["issued"] = ["partly_settled", "settled", "cancelled", "replaced"],
        ["partly_settled"] = ["issued", "settled", "cancelled", "replaced"],
        ["settled"] = ["issued", "partly_settled", "cancelled", "replaced"],
        ["cancelled"] = ["replaced"],
        ["replaced"] = [],
    };

    [Fact]
    public async Task StatusMovesOnlyAlongTheLifecycleGraph()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var failures = new List<string>();
        foreach (var from in Graph.Keys)
            foreach (var to in Graph.Keys.Where(k => k != from))
            {
                var id = Guid.NewGuid();
                var state = await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", from, from == "draft" ? null : "XN-1"), "UPDATE teas.documents SET status = @to WHERE id = @i", ("i", id), ("to", to));
                var expected = Graph[from].Contains(to) ? null : "23001";
                if (state != expected) failures.Add($"{from} -> {to}: expected {expected ?? "ok"}, got {state ?? "ok"}");
            }
        Assert.Empty(failures);
        // the three named in the spec
        foreach (var (from, to) in new[] { ("draft", "cancelled"), ("issued", "draft"), ("cancelled", "issued") })
        {
            var id = Guid.NewGuid();
            Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", from, "XN-1"), "UPDATE teas.documents SET status = @to WHERE id = @i", ("i", id), ("to", to)));
        }
        // a status outside the eight is refused (the BEFORE trigger speaks before the CHECK; an INSERT is the CHECK's, tested above)
        var any = Guid.NewGuid();
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, any, "XN", "N", "draft", null), "UPDATE teas.documents SET status = 'void' WHERE id = @i", ("i", any)));
    }

    // ---- the T-class guard: a live T document is frozen except the listed columns (I5 at the database)

    [Fact]
    public async Task ALiveXtDocumentRefusesEveryFrozenChange()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var frozen = new[]
        {
            "lines = '[]'", "lines = '[{\"id\":\"l1\",\"qty\":\"2\"}]'",
            "totals = jsonb_set(totals, '{vat}', '\"7.01\"')", "totals = jsonb_set(totals, '{total}', '\"108.00\"')",
            "totals = jsonb_set(totals, '{byTaxCode,0,vat}', '\"7.01\"')", "totals = jsonb_set(totals, '{byTaxCode,0,base}', '\"100.01\"')",
            "totals = jsonb_set(totals, '{lineAmounts,0,vat}', '\"7.01\"')", "totals = totals - 'byTaxCode'", "totals = totals - 'lineAmounts'",
            "party = '{\"name\":\"B\"}'", "party = NULL", "seller_snapshot = '{\"name\":\"T\"}'", "seller_snapshot = NULL", "issue_look = '{\"logo\":\"f2\"}'", "issue_look = NULL",
            "document_date = DATE '2026-01-16'", "party_id = gen_random_uuid()", "party_id = NULL",
            "confirmations = '[]'", "confirmations = NULL", "confirmations = '[{\"code\":\"xt.reason\",\"reason\":\"other\"}]'",
            "header = header || '{\"partyId\":\"p2\"}'", "header = header - 'partyId'", "header = header || '{\"currency\":\"THB\"}'",
            "total = 108.00", "due_date = DATE '2026-02-01'", "created_by = '{\"id\":\"x\"}'", "created_by_kind = 'agent'", "issued_at = now()", "issued_by = '{\"id\":\"x\"}'",
            "ext = ext || '{\"k\":1}'",   // no type lists an ext key in SP4.2
            "number = 'XT-9'",
        };
        var failures = new List<string>();
        foreach (var set in frozen)
        {
            var id = Guid.NewGuid();
            var state = await TryAsync(co, (c, t) => DocAsync(c, t, co, id), $"UPDATE teas.documents SET {set} WHERE id = @i", ("i", id));
            if (state != "23001") failures.Add($"{set} -> {state ?? "ok"}");
        }
        Assert.Empty(failures);
    }

    [Fact]
    public async Task ALiveXtDocumentAllowsNotesReferenceDueDateAndTheLifecycleColumns()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var allowed = new[]
        {
            "header = header || '{\"notes\":\"n2\"}'", "header = header || '{\"reference\":\"r2\"}'", "header = header || '{\"dueDate\":\"2026-02-15\"}', due_date = DATE '2026-02-15'",
            "header = (header - 'notes') || '{\"reference\":\"r3\"}'", "header = header - 'dueDate', due_date = NULL",
            "header = header || '{\"notes\":\"n\",\"reference\":\"r\",\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-03-01'",
            "header = header || '{\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-03-01'",
            "status = 'partly_settled'", "status = 'settled'", "status = 'cancelled', cancel = '{\"reason\":\"x\"}'", "status = 'replaced', replaced_by_id = gen_random_uuid()",
            "version = version + 1", "revision = revision + 1", "outstanding = 5.00", "stored_locks = '[{\"kind\":\"period\"}]'", "marks = '{\"sent\":true}'",
            "replaced_by_id = gen_random_uuid()", "replaces_id = gen_random_uuid()", "approval = '{\"by\":\"u\"}'", "policy = '{\"enabled\":true}'", "money_by = '{\"id\":\"u\"}'",
        };
        var failures = new List<string>();
        foreach (var set in allowed)
        {
            var id = Guid.NewGuid();
            var state = await TryAsync(co, (c, t) => DocAsync(c, t, co, id), $"UPDATE teas.documents SET {set} WHERE id = @i", ("i", id));
            if (state is not null) failures.Add($"{set} -> {state}");
        }
        Assert.Empty(failures);
    }

    // B3: due_date is a copy of header.dueDate: it moves only together with it, and only for a type whose allow-list has dueDate
    [Fact]
    public async Task OnALiveTClassRowDueDateChangesOnlyWithTheHeaderAndOnlyWhereTheTypeAllowsIt()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id), "UPDATE teas.documents SET header = header || '{\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-03-01' WHERE id = @i", ("i", id)));
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id), "UPDATE teas.documents SET due_date = DATE '2026-03-01' WHERE id = @i", ("i", id)));   // column without the header
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id), "UPDATE teas.documents SET header = header || '{\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-03-02' WHERE id = @i", ("i", id)));   // the two disagree
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "TI", "T"), "UPDATE teas.documents SET header = header || '{\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-03-01' WHERE id = @i", ("i", id)));   // TI's allow-list is empty
    }

    // the reverse: when header.dueDate changes the column follows it
    [Fact]
    public async Task OnALiveTClassRowAChangedHeaderDueDateNeedsTheColumnToFollow()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        foreach (var set in new[] { "header = header || '{\"dueDate\":\"2026-03-01\"}'", "header = header - 'dueDate'", "header = header || '{\"dueDate\":\"2026-03-01\"}', due_date = DATE '2026-01-31'" })
            Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id), $"UPDATE teas.documents SET {set} WHERE id = @i", ("i", id)));
    }

    // B2: a document's id and company never change, on any status
    [Fact]
    public async Task ADocumentsIdNeverChanges()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", "issued", "XN-1"), "UPDATE teas.documents SET id = gen_random_uuid() WHERE id = @i", ("i", id)));
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XT", "T", "cancelled"), "UPDATE teas.documents SET id = gen_random_uuid() WHERE id = @i", ("i", id)));
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XL", "L", "draft", null), "UPDATE teas.documents SET id = gen_random_uuid() WHERE id = @i", ("i", id)));
    }

    [Fact]
    public async Task TheTClassGuardAppliesOnlyToLiveTClassRowsAndEachTypeHasItsOwnAllowList()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        const string Lines = "UPDATE teas.documents SET lines = '[]', header = header || '{\"partyId\":\"p2\"}' WHERE id = @i";
        foreach (var status in new[] { "draft", "pending", "approved" })   // OLD status not live: editable
            Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XT", "T", status, null), Lines, ("i", id)));
        foreach (var status in new[] { "cancelled", "replaced" })           // a cancelled / replaced T document is frozen like a live one (it still carries its fiscal figures)
            foreach (var set in new[] { "lines = '[]'", "totals = jsonb_set(totals, '{vat}', '\"7.01\"')", "party = '{}'", "confirmations = '[]'", "document_date = DATE '2026-01-16'", "header = header || '{\"partyId\":\"p2\"}'" })
                Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XT", "T", status), $"UPDATE teas.documents SET {set} WHERE id = @i", ("i", id)));
        Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XT", "T", "cancelled"), "UPDATE teas.documents SET status = 'replaced', replaced_by_id = gen_random_uuid(), version = version + 1 WHERE id = @i", ("i", id)));
        foreach (var (type, cls) in new[] { ("XN", "N"), ("XL", "L") })      // a live N / L document is revised by the engine, not frozen by the database
            Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id, type, cls), Lines, ("i", id)));
        // a live T-class row of another type: the allow-list is empty, so not even notes may change
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "TI", "T"), "UPDATE teas.documents SET header = header || '{\"notes\":\"n2\"}' WHERE id = @i", ("i", id)));
        Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "TI", "T"), "UPDATE teas.documents SET status = 'cancelled', cancel = '{}', version = version + 1 WHERE id = @i", ("i", id)));
    }

    // ---- DELETE: a document is removed only while it is a draft (ruling 2026-12-17)

    [Fact]
    public async Task ADocumentRowCanBeDeletedOnlyWhileItIsADraft()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var id = Guid.NewGuid();
        foreach (var status in new[] { "pending", "approved", "issued", "partly_settled", "settled", "cancelled", "replaced" })
            Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", status, "XN-1"), "DELETE FROM teas.documents WHERE id = @i", ("i", id)));
        Assert.Null(await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", "draft", null), "DELETE FROM teas.documents WHERE id = @i", ("i", id)));
        Assert.Equal("23001", await TryAsync(co, (c, t) => DocAsync(c, t, co, id, "XN", "N", "draft", "XN-1"), "DELETE FROM teas.documents WHERE id = @i", ("i", id)));   // a numbered row is never deleted
        // the owner is refused too (the trigger, not the grant)
        await _db.AsAppAsync(In(co), (c, t) => DocAsync(c, t, co, id, "XT", "T", "issued"), commit: true);
        await using var m = await _db.OpenMigratorAsync();
        await using var tx = await m.BeginTransactionAsync();
        await TenantScope.ApplyAsync(m, tx, In(co));
        var e = await Assert.ThrowsAsync<PostgresException>(() => Sql(m, tx, "DELETE FROM teas.documents WHERE id = @i", ("i", id)));
        Assert.Equal("23001", e.SqlState);
        Assert.Equal(1, await PlatformTestHost.CountAsync(_db, "documents", $"id = '{id}'"));
    }

    // ---- doc_links: the only update is active true -> false with deactivated_at

    Task LinkArrange(NpgsqlConnection c, NpgsqlTransaction t, Guid co, Guid link, bool active = true) => Sql(c, t, """
        INSERT INTO teas.documents (company_id, id, type, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, @c, 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user') ON CONFLICT DO NOTHING;
        INSERT INTO teas.doc_links (company_id, id, from_id, to_id, kind, amount, active, deactivated_at)
          VALUES (@c, @l, gen_random_uuid(), @c, 'converted', 10.00, @a, CASE WHEN @a THEN NULL ELSE now() END)
        """, ("c", co), ("l", link), ("a", active));

    [Fact]
    public async Task ADocLinkOnlyGoesFromActiveToInactiveWithADeactivationTime()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        var link = Guid.NewGuid();
        Task Live(NpgsqlConnection c, NpgsqlTransaction t) => LinkArrange(c, t, co, link);
        Assert.Null(await TryAsync(co, Live, "UPDATE teas.doc_links SET active = false, deactivated_at = now() WHERE id = @l", ("l", link)));
        var failures = new List<string>();
        foreach (var set in new[]
        {
            "active = false",                                        // no deactivation time
            "deactivated_at = now()",                                // still active
            "amount = 11.00", "qty = 1", "wht = 1.00", "kind = 'other'", "from_id = gen_random_uuid()", "to_id = gen_random_uuid()", "created_at = now()",
            "active = false, deactivated_at = now(), amount = 11.00", "active = true",
        })
        {
            var state = await TryAsync(co, Live, $"UPDATE teas.doc_links SET {set} WHERE id = @l", ("l", link));
            if (state != "23001") failures.Add($"{set} -> {state ?? "ok"}");
        }
        Assert.Empty(failures);
        // an inactive link is frozen: no re-activation, no second deactivation
        Task Dead(NpgsqlConnection c, NpgsqlTransaction t) => LinkArrange(c, t, co, link, active: false);
        foreach (var set in new[] { "active = true, deactivated_at = NULL", "active = true", "deactivated_at = now()", "amount = 1.00" })
            Assert.Equal("23001", await TryAsync(co, Dead, $"UPDATE teas.doc_links SET {set} WHERE id = @l", ("l", link)));
    }

    // B1: a draft's links go with it; any other link is never deleted
    [Fact]
    public async Task ADocLinkIsDeletedOnlyWithItsDraftFromDocument()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        Guid from = Guid.NewGuid(), link = Guid.NewGuid();
        async Task Arrange(NpgsqlConnection c, NpgsqlTransaction t, string status, bool document = true, string kind = "converted_from")
        {
            await LinkArrange(c, t, co, Guid.NewGuid());   // makes the target document (id = company)
            if (document) await DocAsync(c, t, co, from, "XN", "N", status, status == "draft" ? null : "XN-7");
            await Sql(c, t, "INSERT INTO teas.doc_links (company_id, id, from_id, to_id, kind) VALUES (@c, @l, @f, @c, @k)", ("c", co), ("l", link), ("f", from), ("k", kind));
        }
        const string Delete = "DELETE FROM teas.doc_links WHERE id = @l";
        Assert.Null(await TryAsync(co, (c, t) => Arrange(c, t, "draft"), Delete, ("l", link)));
        foreach (var status in new[] { "pending", "approved", "issued", "partly_settled", "settled", "cancelled", "replaced" })
            Assert.Equal("23001", await TryAsync(co, (c, t) => Arrange(c, t, status), Delete, ("l", link)));
        foreach (var other in new[] { "settles", "converted", "replaces" })   // a draft owns only its converted_from link
            Assert.Equal("23001", await TryAsync(co, (c, t) => Arrange(c, t, "draft", kind: other), Delete, ("l", link)));
        Assert.Equal("23001", await TryAsync(co, (c, t) => Arrange(c, t, "draft", document: false), Delete, ("l", link)));   // from is a settlement record, not a document
    }

    // S4: TRUNCATE is refused on the tables with a delete guard, for the owner (the app role has no grant)
    [Fact]
    public async Task TruncateIsRefusedOnDocumentsDocAttachmentsAndDocLinksForTheOwner()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        await using var c = await _db.OpenMigratorAsync();
        foreach (var sql in new[] { "TRUNCATE teas.documents CASCADE", "TRUNCATE teas.doc_attachments", "TRUNCATE teas.doc_links" })
        {
            await using var tx = await c.BeginTransactionAsync();
            await TenantScope.ApplyAsync(c, tx, In(co));
            var e = await Assert.ThrowsAsync<PostgresException>(() => Sql(c, tx, sql));
            Assert.Equal("23001", e.SqlState);
        }
        await using (var tx = await c.BeginTransactionAsync())
        {
            await TenantScope.ApplyAsync(c, tx, In(co));
            Assert.Equal("0A000", (await Assert.ThrowsAsync<PostgresException>(() => Sql(c, tx, "TRUNCATE teas.documents"))).SqlState);   // a plain one is stopped by the foreign keys first
        }
    }


    // ---- append-only tables: UPDATE / DELETE / TRUNCATE refused for the app role (no grant) and for the owner (trigger)

    public static TheoryData<string, string> AppendOnly() => new()
    {
        { "doc_revisions", "UPDATE teas.doc_revisions SET reason = 'x'" },
        { "doc_revisions", "DELETE FROM teas.doc_revisions" },
        { "doc_revisions", "TRUNCATE teas.doc_revisions" },
        { "doc_activity", "UPDATE teas.doc_activity SET detail = 'x'" },
        { "doc_activity", "DELETE FROM teas.doc_activity" },
        { "doc_activity", "TRUNCATE teas.doc_activity" },
        { "doc_prints", "UPDATE teas.doc_prints SET copy = true" },
        { "doc_prints", "DELETE FROM teas.doc_prints" },
        { "doc_prints", "TRUNCATE teas.doc_prints" },
    };

    async Task<Guid> SeedLogsAsync()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        await _db.AsAppAsync(In(co), async (c, t) =>
        {
            foreach (var table in new[] { "doc_revisions", "doc_activity", "doc_prints" }) await TenantRowFactory.Inserts[table](c, t, co);
            return 0;
        }, commit: true);
        return co;
    }

    [Theory]
    [MemberData(nameof(AppendOnly))]
    public async Task AppendOnlyTablesRefuseUpdateDeleteTruncateForTheAppRole(string table, string sql)
    {
        Assert.Contains(table, sql);
        var co = await SeedLogsAsync();
        Assert.Equal("42501", await TryAsync(co, NoArrange, sql));
        Assert.True(await PlatformTestHost.CountAsync(_db, table) >= 1);
    }

    [Theory]
    [MemberData(nameof(AppendOnly))]
    public async Task AppendOnlyTablesRefuseUpdateDeleteTruncateForTheOwnerToo(string table, string sql)
    {
        Assert.Contains(table, sql);
        var co = await SeedLogsAsync();
        await using var c = await _db.OpenMigratorAsync();
        await using var tx = await c.BeginTransactionAsync();
        await TenantScope.ApplyAsync(c, tx, In(co));   // FORCE RLS applies to the owner: without the scope no row is visible
        var e = await Assert.ThrowsAsync<PostgresException>(() => Sql(c, tx, sql));
        Assert.Equal("23001", e.SqlState);
        Assert.True(await PlatformTestHost.CountAsync(_db, table) >= 1);
    }

    // ---- doc_attachments (D-F19): UPDATE only the removal pair; DELETE only while the document is a draft

    async Task AttachAsync(NpgsqlConnection c, NpgsqlTransaction t, Guid co, Guid doc, Guid att, string status)
    {
        await DocAsync(c, t, co, doc, "XN", "N", status, status == "draft" ? null : "XN-" + doc.ToString("N")[..6]);
        var file = Guid.NewGuid();
        await Sql(c, t, "INSERT INTO teas.files (company_id, id, sha256, mime, size_bytes, name) VALUES (@c, @f, 'ab', 'image/png', 1, 'f.png')", ("c", co), ("f", file));
        await Sql(c, t, "INSERT INTO teas.doc_attachments (company_id, id, doc_id, file_id, category, name, size_bytes, mime, by) VALUES (@c, @a, @d, @f, 'receipt', 'f.png', 1, 'image/png', '{}')",
            ("c", co), ("a", att), ("d", doc), ("f", file));
    }

    [Fact]
    public async Task AnAttachmentRowCanBeDeletedOnlyWhileItsDocumentIsADraft()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        Guid doc = Guid.NewGuid(), att = Guid.NewGuid();
        foreach (var status in new[] { "pending", "approved", "issued", "partly_settled", "settled", "cancelled", "replaced" })
            Assert.Equal("23001", await TryAsync(co, (c, t) => AttachAsync(c, t, co, doc, att, status), "DELETE FROM teas.doc_attachments WHERE id = @a", ("a", att)));
        Assert.Null(await TryAsync(co, (c, t) => AttachAsync(c, t, co, doc, att, "draft"), "DELETE FROM teas.doc_attachments WHERE id = @a", ("a", att)));
        // issue after the upload: the draft's attachment survives, and from then on the row cannot be deleted
        Assert.Equal("23001", await TryAsync(co, async (c, t) =>
        {
            await AttachAsync(c, t, co, doc, att, "draft");
            await Sql(c, t, "UPDATE teas.documents SET number = 'XN-9', status = 'issued' WHERE id = @d", ("d", doc));
        }, "DELETE FROM teas.doc_attachments WHERE id = @a", ("a", att)));
        // a row whose document does not exist cannot be proved a draft's: fail closed
        Assert.Equal("23001", await TryAsync(co, async (c, t) =>
        {
            var file = Guid.NewGuid();
            await Sql(c, t, "INSERT INTO teas.files (company_id, id, sha256, mime, size_bytes, name) VALUES (@c, @f, 'ab', 'image/png', 1, 'f.png')", ("c", co), ("f", file));
            await Sql(c, t, "INSERT INTO teas.doc_attachments (company_id, id, doc_id, file_id, category, name, size_bytes, mime, by) VALUES (@c, @a, gen_random_uuid(), @f, 'receipt', 'f.png', 1, 'image/png', '{}')", ("c", co), ("a", att), ("f", file));
        }, "DELETE FROM teas.doc_attachments WHERE id = @a", ("a", att)));
    }

    [Fact]
    public async Task AnAttachmentRowOnlyGetsItsRemovalPairSetOnce()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        Guid doc = Guid.NewGuid(), att = Guid.NewGuid();
        Task Live(NpgsqlConnection c, NpgsqlTransaction t) => AttachAsync(c, t, co, doc, att, "issued");
        async Task Removed(NpgsqlConnection c, NpgsqlTransaction t)
        {
            await AttachAsync(c, t, co, doc, att, "issued");
            await Sql(c, t, "UPDATE teas.doc_attachments SET removed_at = now(), removed_by = '{\"id\":\"u\"}' WHERE id = @a", ("a", att));
        }
        Assert.Null(await TryAsync(co, Live, "UPDATE teas.doc_attachments SET removed_at = now(), removed_by = '{\"id\":\"u\"}' WHERE id = @a", ("a", att)));   // the twin: the allowed update
        var failures = new List<string>();
        foreach (var set in new[]
        {
            "removed_at = now()",                                    // no actor
            "removed_by = '{\"id\":\"u\"}'",                         // no time
            "name = 'g.png'", "category = 'delivery'", "size_bytes = 2", "mime = 'application/pdf'", "doc_id = gen_random_uuid()", "file_id = gen_random_uuid()", "at = now()", "by = '{\"id\":\"x\"}'",
            "removed_at = now(), removed_by = '{\"id\":\"u\"}', name = 'g.png'",
        })
        {
            var state = await TryAsync(co, Live, $"UPDATE teas.doc_attachments SET {set} WHERE id = @a", ("a", att));
            if (state != "23001") failures.Add($"{set} -> {state ?? "ok"}");
        }
        Assert.Empty(failures);
        foreach (var set in new[] { "removed_at = now(), removed_by = '{\"id\":\"v\"}'", "removed_at = NULL, removed_by = NULL", "removed_by = NULL", "name = 'g.png'" })   // once removed, frozen
            Assert.Equal("23001", await TryAsync(co, Removed, $"UPDATE teas.doc_attachments SET {set} WHERE id = @a", ("a", att)));
    }

    // ---- parties.vat_status (S-02-2): three values, required, no default; the branch has no default either

    [Fact]
    public async Task APartyNeedsOneOfTheThreeVatStatusesAndHasNoDefaultBranch()
    {
        var co = await PlatformTestHost.NewCompanyAsync(_db);
        const string Insert = "INSERT INTO teas.parties (company_id, kind, code, name, vat_status, entity_kind) VALUES (@c, 'customer', @k, 'ลูกค้า', @v, 'individual')";
        foreach (var v in new[] { "yes", "no", "unknown" })
            Assert.Null(await TryAsync(co, NoArrange, Insert, ("c", co), ("k", "C-" + v), ("v", v)));
        foreach (var v in new[] { "Yes", "maybe", "", "true" })
            Assert.Equal("23514", await TryAsync(co, NoArrange, Insert, ("c", co), ("k", "C-x"), ("v", v)));
        Assert.Equal("23502", await TryAsync(co, NoArrange, Insert, ("c", co), ("k", "C-n"), ("v", null)));
        // D2 follow-up: a customer or vendor always has its entity kind (an employee need not)
        Assert.Equal("23514", await TryAsync(co, NoArrange, "INSERT INTO teas.parties (company_id, kind, code, name, vat_status) VALUES (@c, 'customer', 'C-e', 'ลูกค้า', 'no')", ("c", co)));
        Assert.Equal("23514", await TryAsync(co, NoArrange, "INSERT INTO teas.parties (company_id, kind, code, name, vat_status) VALUES (@c, 'vendor', 'V-e', 'ผู้ขาย', 'no')", ("c", co)));
        Assert.Null(await TryAsync(co, NoArrange, "INSERT INTO teas.parties (company_id, kind, code, name, vat_status) VALUES (@c, 'employee', 'E-e', 'พนักงาน', 'no')", ("c", co)));
        Assert.Equal("23502", await TryAsync(co, NoArrange, "INSERT INTO teas.parties (company_id, kind, code, name) VALUES (@c, 'customer', 'C-9', 'ลูกค้า')", ("c", co)));   // no default
        Assert.Equal("23514", await TryAsync(co, (c, t) => Sql(c, t, Insert, ("c", co), ("k", "C-u"), ("v", "no")), "UPDATE teas.parties SET vat_status = 'later' WHERE code = 'C-u'"));
        var branch = await _db.AsAppAsync(In(co), async (c, t) =>
        {
            await Sql(c, t, Insert, ("c", co), ("k", "C-b"), ("v", "no"));
            await using var cmd = new NpgsqlCommand("SELECT branch_code IS NULL AND entity_kind = 'individual' AND NOT vat_d_registered AND usual_item_ids = '{}' FROM teas.parties WHERE code = 'C-b'", c, t);
            return (bool)(await cmd.ExecuteScalarAsync())!;
        });
        Assert.True(branch);
    }

    // ---- indexes the spec names

    [Fact]
    public async Task TheNamedIndexesExist()
    {
        await using var c = await _db.OpenAppAsync();
        async Task<string[]> Defs(string table)
        {
            await using var cmd = new NpgsqlCommand("SELECT indexdef FROM pg_indexes WHERE schemaname = 'teas' AND tablename = @t", c);
            cmd.Parameters.AddWithValue("t", table);
            await using var r = await cmd.ExecuteReaderAsync();
            var l = new List<string>();
            while (await r.ReadAsync()) l.Add(r.GetString(0));
            return [.. l];
        }
        var docs = await Defs("documents");
        Assert.Contains(docs, d => d.Contains("(company_id, type, document_date DESC)"));
        Assert.Contains(docs, d => d.Contains("(company_id, party_id)"));
        Assert.Contains(docs, d => d.StartsWith("CREATE UNIQUE INDEX") && d.Contains("(company_id, type, number)") && d.Contains("WHERE") && d.Contains("obBatchId"));
        var links = await Defs("doc_links");
        Assert.Contains(links, d => d.Contains("(company_id, to_id)") && d.Contains("WHERE active"));
        Assert.Contains(links, d => d.Contains("(company_id, from_id)") && !d.Contains("WHERE"));
        Assert.Contains(await Defs("public_links"), d => d.StartsWith("CREATE UNIQUE INDEX") && d.Contains("(token_hash)"));
        Assert.Contains(await Defs("bank_accounts"), d => d.StartsWith("CREATE UNIQUE INDEX") && d.Contains("(company_id, account_id)"));
        Assert.Contains(await Defs("items"), d => d.StartsWith("CREATE UNIQUE INDEX") && d.Contains("(company_id, code)"));
    }
}
