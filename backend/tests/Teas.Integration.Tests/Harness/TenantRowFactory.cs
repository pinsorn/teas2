using Npgsql;

namespace Teas.Integration.Tests.Harness;

/// <summary>
/// One inserter per tenant table: a valid row (foreign keys included) for the given company. The generated S9 test fails for
/// a tenant table without an entry here, so every task that adds a tenant table adds its method (SP3 P2).
/// The company row for <c>companyId</c> must already exist for every table except <c>companies</c>.
/// </summary>
public static class TenantRowFactory
{
    public static readonly IReadOnlyDictionary<string, Func<NpgsqlConnection, NpgsqlTransaction, Guid, Task>> Inserts =
        new Dictionary<string, Func<NpgsqlConnection, NpgsqlTransaction, Guid, Task>>
        {
            ["companies"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.companies (id, name) VALUES (@c, 'Company ' || @c::text)"),
            ["company_members"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.company_members (company_id, email, name, role_id) VALUES (@c, 'm-' || @c::text || '@example.test', 'Member', 'admin')"),
            ["audit_log"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.audit_log (company_id, actor_kind, actor_id, actor_name, command, target, result, client) VALUES (@c, 'user', 'u', 'U', 'test.cmd', 't', 'ok', 'web')"),
            ["idempotency_records"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.idempotency_records (company_id, actor_id, key, route, request_hash, status_code) VALUES (@c, gen_random_uuid(), gen_random_uuid(), 'POST /t', 'h', 201)"),
            ["custom_roles"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.custom_roles (company_id, name, permissions) VALUES (@c, 'Role ' || @c::text, ARRAY['party.read'])"),
            ["files"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.files (company_id, sha256, mime, size_bytes, name) VALUES (@c, 'ab', 'image/png', 1, 'f.png')"),
            ["jobs"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.jobs (company_id, kind) VALUES (@c, 'test.job')"),
            ["api_keys"] = (c, t, company) => Exec(c, t, company, """
                WITH u AS (INSERT INTO teas.users (email, display_name) VALUES (gen_random_uuid()::text || '@example.test', 'Owner') RETURNING id)
                INSERT INTO teas.api_keys (company_id, name, kind, prefix, secret_hash, owner_user_id, scopes)
                SELECT @c, 'Key', 'rest', 'teas_rest_abcd', sha256(convert_to(gen_random_uuid()::text, 'UTF8')), u.id, ARRAY['party.read'] FROM u
                """),
            // SP4.1 ledger tables. The rows a later table points at carry the company id as their key, so no lookup is needed (a lookup would insert
            // nothing, silently, under another company's scope, where S9 expects the 42501). An entry is only valid with its lines (the balance guard checks at
            // COMMIT), so journal_entries writes entry + 2 lines and journal_lines writes a fresh entry + 2 lines: S9 counts those with >= 1, not exactly 1.
            ["accounts"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.accounts (company_id, id, code, name_th, postable, class, sub_class) VALUES (@c, @c, '1110', 'เงินสด', true, 'current-asset', 'cash')"),
            ["posting_rules"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.posting_rules (company_id, level, role, account_id) VALUES (@c, 'default', 'Cash', @c)"),
            ["expense_categories"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.expense_categories (company_id, code, name_th, recoverable_vat) VALUES (@c, 'rent', 'ค่าเช่า', true)"),
            ["dimension_types"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.dimension_types (company_id, key, name_th) VALUES (@c, 'department', 'แผนก')"),
            ["dimension_values"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.dimension_values (company_id, type_key, code, name_th) VALUES (@c, 'department', 'D-01', 'ออกแบบ')"),
            ["parties"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.parties (company_id, kind, code, name, vat_status, entity_kind) VALUES (@c, 'customer', 'C-001', 'ลูกค้า', 'unknown', 'individual')"),
            ["journal_entries"] = (c, t, company) => Exec(c, t, company, """
                INSERT INTO teas.journal_entries (company_id, id, source_kind, source_id, seq, kind, date, placement, line_count) VALUES (@c, @c, 'test', gen_random_uuid(), 1, 'original', DATE '2026-01-15', 'strict', 2);
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                  VALUES (@c, @c, 1, @c, '1110', 'เงินสด', 100, 0, 'test'), (@c, @c, 2, @c, '1110', 'เงินสด', 0, 100, 'test')
                """),
            ["journal_lines"] = (c, t, company) => Exec(c, t, company, """
                WITH e AS (INSERT INTO teas.journal_entries (company_id, source_kind, source_id, seq, kind, date, placement, line_count)
                           VALUES (@c, 'test', gen_random_uuid(), 1, 'original', DATE '2026-01-15', 'strict', 2) RETURNING id)
                INSERT INTO teas.journal_lines (company_id, entry_id, line_no, account_id, account_code, account_name, debit, credit, rule)
                SELECT @c, e.id, v.n, @c, '1110', 'เงินสด', v.dr, v.cr, 'test' FROM e, (VALUES (1, 100, 0), (2, 0, 100)) AS v(n, dr, cr)
                """),
            ["periods"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.periods (company_id, month, status) VALUES (@c, '2026-01', 'open') ON CONFLICT DO NOTHING"),   // period_reopens sorts first and makes it too
            ["period_reopens"] = (c, t, company) => Exec(c, t, company, """
                WITH p AS (INSERT INTO teas.periods (company_id, month, status) VALUES (@c, '2026-01', 'open') ON CONFLICT DO NOTHING)
                INSERT INTO teas.period_reopens (company_id, month, reason, by) VALUES (@c, '2026-01', 'test', '{}')
                """),
            ["year_closes"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.year_closes (company_id, year, date, net, entry_id, closed_by) VALUES (@c, 2026, DATE '2026-12-31', 0, @c, '{}')"),
            // SP4.2 D1. Rows a later table points at carry the company id as their key (as above). S9 walks the tables by name, and doc_links sorts BEFORE documents
            // and doc_attachments BEFORE files, so those two make the parent row themselves (ON CONFLICT DO NOTHING: whichever comes first wins).
            ["items"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.items (company_id, code, kind, name, unit, usage_sales, usage_purchase) VALUES (@c, 'I-001', 'good', 'สินค้า', 'ชิ้น', true, false)"),
            ["bank_accounts"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.bank_accounts (company_id, kind, name_th, account_id) VALUES (@c, 'bank', 'ธนาคาร', @c)"),   // accounts sorts first: its row has id = company id
            ["numbering_configs"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.numbering_configs (company_id, doc_type, prefix, scope, format) VALUES (@c, 'JV', 'JV', 'monthly', '{prefix}-{yyyy}{mm}-{seq:4}')"),
            ["series_counters"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.series_counters (company_id, doc_type, branch_code, period, counter, template) VALUES (@c, 'JV', '00000', '2026-01', 1, '{prefix}-{yyyy}{mm}-{seq:4}')"),
            ["approval_rules"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.approval_rules (company_id, doc_type, enabled, self_approval) VALUES (@c, 'JV', false, true)"),
            ["settlement_tolerance"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.settlement_tolerance (company_id, rounding, small_write_off) VALUES (@c, 1.00, 100.00)"),
            ["print_templates"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.print_templates (company_id, doc_type, show_logo, show_stamp, show_signature) VALUES (@c, 'JV', true, true, true)"),
            ["documents"] = (c, t, company) => Exec(c, t, company, DocumentSql),
            ["doc_links"] = (c, t, company) => Exec(c, t, company,
                $"WITH d AS ({DocumentSql}) INSERT INTO teas.doc_links (company_id, from_id, to_id, kind) VALUES (@c, gen_random_uuid(), @c, 'converted')"),
            ["doc_revisions"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.doc_revisions (company_id, doc_id, revision, actor, snapshot) VALUES (@c, @c, 0, '{}', '{}')"),
            ["doc_activity"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.doc_activity (company_id, doc_id, actor, action) VALUES (@c, @c, '{}', 'test')"),
            ["doc_prints"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.doc_prints (company_id, doc_id, by, copy) VALUES (@c, @c, '{}', false)"),
            ["doc_attachments"] = (c, t, company) => Exec(c, t, company, """
                WITH f AS (INSERT INTO teas.files (company_id, id, sha256, mime, size_bytes, name) VALUES (@c, @c, 'ab', 'image/png', 1, 'f.png') ON CONFLICT DO NOTHING)
                INSERT INTO teas.doc_attachments (company_id, doc_id, file_id, category, name, size_bytes, mime, by) VALUES (@c, @c, @c, 'receipt', 'f.png', 1, 'image/png', '{}')
                """),
            ["correction_plans"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.correction_plans (company_id, doc_id, proposed, rights, plan, created_by) VALUES (@c, @c, '{}', ARRAY[]::text[], '{}', '{}')"),
            ["public_links"] = (c, t, company) => Exec(c, t, company,
                "INSERT INTO teas.public_links (company_id, doc_id, token_hash, created_by) VALUES (@c, @c, sha256(convert_to(gen_random_uuid()::text, 'UTF8')), '{}')"),
        };

    /// <summary>A draft N-class document with id = company id; a no-op when it exists.</summary>
    const string DocumentSql =
        "INSERT INTO teas.documents (company_id, id, type, status, correction_class, document_date, created_by, created_by_kind) VALUES (@c, @c, 'XN', 'draft', 'N', DATE '2026-01-15', '{}', 'user') ON CONFLICT DO NOTHING";

    /// <summary>The column the table's policy keys on.</summary>
    public static string KeyColumn(string table) => table == "companies" ? "id" : "company_id";

    static async Task Exec(NpgsqlConnection c, NpgsqlTransaction t, Guid company, string sql)
    {
        await using var cmd = new NpgsqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("c", company);
        await cmd.ExecuteNonQueryAsync();
    }
}
