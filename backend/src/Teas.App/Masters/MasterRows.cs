using Teas.Domain;

namespace Teas.App.Masters;

// SP4.2 D2 (review S1): the wire shapes of routes 1-9, for the OpenAPI document. The services build the same members as <see cref="Row"/>s (a member that is null is left out, as an
// optional member here); MastersEndpoints declares them with .Produces<T> and the integration tests read the real answers. frontend/src/contract/conformance/platform.ts asserts them against documents.ts.
// ponytail: documentation-only types; if a row ever drifts from its type the Masters tests fail (they read every member), not the compiler. Replace the Row builders by these records when a second reader needs them.

/// <summary>Contract <c>Page&lt;T&gt;</c>.</summary>
public sealed record Page<T>(IReadOnlyList<T> Items, int? Total = null, string? NextCursor = null);

public sealed record CustomerRow(string Id, int Version, bool Active, bool InUse, string EntityKind, string Code, string Name, string VatStatus, int PaymentTermDays,
    string? NameEn = null, string? TaxId = null, string? BranchCode = null, string? Address = null, string? Phone = null, string? Email = null,
    string? PartyGroup = null, string? DefaultWhtTypeCode = null, string? Notes = null);

public sealed record VendorRow(string Id, int Version, bool Active, bool InUse, string EntityKind, string Code, string Name, string VatStatus, int PaymentTermDays, bool VatDRegistered, string[] UsualItemIds,
    string? NameEn = null, string? TaxId = null, string? BranchCode = null, string? Address = null, string? Phone = null, string? Email = null,
    string? PartyGroup = null, string? DefaultWhtTypeCode = null, string? Notes = null, string? BankName = null, string? BankAccountNo = null, string? BankAccountName = null);

public sealed record ItemRow(string Id, int Version, bool Active, bool InUse, string Kind, string Code, string Name, string Unit, Money UnitPrice, string TaxCode, string Usage, bool UsageSales, bool UsagePurchase,
    string? WhtTypeCode = null, string? ExpenseCategory = null);

public sealed record BankAccountRow(string Id, int Version, bool Active, bool InUse, string Code, string Name, string Kind, string AccountName, string AccountCode, bool Default,
    string? BankName = null, string? AccountNo = null);

public sealed record PartyContact(string? Phone = null, string? Email = null);
public sealed record PartyBankAccount(string? BankName = null, string? AccountNo = null, string? AccountName = null);

public sealed record PartySummary(string Id, string Kind, string Code, string Name, string VatStatus, int PaymentTermDays, string EntityKind,
    string? TaxId = null, string? BranchCode = null, string? Address = null, string? DefaultWhtTypeCode = null, string[]? UsualItemIds = null, string? NameEn = null, string? Notes = null,
    string? PartyGroup = null, PartyContact? Contact = null, PartyBankAccount? BankAccount = null, bool? VatDRegistered = null);

public sealed record ItemUsage(bool Sales, bool Purchase);

public sealed record ItemSummary(string Id, string Code, string Name, string Kind, string Unit, Money UnitPrice, string TaxCode, ItemUsage Usage, string? WhtTypeCode = null, string? ExpenseCategory = null, bool? Active = null);

public sealed record SearchHit(string Kind, string Id, string Label, string? Href = null);

/// <summary>Contract <c>{items: SearchHit[]}</c>.</summary>
public sealed record SearchResult(IReadOnlyList<SearchHit> Items);

public sealed record BankGlAccount(string Code, string NameTh, string SubClass, bool Taken);
