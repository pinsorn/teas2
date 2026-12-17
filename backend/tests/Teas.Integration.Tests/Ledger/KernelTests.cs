using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;
using static Teas.Integration.Tests.Harness.LedgerHost;

namespace Teas.Integration.Tests.Ledger;

public abstract class LedgerTestBase : IAsyncLifetime
{
    protected LedgerHost H = null!;
    public async Task InitializeAsync() => H = await LedgerHost.CreateAsync();
    public async Task DisposeAsync() => await H.DisposeAsync();

    protected static RoleLine Role(AccountingRole role, long dr, long cr, ResolveContext? ctx = null, Guid? party = null, Guid? item = null, string? source = null, Dictionary<string, string>? dims = null) =>
        new(role, dr, cr, ctx ?? NoCtx, party, item, dims, source);

    protected static TeasException Refused(Action act) => Assert.Throws<TeasException>(act);

    /// <summary>The stored lines of an entry in order: (account_code, debit, credit, rule).</summary>
    protected Task<List<(string Code, decimal Dr, decimal Cr, string Rule)>> StoredLinesAsync(Guid entry) => H.SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("SELECT account_code, debit, credit, rule FROM teas.journal_lines WHERE entry_id = @e ORDER BY line_no", c, t);
        cmd.Parameters.AddWithValue("e", entry);
        var list = new List<(string, decimal, decimal, string)>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add((r.GetString(0), r.GetDecimal(1), r.GetDecimal(2), r.GetString(3)));
        return list;
    }, commit: false);

    protected Task<long> CountEntriesAsync() => H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_entries WHERE company_id = @c");
}

