using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Teas.App;

namespace Teas.Migrator.Migrations;

/// <summary>
/// SP4.2 D1 (spec 4.14): the masters and documents tables, all tenant data behind RLS (no global table, <c>rls-allowlist.txt</c> is unchanged), plus the
/// <c>parties</c> columns. Triggers: <c>documents</c> number set once / identity frozen / the lifecycle graph (<c>teas.doc_status_guard</c>) / the T-class
/// freeze (I5 at the database); <c>doc_links</c> only active to inactive; <c>doc_attachments</c> only the removal pair, DELETE only for a draft's row (D-F19);
/// <c>doc_revisions</c>, <c>doc_activity</c>, <c>doc_prints</c> append-only. Foreign keys only where the spec names one (the company, <c>doc_links.to_id</c>,
/// <c>bank_accounts.account_id</c>, <c>doc_attachments.file_id</c>): <c>doc_activity.doc_id</c> has none by design and the other <c>doc_id</c> columns follow it.
/// </summary>
[DbContext(typeof(TeasDbContext))]
[Migration("0201_documents")]
public sealed class DocumentsSchema : Migration
{
    protected override void Up(MigrationBuilder mb)
    {
        // SP4.2 D2 review: list order is the mock's localeCompare(code, 'en', {numeric: true}): ICU, numeric collation (digits by value, letters case-insensitive)
        mb.Sql("CREATE COLLATION teas.code_natural (provider = icu, locale = 'en-u-kn-true');");
        // parties: the SP4.1 core plus the master record's own columns. vat_status and branch_code have NO default (S-02-2): a party is saved with a picked status and a typed branch.
        mb.Sql("""
            ALTER TABLE teas.parties
              ADD COLUMN entity_kind text NULL CHECK (entity_kind IN ('individual', 'juristic', 'foreign')),
              ADD COLUMN name_en text NULL,
              ADD COLUMN tax_id text NULL,
              ADD COLUMN branch_code text NULL,
              ADD COLUMN vat_status text NOT NULL DEFAULT 'unknown' CHECK (vat_status IN ('yes', 'no', 'unknown')),   -- one-off default for rows that already exist, dropped below
              ADD COLUMN address text NULL,
              ADD COLUMN phone text NULL,
              ADD COLUMN email text NULL,
              ADD COLUMN payment_term_days integer NULL CHECK (payment_term_days >= 0),
              ADD COLUMN default_wht_type_code text NULL,
              ADD COLUMN notes text NULL,
              ADD COLUMN vat_d_registered boolean NOT NULL DEFAULT false,
              ADD COLUMN bank_name text NULL,
              ADD COLUMN bank_account_no text NULL,
              ADD COLUMN bank_account_name text NULL,
              ADD COLUMN usual_item_ids uuid[] NOT NULL DEFAULT '{}';
            ALTER TABLE teas.parties ALTER COLUMN vat_status DROP DEFAULT;   -- every new insert names a status
            -- D2 follow-up: a customer or vendor always has an entity kind (an employee need not); NOT VALID leaves rows that already exist unchecked
            ALTER TABLE teas.parties ADD CONSTRAINT parties_entity_kind_required CHECK (kind NOT IN ('customer', 'vendor') OR entity_kind IS NOT NULL) NOT VALID;

            CREATE TABLE teas.items (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              code text NOT NULL,
              kind text NOT NULL CHECK (kind IN ('good', 'service')),
              name text NOT NULL,
              unit text NOT NULL,
              unit_price numeric(18,2) NULL,
              tax_code text NULL,
              wht_type_code text NULL,
              usage_sales boolean NOT NULL,
              usage_purchase boolean NOT NULL,
              expense_category text NULL,
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, id),
              UNIQUE (company_id, code));

            CREATE TABLE teas.bank_accounts (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              kind text NOT NULL CHECK (kind IN ('bank', 'cash')),
              bank_name text NULL,
              name_th text NOT NULL,
              account_no text NULL,
              account_id uuid NOT NULL,
              is_default boolean NOT NULL DEFAULT false,
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, id),
              UNIQUE (company_id, account_id),
              FOREIGN KEY (company_id, account_id) REFERENCES teas.accounts (company_id, id));

            CREATE TABLE teas.numbering_configs (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              doc_type text NOT NULL,
              prefix text NOT NULL,
              scope text NOT NULL CHECK (scope IN ('monthly', 'yearly')),
              branch text NULL,
              format text NOT NULL,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, doc_type));

            CREATE TABLE teas.series_counters (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              doc_type text NOT NULL,
              branch_code text NOT NULL,
              period text NOT NULL,
              counter integer NOT NULL CHECK (counter >= 0),
              template text NOT NULL,   -- frozen at the first number
              PRIMARY KEY (company_id, doc_type, branch_code, period));

            CREATE TABLE teas.approval_rules (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              doc_type text NOT NULL,
              enabled boolean NOT NULL,
              min_amount numeric(18,2) NULL CHECK (min_amount >= 0),
              self_approval boolean NOT NULL,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, doc_type));

            CREATE TABLE teas.settlement_tolerance (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              rounding numeric(18,2) NOT NULL CHECK (rounding >= 0),
              small_write_off numeric(18,2) NOT NULL CHECK (small_write_off >= 0),
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id));

            CREATE TABLE teas.print_templates (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              doc_type text NOT NULL,
              show_logo boolean NOT NULL,
              show_stamp boolean NOT NULL,
              show_signature boolean NOT NULL,
              signature_labels text[] NULL,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, doc_type));

            CREATE TABLE teas.documents (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              type text NOT NULL,
              number text NULL,
              status text NOT NULL CHECK (status IN ('draft', 'pending', 'approved', 'issued', 'partly_settled', 'settled', 'cancelled', 'replaced')),
              correction_class text NOT NULL CHECK (correction_class IN ('N', 'L', 'T')),
              revision integer NOT NULL DEFAULT 0,
              version integer NOT NULL DEFAULT 1,
              -- query columns, written by the engine from the bodies
              document_date date NOT NULL,
              due_date date NULL,
              party_id uuid NULL,
              total numeric(18,2) NOT NULL DEFAULT 0,
              outstanding numeric(18,2) NULL,
              created_by_kind text NOT NULL,
              -- bodies
              header jsonb NOT NULL DEFAULT '{}',
              lines jsonb NOT NULL DEFAULT '[]',
              totals jsonb NOT NULL DEFAULT '{}',   -- byTaxCode / lineAmounts live inside it, so the T-class guard covers them
              party jsonb NULL,
              seller_snapshot jsonb NULL,
              issue_look jsonb NULL,
              policy jsonb NULL,
              approval jsonb NULL,
              money_by jsonb NULL,
              created_by jsonb NOT NULL,
              issued_at timestamptz NULL,
              issued_by jsonb NULL,
              confirmations jsonb NULL,
              cancel jsonb NULL,
              replaced_by_id uuid NULL,
              replaces_id uuid NULL,
              marks jsonb NOT NULL DEFAULT '{}',
              stored_locks jsonb NOT NULL DEFAULT '[]',
              ext jsonb NOT NULL DEFAULT '{}',
              PRIMARY KEY (company_id, id));
            -- an opening-balance item carries its OLD document's number, which may repeat (SP4.11); the numbering invariant skips them too
            CREATE UNIQUE INDEX documents_number ON teas.documents (company_id, type, number) WHERE number IS NOT NULL AND header->>'obBatchId' IS NULL;
            CREATE INDEX documents_type_date ON teas.documents (company_id, type, document_date DESC);
            CREATE INDEX documents_party ON teas.documents (company_id, party_id);

            CREATE TABLE teas.doc_links (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              from_id uuid NOT NULL,   -- a document, or a settlement record / payroll payment: no FK
              to_id uuid NOT NULL,
              kind text NOT NULL,
              amount numeric(18,2) NULL,
              qty numeric NULL,
              wht numeric(18,2) NULL,
              active boolean NOT NULL DEFAULT true,
              created_at timestamptz NOT NULL DEFAULT now(),
              deactivated_at timestamptz NULL,
              PRIMARY KEY (company_id, id),
              FOREIGN KEY (company_id, to_id) REFERENCES teas.documents (company_id, id));
            CREATE INDEX doc_links_to_active ON teas.doc_links (company_id, to_id) WHERE active;
            CREATE INDEX doc_links_from ON teas.doc_links (company_id, from_id);

            CREATE TABLE teas.doc_revisions (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              doc_id uuid NOT NULL,
              revision integer NOT NULL,
              at timestamptz NOT NULL DEFAULT now(),
              actor jsonb NOT NULL,
              reason text NULL,
              snapshot jsonb NOT NULL,
              diff jsonb NOT NULL DEFAULT '[]',
              PRIMARY KEY (company_id, doc_id, revision));

            CREATE TABLE teas.doc_activity (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              doc_id uuid NOT NULL,   -- no FK: the trail outlives a deleted draft
              at timestamptz NOT NULL DEFAULT now(),
              actor jsonb NOT NULL,
              action text NOT NULL,
              detail text NULL,
              report_id text NULL,
              PRIMARY KEY (company_id, id));

            CREATE TABLE teas.doc_prints (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              doc_id uuid NOT NULL,
              at timestamptz NOT NULL DEFAULT now(),
              by jsonb NOT NULL,
              copy boolean NOT NULL,
              employee text NULL,
              paper jsonb NULL,
              PRIMARY KEY (company_id, id));

            CREATE TABLE teas.doc_attachments (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              doc_id uuid NOT NULL,
              file_id uuid NOT NULL,
              category text NOT NULL,
              name text NOT NULL,
              size_bytes bigint NOT NULL CHECK (size_bytes >= 0),
              mime text NOT NULL,
              at timestamptz NOT NULL DEFAULT now(),
              by jsonb NOT NULL,
              removed_at timestamptz NULL,
              removed_by jsonb NULL,
              PRIMARY KEY (company_id, id),
              FOREIGN KEY (company_id, file_id) REFERENCES teas.files (company_id, id));
            CREATE INDEX doc_attachments_doc ON teas.doc_attachments (company_id, doc_id);

            CREATE TABLE teas.correction_plans (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              plan_id uuid NOT NULL DEFAULT gen_random_uuid(),
              doc_id uuid NOT NULL,
              proposed jsonb NOT NULL,
              rights text[] NOT NULL,
              plan jsonb NOT NULL,
              created_by jsonb NOT NULL,
              created_at timestamptz NOT NULL DEFAULT now(),   -- the row is deleted on a successful execute
              PRIMARY KEY (company_id, plan_id));

            CREATE TABLE teas.public_links (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              doc_id uuid NOT NULL,
              token_hash bytea NOT NULL UNIQUE,
              created_at timestamptz NOT NULL DEFAULT now(),
              created_by jsonb NOT NULL,
              revoked_at timestamptz NULL,
              PRIMARY KEY (company_id, id));
            """);

        foreach (var t in Tenant) mb.Sql(RlsSql.TenantTable(t));
        foreach (var t in new[] { "items", "bank_accounts", "numbering_configs", "series_counters", "approval_rules", "settlement_tolerance", "print_templates", "public_links" })
            mb.Sql(RlsSql.GrantApp(t, "SELECT, INSERT, UPDATE"));   // a master is deactivated, a public link revoked: none is removed
        foreach (var t in new[] { "documents", "doc_links", "doc_attachments", "correction_plans" })
            mb.Sql(RlsSql.GrantApp(t, "SELECT, INSERT, UPDATE, DELETE"));   // a draft is deleted with its links and attachments (guards below); a plan is deleted when executed
        foreach (var t in new[] { "doc_revisions", "doc_activity", "doc_prints" })
        {
            mb.Sql(RlsSql.GrantApp(t, "SELECT, INSERT"));
            mb.Sql(RlsSql.AppendOnly(t));   // UPDATE / DELETE / TRUNCATE raise for everyone, the owner included
        }

        mb.Sql("""
            -- ---- documents
            -- The only per-type knowledge in the database: the keys of a live T-class row's header (and ext) that may still change. Empty for every type in SP4.2
            -- except the test type XT; a later type adds its line here (ADR per type).
            CREATE FUNCTION teas.doc_t_allow(p_type text, p_part text) RETURNS text[] LANGUAGE sql IMMUTABLE AS $$
              SELECT CASE WHEN p_type = 'XT' AND p_part = 'header' THEN ARRAY['notes', 'reference', 'dueDate'] ELSE ARRAY[]::text[] END
            $$;

            -- number: set once (NULL -> value), never changed; id, type, company, class never change
            CREATE FUNCTION teas.doc_identity_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF OLD.number IS NOT NULL AND NEW.number IS DISTINCT FROM OLD.number THEN
                RAISE EXCEPTION 'documents: the number is set once and never changed (UPDATE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              IF NEW.id IS DISTINCT FROM OLD.id OR NEW.type IS DISTINCT FROM OLD.type OR NEW.company_id IS DISTINCT FROM OLD.company_id OR NEW.correction_class IS DISTINCT FROM OLD.correction_class THEN
                RAISE EXCEPTION 'documents: id, type, company and correction class never change (UPDATE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER documents_identity BEFORE UPDATE ON teas.documents
              FOR EACH ROW EXECUTE FUNCTION teas.doc_identity_guard();

            -- a document is deleted only while it is a draft (ruling 2026-12-17); a later task that needs more adds its own narrow exit
            CREATE FUNCTION teas.doc_delete_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF OLD.status <> 'draft' OR OLD.number IS NOT NULL THEN
                RAISE EXCEPTION 'documents: only an unnumbered draft is deleted (DELETE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN OLD;
            END $$;
            CREATE TRIGGER documents_draft_delete_only BEFORE DELETE ON teas.documents
              FOR EACH ROW EXECUTE FUNCTION teas.doc_delete_guard();

            -- the lifecycle graph (UPDATE only; an engine-made row may be INSERTed issued)
            CREATE FUNCTION teas.doc_status_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF NEW.status IS DISTINCT FROM OLD.status AND NOT (NEW.status = ANY (CASE OLD.status
                   WHEN 'draft' THEN ARRAY['pending', 'approved', 'issued']
                   WHEN 'pending' THEN ARRAY['draft', 'approved', 'issued']
                   WHEN 'approved' THEN ARRAY['draft', 'issued']
                   WHEN 'issued' THEN ARRAY['partly_settled', 'settled', 'cancelled', 'replaced']
                   WHEN 'partly_settled' THEN ARRAY['issued', 'settled', 'cancelled', 'replaced']
                   WHEN 'settled' THEN ARRAY['issued', 'partly_settled', 'cancelled', 'replaced']
                   WHEN 'cancelled' THEN ARRAY['replaced']
                   ELSE ARRAY[]::text[] END)) THEN
                RAISE EXCEPTION 'documents: status % -> % is not a lifecycle transition (UPDATE refused)', OLD.status, NEW.status USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER documents_status BEFORE UPDATE ON teas.documents
              FOR EACH ROW EXECUTE FUNCTION teas.doc_status_guard();

            -- I5 at the database: a T-class row whose OLD status is issued / partly_settled / settled / cancelled / replaced (it keeps its fiscal figures) changes only in the listed columns. Every other column,
            -- number / document_date / party_id / lines / totals (byTaxCode and lineAmounts inside it) / party / seller_snapshot / issue_look / confirmations included,
            -- is compared as a whole, so a column a later task adds is frozen until that task lists it here.
            CREATE FUNCTION teas.doc_tclass_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            DECLARE open_cols text[] := ARRAY['status', 'version', 'revision', 'outstanding', 'stored_locks', 'marks', 'cancel', 'replaced_by_id', 'replaces_id',
                                              'approval', 'policy', 'money_by', 'header', 'ext', 'due_date'];
                    h text[] := teas.doc_t_allow(OLD.type, 'header');
                    x text[] := teas.doc_t_allow(OLD.type, 'ext');
            BEGIN
              IF OLD.correction_class = 'T' AND OLD.status IN ('issued', 'partly_settled', 'settled', 'cancelled', 'replaced') AND (
                   to_jsonb(NEW) - open_cols IS DISTINCT FROM to_jsonb(OLD) - open_cols
                   OR NEW.header - h IS DISTINCT FROM OLD.header - h
                   OR NEW.ext - x IS DISTINCT FROM OLD.ext - x
                   -- due_date is a copy of header.dueDate: it moves only with it, and only for a type that lists dueDate
                   OR (NEW.due_date IS DISTINCT FROM OLD.due_date
                       AND NOT ('dueDate' = ANY (h) AND NEW.due_date IS NOT DISTINCT FROM (NEW.header->>'dueDate')::date))
                   -- and the reverse: a changed header.dueDate drags the column with it
                   OR (NEW.header->>'dueDate' IS DISTINCT FROM OLD.header->>'dueDate' AND NEW.due_date IS DISTINCT FROM (NEW.header->>'dueDate')::date)) THEN
                RAISE EXCEPTION 'documents: a live T-class document is frozen except status, version, revision, outstanding, locks, marks, cancel, links, approval, policy, money_by and its listed header / ext keys (UPDATE refused)'
                  USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER documents_tclass BEFORE UPDATE ON teas.documents
              FOR EACH ROW EXECUTE FUNCTION teas.doc_tclass_guard();

            -- ---- doc_links: the only update is active true -> false, with the time
            CREATE FUNCTION teas.doc_links_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF NOT (OLD.active AND NOT NEW.active AND OLD.deactivated_at IS NULL AND NEW.deactivated_at IS NOT NULL
                      AND to_jsonb(NEW) - 'active' - 'deactivated_at' = to_jsonb(OLD) - 'active' - 'deactivated_at') THEN
                RAISE EXCEPTION 'doc_links: a link may only go from active to inactive, with deactivated_at (UPDATE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER doc_links_deactivate_only BEFORE UPDATE ON teas.doc_links
              FOR EACH ROW EXECUTE FUNCTION teas.doc_links_guard();

            -- a link is deleted only with its DRAFT from-document (D-F10, CD-6: deleting a draft takes its links) and only as a converted_from link, the one link a draft owns;
            -- a settles link (its from may be a settlement record) or any later document's link stays
            CREATE FUNCTION teas.doc_links_delete_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF OLD.kind <> 'converted_from' OR NOT EXISTS (SELECT 1 FROM teas.documents d WHERE d.company_id = OLD.company_id AND d.id = OLD.from_id AND d.status = 'draft' FOR SHARE) THEN
                RAISE EXCEPTION 'doc_links: only a draft document'' own converted_from link is deleted (DELETE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN OLD;
            END $$;
            CREATE TRIGGER doc_links_draft_delete_only BEFORE DELETE ON teas.doc_links
              FOR EACH ROW EXECUTE FUNCTION teas.doc_links_delete_guard();

            -- ---- doc_attachments (D-F19): UPDATE only removed_at / removed_by NULL -> value (both, once); DELETE only while the document row is a draft (a row whose document is gone fails closed)
            CREATE FUNCTION teas.doc_attachments_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF TG_OP = 'DELETE' THEN
                IF NOT EXISTS (SELECT 1 FROM teas.documents d WHERE d.company_id = OLD.company_id AND d.id = OLD.doc_id AND d.status = 'draft' FOR SHARE) THEN
                  RAISE EXCEPTION 'doc_attachments: a row is deleted only while its document is a draft; later it is unlinked (DELETE refused)' USING ERRCODE = 'restrict_violation';
                END IF;
                RETURN OLD;
              END IF;
              IF OLD.removed_at IS NOT NULL OR OLD.removed_by IS NOT NULL OR NEW.removed_at IS NULL OR NEW.removed_by IS NULL
                 OR to_jsonb(NEW) - 'removed_at' - 'removed_by' <> to_jsonb(OLD) - 'removed_at' - 'removed_by' THEN
                RAISE EXCEPTION 'doc_attachments: a row may only get removed_at and removed_by set, once (UPDATE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER doc_attachments_guard BEFORE UPDATE OR DELETE ON teas.doc_attachments
              FOR EACH ROW EXECUTE FUNCTION teas.doc_attachments_guard();

            -- TRUNCATE would skip every row trigger above
            CREATE TRIGGER documents_no_truncate BEFORE TRUNCATE ON teas.documents FOR EACH STATEMENT EXECUTE FUNCTION teas.forbid_modify();
            CREATE TRIGGER doc_links_no_truncate BEFORE TRUNCATE ON teas.doc_links FOR EACH STATEMENT EXECUTE FUNCTION teas.forbid_modify();
            CREATE TRIGGER doc_attachments_no_truncate BEFORE TRUNCATE ON teas.doc_attachments FOR EACH STATEMENT EXECUTE FUNCTION teas.forbid_modify();
            """);
    }

    static readonly string[] Tenant =
    [
        "items", "bank_accounts", "numbering_configs", "series_counters", "approval_rules", "settlement_tolerance", "print_templates", "documents",
        "doc_links", "doc_revisions", "doc_activity", "doc_prints", "doc_attachments", "correction_plans", "public_links",
    ];

    protected override void Down(MigrationBuilder mb) =>
        throw new NotSupportedException("0201_documents is forward-only (SP3 4.2).");
}
