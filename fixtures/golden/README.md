# Golden fixtures

`scenarios.json` defines the scenarios; `teas1/S-NN.json` holds TEAS 1 v2.5.0 outputs captured by
`tools/golden-capture`. TEAS 2 tests must reproduce them exactly, except where a scenario carries `teas2Delta` or a
research note (`docs/research/tax/R-NN-*.md`) changes the expected value — those expectations live in
`teas2-expected/S-NN.json`. Dates are relative (`D+0` = the run day) and document numbers are series placeholders
(`{TI}#1`), so re-runs produce identical files.

## Conventions

- A letter suffix (`S-19b`) is a variant of the same scenario.
- The plan's scenarios are relative to the run day. A scenario that exercises a dated rule pins its dates with ISO
  strings in the step (`"payDate": "2026-06-15"`, `"wageMonth": "2026-01"`, `"periodStart"`); Gregorian ISO.
- `"step-N"` in a step parameter names the document created by step N of the same scenario; `"previous"` is the step
  before; `"S-NN"` is the document of another scenario.
- S-19 onward are TEAS 2 only: each carries a `teas2Delta` that starts with `TEAS 2 only (no TEAS 1 capture): `,
  except S-20.
- Capture plan (2026-12-09): Tasks 8–9 capture S-01…S-18 except S-11, plus S-20.
  - S-11 (deduct mode) has no TEAS 1 capture: Task 10 writes its expected values from TEAS 2, with a `because`
    citing R-07, R-19 and ADR-0010.
  - S-20 (the payer bears 15% in full) is captured from TEAS 1, which grosses up a foreign vendor without Thai VAT-D
    in full; its `teas2Delta` names where TEAS 2 differs (Task 10).
- Citations inside `teas2Delta` are rule, ADR, decision, item and vector ids plus the date of Ham's ruling — no URLs.
- Party kind `customer-vendor` is one party that is both a customer and a vendor.
- A step with `"expect": "refused"` must be refused and leave no posting.
- A capture may expect no document: `wht-certificate` on a ม.70 payment records that none is issued.

## Scenario map

