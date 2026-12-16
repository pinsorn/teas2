using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using Teas.App.Ledger.PostingRules;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger;

/// <summary>SP4.1 4.2. Async (SP3 is async throughout). It runs on the caller's command transaction and never opens, commits or ends one.</summary>
public interface ILedgerKernel
{
    /// <summary>Validates, places, locks, writes and returns the stored entry. The caller COMMITS before it disposes its <see cref="TenantScope"/> (the deferred balance trigger runs under the GUC at COMMIT).</summary>
    Task<PostedEntry> PostAsync(PostingIntent intent, CancellationToken ct);
    /// <summary>The same resolve / merge / placement without locks or writes ("ดู JE").</summary>
    Task<PostingPreview> PreviewAsync(PostingIntent intent, CancellationToken ct);
    /// <summary>The exact mirror of a stored entry as a new entry of the same source (4.3).</summary>
    Task<PostedEntry> ReverseAsync(Guid entryId, ReversalWhen when, CancellationToken ct);
}

/// <summary>
/// The only writer of <c>journal_entries</c> / <c>journal_lines</c> and the only caller of <see cref="PostingResolver"/> (architecture tests). Money is satang; the kernel
/// computes no amount (L-F20). <c>placement</c> and <c>line_count</c> are stored on every entry (the balance trigger and L-I7 read them).
/// </summary>
public sealed class LedgerKernel(TeasDbContext db, TenantScope scope, TimeProvider clock, PostingResolver resolver, PeriodGate gate) : ILedgerKernel
{
    /// <summary>The revenue / expense classes: what a year close sweeps and what a pre-first opening balance may not carry.</summary>
    internal static readonly string[] PlClasses = ["sales-revenue", "other-income", "cost-of-sales", "selling-admin-expense", "other-expense", "finance-cost", "income-tax"];

    static TeasException Invariant(string what) => new("ledger.invariant", what);

    Guid Company => scope.Current.CompanyId ?? throw new InvalidOperationException("the ledger needs TenantScope.Enter(company, ...)");

    static async Task<List<T>> QueryAsync<T>(NpgsqlCommand cmd, Func<NpgsqlDataReader, T> map, CancellationToken ct)
    {
        await using var c = cmd;
        await using var r = await c.ExecuteReaderAsync(ct);
        var list = new List<T>();
        while (await r.ReadAsync(ct)) list.Add(map(r));
        return list;
    }

    // ---------------------------------------------------------------- steps 1-3: resolve, snapshot, merge

    sealed record Built(List<LedgerLine> Lines, List<RuleWinner> Winners, Dictionary<string, string> AccountBySourceLine, Dictionary<string, AccountFacts> Accounts,
        List<(AccountingRole Role, AccountFacts Account)> RoleChecks, List<AccountFacts> ManualAccounts);