// SP4.1 L2 step 1: merge, validation, tags, control scope, posted account, the raw-insert guard, the test endpoint (L-I1, L-I22, L-I23, L-I26)
public sealed class KernelTests : LedgerTestBase
{
    [Fact]
    public async Task PostStoresOneEntryWithItsPlacementLineCountAndTheClocksPostedAt()
    {
        var source = Guid.NewGuid();
        var posted = H.Run(k => k.Post(Simple("2026-12-05", Placement.Strict, 12345, source)));
        Assert.Equal(D("2026-12-05"), posted.Entry.Date);
        Assert.False(posted.Entry.Late);
        Assert.Equal(H.Clock.GetUtcNow(), posted.Entry.PostedAt);
        Assert.Equal([("5110", 123.45m, 0m, "test dr"), ("4200", 0m, 123.45m, "test cr")], (await StoredLinesAsync(posted.EntryId)).Select(l => (l.Code, l.Dr, l.Cr, l.Rule)));
        Assert.Equal(("test", "original", "strict", 2, false, 1), await H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT source_kind, kind, placement, line_count, late, seq FROM teas.journal_entries WHERE id = @e", c, t);
            cmd.Parameters.AddWithValue("e", posted.EntryId);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetBoolean(4), r.GetInt32(5));
        }, commit: false));
        var second = H.Run(k => k.Post(Simple("2026-12-06", Placement.Strict, 100, source)));   // seq = next per source
        Assert.Equal(2, await H.ScalarAsync<int>("SELECT seq FROM teas.journal_entries WHERE id = @e", ("e", second.EntryId)));
    }

    [Fact]
    public async Task LinesAreMergedBeforeTheyAreWrittenAndLineCountIsTheStoredCount()
    {
        // Expense 100 + 50 on the same account and rule merge; the zero-net pair on 5120 vanishes; order = first appearance
        var intent = Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Expense, 10000, 0), new AccountLine("5120", 700, 0, "x"), Role(AccountingRole.Expense, 5000, 0), new AccountLine("5120", 0, 700, "x"),
            new AccountLine("4200", 0, 15000, "c"));
        var posted = H.Run(k => k.Post(intent));
        var stored = await StoredLinesAsync(posted.EntryId);
        Assert.Equal([("5100", 150m, 0m), ("4200", 0m, 150m)], stored.Select(l => (l.Code, l.Dr, l.Cr)));
        Assert.Equal(2, await H.ScalarAsync<int>("SELECT line_count FROM teas.journal_entries WHERE id = @e", ("e", posted.EntryId)));
        Assert.Equal(["5100", "4200"], posted.Entry.Lines.Select(l => l.AccountCode));
        // a CN-style negative side posts on the other side
        var cn = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("5110", 0, 7000, "vat"), new AccountLine("5110", 10000, 0, "vat"), new AccountLine("4200", 0, 3000, "c"))));
        Assert.Equal([("5110", 30m, 0m), ("4200", 0m, 30m)], (await StoredLinesAsync(cn.EntryId)).Select(l => (l.Code, l.Dr, l.Cr)));
    }

    [Fact]
    public async Task AnEntryThatDoesNotBalanceHasNegativeAmountsOrNoLineIsRefusedAndWritesNothing()
    {
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 99, "b"))))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict)))).Code);   // no line (only the year close may be empty)
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("5110", 100, 0, "a"), new AccountLine("5110", 0, 100, "a"))))).Code);   // merges to nothing
        Assert.Equal(0, await CountEntriesAsync());
        // the year close is the one entry allowed 0 lines, and it stores line_count 0 with placement year_close
        var yc = H.Run(k => k.Post(new PostingIntent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), EntryKind.Original, D("2026-12-31"), Placement.YearClose, null, ManualScope.None, [])));
        Assert.Equal((0, "year_close"), (await H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT line_count, placement FROM teas.journal_entries WHERE id = @e", c, t);
            cmd.Parameters.AddWithValue("e", yc.EntryId);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            return (r.GetInt32(0), r.GetString(1));
        }, commit: false)));
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(new PostingIntent(new PostingSource(SourceKind.Test, Guid.NewGuid()), EntryKind.Original, D("2026-12-05"),
            Placement.Strict, null, ManualScope.None, [])))).Code);   // an empty entry of any other source stays refused
    }

    [Fact]
    public async Task AnAccountThatIsUnknownAHeaderOrInactiveIsRefusedExceptByAReversal()
    {
        Assert.Equal("ledger.account_invalid", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("9999", 100, 0, "a"), new AccountLine("4200", 0, 100, "b"))))).Code);
        Assert.Equal("ledger.account_invalid", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("1100", 100, 0, "a"), new AccountLine("4200", 0, 100, "b"))))).Code);   // 1100 is a header
        var posted = H.Run(k => k.Post(Simple("2026-12-05", Placement.Strict)));
        await H.ExecAsync("UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '5110'");
        Assert.Equal("ledger.account_invalid", Refused(() => H.Run(k => k.Post(Simple("2026-12-05", Placement.Strict)))).Code);
        // an exact mirror may hit an account deactivated since (a Reversal intent, and Reverse)
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Simple("2026-12-05", Placement.Strict, 100, null, EntryKind.Reversal)))).Code);   // only Reverse writes a reversal
        Assert.Equal(EntryKind.Reversal, H.Run(k => k.Reverse(posted.EntryId, ReversalWhen.Today)).Entry.Kind);
    }

    [Fact]
    public async Task ARoleLineWhoseAccountDoesNotFitTheRoleIsRefusedAtPosting()
    {
        // a rule can point Revenue at an expense account (a free-role account's class can change while unused): the kernel re-checks the fit (hardening, C-5)
        await H.ExecAsync("INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT @c, 'docType', 'JV', 'Revenue', id FROM teas.accounts WHERE company_id = @c AND code = '5110'");
        var e = Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Revenue, 0, 100, new ResolveContext(DocType: Teas.Domain.Ledger.DocType.JV)), new AccountLine("4200", 100, 0, "b")))));
        Assert.Equal("posting.class_mismatch", e.Code);
        Assert.Equal(0, await CountEntriesAsync());
    }

    public static TheoryData<string> JvRefused => new() { "1130", "2160", "3300", "3900", "1121", "1210", "1181", "2155" };

    [Theory]
    [MemberData(nameof(JvRefused))]
    public async Task AJvLineOnAnAccountSomethingElseOwnsIsRefusedWithTheOwnersText(string code)
    {
        var e = Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.Jv,
            new AccountLine(code, 100, 0, "jv"), new AccountLine("5110", 0, 100, "jv")))));
        Assert.Equal("ledger.control_account", e.Code);
        Assert.Equal(ControlExit.Of(await FactsAsync(code), await RolesAsync(code), ManualScope.Jv), e.Detail);
        Assert.Equal(0, await CountEntriesAsync());
    }

    [Fact]
    public async Task AJvStillPostsOnFreeAccountsAndTheScopeDecidesWhichAreFree()
    {
        H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.Jv, new AccountLine("5600", 100, 0, "cit"), new AccountLine("5110", 0, 100, "x"))));   // 5600: the approved JV way (4.4)
        H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.Jv, new AccountLine("4100", 0, 100, "rev"), new AccountLine("5110", 100, 0, "x"))));   // sales revenue is the accountant's in a JV
        var inline = Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.Inline, new AccountLine("4100", 0, 100, "rev"), new AccountLine("5110", 100, 0, "x")))));
        Assert.Equal("ledger.control_account", inline.Code);
        H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, new AccountLine("1130", 0, 0, "x"), new AccountLine("5110", 100, 0, "x"), new AccountLine("4200", 0, 100, "y"))));   // None judges nothing
    }

    async Task<AccountFacts> FactsAsync(string code) => await H.SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("SELECT id, code, name_th, class, sub_class, control_role, postable, active FROM teas.accounts WHERE company_id = @c AND code = @k", c, t);
        cmd.Parameters.AddWithValue("c", H.Company);
        cmd.Parameters.AddWithValue("k", code);
        await using var r = await cmd.ExecuteReaderAsync();
        await r.ReadAsync();
        return new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7));
    }, commit: false);

    async Task<List<AccountingRole>> RolesAsync(string code) => await H.SqlAsync(async (c, t) =>
    {
        await using var cmd = new NpgsqlCommand("SELECT role FROM teas.posting_rules r JOIN teas.accounts a ON a.company_id = r.company_id AND a.id = r.account_id WHERE a.company_id = @c AND a.code = @k UNION SELECT control_role FROM teas.accounts WHERE company_id = @c AND code = @k AND control_role IS NOT NULL", c, t);
        cmd.Parameters.AddWithValue("c", H.Company);
        cmd.Parameters.AddWithValue("k", code);
        var roles = new List<AccountingRole>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) roles.Add(Enum.Parse<AccountingRole>(r.GetString(0)));
        return roles;
    }, commit: false);

    [Fact]
    public async Task APartyOnALineIsOfThisCompanyAndItsNameIsFrozenOnTheLine()
    {
        var party = await H.NewPartyAsync("ลูกค้า ก");
        var item = Guid.NewGuid();
        var posted = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.AR, 10700, 0, party: party, item: item), Role(AccountingRole.Revenue, 0, 10700))));
        Assert.Equal("ลูกค้า ก", posted.Entry.Lines[0].PartyName);
        await H.ExecAsync("UPDATE teas.parties SET name = 'ลูกค้า ข' WHERE company_id = @c AND id = @p", ("p", party));   // rename after posting
        Assert.Equal("ลูกค้า ก", await H.ScalarAsync<string>("SELECT party_name FROM teas.journal_lines WHERE entry_id = @e AND party_id = @p", ("e", posted.EntryId), ("p", party)));
        // a party of another company (invisible here, RLS) is a builder bug: 500 ledger.invariant
        var other = await H.NewCompanyAsync();
        var foreign = Guid.NewGuid();
        await H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("INSERT INTO teas.parties (company_id, id, kind, code, name, vat_status, entity_kind) VALUES (@c, @i, 'customer', 'X', 'ต่างบริษัท', 'unknown', 'individual')", c, t);
            cmd.Parameters.AddWithValue("c", other);
            cmd.Parameters.AddWithValue("i", foreign);
            return await cmd.ExecuteNonQueryAsync();
        }, other);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.AR, 100, 0, party: foreign, item: item), Role(AccountingRole.Revenue, 0, 100))))).Code);
    }

    [Fact]
    public async Task ALineOnAnItemControlAccountCarriesItsPartyAndItsOpenItem()
    {
        var party = await H.NewPartyAsync();
        var item = Guid.NewGuid();
        Assert.Equal(["1130", "1140", "2110", "2140"], await LedgerProperties.ControlAccounts(H, H.Company));   // by role (L-F6): AR, VendorPrepayment, AP, CustomerDeposit
        foreach (var (p, o) in new (Guid?, Guid?)[] { (null, null), (party, null), (null, item) })
            Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
                Role(AccountingRole.AR, 100, 0, party: p, item: o), Role(AccountingRole.Revenue, 0, 100))))).Code);
        // an AccountLine on the same account is judged the same way: the rule is the account's, not the role line's
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("1130", 100, 0, "x"), new AccountLine("4200", 0, 100, "y"))))).Code);
        H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, Role(AccountingRole.AR, 100, 0, party: party, item: item), Role(AccountingRole.Revenue, 0, 100))));
        Assert.Equal(1m, await LedgerProperties.TaggedBalance(H, H.Company, item));
        // a non-item control account (OutputVat) needs no tags
        H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, Role(AccountingRole.OutputVat, 0, 7), Role(AccountingRole.Revenue, 7, 0))));
    }

    [Fact]
    public async Task ADimensionTagNamesATypeAndAValueOfTheCompanyActiveOrNot()
    {
        PostingIntent With(Dictionary<string, string> dims) => Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Expense, 100, 0, dims: dims), Role(AccountingRole.Revenue, 0, 100));
        H.Run(k => k.Post(With(new() { ["project"] = "P-A", ["department"] = "D-01" })));
        await H.ExecAsync("UPDATE teas.dimension_values SET active = false WHERE company_id = @c AND code = 'D-02'");
        var inactive = H.Run(k => k.Post(With(new() { ["department"] = "D-02" })));   // deactivated value: still a valid tag (L-I25)
        Assert.Equal("{\"department\": \"D-02\"}", await H.ScalarAsync<string>("SELECT dimensions::text FROM teas.journal_lines WHERE entry_id = @e AND account_code = '5100'", ("e", inactive.EntryId)));
        foreach (var bad in new Dictionary<string, string>[] { new() { ["department"] = "D-99" }, new() { ["region"] = "north" }, new() { ["project"] = "D-01" } })
            Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(With(bad)))).Code);
    }

    [Fact]
    public async Task AccountBySourceLineIsTheOneResolutionTheStoredLineCarries()
    {
        await H.ExecAsync("INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT @c, 'item', 'ITEM-9', 'Expense', id FROM teas.accounts WHERE company_id = @c AND code = '5130'");
        var posted = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Expense, 100, 0, new ResolveContext(ExpenseCategory: "rent"), source: "line-1"), Role(AccountingRole.Expense, 200, 0, new ResolveContext(ItemId: "ITEM-9"), source: "line-2"),
            Role(AccountingRole.Expense, 300, 0, source: "line-3"), new AccountLine("4200", 0, 600, "c"))));
        Assert.Equal(new Dictionary<string, string> { ["line-1"] = "5110", ["line-2"] = "5130", ["line-3"] = "5100" }, posted.AccountBySourceLine);
        foreach (var (sourceLine, code) in posted.AccountBySourceLine)
            Assert.Equal(code, await H.ScalarAsync<string>("SELECT account_code FROM teas.journal_lines WHERE entry_id = @e AND source_line_id = @s", ("e", posted.EntryId), ("s", sourceLine)));
    }

    [Fact]
    public async Task PreviewRunsTheSamePipelineWithoutWritingAnything()
    {
        var intent = Intent("2026-11-05", Placement.Late, EntryKind.Original, null, ManualScope.None, Role(AccountingRole.Expense, 100, 0, new ResolveContext(ExpenseCategory: "rent")), new AccountLine("4200", 0, 100, "c"));
        await H.CloseMonthAsync("2026-11");
        var preview = H.Run(k => k.Preview(intent));
        Assert.Equal(("5110", "หมวด rent: Expense → 5110"), (preview.Lines[0].AccountCode, preview.Lines[0].Rule));
        Assert.Equal((D("2026-12-01"), true, null), (preview.Date, preview.Late, preview.PostedAt));   // the date part of placement
        Assert.Equal(0, await CountEntriesAsync());
        Assert.Equal(preview.Lines, H.Run(k => k.Post(intent)).Entry.Lines);
    }

    [Fact]
    public async Task ARawInsertThatBypassesTheKernelFailsAtCommit()
    {
        var e = await Assert.ThrowsAsync<PostgresException>(() => H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("""
                INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, placement, line_count) VALUES (@c, gen_random_uuid(), 'test', gen_random_uuid(), 1, 'original', DATE '2026-12-05', 'strict', 2);
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                  SELECT @c, e.id, v.n, a.id, '1110', 'x', v.dr, v.cr, 'raw' FROM (SELECT id FROM teas.journal_entries ORDER BY posted_at DESC LIMIT 1) e, teas.accounts a, (VALUES (1, 100, 0), (2, 0, 99)) v(n, dr, cr)
                  WHERE a.company_id = @c AND a.code = '1110'
                """, c, t);
            cmd.Parameters.AddWithValue("c", H.Company);
            return await cmd.ExecuteNonQueryAsync();
        }));
        Assert.Contains("ledger.invariant", e.Message);
        Assert.Equal(0, await CountEntriesAsync());
    }

    [Fact]
    public async Task TheTestEndpointPostsAndReversesThroughTheKernelInOneTransaction()
    {
        await using var factory = PlatformTestHost.Create(H.Db);
        var client = factory.CreateClient();
        var source = Guid.NewGuid();
        var intent = Simple("2026-12-05", Placement.Strict, 5000, source);
        var res = await client.PostAsJsonAsync($"/internal/v1/_t/ledger/post/{H.Company}", intent);
        Assert.Equal(System.Net.HttpStatusCode.Created, res.StatusCode);
        var posted = (await res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("entryId").GetGuid();
        Assert.Equal(50m, (await StoredLinesAsync(posted))[0].Dr);

        var bad = await client.PostAsJsonAsync($"/internal/v1/_t/ledger/post/{H.Company}", Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None, new AccountLine("5110", 100, 0, "x")));
        Assert.Equal(500, (int)bad.StatusCode);   // ledger.invariant: a builder bug, never user input
        var problem = await bad.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ledger.invariant", problem.GetProperty("code").GetString());
        Assert.False(problem.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String, "a 500's detail (ids, internals) never reaches the client");
        Assert.Equal(1, await CountEntriesAsync());   // the failed command rolled back

        var rev = await client.PostAsJsonAsync($"/internal/v1/_t/ledger/reverse/{H.Company}", new { entryId = posted, when = "Today" });
        Assert.Equal(System.Net.HttpStatusCode.Created, rev.StatusCode);
        Assert.Equal(2, await CountEntriesAsync());
    }

    [Fact]
    public async Task AVerbatimIntentKeepsItsLinesAsEnteredWhereAMergeWouldNetThemToNothing()
    {
        PostingIntent V(params IntentLine[] lines) => new(new PostingSource(SourceKind.Test, Guid.NewGuid()), EntryKind.Original, D("2026-12-05"), Placement.Strict, null, ManualScope.None, lines, Verbatim: true);
        // Dr X / Cr X with the same rule: a merge would drop both (net 0); Verbatim stores both, in order, and drops only the zero line
        var posted = H.Run(k => k.Post(V(new AccountLine("5110", 100, 0, "same"), new AccountLine("5110", 0, 100, "same"), new AccountLine("4200", 0, 0, "zero"))));
        Assert.Equal([("5110", 1m, 0m), ("5110", 0m, 1m)], (await StoredLinesAsync(posted.EntryId)).Select(l => (l.Code, l.Dr, l.Cr)));
        Assert.Equal(2, await H.ScalarAsync<int>("SELECT line_count FROM teas.journal_entries WHERE id = @e", ("e", posted.EntryId)));
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(V(new AccountLine("5110", -100, 0, "a"), new AccountLine("4200", 0, -100, "b"))))).Code);   // verbatim lines are not signed
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Post(V(new AccountLine("5110", 100, 100, "a"), new AccountLine("4200", 0, 0, "b"))))).Code);   // both sides on one line
    }

    [Fact]
    public async Task AMergedPairKeepsTheFirstSourceLineIdAndBothMapToTheStoredAccount()
    {
        var posted = H.Run(k => k.Post(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Expense, 100, 0, source: "first"), Role(AccountingRole.Expense, 200, 0, source: "second"), Role(AccountingRole.Revenue, 0, 300))));
        Assert.Equal(["first"], await H.SqlAsync(async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT source_line_id FROM teas.journal_lines WHERE entry_id = @e AND source_line_id IS NOT NULL", c, t);
            cmd.Parameters.AddWithValue("e", posted.EntryId);
            var l = new List<string>();
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) l.Add(r.GetString(0));
            return l;
        }, commit: false));
        Assert.Equal(new Dictionary<string, string> { ["first"] = "5100", ["second"] = "5100" }, posted.AccountBySourceLine);
    }

    [Fact]
    public async Task TheKernelRefusesATransactionAboveReadCommittedBecauseTheLockBarrierNeedsAFreshSnapshot()
    {
        var scope = new Teas.App.Platform.TenantScope();
        await using var ctx = H.NewContext(scope);
        using var _ = scope.Enter(H.Company, H.Admin);
        await using var tx = await ctx.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var kernel = new Teas.App.Ledger.LedgerKernel(ctx, scope, H.Clock, new Teas.App.Ledger.PostingResolver(ctx), new Teas.App.Ledger.PeriodGate(ctx, H.Clock, []));
        await Assert.ThrowsAsync<InvalidOperationException>(() => kernel.PostAsync(Simple("2026-12-05", Placement.Strict), default));
    }

    [Fact]
    public async Task APostgresDeadlockBetweenTwoLockersIsA409RetryNotA500()
    {
        var barrier = new Harness.AsyncBarrier(2);
        async Task<string?> Locker(string first, string second) 
        {
            try
            {
                await H.SqlAsync(async (c, t) =>
                {
                    await Teas.App.Ledger.PeriodGate.LockAsync(t, H.Company, first, exclusive: true, default);
                    await barrier.ArriveAsync();
                    await Teas.App.Ledger.PeriodGate.LockAsync(t, H.Company, second, exclusive: true, default);   // the opposite order: PG kills one of the two after deadlock_timeout
                    return 0;
                }, commit: false);
                return null;
            }
            catch (TeasException e) { return e.Code; }
        }
        var results = await Task.WhenAll(Locker("2031-01", "2031-02"), Locker("2031-02", "2031-01"));
        Assert.Single(results, r => r == "record.version_conflict");
        Assert.Single(results, r => r is null);
    }

    [Fact]
    public async Task AVerbatimAccountLineSourceLineIdIsInAccountBySourceLine()
    {
        var posted = H.Run(k => k.Post(new PostingIntent(new PostingSource(SourceKind.Test, Guid.NewGuid()), EntryKind.Original, D("2026-12-05"), Placement.Strict, null, ManualScope.Jv,
            [new AccountLine("5110", 100, 0, "jv", SourceLineId: "jv-1"), new AccountLine("4200", 0, 100, "jv", SourceLineId: "jv-2")], Verbatim: true)));
        Assert.Equal(new Dictionary<string, string> { ["jv-1"] = "5110", ["jv-2"] = "4200" }, posted.AccountBySourceLine);
    }

    [Fact]
    public async Task PreviewValidatesLikePostWithoutLocksOrWrites()
    {
        // wrong class for the role (a rule points Revenue at an expense account)
        await H.ExecAsync("INSERT INTO teas.posting_rules (company_id, level, key, role, account_id) SELECT @c, 'docType', 'JV', 'Revenue', id FROM teas.accounts WHERE company_id = @c AND code = '5110'");
        Assert.Equal("posting.class_mismatch", Refused(() => H.Run(k => k.Preview(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            Role(AccountingRole.Revenue, 0, 100, new ResolveContext(DocType: Teas.Domain.Ledger.DocType.JV)), new AccountLine("4200", 100, 0, "b"))))).Code);
        Assert.Equal("ledger.control_account", Refused(() => H.Run(k => k.Preview(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.Jv,
            new AccountLine("1130", 100, 0, "jv"), new AccountLine("5110", 0, 100, "jv"))))).Code);
        Assert.Equal("ledger.invariant", Refused(() => H.Run(k => k.Preview(Intent("2026-12-05", Placement.Strict, EntryKind.Original, null, ManualScope.None,
            new AccountLine("5110", 100, 0, "a"), new AccountLine("4200", 0, 99, "b"))))).Code);
        Assert.Equal(0, await CountEntriesAsync());
    }
}
