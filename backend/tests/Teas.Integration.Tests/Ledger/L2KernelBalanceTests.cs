using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Teas.App;
using Teas.App.Ledger;
using Teas.App.Platform;
using Teas.App.Platform.Companies;
using Teas.Domain;
using Teas.Domain.Ledger;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 L2 blind acceptance tests (part of L2AcceptanceTests; helpers in L2AcceptanceTests.cs).
public sealed partial class L2AcceptanceTests
{
    // =====================================================================================================
    // L-I1  KernelBalanceTests (4.2 step 3, 5, 6; 4.9)
    // =====================================================================================================

    [Fact]
    public async Task L_I1_PostStoresOneBalancedEntryWithItsLinesLineCountPlacementAndTheClocksPostedAt()
    {
        var co = await NewCompanyAsync();
        var src = Src();
        var posted = await Post(co, Intent(src, "2026-03-10", Placement.Strict, Pair(12345)));
        var e = await Entry(co, posted.EntryId);
        var lines = await Lines(co, posted.EntryId);

        Assert.Equal("test", e.SourceKind);
        Assert.Equal(src.Id, e.SourceId);
        Assert.Equal(1, e.Seq);                                   // "seq = next per source"
        Assert.Equal("original", e.Kind);
        Assert.Equal("2026-03-10", e.Date);
        Assert.Equal("strict", e.Placement);                      // "the kernel stores placement on every entry"
        Assert.False(e.Late);
        Assert.Equal(2, e.LineCount);
        Assert.Equal(Clock.GetUtcNow(), e.PostedAt);              // "posted_at = the clock now (TimeProvider), never caller-supplied"
        Assert.Equal(2, lines.Count);
        Assert.Equal(lines.Sum(l => l.Dr), lines.Sum(l => l.Cr));
        Assert.Equal(12345, lines.Sum(l => l.Dr));
        Assert.All(lines, l => Assert.True((l.Dr > 0) ^ (l.Cr > 0)));   // one side per line
        Assert.Equal(new[] { "5110", "1110" }, lines.Select(l => l.Code));
        Assert.NotNull(lines[0].Rule);
    }

    [Fact]
    public async Task L_I1_SecondEntryOfTheSameSourceGetsTheNextSeq()
    {
        var co = await NewCompanyAsync();
        var src = Src();
        var a = await Post(co, Intent(src, "2026-03-10", Placement.Strict, Pair()));
        var b = await Post(co, Intent(src, "2026-03-11", Placement.Strict, Pair(), kind: EntryKind.Correction, revision: 2));
        Assert.Equal(1, (await Entry(co, a.EntryId)).Seq);
        var eb = await Entry(co, b.EntryId);
        Assert.Equal(2, eb.Seq);
        Assert.Equal("correction", eb.Kind);
        Assert.Equal(2, eb.Revision);
    }

