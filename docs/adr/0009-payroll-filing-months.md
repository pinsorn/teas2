# ADR-0009: ภ.ง.ด.1 by the month of the actual transfer, SSO by the month the wage fell due

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 | Accepted | Ham, orchestrator |

## Context

SP0 §6.2 I11 sets "filing month = pay-date month" for payroll, and Ham kept the mock's "work period = pay-date month"
on 2026-10-18 (group 07). The accountant research of 2026-12 (accountant question 60) found that the two returns follow
different dates. ภ.ง.ด.1 follows the month the money was actually transferred (ม.50(1), 52). SSO contributions follow
the month the wage fell due: late pay is deemed paid on the due date (SSA ม.47 วรรคสาม). For on-time pay both rules
give the old answer; they differ only when pay is late. The mock uses the scheduled pay date (`documentDate`) for
both returns.

## Decision

Ham ruling 2026-12-08 (Sana's ruling pack, research-backed), superseding the 2026-10-18 group 07 outcome:

1. ภ.ง.ด.1 uses the month of the actual transfer.
2. SSO (สปส.1-10) uses the month the wage fell due.
3. A pay run stores three dates: work month, wage due date, actual pay date.

The month field of the สปส.1-10 file stays pending (accountant).

## Consequences

- The payroll spec (SP4.7) carries the three dates and derives each return's period from its own date.
- A late payment can put one pay run in two different return months: ภ.ง.ด.1 in the transfer month, SSO in the
  due month. Vectors V-11 (late) and V-12 (on time) in [ACCOUNTANT-VECTORS.md](../research/tax/ACCOUNTANT-VECTORS.md).
- The SSO e-Payment extension of 7 working days is a separate, dated parameter (R-13).
- No mock or code changed: `frontend/src/mocks/engine/filings/pnd1.ts` still uses one pay-date month.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §6.2 I11: "filing month = pay-date month" becomes "ภ.ง.ด.1 by the month of the actual transfer; SSO by the
  month the wage fell due".
- SP0 §6.3 date model: add the work month and the wage due date; the actual pay date is `payment_date`, which §6.3
  lists for RC / PV / settlement only, so the pay run joins that list.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (Accountant research 2026-12, ข้อ 60) ·
[R-13](../research/tax/R-13-payroll-pit-sso.md) · [HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §1 ·
[ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md) row 60.
