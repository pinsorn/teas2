# TEAS 2 roadmap: from today to "usable for real"

| | |
|---|---|
| Date | 2026-12-10 (W50) |
| Status | §1 definition **CONFIRMED** by Ham 2026-12-10 (manual e-Filing in MU included; trial month replaces the TEAS 1 replay). D13 decided: Scenario A. Everything else PROPOSED; open decisions in §8 |
| Scope | Everything between the repo as it stands today and one SME running its books on TEAS 2 in production; then full parity |
| Evidence | git history and PRs #1–#33, `ROUTING-LOG.md`, quota checkpoints in `docs/plans/progress/`, SP ledgers in the worktrees, specs in `docs/specs/`, `docs/research/tax/`, `fixtures/golden/`, GitHub Actions run history |
| Re-plan trigger | After the first full SP4.1 window (re-measure points per task, §3), or when any phase runs more than 50% over its likely figure |

**Units.**
- **wd (working day)** is one calendar day on which the orchestration loop actually runs with quota available. The history shows such days running 15–20 h of session time, overnight included.
- **pt (point)** is one percentage point of the 7-day Claude pool. Work stops at 85 pt (CLAUDE.md: weekly ≥ 85% means STOP, with no Codex/AGY fallback). The pool covers Fable's own orchestration tokens as well as the workers'.
- **window** is one 7-day pool period. It resets on Tuesday at 16:00 (measured on 2026-10-20 and 2026-12-15).
- Every number is marked as **measured** (with its source) or **ASSUMPTION**.

---

## 1. Definition of "usable for real" (CONFIRMED by Ham 2026-12-10)

### 1.1 Two levels

- **MU (minimum usable).** One pilot SME (VAT-registered, with payroll) keeps its books in TEAS 2 in production. Its first live month is closed and every monthly return is filed from TEAS 2 figures. Before going live, a **trial month** passes: one real month of the pilot's data, entered into TEAS 2, gives every box of every return equal to the return the accountant actually filed, to the satang. A **year-end rehearsal** on TEAS 2 test data matches expected values worked out in advance (tie-out rule, §1.2). TEAS 1 is not a reference: it never filed real returns (Ham, 2026-12-10).
- **FP (full parity).** All 119 rows of `docs/specs/SP1c-parity-checklist.md` are built or formally ruled out, and the remaining FP items in §1.5 are done.

The brief's list (documents, purchases, payroll, all filings, statements, close, audit trail) is already almost all of TEAS 1's money surface, so little can be cut from MU. MU differs from FP only by what §1.5 lists. **The year-end is rehearsed on test data, not lived.** A live year-end cannot happen before 31 Dec 2027.

### 1.2 MU acceptance criteria (an SME owner or their accountant can check each one)

| # | Criterion | How it is checked |
|---|---|---|
| U1 | Company set up from scratch: company, users and roles with TOTP, chart of accounts from the template, VAT registration, numbering series starting at the cut-off, opening balances through the wizard | OB trial balance = the closing TB of the accountant's real books at cut-off, to the satang. AR/AP open items sum to their control accounts |
| U2 | Sales chain QT → SO → DO → IV/TI → BL → RC, plus CN/DN, cancel and reissue | The TI PDF prints on the approved paper. The number-gap report is empty for every series |
| U3 | Purchases and expenses PO → PB → PV, plus PCN/PDN, WHT with 50 ทวิ, ภ.พ.36 for foreign services | The 50 ทวิ PDF uses the RD layout. WHT totals = the ภ.ง.ด.3/53 return |
| U4 | Bank: receipts and payments, deposits and advances with netting, one bank-statement format imported and reconciled | The reconciled balance = the bank statement at month end |
| U5 | Payroll: run with PIT and SSO, payslips, pay and unpay | Trial month: payslips and every ภ.ง.ด.1 / สปส.1-10 box = the returns the accountant filed for that month |
| U6 | Monthly returns ภ.พ.30 (with registers), ภ.ง.ด.1, ภ.ง.ด.3, ภ.ง.ด.53, สปส.1-10 as PDF forms, with a filing lock | Trial month: every box of every return = the return the accountant actually filed, to the satang. After filing, the period refuses changes |
| U7 | Fixed assets: monthly depreciation run, disposal | The asset register ties to the GL |
| U8 | Month close: period closed, TB, P&L and balance sheet (DBD 2.7), AR/AP aging | Aging = GL control accounts at month end. The close refuses with open items listed |
| U9 | Year-end rehearsal on a TEAS 2 test company with a full year of test data: closing entry, FS (DBD แบบ 2), ภ.ง.ด.50 add-backs and tax, CIT journal (ADR-0013), ภ.ง.ด.51, ภ.ง.ด.1ก and employee 50 ทวิ | Every figure = the expected values worked out in advance, golden-fixture style (by a blind worker from the rules, reviewed by the accountant) |
| U10 | Audit trail: every post, approval, cancel, close and reopen is logged with actor and time; append-only; visible in the viewer | Ham samples 20 events from the live month. No direct DB edit happens during the pilot |
| U11 | Golden fixtures: all scenarios in `fixtures/golden/scenarios.json` (43 today) pass through the API, none held | Runner output, all green (the runner is built in P1; it does not exist today) |
| U12 | Tier-4 live leg: a scripted leg runs on staging through the public domain, walks U2–U8 and checks numbers on screen and in the PDFs | Leg report attached to the P5 gate |
| U13 | Go-live: the pilot's first live month is closed and its returns are filed from TEAS 2 | Filing receipts from RD and SSO; sign-off by Ham and the accountant |