| Scenario | Title | Rules exercised | teas2Delta | Do not freeze until |
|---|---|---|---|---|
| S-01 | TI, 1 line, standard 7%, exclusive | R-01 | no | — |
| S-02 | TI, mixed standard / zero-rated / exempt lines | R-01 | no | — |
| S-03 | TI rounding edges: half-satang, thirds, line discount | R-01, R-02, ADR-0014, D-01-1 | yes | — |
| S-04 | TI, VAT-inclusive pricing | R-01, R-02 | no | — |
| S-05 | Receipt for S-01 with customer WHT 3% | R-06 | no | — |
| S-06 | Cancel and reissue a TI (same total) | R-08 (I9) | no | — |
| S-07 | Credit note against S-02 (partial) | R-08 (D-08-1 cap not reached, D-20-2, D-01-2) | no | — |
| S-08 | Vendor invoice (recoverable VAT) + PV, WHT 1% deduct | R-05, R-06 (ordinary transfer, ADR-0010 decision 1) | no | — |
| S-09 | PV to an individual, WHT 3%, gross-up once | R-06 (D-06-1 once: A added once) | no | — |
| S-10 | PV to an individual, WHT 3%, gross-up every time | R-06 (D-06-1 in full) | no | — |
| S-11 | Foreign software service: ภ.ง.ด.54 + ภ.พ.36 | R-07, R-19, S-19-4, ADR-0010 | yes | item 52 |
| S-12 | Non-VAT vendor + forbidden input VAT (entertainment) | R-05 | no | — |
| S-13 | Invoice (accrual) + receipt | R-11 | no | — |
| S-14 | Standalone receipt (TEAS 1 cash-basis path, G1 delta) | R-11, G1 | yes | — |
| S-15 | Payroll month: full month + mid-month hire | R-13, V-04 (since 2026-12-09 E-002 is hired on day 2 at 15,000: a fraction in a 31-day month or February; December 14,516.13 → SSO 726, TEAS 1 725.81), V-06, ADR-0009 | yes | — |
| S-16 | Fixed asset: buy, depreciate the run month, dispose | R-16, G4 | yes | — |
| S-17 | Month returns over S-01..S-12 | R-07, R-12, G2, V-13, D-07-1, ADR-0014, D-01-1 | yes | item 52 (via S-11) |
| S-18 | Expense claim with forbidden input VAT | R-05 | no | — |
| S-19 | CIT year with qualifying donations, one group | R-14, item 65, V-01 | yes | — |
| S-19b | CIT year with qualifying donations, both groups at the cap | R-14, item 65, V-02 | yes | — |
| S-20 | S-11 with the payer bearing 15% in full | R-07, R-19, ADR-0010 (decision 3), D-19-2, S-19-3, S-19-4, V-03 | yes | item 52 |
| S-21 | Full-month wage below the SSO floor | R-13, D-13-4, D-13-3, V-04, V-05 | yes | — |
| S-21b | Part-month joiner below the SSO floor | R-13, item 58, V-05, V-04 | yes | — |
| S-22 | Payroll month for an employer in an SSO relief province | R-13, D-13-4, V-07 | yes | — |
| S-23 | Tax depreciation day count (ภ.ง.ด.50) | R-16, item 75, V-08, V-09, V-10, V-14 | yes | — |
| S-24 | Wage paid late across a month end | R-13, ADR-0009, V-11 | yes | item 60 (สปส.1-10 month field only) |
| S-24b | Wage due early next month, paid on time | R-13, ADR-0009, V-12 | yes | item 60 (สปส.1-10 month field only) |
| S-25 | Two runs in a month: salary, then a bonus | R-13, item 57 | yes | — |
| S-25b | Two runs in a month: the bonus run issued first | R-13, item 57 | yes | — |
| S-26 | Credit notes against one TI up to the cap per tax code | R-08, ADR-0011 (decision 1), D-08-1, ADR-0002 | yes | — |
| S-27 | Service billed by ใบแจ้งหนี้, VAT at payment | R-11, R-09, ADR-0011 (decision 2), D-11-3 | yes | the SP4.3 spec (IV leg) |
| S-28 | Customer deposit that forms part of the price | R-09, ADR-0012 (decision 1), P-10 | yes | the SP4.3 / SP4.5 spec (deposit tax-invoice document only) |
| S-28b | Returnable-container deposit (no VAT) | R-09, ADR-0012 (decision 1 exception), P-10 | yes | — |
| S-29 | Vendor advance that is consideration, with WHT | R-06, ADR-0012 (decision 2), P-11 | yes | — |
| S-29b | Refundable deposit to a vendor (no WHT) | R-06, ADR-0012 (decision 2), P-11 | yes | the SP4.5 spec (any extension) |
| S-30 | AR / AP netting with WHT on the payable side | R-06, ADR-0012 (decision 3), P-08 | yes | the SP4.4 / SP4.5 spec (WT document only) |
| S-31 | CIT year: ภ.ง.ด.51, year-end CIT journal, estimate met | R-14, ADR-0013, item 67 | yes | the ledger spec (who posts the CIT entry) |
| S-31b | CIT year: estimate short by more than 25% | R-14, ADR-0013, D-14-1, D-14-4 | yes | the ledger spec (who posts the CIT entry); the SP4.8 spec (surcharge posting) |
| S-32 | PV remitted through e-WHT (1%) | R-06, ADR-0010 (decisions 1, 5), D-06-4, D-06-2 | yes | — |
| S-32b | Same PV by ordinary transfer | R-06, ADR-0010 (decisions 1, 5), D-06-4, D-06-2 | yes | — |
| S-33 | Foreign payment at a user-entered treaty rate | R-19, S-19-3, S-19-4, ADR-0010 (decision 4), D-19-1 | yes | item 52 (income type only) |
| S-33b | Foreign payment without treaty evidence | R-19, S-19-3, S-19-4, ADR-0010 (decision 4), D-19-1 | yes | item 52 (income type only) |
| S-34 | CIT year using earlier tax losses | R-14, D-14-3, item 63 | yes | — |