    async Task<Built> BuildAsync(Guid company, PostingIntent intent, bool lockAccounts, CancellationToken ct)
    {
        if (intent.Kind == EntryKind.Reversal) throw Invariant("Post never takes Kind = Reversal; only Reverse writes one");   // the kernel verifies the exemption itself (4.3)
        var winners = new List<RuleWinner>();
        var draft = new List<(IntentLine Src, LedgerLine Line)>();
        var bySource = new Dictionary<string, string>();
        foreach (var l in intent.Lines)
        {
            switch (l)
            {
                case RoleLine rl:
                    var r = await resolver.ResolveAsync(company, rl.Role, rl.Ctx, ct);
                    winners.Add(new RuleWinner(rl.Role, r.Level, r.Key, r.Code, r.Name, r.Rule));   // the ONE resolution a line's account is stamped from (ST2c N1)
                    if (rl.SourceLineId is not null) bySource[rl.SourceLineId] = r.Code;
                    draft.Add((l, new LedgerLine(r.AccountId, r.Code, r.Name, rl.DebitSatang, rl.CreditSatang, rl.Role.ToString(), r.Rule, r.Level.Db(), r.Key,
                        rl.PartyId, null, rl.OpenItemId, rl.Dimensions, rl.SourceLineId, null)));
                    break;
                case AccountLine al:
                    if (al.SourceLineId is not null) bySource[al.SourceLineId] = al.AccountCode;   // L-I26: a verbatim JV / bank line maps too
                    draft.Add((l, new LedgerLine(Guid.Empty, al.AccountCode, "", al.DebitSatang, al.CreditSatang, null, al.Rule, null, null,
                        al.PartyId, null, al.OpenItemId, al.Dimensions, al.SourceLineId, al.Description)));
                    break;
                default: throw Invariant("unknown intent line");
            }
        }

        var accounts = await LoadAccountsAsync(company, draft.Select(d => d.Line.Code).Distinct().ToArray(), lockAccounts, ct);
        var parties = await LoadPartiesAsync(company, draft.Select(d => d.Line.PartyId).OfType<Guid>().Distinct().ToArray(), ct);
        var roleChecks = new List<(AccountingRole, AccountFacts)>();
        var manual = new List<AccountFacts>();
        var lines = new List<LedgerLine>();
        foreach (var (src, line) in draft)
        {
            if (!accounts.TryGetValue(line.Code, out var a)) throw new TeasException("ledger.account_invalid", $"บัญชี {line.Code} ไม่มีในผังบัญชี");
            if (src is RoleLine rl2) roleChecks.Add((rl2.Role, a));
            else if (intent.Manual != ManualScope.None) manual.Add(a);
            string? partyName = null;
            if (line.PartyId is { } pid && !parties.TryGetValue(pid, out partyName)) throw Invariant($"party {pid} is not a party of this company");
            lines.Add(line with { AccountId = a.Id, Name = a.Name, PartyName = partyName });
        }
        return new Built(intent.Verbatim ? AsEntered(lines) : JournalMath.Merge(lines), winners, bySource, accounts, roleChecks, manual);
    }

    /// <summary>A Verbatim intent (user-entered journals) keeps its lines as entered, in order; a zero line is dropped; each stored line has exactly one side &gt; 0.</summary>
    static List<LedgerLine> AsEntered(List<LedgerLine> lines)
    {
        var kept = lines.Where(l => l.Debit != 0 || l.Credit != 0).ToList();
        if (kept.Any(l => l.Debit < 0 || l.Credit < 0 || (l.Debit > 0) == (l.Credit > 0))) throw Invariant("a verbatim line has exactly one side greater than zero");
        return kept;
    }

    /// <summary>Post reads its accounts FOR SHARE (held to commit): an account write (code / class / postable freeze, deactivation) locks the row FOR UPDATE and so serializes with an in-flight posting both ways. Preview stays lock-free.</summary>
    async Task<Dictionary<string, AccountFacts>> LoadAccountsAsync(Guid company, string[] codes, bool share, CancellationToken ct)
    {
        try
        {
            return (await QueryAsync(TxSql.Cmd(db, "SELECT id, code, name_th, class, sub_class, control_role, postable, active FROM teas.accounts WHERE company_id = @c AND code = ANY(@codes) ORDER BY code" + (share ? " FOR SHARE" : ""),
                    TxSql.P("c", company), TxSql.P("codes", codes)),
                r => new AccountFacts(r.GetGuid(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6), r.GetBoolean(7)), ct))
            .ToDictionary(a => a.Code);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }
    }

    async Task<Dictionary<Guid, string>> LoadPartiesAsync(Guid company, Guid[] ids, CancellationToken ct) =>
        ids.Length == 0 ? [] : (await QueryAsync(TxSql.Cmd(db, "SELECT id, name FROM teas.parties WHERE company_id = @c AND id = ANY(@ids)", TxSql.P("c", company), TxSql.P("ids", ids)),
            r => (r.GetGuid(0), r.GetString(1)), ct)).ToDictionary(x => x.Item1, x => x.Item2);