**Tie-out rule.** U1, U5 and U6 compare with the accountant's real books and filed returns; U9 compares with the expected values. "=" means equal to the satang. A difference is allowed only when the accountant signs it and it traces to a named cause:
- an ADR, DECISIONS ruling or form change (for example ADR-0009..0014, the new ภ.พ.30);
- an error in the filed return or the expected value. The accountant then also decides on an amended return or a corrected fixture.

An untraced difference is a TEAS 2 defect.

### 1.3 Production hosting criteria (all are part of MU)

| # | Criterion |
|---|---|
| H1 | Books are kept on a computer in Thailand, or the permission route is used and documented (D-04-3, ม.13 ว.3, R-04). Production is separate from the test stack and from other apps' databases |
| H2 | Off-box backups (database and file store) are scheduled and encrypted, RPO ≤ 24 h (ASSUMPTION; Ham sets it), and kept for at least the statutory 5 years. A restore drill passes before go-live, timed against an RTO Ham sets (ASSUMPTION: ≤ 4 h), and is repeated each quarter (SP0 §10.9) |
| H3 | Security: TLS; TOTP for every user (SP3); secrets only in the deployment environment; the startup guards pass on prod (`teas_app` NOBYPASSRLS, schema version); dependency audit has no high or critical findings; an escalated Tier-2 security review is passed; staging sits behind basic auth |
| H4 | Monitoring: an uptime probe on `/health/ready` through the public domain; alerts on errors, disk, memory, failed backups and certificate expiry |
| H5 | Releases: tagged releases (release-please per SP0 §11.8 is not set up yet), forward-only migrations, a rollback runbook (previous image plus restore) |
| H6 | The SP3 §8 deploy probe passes on prod through the public domain, not localhost |

### 1.4 Data: no migration; opening balances from the accountant's books

There is no data migration (D-03, Ham 2026-10-13; SP0 §1.4). TEAS 1 is not a data source: it never filed real returns (Ham, 2026-12-10).

- The pilot onboards fresh at a cut-off date. Its opening balances come from the accountant's real books: TB, AR/AP open items, fixed-asset register, payroll YTD and OB tax payables.
- Masters (customers, vendors, items, employees) are imported by CSV. Legal number series restart at the cut-off.
- What IS needed: the OB wizard and the masters CSV import, both in SP4.11 (§4 P5). **No replay tool.**
- **The trial month needs no helper.**
  - Its OB comes in through the wizard and its masters through the CSV import.
  - Its documents are keyed by hand through the UI by Ham or the SME. That also tests the real screens.
  - The trial company lives on production (H1), apart from the live company, because it holds real taxpayer data.
  - Contingency, outside the estimate: if the month is too large to key by hand (A16), add one task for a spreadsheet → API entry script (+5 / 7 / 10 pt).
- **Cut-off consequence (Ham decides, §8 D5).**
  - A 1 January cut-off is the cleanest, but it is too early for this plan.
  - A cut-off later in the year needs P&L YTD balances from the accountant's books in the OB TB, so that the year's ภ.ง.ด.51 and ภ.ง.ด.50 can be computed in TEAS 2. SP1c AC3 does not settle this.
  - The alternative keeps the accountant's current books as the book of record until 1 Jan 2028. The trial month still runs in 2027.

### 1.5 What FP adds over MU

- SP4.10 Connect: OAuth 2.1, REST v1, agent policy and review protocol.
- The 8 deferred flexibility rows: FG-01b, 05c, 06a, 06b, 07b, 10f, 11b, 16. FG-10h custom fields was dropped by Ham at SP2 Q-M5. Each row needs a mock screen Ham approves first.
- The 3 PARTIAL rows: FG-10c branches, 10d tax codes, 10g approval chains.
- RD Prep "Format กลาง" and SSO export files, once an upload test proves RD and SSO accept them (R-18).
- ภ.พ.01 and ภ.พ.09 forms.
- More bank formats.
- The first **real** fiscal year closed in TEAS 2, with ภ.ง.ด.50 filed from it.

MU files by keying TEAS 2's figures into RD e-Filing and SSO e-Service by hand (confirmed by Ham 2026-12-10, D1).

---

## 2. Current state (measured 2026-12-10)

### 2.1 Built and merged on `main`

