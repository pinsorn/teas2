namespace Teas.App.Ledger.Periods;

/// <summary>
/// SP4.1 4.7: one check of a month close. The owner module (SP4.2 drafts, SP4.5 bank, SP4.6 depreciation / schedules, SP4.8 filings, SP4.11 opening balances) registers it; the
/// ledger reaches into none of their tables. Runs on the command's transaction (after the period lock), so a count is read after the lock.
/// </summary>
public interface IChecklistProvider
{
    /// <summary>One of the six codes of the contract.</summary>
    string Code { get; }
    /// <summary><c>blocking</c> or <c>warning</c> (the provider's: only <c>depreciation_not_run</c> blocks).</summary>
    string Severity { get; }
    Task<int> CountAsync(Guid company, string month, CancellationToken ct);
    Task<string> HrefAsync(Guid company, string month, CancellationToken ct);
}

/// <summary>Contract <c>ChecklistItem</c>; <see cref="Code"/> / <see cref="Severity"/> are plain strings on the wire. <see cref="Note"/> marks a check that waits for a later group.</summary>
public sealed record ChecklistItem(string Code, string Severity, int Count, string LabelTh, string Href, string? Note = null);

/// <summary>The registry ALWAYS answers all six codes in the mock's order (engine/close.ts); a code with no provider answers count 0 and the mock's note.</summary>
public sealed class ChecklistRegistry(IEnumerable<IChecklistProvider> providers)
{
    public const string WaitingNote = "ยังไม่เปิดใช้ (SP4.x)";

    static readonly (string Code, string Severity, string Label, Func<string, string> Href)[] Six =
    [
        ("drafts_in_month", "warning", "เอกสารฉบับร่างที่ยังไม่ออกในงวดนี้", _ => "/"),
        ("unreconciled_bank_lines", "warning", "รายการเดินบัญชีธนาคารที่ยังไม่กระทบยอด", _ => "/finance/bank-accounts"),
        ("depreciation_not_run", "blocking", "ยังไม่ได้คิดค่าเสื่อมราคาของงวดนี้ (สินทรัพย์ที่ต้องคิด)", _ => "/accounting/depreciation-runs/new"),
        ("schedules_not_run", "warning", "รายการตัดจ่ายตามตารางที่ยังไม่ได้รัน", _ => "/accounting/schedules"),
        ("filings_not_finalized", "warning", "แบบยื่นภาษีของงวดนี้ที่ยังไม่ยืนยัน", m => $"/tax/vat?period={m}"),
        ("ob_difference_open", "warning", "ยอดยกมามีผลต่างค้างที่ 3900 (ส่วนเกินทุนยอดยกมา)", _ => "/accounting/opening-balances"),
    ];

    public async Task<IReadOnlyList<ChecklistItem>> ItemsAsync(Guid company, string month, CancellationToken ct)
    {
        var items = new List<ChecklistItem>();
        foreach (var (code, severity, label, href) in Six)
        {
            var p = providers.FirstOrDefault(x => x.Code == code);
            items.Add(p is null
                ? new ChecklistItem(code, severity, 0, label, href(month), WaitingNote)
                : new ChecklistItem(code, p.Severity, await p.CountAsync(company, month, ct), label, await p.HrefAsync(company, month, ct)));
        }
        return items;
    }
}