## Notes for Tasks 8–9

- TEAS 1 forces a self-withhold in-full gross-up for a foreign vendor without Thai VAT-D
  (`docs/discovery/01-ui-feature-inventory.md` line 1087), so S-11 in deduct mode may not be capturable from TEAS 1;
  record what TEAS 1 does and leave the TEAS 2 expectation to Task 10. Capture plan 2026-12-09: S-11 is not captured
  (Conventions).
- S-17's month totals take in S-11's documents, so the runner still runs S-11 in TEAS 1, in the in-full mode TEAS 1
  forces, and writes no `teas1/S-11.json` (decided 2026-12-09). S-17's ภ.ง.ด.54 / ภ.พ.36 lines therefore come from an
  in-full S-11; Task 10 owns the deduct-mode delta.
- The runner creates only the parties of the scenarios it runs (the capture set plus S-11). B-001, E-003 and E-004
  belong to TEAS 2-only scenarios and are not created in TEAS 1.
- S-31b surcharge (เงินเพิ่ม): expected treatment, pending the SP4.8 spec and not a Ham ruling — a non-deductible
  expense (ม.65 ตรี (6)) posted to its own expense account and added back on ภ.ง.ด.50.
- S-17 inherits the holds of S-03 (D-01-1) and S-11 (item 52). Round 3 (2026-12-08): the S-03 hold is lifted, D-01-1 being ruled (ADR-0014); S-17 keeps the item 52 hold via S-11. Its D-07-1 leg shows only when the run also files and remits the ภ.พ.36 (the claim falls on the ภ.พ.30 of the month it is filed and remitted, often the next month), and its V-13 online-date leg only for a legal due date on or before 31 ม.ค. 2570, the end of the confirmed online extension.
- `wageMonth` (S-22) is the สปส.1-10 wage month of the area relief; `workMonth` (S-24, S-24b) is ADR-0009's work month. A runner maps both.
- S-03 and S-17 (D-01-1, ADR-0014, Ham 2026-12-08 round 3): the runner captures TEAS 1's per-line VAT; expected from TEAS 1's code (`TaxInvoiceService.cs:850-866`, per line, half away from zero) and not yet captured: S-03 VAT 7.65, document total 117.07, and S-17's output VAT carries the 7.65; Task 10 writes the per-rate figures (7.66, 117.08) with a `because` citing D-01-1. S-03 is the only scenario with two lines at one rate and tax code, so no other scenario's VAT changes.
- Money (2026-12-09): TEAS 1 writes money as JSON numbers (its only JSON option is the enum converter,
  `Program.cs:55-57`; there is no decimal converter), so a capture holds `64200` where `scenarios.json` holds
  `"64200.00"`. Tasks 10–11 compare money numerically, never as strings.
- Document-number placeholders (`{TI}#1`) restart in each `teas1/S-NN.json`: the runner normalises each file with its
  own series (`run.mjs`), so a file does not depend on which scenarios ran before it.
- Capture day (2026-12-09): TEAS 1 refuses a payment voucher not dated Bangkok today
  (`PaymentVoucherDtos.cs:102-104`), so a back-dated November 2026 capture is not possible. The capture runs on day 10
  or later of the run month (Bangkok): the runner hires E-002 on day 2 (S-15, amended 2026-12-09 from day 16; salary 15,000 from 30,000) and
  acquires S-16's asset on day 10, and runs the payroll and the disposal on the run day. The Task 9 commit records the
  capture date. Both runs of Task 9 Step 4 run on the same Bangkok day and neither crosses Bangkok midnight: the
  normaliser writes dates as offsets from the run day, so month-anchored dates (due dates, month ends, hire day 2,
  `acquireDay` 10) would shift between days; the runner fixes the run day at start, and TEAS 1 checks today on each
  payment voucher.
