# ACCOUNTANT-QUESTIONS map (internal)

Internal key for `ACCOUNTANT-QUESTIONS.md`. Source ids: `D-NN-n` and `S-NN-n` and `P-NN` are from `docs/research/tax/DECISIONS.md`.
`path:line` is an `[SP-R]` marker found by `grep -rnF "[SP-R"` over the main repo `Y:\ClaudePlayground\TEAS2` (excluding `node_modules`, `.git`, `.next`); a marker line that holds several items is listed once, on the row of its first item, with a note naming the other rows.
Not every question has a marker; not every marker has a question (see "Excluded").

## 1. Questions (ข้อ -> source)

| ข้อ | source id(s) | note |
|---|---|---|
| 1 | D-01-1; `docs/specs/SP0-charter.md:362` | VAT per line (built, I2) vs once on taxable total (Ham ruling 2026-12-08 round 3: once per rate on the total, ADR-0014) |
| 2 | D-01-2 | CN/DN rounding; Ham decided rule B 2026-10-14, asked as confirmation |
| 3 | D-01-3 | baht-fraction exemption (พ.ร.ฎ. 10 ม.5) effect on ภ.พ.30/36 payable (Ham ruling 2026-12-08 round 3: a ภ.พ.30 payment drops the satang to other income, ADR-0014) |
| 4 | D-02-1 | ม.82/16 gross-turnover registrants: in scope? asked as practice question |
| 5 | D-02-2 | pre-printed legends / rubber stamp claim (unverified) |
| 6 | D-03-1 | invoice-number gap: hard error vs month-end report |
| 7 | D-03-2 | series per branch mandatory vs default |
| 8 | D-04-2; `docs/specs/SP0-charter.md:365`; `docs/specs/SP0-charter.md:590` | retention horizon (floor + legal hold vs 10y) |
| 9 | D-04-4 | ภ.อ.11 reminder; the contract-freeze line that names it is listed on row 78 |
| 10 | D-05-1 | late input VAT beyond M+6: which 3-year clock |
| 11 | D-05-2; `docs/specs/SP0-charter.md:366` | M+5 hard warning vs window M+1..M+6 |
| 12 | P-01; `STATUS.md:35`; `docs/specs/SP0-charter.md:383`; `frontend/src/domain/claim-window.ts:5`; `frontend/src/mocks/engine/purchase-vat.ts:12,58` | claim period D..V+6; that STATUS line names the purchase-tax interim rulings (two of them are excluded, see section 2) |
| 13 | P-02 | expired window: VAT to cost 5170; asks tax deductibility (new kernel) |
| 14 | P-03 | vendor CN reduces input VAT in month received |
| 15 | P-04 | unclaimable VAT capitalised (TAS 16) |
| 16 | P-05; `docs/specs/SP1c-parity-checklist.md:297` | EX claim VAT only on full tax invoice in company name; the same line also holds the self-approval ruling (excluded, section 2) |
| 17 | D-06-1; `docs/specs/SP0-charter.md:367`; `frontend/src/mocks/engine/filings/pnd-wht.ts:25`; `frontend/src/mocks/engine/invariants.ts:116`; `frontend/src/mocks/engine/wht.ts:30`; `frontend/src/mocks/engine/wht.test.ts:15` | BEAR_ONCE amount; payer-condition wording; payer-mode vectors |
| 18 | D-06-2 | apply 1% e-WHT (MR 402) now |
| 19 | D-06-3 | retroactive correction of Jan-Oct 2569 payments |
| 20 | D-06-4 | e-WHT still on ภ.ง.ด.3/53 and 50 ทวิ |
| 21 | D-06-5 | individual interest 15%; built table has INT-IND 15% to ภ.ง.ด.2 |
| 22 | new (WHT type table); `frontend/src/mocks/fixtures/wht-types.ts:6`; `docs/plans/sp1c/00-foundation.md:764`; `docs/plans/sp1c/03-purchases.md:262`; `docs/plans/2026-10-14-sp1c-all-screens.md:250`; `frontend/src/domain/types.ts:39`; `frontend/src/kit/doc-editor/WhtSummary.tsx:7`; `frontend/src/mocks/engine/wht.ts:7`; `frontend/src/mocks/engine/filings/pnd-wht.ts:15`; `frontend/src/mocks/store.ts:81`; `frontend/src/mocks/handlers/finance-refs.ts:12`; `frontend/src/mocks/handlers/open-items.test.ts:74`; `frontend/src/mocks/fixtures/specs/sales.ts:100` | all 15 built WHT types listed with rate/section/form; covers appendix ผ.21-ผ.23 but also INT 1%, AGRI 0.75%, FOR-SVC 40(8) at 15% (contradicts appendix ผ.54: 40(8) outside ม.70) |
| 23 | new (50 ทวิ "ลำดับที่"/"เล่มที่" blank at issue); `frontend/src/kit/paper/WhtCertificatePaper.tsx:104`; `frontend/src/kit/paper/WhtCertificatePaper.test.tsx:38` | appendix ผ.26 says ลำดับที่ = row in the return |
| 24 | P-08; `docs/specs/SP1c-parity-checklist.md:298`; `frontend/src/mocks/engine/settlement-records.ts:160` | netting/prepayment/write-off of WHT-typed bill refused; that line also holds the tolerance item (row 26) and the prepayment-WHT item (row 25) |
| 25 | P-11 | WHT on vendor prepayment PV: none posted |
| 26 | P-09; `frontend/src/mocks/engine/locks.ts:109`; `frontend/src/mocks/store.ts:79` | tolerance 100.00 bank fee / 1.00 rounding |
| 27 | D-08-1 | cumulative CN cap |
| 28 | D-08-2; `docs/specs/SP0-charter.md:369` | cancel wrong paper receipt (I9) |
| 29 | D-08-3 | CN/DN later than event month + 1 |
| 30 | new (CN/DN reason wording); `frontend/src/mocks/fixtures/reason-codes.ts:3`; `frontend/src/domain/doc-types.ts:57`; `frontend/src/domain/types.ts:86`; `frontend/src/mocks/engine/corrections.ts:213`; `docs/plans/sp1c/02-sales.md:351,440`; `docs/plans/2026-10-14-sp1c-all-screens.md:271`; `docs/specs/SP4.2-masters-documents.md:429` | reason list (O-3 "CN reason wording") |
| 31 | new (combined vs separate CN + DN); STATUS.md lines 25 and 34 (not marker lines) | ADR-0002 approved 2026-10-16, "signed combined CN vs separate CN + DN with R-08" waits for Ham |
| 32 | D-09-1; `docs/specs/SP0-charter.md:379` | special tax points; built: manual override |
| 33 | D-09-2 | handover = use of service? |
| 34 | P-10; `docs/plans/sp1c/04-finance.md:137`; `docs/specs/SP0-charter.md:319` | deposit output VAT not posted (contrast appendix ผ.32) |
| 35 | D-17-1 | date on late first invoice |
| 36 | D-17-2 | penalty-relief estimate |
| 37 | D-11-1 | advances outside ป.73/2541 |
| 38 | D-11-2 | ป.73/2541 automatic vs manual |
| 39 | D-11-3 | service billing document default |
| 40 | D-10-1 | Gemini claims on pre-registration period |
| 41 | D-20-1 | rate after 30 Sep 2570 |
| 42 | D-20-2 | CN/DN rate inheritance |
| 43 | D-12-1; `docs/plans/sp1c/06-tax.md:54`; `docs/specs/SP0-charter.md:408`; `frontend/src/mocks/engine/filings/pp30.ts:108`; `frontend/src/mocks/fixtures/coa.ts:67` | refund vs carry split; carry by default |
| 44 | new (VAT netting date); `docs/plans/progress/PROGRESS-2026-10-17-sp1c-06.md:12`; `frontend/src/mocks/fixtures/coa.ts:76` | "finalize-day netting", "payment dated before netting (2154 debit briefly)"; the same line also lists M5 box 8/9 (row 83), PP36 base (row 47), OB tax payables (row 77), donation base (row 65), no CIT journal / CIT expense booked by user (row 67) |
| 45 | new (due dates shown); `frontend/src/mocks/engine/filings/pp30.ts:58`; `frontend/src/mocks/engine/filings/pnd-wht.ts:21`; `frontend/src/mocks/engine/filings/cit.ts:300`; `frontend/src/mocks/fixtures/cit-year.ts:25`; `frontend/src/mocks/engine/reports/tax-summary.ts:71` | paper vs online due dates, all returns |
| 46 | D-07-1; `docs/specs/SP0-charter.md:368`; `frontend/src/mocks/engine/filings/pp30.ts:159` | ภ.พ.36 credit month locked to remittance month (built) |
| 47 | new (ภ.พ.36 base under gross-up); `STATUS.md:11`; `frontend/src/mocks/engine/filings/pp36.ts:14,18` | built base = line net; appendix ผ.52 and ผ.56 say gross base. that STATUS line also names donation base (row 65), OB tax payables (row 77), CIT journal (row 67). pp36.ts:18 also holds the VAT-D payee rule (row 48) |
| 48 | new (foreign provider already VAT-registered: no ภ.พ.36); `docs/specs/SP4.2-masters-documents.md:344` | check against ม.82/13, ม.83/6 |
| 49 | D-19-1 | treaty rate source |
| 50 | D-19-2; `frontend/src/mocks/engine/settlement.ts:97` | "once" for ภ.ง.ด.54; foreign payee grossed up always by default |
| 51 | D-19-3 | nil ภ.ง.ด.54 |
| 52 | D-19-4; `frontend/src/kit/doc-editor/DocEditor.tsx:191` | SaaS classification; built default FOR-SVC 40(8) 15% (conflict with appendix ผ.54) |
| 53 | D-13-1; `frontend/src/mocks/engine/filings/pnd1a.ts:62` | ภ.ง.ด.1ก online due date; built: end of Feb |
| 54 | D-13-2; `docs/plans/sp1c/07-payroll.md:4,35`; `frontend/src/domain/types.ts:55`; `frontend/src/descriptors/payroll-run.ts:4`; `frontend/src/mocks/fixtures/payroll-tables.ts:3`; `frontend/src/records/employees.ts:7` | allowance coverage; built has personal/spouse/child/SSO cap 10,500/other manual |
| 55 | D-13-3 | SSO rounding |
| 56 | D-13-4 | disaster-area SSO rate |
| 57 | new (second run in month, "by issue order"); `STATUS.md:12`; `docs/plans/sp1c/07-payroll.md:147`; `frontend/src/mocks/engine/payroll.ts` (comment "m2", no marker token) | that STATUS line also names 2190 (row 59), SSO floor (row 58), work period = pay date (row 60), OB 2153/2160 (row 78), live company details on papers (excluded: UI) |
| 58 | new (SSO floor on prorated slip); `docs/plans/sp1c/07-payroll.md:48` | floor 1,650 per slip |
| 59 | new (2190 other deductions account); `frontend/src/mocks/fixtures/coa.ts:78`; `frontend/src/mocks/engine/payroll.ts:265` | account name from coa.ts |
| 60 | new (filing month of payroll); `frontend/src/mocks/engine/filings/pnd1.ts:14`; `frontend/src/mocks/engine/payroll.ts:164`; `docs/specs/SP0-charter.md:371` | pay-date month; SP0:371 (I11) also covers CIT ladder / 5-year loss (rows 62, 63) |
| 61 | D-14-1 | surcharge base; built under-estimate warning (its fixture marker is in the Settled table, ผ.64) |
| 62 | D-14-2 | 5 years vs 5 periods; the loss-years fixture marker (also oldest-first) is listed on row 63 |
| 63 | D-14-3; `frontend/src/mocks/fixtures/cit-year.ts:19` | oldest-loss-first |
| 64 | D-14-4 | surcharge reduction ladder |
| 65 | new (donation 2% base); `frontend/src/mocks/fixtures/cit-year.ts:17` | base after/before carried loss; the STATUS line that names it is listed on row 47 |
| 66 | new (entertainment cap); `frontend/src/mocks/fixtures/cit-year.ts:15` | not in DECISIONS.md at all |
| 67 | new (CIT journal entries); `frontend/src/mocks/fixtures/cit-year.ts:4` | cit-year.ts:4 is the header of the fixture (generic) and belongs here as the CIT rules block; 5600 booked by user's JV (coa.ts line 90 comment, no marker) |
| 68 | D-15-1; `frontend/src/mocks/engine/reports/profit-loss.ts:68`; `frontend/src/messages/en.json:1164`; `frontend/src/messages/th.json:1164` | P&L presentations |
| 69 | D-15-2 | optional cash-flow statement |
| 70 | D-15-3; `docs/specs/SP4.1-ledger.md:183`; `docs/specs/SP4.1-ledger.md:633` | 2566 notice still current; seeded mapping values stay tagged |
| 71 | new (3900 / 5100 / 5120 DBD placement); `docs/plans/sp1c/05-accounting.md:83`; `docs/plans/sp1c/08-reports.md:35`; `docs/specs/SP1c-parity-checklist.md:276`; `frontend/src/mocks/engine/reports/balance-sheet.ts:13`; `frontend/src/mocks/engine/reports/balance-sheet.test.ts:85`; `frontend/src/mocks/engine/reports/profit-loss.ts:111`; `frontend/src/mocks/engine/reports/profit-loss.test.ts:146`; `docs/specs/SP4.1-ledger.md:57` | parity:276 is the O-3 ledger-carry list (also OB 2153/2160 row 78, OB tax payables row 77, donation row 65, CIT journal row 67, PP36 base row 47); SP4.1:57 also holds the fiscal-year rule (row 79) |
| 72 | new (wrong-side balances: overdrawn bank, debit payable); `frontend/src/mocks/engine/reports/balance-sheet.ts:27` | reclassification for the DBD filing |
| 73 | D-16-1 | accelerated methods |
| 74 | D-16-2 | depreciation in disposal year |
| 75 | D-16-3 | 365 vs actual days (Ham ruling 2026-12-08 round 3: ÷ 365, also across 29 ก.พ.; V-14) |
| 76 | D-16-4 | SME 40% initial allowance |
| 77 | new (opening balances of VAT / WHT payables); `troubles-wiki.md:26`; `frontend/src/mocks/engine/opening.ts:20`; `frontend/src/mocks/engine/opening.test.ts:99`; `frontend/src/mocks/engine/invariants.ts:173`; `frontend/src/mocks/engine/filings/pp30.ts:144`; `frontend/src/mocks/fixtures/specs/accounting.ts:12` | "OB tax payables" (group 06 deferral) |
| 78 | new (opening balance on 2153 / 2160); `frontend/src/mocks/engine/reconcile.ts:455`; `docs/plans/2026-10-27-sp2-contract-freeze.md:183` | that contract-freeze line also holds the ภ.อ.11 item (row 9) |
| 79 | new (fiscal year must be calendar); `STATUS.md:9`; `frontend/src/contract/platform.ts:14`; `frontend/src/mocks/engine/auth.ts:242`; `frontend/src/mocks/engine/company.ts:109`; `docs/plans/progress/PROGRESS-2026-10-18-sp1c-09.md:32`; `docs/plans/progress/PROGRESS-2026-10-19-sp1c-stop.md:7`; `docs/plans/2026-10-27-sp2-contract-freeze.md:163` | that contract-freeze line also holds the 2566-notice item (row 70) |
| 80 | D-18-1; `docs/plans/sp1c/06-tax.md:63`; `frontend/src/mocks/engine/filings/index.ts:121` | RD Format กลาง V2.0 vs vendor layouts; asked as practice |
| 81 | D-18-2 | ภ.พ.30 file / ยื่นรวม |
| 82 | D-18-3; `docs/plans/sp1c/07-payroll.md:126`; `frontend/src/mocks/engine/filings/sso.ts:53` | SSO 135-char vs e-Service template |
| 83 | D-18-4; `docs/plans/sp1c/06-tax.md:55` | new notices; asks what changed in ภ.พ.30 boxes 8/9 (M5 box layout; row 44 holds the progress line) |
| 84 | HQ-T10-2; fixtures/golden/teas2-expected/S-25.json, S-25b.json | bonus as SSO wage (พ.ร.บ.ประกันสังคม ม.5); fixtures avoid it (bonus earners at the ceiling) |

