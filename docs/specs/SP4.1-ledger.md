# SP4.1 — Ledger

| | |
|---|---|
| Status | Re-approved by Ham 2026-12-11 (D9, PR #40); the opening balance's `AtDate` stays under the D-10 exemption (Ham 2026-12-11; HAM-RULINGS-2026-12 §13 addendum). Re-synced 2026-12-11 (roadmap P1 task 1, decision D9). First approved 2026-10-27, before SP-R closed; nothing of it was built (no `contract/ledger.ts`, no ledger migration). D4, D-L1 and D-L2 decided by Ham 2026-12-11, option ก (HAM-RULINGS-2026-12 §13) |
| Owner | Ham |
| Implements | `docs/specs/SP0-charter.md` §5.1–5.8 (§5.9 reverse / accrual: see §2), §5.13 (GL binding rule), §6.2 I12 (GL side), §10.3, §11.4 item 2; master plan `docs/plans/2026-10-27-sp2-contract-freeze.md` §2.3 (`ledger.ts`), §3.1 row 2, Ham rulings 2026-10-27 (Q-M2 JV → SP4.2, Q-M3 calendar year); ADR-0006 / 0007 / 0008 (written 2026-12-11) and ADR-0009..0014 where they touch the ledger; `docs/research/tax/HAM-RULINGS-2026-12.md`; roadmap `docs/plans/2026-12-10-teas2-roadmap.md` P1 tasks 1, 3, 5 |
| Depends on | SP3 (platform contract frozen; built and deployed to staging). L8 also SP4.2 task D1 if it landed first (its initializer joins the same seam) |
| Blast cap | Per task (each names its own; hitting it = stop and re-spec). Spec-wide: `backend/src/Teas.Domain/Ledger/**`, `backend/src/Teas.App/Ledger/**`, `backend/src/Teas.Api/Endpoints/Ledger/**`, `backend/src/Teas.Migrator/**` (ledger migrations, catalog file), `backend/tests/**/Ledger/**`, `frontend/src/contract/ledger.ts` + its conformance / test files, the frontend files named in L0; L8 adds `backend/src/Teas.App/Platform/Companies/**` (the `CompanyFactory` seam, `CompanyCreate.cs`), `deploy/compose.coolify.yml`, `deploy/db/postgres.Dockerfile`, `deploy/db/seed-staging.sql` + `seed-ci.sql` (deleted), `deploy/README.md`, `.github/workflows/backend.yml`, `frontend/e2e/platform-live.spec.ts`, a mock handler, and the troubles-wiki seed entry; L9 adds `backend/tests/Teas.Integration.Tests/Golden/**` and `fixtures/golden/teas2-expected/*.json` (codes this spec decides only). **API changes:** exactly the ledger contract of §5 (routes 1–36), frozen at Ham's re-approval; anything else = ADR + version (master plan §2.4) |

## Re-sync 2026-12-11 — what changed and why

| # | Change | Where | Source |
|---|---|---|---|
| R1 | Five roles join `AccountingRole` (34 → 39): `PrepaidCit`, `CitPayable`, `CitExpense`, `VatPaymentRounding`, `BonusExpense`. `CONTROL_ROLES` 20 → 23 (`PrepaidCit`, `CitPayable`, `CitExpense`) | §4.4, §4.4a, §5.1 | ADR-0013 (roles for a system-posted CIT journal; decision D-L1), ADR-0014 decision 2 (other-income leg of a ภ.พ.30 payment), golden S-25 "bonus account held under the SP4.1 chart spec" |
| R2 | Template `thai-sme` v1 gains 1181 ภาษีเงินได้นิติบุคคลจ่ายล่วงหน้า, 2155 ภาษีเงินได้นิติบุคคลค้างจ่าย, 5420 โบนัส: 66 → 69 accounts, 49 → 54 posting rules (keyless defaults 32 → 37). 2190 and 3900 stay as built | §4.5, §12 | ADR-0013 decision 4 (codes are TEAS spec), ADR-0014 "not ruled: the other-income account" → 4200; rulings 59 ก, 71 ก |
| R3 | Who posts the CIT journal and when: the system, from SP4.8 (ภ.ง.ด.51 payment → `PrepaidCit`; the year entry dated Dec 31 from the CIT computation; ภ.ง.ด.50 payment clears `CitPayable`), per-year tagged; a new `IYearCloseGuard` lets SP4.8 refuse a year close while that year's CIT record is not booked (an all-zero year books with no entry); the JV lock on 5600 ships with SP4.8's poster, never before its exit (today's approved group-06 path is a JV on 5600) | §4.4a, §4.6, §4.8, §6, §7 | ADR-0013 ("who posts … to decide before the ledger contract freezes"); open decision **D-L1** (recommendation shown) |
| R4 | `Placement.AtDate` (dated exactly, into a closed month of an OPEN year) is allowed for three named callers only: the opening balance, the ภ.พ.30 month-end VAT closing entry, the CIT year entry. `journal_entries.placement` is stored and L-I7 is keyed on it | §4.3, §4.9, §6 | ruling 44 ข (VAT closing at month-end), ADR-0013 ("at year end"), L-F14 ("by an explicit placement value"); decision **D-L2** (Ham 2026-12-11, ก, only for entries the system posts itself) |
| R5 | Money rules are stated as invariants for their owners: VAT once per document per code from STORED figures (posting = stored `VAT_r`, never recomputed); ภ.พ.30 payment satang leg; deposit VAT + final VAT = VAT on the full price; advance WHT + rest WHT = WHT on the consideration, AP clears exactly; netting Dr = Cr identity; CIT expense = prepaid applied + WHT credited + payable; a payment's cash leg never moves on a tax re-derivation | §6 "Money invariants", §8 | ADR-0012, ADR-0013, ADR-0014; freeze-at-issue rule (orchestrator, 2026-10-16) |
| R6 | Filing months are not a ledger field: returns read documents and their own dates (ภ.ง.ด.1 = actual transfer month, SSO = wage-due month), never `journal_entries.date` | §3 L-F21 | ADR-0009; SP0 I12 |
| R7 | Footguns added: the 1180 receipt tie vs the CIT entry; `CompanyFactory` has no initializer seam and mints its own id; the superuser seed hides RLS; posting never re-derives a stored figure; the VAT rate after 2570-09-30 is the document's refusal, not the kernel's | §3 L-F17..L-F23 | troubles-wiki (CI seed entry), ADR-0014, D-20-1 (pending) |
| R8 | New P1 tasks: **L8** company create through the API (`POST /companies`, route 36), replacing the superuser staging / CI seed (route 36 and its types are L8's; D4 ก, Ham 2026-12-11, puts them in P1, so they land before the L0 freeze); **L9** golden-fixture runner through the API against `fixtures/golden/teas2-expected` | §5.3, §4.10, §13 | roadmap P1 tasks 3 and 5, decision D4 |
| R9 | Every task labelled `DECISION-FREE` or `NEEDS <decision>`; L0's freeze step split from its build | §13 | roadmap D9 |
| R10 | ADR-0006 (calendar fiscal year), ADR-0007 (JV in SP4.2), ADR-0008 (mock-era rulings amending SP0, incl. §9 C-1..C-11) written; §9 now points at them | §9, `docs/adr/0006..0008` | SP2 plan §6 table, Q-M2 / Q-M3 / Q-M8 / Q-L6, ruling 79 ก |
| R11 | DBD notice 2566 values: the template's `sources` field carries "carried item 70, pending evidence; version-stamped; manual check" instead of the `[SP-R]` tag | §3, §4.5, L1 | HAM-RULINGS D-15-3 / item 70 |

## 1. Goal

Build the one ledger every module posts through: the chart of accounts (created from the Thai SME template at company
creation), the posting kernel (the only writer of journal entries) with its one resolver (roles → accounts through
posting rules), posting rules and expense categories, dimensions and their account rules, the party identity journal
lines carry, monthly periods with close / reopen and the year-end close, and the trial balance / general ledger /
general journal. Behaviour is what the approved mock does (SP1c groups 00 F4, 05 AC1–AC7, 09 ST2, 08 RP1 and their
Opus reviews), hardened where a database must differ (locking, append-only storage, one status per error code).

## 2. Scope

| In SP4.1 | Not in SP4.1 (owner) |
|---|---|
| Kernel `Post` / `Preview` / `Reverse`, placement rules, period locks, the resolver, `postedAccount` resolution API | The posting builders of each document type (each SP4.x module that owns the type) |
| Chart of accounts + the `thai-sme` template, accounts routes, `journal-accounts`, `postable-accounts` lists | The JV **document** (number, revisions, reverse, auto-reverse, paper) — SP4.2 D7 (Ham Q-M2, ADR-0007) |
| Posting rules, posting preview engine (answers only for types whose builder is registered), expense categories | Opening-balance batch (SP4.11), fixed assets / depreciation / schedules (SP4.6), bank journals (SP4.5), filing entries (SP4.8), payroll payments (SP4.7) — they post through this kernel |
| Dimension types / values / account rules, the dimension-rule judge (`DimensionProblems`) | Party master maintenance — customers / vendors routes (SP4.2), employees (SP4.7) |
| `parties` core table (identity the ledger references) | `/reports/*` other than TB / GL / GJ (SP4.9); reopen-history and audit-log reports (SP4.9) |
| Periods, the checklist registry (all six codes), close / reopen of a month, year close / reopen, the `IYearCloseGuard` seam | The six checklist providers (SP4.2 drafts, SP4.5 bank, SP4.6 depreciation + schedules, SP4.8 filings, SP4.11 OB); the CIT year-close guard (SP4.8) |
| Trial balance, general ledger, general journal + CSV export | Agent policy / review (SP4.10) |
| The roles, accounts and placement the tax rulings need (ADR-0012..0014; R1–R4) | The builders that post them: deposit / advance / netting entries (SP4.3 / 4.4 / 4.5), ภ.พ.30 VAT closing + payment and the CIT journal (SP4.8), bonus (SP4.7) |
| Company create through the API, route 36, and the ordered company-initializer seam (L8) | The onboarding wizard's other steps: first bank account (SP4.2 task D2 route), opening-balance cut-off (SP4.11), WHT types (SP4.4 initializer) |
| The golden-fixture runner and comparator (L9) | The ops of each scenario: each module that owns a posting builder makes its ops live (§13 L9 table) |

Charter §5.9 (adjustment tooling) splits: the kernel-level reversal (`Reverse`) is here; "กลับรายการ" on a JV and the
auto-reversing accrual are JV-document commands in SP4.2 (mock: `reverseJv`, `postAutoReversal` only accept a JV).

## 3. Context and footguns (read before any task)

| # | Footgun | Where it bites | Rule |
|---|---|---|---|
| L-F1 | SP3 F1–F7 (superuser tests, `''::uuid`, leaked GUC, no-transaction reads, FORCE RLS on the migrator, template clone, `__EFMigrationsHistory`) | every DB task | SP3 §3 applies verbatim; every new tenant table goes through `RlsSql.TenantTable` and gets a `TenantRowFactory` method in the same task (SP3 P2 rule) |
| L-F2 | troubles-wiki "TypeError … `settles` link's `from` can be a SETTLEMENT RECORD" + "a GL helper that sums only `st.journals` misses settlement journals" | TB, GL, every GL tie | the mock has five journal stores unioned by `companyEntries`; the backend has ONE table pair (`journal_entries`, `journal_lines`) keyed by `source_kind` + `source_id`; every reader reads that table, never a per-module store |
| L-F3 | troubles-wiki "A report tie-out is red after cancelling a document on the real clock" | any "when did the reversal hit the GL" | there is no computed `withReversal` in the backend: a reversal exists only as a stored entry; readers read `journal_entries.date`, never `cancel.at` |
| L-F4 | troubles-wiki "An invariant GL(X) = Σ documents goes red after an opening balance" | every document-vs-GL tie (SP4.3+) | the property-test harness (L2) exposes `GlBySource(company, account, excludeSourceKinds)`; a tie subtracts what `source_kind = 'opening'` posted, as the mock's `obGl` / `obCredit` do |
| L-F5 | `numeric(18,2)` silently ROUNDS `1.005` to `1.01` on insert | kernel | sub-satang never reaches the DB: the kernel takes `long` satang (§4.2), so a third decimal cannot exist past `Satang.Parse`, which refuses `1.005` before SQL (amended 2026-12-16, L2 review) |
| L-F6 | Invariants keyed on literal codes (`1130`, `2110`, `2180`, `1170`) in the mock's `checkInvariants` 4 / 4b / 4c / 4e, while `itemKinds` resolves by role | invariant tests, control-account checks | the backend resolves a control account by ROLE (`ControlAccounts(company)` = the keyless default rule of each item role ∪ accounts with `control_role`), never by code (a company may map AR elsewhere while unused) |
| L-F7 | `period.year_closed` is thrown with 409 (already closed, `closeYear`) AND 422 (posting into a closed year) in the mock; SP3's registry maps one code → one status | error registry | split: `period.year_already_closed` 409 for `closeYear`; `period.year_closed` stays 422 (contract delta §5.1; mock conforms in L0) |
| L-F8 | AC2 F1: renaming header 1100 emptied the bank GL list (engine code keyed on a header code) | any account lookup | find accounts by `class` + `sub_class` / role, never by a parent or header code |
| L-F9 | Mock `JSON.stringify(dims)` key order decides whether two journal lines merge | kernel merge | merge key uses canonical (sorted-key) dimensions; line order = first appearance of each merge key (readers compare in order) |
| L-F10 | A reader that re-derives an account from today's rules (AC4 carry, closed by ST2c) | SP4.4 / SP4.6 | `postedAccount` is the kernel's own resolution, returned by `Post` for every role line that carries a `sourceLineId`; no second resolver call exists (architecture test: `PostingResolver.Resolve` is called only from `LedgerKernel`) |
| L-F11 | Period close racing an issue in the same month (mock is single-threaded; invariant 7 `postedAt ≤ closedAt` would break) | kernel, close | advisory locks (§4.6): posters take SHARED year + month locks, closers take EXCLUSIVE; lock order year → month |
| L-F12 | troubles-wiki "StringBuilder.AppendLine breaks cross-platform text snapshots" | CSV export | append `"\r\n"` explicitly (RFC 4180, the mock's `reportCsv`) |
| L-F13 | troubles-wiki "A new permission code fails `permissions.test.ts`" | all | SP4.1 adds NO permission code (every code used is in SP3's frozen catalog — §5.4) |
| L-F14 | AC6 carry: invariant 7 never looked at year-close entries, and they post into closed months by design | invariants, kernel | an entry whose STORED `placement` is `year_close` or `at_date` (the year close, the opening balance and the two SP4.8 entries of R4) is exempt from the closed-month posting check and from invariant L-I7 — by the stored placement value (§4.3, §4.9), never by a `source_kind` test |
| L-F15 | Mock `posted()` = "any line EVER on the account" (not balance ≠ 0) for `posting.control_in_use` | posting rules | kept (ST2b ruling 1); the guard's exit is restated honestly in §7 (the binding is permanent; rename / remap stay free) |
| L-F16 | Workers never `git worktree add/remove`, never commit (SP3 F14) | all | controller commits |
| L-F17 | Mock invariant 8b: GL(the `WhtReceivable` account) = Σ WHT of live receipts − what the OB posted. The CIT year entry CREDITS that account (ADR-0013: WHT credited on the ภ.ง.ด.50) | SP4.3's 1180 tie, SP4.8 | the backend tie subtracts `GlBySource(company, WhtReceivable account, source = the CIT year entries)` as L-F4 subtracts the OB; SP4.8 adds a test that the tie stays green after a CIT year entry |
| L-F18 | `CompanyFactory` (`backend/src/Teas.App/Platform/Companies/CompanyService.cs:292–308`) mints `Guid.NewGuid()`, begins and commits its OWN transaction and has no initializer seam; `IdempotencyRunner` needs `Enter(company, user)` and `idempotency_records.company_id` has an FK to `companies` | L1, L8 | L1 adds the ordered `ICompanyInitializer` seam INSIDE the factory's insert path; L8 splits the factory into `InsertAsync` (joins the caller's transaction and scope, takes the id) + `CreateAsync` (tests: NewGuid + Enter + own transaction); route 36 does not use `IdempotencyRunner` (§4.10a) |
| L-F19 | troubles-wiki "A CI/dev SQL seed under `deploy/` cannot call `set_config`": `deploy/db/seed-staging.sql` and `seed-ci.sql` run as the Postgres SUPERUSER, so RLS never applies and a company made that way gets no initializer rows (the two staging companies have no accounts today) | staging, CI, L8 | L8 deletes both seeds; companies come only through route 36 as `teas_app`; the two seeded staging companies are back-filled once by `seed-ledger --all-missing` (§12 step 2); the probe counts rows through the API, not exit codes |
| L-F20 | A figure derived from editable data re-derived at posting (four money REJECTs, 2026-10-16; ADR-0014 "stored figures are never recomputed") | every builder | the kernel takes amounts and never derives one: a builder passes the document's STORED figures (`VAT_r` per code, deposit VAT, WHT, the note's per-code VAT, the CIT computation's figures). No field of `PostingIntent` / `RoleLine` / `AccountLine` carries a rate or a base (§4.2), so the kernel cannot compute a tax amount |
| L-F21 | Filing month read from the journal (ADR-0009: ภ.ง.ด.1 follows the ACTUAL transfer month, SSO the wage-due month; a pay run stores work month, wage due date and actual pay date) | SP4.7 / SP4.8 | the ledger stores no filing month; returns read their documents and the documents' own dates (SP0 I12), never `journal_entries.date` |
| L-F22 | "Fix the posted line" (ruling 72 addendum 2026-12-09: a mis-recorded balance is corrected by an adjusting entry; D-04-1: no trace-free edit, all tenants) | all | L-I2 (append-only) stays absolute; a correction is a reversal + a new entry; a wrong-side balance is a presentation reclass in SP4.9, never a posting |
| L-F23 | D-20-1 (pending): no VAT rate row after 2570-09-30, posting blocked until the decree is entered | SP4.2 / SP4.3 | the refusal lives in the document's tax-code rate lookup at issue, not in the kernel (the kernel knows no rate — L-F20) |

SP-R and carried points touching SP4.1: **D-15-3 / carried item 70** (is the 2566 DBD notice current — pending
evidence) changes the seeded VALUES of `dbdLine` / `pnd50Box`, not the schema; the ruling keeps the 2566 notice with a
version stamp and a manual check, so the template's `"sources"` field says so (no `[SP-R]` tag). **Fiscal year** stays
calendar only: ADR-0006, Ham ruling 79 ก (2026-12-08). Carried items 13 / 15 / 37 (CIT treatment), 74
(depreciation in the year of sale), 41 (VAT rate after 2570), 53 / 54 / 84 (payroll) belong to SP4.8 / 4.6 / 4.3 /
4.7 and change no ledger rule.

## 4. Design

### 4.1 Code layout (inside SP3's solution)

```
backend/src/Teas.Domain/Ledger/   AccountClass, SubClass, AccountingRole, RoleFit (ROLE_FIT), ControlExit, ControlRoles,
                                  PostingLevel, Placement, JournalMath (merge, mirror, balance), RuleLabel (Thai rule text)
backend/src/Teas.App/Ledger/      LedgerKernel (+ PeriodGate), PostingResolver, Accounts, PostingRules, ExpenseCategories,
                                  Dimensions (+ DimensionJudge), Periods (+ ChecklistRegistry, YearClose), Reports (Tb, Gl, Gj),
                                  LedgerCompanyInitializer, Extension points (§4.8)
backend/src/Teas.Api/Endpoints/Ledger/  AccountsEndpoints, PostingEndpoints, DimensionEndpoints, PeriodEndpoints, LedgerReportEndpoints
backend/src/Teas.Migrator/        migrations 0101–0104, Catalog/ledger-template.thai-sme.v1.json, verb `seed-ledger`
```

### 4.2 The posting kernel — the only writer of journal entries (§5.2)

```csharp
public enum SourceKind { Document, Opening, YearClose, Settlement, BankJournal, Filing, PayrollPayment, Test }
public sealed record PostingSource(SourceKind Kind, Guid Id);
public enum EntryKind { Original, Reversal, Correction }
public enum Placement { Strict, Late, AtDate, YearClose }          // §4.3
public enum ManualScope { None, Jv, Inline }                        // which controlExit scope judges AccountLines
public abstract record IntentLine;
public sealed record RoleLine(AccountingRole Role, long DebitSatang, long CreditSatang, ResolveContext Ctx,
    Guid? PartyId, Guid? OpenItemId, IReadOnlyDictionary<string,string>? Dimensions, string? SourceLineId) : IntentLine;
public sealed record AccountLine(string AccountCode, long DebitSatang, long CreditSatang, string Rule,
    Guid? PartyId, Guid? OpenItemId, IReadOnlyDictionary<string,string>? Dimensions, string? SourceLineId, string? Description) : IntentLine;
public sealed record ResolveContext(DocType? DocType, string? ItemId, string? ExpenseCategory, string? AssetClass,
    string? PartyGroup, string? BankAccountId, WhtForm? WhtForm, DisposalOutcome? Outcome);
public sealed record PostingIntent(PostingSource Source, EntryKind Kind, BusinessDate Date, Placement Placement,
    int? Revision, ManualScope Manual, IReadOnlyList<IntentLine> Lines);
public sealed record PostedEntry(Guid EntryId, JournalEntryPreview Entry, IReadOnlyDictionary<string,string> AccountBySourceLine);

public interface ILedgerKernel {
  Task<PostedEntry> PostAsync(PostingIntent intent, CancellationToken ct);            // validates, places, locks, writes, returns the stored entry
  Task<JournalEntryPreview> PreviewAsync(PostingIntent intent, CancellationToken ct); // the SAME pipeline without locks or writes ("ดู JE")
  Task<PostedEntry> ReverseAsync(Guid entryId, ReversalWhen when, CancellationToken ct); // exact mirror of a stored entry (§4.3)
}
public enum ReversalWhen { Today, Original, AtOriginalExempt, YearEnd }   // user cancel | correction | OB | year reopen
```
Async (amended 2026-12-16, L2 review): the kernel, `PostingResolver`, `PeriodGate` and `IPlacementFloor` are async with a `CancellationToken` (SP3 is async
throughout; sync DB IO would hold a pool thread per query). `PostingIntent` gains `bool Verbatim` (default false, step 3).
`PreviewAsync` runs resolve, merge, placement AND validation (no locks, no writes) and returns, BESIDE the preview (never inside the contract's `JournalEntryPreview`), per resolved role line the winning rule `{role, level, key, accountCode, accountName, rule}` as resolved in the same call (L4 explains it and may not resolve or re-read rules itself);
it may throw on an unresolved role (L4 catches it into `missing`). Never bind `PostingIntent` from a request body outside the
test host: a builder makes it.

Pipeline of `Post` (one transaction — the caller's command transaction; the kernel never opens its own):
1. **Resolve** every `RoleLine` through `PostingResolver.Resolve(role, ctx ∪ {companyId})` (§4.4). `AccountLine`s are
   taken as written. A role line with a `SourceLineId` records `AccountBySourceLine[sourceLineId] = code` — the ONE
   resolution `postedAccount` is stamped from (ST2c N1; SP4.4 stamps it, never resolves again).
2. **Party snapshot**: for a line with `PartyId`, `party_name` = the party's name NOW (frozen on the line); a party of
   another company → 500 `ledger.invariant` (bug, never user input).
3. **Merge** lines by key `(code, rule, partyId, openItemId, canonical(dimensions))`, summing `debit − credit`; a net 0
   line is dropped; a negative net posts on the credit side (never a negative amount); line order = first appearance.
   Inputs are SIGNED (amended 2026-12-16, L2 review): a negative debit is a credit and is never refused for its sign (mock `ledgerFor`: a CN line with
   a negative VAT posts on the opposite side). A `Verbatim` intent (user-entered journals: JV, bank-line journals; mock
   invariant 15 "journal = lines") skips the merge: lines are stored as entered, in order, a zero line dropped, each with
   exactly one side > 0 (else `ledger.invariant`; the route validates user input first).
4. **Place** the date (§4.3), taking the period locks (§4.6).
5. **Validate** (every check is a named test, §6): Σ debit = Σ credit (`ledger.invariant` 500 — a builder bug); each
   amount ≥ 0, 2 dp, one side only; every account exists in the company, is postable (`ledger.account_invalid` 422);
   active — except a `Reversal` (an exact mirror may hit an account deactivated since); a resolved role line's account fits
   the role (`posting.class_mismatch` 422 — hardening, see §9 C-5); an `AccountLine` with `Manual ≠ None` is not
   controlled for that scope (`ledger.control_account` 422, message = `ControlExit` text); a line on an ITEM control
   account (§4.4) carries `PartyId` + `OpenItemId` (`ledger.invariant`); every dimension tag names a type and value of
   the company, active or not (`ledger.invariant` — new tags are judged by `DimensionJudge` before the kernel); an
   entry with no line is refused except `SourceKind.YearClose` (AC6 ruling: an empty closing entry is allowed).
6. **Write** one `journal_entries` row (`seq` = next per source) and its `journal_lines`; `posted_at` = the clock now
   (`TimeProvider`, never caller-supplied); the deferred constraint trigger (§4.9) re-checks Dr = Cr at commit.

`Preview` runs steps 1–3 and the date part of 4 without locks; it may return a `missing` reason instead of throwing
(the editor's "ดู JE").

Which `SourceKind` the ruling-driven entries use (no new member; the enum is closed):

| Entry | `SourceKind` | `Placement` | Builder (owner) |
|---|---|---|---|
| Deposit received with its VAT (ADR-0012 d1): Dr cash / Cr `CustomerDeposit` net, Cr `OutputVat` | `Document` (the document that carries the deposit's tax invoice) | `Strict` | SP4.3 / SP4.5 |
| Vendor advance withheld (ADR-0012 d2): Dr `VendorPrepayment` gross / Cr cash, Cr `WhtPayable` | `Document` (PV) | `Strict` | SP4.4 / SP4.5 |
| Netting with WHT (ADR-0012 d3) | `Settlement` or `Document` (the SP4.5 choice) | `Strict` | SP4.5 |
| ภ.พ.30 month-end VAT closing (ruling 44 ข) | `Filing` (the ภ.พ.30) | `AtDate` = the tax month's last day (D-L2) | SP4.8 |
| Payment of a filed return incl. ภ.ง.ด.51 → `PrepaidCit`, ภ.ง.ด.50 → `CitPayable`, ภ.พ.30 satang → `VatPaymentRounding` (ADR-0013, ADR-0014 d2) | `BankJournal` (kind tax, TX2c) | `Strict` at the payment date | SP4.8 + SP4.5 |
| CIT year entry (ADR-0013 d2) | `Filing` (the SP4.8 CIT-year record) | `AtDate` = Dec 31 of the tax year (D-L2) | SP4.8 (D-L1 ก) |

### 4.3 Placement and reversal dates (mock `dateGuards`, `placed`, `reverseEntry`, `correctionReversal`)

`FirstOpenDate(company)` = the first day of the earliest month ≥ the business date's month whose period row is not
`closed` (a month without a row is open). `YearClosed(company, y)` = a live `year_closes` row for `y`.

| Placement | Used by | Rule |
|---|---|---|
| `Strict` | issue; a revise that moves the date (SP4.2) | `YearClosed` → 422 `period.year_closed` (exit: reopen the year); month closed → 422 `period.closed` naming the month and `FirstOpenDate` (exit: change the date or reopen). The kernel never checks "future": the document engine does (`doc.future_date`), because the auto-reversal is a future-dated system entry |
| `Late` | correction entries, every reversal except the OB and year rows below | `YearClosed(date)` → 422 `period.year_closed`; month closed → date := `FirstOpenDate`, `late = true`; then every registered `IPlacementFloor` (SP4.5 bank go-live) may move the date later (sets `late`); then the closed-month shift again (the mock applies shift → floor → shift); the second shift moves to the first open month ON OR AFTER the floored date's month, never earlier than the floor (Fable ruling 2026-12-16, L2 acceptance divergence: `FirstOpenDate` alone could pull a floored date back before the floor) |
| `AtDate` | exactly three callers (architecture test on the call sites): the opening balance (D-10 exemption, SP4.11); the ภ.พ.30 month-end VAT closing entry (ruling 44 ข, SP4.8); the CIT year entry dated Dec 31 (ADR-0013, SP4.8). The last two are decision D-L2 (§14; Ham 2026-12-11, ก: only for entries the system posts itself). The opening balance is the separate, earlier D-10 exemption (SP4.11), not D-L2. No user-posted document, JV or bank line ever gets `AtDate` | the date as asked, in any month state; `YearClosed` → 422 `period.year_closed` ("the D-10 exemption ends at a closed year", AC6); exempt from L-I7 by its stored placement |
| `YearClose` | the closing entry and its reversal | the year's twelve months are closed by precondition; no month check; exempt from L-I7 |

The placement is stored on the entry (`journal_entries.placement`, §4.9): `strict | late | at_date | year_close`.
Readers and L-I7 key on it, never on `source_kind` (L-F14). `Placement.AtDate` keeps exactly its three allow-listed callers (R4): the opening balance, and D-L2's two, the ภ.พ.30 VAT
closing entry and the CIT year entry. D-L2 is decided ก (Ham 2026-12-11), only for entries the system posts itself;
nothing a user posts (JV, documents, bank lines) may enter a closed month.

`Reverse(entryId, when)` writes the exact mirror (debit ↔ credit, `rule` + `" (กลับรายการ)"`, every other column copied)
as a new entry of the same source with `kind = Reversal`, `reverses_entry_id = entryId`:

| `when` | Date asked | Then |
|---|---|---|
| `Today` (user cancel; `FirstOpenDate` is anchored on the business date, the original's month only triggers it) | the business date, unless the original's month is closed → `FirstOpenDate`, late | `Late` placement |
| `Original` (correction, plan cancel, system cancel) | the original entry's date | `Late` placement |
| `AtOriginalExempt` (OB revise / cancel) | the original's date | `AtDate` placement |
| `YearEnd` (year reopen) | Dec 31 of the year | `YearClose` placement |

The kernel verifies every exemption itself; a caller cannot claim one (amended 2026-12-16, L2 review), else 500 `ledger.invariant`:
`Placement.YearClose` only with `SourceKind.YearClose` and a Dec 31 date; `ReversalWhen.YearEnd` only on an original whose
`source_kind` is `year_close`; `AtOriginalExempt` only on an original whose placement is `at_date`; `Today` / `Original` never on
a `year_close` original; `Post` never takes `Kind = Reversal` (only `Reverse` writes one, with `reverses_entry_id`). The
allow-listed-caller architecture scan (L-I30) covers `AtDate`, `AtOriginalExempt`, `YearEnd` and `Placement.YearClose`.

Every `when` except `YearEnd` first refuses an original dated in a closed year (422 `period.year_closed`, AC6 F4 — one
guard on every reversal path: settlement, transfer, fee, undispose, reissue). A second reversal of the same entry →
500 `ledger.invariant` (callers check finality first: SP4.2 `ledger.already_reversed` etc.).

### 4.4 Resolver, roles, control accounts (§5.5; ST2 / ST2b rulings)

- `AccountingRole` = the 34 roles of mock `engine/posting.ts` + the five of R1 = 39 (contract §5.1). `ROLE_FIT` = mock
  table verbatim (Expense also accepts sub-class `prepayment`, AC4) + the five new rows of §4.4a. The CIT control roles fit
  only tax sub-classes (§4.4a, review S1).
- **Resolution** (`PostingResolver.Resolve`, first match wins): `item` (key = item id) → `category` (key =
  expenseCategory, then assetClass) → `partyGroup` → `docType` → `default` with keys tried in order
  `whtForm`, `bankAccountId`, `outcome`, then keyless. A hit on a missing / non-postable account → 422
  `posting.invalid_rule` ("กฎบัญชี … ชี้ไปยังบัญชีที่ไม่มีหรือลงบัญชีไม่ได้"); no hit → 422 `posting.unresolved`.
  Result: `{ code, name, rule: "<level Thai>[ <key>]: <Role> → <code>", level, key? }`; the line stores `role`, `rule`,
  `rule_level`, `rule_key` as columns (nothing ever parses the Thai text — ST2b r8).
- **Rule save** (`RoleProblem`): account exists, postable, active (`posting.account_invalid`); class fits
  (`posting.class_mismatch`); an account whose `control_role` is set stands behind THAT role only
  (`posting.control_account`, ST2b M1).
- **Control roles** (`CONTROL_ROLES`, 23 roles = mock `mocks/records/posting-rules.ts` verbatim (20) + `PrepaidCit`,
  `CitPayable`, `CitExpense` (§4.4a)): default level only
  (`posting.control_level`); create of a keyed default refused while the keyless fall-through account OR the new account
  holds any posted line; update refused while the old OR the new account holds any posted line; delete of a keyed
  control default refused while its account holds any posted line (all `posting.control_in_use` 409). Free roles move at
  any level and apply to the next posting only.
- `BindBank` ships with SP4.2 (bank accounts); L4 builds none of it.
- **Bank binding** (`PostingRules.BindBank(bankAccountId, accountCode)`, called by SP4.2's bank-account create / update in
  the same transaction): runs `RoleProblem(Cash, account)` (closes the 09-settings open gap — the mock let a bank be
  created on 1130), then upserts the `default`-level `Cash` rule keyed by the bank account id. Not a route; no audit row of
  its own (the record command's audit covers it).
- **Item control accounts** (open-item tag rule, invariant 23): `ITEM_ROLES = {AR, AP, CustomerDeposit, VendorPrepayment}`;
  `ControlAccounts(company)` = for each item role the account of its keyless default rule ∪ accounts whose
  `control_role` is an item role.
- **`ControlExit(company, code, scope)`** = mock `controlExit` verbatim (scopes `inline` / `jv`): derived from the account's
  `control_role` ∪ every role a rule points at it ∪ its sub-class. Its Thai texts are the exits users see. SP4.1
  changes nothing in it: 1181 / 2155 are refused by their sub-classes `tax-asset` / `tax-liability` already. Two
  changes belong to the modules that build the exits, in the same change as the exit (a refusal never ships before
  its way out):
  (1) SP4.8, with its CIT poster (D-L1 ก): a line before the tax line, in BOTH scopes, for the role `CitExpense` →
  "ภาษีเงินได้นิติบุคคล ระบบลงจากหน้าภาษีเงินได้นิติบุคคล (ภ.ง.ด.50) เท่านั้น" (ADR-0013: booked once). Until then a JV on
  5600 stays allowed — it is the approved group-06 way to book CIT expense (`fixtures/coa.ts` 5600 comment;
  `cit-engine.test.ts` posts it). SP4.8 also refuses its year entry while 5600 holds a non-system posting dated in
  that year (exit: reverse the JV, SP4.2).
  (2) SP4.8 / SP4.11, with the opening-tax-payable clearing command (rulings 77 / 78: a direct payment with evidence,
  no back-filing): the tax line's text names that page.
- Every rule / category / dimension change applies to the NEXT posting only; nothing re-reads a stored line.

### 4.4a The five new roles (R1) and the D-L1 flip list

| Role | Default account (template) | `ROLE_FIT` | Control role | Posted by | Why |
|---|---|---|---|---|---|
| `PrepaidCit` | 1181 ภาษีเงินได้นิติบุคคลจ่ายล่วงหน้า (sub-class `tax-asset`, under 1100, `control_role = PrepaidCit`) | sub-class `tax-asset` only (fit by sub-class, as the mock's ROLE_FIT) (amended 2026-12-16, L2 review) | yes | SP4.8: ภ.ง.ด.51 payment (Dr); CIT year entry (Cr) | ADR-0013 d1–d2 |
| `CitPayable` | 2155 ภาษีเงินได้นิติบุคคลค้างจ่าย (sub-class `tax-liability`, under 2100, `control_role = CitPayable`) | sub-class `tax-liability` only (fit by sub-class, as the mock's ROLE_FIT) (amended 2026-12-16, L2 review) | yes | SP4.8: CIT year entry (Cr); ภ.ง.ด.50 payment (Dr) | ADR-0013 d2–d3 |
| `CitExpense` | 5600 ภาษีเงินได้นิติบุคคล (exists; class `income-tax`, sub-class `expense` and no `control_role`, both unchanged — an account `control_role` would refuse today's approved JV on 5600 through the mock resolver, `posting.ts:72`) | EXP | yes (`CONTROL_ROLES` membership: default level only, the rule frozen once 5600 holds postings) | SP4.8: CIT year entry (Dr) | ADR-0013 "booked once"; the JV refusal is SP4.8's `ControlExit` line (§4.4) |
| `VatPaymentRounding` | 4200 รายได้อื่น (exists) | REV (sales revenue or other income) | no | SP4.8: ภ.พ.30 payment, Cr `exact − paid` ∈ [0.00, 1.00) | ADR-0014 d2; the mock's `RoundingDifference` resolves to expense 5210, so it is not this role |
| `BonusExpense` | 5420 โบนัส (sub-class `payroll-expense`, under 5000; statutory mapping = 5400's: `pl-administrative-expenses`, `p50-sga-employee`) | EXP | no | SP4.7: a pay run's bonus lines | golden S-25 / S-25b assert `BonusExpense` Dr 90,000.00 apart from 5400 |

Statutory mapping of the new accounts (mock `DBD_BY_CODE` / `PL_BY_CODE`): 1181 → `bs-current-tax-asset` (as 1180);
2155 → `bs-income-tax-payable`; 5420 → as 5400. No `pnd50Box` on the two balance-sheet accounts.

The golden fixtures' `Bank` role label is not a role: it is the `Cash` rule keyed by the scenario's bank account
(`BindBank`); L9 resolves it to that account's code.

**CIT roles fit only tax sub-classes (review S1).** `PrepaidCit` fits only sub-class `tax-asset` and `CitPayable` only
`tax-liability`, so the D-L1 JV lock (which keys on the sub-class) cannot be bypassed by re-pointing the role to a fresh
account. L2 / L3 copy `ROLE_FIT` with this restriction.

**D-L1 flip list** — everything SP4.1 builds that depends on D-L1, built as the recommendation (ก, the system posts).
If Ham picks ข (user JV for all three entries) or ค (the system posts the two payments, the user books the year entry
by JV), this is the whole SP4.1 change, made before the first deploy of L1 (the template is a catalog row; no tenant
has ledger rows until a company exists):

| Item | ก (built) | ข or ค |
|---|---|---|
| `CONTROL_ROLES` | 23 | 20 (drop `PrepaidCit`, `CitPayable`, `CitExpense`) |
| 1181 / 2155 sub-class, `control_role` | `tax-asset` / `tax-liability`; set | `current-asset` / `current-liability` (a JV must reach them); none |
| The `CitExpense` line of `ControlExit` (SP4.8 adds it with its poster) | present once SP4.8 ships | never added |
| 1180 (`WhtReceivable`) | JV refused (as today) | the year entry CREDITS 1180 (WHT credited), so a JV must reach it: drop `WhtReceivable` from the jv list and move 1180 off `tax-asset`. This breaks the receipt tie 8b (L-F17) and the internal rule that a JV never touches a tax control account (rulings 77 / 78) |
| `IYearCloseGuard` registration (SP4.8) | CIT record of the year not booked → refuse the year close | none (nothing to check) |
| Roles in `AccountingRole` | all five | all five (no builder uses the three CIT roles; kept so the fixtures' role labels resolve) |

### 4.5 Chart of accounts (§5.4; AC2, AC7c rulings)

- Account = `code` (4–6 digits, unique per company), `name_th`, `name_en?`, `parent` (a header, same group), `postable`,
  `class` (12), `sub_class` (mock `SUB_CLASS_GROUP` keys), `control_role?` (template only; never from a body),
  `dbd_line?`, `pnd50_box?` (values per the DBD notice 2566, carried item 70 — R11), `dimension_rules jsonb`, `active`, `version`.
- **Used** = any `journal_lines` row of the company on the account (any source). Once used: code, class, sub-class,
  postable and the class of the parent are read-only (`account.in_use`); the name and statutory mapping stay editable.
- A controlled account (`ControlExit` in either scope) never changes class / sub-class, used or not (`account.controlled`).
- Code change while unused is refused while anything claims the code (`IAccountClaim` providers, §4.8): a posting rule
  (`account.mapped`), a bank account (`account.bank_bound`, SP4.2), a control role (`account.mapped`), a live schedule
  (`account.scheduled`, SP4.6). Sub-accounts follow a header's new code. On PUT (route 4) the frozen row answers a claimed
  code with 422 `record.invalid` + `fieldErrors.code` (the mock's text); `account.mapped` / `bank_bound` / `scheduled` are route 5's. SP4.2: the bank claim ships together with `BindBank`
  (the rules claim drops keyed default `Cash` rules, as the mock does).
- Parent / postable / group rules: mock `accountImpl.validate` verbatim (a postable account sits under a header; a header
  with children stays a header of its group; no cycle; a used account moves only under a header of its parent's class).
- **Deactivate** (refusal order, each with its exit, §7): claims → live children (`account.has_children`) → non-zero
  balance (`account.has_balance`, exit = `ControlExit` owner text or "โอนยอดออกด้วยสมุดรายวัน"). Being used alone is never
  a refusal.
- **Concurrency.** Invariant: under any interleaving, a used account never changes code / class / sub-class / postable,
  and is never deactivated while it has a non-zero balance (at that moment: a later reversal may still post onto an
  inactive account by design, §4.2). An account write (routes 4, 5) locks the row in a statement of its own
  (`SELECT 1 … FOR UPDATE`) and only then reads used / balance / claims / parent facts in a NEW statement (READ COMMITTED:
  a locking statement that waited still returns its pre-wait snapshot). A parent named by create / update is read
  `FOR SHARE`. `Post` reads its accounts `FOR SHARE` (`Preview` stays lock-free), so an account write and an in-flight
  posting serialize both ways. 40P01 → 409 `record.version_conflict` on both sides. Posting configuration: `Post` takes
  `pg_advisory_xact_lock_shared` on the posting-config key (the key rule / category writes take exclusive) in its own
  statement before it resolves; a rule / category write reads "posted" only after its exclusive lock. The year close (L5)
  takes it shared BEFORE the year lock. A caller that reverses then posts in one transaction (SP4.2 revise) takes it
  shared before the reversal. Row locks of one kind are taken `ORDER BY` their key.
- **Template**: `thai-sme` v1 = mock `fixtures/coa.ts` (8 headers + 61 postable accounts = 69 after L0 adds 1181, 2155,
  5420 — §4.4a; classes, sub-classes, control roles, statutory mapping) + mock `fixtures/posting-profiles.ts` minus the
  bank-keyed Cash rules (54 rules = 37 keyless defaults + 5 keyed + 12 category, after L0 adds the five keyless
  defaults of §4.4a) + `EXPENSE_CATEGORIES` (9) +
  dimension types `department` / `project` and their five values. Stored as ONE global catalog row (§4.9) synced by
  the migrator from `Catalog/ledger-template.thai-sme.v1.json`; a frontend vitest asserts the JSON equals the mock
  fixtures (parity gate, L1). Its `"sources"` field records "statutory lines: DBD notice 2566, carried item 70 pending
  evidence; version-stamped; manual check" (R11). The L1 worker re-counts from the mock after L0 and writes the counts it
  finds into §12 if they differ from 69 / 54 / 9 / 2 / 5 (a count is evidence, not a target).

### 4.6 Periods, locks, close / reopen, year close (§5.8; AC6 rulings)

- A period row = `(company, month 'YYYY-MM')`, `status open|closed`, `closed_at`, `closed_by`, `acknowledged`, `version`.
  A month without a row is open. Rows of a calendar year are created idempotently (`INSERT … ON CONFLICT DO NOTHING`)
  by `EnsureYear(company, y)`: at company creation (the business date's year), by `GET /periods?year=y`, and by
  close / reopen (routes 28 / 29, before their checks). Rows stay contiguous: with no rows, `EnsureYear` makes `y`; for
  `y` above the latest year it makes every missing year latest+1 … `y`, only while `y` ≤ business year + 1; for `y`
  below the first year it makes first−1 only, only for close / reopen (routes 28 / 29: a POST needing `period.close`,
  audited; a refused close rolls the rows back), and only while no row is closed; route 26 never makes a year below the
  first (amended 2026-12-17, L5 review B3: a read made 552 permanent open rows that blocked every close). A year it may
  not make stays without rows (route 26 answers its empty view; close / reopen of its months 404). It checks these
  bounds on an unlocked read and takes P only to insert. No entry may be dated before the first row (L5 review G1; task L5b, due before the first
  SP4.2 / SP4.8 poster): the kernel refuses every placement there (Strict, Late, AtDate, reversals) with 422
  `period.closed` naming the first month and the exit (a close of a first−1 month while nothing is closed makes that
  year; with no rows at all, route 26 makes the business year), except the opening balance posted `AtDate`
  (`SourceKind.Opening`, covered by the L-I30 call-site scan) and its `AtOriginalExempt` reversal. An opening balance
  dated before the first row carries no revenue / expense line (kernel backstop `ledger.invariant`; the SP4.11 wizard
  refuses it with a user text first); one dated inside the rows may (mid-year start, mock `opening.ts`), and that year's
  close sweeps it (L5b review B4). L5 refuses Strict there once any row is closed; L5b does the rest. Route 26 with no `year` asks for the year of the first open row, else latest+1, else the business year
  (amended 2026-12-17, L5 review B1: a year skipped by the old rule could never be closed). Posting never creates rows (mock: a month with no row is open and does not enter the close order).
- **Locks** (advisory, transaction-scoped; key = `hashtextextended(company_id::text || '|' || k, 0)`, `k` = `'Y'||year` or
  the month): the kernel takes `pg_advisory_xact_lock_shared` on the entry's year key, then its month key, before
  reading the period state; month close / reopen take the year key SHARED then the month key EXCLUSIVE; year close /
  reopen take the year key EXCLUSIVE. Every month / year close / reopen first takes the company chain key `k = 'P'`
  EXCLUSIVE: close(M+1) ∥ reopen(M) and year close(y+1) ∥ reopen(y) hold different year / month keys and would
  otherwise break the closed prefix; posters never take it. Order: posting-config (year close only, §4.5) → P → year →
  month (no lock cycle; amended 2026-12-17, L5 review). The kernel asserts its transaction is READ COMMITTED (or unspecified): the barrier depends on it (amended 2026-12-16, L2 review). A PG deadlock (`40P01`) maps to 409
  `record.version_conflict` (retry).
- **Close a month**: 404 `period.not_found` (malformed month or no row); 409 `period.already_closed`; 422 `period.order`
  if an earlier row is open (closed months are a prefix of the rows); checklist (§4.7) computed AFTER the lock:
  any blocking item with count > 0 → 422 `period.blocked` (title lists each item and its `href`); the request's
  `acknowledge` must equal the current warnings with count > 0 as a set of `code:count` (both empty is equal) else 422
  `period.warnings`; then `status = closed`, `closed_at = now`, `closed_by`, `acknowledged` = the warnings as they were
  (frozen). Audit `period.close` (before `{status:'open'}`, after `{status:'closed', acknowledged:['code:count']}`).
- **Reopen a month**: 409 `period.not_closed`; 422 `period.reason_required`; 422 `period.year_closed` if its year has a
  live close (exit: reopen the year); 422 `period.reopen_order` unless it is the latest closed row; then
  `status = open`, clear `closed_*` and `acknowledged`, append `period_reopens (at, reason, by)`. Audit `period.reopen`.
- **Close a year** `y` (calendar, ADR-0006): 404 `period.not_found` unless all twelve rows exist; 409
  `period.year_already_closed`; 422 `period.year_months_open` naming the first open month; 422 `period.year_not_ended`
  if `y-12-31` > business date; 422 `period.year_order` if an earlier year that has rows has no live close. Then build
  the closing entry from the balances of the year of every OTHER entry (year-close entries excluded):
  per revenue / expense account (group by class) with balance `v ≠ 0` a line of `−v` against the current-year account;
  `cr` (expenses closed) → Dr 3300 line, `dr` (revenue closed) → Cr 3300 line; net = dr − cr; if net ≠ 0 the transfer
  pair 3300 ↔ 3200. Rules (Thai) as mock `closingLines`. The current-year and retained accounts are the first postable
  accounts (by code) of sub-class `current-year` / `retained`. Post with `SourceKind.YearClose`, `Placement.YearClose`,
  date Dec 31; store `year_closes(net, entry_id, closed_*)`. Audit `period.year_close` `{id, net, lines}`.
- **Year-close guards** (`IYearCloseGuard`, §4.8): after the four checks above and before building the entry, every
  registered guard may refuse with 422 `period.blocked` (the existing code; title = the guard's Thai text, plus its
  `href`). SP4.8 registers one under D-L1 ก: "the CIT record of `y` is not booked" → href the CIT page. "Booked" =
  the year entry is posted, OR the computation is all zero and the record is booked with no entry (the kernel refuses
  an empty entry, §4.2, so a loss year with no prepaid CIT and no WHT must not wait for one). Its exit: book the CIT
  record (`AtDate` Dec 31 works while the year is open, D-L2), then close. SP4.8 must keep booking possible whenever
  the year is open (its own refusals each name their exit). SP4.1 registers none; a test guard proves the refusal and
  that nothing is written. Before it posts, the year close checks every account its entry uses (each swept account,
  and the first postable current-year and retained-earnings accounts by code, active or not): a missing or inactive one
  → 422 `period.blocked` naming the account and its exit (เปิดใช้งานบัญชี X ก่อน / add a postable account of that
  sub-class); `ledger.account_invalid` never reaches route 30 (amended 2026-12-17, L5 review B2).
- **Reopen a year**: 409 `period.year_not_closed`; 409 `filing.locked` if an `IYearReopenGuard` (SP4.8: ภ.พ.50 filed,
  TX3a ruling 7) refuses; 422 `period.reason_required`; 422 `period.year_order` if a later year is closed (it names
  the latest closed later year, the one that can be reopened; the mock names the earliest); a malformed year or one with
  no close → 409 `period.year_not_closed` (route 31 declares no 404); then
  `Reverse(entry, YearEnd)` and set `reopened_*`. A re-close creates a new row; the old one stays reversed. Audit
  `period.year_reopen`.
- **Fiscal-year lock for SP3** (`CompanySettings.fiscalYearLocked`, `company.fiscal_year_locked`): `IFiscalYearLock` =
  any `closed` period row of the company (mock `fiscalYearLocked`); L5 registers it in place of SP3's interim `false`.

### 4.7 Checklist registry

`ChecklistItem.code` is a closed union of six (contract). `IChecklistProvider { Code; Severity; Count(company, month);
Href(company, month) }`; the registry ALWAYS returns all six in the mock's order. A code with no registered provider
answers `count: 0` and `note: "ยังไม่เปิดใช้ (SP4.x)"` (the mock's `note` field — "a check that waits for a later
group"). Severity is the provider's: `depreciation_not_run` is the only blocking one (SP4.6). SP4.1 registers none; the
owners: `drafts_in_month` SP4.2, `unreconciled_bank_lines` SP4.5, `depreciation_not_run` + `schedules_not_run` SP4.6,
`filings_not_finalized` SP4.8, `ob_difference_open` SP4.11.

Ruling 44 ข (month-end VAT closing entry) adds NO checklist code: under D-L2 ก the entry lands on the tax month's last
day through `AtDate` whether or not the month was closed first, so nothing has to block the close. Only D-L2 ข ("a
month cannot close before its ภ.พ.30") would add a blocking code — a contract change then (ADR + version).

### 4.8 Extension points SP4.1 owns (later modules plug in; none reaches into ledger tables)

| Interface | Purpose | First implementer |
|---|---|---|
| `IAccountClaim` | names who holds an account code (code change / deactivate refusals) | SP4.1 (rules, control role); SP4.2 bank accounts; SP4.6 schedules |
| `IPlacementFloor` | a later earliest date for an entry touching an account | SP4.5 bank go-live |
| `IChecklistProvider` | §4.7 | SP4.2, 4.5, 4.6, 4.8, 4.11 |
| `IYearReopenGuard` | refuses a year reopen | SP4.8 (ภ.พ.50) |
| `IYearCloseGuard` | refuses a year close (422 `period.blocked`, text + href) | SP4.8 (CIT record of the year not booked, D-L1 ก) |
| `ICompanyInitializer` (`int Order`, `Task InitAsync(Guid companyId, CancellationToken)`) | writes a new company's starting rows inside the creating transaction and scope; run in `Order` | SP4.1 `LedgerCompanyInitializer` (Order 100, L1); SP4.2 `DocumentsCompanyInitializer` (Order 200, D1); SP4.4 WHT types later |
| `IPostingKeyDirectory` | validates `item` / `bankAccountId` keys of a rule | SP4.2 (items, bank accounts); until then those keys → `posting.key_invalid` |
| `IPostingPreviewBuilder` | builds the sample intent of a doc type for `/settings/posting/preview` | each type's module; no builder → 422 `posting.preview_type` |
| `IDimensionUsage` | "in use" for a dimension type / value (documents, schedule templates) | SP4.2, SP4.6 |
| `ICategoryUsage` | "in use" for an expense category (document lines, items) | SP4.2 (items), SP4.4 |
| `IWhtTypeDirectory` | whether a category's `defaultWhtType` names a WHT type of the company | SP4.4; until then any non-empty `defaultWhtType` is refused with the mock's field text (ไม่พบประเภทภาษีหัก ณ ที่จ่ายนี้) |

### 4.9 Database (SP3 §4.2 conventions: `uuid` ids, `numeric(18,2)` money, `timestamptz`, `date`)

| Table | Scope | Key columns |
|---|---|---|
| `ledger_templates` | global catalog (allow-list: "COA template, read-only reference") | `(code, version) PK`, `body jsonb`, `sha256 bytea` |
| `accounts` | tenant | `company_id`, `id`, `code text` (`UNIQUE (company_id, code)`), `name_th`, `name_en`, `parent_id NULL`, `postable`, `class`, `sub_class`, `control_role NULL`, `dbd_line NULL`, `pnd50_box NULL`, `dimension_rules jsonb NOT NULL DEFAULT '{}'`, `active`, `version` |
| `posting_rules` | tenant | `company_id`, `id`, `level`, `key text NULL`, `role`, `account_id`, `version`; `UNIQUE NULLS NOT DISTINCT (company_id, level, key, role)` |
| `expense_categories` | tenant | `company_id`, `code` (PK with company; immutable), `name_th`, `recoverable_vat`, `capex`, `asset_class NULL`, `default_wht_type NULL`, `parent_code NULL`, `active`, `version` (the account is the category-level Expense rule — one fact) |
| `dimension_types` | tenant | `company_id`, `key` (PK with company), `name_th` (`UNIQUE (company_id, name_th)`), `version` |
| `dimension_values` | tenant | `company_id`, `type_key`, `code`, `name_th`, `active`, `version`; PK `(company_id, type_key, code)` |
| `parties` (core; SP4.2 adds the master columns) | tenant | `company_id`, `id`, `kind ('customer'\|'vendor'\|'employee')`, `code`, `name`, `party_group NULL`, `active`, `version`; `UNIQUE (company_id, kind, code)` |
| `journal_entries` | tenant, append-only | `company_id`, `id`, `source_kind text NOT NULL CHECK (source_kind IN ('document','opening','year_close','settlement','bank_journal','filing','payroll_payment','test'))` (the §4.2 `SourceKind` member in snake_case), `source_id`, `seq int` (`UNIQUE (company_id, source_kind, source_id, seq)`), `kind text NOT NULL CHECK (kind IN ('original','reversal','correction'))` (the §4.2 member in lowercase), `date`, `posted_at`, `placement text NOT NULL CHECK (placement IN ('strict','late','at_date','year_close'))` (R4; server-side only — not in any contract view type), `line_count int NOT NULL` (the balance guard below; server-side only), `late bool` (`CHECK (NOT late OR placement = 'late')`: only a `Late` placement that moved the date sets it), `revision int NULL`, `reverses_entry_id NULL` (`UNIQUE` where not null) |
| `journal_lines` | tenant, append-only | `company_id`, `entry_id`, `line_no` (PK with entry), `account_id`, `account_code`, `account_name` (snapshot), `debit`, `credit` (`CHECK (debit >= 0 AND credit >= 0 AND (debit > 0) <> (credit > 0))`), `role NULL`, `rule text`, `rule_level NULL`, `rule_key NULL`, `party_id NULL`, `party_name NULL`, `open_item_id NULL`, `dimensions jsonb NOT NULL DEFAULT '{}'`, `source_line_id NULL`, `description NULL` |
| `periods` | tenant | `(company_id, month char(7)) PK`, `status`, `closed_at NULL`, `closed_by jsonb NULL`, `acknowledged jsonb NOT NULL DEFAULT '[]'`, `version` |
| `period_reopens` | tenant, append-only | `company_id`, `id`, `month`, `at`, `reason`, `by jsonb` |
| `year_closes` | tenant | `company_id`, `id`, `year int`, `date`, `net numeric(18,2)`, `entry_id`, `closed_at`, `closed_by jsonb`, `reopened_at NULL`, `reopen_reason NULL`, `reopened_by jsonb NULL`, `reversal_entry_id NULL`; `UNIQUE (company_id, year) WHERE reopened_at IS NULL` |

Indexes: `journal_lines (company_id, account_code, entry_id)`, `journal_entries (company_id, date)`,
`journal_entries (company_id, source_kind, source_id)`, `journal_lines (company_id, open_item_id) WHERE open_item_id IS NOT NULL`,
`journal_lines (company_id, party_id) WHERE party_id IS NOT NULL`.

Grants: `teas_app` holds SELECT only on `ledger_templates` (a catalog, like SP3's `permissions`).
Append-only: `journal_entries`, `journal_lines`, `period_reopens` get the SP3 `audit_log` treatment (BEFORE UPDATE OR
DELETE row trigger and BEFORE TRUNCATE statement trigger that raise; `teas_app` holds INSERT, SELECT only).
`year_closes`: UPDATE allowed only from `reopened_at IS NULL` to setting the four `reopen*` / `reversal_entry_id`
columns, all four set in ONE update (the trigger compares every other column and raises unless `reopened_at`,
`reopened_by`, `reopen_reason` and `reversal_entry_id` are all NOT NULL after it; a partial reopen is refused).

`journal_entries.line_count int NOT NULL CHECK (line_count >= 2 OR (line_count = 0 AND placement = 'year_close'))`:
the kernel writes the number of stored (merged) lines; an empty entry exists only as the year close (§4.2 step 5).
Balance and completeness at commit (L-I1, L-I2; amended 2026-12-16 after the L1 review: the first design checked only
the entry insert, so a later transaction could append lines to a committed entry, and a scope change before COMMIT
hid the lines from the check):

```sql
CREATE FUNCTION teas.journal_entry_balanced() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE e uuid; co uuid := NEW.company_id; want int; n int; dr numeric(18,2); cr numeric(18,2);
BEGIN
  IF TG_TABLE_NAME = 'journal_entries' THEN e := NEW.id; ELSE e := NEW.entry_id; END IF; -- a CASE naming both fails to plan
  IF NOT teas.is_system() AND teas.current_company() IS DISTINCT FROM co THEN
    RAISE EXCEPTION 'ledger.invariant: entry % committed outside its company scope', e;
  END IF;
  SELECT line_count INTO want FROM teas.journal_entries WHERE company_id = co AND id = e;
  SELECT count(*), coalesce(sum(debit),0), coalesce(sum(credit),0) INTO n, dr, cr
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
```
(The function names are SP3's scope helpers; use the repo's actual names if they differ.) A deferred trigger runs
under the GUC current AT COMMIT, not the inserting command's, and `TenantScope` disposal re-applies the outer scope
inside the transaction: so the check refuses an entry committed outside its own company (or system) scope instead of
trusting RLS to show its lines, and every writer COMMITS BEFORE disposing its scope (as `CompanyFactory` does). An
appended line (even a balanced pair) changes the count and is refused, so a stored entry never changes (L-I2). Never
`SET CONSTRAINTS … IMMEDIATE` on these triggers. Ceiling: one count / sum per line at commit, O(lines²) per entry,
fine for SME entries; if a very large entry is ever slow, dedupe per entry within the transaction.

### 4.10 Runtime security context (SP3 §4.3 extended)

| Process | DB role | GUCs | Reads | Writes | How each satisfies RLS |
|---|---|---|---|---|---|
| Migrator `migrate` | `teas_migrator` | none | `ledger_templates` | DDL; catalog upsert of `ledger_templates` (global) | global → unfiltered; NO tenant rows written by a migration (SP3 F5) |
| Company creation: route 36 (L8) and `CompanyFactory.CreateAsync` (tests) → `ICompanyInitializer`s in `Order` (`LedgerCompanyInitializer` first) | `teas_app` | `Enter(newCompanyId, userId)` — set BEFORE the `companies` insert (SP3 P8), the whole creation in ONE transaction | `users` (global, the admin's row), `ledger_templates` (global) | `companies`, `company_members`, `idempotency_records` (route 36 only), `audit_log`; the initializers' rows: `accounts`, `posting_rules`, `expense_categories`, `dimension_types`, `dimension_values`, `periods` (12 rows of the business date's year) | every insert carries `company_id` / `id` = the GUC → WITH CHECK passes; a test asserts the counts after creation (an initializer that ran before `Enter` would fail WITH CHECK, not no-op). The session's own active company (or none) plays no part: the request's scope is replaced by `Enter(newId, user)` for the command and restored on dispose |
| Migrator verb `seed-ledger --company <id> \| --all-missing` (operator; only for a company created before SP4.1 deployed: on staging, the two companies the superuser seed made, L-F19) | `teas_migrator` | `ForEachCompany` (SP3 §4.3): system read of `companies`, then per company `set_config('app.company_id', c, true)` in its own transaction | `accounts` count of the company | the same rows as the initializer, only if the company has 0 accounts | per-company GUC; prints and asserts the inserted counts; idempotent (a company with accounts is skipped) |
| Staging / CI seed (`deploy/db/seed-staging.sql`, `seed-ci.sql`, Postgres superuser) | — | — | — | — | DELETED by L8 (L-F19). A company is created only by route 36 |
| API request (any ledger route, any kernel call from a module) | `teas_app` | session company (SP3 `TenantScope.Enter`) | tenant tables of the company | as the route | `company_id = current_company()` |
| Job runner (SP4.6 scheduled postings later) | `teas_app` | `Enter(job.company_id)` | — | kernel writes | inside the job's company (SP3 §4.3) |

### 4.10a Company create (route 36, task L8; roadmap P1 task 3, decision D4)

Why a new idempotency path: `IdempotencyRunner` claims FIRST and needs `Enter(company, user)`, and
`idempotency_records.company_id` references `companies` — a company that does not exist yet can hold no claim, and a
client retry with a fresh `Guid.NewGuid()` would make a second company. So the company id is DERIVED from the request
and the `companies` primary key is the lock that orders duplicates:

```csharp
// Teas.App/Platform/Companies/CompanyCreate.cs (L8). key = Idempotency.ParseKey(header) (400 idempotency.key_required).
static Guid CompanyIdFor(Guid userId, Guid key) {            // same user + same key = same company, always
  Span<byte> h = stackalloc byte[32];
  SHA256.HashData([.. "teas.company.create\0"u8, .. userId.ToByteArray(), .. key.ToByteArray()], h);
  return new Guid(h[..16]);
}
// body bound and validated BEFORE any DB access (422 record.invalid + fieldErrors; 422 company.fiscal_year_unsupported)
var id = CompanyIdFor(user, key);
var hash = Idempotency.Hash(request, rawBody);              // request = "POST /companies"; as built (L8 review Q2): the bound body re-serialised, as POST /records/account — whitespace / order / unknown members replay, never a false key_reused
using (scope.Enter(id, user))                                 // replaces the session's scope (null or another company)
{
  await using var tx = await db.Database.BeginTransactionAsync(ct);
  // 1. the lock: a concurrent duplicate blocks here until the first commits, then inserts 0 rows
  var inserted = await Q.ExecAsync(db, "INSERT INTO teas.companies (id, name, tax_id, branch_code, address, vat_registered) "
      + "VALUES (@i, @n, @t, @b, @a, @v) ON CONFLICT (id) DO NOTHING", ct, …);
  if (inserted == 0) {                                         // replay branch: no write at all
    var row = /* SELECT request_hash, status_code, response FROM teas.idempotency_records
                 WHERE company_id = @i AND actor_id = @u AND key = @k */;
    if (row is null) {                                         // the 7-day cleanup (SP3 §4.3) deleted the row
      if (/* SELECT 1 FROM teas.company_members WHERE company_id = @i AND user_id = @u */) return (201, Json(new CreatedCompany(id)));
      throw new InvalidOperationException("company id collision");                    // 500; SHA-256 makes it impossible in practice
    }                                                          // past retention a different body is not detected (as on every route)
    if (row.RequestHash != hash) throw new TeasException("idempotency.key_reused");      // 422
    return Stored(row);                                        // the first 201 body, byte-identical
  }
  // 2. claim (the FK is satisfied now), 3. admin member, 4. initializers in Order, 5. audit, 6. response
  await claim(id, user, key, request, hash);                   // INSERT … status_code 0
  await factory.InsertMembersAndInitializeAsync(id, user, ct); // the code CompanyFactory.CreateAsync also runs (L-F18)
  await audit.Record("company.create", id, before: null, after: new { id, legalNameTh, taxId, branchCode, vatRegistered, template = "thai-sme@1" });
  var body = Json(new CreatedCompany(id));
  await storeResponse(id, user, key, 201, body);               // same UPDATE as IdempotencyRunner
  await tx.CommitAsync(ct);
  return (201, body);
}
```

- **Who may call** (decision **D4**, decided ก by Ham 2026-12-11): any signed-in user with a session (SP3 has no self-signup: every
  user was invited or bootstrapped); the caller becomes the company's admin member. `auth: session`, no permission code
  (a user with no company holds none), `rule: 'signed-in user'`, `agent: false`. A key-authenticated call is refused
  403 `agent.forbidden_action` before the body is read; its rejected audit row goes to the key's own company (a key
  always has one). A session call has no 403 path, so no rejected row needs a company.
- **Body** `CreateCompanyBody` (§5.1): `legalNameTh` (non-empty), `taxId` (valid 13-digit TIN, SP3 route 18's
  validator), `branchCode` (5 digits), `address` (non-empty), `vatRegistered` (boolean, required), `fiscalYearStartMonth`
  (1, else 422 `company.fiscal_year_unsupported`, ADR-0006), `template` (`'thai-sme'`, else 422 `record.invalid` on
  `template`). The same TIN in another company is NOT refused (refusing would tell a caller which TINs other tenants
  hold).
- **After 201** the session is unchanged. The client calls `POST /me/active-company {companyId}` (SP3 route, audited
  `company.switch`). The mock's six-step `POST /onboarding` stays mock-only until SP4.11 re-points the wizard; its
  steps map: identity / VAT / fiscal year / template → route 36; first bank account → SP4.2 `POST /records/bank-account`
  (SP4.2 task D2) after the switch; opening-balance cut-off → SP4.11; WHT types → SP4.4's initializer; settlement tolerance →
  SP4.2 task D1's initializer (see the conflict in §14 note).
- **Creator's rights (Ham ruling 2026-12-17, ก):** route 36 makes the creator `admin`, which holds no ledger right in
  the SP3 catalog; admin ≠ accountant is kept and the role model, the catalog and the frozen contracts do not change.
  Until SP4.11 the creator gets ledger rights by making a custom role that holds every right on the roles screen and
  moving onto it (`deploy/README.md` §6; the L7 e2e does the same through the API). SP4.11: before the pilot company
  goes live, the onboarding wizard creates this role for the creator and assigns it automatically.
- **Rate:** none today — SP3's limiter (`backend/src/Teas.Api/Program.cs:42–51`) covers only `/internal/v1/auth` and
  the machine routes. D4 ก sets no cap; if a cap is ever ruled, L8 adds it as a count of the caller's admin memberships
  checked in the same transaction (422 `company.limit`, a new code), not as a rate limit.

### 4.11 Agent rules (SP3 §4.6 as they apply here)

- Every ledger write route is `agent: false`: `/settings/*` writes → 403 `agent.forbidden_setting`; account writes,
  period close / reopen, year close / reopen → 403 `agent.forbidden_action` — all refused before the body is read
  (SP3 S10). Their permissions are AgentForbidden anyway (`ledger.coa.manage`, `ledger.posting.manage`,
  `ledger.period.close`, `ledger.period.reopen`; `settings.manage` for dimensions — SP3 §4.5), so no key can carry them.
- GET routes are `agent: true` (mock `AGENT_ALLOWED`: every GET outside `/connect`, `/oauth`, `/auth`); the agent's
  effective rights decide (a GET whose permission is AgentForbidden — `/settings/posting/rules`,
  `/settings/dimensions/account-rules` — is mapped `agent: false`, since no key can ever pass it).
- No MCP tool in SP4.1 (tools ship with descriptors, SP4.2+). The kernel itself has no actor: it posts for whichever
  command called it; the caller's agent checks happen before.
- Route 36 (company create) is `agent: false` (§4.10a).

## 5. Frozen contract — `frontend/src/contract/ledger.ts` (CONTRACT_VERSION `1.0`)

### 5.1 Types

Moved verbatim (names unchanged; the old modules `export * from '@/contract/ledger'`):
`JournalLinePreview`, `JournalEntryPreview`, `JournalPreview`, `ChecklistItem`, `PeriodMonth`, `YearCloseView`,
`PeriodsView` (`domain/types.ts`); `PostableAccount` (`lib/api/endpoints.ts`); `ACCOUNT_CLASSES`, `AccountClass`,
`AccountGroup`, `GROUP_OF`, `SUB_CLASS_GROUP`, `DBD_LINES`, `PND50_BOXES` (`records/accounts.ts`; the
`RecordDescriptor` stays there — UI metadata); `POSTING_LEVELS`, `PostingLevel`, `PostingRuleRow`, `PostingRulesView`,
`PostingPreviewRequest`, `PostingPreviewResult` (`records/posting-rules.ts`; `postingApi` stays); `DimensionRule`,
`DimensionValueRow`, `DimensionTypeRow`, `DimensionsView`, `AccountRuleRow` (`records/dimensions.ts`);
`ExpenseCategoryItem`, `ExpenseCategoriesView` (`records/expense-categories.ts`); `reportPermission`, `ReportKind`,
`ReportParamSpec`, `ReportColumn`, `ReportChip`, `ReportRow`, `TieOut`, `ReportModel` (`domain/reports.ts`; the tax /
catalogue types there stay for SP4.8).

Deltas from the mock (L0 makes the mock conform):

```ts
export type AccountingRole = 'AR' | 'AP' | 'Revenue' | 'SalesDiscount' | 'SalesReturn' | 'OutputVat' | 'InputVat'
  | 'InputVatUnclaimed' | 'WhtReceivable' | 'WhtPayable' | 'WhtExpense' | 'Pnd36VatPayable' | 'Cash' | 'CustomerDeposit'
  | 'VendorPrepayment' | 'Expense' | 'FixedAsset' | 'AccumulatedDepreciation' | 'DepreciationExpense' | 'DisposalGainLoss'
  | 'SalaryExpense' | 'PitPayable' | 'SsoPayable' | 'SsoExpense' | 'SalaryPayable' | 'EmployeePayable' | 'PayrollDeductionPayable'
  | 'BankFee' | 'RoundingDifference' | 'SmallWriteOff' | 'RetainedEarnings' | 'OpeningBalanceEquity' | 'VatPayable' | 'VatCarryForward'
  | 'PrepaidCit' | 'CitPayable' | 'CitExpense' | 'VatPaymentRounding' | 'BonusExpense';   // R1, §4.4a
export const ACCOUNTING_ROLES: readonly AccountingRole[];             // moved from mocks/engine/posting.ts (the engine imports it), 39 roles
export const CONTROL_ROLES: readonly AccountingRole[];                // moved from mocks/records/posting-rules.ts, 23 roles (§4.4a, D-L1 flip list)
export interface CreateCompanyBody { legalNameTh: string; taxId: string; branchCode: string; address: string;
  vatRegistered: boolean; fiscalYearStartMonth: number; template: 'thai-sme' }               // route 36, §4.10a — added by L8
export interface CreatedCompany { companyId: string }
export type ChecklistCode = ChecklistItem['code'];
// RecordRow typed for kind 'account' (master plan §2.7). A TYPE ALIAS, not an interface: it must stay assignable to the
// kit's `RecordRow` index signature (an interface is not).
export type AccountRow = { id: string; version: number; active: boolean; inUse: boolean; code: string; name: string; nameTh: string;
  nameEn?: string; parent?: string; postable: boolean; class: AccountClass; subClass: string;
  dbdLine?: (typeof DBD_LINES)[number]; pnd50Box?: (typeof PND50_BOXES)[number];
  /** server-built display text ("แผนก: บังคับ, …"); the structured rules are `AccountRuleRow` */ dimensionRules?: string };
export interface AccountBody { code: string; nameTh: string; nameEn?: string; parent?: string; postable?: boolean; class: AccountClass;
  subClass: string; dbdLine?: string; pnd50Box?: string }
export type UpdateAccountBody = AccountBody & { version: number };
export interface RecordActiveBody { active: boolean; version: number }      // shared with documents.ts record routes
export interface PostingRuleBody { level: PostingLevel; key?: string; role: AccountingRole; accountCode: string }
export interface UpdatePostingRuleBody { accountCode: string; version: number }
export interface ExpenseCategoryBody { code: string; nameTh: string; accountCode?: string; recoverableVat: boolean; capex?: boolean;
  assetClass?: string; defaultWhtType?: string; parent?: string; active?: boolean }
export type UpdateExpenseCategoryBody = Omit<ExpenseCategoryBody, 'code'> & { version: number };
export interface DimensionTypeBody { key: string; nameTh: string }
export interface UpdateDimensionTypeBody { nameTh: string; version: number }
export interface DimensionValueBody { code: string; nameTh: string }
export interface UpdateDimensionValueBody { nameTh?: string; active?: boolean; version: number }
export interface AccountRulesBody { rules: Record<string, DimensionRule>; version: number }
export interface ClosePeriodBody { acknowledge: { code: ChecklistCode; count: number }[] }
export interface ReasonBody { reason: string }
export interface TbQuery { asOf?: IsoDate; dimension?: string /* type:value */; includeZero?: 'true'; groupBy?: string }
export interface GlQuery { account: string; from?: IsoDate; to?: IsoDate; party?: string /* party id */; dimension?: string }
export interface GjQuery { from?: IsoDate; to?: IsoDate; account?: string /* code prefix */; source?: string /* doc type | BANK | STL | YC | form */ }
```
`PostingRulesView.roles[].role` narrows to `AccountingRole`. `PostingRuleRow.id` stays `level|key|role` (opaque to the
frontend; URL-encoded in paths). `AccountRow.id` is opaque: the backend sends the account uuid, the mock keeps the code;
everything else on the wire names an account by `code` (rules, lines, `account-rules/{code}`).

### 5.2 Error codes (SP3 registry; status)

`ledger.account_invalid` 422 · `ledger.control_account` 422 · `ledger.party_invalid` 422 · `ledger.invariant` 500 (new;
builder bug, never user input) · `ledger.account_not_found` 404 · `posting.account_invalid` 422 ·
`posting.class_mismatch` 422 · `posting.control_account` 422 · `posting.control_level` 422 · `posting.control_in_use` 409 ·
`posting.key_invalid` 422 · `posting.duplicate` 422 · `posting.default_required` 409 · `posting.category_rule` 409 ·
`posting.rule_not_found` 404 · `posting.preview_type` 422 · `posting.unresolved` 422 · `posting.invalid_rule` 422 ·
`account.in_use` 422 · `account.controlled` 422 · `account.mapped` 409 · `account.bank_bound` 409 · `account.scheduled` 409 ·
`account.has_children` 409 · `account.has_balance` 409 · `category.not_found` 404 · `category.in_use` 409 ·
`category.cycle` 422 · `dimension.not_found` 404 · `dimension.duplicate` 422 · `dimension.max_types` 422 ·
`dimension.in_use` 409 · `dimension.rule_invalid` 422 · `period.not_found` 404 · `period.invalid` 422 ·
`period.already_closed` 409 · `period.order` 422 · `period.blocked` 422 · `period.warnings` 422 · `period.not_closed` 409 ·
`period.reason_required` 422 · `period.reopen_order` 422 · `period.closed` 422 · `period.year_closed` 422 ·
`period.year_already_closed` 409 (new, split from `period.year_closed`, L-F7) · `period.year_months_open` 422 ·
`period.year_not_ended` 422 · `period.year_order` 422 · `period.year_not_closed` 409 · `filing.locked` 409 (raised by
SP4.8's guard) · `report.not_built` 404 · `report.bad_param` 422 · `party.not_found` 404. Reused from SP3: `record.*`,
`auth.forbidden`, `agent.*`, `idempotency.key_required` 400, `idempotency.key_reused` 422,
`company.fiscal_year_unsupported` 422 (route 36). `period.blocked` 422 also answers a refusing `IYearCloseGuard`
(route 30). No new code unless D4 adds a cap (`company.limit` 422).

### 5.3 Routes (`ROUTES`; BFF `/bff/v1` + path → API `/internal/v1` + path)

| # | Method · path | Auth | Permission | Agent | Idem / conc. | Request → response | Errors (besides 401 / 403 / rate) | Audit | Task |
|---|---|---|---|---|---|---|---|---|---|
| 1 | GET `/records/account?q&active&limit&cursor` | session | `ledger.read` | yes | — | → `Page<AccountRow>` (sorted by code, numeric) | — | — | L3 |
| 2 | GET `/records/account/{id}` | session | `ledger.read` | yes | — | → `AccountRow` | record.not_found | — | L3 |
| 3 | POST `/records/account` | session | `ledger.coa.manage` | no | required / — | `AccountBody` → `AccountRow` (201) | record.invalid (+fieldErrors) | `record.account.create` | L3 |
| 4 | PUT `/records/account/{id}` | session | `ledger.coa.manage` | no | — / version-body | `UpdateAccountBody` → `AccountRow` | record.not_found, version_conflict, record.invalid, account.in_use, account.controlled | `record.account.update` | L3 |
| 5 | POST `/records/account/{id}/active` | session | `ledger.coa.manage` | no | — / version-body | `RecordActiveBody` → `AccountRow` (already there: no write, no audit) | not_found, version_conflict, account.mapped, account.bank_bound, account.scheduled, account.has_children, account.has_balance | `record.account.activate` / `.deactivate` | L3 |
| 6 | GET `/accounting/journal-accounts?for=JV\|OB` | session | `doc.JV.create` (`for=OB`: `doc.OB.create`) | yes | — | → `PostableAccount[]` (JV: postable, active, not `ControlExit(jv)`; OB: postable, active, sub-class ≠ `opening` / `current-year`) | — | — | L3 |
| 7 | GET `/finance/postable-accounts` | session | `bank.reconcile` | yes | — | → `PostableAccount[]` (postable, active, not `ControlExit(inline)`) | — | — | L3 |
| 8 | GET `/settings/posting/rules` | session | `ledger.posting.manage` | no | — | → `PostingRulesView` (`roles[].accountCodes` = the accounts `RoleProblem` accepts) | — | — | L4 |
| 9 | POST `/settings/posting/rules` | session | `ledger.posting.manage` | no | — | `PostingRuleBody` → `PostingRuleRow` (201) | record.invalid, key_invalid, account_invalid, class_mismatch, control_account, control_level, control_in_use, duplicate | `posting.rule.create` | L4 |
| 10 | PUT `/settings/posting/rules/{id}` | session | `ledger.posting.manage` | no | — / version-body | `UpdatePostingRuleBody` → `PostingRuleRow` (same account: no write) | rule_not_found, version_conflict, account_invalid, class_mismatch, control_account, control_in_use | `posting.rule.update` | L4 |
| 11 | DELETE `/settings/posting/rules/{id}?version=` | session | `ledger.posting.manage` | no | — / version-query | → `{ok:true}` | rule_not_found, version_conflict, default_required, control_in_use, category_rule | `posting.rule.delete` | L4 |
| 12 | POST `/settings/posting/preview` | session | `ledger.posting.manage` | no | — | `PostingPreviewRequest` → `PostingPreviewResult` (writes nothing; winners from the resolver trace) | preview_type | — | L4 (answers from SP4.3 / 4.4 builders) |
| 13 | GET `/settings/expense-categories` | session | any member | yes | — | → `ExpenseCategoriesView` (`assetClasses` = keys of category-level FixedAsset rules) | — | — | L4 |
| 14 | POST `/settings/expense-categories` | session | `ledger.posting.manage` | no | — | `ExpenseCategoryBody` → `ExpenseCategoryItem` (201) | record.invalid, posting.account_invalid / class_mismatch / control_account, category.cycle | `category.create` | L4 |
| 15 | PUT `/settings/expense-categories/{code}` | session | `ledger.posting.manage` | no | — / version-body | `UpdateExpenseCategoryBody` → `ExpenseCategoryItem` | category.not_found, version_conflict, record.invalid, posting.*, category.cycle | `category.update` | L4 |
| 16 | DELETE `/settings/expense-categories/{code}?version=` | session | `ledger.posting.manage` | no | — / version-query | → `{ok:true}` | not_found, version_conflict, category.in_use | `category.delete` | L4 |
| 17 | GET `/settings/dimensions` | session | any member | yes | — | → `DimensionsView` (`maxTypes: 4`) | — | — | L4 |
| 18 | POST `/settings/dimensions` | session | `settings.manage` | no | — | `DimensionTypeBody` → `DimensionTypeRow` (201) | record.invalid, duplicate, max_types | `dimension.type.create` | L4 |
| 19 | PUT `/settings/dimensions/{key}` | session | `settings.manage` | no | — / version-body | `UpdateDimensionTypeBody` → `DimensionTypeRow` | not_found, version_conflict, record.invalid, duplicate | `dimension.type.update` | L4 |
| 20 | DELETE `/settings/dimensions/{key}?version=` | session | `settings.manage` | no | — / version-query | → `{ok:true}` (its account rules go with it, kept in the audit `before`) | not_found, version_conflict, in_use | `dimension.type.delete` | L4 |
| 21 | POST `/settings/dimensions/{key}/values` | session | `settings.manage` | no | — | `DimensionValueBody` → `DimensionValueRow` (201) | not_found, record.invalid | `dimension.value.create` | L4 |
| 22 | PUT `/settings/dimensions/{key}/values/{code}` | session | `settings.manage` | no | — / version-body | `UpdateDimensionValueBody` → `DimensionValueRow` | not_found, version_conflict, record.invalid | `dimension.value.update` | L4 |
| 23 | DELETE `/settings/dimensions/{key}/values/{code}?version=` | session | `settings.manage` | no | — / version-query | → `{ok:true}` | not_found, version_conflict, in_use | `dimension.value.delete` | L4 |
| 24 | GET `/settings/dimensions/account-rules` | session | `settings.manage` | no | — | → `{items: AccountRuleRow[]}` (postable, active accounts) | — | — | L4 |
| 25 | PUT `/settings/dimensions/account-rules/{code}` | session | `settings.manage` | no | — / version-body (the account's `version`) | `AccountRulesBody` → `AccountRuleRow` (`optional` = no rule stored) | rule_invalid, version_conflict | `dimension.rules.update` | L4 |
| 26 | GET `/periods?year=` | session | `ledger.read` | yes | — | → `PeriodsView` (default year = year of the first open row) | — | — | L5 |
| 27 | GET `/periods/checklist?month=` | session | `ledger.read` | yes | — | → `{items: ChecklistItem[]}` (all six) | period.invalid | — | L5 |
| 28 | POST `/periods/{month}/close` | session | `ledger.period.close` | no | — / none (row lock, §4.6) | `ClosePeriodBody` → `PeriodsView` | not_found, already_closed, order, blocked, warnings | `period.close` | L5 |
| 29 | POST `/periods/{month}/reopen` | session | `ledger.period.reopen` | no | — / none (row lock) | `ReasonBody` → `PeriodsView` | not_found, not_closed, reason_required, year_closed, reopen_order | `period.reopen` | L5 |
| 30 | POST `/periods/year/{year}/close` | session | `ledger.period.close` | no | — / none (year lock) | `{}` → `PeriodsView` | not_found, year_already_closed, year_months_open, year_not_ended, year_order, blocked (an `IYearCloseGuard`) | `period.year_close` | L5 |
| 31 | POST `/periods/year/{year}/reopen` | session | `ledger.period.reopen` | no | — / none (year lock) | `ReasonBody` → `PeriodsView` | year_not_closed, filing.locked, reason_required, year_order | `period.year_reopen` | L5 |
| 32 | GET `/reports/trial-balance` | session | `report.read` | yes | — | `TbQuery` → `ReportModel` | report.bad_param | — | L6 |
| 33 | GET `/reports/general-ledger` | session | `report.read` | yes | — | `GlQuery` → `ReportModel` | bad_param, ledger.account_not_found, party.not_found | — | L6 |
| 34 | GET `/reports/general-journal` | session | `ledger.read` | yes | — | `GjQuery` → `ReportModel` | bad_param | — | L6 |
| 35 | GET `/reports/{trial-balance\|general-ledger\|general-journal}/export` | session | as 32–34 | yes | — | same query → `text/csv; charset=utf-8` (BOM, CRLF, headers in the `locale` cookie's language, formula cells prefixed `'`, plain negative money kept) | as 32–34 | — | L6 |
| 36 | POST `/companies` | session | none — `rule: 'signed-in user'` (D4) | no | required (company id derived from user + key, §4.10a) / — | `CreateCompanyBody` → `CreatedCompany` (201; a replay returns the first body) | record.invalid (+fieldErrors), company.fiscal_year_unsupported, idempotency.key_required, idempotency.key_reused | `company.create` (in the NEW company) | L8 |

`/reports/{kind}` for any other kind stays on MSW (SP4.9); the real API answers it 404 `report.not_built`.

Route 36 lives in `ledger.ts` because `platform.ts` is frozen (SP3; a new route there = ADR + version) and the
ledger template is what a new company is made of; SP4.11's wizard calls it.

Routes 28–31 carry no `version` (a deliberate exception to master plan §2.5 "every mutable resource carries
`version`", as in the approved mock): they are state-guarded commands taken under the exclusive period / year lock of
§4.6, so a second caller sees the new state and gets its own conflict answer (`period.already_closed`,
`period.not_closed`, `period.year_already_closed`, `period.year_not_closed`, `period.reopen_order`) — never a lost update.
The `periods.version` column exists for the server only.

Route 12 is a read-only POST (a computation, nothing stored): SP3's audit-coverage test ("every non-GET route declares
an audit command") gets a named allow-list of read-only POSTs in L4 — this route, and SP4.2's `compute` /
`numbering/preview` — each with a test that the route writes no row anywhere (row counts of every tenant table before =
after).

### 5.4 Permissions (no additions — SP3 catalog)

`ledger.read`, `ledger.coa.manage`, `ledger.posting.manage`, `ledger.period.close`, `ledger.period.reopen`,
`settings.manage`, `report.read`, `bank.reconcile`, `doc.JV.create`, `doc.OB.create`. System role templates unchanged
(accountant holds all ledger codes; admin holds `settings.manage` — so dimensions are the admin's, as approved in ST2).

## 6. Invariants — each a named test; owner = the module whose code keeps it true

Ledger-owned (SP4.1 builds them as property tests over the kernel; later modules add their sources to the same suite):

| # | Invariant (mock `checkInvariants` #) | Test (task) |
|---|---|---|
| L-I1 | Every entry: Σ debit = Σ credit in satang; each amount ≥ 0, 2 dp, one side per line; every account exists in the entry's company and is postable (#1) — app check + the deferred DB trigger | `KernelBalanceTests` incl. a raw `INSERT` that bypasses the app and fails at COMMIT (L2) |
| L-I2 | A stored entry is never updated or deleted (UPDATE / DELETE / TRUNCATE raise as `teas_app` and `teas_migrator`); a correction is reversal + new entry | `JournalAppendOnlyTests` (L1) |
| L-I3 | A reversal is the exact mirror of its original (same lines, sides swapped, rule + " (กลับรายการ)"), same source, one per original | `ReversalMirrorTests` (L2) |
| L-I7 | Every entry has `posted_at`; an entry dated in a closed month was posted at or before that month's `closed_at` — except entries whose stored `placement ∈ {at_date, year_close}` (#7, AC6 carry; R4). Keyed on the stored placement, never on `source_kind` | `ClosedPeriodPostingTests` incl. a barrier race close ∥ issue (L2, L5) |
| L-I30 | `placement = at_date` comes only from the three allow-listed callers of §4.3 and never lands in a closed year | architecture test on `Placement.AtDate` call sites (L2) + `PlacementTests` |
| L-I31 | Route 36: one company per (user, key); the new company holds exactly the template counts (§12), one active admin member (the caller), one `company.create` audit row, one idempotency row with status 201; a replay or a parallel duplicate writes nothing; a failure in any initializer leaves no `companies` row | `CompanyCreateTests` (L8), incl. a 2-way barrier race on one key |
| L-I8 | Placement: `Strict` never writes into a closed month or year; `Late` lands on `FirstOpenDate` (or a floor) with `late = true`; no `Late` / `AtDate` entry lands in a closed year | `PlacementTests` (L2) |
| L-I22 | A line naming a party carries `party_id` of a party of the same company (#22) | `PartyLineTests` (L2) |
| L-I23 | A line on an item control account (by role, L-F6) carries `party_id` and `open_item_id` (#23 shape); the fit of the item's type is the owner module's test | `OpenItemTagTests` (L2) |
| L-I25 | A dimension tag on a stored line names a type AND a value of that company, active or not (#25); account rules are NOT judged on stored lines | `DimensionTagTests` (L4) |
| L-I26 | every stored `source_line_id` s has `AccountBySourceLine[s]` = the account of its stored line (one resolution); a merge keeps the first line's `source_line_id` (mock parity) (amended 2026-12-16, L2 review) | `PostedAccountTests` (L2; SP4.4 adds "issued purchase line has `postedAccount`") |
| L-I19 | Year close (#19): one live per company-year; dated Dec 31; its twelve months closed; per-account line = −(that account's year balance from the other entries); nothing else swept; 3200 line = Σ revenue − Σ expense = stored `net`; afterwards every revenue / expense account and 3300 is 0 for the year; a reopened one has exactly its mirror on Dec 31 | `YearCloseInvariantTests` with single-fault tampers (L5) |
| L-I27 | Closed months are a prefix of the company's period rows; `acknowledged` equals the warnings at close | `PeriodOrderTests` (L5) |
| L-I28 | TB: Σ debit column = Σ credit column computed separately, diff never forced (tie-out shows a corruption); GL closing (unfiltered) = TB of the account | `TbGlTieTests` (L6) |
| L-I29 | Changing a posting rule, category, dimension rule, account name or party name after posting leaves every stored line and every TB / GL / GJ figure unchanged | `FrozenAfterPostingTests` (L4, L6) |

Owned elsewhere, built on this kernel (listed so the owners inherit them; the harness `LedgerProperties` exposes
`GlBySource`, `ControlAccounts`, `TaggedBalance(openItemId)`):

| Mock # | Invariant | Owner |
|---|---|---|
| 2, 3 | outstanding = total − Σ active credit notes + Σ debit notes − Σ settlements; status from settlements | SP4.2 (engine) + SP4.3 / 4.4 / 4.5 |
| 4, 4b, 4c, 4e, 24 | control account (by role) = Σ open items of its kind, per party; tagged balance of an item = its stored balance | SP4.3 (AR), SP4.4 (AP, EmployeePayable), SP4.5 (deposits / prepayments), SP4.11 (OB items) |
| 4d | input VAT per claim period | SP4.4 |
| 5, 6, 12, numbering, look | conversions; links same company + journal presence; approval; gap-free series; seller / look snapshot | SP4.2 |
| 8, 8b, 13, 14 | receipts / vouchers, WHT receivable (8b minus the CIT year entries' credits, L-F17), bank reconciliation, settlement records | SP4.3 / 4.4 / 4.5; SP4.8 for the 8b amendment |
| 9, 10, 11, 11b | billing statements, notes, WT, paid-up records | SP4.3 / 4.4 |
| 15 | JV: no controlled account, journal = lines, reversal mirror, accrual pair nets to zero | SP4.2 (D7) — the kernel's `ManualScope.Jv` check is L-I's |
| 16, 17, 18, 20, 21 | OB, schedules, assets, filings, payroll | SP4.11, 4.6, 4.6, 4.8, 4.7 |

**Money invariants from the 2026-12 rulings** (each owner turns its row into a named property test over this kernel;
amounts in satang; "stored" = frozen on the document at issue, never recomputed — L-F20). Every entry below also
satisfies L-I1 (Σ Dr = Σ Cr).

| # | Invariant | Owner | Source |
|---|---|---|---|
| M-1 | Per document and tax code: the `OutputVat` credit of its entry = the `VAT_r` STORED on the document = `round_half_away_from_zero(Σ base_r × r, 2)` computed once at issue (exclusive prices: line net = the line amount rounded after line discount); Dr AR = document total = Σ line net + Σ `VAT_r`; with VAT-inclusive prices `VAT_r = round_half_away_from_zero(gross_r × r / (1 + r), 2)` (`gross_r` = Σ rounded line gross after discount), `base_r = gross_r − VAT_r`, and Dr AR = document total = Σ `gross_r`; Σ display line VAT = `VAT_r` | SP4.3 | ADR-0014 d1 |
| M-2 | A CN / DN's VAT leg per code = the note's STORED per-code VAT (from stored figures of the invoice and its live notes); the cumulative CN VAT per code ≤ the invoice's `VAT_r` + live DN VAT; nothing re-derives a note after issue | SP4.3 (+ SP4.4 mirror) | ADR-0014 d1, ADR-0011 |
| M-3 | ภ.พ.30 payment: Dr `VatPayable` = the exact tax due = Cr bank (paid) + Cr `VatPaymentRounding` (exact − paid); for a ภ.พ.30 paid ∈ {exact, whole-baht truncation of exact} so 0.00 ≤ rounding < 1.00; for every other return paid = exact and there is no rounding leg | SP4.8 + SP4.5 | ADR-0014 d2 |
| M-4 | Deposit that forms part of the price: Σ `OutputVat` on its deposits + `OutputVat` on the final invoice = the VAT on the full price, to the satang; `CustomerDeposit` carries the NET deposit (ex VAT) and the final invoice clears it exactly (Dr `CustomerDeposit` = the deposit's stored net); cash received = Σ deposits gross + the invoice's AR. Returnable-container and qualifying rent deposits: no VAT leg | SP4.3 / SP4.5 | ADR-0012 d1 |
| M-5 | Vendor advance that is consideration: WHT on the advance + WHT on the rest = WHT on the full consideration (same income type and rate); `VendorPrepayment` carries the GROSS advance and is cleared exactly on application; AP of the bill clears exactly; cash paid = gross − WHT on each payment | SP4.4 / SP4.5 | ADR-0012 d2 |
| M-6 | Netting with WHT: Dr AP cleared + Dr `WhtReceivable` = Cr AR cleared + Cr `WhtPayable`; each party's open items clear by exactly the netted amounts | SP4.5 | ADR-0012 d3 |
| M-7 | CIT year entry of year y (at most one live per company-year): Dr `CitExpense` = CIT of y = Cr `PrepaidCit` applied + Cr `WhtReceivable` credited + Cr `CitPayable`, with the `CitPayable` credit = max(0, CIT − prepaid of y − WHT credited). When CIT ≥ prepaid + WHT: after the ภ.ง.ด.50 is paid, the `PrepaidCit` and `CitPayable` lines tagged with year y's CIT record (`open_item_id`) net to 0. When prepaid + WHT > CIT (overpayment; ADR-0013 leaves refund vs carry-over to SP4.8): `CitPayable` of y is 0 and the unused amount stays on `PrepaidCit` (a current tax asset) tagged y until SP4.8 settles it — no role beyond the five of R1 is needed; a treatment that needs another role must be raised before the ledger freeze (a role added later = ADR + version). GL(`CitExpense`, y) = that entry's debit once SP4.8's `ControlExit` line is live (booked once). A year whose figures are all zero books the CIT record with NO entry (the kernel refuses an empty entry, §4.2) | SP4.8 | ADR-0013 |
| M-8 | A payment's cash leg is a stored figure of the payment: re-posting its tax legs (correction, reissue, a rule change) never changes Σ `Cash` on its live entries; a re-derivation that would change it is refused, not posted | SP4.4 / SP4.5 | freeze-at-issue (L-F20) |
| M-9 | Control accounts tie out by role (L-F6): AR, AP, `EmployeePayable`, `CustomerDeposit`, `VendorPrepayment` = Σ open items per party (mock #4…); `PrepaidCit` / `CitPayable` = Σ per CIT year; a ภ.พ.30's `VatPayable` credit (its VAT closing entry) = the `VatPayable` debit of its payment (exact amount, M-3) | SP4.3 / 4.4 / 4.5 / 4.8 | SP0 §5.2, ADR-0013, ADR-0014 |

## 7. Guards and their exits

| Guard | State when it fires | Exit in the app (no DBA) |
|---|---|---|
| `period.closed` | issue / date move into a closed month | change the date to `FirstOpenDate` or later (named in the message); or reopen the month (`ledger.period.reopen` + reason) |
| `period.year_closed` | posting / correcting / reversing into a closed year | reopen the year (`ledger.period.reopen` + reason), then reopen the month |
| `filing.locked` on year reopen | ภ.พ.50 of the year finalized (SP4.8) | none in the app — **accepted dead-end, TX3a ruling 7** (amended return out of system, §1.4); the year's documents stay correctable only by later-period entries |
| `ledger.control_account` | a JV / inline line on an account a document or screen owns | the message names the owner: RC / PV / bank line / asset register / opening balances / payroll run / year close / tax payment; an opening tax payable: the direct payment with evidence (rulings 77 / 78; SP4.8 / SP4.11) |
| `ledger.control_account` on 1181 / 2155 (D-L1 ก; 5600 too once SP4.8 adds its `ControlExit` line) | a JV or bank-line line on the CIT accounts | the SP4.8 CIT page (ภ.ง.ด.51 payment, year entry, ภ.ง.ด.50 payment). Before SP4.8 ships there is NO in-app path: a CIT balance from before go-live comes in through the opening balance (`AtDate`, SP4.11); a ภ.ง.ด.51 paid after go-live waits as an unmatched bank line. **Scheduling constraint** for the roadmap: SP4.8 live before the pilot company's first ภ.ง.ด.51 due date after its cut-off (D5) |
| `period.blocked` on year close (`IYearCloseGuard`, SP4.8) | the CIT record of the year is not booked | book it from the CIT page (an all-zero year books with no entry) (`AtDate` Dec 31 posts into a closed December of an open year, D-L2), then close the year |
| `period.year_closed` on the CIT year entry or a ภ.พ.30 VAT closing entry | the year closed before the entry was posted (possible only for a year closed before SP4.8's guard existed, or under D-L2 ข / ค) | reopen the year (`ledger.period.reopen` + reason) — refused only once that year's ภ.ง.ด.50 is finalized (`filing.locked`, accepted dead-end, TX3a ruling 7), and SP4.8 refuses to finalize a ภ.ง.ด.50 whose year entry is missing, so that state cannot be reached in-app |
| `idempotency.key_reused` (route 36) | the same key was sent with another body | send a new key (a new company) — the first company stays; the user may ignore it (no delete in v1) |
| `company.fiscal_year_unsupported` (route 36) | start month ≠ 1 | pick January (ADR-0006) |
| `ledger.account_invalid` | unknown, header or inactive account | pick a postable active account, or reactivate it (route 5) |
| `posting.unresolved` | no rule for a role | add a rule (route 9); every role except FixedAsset / AccumulatedDepreciation has a keyless default from the template and it can never be deleted; a capex category needs its asset class rule |
| `posting.invalid_rule` / `posting.class_mismatch` (kernel) | the rule's account became unusable / no longer fits | re-point the rule (route 10) or fix the account while unused (route 4) |
| `posting.control_level` | a control role at a non-default level | set it at the company default |
| `posting.control_in_use` | the account of a control role holds posted lines | the role → account binding is permanent once posted (ST2b ruling 1; readers resolve control accounts by role). What stays free: rename the account, change its statutory mapping (route 4). The mock's exit text "move with a JV" is false (a JV refuses control accounts) and is replaced by this text (mock text in L0, API in L4) |
| `posting.default_required` / `posting.category_rule` | delete of a role's default / a category's rule | edit the account instead (route 10 / 15) |
| `account.in_use` | change of code / class / sub-class / postable / parent class of a used account | rename and remap stay free; else create a new account and move the balance by JV (non-controlled) or by the owning document |
| `account.controlled` | reclassify a controlled account | create a new account (a controlled account's class never moves) |
| `account.mapped` / `account.bank_bound` / `account.scheduled` | the code is claimed | re-point the rule (ตั้งค่า → การลงบัญชี) / re-bind the bank account (การเงิน → บัญชีธนาคาร) / stop the schedule (SP4.6) |
| `account.has_children` | live sub-accounts | deactivate or move them first |
| `account.has_balance` | non-zero balance | empty it through its owner (controlled) or a JV |
| `category.in_use` / `dimension.in_use` | referenced by documents, items, lines or templates | deactivate instead (category `active: false`; dimension value `active: false`) |
| `dimension.max_types` | four types exist | delete an unused type; a type in use cannot go — four is the charter's cap (§5.6) |
| `period.order` / `period.reopen_order` | closing out of order / reopening an earlier month | close the earlier month first / reopen the later month first |
| `period.blocked` | a blocking checklist item | the item's `href` (e.g. run depreciation) |
| `period.warnings` | the warnings changed since the user looked | reload the checklist and acknowledge again |
| `period.year_order` | close with an earlier year open / reopen with a later year closed | close / reopen that year first |
| `period.year_months_open` / `period.year_not_ended` | precondition | close the months / wait for Dec 31 |
| `company.fiscal_year_locked` (SP3 route 18) | a closed period exists | reopen the periods back to the first (reopen order; a closed year first) — only while no ภ.พ.50 blocks it |

## 8. Freeze at posting / close (never re-derived)

| Field | Frozen at | Source data it shields | Test (change the source after → stored value and every reader unchanged) |
|---|---|---|---|
| `journal_lines.account_code`, `account_name` | posting | account rename / code change before use | `FrozenAfterPostingTests` (TB rows show the LIVE account name — a label, not a figure; the GJ / GL line text keeps the stored one) |
| `journal_lines.role`, `rule`, `rule_level`, `rule_key` | posting | posting rules, categories | re-point the rule → old lines unchanged, next posting uses the new account |
| `journal_lines.party_id`, `party_name` | posting | party master (rename) | rename → GL by party (matched by id) unchanged, line shows the old name |
| `journal_lines.open_item_id`, `dimensions` | posting | the document's later revisions; dimension values (deactivation) | deactivate a value → stored tags valid (L-I25) |
| `AccountBySourceLine` → SP4.4 `postedAccount` | issue / revise / reissue | rules, categories | invariant L-I26; SP4.4 adds the document-side test |
| `journal_entries.posted_at`, `late`, `date` | write | the clock, period states | close a month afterwards → L-I7 still holds |
| `year_closes.net` + the closing entry's lines | year close | later entries, rules | a later JV on 3200 (dividend) does not change the closing entry or `net` |
| `periods.acknowledged`, `closed_by`, `period_reopens` | close / reopen | the checklist providers | a provider's count changes after close → the stored list unchanged |
| `journal_entries.placement` | write | the caller, the period states | reopen / close a month afterwards → L-I7 judged by the stored value |
| Every amount a builder passes (`VAT_r` per code, a note's per-code VAT, deposit VAT, WHT, the CIT computation's figures, a payment's cash) | the owner's issue / finalize | rates, rules, the documents a figure was computed from | owned by each builder's module (§6 M-1..M-8); the kernel stores exactly what it is given and computes no amount (L-F20) |
| The new company's starting rows (route 36) | creation | the template catalog (a later template version) | a template change never touches an existing company (no re-seed path; `seed-ledger` only fills a company with 0 accounts) |

## 9. Charter statements contradicted or extended by the approved mock (recorded in ADR-0008, written 2026-12-11)

| # | SP0 | Charter says | Approved mock (ruling) | Disposition |
|---|---|---|---|---|
| C-1 | §5.2 item 5 | AR / AP / employee-payable accept manual journals with a party | a JV refuses every account a document owns, AR / AP / 2180 included (AC1 R1); `ledger.party_required` never fires | ADR-0008 records the stricter rule |
| C-2 | §5.2, §5.9 | reversal "available for every entry"; "one click on any journal entry" | "กลับรายการ" only on a JV; a document's entry is corrected by its own cancel / correction plan (AC1 R2, `ledger.reverse_document`) | ADR-0008 |
| C-3 | §5.9 | reversal date default "same date if open, else first open date" | `max(original date, FirstOpenDate)` where `FirstOpenDate` ≥ the business month (AC1); causes the AC4 split carry | ADR-0008; Q-L4 |
| C-4 | §5.2 item 3 | the posting date's period is open | exceptions: OB at a closed cut-off (D-10), the year-close entry and its reversal (Dec 31 in closed months), the system auto-reversal dated next month | ADR-0008 |
| C-5 | §5.2 item 4 | "class allowed for the role" checked by the kernel | the mock checks fit only when a rule is saved; the kernel here re-checks (hardening, `posting.class_mismatch`) because a free-role account's class can still change while unused | this spec (no behaviour change for valid data) |
| C-6 | §5.4 | code and class editable until first used | also sub-class, postable, parent class; a controlled account's class never changes even unused; code changes refused while claimed (AC2) | ADR-0008 |
| C-7 | §5.5 | one resolution order for every role and level | 23 control roles (the mock's 20 + the three CIT roles, §4.4a) only at company default, frozen once posted; a control account serves only its role (ST2b) | ADR-0008 |
| C-8 | §5.6 | account dimension rules (no exceptions) | not retroactive (only faults a change introduces, judged per line); CN / DN / PCN / PDN exempt from account rules (ST2b r4–r5) | ADR-0008 |
| C-9 | §5.8 | fiscal year = 12 months from the start month; year close into retained earnings | calendar only (ADR-0006); closes through 3300 (found by sub-class, not a §5.5 role) then 3200 | ADR-0006 / ADR-0008 |
| C-10 | §5.8 | a correction in a closed period posts in the current open period | not into a closed YEAR: refused (AC6 "final means final", notes-only edits included) | ADR-0008 |
| C-11 | §5.3 | journal line has `tax_code`, `source_line` | no tax code on lines (registers read documents, I12); source line kept as `source_line_id` | this spec |
| C-12 | §5.2 item 3, §5.8 | the posting date's period is open; a correction in a closed period posts in the current open period | two more `AtDate` entries land in a closed month of an open year: the ภ.พ.30 VAT closing entry (ruling 44 ข) and the CIT year entry (ADR-0013) — D-L2 | ADR-0008 (D-L2 ก, Ham 2026-12-11) |

**Obligation (SP3 P3a, ruling 5):** the first SP4.1 route that can emit `money.out_of_range` (422, thrown by `Money.Of`) adds that code to its module contract (an ADR and a contract version bump); it is a backend-only code in the .NET registry until then.

## 10. Definition of Done (SP0 §11.5)

- [ ] Descriptors complete — n/a (no document type here; the JV is SP4.2); every guard of §7 has its exit and a test
- [ ] Date model and period gate applied — kernel placement §4.3, period locks §4.6; `BusinessDate` / `TimeProvider` only
- [ ] Permissions in the catalog; frontend gating; MCP tools and agent-policy defaults — no new codes; agent column of §5.3 enforced (SP3 S10 tests extended); no MCP tool (none ledger-level)
- [ ] Error codes registered in Thai and English (§5.2), `period.year_already_closed` split done in the mock too
- [ ] Every screen state implemented — chart of accounts, posting rules / categories / test, dimensions, period close, TB / GL / GJ in hybrid mode: loading, empty, error, forbidden, locked; VAT and non-VAT company
- [ ] Screen = paper — n/a
- [ ] Opening-balance support — the kernel's `AtDate` placement and `SourceKind.Opening`; the OB batch itself SP4.11
- [ ] Tests: domain unit (merge, mirror, placement, role fit, control exit, year-close builder), integration as `teas_app`, property tests §6, blind acceptance (kernel + year close — money), e2e (screens in hybrid), RBAC matrix rows for routes 1–35
- [ ] Generated docs updated — `docs/api/openapi.v1.json` (ledger routes), conformance file `contract/conformance/ledger.ts`
- [ ] Shipped screens match the approved mockups — COA, posting settings, dimensions, period close, TB / GL / GJ vs SP1c screenshots
- [ ] Parity checklist rows ticked: M-07 expense categories, M-08 / L-02 chart of accounts, FG-10a posting mapping, L-03 close / reopen, FG-14b reopen history (data side), RP-02 TB, RP-05 GL, RP-13 export (TB / GL / GJ)
- [ ] §6 invariants have their named tests; §12 deploy probe passes on staging
- [ ] Route 36 live; `deploy/db/seed-staging.sql`, `seed-ci.sql` and the compose `seed` service gone; CI and staging make
  their companies through route 36 (L8)
- [ ] Golden runner: comparator self-tests green; every scenario reported pass / skip-with-module, 0 fail (L9)

## 11. Verification gates (exact commands; SP3 §10 creates them)

From PowerShell, each line alone (no `&&`):

| Gate | Command |
|---|---|
| backend build | `dotnet build backend/Teas.sln -c Release -warnaserror` |
| unit | `dotnet test backend/tests/Teas.Domain.Tests -c Release --filter "FullyQualifiedName~Ledger"` |
| architecture | `dotnet test backend/tests/Teas.Architecture.Tests -c Release` |
| integration (local PG 18, `$env:TEAS_TEST_ADMIN_CS`, `$env:TEAS_TEST_APP_CS`) | `dotnet test backend/tests/Teas.Integration.Tests -c Release --filter "FullyQualifiedName~Ledger"` |
| OpenAPI current | `dotnet build backend/src/Teas.Api -c Release` then `git diff --exit-code docs/api/openapi.v1.json` |
| frontend | from `frontend/`: `corepack pnpm gen:api` · `corepack pnpm typecheck` · `corepack pnpm lint` · `corepack pnpm test` · `corepack pnpm e2e accounting settings-posting settings-dimensions reports --workers=1` (nothing on :3100 first) |
| contract freeze | `node tools/check-contract-freeze.mjs` |
| golden (L9) | `dotnet test backend/tests/Teas.Integration.Tests -c Release --filter "FullyQualifiedName~Golden"` |
| no superuser seed (L8) | `git ls-files deploy/db` lists no `seed-*.sql`; `Select-String -Path deploy/compose.coolify.yml,deploy/db/postgres.Dockerfile,.github/workflows/backend.yml -Pattern 'seed-(staging|ci)'` finds nothing |

Integration tests share the local DB: every task from L1 on runs them sequentially, never beside another dispatch
that runs integration tests (SP3 §11). L0 (frontend only) may run beside an SP3 or SP4.2 backend task. The orchestrator
runs the full suites (Tier 1 rule); a worker reports build + focused evidence.

## 12. Deploy probe (staging, then prod) — row counts, not exit codes

1. Migrator: `SELECT count(*) FROM teas.ledger_templates` = 1 and its `sha256` = the file's (printed by the migrator).
2. As `teas_migrator` with `app.system = on` (read only): `SELECT count(*) FROM teas.companies c WHERE NOT EXISTS
   (SELECT 1 FROM teas.accounts a WHERE a.company_id = c.id)` → 0. If not 0: run `Teas.Migrator seed-ledger
   --all-missing` and repeat; it prints per company the rows inserted (accounts 69, posting rules 54, categories 9,
   dimension types 2, values 5, periods 12). On staging this back-fills the two companies the old superuser seed made
   (L-F19).
3. Staging, through the PUBLIC domain with the admin's session: `POST /bff/v1/companies` (an `Idempotency-Key`) → 201
   `{companyId}`; the SAME request again → 201 with the same body and no new company (`GET /bff/v1/me` memberships
   count +1, not +2); `POST /bff/v1/me/active-company`; then `GET /bff/v1/records/account?limit=100` returns 69 rows,
   `GET /bff/v1/periods` 12 months, `GET /bff/v1/settings/posting/rules` 54 rules (37 keyless defaults).
4. Staging: post a test JV once SP4.2 is live → TB through the public domain shows Σ Dr = Σ Cr, tie-out diff `0.00`.
5. As `teas_app` via `psql`, no GUC: `SELECT count(*) FROM teas.journal_lines` → 0 (RLS); `UPDATE teas.journal_lines SET
   debit = debit` under a company GUC → error from the append-only trigger.

## 13. Tasks

Order: L0 → L1 → L2 → L3 → L4 → L5 → L6 → L7; L8 after L1; L9's comparator any time, its runner after L8. L0 is
frontend-only (may run beside SP3 backend tasks or SP4.2 D0 only if their file sets are disjoint — they are not: both
touch `domain/types.ts` re-exports → L0 before D0). From L1 every task runs integration tests on the shared local DB —
sequential only.

**Labels (R9).** Decision ids: **D4**, **D5**, **D9** are the roadmap's (`docs/plans/2026-12-10-teas2-roadmap.md` §8:
D4 = company-create in P1 and who may create, D9 = Ham approves this spec); **D-L1**, **D-L2** are this spec's (§14).
They are not SP4.2's task ids D0–D10.

- `DECISION-FREE` — may be built and merged before Ham re-approves. Where an open decision only changes a constant, the
  task builds the recommended branch and the flip list (§4.4a; §4.3 last paragraph) is the whole change if Ham decides
  otherwise.
- `NEEDS <ids>` — blocked until those decisions are made.

| Task | Label |
|---|---|
| L0 build (steps 1–5) | DECISION-FREE (built on D-L1 ก; flip list §4.4a) |
| L0 freeze (step 6, `FROZEN.json`) | DONE in the L0 step 6 PR (D9: Ham re-approved 2026-12-11; D-L1 ก and D4 ก are decided, so route 36 is in it) |
| L1 | DECISION-FREE (template built on D-L1 ก) |
| L2, L3, L4, L6 | DECISION-FREE |
| L5 | DECISION-FREE (the `IYearCloseGuard` seam is built either way; only SP4.8's registration depends on D-L1) |
| L7 | NEEDS D9 (the live switch serves the frozen contract) |
| L8 | DECISION-FREE (D4 ก: `rule` of route 36 is 'signed-in user') |
| L9 comparator + harness | DECISION-FREE |
| L9 expected-file code updates | NEEDS D9 (they write this spec's account codes into the fixtures) |
| L9 fresh-company scenarios (S-19, S-21..S-34) | DECISION-FREE (D4 ก, D-L1 ก, D-L2 ก decided) |

### Task L0: Freeze the ledger contract (frontend; master plan C2)

**Label:** steps 1–5 DECISION-FREE (built on D-L1 ก; flip list §4.4a); step 6 done (D9 decided).
**Depends on:** SP3 P0 landed (platform contract frozen). **Blast cap:** 32 files (was 24; the R1 / R2 mock changes add
6; the review fixes add 2); API changes: §5.1 deltas only, routes 1–36 (38 `ROUTES` entries; route 36's contract and mock handler land in step 6).
**Files:** Create `frontend/src/contract/ledger.ts`, `frontend/src/contract/ledger.contract.test.ts`. Modify (re-export /
conform): `domain/types.ts`, `domain/reports.ts`, `lib/api/endpoints.ts` (`PostableAccount` import; typed
`createRecord`/`updateRecord` overloads for `'account'`), `records/accounts.ts`, `records/posting-rules.ts` (typed
`create` / `update` bodies), `records/dimensions.ts` (typed bodies), `records/expense-categories.ts` (typed bodies),
`mocks/engine/posting.ts` (import `AccountingRole`, `ACCOUNTING_ROLES`; five `ROLE_FIT` rows, §4.4a),
`mocks/records/posting-rules.ts` (import `CONTROL_ROLES`; the `posting.control_in_use` text per §7),
`mocks/engine/close.ts` (`period.year_already_closed` 409), `mocks/records/accounts.ts` (`toRow` returns `AccountRow`),
`mocks/fixtures/coa.ts` (1181 and 2155 rows with their `control_role`, 5420; 5600 unchanged; `DBD_BY_CODE` /
`PL_BY_CODE` per §4.4a), `mocks/fixtures/posting-profiles.ts` (five `DEFAULTS` rows), `messages/th.json` /
`en.json` (`roleNames` for the five roles — the posting settings page renders `roleNames.<role>`), the matching kit
callers of the typed bodies, and the mock tests that count accounts / rules / roles.
**Rules:** move, do not retype; old import paths keep working. `ROUTES` = §5.3 rows 1–36 exactly (38 entries); route 35 is three
entries. `AccountRow` is a `type` alias (assignable to `RecordRow`). No behaviour change except the two named texts /
codes and the R1 / R2 chart and roles; `controlExit` is NOT changed (§4.4: its two new lines ship with their exits in
SP4.8 / SP4.11). Footgun: troubles-wiki "`seed()` dies with
`ledger.account_invalid` right after adding an account to `fixtures/coa.ts`" (a comment inside the array row) — check
`seed()` right after editing the chart; and "A new seed document breaks absolute-number assertions" — assert deltas.
- [x] **Step 1: Failing tests** (2026-12-11, evidence in §15) — every `ROUTES` entry has an MSW handler and every MSW handler under `/records/account`,
  `/accounting/journal-accounts`, `/finance/postable-accounts`, `/settings/posting`, `/settings/expense-categories`,
  `/settings/dimensions`, `/periods`, `/reports/{trial-balance,general-ledger,general-journal}` has a
  `ROUTES` entry; `CONTROL_ROLES` has 23 roles, `ACCOUNTING_ROLES` 39, `ROLE_FIT` covers all 39 (the `Record` type
  enforces it); `chartOfAccounts()` has 69 rows, `postingRulesFor(c, {})` 54; a JV line on 1181 or 2155 is refused (and a JV line on 5600 still posts)
  with the owner text; every role has a `roleNames` entry in both languages; closing a closed year in the mock answers
  409 `period.year_already_closed`; `AccountRow` assignable to `RecordRow` (type test); the group-06 CIT unit tests
  (`mocks/engine/filings/cit-engine.test.ts`, JVs on 5600) stay green unchanged.
- [x] **Steps 2–5** (2026-12-11, evidence in §15; the full unit suite was run once here as discovery, the controller's run stays the gate): run → FAIL → implement → PASS; `corepack pnpm typecheck`, `lint`, focused `test`, e2e `accounting
  settings-posting settings-dimensions reports tax --workers=1` (`tax` = the five `tax-*.spec.ts` files: the group-06
  CIT / WHT / payment flows read the chart and roles L0 changes). Controller runs the full unit suite.
- [x] **Step 6 (D9 decided: Ham re-approved 2026-12-11, PR #40) — committed in the L0 step 6 PR, `FROZEN.json` entry included; evidence in §15: Controller commits** `feat(contract): freeze the ledger contract v1.0`, then the
  `FROZEN.json` entry — only after Ham re-approves. D-L1 ก is decided, so the §4.4a flip is not needed. D4 ก is decided:
  L8's contract part (route 36, `CreateCompanyBody`, `CreatedCompany`) lands first so the frozen contract carries it
  (a route added after the freeze = ADR + version), and the route count in `ledger.contract.test.ts` goes from 37 to
  38. The `FROZEN.json` entry must list `../domain/types.ts#DocType`, because `contract/ledger.ts` type-imports it, as
  the platform entry does.

### Task L1: Schema, RLS, append-only journal, template catalog, company initializer

**Label:** DECISION-FREE (template built on D-L1 ก; flip list §4.4a).
**Depends on:** L0 steps 1–5; SP3 P6. **Blast cap:** 27 files (was 24: review round 1 adds `RlsTests.cs`, `MeAndCompanyTests.cs` and this spec; was 22 before that: the factory seam adds 2). **Tier 2:** Opus review
(schema / RLS / runtime security).
**Files:** migrations `0101_ledger_core` (§4.9 tables incl. `journal_entries.placement`, triggers, grants, indexes, the
balance trigger), `backend/src/Teas.Migrator/Catalog/ledger-template.thai-sme.v1.json` + catalog sync,
`rls-allowlist.txt` (`ledger_templates`), verb `seed-ledger`, `Teas.App/Ledger/LedgerCompanyInitializer.cs`,
`Teas.App/Platform/Companies/ICompanyInitializer.cs` (new) and `CompanyService.cs` (`CompanyFactory` runs the registered
initializers in `Order` after the member insert, inside its transaction and `Enter` scope — SP3 has no such list today,
L-F18), DI registration, `TenantRowFactory` methods for every new tenant table, no EF mappings (the repo writes raw SQL, as SP3),
`frontend/src/contract/ledger-template.test.ts` (JSON = mock `chartOfAccounts()`, `postingRulesFor` minus bank keys,
`EXPENSE_CATEGORIES`, seed dimension types / values), tests.
**Rules:** §4.9, §4.10 exactly; the template JSON is the mock's data after L0, no edits (the `"sources"` field per R11).
Footgun: every SP3 test that creates a company through `CompanyFactory` now gets the ledger rows — a test that counts
rows of a generic tenant table must assert a delta or filter by its own rows (troubles-wiki "A new seed document breaks
absolute-number assertions" is the same shape).
- [x] **Step 1: Failing tests** (RED round 0 + round 1, see §15) — S9-style generated RLS test covers the eleven new tenant tables; UPDATE / DELETE /
  TRUNCATE on `journal_entries` / `journal_lines` / `period_reopens` raise as `teas_app` and `teas_migrator`; a raw
  unbalanced insert fails at COMMIT; a `placement` outside the four values fails the CHECK; `year_closes` update of a
  non-reopen column raises; `CompanyFactory.CreateAsync` → counts 69 / 54 / 9 / 2 / 5 / 12 (re-counted from the mock, §4.5);
  initializers run in `Order`; an initializer that throws leaves no `companies` row; an initializer forced to run
  before `Enter` fails WITH CHECK (proves ordering); `seed-ledger --all-missing` twice → second run inserts 0; template
  parity vitest.
- [x] **Steps 2–5** (2026-12-16: build -warnaserror clean, arch 25, Ledger 60/60, SP3 set 84 + 1 skipped, template vitest 6/6; opus review round 2 APPROVE), gates: build, architecture, integration (focused `Ledger`), frontend focused test. **Step 6:**
  controller commits `feat(ledger): schema, append-only journal and the chart-of-accounts template`.

### Task L2: Posting kernel, resolver, placement, period locks

**Label:** DECISION-FREE.
**Depends on:** L1. **Blast cap:** 28 files (was 27: review round 2 adds `McpHost.cs`; was 18: review round 1 adds `ProblemHandling`, the six blind acceptance-test files and the async conversion's callers). **Tier 2:** Opus review (money) + blind acceptance tester (§6 L-I1 / I3 / I7 /
I8 / I22 / I23 / I26 / I30 from this spec only).
**Files:** `Teas.Domain/Ledger/**` (roles, fit, control exit, merge, mirror, rule label), `Teas.App/Ledger/LedgerKernel.cs`,
`PostingResolver.cs`, `PeriodGate.cs` (locks + placement), `LedgerProperties.cs` (test harness), a test-only
`SourceKind.Test` endpoint registered in the test host only (like SP3 P4), tests.
**Rules:** §4.2–§4.4, §4.6 locks; architecture tests: only `LedgerKernel` calls `PostingResolver.Resolve`, only
`LedgerKernel` inserts into `journal_*`, and `Placement.AtDate` appears only in the allow-listed caller namespaces of §4.3
(in SP4.1: the kernel itself and the test endpoint; SP4.8 / SP4.11 add theirs to the list); the kernel stores
`placement` on every entry.
- [x] **Step 1: Failing tests** (RED by mutation, plus the blind acceptance tests written from this spec; §15) — merge / drop-zero / opposite-side / order (mock `ledgerFor` vectors: a CN line with
  negative VAT posts credit-side); resolver precedence over all five levels + default keys (SV-02 item rule beats the
  default, ST2c r4); `posting.unresolved`, `posting.invalid_rule`, kernel `posting.class_mismatch`; `ManualScope.Jv` on
  1130, 2160, 3300, 3900, 1121, 1210, 1181, 2155 → `ledger.control_account` with the owner text; an `AtDate`
  entry into a closed month of an open year posts with `placement = at_date` and L-I7 holds; party / open-item tags; `1.005`
  refused before SQL; placement table §4.3 (Strict / Late / AtDate / YearClose; floor hook fed by a test floor; shift →
  floor → shift); reversal modes; closed-year refusal on every `ReversalWhen` except `YearEnd`; barrier race: close of
  month M ∥ post into M → either the post fails `period.closed` or it commits before `closed_at` (L-I7) — 50 runs;
  `AccountBySourceLine` = stored line account.
- [x] **Steps 2–5** (2026-12-16: build -warnaserror clean, Domain 79, architecture 27, integration full 520 + 1 skipped (pre-existing), races 2 × 50 with 0 L-I7 violations; opus review round 1 REJECT, round 2 APPROVE + should-fixes applied), gates: build, unit, architecture, integration. **Step 6:** `feat(ledger): posting kernel, resolver and period gate`.

### Task L3: Chart of accounts routes and account claims

**Label:** DECISION-FREE.
**Depends on:** L2. **Blast cap:** 14 files (was 12: review round 1 adds `LedgerKernel.cs` and a race-test file). **Files:** `Teas.App/Ledger/Accounts/**` (validate, create, update,
setActive, claims: rules + control role), `Endpoints/Ledger/AccountsEndpoints.cs` (routes 1–7), conformance lines, tests.
**Rules:** §4.5; mock `mocks/records/accounts.ts` refusals and Thai texts verbatim; generic record handler order 404 →
409 → 422 (SP1c M1); `inUse` = any journal line.
- [x] **Step 1: Failing tests** (`tests/Teas.Integration.Tests/Ledger/AccountsTests.cs`, 15 tests: RED = routes unmapped, 14 failed / 1 passed; then green after Steps 2–5; mutation-checked: in-use freeze, controlled, code claim, balance refusal, both pickers each fail a test when removed) — every AC2 rule with its exit text (in-use freeze incl. parent class; controlled
  reclass refused unused; code change refused while a rule / control role claims it; sub-accounts follow a header's
  new code; deactivate order claims → children → balance with the owner text); header 1100 rename keeps the bank GL list
  (L-F8); `journal-accounts?for=JV` excludes every `ControlExit(jv)` account, `for=OB` excludes 3300 / 3900;
  `postable-accounts` excludes every `ControlExit(inline)` account; RBAC rows; agent refused before body.
- [x] **Review** (2026-12-16): opus round 1 REJECT (in-use freeze race: stale snapshot in the locking statement + unlocked kernel account read, proven on PG), round 2 APPROVE; `AccountRaceTests` 4 barrier tests RED before each fix; final integration 545 passed / 1 skipped.
- [x] **Steps 2–5**, gates as L2 + conformance (build -warnaserror 0 warnings; Domain 79/79; Architecture 27/27; Integration 538 passed / 1 skipped; OpenAPI rebuild identical to `docs/api/openapi.v1.json`, +7 operations; `pnpm typecheck` clean; `vitest run src/contract` 181/181). **Step 6 (controller):** `feat(ledger): chart of accounts`.

### Task L4: Posting rules, expense categories, dimensions, account rules, preview engine
**Note (L3 review):** a rule save validates its account, then inserts: read the account `FOR SHARE` (§4.5 Concurrency).

**Label:** DECISION-FREE.
**Depends on:** L3. **Blast cap:** 20 files. **Tier 2:** Opus review.
**Files:** `Teas.App/Ledger/{PostingRules,ExpenseCategories,Dimensions}/**`, `DimensionJudge.cs`, `PostingPreview.cs`
(registry of `IPostingPreviewBuilder`), endpoints (routes 8–25), conformance lines, tests.
**Rules:** §4.4; mock `mocks/records/{posting-rules,expense-categories,dimensions}.ts` verbatim (category ↔ its
category-level Expense rule are one fact; a capex category has no Expense rule; dimension delete takes its account rules
into the audit `before`); `DimensionJudge.ProblemsAsync(JudgedDocument now, JudgedDocument? before, ct)` (company = the request scope; `JudgedDocument(DocType, headerTags, JudgedLine[] {Id, Content, Tags, Intent}, whole Intent)`; returns `DimensionProblem(Field, Message, Code)`) = mock `dimensionProblems` (keyed per
document line + content; unknown / inactive tags; required / forbidden; notes exempt from account rules; not
retroactive) — exposed for SP4.2, which calls it before number allocation.
- [x] **Step 1: Failing tests** (done 2026-12-16: PostingRulesTests, ExpenseCategoriesTests, DimensionsTests, DimensionJudgeTests, DimensionTagTests, FrozenAfterPostingTests, AuditCoverageTests; RED shown by mutation) — every ST2 / ST2b / ST2c rule listed in §4.4 and §7 incl. the keyed control default
  create refused while the keyless account holds postings; the new `control_in_use` text; `L-I29` (re-point a rule →
  stored lines and TB / GL unchanged; next posting uses the new account); `DimensionJudge` vectors (stricter rule later
  never blocks an unchanged line; an edited line is judged in full; inactive value refused for new use only);
  preview: no builder → 422 `posting.preview_type`; a test builder → winners carry `level` / `key` from the trace;
  `L-I25`.
- [x] **Steps 2–5** (done 2026-12-16: Domain 79, Architecture 27, Integration 594 passed / 1 skipped, vitest contract 181, typecheck, OpenAPI refreshed), gates as L3. **Step 6 (controller):** `feat(ledger): posting rules, categories and dimensions`.
- [x] **Review** (2026-12-16): opus round 1 REJECT (B1: a control-role re-point could commit past an in-flight first posting — the resolver read rules lock-free; plus test gaps, unordered value locks, 500s on no-company GETs and an over-wide preview catch), round 2 APPROVE; both lock orders pinned by barrier tests RED before the fix; final integration 604 passed / 1 skipped, Domain 79, Architecture 27.
- **Note (L4 review, Fable 2026-12-16):** expense categories and dimension types / values list by key, not the mock's insertion order (the tables hold no order column; no migration for a display order). Account rules list account codes as numbers, as route 1 does.

### Task L5: Periods, checklist registry, close / reopen, year close / reopen

**Label:** DECISION-FREE.
**Depends on:** L4. **Blast cap:** 18 files (was 16: review round 1 adds `PeriodGate.cs` and the spec counts; 15 + the blind acceptance
test file before that; 14 before `IYearCloseGuard`). **Tier 2:** Opus review (money) + blind
acceptance tester (L-I19, L-I27, §7 period rows).
**Files:** `Teas.App/Ledger/Periods/**` (`EnsureYear`, close, reopen, `ChecklistRegistry`, `YearClose` builder,
`IYearReopenGuard`, `IYearCloseGuard`, `IFiscalYearLock` registration replacing SP3's interim), endpoints (routes
26–31), tests.
**Rules:** §4.6, §4.7; mock `engine/close.ts` texts; locks per §4.6.
- [x] **Step 1: Failing tests** (17 RED, then green: PeriodOrderTests 10, YearCloseInvariantTests 8) — order prefix; blocking refuses with each `href`; warnings must match exactly
  (appeared / changed / extra → `period.warnings`); acknowledged frozen; reopen only the latest closed of an open year;
  reason required; year close sweep identity incl. a dividend JV on 3200 (L-I19 stated on the entry, not Δ3200);
  empty closing entry allowed; year order both ways; `period.year_already_closed` 409; reopen year reverses on Dec 31 and
  restores every P&L balance; a test `IYearReopenGuard` → 409 `filing.locked`; a test `IYearCloseGuard` → 422
  `period.blocked` with its text and href and nothing written; checklist returns six codes with
  `note` for unregistered providers; `fiscalYearLocked` true after a close; race: close ∥ close of the same month →
  one 200, one 409.
- [x] **Steps 2–5**, gates as L3 (build -warnaserror 0/0; Domain 79; Architecture 27; Integration 626 + 1 skipped; OpenAPI no drift; frontend typecheck + contract 181). **Step 6:** `feat(ledger): period close, reopen and the year-end close`.
- [x] **Review** (2026-12-16/17): blind acceptance tester 22 tests (L-I19, L-I27, §7 period rows) green; opus round 1 REJECT (a skipped year could never be closed; a year close on an inactive 3300 / P&L account refused with no exit), round 2 REJECT (B3: a read made permanent rows below the first year, from the spec amendment), round 3 APPROVE; G1 remainder → L5b. Final integration 674 passed / 1 skipped.

### Task L5b: Nothing dated before the first period row (L5 review G1)

**Label:** DECISION-FREE (Fable 2026-12-17). **Depends on:** L5. **Blast cap:** 8 files (was 4: four existing test files post before their company's first row; their setup moves into the books, assertions unchanged). **Tier 2:** Opus review.
**Files:** `PeriodGate.cs` / `LedgerKernel.cs`, the period tests. **Rules:** §4.6 "No entry may be dated before the first row".
- [x] **Step 1: Failing tests** — Strict / Late / AtDate (CIT-style 5600 line) / a reversal dated before the first row
  are refused `period.closed` with the exit, closed rows or not; the opening balance and its reversal pass; an opening
  entry with a revenue / expense line → `ledger.invariant`; a pre-first post ∥ the first close cannot strand a line.
- [x] **Steps 2–5**, gates as L3 (build -warnaserror 0/0; Domain 79; Architecture 27; Integration 681 passed / 1 skipped; OpenAPI unchanged). Nine existing tests changed setup only (their entries moved into the books or written raw; no assertion touched).
- [x] **Review** (2026-12-16): opus round 1 REJECT (B4: an inside-rows opening balance with P&L refused, the mock allows it), round 2 APPROVE; plus month keys pinned to the invariant culture (a th-TH host made "2569-06" and let a post into a closed month), th-TH test RED first.

### Task L6: Trial balance, general ledger, general journal, CSV

**Label:** DECISION-FREE.
**Depends on:** L5. **Blast cap:** 20 files (was 10; 14 after the implementer's plumbing overrun — registration, error codes, RBAC exemption, conformance, golden fixture + test — ruled acceptable by Fable 2026-12-16; 20 for the review round 1 fixes: both th-TH culture tests in one non-parallel collection, test-side date parses pinned to the invariant culture, `TbGlTieTests`, L-I29 report figures in `FrozenAfterPostingTests`; spec and OpenAPI counted). **Files:** `Teas.App/Ledger/Reports/{Tb,Gl,Gj,Csv}.cs`,
`LedgerReportEndpoints.cs` (routes 32–35), conformance, tests.
**Rules:** mock `engine/reports/{trial-balance,general-ledger}.ts`, `engine/journal.ts generalJournal`, `reportCsv`
verbatim (TB `dimension` `type:value`, `groupBy` columns + the second tie-out; GL natural side, opening from entries
before `from`, party by id, filter note; GJ source labels: a document's `number · titleTh`, `BANK`, `STL`, `YC`
"ปิดบัญชีสิ้นปี <BE year>", a filing form); dates validated as real calendar dates (`2026-02-30` → 422); CSV per L-F12.
- [x] **Step 1: Failing tests** — golden models from the mock: seed a fixed set of entries through the kernel and compare
  the JSON model with the mock's output for the same entries (fixture exported once by a vitest helper,
  `frontend/src/mocks/engine/reports/ledger-golden.test.ts` writes `backend/tests/.../ledger-golden.json`); L-I28; CSV
  BOM + CRLF + formula guard; TB / GL `report.read`, GJ `ledger.read`; other kinds → 404 `report.not_built`.
- Source labels (L6 review S1 / S3): until SP4.2 / SP4.5 / SP4.8 tables exist, GJ labels a document, bank, settlement or filing source as `{source id} · เอกสาร` (settlement ids upper-cased, as the mock) with no href, and the GJ `source` filter for a document type or a filing form returns nothing (kind-level filters — BANK, STL, YC, OB — work). Those specs each provide a source directory entry (label, document type / form, href) that `Gj` reads; none may re-derive a label from editable data.
- [x] **Steps 2–5**, gates as L3 (build -warnaserror 0 warn; Domain 79; Arch 27; integration 695 pass / 1 skip, twice in a row; OpenAPI drift nil; FE typecheck + contract and golden 183). **Step 6:** `feat(ledger): trial balance, general ledger and general journal`.
- [x] **Review** (2026-12-16): opus round 1 REJECT (B1: the th-TH report test set the process-wide culture while other classes ran — the flaky L5 race test parsed 2025 as 1482; S1 the GJ source filter over-returned), round 2 APPROVE; both th-TH tests now run alone in the ThaiCulture collection, test-side date parses pinned to the invariant culture.

### Task L7: Live switch, e2e, SP4.1 gate

(L2 review note: `ledger.control_account` carries the owner text in the problem's `detail`; `period-close/page.tsx` and
`settlements/[id]/page.tsx` show only the title today — L7 renders `detail`.)

**Label:** NEEDS D9. **Depends on:** L0 step 6, L6, L8. **Blast cap:** 17 files (13 set by Fable 2026-12-16 from the code part, 17 for the review round 1 fixes — the e2e user onto a custom all-rights role, `detail` tests for the close kit, stale deploy text; was: live routes + their tests, `detail` in the two pages and the close kit, the COA tree keyed by code, the e2e step, the CI row checks).

- [x] `frontend/src/contract/live-routes.ts` += routes 1–35, and 36 if L8 landed (hybrid mode) as LITERAL paths (`/records/account`,
  `/records/account/{id}`, …): the hybrid wrapper passes a request through only on an exact match, because MSW serves
  `/records/:kind` for every kind with one generic handler (customer / vendor / item stay on MSW until SP4.2 D9).
  MSW keeps every other route. Note: routes
  6 and 12 serve real data only for registered types (JV from SP4.2); until then `for=JV` lists accounts (works), preview
  answers 422 for every type — keep route 12 on MSW until SP4.3 (§5.3 "Task" column).
- [x] e2e in hybrid on the composed stack (CI): COA add 5190 under 5000; deactivate 1130 refused naming the rule;
  posting rule re-point + preview (MSW); dimension type / value / rule; close 2026-07 with warnings acknowledged; TB /
  GL / GJ render and export. As built: the year comes from `GET /periods` (the business year, not a literal 2026); months 1–6 close through the route and 7 through the screen; no checklist provider is registered before SP4.2, so the acknowledge path is not exercised live until then; TB / GL / GJ render a company with no postings (`includeZero=true`).
- [x] **Review (code part)** (2026-12-16): opus round 1 REJECT (the e2e ran as the creator, role `admin`, which holds no ledger right — every ledger call 403), round 2 REJECT (own row matched by membership id), fixed by email match; the e2e moves the creator onto a custom role holding every code (0 `/auth` calls). The COA tree keys by code (live ids are uuids). How a creator gets ledger rights: Ham ruling 2026-12-17 ก (custom all-rights role, see L8 "Creator's rights").
- [ ] Consolidated gate (Haiku): §11 table green on CI. Tier 2 escalated review (`tier2-review.js`, lenses: money
  invariants, tenancy / RLS, concurrency, contract conformance) — the ledger is extreme blast radius.
- [ ] Staging deploy + §12 probe through the public domain. DoD §10 ticked with evidence; demo to Ham.

### Task L8: Company create through the API; retire the superuser seeds (roadmap P1 task 3)

**Label:** DECISION-FREE (D4 ก: company-create is in P1; route 36's `rule` is 'signed-in user').
**Depends on:** L1 (initializer seam + ledger initializer); L0 steps 1–5 (`ledger.ts` exists). If SP4.2 task D1 has landed,
its `DocumentsCompanyInitializer` (Order 200) runs too — the counts test then includes its rows. Must land before L0
step 6 (D4 ก puts it in P1; route 36 is part of the frozen contract).
**Blast cap:** 21 files (was 20: the audit-coverage case, the regenerated OpenAPI, route 36 in `live-routes.ts` + `proxy.test.ts` for the CI e2e, one `compose.ci.yml` comment — ruled by Fable 2026-12-16; the two deleted seed files and the spec counted). **Tier 2:** Opus review (tenancy / RLS, idempotency, the deploy change).

Route 36's contract (types, ROUTES row, frozen) and its mock handler landed in L0 step 6; L8 builds the backend only.
**Files:** `backend/src/Teas.App/Platform/Companies/CompanyService.cs` (split `CompanyFactory` into
`InsertMembersAndInitializeAsync(id, adminUserId, …)` — joins the caller's transaction and scope — and `CreateAsync`
— NewGuid + `Enter` + own transaction + the former; existing callers unchanged), `CompanyCreate.cs` (new, §4.10a),
`backend/src/Teas.Api/Endpoints/Ledger/CompanyEndpoints.cs` (route 36), conformance line,
`backend/tests/Teas.Integration.Tests/Ledger/CompanyCreateTests.cs`, DI registration; contract + mock:
`frontend/src/contract/ledger.ts` (route 36 in `ROUTES`, `CreateCompanyBody`, `CreatedCompany` — §5.1, §5.3),
`ledger.contract.test.ts`, a `POST /companies` MSW handler in `frontend/src/mocks/handlers/` (the mock `onboard` minus
bank account and cut-off, same derived id per user + key; the `POST /onboarding` handler stays); deploy: `deploy/compose.coolify.yml` (drop the
`seed` service and its line in the header comment), `deploy/db/postgres.Dockerfile` (drop the `COPY …seed-staging.sql`
line and its comment), delete `deploy/db/seed-staging.sql` and `deploy/db/seed-ci.sql`, `deploy/README.md` §6 (runbook:
the admin sets a password from the migrator's link, signs in, creates companies in the app or by route 36; the two
companies the old seed made are back-filled once by `seed-ledger --all-missing`); CI: `.github/workflows/backend.yml`
(drop the `psql … seed-ci.sql` line; step name; in the existing "Row counts after the e2e" step add
`company.create` audit rows ≥ 2 and `accounts` rows = 2 × the §12 account count), `frontend/e2e/platform-live.spec.ts` (after the admin sets the password:
two `POST /bff/v1/companies` through the page's request context with fixed `Idempotency-Key`s, then the existing
company-switch steps; the header comment); `troubles-wiki.md` (the "CI/dev SQL seed" entry: superseded — no seed).
**Rules:** §4.10, §4.10a exactly. Not `IdempotencyRunner` (L-F18). Body validated before any DB access. The command's
scope is `Enter(newId, user)` whatever the session holds. No company delete.
- [x] **Step 1: Failing tests** (RED = route unmapped, 11 of 12 failed with 404 / no 500; GREEN 12/12; mutation-checked: the key_reused hash compare; `CompanyCreateTests`, real API host `AuthHost`, as `teas_app`) — a user with no
  membership creates → 201 `{companyId}`; `GET /me` lists it with role admin; the new company holds the §12 counts, one
  `company.create` audit row, one idempotency row with 201; the same key + same body → 201 with byte-identical body,
  nothing written; same key + another body → 422 `idempotency.key_reused`, nothing written; 2-way barrier race on one
  key → one company, two identical 201s; missing key → 400; `fiscalYearStartMonth: 4` → 422
  `company.fiscal_year_unsupported`, nothing written; bad TIN → 422 `fieldErrors.taxId`; a member of company A creates
  B → A untouched, the session still on A, B listed in `GET /me`; an API key → 403 `agent.forbidden_action` before the
  body, its rejected row in the key's company; a test initializer that throws → 500, no `companies` / `idempotency_records`
  row, and the same key then succeeds; after the idempotency row is deleted (the 7-day cleanup, SP3 §4.3) the same key
  → 201 with the same `{companyId}` and nothing written; `CompanyFactory.CreateAsync` (tests) still works and still gets
  the counts; mock: `POST /companies` twice with one key → one company.
- [x] **Steps 2–5**, gates: build -warnaserror 0/0; Domain 79; Architecture 27; integration 709 passed / 1 skip; OpenAPI drift nil; typecheck + vitest 221; the no-seed gate after `git rm` of the two seed files. The composed-stack e2e runs first on CI (no Docker locally).
- [x] **Review** (2026-12-16): opus round 1 REJECT (the e2e added a login + logout to a flow already at the 20/min auth limit; runbook gaps on hybrid staging), round 2 APPROVE. As built: the CI e2e creates its companies through the page session after the UI sign-in; `seed-ledger --all-missing` runs in the migrator command on every deploy (idempotent), so the two companies of the old seed get their chart on the next deploy with no manual step; the API-key refusal is proven on the real route through `AgentHook`.
- [ ] **Deploy (with L7 or before it):** staging redeploy; `seed-ledger --all-missing` once (prints the two back-filled
  companies — ledger rows only: the starting rows of SP4.2's initializer need SP4.2's own back-fill for them); §12 step
  3 through the public domain.

### Task L9: Golden-fixture runner through the API (roadmap P1 task 5)

**Label:** comparator + harness DECISION-FREE; the expected-file code updates NEED D9; fresh-company scenarios and the
S-31 / S-31b dates DECISION-FREE (D4, D-L1, D-L2 decided ก).
**Depends on:** comparator: nothing; runner: L8 (route 36) and L6 (route 34, the journal capture).
**Blast cap:** 12 files. **Tier 2:** Sonnet review (test code; the comparator is the money-relevant part).
**Where it runs:** `backend/tests/Teas.Integration.Tests/Golden/` on the real API host (`AuthHost`: Staging environment,
BFF secret, `FakeTimeProvider`, `teas_app`, template clone) — "through the API" = HTTP to the real pipeline, with a
deterministic clock and no clock override in production code. A Tier-4 staging leg may reuse the op mapping later (not
this task).
**Files:** `Golden/GoldenComparator.cs`, `Golden/GoldenComparatorTests.cs`, `Golden/GoldenOps.cs` (op → handler or
`NotLive(owner)`), `Golden/GoldenClient.cs` (sign-in, `Idempotency-Key` per command, placeholder numbering),
`Golden/GoldenScenarioTests.cs`, the test project file (copy `fixtures/golden/**` to the output), and
`fixtures/golden/teas2-expected/S-25*.json`, `S-28*.json`, `S-29*.json`, `S-31*.json` (codes only — below).
**Run model** (`fixtures/golden/README.md`, Ham 2026-12-10): one run fixes the clock at D+0 = 2026-12-10 10:00
Bangkok (`Clock.SetUtcNow(2026-12-10T03:00:00Z)`); a step's ISO date or named month goes into the request body (past
dates post: `Strict` checks only closed months; January 2026 rows exist because company creation runs `EnsureYear` for
2026). S-01..S-18 and S-20 share one company per key, created once through route 36 in capture order; S-19 and
S-21..S-34 each get a fresh company through route 36. Company identity (name, TIN, VAT flag) comes from the file that
`scenarios.json` `companies` points at (`frontend/src/mocks/fixtures/companies.json`); parties are created through
SP4.2's party routes (live with SP4.2 task D2).
**Comparator** (the README rules, each a self-test with a hand-made actual): free text ignored (`description`,
`accountNameTh`, `remark`, pnd30 `warnings`); `held` paths skipped (exact JSON path); money compared as decimals; document
numbers normalised to `{SERIES}#n` by first appearance per file; `layoutInterim` paths compared per account (code, or
role where the code is null) on net Dr − Cr plus the set of entry dates, except accounts listed in `layoutGross`, compared
on gross Dr and gross Cr; an account only in the actual output that nets to 0 is ignored; a held amount / code / entry
inside a `layoutInterim` path drops that account on both sides; a held `docDate` drops that entry's date. A line with
`role` and `accountCode: null` is matched through the company's keyless default rule for the role (`GET
/settings/posting/rules`); the label `Bank` resolves to the scenario's bank account's GL code (§4.4a).
**Op owners** (an op is live only when its owner's live-switch task adds it to `GoldenOps.Live`):

| Ops | Owner |
|---|---|
| `create-and-post`, `receipt-for`, `cancel-and-reissue`, `credit-note`, `billing-note-issue`, `standalone-receipt`, `invoice-issue`, `customer-deposit` | SP4.3 (`customer-deposit` with SP4.5) |
| `vendor-invoice-and-post`, `payment-voucher-for`, `payment-voucher`, `expense-claim-pay`, `vendor-advance` | SP4.4 (`vendor-advance` with SP4.5) |
| `netting` | SP4.5 |
| `asset-acquire`, `depreciation-run`, `asset-dispose`, `tax-depreciation` | SP4.6 (`tax-depreciation` with SP4.8) |
| `payroll-run` | SP4.7 |
| `preview-filings`, `cit-year`, `pnd51`, `pnd50-pay` | SP4.8 |
| captures: `journal` (route 34, filtered by the scenario's sources) | SP4.1 — live in L9 |
| captures: registers, `document-totals`, `wht-certificate`, `pp36`, `pnd1`, `sso`, `pnd30`, `pnd3`, `pnd53`, `pnd54`, `cit-computation` | SP4.3 / 4.4 / 4.7 / 4.8 |

Every one of the 43 scenarios has at least one op owned by SP4.3 or later, so in P1 the runner passes NO scenario end
to end; that is expected, not a failure (see §14 note on the roadmap's P1 exit).
**Expected-file updates (NEED D9):** in S-28 / S-28b replace `accountCode: null` of `CustomerDeposit` with `2140`, in
S-29 / S-29b `VendorPrepayment` with `1140`, in S-25 / S-25b `BonusExpense` with `5420`, in S-31 / S-31b `PrepaidCit`
with `1181` and `CitPayable` with `2155`; drop the matching `held` account-code paths; each file's `notes` cites "SP4.1
re-sync 2026-12-11 R2". `Bank` stays a role label. S-31's three `docDate`s were held until D-L1 / D-L2 were ruled (ก, 2026-12-11); they are the ภ.ง.ด.51 payment date of its step, Dec 31 of the tax year, and the ภ.ง.ด.50 payment date of its step.
- [ ] **Step 1: Failing tests** — comparator self-tests: each README rule above passes on an equal pair and fails on a
  single tampered value (a held path tampered still passes; a free-text change passes; a `layoutGross` account with
  equal net but different gross fails; an actual-only zero-net account passes); `GoldenScenarioTests.All` writes
  `golden-report.json` (scenario → pass | fail + diff | skipped + op + owner) and asserts: 0 fail; every skip names an op
  whose owner is not in `GoldenOps.LiveModules`; a scenario whose ops are all live must pass; the report lists all 43.
- [ ] **Steps 2–5**, gates: build, integration (`FullyQualifiedName~Golden`). **Step 6:** controller commits
  `test(golden): run the golden scenarios through the API`.
- [ ] **Each later module's live-switch task** adds its ops to `GoldenOps.Live` and its owner to `LiveModules`; its gate
  requires its scenarios to pass.

## 14. Open questions for Ham

| # | Question | Recommendation |
|---|---|---|
| Q-L1 | The control account of a role (AR, AP, Cash, VAT …) can never be changed once anything was posted to it (ST2b ruling 1). The mock's message tells users to "move the balance with a JV", which a JV refuses. Keep the permanence and say so plainly (rename / statutory remap stay free), or build an effective-dated change of a control account later (readers would resolve by date)? | Keep permanent; replace the message (L4) |
| Q-L2 | The kernel re-checks "account class fits the role" at every posting (charter §5.2 item 4); the mock checks only when a rule is saved. With valid data nothing changes; a free-role account reclassified while unused would now be refused at issue (exit: fix the rule). Approve the hardening? | Approve |
| Q-L3 | A posting into a month BEFORE the company's first period row is allowed (the mock treats a missing row as open; the OB batch is what defines the start). Should SP4.11 later refuse document dates before the opening-balance cut-off? (No change in SP4.1) | Decide in SP4.11 |
| Q-L4 | Reversal default date = `max(original date, first open month ≥ this month)` (AC1), not the charter's "same date if open" — so a JV reversed in a later month posts in the current month even when the original month is still open. Keep (approved mock) and record in ADR-0008? | Keep, ADR-0008 |
| Q-L5 | Checklist codes whose module is not live answer `count 0` with a "not active yet" note (mock pattern). OK, or hide them until their module ships? | Keep the note (all six always shown) |
| Q-L6 | Record every row of §9 (C-1 … C-11) in ADR-0008 (mock-era rulings that amend SP0) together with the master plan's list? | Yes |

Re-sync 2026-12-11 — D4, D-L1, D-L2 decided by Ham 2026-12-11, ก (Thai one-page version: `docs/specs/SP4.1-decisions-th.md`):

| # | Question | Options | Recommendation |
|---|---|---|---|
| D4 (roadmap) | Move company-create from SP4.11 into P1 (route 36, L8), and who may create a company? | ก any signed-in user, who becomes its admin · ข only a user the server operator marks (a new CLI verb + a user flag) · ค keep it in SP4.11; staging keeps the superuser seed until then | **Decided: Ham 2026-12-11, ก** (HAM-RULINGS §13). ก: SP3 has no self-signup, so every user was invited or bootstrapped; a company is sealed by RLS and its creator is its admin; it removes the superuser seed now |
| D-L1 | Who posts the three CIT entries of ADR-0013 (ภ.ง.ด.51 paid → prepaid CIT; year end → CIT expense against prepaid, WHT receivable and CIT payable; ภ.ง.ด.50 paid → clears CIT payable)? | ก the system, from SP4.8's CIT pages; once those ship a JV can no longer touch 1181 / 2155 / 5600, and the year cannot close until its CIT record is booked (an all-zero year books with no entry) · ข the user by JV, as the mock does today · ค the system posts the two payments, the user books the year entry by JV | **Decided: Ham 2026-12-11, ก** (HAM-RULINGS §13). ก: ADR-0013's invariant (CIT booked once; prepaid and payable 0 after ภ.ง.ด.50) can only be enforced if the system writes every leg; ข / ค need a JV to credit 1180, which breaks the receipt tie and the "no JV on a tax control account" rule (rulings 77 / 78); golden S-31 expects system entries |
| D-L2 | Two system entries carry a fixed past date: the ภ.พ.30 VAT closing on the tax month's last day (ruling 44 ข) and the CIT year entry on Dec 31 (ADR-0013). If that month is already closed when they post: | ก post into the closed month as long as the YEAR is open (like the opening balance; L-I7 exempts them by stored placement) · ข refuse to close the month until they are posted (ภ.พ.30 before the month's close; the CIT entry before December's close — which holds every month of the next year open until the CIT is done, often until April) · ค refuse the posting; the user reopens the month, posts, closes again | **Decided: Ham 2026-12-11, ก, only for entries the system posts itself** (the ภ.พ.30 VAT closing entry and the CIT year entry; nothing a user posts may enter a closed month; HAM-RULINGS §13). ก: the VAT closing only moves balances between tax accounts (no profit effect), the CIT is computed after the year's books by nature, and ข would block the next year's monthly closes for months |

Notes for the orchestrator (not Ham decisions):
- **Roadmap P1 exit vs L9.** The roadmap's P1 exit is "the golden runner green on every scenario SP4.1 / 4.2 cover".
  None of the 43 scenarios is covered end to end by SP4.1 + SP4.2 (every one has an op owned by SP4.3+, L9 table), so
  that criterion is met vacuously. Suggested P1 exit instead: comparator self-tests green, every scenario reported, 0
  fail, and the expected files updated with the codes this spec decides.
- **SP4.2 conflict (not this file).** SP4.2 §4.15 seeds `settlement_tolerance` at 0.00 / 0.00 for a new company; ruling
  26 ก (2026-12-08) keeps the tolerances as built, 1.00 rounding / 100.00 per document (the mock seeds those). SP4.2's
  designer owns the fix; route 36 runs whatever SP4.2's initializer seeds.
- **SP0 lines still unaligned** (charter text, not edited here; listed in ADR-0006 / 0008): §5.8 "12 months from the start
  month" (ADR-0006), §5.2 item 5 (C-1), §5.9 "one click on any journal entry" (C-2).
- **SP4.2 back-fill.** `seed-ledger --all-missing` back-fills ledger rows only. The two staging companies the old
  superuser seed made also need SP4.2's initializer rows (numbering, approval policy, tolerance …) by SP4.2's own
  back-fill before route 36 replaces the seed (L8 deploy step).
- **Scheduling constraint from D-L1 ก:** SP4.8 must be live before the pilot company's first ภ.ง.ด.51 due date after its
  cut-off (D5); until then a ภ.ง.ด.51 payment can only wait as an unmatched bank line (§7).

## 15. Attempt log

- 2026-10-27 — drafted (opus designer) from SP0, the master plan (approved), SP3 (approved), the SP1c mock at main
  c4843dd (`domain/**`, `lib/api/**`, `records/**`, `descriptors/**`, `mocks/engine/{ledger,posting,journal,periods,close,commands,
  corrections,numbering,approval,invariants,log,look,paper,locks,reconcile}.ts`, `mocks/records/{accounts,posting-rules,
  dimensions,expense-categories,…}.ts`, `mocks/handlers/**`, `mocks/fixtures/{coa,posting-profiles,expense-categories}.ts`),
  the 00 / 01 / 05 / 09 group plans, briefs, reports and Opus reviews (digested), and troubles-wiki. Docs only;
  nothing built or run.
- 2026-12-11 — re-synced (opus designer, roadmap P1 task 1) with ADR-0009..0014, HAM-RULINGS-2026-12, DECISIONS.md, the
  carried items, SP0 as aligned 2026-12-10, `fixtures/golden/` (README, `scenarios.json`, `teas2-expected/`), the SP2
  plan's ADR table, SP3 (`CompanyService.cs`, `IdempotencyRunner.cs`, `Program.cs` limiter, `AuthHost`), SP4.2 §4.15,
  `deploy/` and the CI workflow. Changes: the "Re-sync 2026-12-11" table at the top. ADR-0006 / 0007 / 0008 written.
  Docs only; nothing built or run.
- 2026-12-11 — L0 steps 1–5 built (sonnet implementer, worktree T2-p1). Step 6 (FROZEN.json) was left for Ham's re-approval; done in the entry below.
  RED first: `contract/ledger.contract.test.ts` (module missing) and `close.test.ts` (409 `period.year_already_closed`). Built:
  `contract/ledger.ts` (types moved verbatim + the §5.1 deltas + `LEDGER_ERROR_CODES` (53 codes, a naming choice of this task) + `ROUTES`
  = 37 entries (rows 1–35, row 35 three entries); route 36 / `CreateCompanyBody` / `CreatedCompany` left to L8); old modules re-export;
  mock: 39 roles, 23 control roles, chart 66 → 69, rules 49 → 54 (keyless 32 → 37), `roleNames` ×5 in th / en, `posting.control_in_use`
  text per §7, `closeYear` 409 `period.year_already_closed`, `toRow` → `AccountRow`; typed `postingApi` / `dimensionApi` / `categoryApi`
  bodies, `createRecord` / `updateRecord` / `setRecordActive` typed for kind `account`. Gates: `typecheck` (incl. `gen:api`, no OpenAPI
  change), `lint` 0 warnings, `contract:check` ok, full vitest 190 files / 2971 passed / 4 skipped, e2e `accounting settings-posting
  settings-dimensions reports tax --workers=1` 459 passed.
- 2026-12-11 — L0 step 6 (sonnet implementer, worktree T2-p1): L8's contract part first, then the freeze entry. `ledger.ts`: route 36 as the 38th
  `ROUTES` entry (`POST /companies`, `rule: 'signed-in user'`, `agent: false`, idempotency required), `CreateCompanyBody`, `CreatedCompany`.
  Mock: `POST /bff/v1/companies` (`handlers/auth.ts`; `onboard(..., route36)` in `engine/auth.ts`: template `thai-sme`, no bank, no cut-off; one
  new-company slot `co-new`, so one key = that company, replay = first body, another body = 422 `idempotency.key_reused`; the per-user + key
  derived id is the backend's). `ledger.contract.test.ts`: 37 -> 38, spec rows 1–36, route 36 mock tests. `FROZEN.json` `ledger` entry
  (`ledger.ts` + `../domain/types.ts#DocType`, hash from `tools/check-contract-freeze.mjs --hash ledger`). Gates: `typecheck`, `lint`,
  `contract:check` ("contract freeze ok"), `vitest run src/contract src/mocks/engine src/mocks/records` all green. L8's other steps are not done.
- 2026-12-16 — L1 built (sonnet implementer, worktree T2-l1), round 0 then review round 1. Not committed; checklist ticks are the controller's.
  Round 0 RED: `RlsTests` + `StartupGuardTests` 8 failed / 24 on bare tables ("tenant tables without a TenantRowFactory method"); `LedgerSchemaTests` 13 of
  34 failed "No exception was thrown" (no triggers) and the catalog row count 0; `LedgerCompanyInitializerTests` 4 of 8 failed with the factory loop disabled
  (accounts 69 expected, 0 actual). Round 1 (Opus REJECT, the balance trigger watched only the entry insert): 9 of 48 failed before the fix: line appended
  to a committed entry, balanced pair appended, scope cleared / switched before COMMIT, empty entry, `SET CONSTRAINTS ALL IMMEDIATE`, four partial year_closes
  reopens; then `line_count` + the two constraint triggers + the scope check, 60 `Ledger` tests green. Also: seed year `BusinessYear(now)` (the old SQL gave 2027 for
  2026-12-31 12:00Z under TimeZone Asia/Bangkok, checked in psql), template re-sync refuses a changed hash under one version, unknown parent = count mismatch,
  `source_kind` / `kind` CHECKs (lowercase snake wire values; source_kind spelling is this task's choice: document, opening, year_close, settlement, bank_journal,
  filing, payroll_payment, test), DI factory asserted in `MeAndCompanyTests`. Gates: build -warnaserror clean; architecture 25; `Ledger` 60; SP3 set 84 + 1 skipped; vitest 6.

## Ham rulings 2026-10-27

Approved as recommended: Q-L1 (control account binding permanent once posted; the false "move with a JV" exit text replaced), Q-L2 (class-fits-role re-checked at posting), Q-L4 (reversal default date as the mock; ADR-0008), Q-L5 (checklist items of modules not live show 0 + "ยังไม่เปิดใช้"), Q-L6 (§9 into ADR-0008). Q-L3 (refuse document dates before the opening-balance cut-off) is decided in SP4.11.
