using System.Text.Json.Serialization;

namespace Teas.Domain.Ledger;

// SP4.1 4.2: the posting kernel's vocabulary. Enums travel as their names in JSON (the L2 test endpoint speaks them); the database spellings are in LedgerDb.

[JsonConverter(typeof(JsonStringEnumConverter))] public enum SourceKind { Document, Opening, YearClose, Settlement, BankJournal, Filing, PayrollPayment, Test }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum EntryKind { Original, Reversal, Correction }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum Placement { Strict, Late, AtDate, YearClose }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum ManualScope { None, Jv, Inline }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum ReversalWhen { Today, Original, AtOriginalExempt, YearEnd }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum PostingLevel { Item, Category, PartyGroup, DocType, Default }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum DocType { QT, SO, DO, BL, IV, TI, RC, CN, DN, PO, PB, PCN, PDN, PV, WT, EX, JV, FA, DP, PR, OB }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum WhtForm { PND1, PND2, PND3, PND53, PND54 }
[JsonConverter(typeof(JsonStringEnumConverter))] public enum DisposalOutcome { Gain, Loss }

/// <summary>The 34 roles of the mock's engine/posting.ts in the mock's order, then the five of R1 (spec 4.4a) = 39.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AccountingRole
{
    AR, AP, Revenue, SalesDiscount, SalesReturn, OutputVat, InputVat, InputVatUnclaimed, WhtReceivable, WhtPayable, WhtExpense, Pnd36VatPayable,
    Cash, CustomerDeposit, VendorPrepayment, Expense, FixedAsset, AccumulatedDepreciation, DepreciationExpense, DisposalGainLoss, SalaryExpense, SsoExpense,
    PitPayable, SsoPayable, SalaryPayable, EmployeePayable, PayrollDeductionPayable, BankFee, RoundingDifference, SmallWriteOff, RetainedEarnings,
    OpeningBalanceEquity, VatPayable, VatCarryForward, PrepaidCit, CitPayable, CitExpense, VatPaymentRounding, BonusExpense,
}

public sealed record PostingSource(SourceKind Kind, Guid Id);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RoleLine), "role")]
[JsonDerivedType(typeof(AccountLine), "account")]
public abstract record IntentLine;

public sealed record ResolveContext(DocType? DocType = null, string? ItemId = null, string? ExpenseCategory = null, string? AssetClass = null,
    string? PartyGroup = null, string? BankAccountId = null, WhtForm? WhtForm = null, DisposalOutcome? Outcome = null);

/// <summary>An amount is satang (never a rate or a base: the kernel computes no amount, L-F20). Both sides may be given; the merge nets them.</summary>
public sealed record RoleLine(AccountingRole Role, long DebitSatang, long CreditSatang, ResolveContext Ctx,
    Guid? PartyId = null, Guid? OpenItemId = null, IReadOnlyDictionary<string, string>? Dimensions = null, string? SourceLineId = null) : IntentLine;

public sealed record AccountLine(string AccountCode, long DebitSatang, long CreditSatang, string Rule,
    Guid? PartyId = null, Guid? OpenItemId = null, IReadOnlyDictionary<string, string>? Dimensions = null, string? SourceLineId = null, string? Description = null) : IntentLine;

public sealed record PostingIntent(PostingSource Source, EntryKind Kind, BusinessDate Date, Placement Placement,
    int? Revision, ManualScope Manual, IReadOnlyList<IntentLine> Lines, bool Verbatim = false);

/// <summary>The contract's JournalLinePreview (spec 5.1): what a reader shows of a stored line.</summary>
public sealed record JournalLinePreview(string AccountCode, string AccountName, Money Debit, Money Credit, string Rule,
    string? PartyName = null, Guid? PartyId = null, Guid? OpenItemId = null, IReadOnlyDictionary<string, string>? Dimensions = null);

/// <summary>The contract's JournalEntryPreview. <c>Date</c> is the date the entry was PLACED on (a late entry carries <c>Late</c>).</summary>
public sealed record JournalEntryPreview(BusinessDate Date, EntryKind Kind, DateTimeOffset? PostedAt, bool Late, int? Revision, IReadOnlyList<JournalLinePreview> Lines);

/// <summary>The rule that won for one resolved role line, as the resolver held it in the same call (L4 explains it and never resolves or re-reads rules). <c>Key</c> is null for a keyless default.</summary>
public sealed record RuleWinner(AccountingRole Role, PostingLevel Level, string? Key, string AccountCode, string AccountName, string Rule);

/// <summary>What <c>PreviewAsync</c> returns: the contract's preview, and BESIDE it (never inside) the winning rule per resolved role line.</summary>
public sealed record PostingPreview(JournalEntryPreview Entry, IReadOnlyList<RuleWinner> Winners);

public sealed record PostedEntry(Guid EntryId, JournalEntryPreview Entry, IReadOnlyDictionary<string, string> AccountBySourceLine);

/// <summary>The database spellings (spec 4.9): source_kind snake_case, kind lowercase, placement strict | late | at_date | year_close, level as the posting_rules CHECK.</summary>
public static class LedgerDb
{
    static string Snake(string name) => string.Concat(name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));

    public static string Db(this SourceKind k) => Snake(k.ToString());
    public static string Db(this EntryKind k) => k.ToString().ToLowerInvariant();
    public static string Db(this Placement p) => Snake(p.ToString());
    public static string Db(this PostingLevel l) => char.ToLowerInvariant(l.ToString()[0]) + l.ToString()[1..];   // item, category, partyGroup, docType, default
    public static EntryKind EntryKindOf(string db) => Enum.Parse<EntryKind>(db, ignoreCase: true);
}