    // ---------------------------------------------------------------- step 5: validate

    async Task ValidateAsync(Guid company, PostingIntent intent, Built b, bool post, CancellationToken ct)
    {
        if (b.Lines.Count == 0 && !(intent.Source.Kind == SourceKind.YearClose && intent.Placement == Placement.YearClose))
            throw Invariant("an entry with no line is refused (only the year close may be empty)");
        if (!JournalMath.Balanced(b.Lines)) throw Invariant($"the entry does not balance: debit {b.Lines.Sum(l => l.Debit)} credit {b.Lines.Sum(l => l.Credit)} (satang)");
        foreach (var a in b.Lines.Select(l => b.Accounts[l.Code]).Distinct())
        {
            if (!a.Postable) throw new TeasException("ledger.account_invalid", $"บัญชี {a.Code} เป็นบัญชีหมวด ลงรายการไม่ได้");
            if (!a.Active) throw new TeasException("ledger.account_invalid", $"บัญชี {a.Code} ปิดใช้งานแล้ว");
        }
        // an opening balance dated before the first period row carries no revenue / expense line (no year could ever sweep it); inside the rows a mid-year start may (L5b review B4)
        if (intent.Source.Kind == SourceKind.Opening && b.Lines.Select(l => b.Accounts[l.Code]).FirstOrDefault(a => PlClasses.Contains(a.Class)) is { } pl)
        {
            var first = (await QueryAsync(TxSql.Cmd(db, "SELECT min(month) FROM teas.periods WHERE company_id = @c", TxSql.P("c", company)), r => r.IsDBNull(0) ? null : r.GetString(0), ct)).Single();
            if (first is null || string.CompareOrdinal(PeriodGate.MonthKey(intent.Date), first) < 0)
                throw Invariant($"an opening balance dated before the first period row carries no revenue or expense line ({pl.Code})");
        }
        foreach (var (role, a) in b.RoleChecks)
            if (!RoleFit.Fits(role, a))
                throw new TeasException("posting.class_mismatch", $"บทบาท {role} ต้องใช้บัญชีหมวด{RoleFit.Th(role)} แต่ {a.Code} {a.Name} เป็นบัญชีหมวดอื่น");
        if (b.ManualAccounts.Count > 0)
        {
            var ids = b.ManualAccounts.Select(a => a.Id).Distinct().ToArray();
            var ruleRoles = (await QueryAsync(TxSql.Cmd(db, "SELECT account_id, role FROM teas.posting_rules WHERE company_id = @c AND account_id = ANY(@ids)", TxSql.P("c", company), TxSql.P("ids", ids)),
                r => (r.GetGuid(0), r.GetString(1)), ct)).ToLookup(x => x.Item1, x => Enum.Parse<AccountingRole>(x.Item2));
            foreach (var a in b.ManualAccounts)
            {
                var roles = ruleRoles[a.Id].ToList();
                if (a.ControlRole is not null && Enum.TryParse<AccountingRole>(a.ControlRole, out var cr)) roles.Add(cr);
                if (ControlExit.Of(a, roles, intent.Manual) is { } owner) throw new TeasException("ledger.control_account", owner);
            }
        }
        // a line on an ITEM control account (by role, L-F6) carries its party and its open item
        var itemRoles = ControlRoles.Item.Select(r => r.ToString()).ToArray();
        var control = (await QueryAsync(TxSql.Cmd(db, """
            SELECT id FROM teas.accounts WHERE company_id = @c AND control_role = ANY(@roles)
            UNION SELECT account_id FROM teas.posting_rules WHERE company_id = @c AND level = 'default' AND key IS NULL AND role = ANY(@roles)
            """, TxSql.P("c", company), TxSql.P("roles", itemRoles)), r => r.GetGuid(0), ct)).ToHashSet();
        foreach (var l in b.Lines.Where(l => control.Contains(l.AccountId) && (l.PartyId is null || l.OpenItemId is null)))
            throw Invariant($"a line on the item control account {l.Code} needs a party and an open item");
        // every dimension tag names a type and a value of this company, active or not
        var tags = b.Lines.SelectMany(l => l.Dimensions ?? new Dictionary<string, string>()).Distinct().ToList();
        if (tags.Count > 0)
        {
            // a Post holds its tagged values FOR SHARE to commit: a value / type delete locks FOR UPDATE and re-checks "in use" afterwards, so it waits for this posting and then sees its tags (L-I25)
            var known = post
                ? (await QueryAsync(TxSql.Cmd(db, "SELECT type_key, code FROM teas.dimension_values WHERE company_id = @c AND (type_key, code) IN (SELECT * FROM unnest(@k::text[], @v::text[])) ORDER BY type_key, code FOR SHARE",
                    TxSql.P("c", company), TxSql.P("k", tags.Select(t => t.Key).ToArray()), TxSql.P("v", tags.Select(t => t.Value).ToArray())), r => (r.GetString(0), r.GetString(1)), ct)).ToHashSet()
                : (await QueryAsync(TxSql.Cmd(db, "SELECT type_key, code FROM teas.dimension_values WHERE company_id = @c", TxSql.P("c", company)), r => (r.GetString(0), r.GetString(1)), ct)).ToHashSet();
            foreach (var t in tags.Where(t => !known.Contains((t.Key, t.Value)))) throw Invariant($"dimension tag {t.Key}={t.Value} is not a type and value of this company");
        }
    }

