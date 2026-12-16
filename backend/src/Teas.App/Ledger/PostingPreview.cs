using Teas.App.Platform;
using Teas.Domain;
using Teas.Domain.Ledger;

namespace Teas.App.Ledger;

/// <summary>Contract <c>PostingPreviewRequest</c>. <c>DocType</c> is a plain string on the wire: a name no builder answers for is 422 <c>posting.preview_type</c>, not a binding failure.</summary>
public sealed record PostingPreviewRequest(string DocType, string? ItemId = null, string? ExpenseCategory = null, string? PartyId = null);

/// <summary>The sample a builder makes of its type: the intent it would post (the preview engine resolves it through the kernel), or why it cannot yet.</summary>
public sealed record PreviewSample(PostingIntent? Intent, IReadOnlyList<string> Missing);

/// <summary>SP4.1 4.8: builds the sample intent of ONE document type for <c>/settings/posting/preview</c>. Each type's module registers its own (SP4.3 / SP4.4); until then the type is 422 <c>posting.preview_type</c>.</summary>
public interface IPostingPreviewBuilder
{
    DocType DocType { get; }
    Task<PreviewSample> BuildAsync(PostingPreviewRequest request, Guid company, CancellationToken ct);
}

/// <summary>The rule that won for a role of the sample. <c>Level</c> is the contract spelling (item, category, partyGroup, docType, default); <c>Key</c> is absent for a keyless default.</summary>
public sealed record PreviewWinner(string Role, string AccountCode, string AccountName, string Rule, string Level, string? Key = null);
public sealed record PreviewEntry(string Date, string Kind, IReadOnlyList<JournalLinePreview> Lines, bool? Late = null);
public sealed record PreviewJournal(IReadOnlyList<PreviewEntry> Entries);
public sealed record PostingPreviewResult(IReadOnlyList<PreviewWinner> Winners, PreviewJournal Journal, IReadOnlyList<string> Missing);

/// <summary>
/// SP4.1 L4 (route 12): "which rule posts what" through the REAL kernel. The winners are the ones the kernel's resolver held in the same call (<see cref="PostingPreview.Winners"/>): nothing here
/// resolves or re-reads a rule (L4 explains, it never re-resolves). Read-only: a transaction that is never committed, no audit row, no write.
/// </summary>
public sealed class PostingPreviewService(TeasDbContext db, TenantScope scope, ILedgerKernel kernel, IEnumerable<IPostingPreviewBuilder> builders)
{
    public async Task<PostingPreviewResult> PreviewAsync(PostingPreviewRequest request, CancellationToken ct)
    {
        var company = scope.Current.CompanyId ?? throw new InvalidOperationException("the preview needs a company scope");
        var builder = Enum.TryParse<DocType>(request.DocType, out var type) && Enum.GetNames<DocType>().Contains(request.DocType) ? builders.FirstOrDefault(b => b.DocType == type) : null;
        if (builder is null) throw new TeasException("posting.preview_type", "เลือกประเภทเอกสารที่ลงบัญชี");
        await using var tx = await db.Database.BeginTransactionAsync(ct);   // never committed
        var sample = await builder.BuildAsync(request, company, ct);
        if (sample.Intent is null) return new([], new([]), sample.Missing);
        PostingPreview preview;
        try { preview = await kernel.PreviewAsync(sample.Intent, ct); }
        catch (TeasException e) when (e.Code.StartsWith("posting.", StringComparison.Ordinal) || e.Code.StartsWith("period.", StringComparison.Ordinal)) { return new([], new([]), [.. sample.Missing, e.Detail ?? e.Code]); }   // a sample that does not resolve says why instead of failing the call
        var winners = new List<PreviewWinner>();
        foreach (var l in preview.Entry.Lines)
        {
            var hit = preview.Winners.FirstOrDefault(w => w.Rule == l.Rule && w.AccountCode == l.AccountCode);   // the resolution that produced this very line
            if (hit is not null && winners.All(w => w.Role != hit.Role.ToString()))
                winners.Add(new(hit.Role.ToString(), l.AccountCode, l.AccountName, l.Rule, hit.Level.Db(), hit.Key));
        }
        var e0 = preview.Entry;
        return new(winners, new([new(e0.Date.ToString(), e0.Kind.ToString().ToLowerInvariant(), e0.Lines, e0.Late ? true : null)]), sample.Missing);
    }
}