| Item | Evidence |
|---|---|
| SP0 charter and diagrams; SP1ab design system (PR #4) and SP1b gate (PR #5) | approved 2026-10-13 to 10-15 |
| SP1c complete mockup on MSW mock data: 11 groups, 53 plan tasks, PRs #7–#17; signed off by Ham 2026-10-26 | parity tally §5: 104 BUILT (all 77 TEAS 1 rows), 3 DROPPED, 3 PARTIAL, 9 MISSING deferred (8 after FG-10h was dropped) |
| Next.js security upgrade (PR #18); SP2 master plan; SP3, SP4.1 and SP4.2 specs approved 2026-10-27 | `docs/plans/2026-10-27-sp2-contract-freeze.md` |
| SP3 platform, tasks P0–P11 code (PRs #21–#32). Covers tenancy and RLS (`teas_app` NOBYPASSRLS, startup guards); server-side sessions with TOTP; a catalog of 144 permissions; errors, idempotency, concurrency and audit; OpenAPI → TS conformance; Dockerfiles; a hybrid compose stack; the staging runbook | Integration 334/334 at P11b. Backend 49 `.cs` files (7 migrations), 31 test files. Frontend 424 source files, 190 unit-test files, 51 e2e specs |
| CI: `backend.yml` (jobs `build` and `compose`, the hybrid stack in Docker) and `frontend.yml` | last run on `main`, 2026-10-28: all success (`gh run list`) |
| Frozen contract: **platform only** | `frontend/src/contract/FROZEN.json` (approved 2026-10-27) |
| SP-R tax research closed 2026-12-10: ADR-0009..0014, DECISIONS answered | PR #33, open |

### 2.2 Specified, not built

- **SP4.1 Ledger:** tasks L0–L7.
- **SP4.2 Masters and document engine:** D0–D9, plus D10, the flexibility rows (FP).

Both were approved on 2026-10-27, before SP-R closed, so neither has absorbed ADR-0009..0014 yet. ADRs 0006–0008, which the SP2 plan lists, were never written.

### 2.3 Not specified

SP4.3 Sales, SP4.4 Purchase, SP4.5 Settlement and bank, SP4.6 Assets and schedules, SP4.7 Payroll, SP4.8 Tax filings, SP4.9 Reports, SP4.10 Connect, SP4.11 Onboarding and import, and SPz (hardening and launch). That is **9 module specs plus SPz**.

### 2.4 Open checkboxes (counted 2026-12-10, `- [ ]` / `- [~]` / `- [x]`)

| File | Open | Partial | Done | Note |
|---|---|---|---|---|
| `docs/specs/SP3-platform.md` | 19 | 4 | 18 | P11: 5 open (staging deploy and §8 probe, deploy settings, DoD, demo). DoD: 12 open. P11a and P11b/c (the escalated Tier-2 fixes) are merged but not ticked |
| `docs/specs/SP4.1-ledger.md` | 31 | 0 | 0 | not started |
| `docs/specs/SP4.2-masters-documents.md` | 35 | 0 | 0 | not started |
| `docs/specs/SP1c-parity-checklist.md` | 2 | 0 | 0 | deferred rows. A stale second totals block sits at lines 33–37 |
| `docs/plans/2026-10-14-sp-r-tax-research.md` | 9 | 1 | 22 | closes with PR #33 |

Plan files for merged work still carry unticked boxes (sp1ab plan 92 open; SP1c plans 39 open and 148 done). That is bookkeeping, not remaining work.

### 2.5 In flight or unmerged

- **PR #33** (SP-R): backend CI green; frontend CI was still running at 04:56Z.
- **One-resource Coolify test stack:** branch `claude/project-thread-y6c2b2` (2026-12-09), live as a test resource.
  - Its API has no public route, so SP3 §8 probe steps cannot pass on it.
  - It is not the SP3 staging gate.
- **11 SP3 routing rows** are not committed.
- **One open `troubles-wiki.md` item:** the Playwright mock suite fails `settings-company-users` loading/error ×3.
- **`STATUS.md`** is stale (last update 2026-10-28).

### 2.6 External inputs outstanding

| Input | State |
|---|---|
| `ACCOUNTANT-QUESTIONS.md` | 84 questions in 16 sections, written 2026-10-28, **0 answered** |
| SP-R carried items | 38 items plus D-04-3, waiting on evidence (`docs/research/tax/README.md`) |
| R-18 filing files | RD Prep acceptance of Format กลาง V2.0 is unproven. A new ภ.พ.30 form has applied since 1 Mar 2569 and its box list was not obtained. The SSO layout was not found. A new สปส.1-10 form came under a 2568 notice |
| RD/SSO PDF templates | TEAS 1 holds 17 AcroForm PDFs (verified on disk). The ภ.พ.30 and สปส.1-10 ones may predate the new forms |
| R-20 VAT rate | 7% runs to 2027-09-30. The rate after that is unresolved |
| D-04-3 hosting in Thailand | open |
| Golden fixtures | 43 scenarios; 18 have TEAS 1 captures. S-11, S-17, S-20 and S-33 are held on item 52; S-27..S-31b are held until their module specs exist |

---

## 3. Estimation method

### 3.1 Measured history

| Measure | Value | Source |
|---|---|---|
| Merged PRs | 32 (#1–#32): W42 15, W43 1, W44 16 | git / GitHub |
| Logged dispatch rows | 131: W42 68 (10-14..10-18), W43 12, W44 18 (+11 uncommitted), **W45–W49 0**, W50 33 | `ROUTING-LOG.md` |
| Active weeks | 4 of the 9 weeks since 2026-10-12 | same |
| SP1c (frontend on mock) | 53 plan tasks in 7 active days ≈ 7.6 tasks/day | SP1c plans, git |
| SP3 (backend platform) | 12 task units (P0–P11 incl. P11a/b/c) in ~20 h elapsed (10-27 10:16 → 10-28 06:14, one 5-hour wait included) | SP3 commits |
| SP3 REJECT rounds | 23 over 11 tasks = **2.1 per task**. The first tasks of a new layer took the most (P0 5, P1 4, P2 3) | `T2-sp3/.superpowers/sdd/sp3/progress.md` |
| Cost of one REJECT round | 1 fix + 1 re-review dispatch; 10–30 min elapsed (measured); ≈ 2–2.6 pt (derived from §3.2) | SP3 commit spacing |
| SP-R W50 | Tasks 7–11 in 3 days, with 4 Opus review rounds on Task 10 | SP-R ledger |

### 3.2 Quota anchor (W42) and capacity

**Readings in the window that reset on 2026-10-20 at 16:00 (so it started 10-13 at 16:00):** 10-17 10:42 17%; 10-18 21:17 69%; 10-19 03:25–07:00 80→84%; 10-19 09:45 **85%, STOP**.

**Derivation:**
- 85 − 17 = **68 pt over 47.05 h**, so 1.45 pt/h, or **34.7 pt per 24 h of peak work**. A full 85 pt pool lasts **2.45 days at peak**.
- ~66 rows were logged in that interval (10-17 after 10:42, all 35 of 10-18, 10-19 before 09:45): **1.03 pt per logged row**. About 19 SP1c plan tasks finished in it (groups 06–09 and AC7a–c), so **3.6 pt per frontend plan task**, each with an Opus review.
- The brief's "68 dispatches" is ISO W42's row count (1+1+8+23+35). The 17→85% interval straddles W42 and W43 and holds about 66 rows. The two 68s coincide; points per row comes out at ≈ 1.0 either way.
- **Excluded:** the first 17 pt (10-13 16:00 → 10-17 10:42) covered ~30 SP1c tasks, of which only 10 rows were logged. Part of that work ran on Codex (a separate pool, per the 10-14 checkpoint), and 5-hour waits paced it. It does not reconcile, so it is not used.
- **Second point (W50):** 41 pt by 12-10 12:25 for 28–33 rows gives 1.2–1.5 pt per row (docs and research dispatches, Opus-heavy).

**Cost of an SP4 backend money task (ASSUMPTION, derived):**

| | Low | Likely | High |
|---|---|---|---|
| REJECT rounds R | 1.5 | 2.1 (SP3) | 3 |
| Dispatches = 2 + 2R | 5 | 6.2 | 8 |
| pt per dispatch | 1.0 (W42) | 1.15 | 1.3 (W50) |
| **pt per build task** | **5** | **7** | **10** |
| Build tasks per 85 pt window | 17 | 12 | 8.5 |
| Pace while quota lasts (tasks/wd; SP3 did 12 units in ~20 h) | 8 | 6 | 4 |

**Module overhead (ASSUMPTION; none of these costs was measured):**
- Spec: 3 / 5 / 8 pt; re-syncing an existing spec, 2 / 3 / 5.
- Escalated Tier-2: 5 / 6 / 10.
- Tier-4 leg: 3 / 5 / 8.
- **Per module: 11 / 16 / 26 pt.**
- Gate days per module (consolidated gate, escalated review, deploy, Tier-4, Ham sign-off): 0.5 / 0.75 / 1.5 wd.

**Conclusion: quota binds, not pace.** At the likely 7 pt/task, 12 tasks fill a window, and at 6 tasks/wd they take about 2 wd. The rest of the window sits behind the 85% stop. **Calendar time is therefore set by total points ÷ 85 per window.** Working days measure effort, not dates.

### 3.3 Calendar: the 85% stop and idle weeks

- **Measured stop loss:** one stop, 10-19 09:45 → 10-20 16:00 = 1.3 days. It was short because the first 4 days of that window burned slowly.
- **Projected stop loss:**
  - likely ~3.2 wd of work per window (29 wd over ~9 windows, §5);
  - so ≈ 3.8 calendar days per window behind the stop;
  - ≈ **31 days over the ~8 windows to MU feature-complete**.
- **Those days are not lost if Ham's work goes into them.** Coolify, approvals, mock reviews, accountant follow-up and pilot data all fit there (§8).
- **Idle weeks are separate from the stop:** W43 after the reset (~5.5 days) and W45–W49 (5 weeks) were idle without hitting it.
- **Plan of record, Scenario A** (Ham, 2026-12-10, D13): work every week, one window per calendar week, plus one idle week at New Year (A14).
- **Sensitivity only:** at the observed cadence (4 active weeks in 9) the calendar stretches to windows × 2.25.

---

## 4. Phases

Each module spec is written by opus-designer during the previous phase. Fable reviews it and Ham approves it before the phase starts. Its cost sits in that module's overhead. Tasks are at plan-task level. Counts for unspecified modules are **ASSUMPTION** (drawn from the SP0 §11.4 scope lists and SP1c's matching groups).

### P0 — Close-out and staging runway

**Goal:** SP3 really done, on a real staging deploy through the public domain.

**Tasks:**
1. Merge PR #33 once CI is green.
2. Paperwork (Haiku): refresh `STATUS.md` and commit the 11 SP3 routing rows; tick SP3 P11a/b/c with evidence; remove the stale parity totals block.
3. Fix or close the open Playwright `settings-company-users` failure (Sonnet).
4. Build the staging topology Ham picks (D3). The recommended option is the live one-resource test stack with public API path routes, merged to `main`.
5. First staging deploy from `main`, then the SP3 §8 probe through the public domain. Turn on auto-deploy on `main`; basic auth on the web router only.
6. SP3 DoD: 12 boxes, plus a demo to Ham.

**Entry:** Ham signs in to Coolify (there is no SSH; untick Docker Cleanup in any delete or stop dialog).

**Exit / gates:** CI green on `main`; the §8 probe green on the public domain; `SP3-platform.md` has 0 open boxes; `STATUS.md` is current.

**Estimate:** **1 / 2 / 4 wd**; **8 / 12 / 20 pt** (6 light tasks at about 2 pt each). The high case covers the first Docker builds of both images outside CI and Ham's Coolify time. It fits in the current window, which has 44 pt left.

**Parallel:** items 2 and 3 run alongside items 4–5 (different files, no test DB).

### P1 — Ledger, masters and document engine (SP4.1 + SP4.2)

**Goal:** the posting kernel and the document engine that every money module goes through, live on staging.

**Tasks:**
1. Re-sync both specs with SP-R: ADR-0009..0014, the CIT journal owner (ADR-0013 unblocks golden S-31), the carried items that touch the ledger or documents; write or retire ADRs 0006–0008. Ham re-approves both specs.
2. SP4.1 L0–L7 (8 tasks): contract freeze, schema and RLS, posting kernel, COA, posting rules and dimensions, close/reopen and year close, TB/GL/GJ, then the live switch and gate.
3. **A company-create command through the API** (pulled from SP4.11, 1 task). SP3 has only a test `CompanyFactory` and the bootstrap CLI; L1 adds the company initializer but no route. Staging and Tier-4 data may only come in through the UI or API (working rule), so this is needed now.
4. SP4.2 D0–D9 (10 tasks). D0 needs the approvals-page mock screenshot before the freeze.
5. **Golden-fixture runner** (1 task): run scenarios through the API and compare with `teas2-expected`. None exists today; the L6 golden test compares a ledger model from the mock, not the scenarios.

**Entry:** P0 exit; Ham re-approves the specs; `acceptance-tester` is engaged for L2 (money kernel).

**Exit:** L7 and D9 gates, each with an escalated Tier-2 review and a Tier-4 leg on staging; the golden runner green on every scenario that SP4.1/4.2 cover; the ledger and documents contracts frozen.

**Estimate:** 20 build tasks × 5 / 7 / 10 = 100 / 140 / 200 pt, plus 2 re-syncs, 2 escalated reviews and 2 Tier-4 legs = 20 / 28 / 46, **= 120 / 168 / 246 pt (1.4 / 2.0 / 2.9 windows)**. Working days: 20 tasks at 8 / 6 / 4 per wd plus 2 gates → **4 / 5 / 8 wd**; the high case allows for a REJECT storm like SP3 P0's on the L2 kernel.

**Parallel:** L and D tasks share the test DB, so they run in sequence (the CLAUDE.md shared-DB rule). L0 and D0 (frontend contract) can overlap backend L1. Specs for SP4.3 and SP4.4 are written during this phase.

### P2 — Sales and Purchase (SP4.3 + SP4.4)

**Goal:** the sales and purchase chains, live, with VAT (ADR-0014), WHT (ADR-0010) and the CN cap (ADR-0011).

**Tasks:**
- **SP4.3 (~9, ASSUMPTION):** QT / SO / DO; IV / TI issue; BL / RC; CN / DN (ADR-0002, ADR-0011); cancel / reissue; AR settlement; VAT per rate; **the first Gotenberg render of a TI on staging** (ADR-0001: the wiring is untested and the dev box has no Docker); gate.
- **SP4.4 (~9):** PO; PB; PCN / PDN; PV; WHT engine and 50 ทวิ; ภ.พ.36; AP settlement; expenses; gate. FG-07b goes in only if Ham approves its mock; otherwise it moves to P7.

**Entry:** P1 exit; SP4.3 and SP4.4 specs approved; accountant answers for the VAT, WHT, CN/DN and ภ.พ.36 sections, or Ham accepts the interim rulings tagged "pending accountant" (D6).

**Exit:** both gates, with escalated Tier-2 and Tier-4 legs; the sales and purchase golden scenarios green, with held scenarios unfrozen as their specs land.

**Estimate:** 18 × 5 / 7 / 10 = 90 / 126 / 180 pt, plus 2 × module overhead 22 / 32 / 52 **= 112 / 158 / 232 pt (1.3 / 1.9 / 2.7 windows)**; **4 / 5 / 8 wd**.

**Parallel:** SP4.3 and SP4.4 can each have their own worktree and test DB. That only saves elapsed time inside a window; it saves no points.

### P3 — Settlement and bank, assets, payroll (SP4.5, SP4.6 MU part, SP4.7)

**Goal:** money moves through the bank, assets depreciate, and payroll runs and files.

**Tasks:**
- **SP4.5 (~6):** deposits and advances with netting (ADR-0012); settlement differences; one bank-statement import format; reconciliation; paying from bank lines; gate.
- **SP4.6 MU (~4):** FA register and depreciation runs; disposal with a TI; recurring templates and amortisation schedules; gate.
- **SP4.7 (~6):** employees; a run with the PIT/SSO engine and the YTD chain; pay / unpay and payslip; ภ.ง.ด.1 / 1ก (ADR-0009); สปส.1-10; employee 50 ทวิ.

**Entry:** P1 exit (payroll needs only the ledger, so SP4.7 may start right after P1); SP4.5 also needs P2's settlement links; the three specs approved, plus accountant answers for the payroll and deposit sections.

**Exit:** three gates; golden payroll and deposit scenarios green.

**Estimate:** 16 × 5 / 7 / 10 = 80 / 112 / 160 pt, plus 3 × overhead 33 / 48 / 78 **= 113 / 160 / 238 pt (1.3 / 1.9 / 2.8 windows)**; **4 / 5 / 9 wd**.

**Parallel:** SP4.7 alongside P2, if the order is changed to de-risk payroll earlier. Points are unchanged.

### P4 — Tax filings and reports (SP4.8 MU part, SP4.9)

**Goal:** every MU return and statement, produced from the ledger and frozen at filing.

**Tasks:**
- **SP4.8 MU (~7):** ภ.พ.30 with registers and a filing lock; ภ.ง.ด.3 / 53 (and 2 / 54); the ภ.พ.36 return; ภ.ง.ด.50 / 51 with add-backs and the CIT journal; port of the 17 AcroForm PDFs (§2.6) with the ภ.พ.30 and สปส.1-10 forms refreshed; paying a filed return from a bank line; gate.
- **SP4.9 (~5):** FS (DBD 2.7) by dimension with comparatives; aging and statements tying to the GL; summaries and outstanding PO; number-gap and audit-log viewer; gate.

**Entry:** P2 and P3 exits; **the current official ภ.พ.30 and สปส.1-10 PDFs in hand** (D8); accountant answers for the filing sections, including section 16 (online files, R-18).

**Exit:** two gates. Golden S-27..S-31b green; they unfreeze across P1–P4 as the ledger, SP4.3, SP4.4, SP4.5 and SP4.8 specs land.

**Estimate:** 12 × 5 / 7 / 10 = 60 / 84 / 120 pt, plus 2 × overhead 22 / 32 / 52 **= 82 / 116 / 172 pt (1.0 / 1.4 / 2.0 windows)**; **3 / 4 / 6 wd**.

**Parallel:** SP4.9 reports can start once P2 posts real documents; SP4.8 waits for P3 payroll. The SP4.11 and SPz specs are written during this phase.

### P5 — Onboarding, production, trial month and year rehearsal (SP4.11 MU part, SPz)

**Goal:** a company can start in production. A real trial month proves the returns and a test year proves the year-end.

**Tasks:**
- **SP4.11 MU (~4):** the OB wizard — TB (with P&L YTD if D5 picks a mid-year cut-off), AR/AP open items, FA register, payroll YTD, OB tax payables; masters CSV import; series start at cut-off; the onboarding wizard UI over P1's company-create command.
- **SPz (~10):** a production environment that meets H1; backups and a restore drill (H2); monitoring (H4); a security review with an escalated security lens and dependency audit (H3); the release process (H5); golden all-green with no held scenario (U11); the **trial-month leg** (U5, U6), which sets up the trial company on production and builds the box-by-box comparison sheet against the filed returns, with defect triage; the **year test-data script** through the API (12 months of documents, 12 payroll runs, depreciation, year-end adjustments); the **expected values**, worked out in advance by a blind worker from the rules and reviewed by the accountant; the **year rehearsal** run and comparison (U9).
- **Delta from the replay plan: 0 tasks, 0 pt.** Out: replay tool (2), month replay, year replay. In: trial-month leg, year test data, expected values, year run.
- Ham's hand entry of the trial month is Ham time, not quota (A16). It runs inside P5 once production is up.

**Entry:** P4 exit; D5 (pilot and cut-off), D7 (hosting) and D16 (trial month and the accountant's copies) decided; golden fixtures README item 52 resolved, which holds S-11/S-17/S-20/S-33 (D15). If item 52 is late, Ham freezes those four on the interim ruling or waives them in writing.

**Exit:** U1–U12 and H1–H6 pass; Ham and the accountant sign the go-live checklist.

**Estimate:** 14 × 5 / 7 / 10 = 70 / 98 / 140 pt, plus SP4.11 overhead 11 / 16 / 26 and the SPz spec and security review 8 / 11 / 18 **= 89 / 125 / 184 pt (1.0 / 1.5 / 2.2 windows)**; **3 / 4 / 7 wd**. Production provisioning lead time after D7 is UNMEASURED (A15).

**Parallel:** SP4.11 alongside the SPz infrastructure tasks (production, backups, monitoring). The trial month comes after both. The year test data and expected values can start during P4. If the trial-month entry and sign-off spill past P5, go-live moves a whole month.

### P6 — Go-live: the pilot's first live month (MU exit)

**Goal:** U13.

**Tasks:** go-live checklist on the 1st of a month (OB = the accountant's closing TB, users and roles, a backup verified); the SME operates the month; month-end close; file the returns from TEAS 2 (ภ.ง.ด.1/3/53 and สปส.1-10 by the 15th, ภ.พ.30 by the 23rd, A12); fix defects as they surface.

**Estimate:** **20 / 40 / 80 pt**; **2 / 4 / 8 wd**, spread across the month (ASSUMPTION: a live leg elsewhere found 3 defects that a green suite missed, CLAUDE.md 2026-07-30). **Calendar-bound:** about 7.5 weeks from cut-off to the last return.

**Entry:** P5 exit and D12 signed. **Exit:** U13. **Parallel:** P7 build work.

### P7 — Full parity

**Goal:** the FP items of §1.5. **Entry:** MU feature-complete (P5); the SP4.10 spec approved; each flexibility row's mock approved (D10). **Parallel:** runs during P6, but P6 defect fixes come first.

**Tasks:** SP4.10 Connect (~6: OAuth 2.1, REST v1, agent policy and review, FG-01b bell); 7 flexibility rows (~7, each after Ham approves its mock); RD Prep and SSO export files after an upload test (~3); ภ.พ.01 / 09 (1); the 3 PARTIAL rows (~3).

**Estimate:** 20 × 5 / 7 / 10 = 100 / 140 / 200 pt, plus overhead 19 / 27 / 44 **= 119 / 167 / 244 pt (1.4 / 2.0 / 2.9 windows)**; **4 / 5 / 8 wd**. It can interleave with P6.

**Exit, calendar-bound:** the first real fiscal year closed in TEAS 2 (FY2027 closes on 31 Dec 2027) and ภ.ง.ด.50 filed from it (due by the end of May 2028). **FP is therefore ~Q1–Q2 2028**, whatever the build speed.

---

## 5. Critical path and total

**Dependency chain:**
```
P0 → P1 (kernel) → P2 (VAT, WHT) ─┐
          └──────→ P3 (payroll) ──┴→ P4 (returns) → P5 (prod, trial month, year rehearsal) → P6 (live month) = MU → P7 → real year-end = FP
```

External inputs on the path: accountant answers before the P2–P4 specs freeze; current forms before P4; D-04-3 and the cut-off decision before P5.

**Since the weekly pool binds, the critical path in calendar terms is the total points, in order.**

| Phase | wd (low / likely / high) | pt (low / likely / high) |
|---|---|---|
| P0 | 1 / 2 / 4 | 8 / 12 / 20 |
| P1 | 4 / 5 / 8 | 120 / 168 / 246 |
| P2 | 4 / 5 / 8 | 112 / 158 / 232 |
| P3 | 4 / 5 / 9 | 113 / 160 / 238 |
| P4 | 3 / 4 / 6 | 82 / 116 / 172 |
| P5 | 3 / 4 / 7 | 89 / 125 / 184 |
| P6 | 2 / 4 / 8 | 20 / 40 / 80 |
| **MU total** | **21 / 29 / 50 wd** | **544 / 779 / 1172 pt = 6.4 / 9.2 / 13.8 windows** |
| P7 (FP build) | 4 / 5 / 8 | 119 / 167 / 244 |

**Calendar for P0–P5 (feature-complete).** The P0–P5 points are 524 / 739 / 1092, less the 44 pt left in the current window. That leaves 5.6 / 8.2 / 12.3 windows from 2026-12-15.

**Plan of record: Scenario A** (every week, D13), plus the New Year week.

| | Low | Likely | High |
|---|---|---|---|
| Feature-complete (P0–P5) | ~2027-01-30 | ~2027-02-17 | ~2027-03-18 |
| Go-live (next 1st of a month; needs the trial month signed) | 2027-02-01 | 2027-03-01 | 2027-04-01 |
| **MU** (first live month's ภ.พ.30 filed) | **~2027-03-23** | **~2027-04-23** | **~2027-05-23** |
| FP | real FY2027 close plus ภ.ง.ด.50 → ~Q1–Q2 2028 | | |

**Sensitivity:** at the observed cadence of 4 active weeks in 9, MU would land around ~2027-05-23 / 06-23 / 08-23. The low go-live leaves 2 days after feature-complete; a trial month that slips there moves it to 2027-03-01.

**Main drivers, largest first:**
1. **Keeping the weekly cadence** (D13). Every skipped week moves every date by one week.
2. **pt per SP4 task.** The low/high band (5–10 pt) is assumed, not measured. The history spreads about 6× on similar work: 17 pt for ~30 tasks early in the W42 window, against 3.6 pt per task at the anchor. The error is more likely to push the total up than down. Re-measure after the first SP4.1 window.
3. **Accountant answers and the current forms.** These gate specs, not code.
4. **Defects from the first live deploy and Tier-4 legs.**

**Dated constraints inside the range:** ภ.ง.ด.51 for FY2027 is due around the end of August 2027; VAT 7% ends on 2027-09-30 (R-20); Songkran (13–15 April 2027) falls inside the likely P6.

---

## 6. Assumptions

1. The usable weekly pool is 85 pt and resets Tuesday 16:00. It includes Fable's own tokens. No other project uses it during TEAS 2 weeks. That project share is UNMEASURED.
2. SP4 dispatches cost 1.0 / 1.15 / 1.3 pt. Measured: 1.03 on W42 frontend work and 1.2–1.5 on W50 docs work. Backend money tasks were never measured.
3. SP4 REJECT rounds run 1.5 / 2.1 / 3 per task. SP3 measured 2.1, highest on a layer's first tasks.
4. Dispatches per task = 2 + 2R (implement, review, then a fix and a re-review per round).
5. Task counts for SP4.3–SP4.11 and SPz are estimates from SP0 §11.4 and the SP1c groups; no spec exists yet.
6. Module overhead is 11 / 16 / 26 pt and gate days are 0.5 / 0.75 / 1.5 wd. Neither was measured.
7. Pace while quota lasts is 8 / 6 / 4 build tasks per wd (SP3 did 12 units in ~20 h).
8. Ham answers an approval or gate within 1 wd. Observed latency ranged from same-day to one week; it was never measured systematically.
9. Codex and AGY take only review and research at 5-hour pressure. They are no fallback at weekly ≥ 85% (CLAUDE.md).
10. Tests run sequentially on one scratch PG cluster per worktree (the `troubles-wiki.md` recipe on port 5433).
11. MU files by keying figures into RD e-Filing and SSO e-Service from TEAS 2's PDFs and screens; export files are FP. This is now a decision (Ham, D1), not an assumption.
12. Due dates are the 15th for WHT and SSO and the 23rd for ภ.พ.30 by e-filing. This assumes the e-filing extensions continue in 2027.
13. The pilot is one VAT-registered SME with payroll and no multi-currency or branches (those rows are DROPPED or PARTIAL).
14. One idle week at New Year 2027 in Scenario A, which is the plan of record (D13).
15. Production can be provisioned within one week of D7. UNMEASURED.
16. The trial month is a recent month the accountant has already filed. Ham supplies copies of its returns and the books behind its OB. Its documents can be keyed by hand in ≤ 3 Ham days; the document count is UNMEASURED. Above that, the §1.4 contingency script applies.
17. The plan starts on 2026-12-10, with 44 pt left in the window that resets on 2026-12-15.

---

## 7. Risks

| # | Risk | L | I | Mitigation |
|---|---|---|---|---|
| R1 | **Tax evidence still pending** (38 SP-R items, R-18 files, R-20 VAT rate) makes a filing figure wrong | H | H | Build on the recorded interim rulings, and tag each pending item in its module spec. Go-live is blocked only on the items in the pilot's scope. The trial month (U5/U6) ties to returns the accountant actually filed; U9 ties to expected values worked out in advance |
| R2 | **Accountant answers late** (84 open since 2026-10-28) | H | H | Ham triages now: map the questions to P2/P3/P4 specs and set a reply date (D6). If late: use the interim ruling tagged "pending accountant". Specs and code proceed; go-live waits |
| R3 | **RD/SSO templates out of date** (new ภ.พ.30 since 1 Mar 2569; new สปส.1-10 under a 2568 notice) | M | H | Ham downloads the current official PDFs before P4 (D8). The rest of TEAS 1's 17 templates are reused. If the forms are late, MU shows the ภ.พ.30 / สปส.1-10 box figures on screen for keying and the PDF follows. Exports stay FP until an upload test passes |
| R4 | **Hosting D-04-3 unresolved** | M | H | Decide by the end of P2 (D7). R-04 Rec A is a Thailand-resident copy. This blocks go-live, not the build |
| R5 | **Quota**: the pool binds (~9 windows); other projects share it; the 85% stop | H | M | Put Ham's work in the stop days. Re-measure after the first SP4.1 window. Keep the weekly-stop rule |
| R6 | **Scope creep**: the 8 deferred flexibility rows, 3 PARTIAL rows, new asks mid-build | M | M | The MU list is frozen by §1. Flexibility rows go to P7 unless Ham moves one. Any addition is re-estimated in this file first |
| R7 | **Tier-4 and first-deploy defects found late**: first ever Docker builds outside CI, untested Gotenberg wiring, no live leg yet | H | M | A Tier-4 leg at every module gate from P1. The first PDF render in P2, not P4. The P0 deploy happens before any money code |
| R8 | **Ham as the single operator** (Coolify, approvals, mock reviews, accountant liaison, trial-month entry, pilot data) | H | H | Batch Ham's tasks into stop days. Keep a Ham queue in `STATUS.md`. The rule that green, reviewed PRs merge stands. Decision deadlines are in §8 |
| R9 | **REJECT storm on the ledger kernel** (SP3 P0 took 5 rounds; L2 is harder) | M | H | Re-sync the spec first. Use acceptance-tester on L2. Escalate to fable-designer after 2 failed rounds |
| R10 | **Cut-off design**: a mid-year cut-off needs P&L YTD in the OB TB, which SP1c AC3 does not settle | M | H | Ham decides D5 during P1, so that the SP4.11 spec covers it |
| R11 | **Statutory change mid-build** (the VAT rate after 2027-09-30, new forms) | M | M | Use dated rate settings. Check before 2027-09-01 (D14) |
| R12 | **Idle weeks recur** (the W45–W49 pattern) | M | H | Ham committed to every week (D13, Scenario A). Each skipped week moves every date by one week. The §5 sensitivity line shows the fall-back |
| R13 | **The test server has limited headroom** for staging builds | L | M | Production stays separate (H1). Check the server's capacity before adding staging resources |

---

## 8. What Ham must decide or do, and when

| # | Decision or action | Needed by | Blocks |
|---|---|---|---|
| D1 | ~~Confirm the MU/FP definition~~ **Confirmed by Ham 2026-12-10**, including manual e-Filing in MU and the trial month in place of the TEAS 1 replay | done | — |
| D2 | Merge PR #33 | now | P1 re-sync |
| D3 | Pick the staging topology (options below) and give a Coolify session for the first deploy | this window (before 12-15) | P0 |
| D4 | Approve moving company-create from SP4.11 into P1 | P1 start | P1 Tier-4 |
| D5 | Pick the pilot company and the cut-off approach: either the 1st of a month with P&L YTD from the accountant's books in the OB, or the accountant's current books stay the book of record until 1 Jan 2028 | end of P1 (~early Jan 2027) | SP4.11 spec, P5 |
| D6 | Chase the accountant and agree reply dates per section: VAT/WHT/CN/ภ.พ.36 before the P2 specs freeze, payroll/deposits before P3, filings before P4 | now | P2–P4 specs, go-live |
| D7 | Hosting D-04-3: a Thailand-resident production host or the permission route; provider; budget; RPO/RTO/retention targets | end of P2 (~late Jan 2027) | P5 |
| D8 | Obtain the current official ภ.พ.30 (2569) and สปส.1-10 (2568) PDFs | before P4 (~early Feb 2027) | P4 |
| D9 | Approve each module spec (SP4.3–SP4.11, SPz), about half a day each | the start of each phase | that phase |
| D10 | Approve the mock screens for the flexibility rows, or rule them out | before P7 | P7 |
| D11 | ~~Allow a read-only export of one closed TEAS 1 month and one fiscal year~~ **Removed by Ham 2026-12-10**: TEAS 1 never filed real returns. The trial month (D16) replaces it | — | — |
| D12 | Sign the go-live checklist with the accountant | end of P5 | P6 |
| D13 | **Decided by Ham 2026-12-10: Scenario A**, every week. It is the plan of record in §5 | done | — |
| D14 | The VAT rate after 2027-09-30 | 2027-09-01 | correct ภ.พ.30 from October 2027 |
| D15 | Resolve golden fixtures README item 52 (it holds S-11, S-17, S-20 and S-33), or freeze or waive those scenarios in writing | before P5 | U11 |
| D16 | Trial month: pick a recent month the accountant has filed; supply copies of its returns and the books behind its OB; key its documents by hand, or have the SME do it (A16) | pick and copies before P5; entry during P5 | U5, U6, go-live |

**D3 staging options** (Ham signs in to Coolify himself; no SSH; untick Docker Cleanup):
- **(a) Recommended. The live one-resource test stack, with public API routes, merged to `main`.**
  - What: `deploy/compose.coolify.yml` (branch `claude/project-thread-y6c2b2`) gives the `api` service the six path-prefixed routes of runbook §5; the PR merges it and the resource deploys from `main`.
  - Cost: 1 small task, ~3–5 pt.
  - Blocker: per-service path domains in a Coolify compose are untried; the stack's seed runs as superuser until P1's company-create route replaces it.
  - From Ham: set the `api` domains, switch the resource to `main` with auto-deploy, open a container terminal for the probe's `psql` steps.
- **(b) The four-resource runbook on `main`** (`deploy/README.md`, "API staging runbook").
  - Cost: ~2–6 pt of fixes, plus ~2 h of Ham's set-up (4 resources, env vars, database roles, migrator-before-API ordering by hand on every deploy).
  - Blocker: §6 needs `docker run` on the host (there is no SSH), and none of it has ever run.
- **(c) The test stack as it is, with the probe run inside it.**
  - Cost: ~1–2 pt, nothing new from Ham.
  - Blocker: it fails H6 and the public-domain probe rule. Stopgap only.
- **(d) No staging until the production host exists (D7).**
  - Cost: 0 pt now.
  - Blocker: P1–P4 gates lose their Tier-4 legs (R7).