    [Fact]
    public async Task L_I1_AnUnbalancedIntentIsRefusedAsLedgerInvariant500AndNothingIsWritten()
    {
        var co = await NewCompanyAsync();
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 10000, 0), A("1110", 0, 9999)])));
        AssertRefused(e, "ledger.invariant", 500);
        Assert.Equal(0, await EntryCount(co));
        Assert.Equal(0, await LineCount(co));
    }

    // Mock `ledgerFor` vector (L2 Step 1): "a CN line with negative VAT posts credit-side" — a negative net is flipped, a stored amount is never negative.
    [Fact]
    public async Task L_I1_ANegativeInputAmountPostsOnTheOtherSideAndNoStoredAmountIsEverNegative()
    {
        var co = await NewCompanyAsync();
        // Inputs are SIGNED (spec 4.2 step 3, ruling 2026-12-16): the negative side is flipped, never refused; no stored amount is ever negative.
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", -100, 0), A("1110", 0, -100)]));
        var lines = await Lines(co, posted.EntryId);
        Assert.All(lines, l => Assert.True(l.Dr >= 0 && l.Cr >= 0 && (l.Dr > 0) ^ (l.Cr > 0)));
        Assert.Equal((0L, 100L), (lines.Single(l => l.Code == "5110").Dr, lines.Single(l => l.Code == "5110").Cr));
        Assert.Equal((100L, 0L), (lines.Single(l => l.Code == "1110").Dr, lines.Single(l => l.Code == "1110").Cr));
    }

    [Fact]
    public async Task L_I1_MergeSumsTheSameKeyDropsNetZeroPostsANegativeNetOnTheOtherSideAndKeepsFirstAppearanceOrder()
    {
        var co = await NewCompanyAsync();
        var peers = await PeerExpenseCodes(co);
        Assert.True(peers.Count >= 2, "the template should have at least two more expense accounts of 5110's sub-class");
        var (peer, peer2) = (peers[0], peers[1]);
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
        [
            A(peer, 3000, 0, "r1"),          // first appearance order: peer, 5110, 1110
            A("5110", 5000, 0, "r1"),
            A("1110", 0, 10000, "r1"),
            A(peer, 2000, 0, "r1"),          // same key (code, rule, party, open item, dims): merged into the first -> Dr 5000
            A(peer2, 700, 0, "zero"),        // nets to 0 with the next: dropped
            A(peer2, 0, 700, "zero"),
            A("5110", 0, 0, "r1"),           // a zero line merges into 5110 without changing it
            A("1110", 400, 0, "r1"),         // net on 1110 = 400 debit - 10000 credit -> credit 9600 ("a negative net posts on the credit side")
            A("5110", 0, 400, "r1"),         // 5110: 5000 - 400 = 4600 debit
            A("1110", 0, 0, "r1"),
        ]));
        var lines = await Lines(co, posted.EntryId);
        Assert.Equal(new[] { peer, "5110", "1110" }, lines.Select(l => l.Code));   // net-0 line dropped, first appearance order kept
        Assert.Equal((5000L, 0L), (lines[0].Dr, lines[0].Cr));
        Assert.Equal((4600L, 0L), (lines[1].Dr, lines[1].Cr));
        Assert.Equal((0L, 9600L), (lines[2].Dr, lines[2].Cr));
        Assert.Equal(lines.Sum(l => l.Dr), lines.Sum(l => l.Cr));
        Assert.Equal(3, (await Entry(co, posted.EntryId)).LineCount);                 // line_count = the number of STORED (merged) lines
    }

    [Fact]
    public async Task L_I1_LinesWithDifferentRuleOrPartyOrOpenItemOrDimensionsDoNotMerge()
    {
        var co = await NewCompanyAsync();
        var party = await NewPartyAsync(co);
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict,
        [
            A("5110", 100, 0, "a"), A("5110", 100, 0, "b"),
            A("5110", 100, 0, "a", party: party),
            A("5110", 100, 0, "a", oi: Guid.NewGuid()),
            A("5110", 100, 0, "a", party: party),   // equals the third line: merges into it
            A("1110", 0, 500, "a"),
        ]));
        var lines = await Lines(co, posted.EntryId);
        Assert.Equal(5, lines.Count);
        Assert.Equal(200, lines.Single(l => l.PartyId == party).Dr);
        Assert.Equal(lines.Sum(l => l.Dr), lines.Sum(l => l.Cr));
    }

    [Fact]
    public async Task L_I1_ADimensionOrderingDifferenceStillMergesBecauseTheKeyIsCanonical()
    {
        var co = await NewCompanyAsync();
        var types = await Rows(co, "SELECT t.key, v.code FROM teas.dimension_types t JOIN teas.dimension_values v ON v.company_id = t.company_id AND v.type_key = t.key WHERE t.company_id = @c ORDER BY t.key, v.code");
        var tags = types.GroupBy(r => (string)r[0]!).Select(g => (g.Key, (string)g.First()[1]!)).Take(2).ToList();
        Assert.Equal(2, tags.Count);   // the template has two dimension types
        var d1 = new Dictionary<string, string> { [tags[0].Item1] = tags[0].Item2, [tags[1].Item1] = tags[1].Item2 };
        var d2 = new Dictionary<string, string> { [tags[1].Item1] = tags[1].Item2, [tags[0].Item1] = tags[0].Item2 };
        var posted = await Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0, dims: d1), A("5110", 100, 0, dims: d2), A("1110", 0, 200)]));
        Assert.Equal(2, (await Lines(co, posted.EntryId)).Count);
    }

    [Fact]
    public async Task L_I1_ADimensionTagMustNameATypeAndValueOfTheCompany()
    {
        var co = await NewCompanyAsync();
        var bad = new Dictionary<string, string> { ["no-such-type"] = "X" };
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0, dims: bad), A("1110", 0, 100)])));
        AssertRefused(e, "ledger.invariant", 500);
        Assert.Equal(0, await EntryCount(co));
    }

    [Theory]
    [InlineData("9999")]   // unknown account
    [InlineData("1100")]   // a header (not postable)
    [InlineData("5110-inactive")]   // deactivated below
    public async Task L_I1_AnUnknownHeaderOrInactiveAccountIsRefusedAsLedgerAccountInvalid422(string code)
    {
        var co = await NewCompanyAsync();
        if (code == "5110-inactive") { await Setup(co, "UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '5110'"); code = "5110"; }
        var e = await Refused(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A(code, 100, 0), A("1110", 0, 100)])));
        AssertRefused(e, "ledger.account_invalid", 422);
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task L_I1_AnAccountDeactivatedSinceStillAcceptsTheExactMirrorOfAnEarlierEntry()
    {
        var co = await NewCompanyAsync();
        var original = await PostPair(co, "2026-03-10", Placement.Strict);
        await Setup(co, "UPDATE teas.accounts SET active = false WHERE company_id = @c AND code = '5110'");
        var rev = await Reverse(co, original.EntryId, ReversalWhen.Today);   // "active — except a Reversal"
        Assert.Equal("reversal", (await Entry(co, rev.EntryId)).Kind);
        // ... but a NEW entry on the inactive account is refused
        var e = await Refused(() => PostPair(co, "2026-03-11", Placement.Strict));
        AssertRefused(e, "ledger.account_invalid", 422);
    }

    [Fact]
    public async Task L_I1_AnEmptyEntryIsRefusedExceptTheYearCloseWhichStoresLineCountZero()
    {
        var co = await NewCompanyAsync();
        await Assert.ThrowsAnyAsync<Exception>(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [])));
        await Assert.ThrowsAnyAsync<Exception>(() => Post(co, Intent(Src(), "2026-03-10", Placement.Strict, [A("5110", 100, 0), A("5110", 0, 100)])));   // merges to nothing
        Assert.Equal(0, await EntryCount(co));

        var yc = await Post(co, Intent(new PostingSource(SourceKind.YearClose, Guid.NewGuid()), "2026-12-31", Placement.YearClose, []));
        var e = await Entry(co, yc.EntryId);
        Assert.Equal(0, e.LineCount);
        Assert.Equal("year_close", e.Placement);
        Assert.Equal("year_close", e.SourceKind);
        Assert.Empty(await Lines(co, yc.EntryId));
    }

    [Fact]
    public async Task L_I1_ARawUnbalancedInsertThatBypassesTheAppFailsAtCommit()
    {
        var co = await NewCompanyAsync();
        var ex = await Assert.ThrowsAsync<PostgresException>(() => _db.AsAppAsync(In(co), async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("""
                INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, placement, line_count)
                  VALUES (@c, gen_random_uuid(), 'test', gen_random_uuid(), 1, 'original', DATE '2026-03-10', 'strict', 2) RETURNING id
                """, c, t);
            cmd.Parameters.AddWithValue("c", co);
            var id = (Guid)(await cmd.ExecuteScalarAsync())!;
            await using var l = new NpgsqlCommand("""
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                SELECT @c, @e, v.n, a.id, a.code, a.name_th, v.dr, v.cr, 'raw' FROM teas.accounts a, (VALUES (1, 100, 0, '5110'), (2, 0, 90, '1110')) AS v(n, dr, cr, code)
                WHERE a.company_id = @c AND a.code = v.code
                """, c, t);
            l.Parameters.AddWithValue("c", co);
            l.Parameters.AddWithValue("e", id);
            await l.ExecuteNonQueryAsync();
            return 0;
        }, commit: true));
        Assert.Contains("ledger.invariant", ex.MessageText);
        Assert.Equal(0, await EntryCount(co));
    }

    [Fact]
    public async Task L_I1_ALineAppendedToAnEntryTheKernelStoredFailsAtCommitAndTheStoredEntryNeverChanges()
    {
        var co = await NewCompanyAsync();
        var posted = await PostPair(co, "2026-03-10", Placement.Strict);
        var before = await Lines(co, posted.EntryId);
        var ex = await Assert.ThrowsAsync<PostgresException>(() => _db.AsAppAsync(In(co), async (c, t) =>
        {
            await using var l = new NpgsqlCommand("""
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                SELECT @c, @e, 3, a.id, a.code, a.name_th, 5, 0, 'late' FROM teas.accounts a WHERE a.company_id = @c AND a.code = '5110'
                """, c, t);
            l.Parameters.AddWithValue("c", co);
            l.Parameters.AddWithValue("e", posted.EntryId);
            await l.ExecuteNonQueryAsync();
            return 0;
        }, commit: true));
        Assert.Contains("ledger.invariant", ex.MessageText);
        Assert.Equal(before, await Lines(co, posted.EntryId));
    }

    [Fact]
    public async Task L_I1_PreviewRunsTheSamePipelineWithoutWritingOrLocking_AndPostTakesTheYearAndMonthLocksShared()
    {
        var co = await NewCompanyAsync();
        // 4.6: key = hashtextextended(company_id::text || '|' || k, 0), k = 'Y'||year or the month
        async Task<bool> CanTakeExclusive(string k) => await _db.AsAppAsync(ScopeState.None, async (c, t) =>
        {
            await using var cmd = new NpgsqlCommand("SELECT pg_try_advisory_xact_lock(hashtextextended(@c::text || '|' || @k, 0))", c, t);
            cmd.Parameters.AddWithValue("c", co);
            cmd.Parameters.AddWithValue("k", k);
            return (bool)(await cmd.ExecuteScalarAsync())!;
        });

        var intent = Intent(Src(), "2026-03-10", Placement.Strict, Pair());
        bool yearFreeDuringPreview = false, monthFreeDuringPreview = false, yearFreeDuringPost = true, monthFreeDuringPost = true, otherMonthFreeDuringPost = false;

        await InKernel(co, k => k.PreviewAsync(intent, default), commit: false, beforeCommit: async () =>
        {
            yearFreeDuringPreview = await CanTakeExclusive("Y2026");
            monthFreeDuringPreview = await CanTakeExclusive("2026-03");
        });
        Assert.True(yearFreeDuringPreview && monthFreeDuringPreview, "Preview takes no locks");
        Assert.Equal(0, await EntryCount(co));

        await InKernel(co, k => k.PostAsync(intent, default), beforeCommit: async () =>
        {
            yearFreeDuringPost = await CanTakeExclusive("Y2026");       // someone wanting the year EXCLUSIVE (year close) must wait for a poster
            monthFreeDuringPost = await CanTakeExclusive("2026-03");    // ... and so must a month close of that month
            otherMonthFreeDuringPost = await CanTakeExclusive("2026-04");
        });
        Assert.False(yearFreeDuringPost, "Post holds the year key (shared)");
        Assert.False(monthFreeDuringPost, "Post holds the month key (shared)");
        Assert.True(otherMonthFreeDuringPost, "another month is untouched");
        Assert.Equal(1, await EntryCount(co));

        // locks are transaction-scoped: gone after commit
        Assert.True(await CanTakeExclusive("Y2026"));
        Assert.True(await CanTakeExclusive("2026-03"));
    }

}