    // ---------------------------------------------------------------- the public three

    public async Task<PostingPreview> PreviewAsync(PostingIntent intent, CancellationToken ct)
    {
        var company = Company;
        var b = await BuildAsync(company, intent, lockAccounts: false, ct);
        var placed = await gate.PlaceAsync(company, intent.Placement, intent.Date, b.Lines.Select(l => l.Code).ToArray(), intent.Source.Kind, locks: false, ct);
        await ValidateAsync(company, intent, b, post: false, ct);   // the SAME pipeline: validation takes no locks and writes nothing
        return new PostingPreview(ToPreview(intent.Kind, placed, null, intent.Revision, b.Lines), b.Winners);
    }

    public async Task<PostedEntry> PostAsync(PostingIntent intent, CancellationToken ct)
    {
        var company = Company;
        try { await PostingConfig.LockSharedAsync(db, company, ct); }   // before it resolves: a rule write that re-points a control account waits for this posting, then sees it
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }
        var b = await BuildAsync(company, intent, lockAccounts: true, ct);
        var placed = await gate.PlaceAsync(company, intent.Placement, intent.Date, b.Lines.Select(l => l.Code).ToArray(), intent.Source.Kind, locks: true, ct);
        try { await ValidateAsync(company, intent, b, post: true, ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }   // the tagged values are locked in key order, but another command may hold them the other way round
        var (id, postedAt) = await WriteAsync(company, intent.Source, intent.Kind, placed, intent.Placement, intent.Revision, null, b.Lines, ct);
        return new PostedEntry(id, ToPreview(intent.Kind, placed, postedAt, intent.Revision, b.Lines), b.AccountBySourceLine);
    }