## 2. Excluded (not in the accountant file)

| source id | reason |
|---|---|
| D-04-1 | pure software design (append-only ledger for all tenants vs VAT registrants); legal kernel is shown in the appendix (ผ.16) |
| D-04-3 | hosting outside Thailand: infrastructure / data residency decision (kernel is the Act's text, already in appendix ผ.17) |
| P-06 | self-approval rule: internal-control software setting |
| P-07 | approval amount (settled total + WHT the company bears): approval workflow, no accounting kernel beyond ข้อ 17 |
| S-04-5 | internal check of a model's cited strike-through rule and penalty figures; no accounting statement to confirm |
| S-05-4 | internal citation check (which notices concern debt restructuring) |
| S-09-4 | internal citation check |
| S-11-3 | internal citation check of the ท.ป.1/2528 article numbers |
| `docs/specs/SP0-charter.md:20` | definition of the `[SP-R]` tag |
| `docs/specs/SP0-charter.md:399` | process note: research items list |
| `docs/specs/SP0-charter.md:922` | reference-table row pointing to the research notes |
| `docs/plans/2026-10-14-sp-r-tax-research.md:18` | research-plan process text |
| `docs/plans/2026-10-14-sp-r-tax-research.md:556` | research-plan process text |
| `docs/plans/2026-10-14-sp-r-tax-research.md:561` | research-plan process text |
| `docs/plans/2026-10-14-sp-r-tax-research.md:567` | research-plan process text (grep gate) |
| `docs/plans/2026-10-14-sp1c-all-screens.md:103` | generic: fixtures are tagged `[SP-R]` |
| `docs/plans/2026-10-14-sp1c-all-screens.md:361` | generic status line O-3 (its items are asked on rows 17-19, 22, 30, 34, 41, 43, 54) |
| `docs/plans/sp1c/06-tax.md:4` | generic: every legal rule value is a fixture |
| `docs/plans/sp1c/06-tax.md:168` | generic: UI shows the `[SP-R]` status of every number |
| `docs/plans/sp1c/09-settings.md:110` | UI behaviour: VAT status read-only with source citation |
| `frontend/e2e/settings-tax-numbering-approvals.spec.ts:25` | UI test assertion |
| `frontend/src/mocks/engine/wht.ts:73` | UI: VAT status text shown in settings |
| `frontend/src/mocks/engine/filings/cit.test.ts:4` | test header pointing at the CIT fixtures (rows 61-67, Settled ผ.62-ผ.65) |

## 3. Settled appendix (ภาคผนวก line -> S id; markers that point at settled rules)

| appendix line | S-id | markers |
|---|---|---|
| ผ.1 | S-01-1 | |
| ผ.2 | S-01-2 | |
| ผ.3 | S-01-3 | |
| ผ.4 | S-01-4 | kernel only; the model-citation criticism is dropped |
| ผ.5 | S-02-1 | |
| ผ.6 | S-02-2 | |
| ผ.7 | S-02-3 | |
| ผ.8 | S-02-4 | |
| ผ.9 | S-02-5 | |
| ผ.10 | S-03-1 | |
| ผ.11 | S-03-2 | |
| ผ.12 | S-03-3 | |
| ผ.13 | S-03-4 | |
| ผ.14 | S-04-1 | |
| ผ.15 | S-04-2 | |
| ผ.16 | S-04-3 | |
| ผ.17 | S-04-4 | |
| ผ.18 | S-05-1 | |
| ผ.19 | S-05-2 | |
| ผ.20 | S-05-3 | |
| ผ.21 | S-06-1 | |
| ผ.22 | S-06-2 | |
| ผ.23 | S-06-3 | `docs/plans/sp1c/03-purchases.md:145` (form checkbox list) |
| ผ.24 | S-06-4 | |
| ผ.25 | S-06-5 | |
| ผ.26 | S-06-6 | |
| ผ.27 | S-08-1 | |
| ผ.28 | S-08-2 | |
| ผ.29 | S-08-3 | |
| ผ.30 | S-08-4 | |
| ผ.31 | S-09-1 | |
| ผ.32 | S-09-2 | |
| ผ.33 | S-09-3 | |
| ผ.34 | S-17-1 | |
| ผ.35 | S-17-2 | |
| ผ.36 | S-17-3 | |
| ผ.37 | S-17-4 | |
| ผ.38 | S-11-1 | |
| ผ.39 | S-11-2 | |
| ผ.40 | S-11-4 | |
| ผ.41 | S-10-1 | `docs/plans/sp1c/06-tax.md:142`; `docs/specs/SP0-charter.md:407`; `frontend/src/mocks/engine/vat-threshold.ts:7,9` |
| ผ.42 | S-10-2 | |
| ผ.43 | S-10-3 | |
| ผ.44 | S-20-1 | |
| ผ.45 | S-20-2 | |
| ผ.46 | S-20-3 | |
| ผ.47 | S-12-1 | |
| ผ.48 | S-12-2 | |
| ผ.49 | S-12-3 | |
| ผ.50 | S-07-1 | |
| ผ.51 | S-07-2 | |
| ผ.52 | S-07-3 | (the ภ.พ.36 base conflict with the build is asked on row 47) |
| ผ.53 | S-07-4 | |
| ผ.54 | S-19-1 | |
| ผ.55 | S-19-2 | |
| ผ.56 | S-19-3 | |
| ผ.57 | S-19-4 | |
| ผ.58 | S-13-1 | |
| ผ.59 | S-13-2 | |
| ผ.60 | S-13-3 | |
| ผ.61 | S-13-4 | |
| ผ.62 | S-14-1 | `docs/plans/sp1c/06-tax.md:144,146,157`; `frontend/src/mocks/fixtures/cit-year.ts:8,10` |
| ผ.63 | S-14-2 | `frontend/src/mocks/fixtures/cit-year.ts:21` |
| ผ.64 | S-14-3 | `frontend/src/mocks/fixtures/cit-year.ts:23` |
| ผ.65 | S-14-4 | |
| ผ.66 | S-15-1 | |
| ผ.67 | S-15-2 | |
| ผ.68 | S-15-3 | |
| ผ.69 | S-15-4 | `docs/specs/SP0-charter.md:253` |
| ผ.70 | S-16-1 | |
| ผ.71 | S-16-2 | |
| ผ.72 | S-16-3 | |
| ผ.73 | S-16-4 | |
| ผ.74 | S-18-1 | |
| ผ.75 | S-18-2 | |
| ผ.76 | S-18-3 | |
| ผ.77 | S-18-4 | |

Note on row 2 of table 1 vs Q31: Q31 is not backed by a marker token; STATUS.md lines 25 and 34 describe it.
