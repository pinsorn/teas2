# ADR-0006: The fiscal year is the calendar year (start month stored, only January accepted)

| Date | Status | Deciders |
|---|---|---|
| 2026-12-11 (decided 2026-10-27, confirmed 2026-12-08) | Accepted | Ham, orchestrator |

## Context

- SP0 §5.8 says the fiscal year is 12 months from the company's start month.
- The approved mock refuses any start month other than January (`frontend/src/mocks/engine/company.ts:109`,
  `frontend/src/contract/platform.ts:14`), and every period, year-close and filing rule of SP1c was built and
  reviewed on calendar years.
- The SP2 master plan (`docs/plans/2026-10-27-sp2-contract-freeze.md` §6) listed this ADR as "fiscal year interim".
  Ham ruled Q-M3 on 2026-10-27: store the start month, accept only January for now.
- SP-R item 79 asked which release supports another accounting period. The research found only legal facts: CIT,
  DBD statements and the VAT 1,800,000.00 threshold follow the company's accounting period (ม.65, พ.ร.ฎ. 432 ม.5(2));
  employee annual returns (ภ.ง.ด.1ก, 50 ทวิ) stay on the calendar year. It does not contradict the interim rule.

## Decision

1. The fiscal year is the calendar year (January to December) in every release until Ham rules otherwise
   (Q-M3 2026-10-27; HAM-RULINGS-2026-12 item 79, ruling ก, 2026-12-08).
2. The company keeps a stored `fiscal_year_start_month`; any value other than 1 is refused with 422
   `company.fiscal_year_unsupported` (SP3 `CompanyService`, SP4.1 route 36).
3. Periods, the year close and every year-scoped rule (SP4.1 §4.6, SP4.8 CIT years) key on the calendar year. A later
   non-calendar release is a new ADR; it does not edit this one.

## Consequences

- No ledger table, route or report needs a fiscal-year offset in v1. The stored start month keeps the later change
  additive (no migration of the company row).
- A company whose accounting period is not the calendar year cannot use TEAS 2 v1. Onboarding says so (the refusal
  text) instead of accepting it and producing wrong CIT years.
- Employee annual returns are calendar-year by law, so the later change touches CIT / DBD / threshold logic only.

## Spec changes (sections of SP0 or later specs updated by this ADR)

- SP0 §5.8 "Fiscal year = 12 months from the company's start month" is read as "the calendar year" (the charter text
  itself is not yet edited; listed in the SP2 master plan's SP0-amend table).
- SP3 `docs/specs/SP3-platform.md` (company settings: `company.fiscal_year_unsupported`) — already as decided.
- SP4.1 `docs/specs/SP4.1-ledger.md` §3, §4.6 (year close), §4.10a (route 36), §9 C-9.
