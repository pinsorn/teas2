using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Teas.App;

namespace Teas.Migrator.Migrations;

/// <summary>
/// SP4.1 L1 (spec 4.9): the ledger tables. <c>ledger_templates</c> is a global catalog (the migrator's sync fills it, teas_app reads);
/// every other table is tenant data behind RLS. <c>journal_entries</c>, <c>journal_lines</c> and <c>period_reopens</c> are append-only;
/// <c>year_closes</c> may only get its reopen columns set once. A deferred constraint trigger refuses an entry whose lines do not balance at COMMIT.
/// </summary>
[DbContext(typeof(TeasDbContext))]
[Migration("0101_ledger_core")]
public sealed class LedgerCore : Migration
{
    protected override void Up(MigrationBuilder mb)
    {
        mb.Sql("""
            CREATE TABLE teas.ledger_templates (
              code text NOT NULL,
              version integer NOT NULL,
              body jsonb NOT NULL,
              sha256 bytea NOT NULL CHECK (length(sha256) = 32),
              PRIMARY KEY (code, version));

            CREATE TABLE teas.accounts (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              code text NOT NULL CHECK (code ~ '^[0-9]{4,6}$'),
              name_th text NOT NULL,
              name_en text NULL,
              parent_id uuid NULL,
              postable boolean NOT NULL,
              class text NOT NULL,
              sub_class text NOT NULL,
              control_role text NULL,
              dbd_line text NULL,
              pnd50_box text NULL,
              dimension_rules jsonb NOT NULL DEFAULT '{}',
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, id),
              UNIQUE (company_id, code),
              FOREIGN KEY (company_id, parent_id) REFERENCES teas.accounts (company_id, id));

            CREATE TABLE teas.posting_rules (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              level text NOT NULL CHECK (level IN ('item', 'category', 'partyGroup', 'docType', 'default')),
              key text NULL,
              role text NOT NULL,
              account_id uuid NOT NULL,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, id),
              UNIQUE NULLS NOT DISTINCT (company_id, level, key, role),
              FOREIGN KEY (company_id, account_id) REFERENCES teas.accounts (company_id, id));

            CREATE TABLE teas.expense_categories (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              code text NOT NULL,
              name_th text NOT NULL,
              recoverable_vat boolean NOT NULL,
              capex boolean NOT NULL DEFAULT false,
              asset_class text NULL,
              default_wht_type text NULL,
              parent_code text NULL,
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, code),
              FOREIGN KEY (company_id, parent_code) REFERENCES teas.expense_categories (company_id, code));

            CREATE TABLE teas.dimension_types (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              key text NOT NULL,
              name_th text NOT NULL,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, key),
              UNIQUE (company_id, name_th));

            CREATE TABLE teas.dimension_values (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              type_key text NOT NULL,
              code text NOT NULL,
              name_th text NOT NULL,
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, type_key, code),
              FOREIGN KEY (company_id, type_key) REFERENCES teas.dimension_types (company_id, key));

            CREATE TABLE teas.parties (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              kind text NOT NULL CHECK (kind IN ('customer', 'vendor', 'employee')),
              code text NOT NULL,
              name text NOT NULL,
              party_group text NULL,
              active boolean NOT NULL DEFAULT true,
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, id),
              UNIQUE (company_id, kind, code));

            CREATE TABLE teas.journal_entries (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              source_kind text NOT NULL CHECK (source_kind IN ('document', 'opening', 'year_close', 'settlement', 'bank_journal', 'filing', 'payroll_payment', 'test')),
              source_id uuid NOT NULL,
              seq integer NOT NULL,
              kind text NOT NULL CHECK (kind IN ('original', 'reversal', 'correction')),
              date date NOT NULL,
              posted_at timestamptz NOT NULL DEFAULT now(),
              placement text NOT NULL CHECK (placement IN ('strict', 'late', 'at_date', 'year_close')),
              line_count integer NOT NULL,   -- the lines the entry must have at COMMIT (the balance guard); an empty entry exists only as the year close
              late boolean NOT NULL DEFAULT false CHECK (NOT late OR placement = 'late'),
              CHECK (line_count >= 2 OR (line_count = 0 AND placement = 'year_close')),
              revision integer NULL,
              reverses_entry_id uuid NULL,
              PRIMARY KEY (company_id, id),
              UNIQUE (company_id, source_kind, source_id, seq),
              FOREIGN KEY (company_id, reverses_entry_id) REFERENCES teas.journal_entries (company_id, id));
            CREATE UNIQUE INDEX journal_entries_one_reversal ON teas.journal_entries (company_id, reverses_entry_id) WHERE reverses_entry_id IS NOT NULL;
            CREATE INDEX journal_entries_date ON teas.journal_entries (company_id, date);
            CREATE INDEX journal_entries_source ON teas.journal_entries (company_id, source_kind, source_id);

            CREATE TABLE teas.journal_lines (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              entry_id uuid NOT NULL,
              line_no integer NOT NULL,
              account_id uuid NOT NULL,
              account_code text NOT NULL,
              account_name text NOT NULL,
              debit numeric(18,2) NOT NULL DEFAULT 0,
              credit numeric(18,2) NOT NULL DEFAULT 0,
              role text NULL,
              rule text NOT NULL,
              rule_level text NULL,
              rule_key text NULL,
              party_id uuid NULL,
              party_name text NULL,
              open_item_id uuid NULL,
              dimensions jsonb NOT NULL DEFAULT '{}',
              source_line_id text NULL,
              description text NULL,
              PRIMARY KEY (company_id, entry_id, line_no),
              CHECK (debit >= 0 AND credit >= 0 AND (debit > 0) <> (credit > 0)),
              FOREIGN KEY (company_id, entry_id) REFERENCES teas.journal_entries (company_id, id),
              FOREIGN KEY (company_id, account_id) REFERENCES teas.accounts (company_id, id),
              FOREIGN KEY (company_id, party_id) REFERENCES teas.parties (company_id, id));
            CREATE INDEX journal_lines_account ON teas.journal_lines (company_id, account_code, entry_id);
            CREATE INDEX journal_lines_open_item ON teas.journal_lines (company_id, open_item_id) WHERE open_item_id IS NOT NULL;
            CREATE INDEX journal_lines_party ON teas.journal_lines (company_id, party_id) WHERE party_id IS NOT NULL;

            CREATE TABLE teas.periods (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              month char(7) NOT NULL CHECK (month ~ '^[0-9]{4}-(0[1-9]|1[0-2])$'),
              status text NOT NULL CHECK (status IN ('open', 'closed')),
              closed_at timestamptz NULL,
              closed_by jsonb NULL,
              acknowledged jsonb NOT NULL DEFAULT '[]',
              version integer NOT NULL DEFAULT 1,
              PRIMARY KEY (company_id, month));

            CREATE TABLE teas.period_reopens (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              month char(7) NOT NULL,
              at timestamptz NOT NULL DEFAULT now(),
              reason text NOT NULL,
              by jsonb NOT NULL,
              PRIMARY KEY (company_id, id),
              FOREIGN KEY (company_id, month) REFERENCES teas.periods (company_id, month));

            CREATE TABLE teas.year_closes (
              company_id uuid NOT NULL REFERENCES teas.companies(id),
              id uuid NOT NULL DEFAULT gen_random_uuid(),
              year integer NOT NULL,
              date date NOT NULL,
              net numeric(18,2) NOT NULL,
              entry_id uuid NOT NULL,
              closed_at timestamptz NOT NULL DEFAULT now(),
              closed_by jsonb NOT NULL,
              reopened_at timestamptz NULL,
              reopen_reason text NULL,
              reopened_by jsonb NULL,
              reversal_entry_id uuid NULL,
              PRIMARY KEY (company_id, id),
              FOREIGN KEY (company_id, entry_id) REFERENCES teas.journal_entries (company_id, id),
              FOREIGN KEY (company_id, reversal_entry_id) REFERENCES teas.journal_entries (company_id, id));
            CREATE UNIQUE INDEX year_closes_one_live ON teas.year_closes (company_id, year) WHERE reopened_at IS NULL;
            """);

        foreach (var t in Tenant) mb.Sql(RlsSql.TenantTable(t));
        mb.Sql(RlsSql.GrantApp("ledger_templates", "SELECT"));   // the catalog: only the migrator's sync writes it
        foreach (var t in new[] { "accounts", "posting_rules", "expense_categories", "dimension_types", "dimension_values", "parties", "periods", "year_closes" })
            mb.Sql(RlsSql.GrantApp(t, t switch
            {
                "posting_rules" or "expense_categories" or "dimension_types" or "dimension_values" => "SELECT, INSERT, UPDATE, DELETE",   // routes 11 / 16 / 20 / 23 delete
                _ => "SELECT, INSERT, UPDATE",   // an account is deactivated, a party and a period are never removed, a year close is reopened
            }));
        foreach (var t in new[] { "journal_entries", "journal_lines", "period_reopens" })
        {
            mb.Sql(RlsSql.GrantApp(t, "SELECT, INSERT"));
            mb.Sql(RlsSql.AppendOnly(t));   // L-I2: UPDATE / DELETE / TRUNCATE raise for everyone, the owner included
        }

        // year_closes: a live row may get its reopen columns set once; any other column, or a row already reopened, is frozen.
        mb.Sql("""
            CREATE FUNCTION teas.year_closes_guard() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF OLD.reopened_at IS NOT NULL
                 OR NEW.reopened_at IS NULL OR NEW.reopened_by IS NULL OR NEW.reopen_reason IS NULL OR NEW.reversal_entry_id IS NULL   -- all four reopen columns, in one update
                 OR ROW(NEW.company_id, NEW.id, NEW.year, NEW.date, NEW.net, NEW.entry_id, NEW.closed_at, NEW.closed_by)
                    IS DISTINCT FROM ROW(OLD.company_id, OLD.id, OLD.year, OLD.date, OLD.net, OLD.entry_id, OLD.closed_at, OLD.closed_by) THEN
                RAISE EXCEPTION 'year_closes: a live year close may only get all four reopen columns set, once (UPDATE refused)' USING ERRCODE = 'restrict_violation';
              END IF;
              RETURN NEW;
            END $$;
            CREATE TRIGGER year_closes_reopen_only BEFORE UPDATE ON teas.year_closes
              FOR EACH ROW EXECUTE FUNCTION teas.year_closes_guard();

            -- L-I1 / L-I2 at COMMIT (spec 4.9, amended after the L1 review): fires for every inserted entry AND every inserted line. A deferred trigger runs under the
            -- GUC current at COMMIT, so it refuses an entry outside its own company (or system) scope instead of trusting RLS to show the lines; an appended line, even a
            -- balanced pair, changes the count and is refused. Never SET CONSTRAINTS ... IMMEDIATE on these triggers.
            CREATE FUNCTION teas.journal_entry_balanced() RETURNS trigger LANGUAGE plpgsql AS $$
            DECLARE e uuid; co uuid := NEW.company_id; want int; n int; dr numeric(18,2); cr numeric(18,2);
            BEGIN
              IF TG_TABLE_NAME = 'journal_entries' THEN e := NEW.id; ELSE e := NEW.entry_id; END IF;   -- a CASE naming both fails to plan
              IF NOT teas.is_system() AND teas.current_company() IS DISTINCT FROM co THEN
                RAISE EXCEPTION 'ledger.invariant: entry % committed outside its company scope', e;
              END IF;
              SELECT line_count INTO want FROM teas.journal_entries WHERE company_id = co AND id = e;
              SELECT count(*), coalesce(sum(debit), 0), coalesce(sum(credit), 0) INTO n, dr, cr
                FROM teas.journal_lines WHERE company_id = co AND entry_id = e;
              IF n IS DISTINCT FROM want OR dr <> cr THEN
                RAISE EXCEPTION 'ledger.invariant: entry % has % of % lines (Dr % / Cr %)', e, n, want, dr, cr;
              END IF;
              RETURN NULL;
            END $$;
            CREATE CONSTRAINT TRIGGER journal_entry_balanced AFTER INSERT ON teas.journal_entries
              DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION teas.journal_entry_balanced();
            CREATE CONSTRAINT TRIGGER journal_line_balanced AFTER INSERT ON teas.journal_lines
              DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION teas.journal_entry_balanced();
            """);
    }

    static readonly string[] Tenant =
    [
        "accounts", "posting_rules", "expense_categories", "dimension_types", "dimension_values", "parties",
        "journal_entries", "journal_lines", "periods", "period_reopens", "year_closes",
    ];

    protected override void Down(MigrationBuilder mb) =>
        throw new NotSupportedException("0101_ledger_core is forward-only (SP3 4.2).");
}