    public async Task<PostedEntry> ReverseAsync(Guid entryId, ReversalWhen when, CancellationToken ct)
    {
        var company = Company;
        var original = (await QueryAsync(TxSql.Cmd(db, "SELECT source_kind, source_id, date, placement FROM teas.journal_entries WHERE company_id = @c AND id = @e", TxSql.P("c", company), TxSql.P("e", entryId)),
            r => (Kind: r.GetString(0), Source: r.GetGuid(1), Date: new BusinessDate(r.GetFieldValue<DateOnly>(2)), Placement: r.GetString(3)), ct)).SingleOrDefault();
        if (original.Kind is null) throw new TeasException("record.not_found", "journal entry not found");
        var sourceKind = Enum.GetValues<SourceKind>().Single(k => k.Db() == original.Kind);
        // the kernel verifies every exemption itself (4.3): a caller cannot claim one
        var yearClose = sourceKind == SourceKind.YearClose;
        if (when == ReversalWhen.YearEnd != yearClose) throw Invariant(yearClose ? "a year-close entry is reversed only with YearEnd" : "YearEnd reverses only a year-close entry");
        if (when == ReversalWhen.AtOriginalExempt && original.Placement != Placement.AtDate.Db()) throw Invariant("AtOriginalExempt reverses only an entry placed at_date");
        var lines = await QueryAsync(TxSql.Cmd(db, """
            SELECT account_id, account_code, account_name, debit, credit, role, rule, rule_level, rule_key, party_id, party_name, open_item_id, dimensions::text, source_line_id, description
            FROM teas.journal_lines WHERE company_id = @c AND entry_id = @e ORDER BY line_no
            """, TxSql.P("c", company), TxSql.P("e", entryId)), r => new LedgerLine(r.GetGuid(0), r.GetString(1), r.GetString(2), (long)(r.GetDecimal(3) * 100m), (long)(r.GetDecimal(4) * 100m),
                r.IsDBNull(5) ? null : r.GetString(5), r.GetString(6), r.IsDBNull(7) ? null : r.GetString(7), r.IsDBNull(8) ? null : r.GetString(8),
                r.IsDBNull(9) ? null : r.GetGuid(9), r.IsDBNull(10) ? null : r.GetString(10), r.IsDBNull(11) ? null : r.GetGuid(11),
                JsonSerializer.Deserialize<Dictionary<string, string>>(r.GetString(12)) is { Count: > 0 } d ? d : null, r.IsDBNull(13) ? null : r.GetString(13), r.IsDBNull(14) ? null : r.GetString(14)), ct);

        // every `when` but YearEnd first refuses an original dated in a closed year (one guard on every reversal path, AC6 F4)
        await gate.LockSharedAsync(company, [original.Date], ct);
        if (when != ReversalWhen.YearEnd) await gate.RefuseYearClosedAsync(company, original.Date, ct);
        if ((await QueryAsync(TxSql.Cmd(db, "SELECT 1 FROM teas.journal_entries WHERE company_id = @c AND reverses_entry_id = @e", TxSql.P("c", company), TxSql.P("e", entryId)), r => 1, ct)).Count > 0)
            throw Invariant($"entry {entryId} is already reversed (callers check finality first)");

        var late = false;
        var (placement, asked) = when switch
        {
            ReversalWhen.Today => (Placement.Late, BusinessDate.Today(clock)),
            ReversalWhen.Original => (Placement.Late, original.Date),
            ReversalWhen.AtOriginalExempt => (Placement.AtDate, original.Date),
            _ => (Placement.YearClose, new BusinessDate(new DateOnly(original.Date.Value.Year, 12, 31))),
        };
        if (when == ReversalWhen.Today && await gate.MonthClosedAsync(company, original.Date, ct))
        {   // the original's month is closed: FirstOpenDate (anchored on the business date), late
            asked = (await gate.PlaceAsync(company, Placement.Late, original.Date, [], sourceKind, locks: true, ct)).Date;
            late = true;
        }
        var placed = await gate.PlaceAsync(company, placement, asked, lines.Select(l => l.Code).Distinct().ToArray(), sourceKind, locks: true, ct, lateAlready: late);
        var mirror = JournalMath.Mirror(lines);
        var (id, postedAt) = await WriteAsync(company, new PostingSource(sourceKind, original.Source), EntryKind.Reversal, placed, placement, null, entryId, mirror, ct);
        return new PostedEntry(id, ToPreview(EntryKind.Reversal, placed, postedAt, null, mirror), new Dictionary<string, string>());
    }

