# ADR-0011: The cumulative CN cap is a hard block per tax code; ใบแจ้งหนี้ is the default billing document for services

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 (decision 1 amended the same day, round 2) | Accepted | Ham, orchestrator |

## Context

- SP0 §6.5 G3: "CN / DN reference the original lines; Σ credit notes ≤ original." ADR-0002 relies on the per-line credit
  cap to stop a note from relieving more output VAT than the line charged. The research for D-08-1 (accountant
  question 27) found no statutory cap (ป.80/2542); ม.86/10 only requires the note to cite the original value, the new
  value and the difference.
- The mock caps credits per original line (`exceeds_original`, `frontend/src/mocks/engine/notes.ts`) and refuses a note
  line whose tax code differs from its original line (`tax_code_mismatch`).
- SP0 §3.1 makes the IV (ใบแจ้งหนี้) the revenue document of a non-VAT company only, and SP4.2 moves `DOC_TYPES`
  verbatim (`IV: vat 'non-vat-only'`). The research for D-11-3 (question 39) confirmed that service VAT arises on
  payment, or earlier on an early tax invoice or use of the service (ม.78/1(1)).

## Decision

Ham rulings 2026-12-08 (Sana's ruling pack, research-backed):

1. **D-08-1, round 2 (amends round 1):** the cumulative credit notes against an invoice never exceed its value and VAT
   per tax code. It is a hard block with no override. If the original is wrong, fix the invoice reference. Reason: a
   CN reduces the value of the original supply (ม.82/10, 86/10), so it cannot reduce output VAT beyond what was
   charged; an override would reopen the defect ADR-0002 closed.
2. **D-11-3 Rec A:** ใบแจ้งหนี้ is the default billing document for services until payment, with a warning before an
   early tax invoice.

History: round 1 (2026-12-08) ruled D-08-1 Rec A, a soft block with an override and a reason, labelled a design rule.
This ADR first recorded that ruling, with an SP0 G3 change to a soft block and a revisit of ADR-0002. Round 2 replaced
it the same day, before the ADR left the `docs/sp-r` branch; the file was renamed from
`0011-cn-cap-soft-block-service-billing.md`.

## Consequences

- G3 and ADR-0002 stand; nothing is revisited. The per-line cap, with a note line keeping its original line's tax
  code, keeps every tax code within its original value. It is stricter than the ruling: one line cannot use another
  line's room under the same tax code. Relaxing it to a per-tax-code cap is not ruled.
- The CN spec checks the VAT side as well as the value side: the note VAT per tax code, summed over the live notes,
  never exceeds the invoice's VAT for that code.
- A VAT company needs a service billing document that is not a tax invoice. The spec that builds it states its
  posting before the tax point; the IV's VAT scope changes, or a separate document type is added.
- No mock or code changed: the mock already blocks per line with no override, and keeps the IV for non-VAT companies
  only.
- 2026-12-09: the VAT cap counts the live CNs net of the live DNs, per tax code; the per-line credit cap is unchanged (Sana's reading of the round-2 ruling, consistent with its stated reason; Ham may veto): ADR-0014.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §6.5 G3 "Σ credit notes ≤ original": no change; it is a hard block, per line (ADR-0002), which meets the ruling's
  per-tax-code ceiling.
- SP0 §3.1 IV row ("non-VAT" only) and SP4.2 `DOC_TYPES.IV` (`vat: 'non-vat-only'`): a VAT company's service billing.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (D-08-1, D-11-3) · [R-08](../research/tax/R-08-cancel-reissue-cn-dn.md) ·
[R-11](../research/tax/R-11-accrual-basis-invoice-revenue.md) · [ADR-0002](0002-tax-invoice-adjustment-notes.md) ·
[HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §3b, §4 · [ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md)
rows 27, 39.
