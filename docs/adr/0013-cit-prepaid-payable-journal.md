# ADR-0013: CIT journal — ภ.ง.ด.51 to prepaid CIT; at year end CIT expense against prepaid CIT and WHT receivable, the rest to CIT payable

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 | Accepted | Ham, orchestrator |

## Context

- Group 06 (Tax) left "CIT journal" as an interim [SP-R] default. The mock books no CIT journal: CIT expense (5600,
  ภ.ง.ด.50 line 8.1) is booked by the user's JV (`frontend/src/mocks/fixtures/coa.ts`).
- The mock chart has WHT receivable (1180, role `WhtReceivable`) and CIT expense (5600, no role), but no prepaid-CIT
  or CIT-payable account.
- The SP4.1 `AccountingRole` enum (34 roles, `docs/specs/SP4.1-ledger.md`) has `WhtReceivable` but no prepaid-CIT or
  CIT-payable role. The ledger contract is not frozen yet (`frontend/src/contract/FROZEN.json` lists `platform` only),
  so ADR-0003's version bump does not apply.
- The research for accountant question 67 (R-14) found the entries accepted practice (TFRS for NPAEs); no statute
  prescribes them.

## Decision

Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed), item 67:

1. ภ.ง.ด.51 is paid to prepaid CIT.
2. At year end, CIT expense is booked against prepaid CIT and the WHT receivable (1180); the rest goes to CIT payable.
3. CIT payable is cleared when ภ.ง.ด.50 is paid.
4. Account codes and timing are TEAS spec.

Illustration (CIT for the year 200,000.00; ภ.ง.ด.51 paid 80,000.00; WHT credited on the ภ.ง.ด.50 30,000.00):

- ภ.ง.ด.51: Dr prepaid CIT 80,000.00 / Cr bank 80,000.00;
- year end: Dr CIT expense 200,000.00 / Cr prepaid CIT 80,000.00, Cr WHT receivable (1180) 30,000.00, Cr CIT payable
  90,000.00;
- ภ.ง.ด.50: Dr CIT payable 90,000.00 / Cr bank 90,000.00.

## Consequences

- **Invariant:** CIT expense for the year = prepaid CIT applied + WHT credited on the ภ.ง.ด.50 + CIT payable. After the
  ภ.ง.ด.50 is paid, that year's prepaid CIT and CIT payable are zero.
- The chart needs a prepaid-CIT account and a CIT-payable account. This ADR names no identifiers, codes or posting
  date.
- Who posts the entries is the timing point the ruling leaves to the spec, to decide before the ledger contract
  freezes. If the system posts them, the ledger needs a role for every leg it posts, CIT expense included (5600 has
  none today); if the user books them by JV, the accounts are enough. Either way CIT expense is booked once: today's
  5600 JV and the year-end entry are the same entry.
- When prepaid CIT + WHT credited exceed the year's CIT, the difference is a refund claim or a carry-over. The ruling
  does not cover it; the SP4.8 spec states it.
- No mock or code changed.

## Spec changes (SP0 is not edited here)

- SP4.1: before the ledger contract freezes, decide whether CIT roles (prepaid CIT, CIT payable, CIT expense) join
  `AccountingRole` and `ROLE_FIT`, or the entries stay a user JV on plain accounts.
- SP4.8 (ภ.ง.ด.50 / 51): the CIT journal per this ADR, its timing, and the overpayment case.
- Mock `fixtures/coa.ts`: the two accounts, when the mock is next changed.
- SP0 §6.2 I11 (CIT ladder) and I12 (CIT reads the GL): no change.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (ข้อ 67) · [R-14](../research/tax/R-14-cit-sme-pnd51-losses.md) ·
[HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §5, §7 ·
[ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md) row 67.