    // ---------------------------------------------------------------- step 6: write

    async Task<(Guid Id, DateTimeOffset PostedAt)> WriteAsync(Guid company, PostingSource source, EntryKind kind, PlacedDate placed, Placement placement, int? revision, Guid? reverses, List<LedgerLine> lines, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var postedAt = clock.GetUtcNow();   // the clock, never caller-supplied
        try
        {
            await using (var cmd = TxSql.Cmd(db, """
                INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, posted_at, placement, line_count, late, revision, reverses_entry_id)
                VALUES (@c, @id, @sk, @sid,
                        (SELECT coalesce(max(seq), 0) + 1 FROM teas.journal_entries WHERE company_id = @c AND source_kind = @sk AND source_id = @sid),
                        @k, @d, @at, @pl, @n, @late, @rev, @rv)
                """, TxSql.P("c", company), TxSql.P("id", id), TxSql.P("sk", source.Kind.Db()), TxSql.P("sid", source.Id), TxSql.P("k", kind.Db()), TxSql.P("d", placed.Date.Value),
                TxSql.P("at", postedAt), TxSql.P("pl", placement.Db()), TxSql.P("n", lines.Count), TxSql.P("late", placed.Late),
                Q.N("rev", NpgsqlDbType.Integer, revision), Q.N("rv", NpgsqlDbType.Uuid, reverses)))
                await cmd.ExecuteNonQueryAsync(ct);
            var no = 0;
            foreach (var l in lines)
            {
                await using var cmd = TxSql.Cmd(db, """
                    INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, role, rule, rule_level, rule_key,
                                                    party_id, party_name, open_item_id, dimensions, source_line_id, description)
                    VALUES (@c, @e, @no, @acc, @code, @name, @dr, @cr, @role, @rule, @lvl, @key, @pid, @pn, @oi, @dims, @sl, @desc)
                    """, TxSql.P("c", company), TxSql.P("e", id), TxSql.P("no", ++no), TxSql.P("acc", l.AccountId), TxSql.P("code", l.Code), TxSql.P("name", l.Name),
                    TxSql.P("dr", l.Debit / 100m), TxSql.P("cr", l.Credit / 100m), Q.N("role", NpgsqlDbType.Text, l.Role), TxSql.P("rule", l.Rule),
                    Q.N("lvl", NpgsqlDbType.Text, l.RuleLevel), Q.N("key", NpgsqlDbType.Text, l.RuleKey), Q.N("pid", NpgsqlDbType.Uuid, l.PartyId), Q.N("pn", NpgsqlDbType.Text, l.PartyName),
                    Q.N("oi", NpgsqlDbType.Uuid, l.OpenItemId), new NpgsqlParameter("dims", NpgsqlDbType.Jsonb) { Value = JournalMath.CanonicalDimensions(l.Dimensions) },
                    Q.N("sl", NpgsqlDbType.Text, l.SourceLineId), Q.N("desc", NpgsqlDbType.Text, l.Description));
                await cmd.ExecuteNonQueryAsync(ct);
            }
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected) { throw PeriodGate.Deadlock(); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            if (e.ConstraintName == "journal_entries_one_reversal") throw Invariant($"entry {reverses} is already reversed");
            throw new TeasException("record.version_conflict", "another posting of the same source won the race; reload and retry");
        }
        return (id, postedAt);
    }

    static JournalEntryPreview ToPreview(EntryKind kind, PlacedDate placed, DateTimeOffset? postedAt, int? revision, List<LedgerLine> lines) =>
        new(placed.Date, kind, postedAt, placed.Late, revision, lines.Select(l => new JournalLinePreview(l.Code, l.Name, Satang.ToMoney(l.Debit), Satang.ToMoney(l.Credit), l.Rule,
            l.PartyName, l.PartyId, l.OpenItemId, l.Dimensions is { Count: > 0 } ? l.Dimensions : null)).ToList());
}
