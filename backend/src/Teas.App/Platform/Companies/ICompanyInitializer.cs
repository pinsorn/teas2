namespace Teas.App.Platform.Companies;

/// <summary>
/// SP4.1 4.8 / L-F18: writes a new company's starting rows. Run by <see cref="CompanyFactory"/> in <see cref="Order"/>, inside the
/// creating transaction and its <c>TenantScope.Enter(newCompanyId, user)</c> scope, after the company and its first member exist.
/// An initializer that throws takes the whole creation back (no <c>companies</c> row). Ledger = 100, SP4.2 documents = 200.
/// </summary>
public interface ICompanyInitializer
{
    int Order { get; }
    Task InitAsync(Guid companyId, CancellationToken ct);
}
