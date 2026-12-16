using System.Security.Cryptography;
using System.Text.Json;
using Teas.App.Platform.Audit;
using Teas.App.Platform.Auth;
using Teas.App.Platform.Concurrency;
using Teas.App.Platform.Idempotency;
using Teas.App.Platform.Roles;
using Teas.Domain;

namespace Teas.App.Platform.Companies;

/// <summary>Route 36 body (frozen contract 5.1). A missing or null member is a 422 before any handler code runs.</summary>
public sealed record CreateCompanyBody(string LegalNameTh, string TaxId, string BranchCode, string Address, bool VatRegistered, int FiscalYearStartMonth, string Template);

public sealed record CreatedCompany(Guid CompanyId);

/// <summary>
/// SP4.1 4.10a, route 36. NOT <see cref="IdempotencyRunner"/> (L-F18): that claims first and needs a company, and a company that does not exist yet can hold no claim. The company id is
/// derived from the user and the key, and the <c>companies</c> primary key is the lock that orders duplicates. Runs under <c>Enter(newId, user)</c> whatever scope the session holds.
/// </summary>
public sealed class CompanyCreate(TeasDbContext db, TenantScope scope, IAudit audit, AuditContext ctx, CompanyFactory factory)
{
    const string Route = "POST /companies";

    /// <summary>Same user + same key = the same company, always.</summary>
    public static Guid CompanyIdFor(Guid userId, Guid key)
    {
        Span<byte> h = stackalloc byte[32];
        SHA256.HashData([.. "teas.company.create\0"u8, .. userId.ToByteArray(), .. key.ToByteArray()], h);
        return new Guid(h[..16]);
    }

    sealed record Stored(string Hash, int Status, string? Body);

    public async Task<StoredResponse> CreateAsync(Guid user, Guid key, CreateCompanyBody b, CancellationToken ct = default)
    {
        // 1. the body, before any database access
        var (name, tax, branch, address) = (CompanyService.Clean(b.LegalNameTh), (b.TaxId ?? "").Trim(), (b.BranchCode ?? "").Trim(), CompanyService.Clean(b.Address));
        var errors = new List<(string, string)>();
        if (name is null) errors.Add(("legalNameTh", "ต้องระบุชื่อนิติบุคคล"));
        if (!CompanyService.ValidTin(tax)) errors.Add(("taxId", "เลขประจำตัวผู้เสียภาษีไม่ถูกต้อง (ตรวจสอบหลักสุดท้าย)"));
        if (branch.Length != 5 || !branch.All(char.IsAsciiDigit)) errors.Add(("branchCode", "ต้องระบุสาขา 5 หลัก"));
        if (address is null) errors.Add(("address", "ต้องระบุที่อยู่ตามทะเบียน"));
        if (b.Template != "thai-sme") errors.Add(("template", "ต้องเลือกแม่แบบผังบัญชี"));
        if (errors.Count > 0) throw Invalid.Fields(errors);
        if (b.FiscalYearStartMonth != 1) throw new TeasException("company.fiscal_year_unsupported");   // ADR-0006: the calendar year only

        var id = CompanyIdFor(user, key);
        var hash = Teas.App.Platform.Idempotency.Idempotency.Hash(Route, JsonSerializer.SerializeToUtf8Bytes(b, JsonSerializerOptions.Web));
        ctx.IdempotencyKey = key;
        using var _ = scope.Enter(id, user);   // replaces the session's scope (none, or another company) for this command
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // 2. the lock: a concurrent duplicate blocks here until the first commits, then inserts 0 rows
        var inserted = await Q.ExecAsync(db, "INSERT INTO teas.companies (id, name, tax_id, branch_code, address, vat_registered) VALUES (@i, @n, @t, @b, @a, @v) ON CONFLICT (id) DO NOTHING", ct,
            TxSql.P("i", id), TxSql.P("n", name!), TxSql.P("t", tax), TxSql.P("b", branch), TxSql.P("a", address!), TxSql.P("v", b.VatRegistered));
        if (inserted == 0) return await ReplayAsync(id, user, key, hash, ct);   // no write at all

        // 3. claim (the foreign key is satisfied now), admin member + initializers, audit, response
        await Q.ExecAsync(db, "INSERT INTO teas.idempotency_records (company_id, actor_id, key, route, request_hash, status_code) VALUES (@c, @a, @k, @r, @h, 0)", ct,
            TxSql.P("c", id), TxSql.P("a", user), TxSql.P("k", key), TxSql.P("r", Route), TxSql.P("h", hash));
        await factory.InsertMembersAndInitializeAsync(id, user, ct);
        await audit.RecordAsync("company.create", id.ToString(), null, new { id, legalNameTh = name, taxId = tax, branchCode = branch, vatRegistered = b.VatRegistered, template = "thai-sme@1" }, ct);
        var stored = await Q.ScalarAsync<string>(db, "UPDATE teas.idempotency_records SET status_code = 201, response = @r::jsonb WHERE company_id = @c AND actor_id = @a AND key = @k RETURNING response::text", ct,
            TxSql.P("r", JsonSerializer.Serialize(new CreatedCompany(id), JsonSerializerOptions.Web)), TxSql.P("c", id), TxSql.P("a", user), TxSql.P("k", key));   // the first answer and a replay both come from the stored jsonb: byte-identical
        await tx.CommitAsync(ct);
        return new StoredResponse(201, stored!);
    }

    async Task<StoredResponse> ReplayAsync(Guid id, Guid user, Guid key, string hash, CancellationToken ct)
    {
        var row = await Q.OneAsync(db, "SELECT request_hash, status_code, response::text FROM teas.idempotency_records WHERE company_id = @c AND actor_id = @a AND key = @k",
            r => new Stored(r.GetString(0), r.GetInt32(1), r.IsDBNull(2) ? null : r.GetString(2)), ct, TxSql.P("c", id), TxSql.P("a", user), TxSql.P("k", key));
        if (row is null)   // the 7-day cleanup (SP3 4.3) deleted the row; past retention a different body is not detected (as on every route)
        {
            if (await Q.ScalarAsync<bool>(db, "SELECT EXISTS (SELECT 1 FROM teas.company_members WHERE company_id = @c AND user_id = @u)", ct, TxSql.P("c", id), TxSql.P("u", user)))
                return new StoredResponse(201, JsonSerializer.Serialize(new CreatedCompany(id), JsonSerializerOptions.Web));
            throw new InvalidOperationException("company id collision");   // 500; SHA-256 makes it impossible in practice
        }
        if (row.Hash != hash) throw new TeasException("idempotency.key_reused");
        if (row.Status == 0 || row.Body is null) throw new InvalidOperationException("idempotency row committed without a response");
        return new StoredResponse(row.Status, row.Body);
    }
}
