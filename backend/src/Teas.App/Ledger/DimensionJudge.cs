using System.Text.Json;
using Teas.App.Platform;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger;

/// <summary>One document line as SP4.2 hands it over: its id, a canonical rendering of its content (a changed line is a new fault key), the tags it carries itself, and the entry it alone would post.</summary>
public sealed record JudgedLine(string Id, string Content, IReadOnlyDictionary<string, string>? Tags, PostingIntent Intent);

/// <summary>A document as it would post: its type, the header tags, every line, and the whole entry (tax, cash and control lines no document line stands behind are only in it).</summary>
public sealed record JudgedDocument(DocType Type, IReadOnlyDictionary<string, string>? HeaderTags, IReadOnlyList<JudgedLine> Lines, PostingIntent Whole);

/// <summary>The contract's MissingItem for a dimension fault: always <c>header.dimensions</c> / <c>dimension.rule</c> (the fix is at the document header).</summary>
public sealed record DimensionProblem(string Field, string Message, string Code = "dimension.rule");

/// <summary>
/// SP4.1 L4 (spec 4.4): the dimension rules of a document, judged exactly as the mock's <c>dimensionProblems</c>. A fault is KEYED by the document line it comes from and that line's content, so an
/// edited or new line is judged in full while an unchanged line keeps the pass it had; with <c>before</c> only a fault the change INTRODUCES counts (a rule made stricter later never blocks a note
/// edit on an old document; not retroactive). An inactive value is refused for new use only: the same fault in <c>before</c> is not new. SP4.2 calls it BEFORE number allocation. Reads only (the
/// kernel previews without locks). Runs on the caller's command transaction.
/// </summary>
public sealed class DimensionJudge(TeasDbContext db, ILedgerKernel kernel, TenantScope scope)
{
    static readonly HashSet<DocType> NoDimensions = [DocType.OB, DocType.DP, DocType.PR, DocType.FA];   // these post exactly their own frozen rows
    static readonly HashSet<DocType> Adjusts = [DocType.CN, DocType.DN, DocType.PCN, DocType.PDN];   // mirror the invoice / bill they adjust: only the company's tags are judged

    public async Task<IReadOnlyList<DimensionProblem>> ProblemsAsync(JudgedDocument now, JudgedDocument? before, CancellationToken ct)
    {
        var master = await LoadAsync(scope.Current.CompanyId ?? throw new TeasException("auth.forbidden"), ct);
        var faults = await FaultsAsync(master, now, ct);
        if (faults.Count == 0) return [];
        var old = before is null ? [] : await FaultsAsync(master, before, ct);
        return [.. faults.Where(f => !old.ContainsKey(f.Key)).Select(f => new DimensionProblem("header.dimensions", f.Value))];
    }

    sealed record Master(Dictionary<string, string> Types, Dictionary<(string, string), (string Name, bool Active)> Values, Dictionary<string, Dictionary<string, string>> AccountRules);

    async Task<Master> LoadAsync(Guid company, CancellationToken ct)
    {
        var c = TxSql.P("c", company);
        var types = (await Q.ManyAsync(db, "SELECT key, name_th FROM teas.dimension_types WHERE company_id = @c", r => (r.GetString(0), r.GetString(1)), ct, c)).ToDictionary(x => x.Item1, x => x.Item2);
        var values = (await Q.ManyAsync(db, "SELECT type_key, code, name_th, active FROM teas.dimension_values WHERE company_id = @c", r => (r.GetString(0), r.GetString(1), r.GetString(2), r.GetBoolean(3)), ct, TxSql.P("c", company)))
            .ToDictionary(x => (x.Item1, x.Item2), x => (x.Item3, x.Item4));
        var rules = (await Q.ManyAsync(db, "SELECT code, dimension_rules::text FROM teas.accounts WHERE company_id = @c AND dimension_rules IS NOT NULL AND dimension_rules <> '{}'::jsonb",
                r => (r.GetString(0), JsonSerializer.Deserialize<Dictionary<string, string>>(r.GetString(1)) ?? []), ct, TxSql.P("c", company)))
            .ToDictionary(x => x.Item1, x => x.Item2);
        return new(types, values, rules);
    }

    async Task<Dictionary<string, string>> FaultsAsync(Master m, JudgedDocument d, CancellationToken ct)
    {
        var out_ = new Dictionary<string, string>();
        if (NoDimensions.Contains(d.Type)) return out_;
        foreach (var tags in new[] { d.HeaderTags }.Concat(d.Lines.Select(l => l.Tags)))
            foreach (var (k, v) in tags ?? new Dictionary<string, string>())
            {
                if (!m.Types.TryGetValue(k, out var typeName) || !m.Values.TryGetValue((k, v), out var value))
                    out_[$"unknown|{k}|{v}"] = $"มิติ {k} = {v} ไม่มีในมิติของบริษัทนี้ ทางออก: เลือกค่ามิติจากรายการ";
                else if (!value.Active)
                    out_[$"inactive|{k}|{v}"] = $"ค่ามิติ {typeName} {v} {value.Name} ปิดใช้งานแล้ว ทางออก: เลือกค่าอื่น";
            }
        if (Adjusts.Contains(d.Type)) return out_;

        void Check(IReadOnlyList<JournalLinePreview> lines, string tag)
        {
            foreach (var l in lines)
                if (m.AccountRules.TryGetValue(l.AccountCode, out var rules))
                    foreach (var (k, rule) in rules)
                    {
                        var name = m.Types.GetValueOrDefault(k) ?? k;
                        var has = l.Dimensions is not null && l.Dimensions.TryGetValue(k, out var x) && x.Length > 0;
                        if (rule == "required" && !has) out_[$"req|{tag}|{l.AccountCode}|{k}"] = $"บัญชี {l.AccountCode} ต้องระบุ{name} ทางออก: ระบุมิติที่หัวเอกสาร";
                        if (rule == "forbidden" && has) out_[$"forb|{tag}|{l.AccountCode}|{k}"] = $"บัญชี {l.AccountCode} ห้ามระบุ{name} ทางออก: เอา{name}ออกจากเอกสาร";
                    }
        }

        // a fault is keyed by the DOCUMENT line it comes from and that line's content
        var seen = new HashSet<string>(); var unresolved = new List<string>();
        foreach (var l in d.Lines)
        {
            JournalEntryPreview? entry;
            try { entry = (await kernel.PreviewAsync(l.Intent, ct)).Entry; }
            catch (TeasException) { unresolved.Add($"{l.Id}:{l.Content}"); continue; }   // a half-filled line that does not resolve is the missing list's business; the document-level check is keyed by its content too
            Check(entry.Lines, $"{l.Id}:{l.Content}");
            foreach (var x in entry.Lines) seen.Add(x.AccountCode);
        }
        JournalEntryPreview whole;
        try { whole = (await kernel.PreviewAsync(d.Whole, ct)).Entry; }
        catch (TeasException) { return out_; }
        Check([.. whole.Lines.Where(x => !seen.Contains(x.AccountCode))], unresolved.Count > 0 ? $"doc:{string.Join(',', unresolved)}" : "doc");   // the postings no document line stands behind
        return out_;
    }
}