- S-16, dated note 2026-12-10: S-16 depreciates the run month only. TEAS 1 refuses a posting to a month with no period row unless it is the current Bangkok month (`PeriodCloseService.cs` `IsOpenAsync`; the depreciation run posts on the month's last day, `FixedAssetService.cs:306-308`), so month 2 (2027-01) answers 422 `period.closed`; TEAS 2 expects the same steps (2026-12-10: no run after the sale; depreciation in the period of sale is item 74, held).
- S-11, dated note 2026-12-09: TEAS 1's API does not force the in-full mode. An explicit `whtPayerMode` is used as
  sent, and the mode is derived (in-full gross-up for a foreign vendor without Thai VAT-D) only when it is null
  (`PaymentVoucherService.cs:223-228`); the validator refuses an unknown mode, a mode that contradicts
  `selfWithholdMode`, and a self-withhold mode on a payment voucher linked to a vendor invoice
  (`PaymentVoucherDtos.cs:126-141`), none of which refuses an explicit `DEDUCT` sent without `selfWithholdMode`. The plan is kept: the runner sends null, TEAS 1 derives the
  in-full mode, and no `teas1/S-11.json` is written.
- Credentials: the runner loads `TEAS1_ADMIN_USER` and `TEAS1_ADMIN_PASSWORD` from the gitignored
  `tools/golden-capture/.env.local` (generated test values for the local TEAS 1; never printed, never committed).
- Local TEAS 1 for the capture (dated 2026-12-09, replacing the existing cluster on port 5432 and Ham's passwords): a
  disposable PostgreSQL 18 cluster in `Y:\ClaudePlayground\_scratch\teas1-golden\pg18-5433`, 127.0.0.1:5433 only,
  with generated passwords kept only in the same `.env.local` (`TEAS1_PG_*`, `TEAS1_DB_*`, `TEAS1_INSTANCE_SECRETS`).
  TEAS 1 at 712db15 connects as the app role `accounting` (NOSUPERUSER NOBYPASSRLS) and needs `-p:NuGetAudit=false` to
  build; each capture run gets a new database and a new instance-secrets file. Commands and traps: plan Task 9
  Steps 1–5. A smoke test (boot plus API onboarding) passed on 2026-12-09.

## Notes for Task 10 (TEAS 2 expected values, `teas2-expected/`)

Dated 2026-12-10 (orchestrator decision, reported to Ham):

- **Run model.** S-01..S-18 and S-20 run in one shared company per key, in TEAS 1's capture order, as captured: a
  later capture carries the rows of earlier scenarios in the same company (S-06 and S-07 carry S-03's row; S-17
  totals the vat company's month; S-20's ภ.พ.36 total includes S-11). So a delta in one scenario also changes every
  later file of the same company that shows its value, and each such file gets its own `teas2-expected` file.
  S-19 and S-21..S-34 exist only in TEAS 2; each starts in a fresh company of its key, with the run month
  December 2026 (D+0 = 2026-12-10) unless its steps name another month.
- **`held`.** A held path is one JSON path (no wildcards or lists) to a value whose rule is genuinely open: an
  item whose status is `pending evidence` in `docs/research/tax/ACCOUNTANT-CROSSWALK.md`, or a TEAS 2 spec point
  (SP4.x) that no ruling or ADR decides. A value that a Ham ruling, an ADR or a settled item decides is never held;
  it is asserted with a derivation citing that source. A missing scenario input (for example no SME flag) is noted
  in the file's `notes`, not held. The comparator skips held paths and asserts every other value.
- **Shape changes from TEAS 1.** `filingDueDate` becomes `dueDates` {base, online, baseHolidayShifted,
  onlineHolidayShifted} (V-13: the base and the e-filing dates are separate values; shifted for weekends only,
  ป.117/2545). A ภ.ง.ด.54 row with no 50 ทวิ has `paymentDate` in place of `certDate` and `certNo` null.
- **More shape changes (2026-12-10, round 2).** A journal line whose TEAS 2 account is a role with no code yet carries a `role` key and `accountCode` null (S-25, S-25b, S-28, S-28b, S-29, S-29b, S-31, S-31b; the code is held under SP4.1). `sso.baseDueDate` (S-24, S-24b) is the single base due date of the สปส.1-10 before any holiday shift or e-Payment extension. `refusedSteps` (S-26) lists the steps TEAS 2 refuses, with no posting. S-25 and S-25b capture `sso` so the month total is asserted.
- **Free text is not compared.** `description`, `accountNameTh`, `remark` and pnd30 `warnings` are copied or illustrative (some carry an absolute capture date, such as `ลงวันที่ 10/12/2569`); the comparator ignores them. Every other value is compared unless held.
- **Interim layout (2026-12-10, round 3; orchestrator decision).** SP4.3–SP4.8 have not designed the entries yet, so a
  file may list journal paths in a top-level `layoutInterim` array. For each listed path the comparator does not
  compare entry boundaries, line positions or order, zero sides, `reference` or `role` labels. It compares the net
  movement per account (Dr − Cr, by `accountCode`, or by `role` where the code is null) over the listed entries, and
  the set of entry dates. The amounts, accounts, dates and derivations are what Task 10 fixes; the layout follows the
  spec when it lands.
- **Ham answers (2026-12-10).** The run model, the interim layout and the payroll run month are Ham rulings
  (`docs/research/tax/HAM-RULINGS-2026-12.md` §10). HQ-T10-1: S-14 is a cash sale (input `delivered: true`).
  HQ-T10-3: S-25 / S-25b run in January 2026 with E-005, a full-year employee (`hiredOn`, an absolute hire date
  before the tax year); every fixture PIT uses the personal allowance 60,000, the expense deduction 50%
  capped at 100,000 and the employee's SSO contributions (ม.47(1)(ฌ); Ham 2026-12-10, HAM-RULINGS §11); the rest of
  the allowance set stays out (item 54 stays open; S-22 follows the same rule). HQ-T10-4: every CIT scenario states `sme`; the
  tax and the ภ.ง.ด.51 surcharge use that status's rates, the shortfall on half the actual net profit. HQ-T10-2
  (bonus as SSO wage) stays open as accountant question ข้อ 84; it may still be cited as a held item; no asserted
  value depends on it (the shown SSO wage and the per-run SSO split of S-25 / S-25b are held under it).
- **Payroll run month.** A `payroll-run` step that names `wageMonth` and no `payDate` runs in that month (S-22 runs
  in January 2026, dated the last day of the month, 2026-01-31; S-24 / S-24b pay on their `payDate`); the PIT annual estimate counts the periods left from that month and holds that month's values constant over them: the pay, and the employee's SSO contribution alike (S-22 projects its 3% relief month, 525 × 12 = 6,300). A known later rate change, such as 5% from June 2026, does not enter the projection (Ham 2026-12-10, `docs/research/tax/HAM-RULINGS-2026-12.md` §12). The bonus `amount` of a `payroll-run` step is paid to each listed employee.
- **Interim layout, comparison detail (2026-12-10, round 4; orchestrator decision).** For a `layoutInterim` path the
  comparator compares, per account (code, or role where the code is null), the gross debit total and the gross
  credit total over the listed entries, not only the net: S-32's 2152 Cr 100.00 asserts the 1% e-WHT rate, and the
  CustomerDeposit / VendorPrepayment routing of S-28 / S-29 stays checked. A held amount, account code or whole entry
  inside a `layoutInterim` path removes that account from the comparison on both sides; a held `docDate` removes
  that entry's date from the date set.
- **Interim layout, gross only where listed (2026-12-10, round 4 refinement; orchestrator decision).** The gross
  comparison above applies only to the accounts a file lists in a top-level `layoutGross` array (S-32 `2152`, S-28
  `CustomerDeposit`, S-29 `VendorPrepayment`); every other account in a `layoutInterim` path is compared on its net
  movement. An account that appears only in the actual output and nets to 0 is ignored (an AR leg of a TI + receipt
  design, an undue-VAT account, an AP line netted inside one entry).
