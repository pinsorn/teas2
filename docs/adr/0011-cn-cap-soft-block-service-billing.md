# ADR-0011: The cumulative CN cap is a soft block; ใบแจ้งหนี้ is the default billing document for services

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 | Accepted | Ham, orchestrator |

## Context

- SP0 §6.5 G3 sets a hard cap: Σ credit notes ≤ the original. ADR-0002 relies on the per-line credit cap to stop a
  note from relieving more output VAT than the line charged. The research for D-08-1 (accountant question 27) found no
  statutory cap (ป.80/2542); ม.86/10 only requires the note to cite the original value, the new value and the
  difference.
- SP0 §3.1 makes the IV (ใบแจ้งหนี้) the revenue document of a non-VAT company only, and SP4.2 moves `DOC_TYPES`
  verbatim (`IV: vat 'non-vat-only'`). The research for D-11-3 (question 39) confirmed that service VAT arises on
  payment, or earlier on an early tax invoice or use of the service (ม.78/1(1)).

## Decision

Ham rulings 2026-12-08 (Sana's ruling pack, research-backed):

1. **D-08-1 Rec A:** the cumulative CN cap is a soft block with an override and a reason, labelled a design rule,
   not law.
2. **D-11-3 Rec A:** ใบแจ้งหนี้ is the default billing document for services until payment, with a warning before an
   early tax invoice.

## Consequences

- The CN spec states what an override past the cap posts: the receivable below zero, and output VAT relieved beyond
  what the line charged. That is the defect ADR-0002 was written to stop, so ADR-0002 is revisited together with
  that spec.
- A VAT company needs a service billing document that is not a tax invoice. The spec that builds it states its
  posting before the tax point; the IV's VAT scope changes, or a separate document type is added.
- No mock or code changed: the mock keeps the hard cap and the IV for non-VAT companies only.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §6.5 G3 "Σ credit notes ≤ original" → a soft block with an override and a reason.
- SP0 §3.1 IV row ("non-VAT" only) and SP4.2 `DOC_TYPES.IV` (`vat: 'non-vat-only'`): a VAT company's service billing.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (D-08-1, D-11-3) · [R-08](../research/tax/R-08-cancel-reissue-cn-dn.md) ·
[R-11](../research/tax/R-11-accrual-basis-invoice-revenue.md) · [ADR-0002](0002-tax-invoice-adjustment-notes.md) ·
[HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §3b · [ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md)
rows 27, 39.
