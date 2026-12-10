# ADR-0012: A deposit that forms part of the price carries output VAT on receipt; a vendor advance is withheld at payment; netting carries WHT

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 | Accepted | Ham, orchestrator |

## Context

- SP0 §5.11: unapplied receipts and payments become `CustomerDeposit` / `VendorPrepayment` and are applied later;
  "The VAT treatment of deposits follows the tax-point rules [SP-R]". AR and AP of the same party can be netted
  (หักกลบ) with a settlement document. WHT at settlement is part of the settlement.
- SP0 §6.3: `tax_point_date` — "TI: equals `document_date`. Other cases [SP-R]".
- SP0 §3.1: RC posts "cash / AR / WHT receivable"; WT is issued by the system on payment and "follows its PV /
  payslip". SP0 §7.11: "Issues | PV / PR → WT".
- The mock's interim defaults (SP1c group 04 finance, 2026-10-16; `frontend/src/mocks/engine/`):
  - P-10: no output VAT on a customer deposit; `ledger.ts` posts the RC's deposit remainder to `CustomerDeposit` with
    no `OutputVat` on it.
  - P-11: no WHT on a vendor prepayment PV.
  - P-08: prepayment, netting and write-off of a PB with WHT-typed lines are refused (`settle.prepayment_wht`,
    `settlement-records.ts`); the bill must be paid by a PV.
- The research (accountant questions 24, 25, 34 and ผ.32; R-06, R-09) reverses all three: ป.73/2541 ข้อ 1–2,
  ม.78/1(1), ม.50.

## Decision

Ham rulings 2026-12-08 round 2 (Sana's ruling pack, research-backed):

1. **P-10 (item 34; the deposit and advance part of ผ.32):** a deposit or advance that forms part of the price
   creates output VAT when it is received (ป.73/2541 ข้อ 2; ม.78/1(1)). Exceptions, with no VAT on receipt:
   returnable-container deposits and qualifying rent deposits.
2. **P-11 (item 25):** an advance to a vendor that is consideration is withheld at payment; a refundable deposit is
   not (ป.73/2541 ข้อ 1).
3. **P-08 (item 24):** an offset counts as a payment, so WHT applies; netting is allowed together with WHT (ม.50;
   ป.73/2541).

Not ruled here: the retention part of ผ.32 (research only); the write-off of the last satang of a WHT bill (P-08's
refusal of a write-off stands); refunding or forfeiting a deposit that carried output VAT.

## Consequences

- **Output VAT on a deposit (invariant):** output VAT on the deposits + output VAT on the final invoice = output VAT on
  the full price, to the satang. The final invoice charges VAT on the remainder only. Illustration (price 1,000.00,
  VAT 7%, deposit 100.00 received first):
  - receipt: Dr cash 107.00 / Cr `CustomerDeposit` 100.00, Cr `OutputVat` 7.00;
  - final invoice: Dr `CustomerDeposit` 100.00, Dr AR 963.00 / Cr revenue 1,000.00, Cr `OutputVat` 63.00;
  - cash 107.00 + 963.00 = 1,070.00; output VAT 7.00 + 63.00 = 70.00. Where VAT on the remainder and the difference
    disagree by 0.01, the SP4.3 spec fixes the rounding.
- The deposit's tax point is the receipt date, and a tax invoice is due then. Which document carries it (the RC, or a
  TI for the deposit) is the SP4.3 / SP4.5 spec's choice.
- The deposit document records whether the deposit forms part of the price. The two exceptions post no VAT; they stay
  in `CustomerDeposit` until applied or refunded.
- **WHT on a vendor advance (invariant):** WHT on the advance + WHT on the later payment = WHT on the full
  consideration, for the same income type and rate. The applied advance is not withheld again. Illustration (service
  10,000.00 at 3%, VAT left out):
  - advance: Dr `VendorPrepayment` 4,000.00 / Cr cash 3,880.00, Cr `WhtPayable` 120.00, with a WT;
  - bill and application: Dr expense 10,000.00 / Cr AP 10,000.00; Dr AP 4,000.00 / Cr `VendorPrepayment` 4,000.00;
  - payment of the rest: Dr AP 6,000.00 / Cr cash 5,820.00, Cr `WhtPayable` 180.00, with a WT;
  - WHT 120.00 + 180.00 = 300.00 = 3% × 10,000.00; AP clears exactly.
- A refundable deposit carries no WHT when paid. When it is later applied to the price, decision 3 (an offset counts
  as a payment) is the nearest rule; the SP4.5 spec states it.
- **Netting with WHT (invariant, Dr = Cr):** Dr AP cleared + Dr WHT receivable (withheld by the customer) = Cr AR
  cleared + Cr WHT payable (withheld by us).
  Example: AP 5,000.00 cleared with 3% withheld → `WhtPayable` 150.00, AR cleared 4,850.00.
- Netting a WHT-typed bill issues a WT. Either the netting document issues it, or the netting runs through a PV; the
  SP4.4 / SP4.5 spec chooses.
- No mock or code changed: `ledger.ts` still posts no output VAT on a deposit, and `settlement-records.ts` still refuses
  prepayment and netting on a WHT-typed bill.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §5.11 "The VAT treatment of deposits follows the tax-point rules [SP-R]": filled by decision 1. The Deposits
  bullet adds decision 2; the Netting bullet adds decision 3.
- SP0 §6.3 `tax_point_date` "Other cases [SP-R]": a deposit or advance that forms part of the price takes the receipt
  date. Other cases stay [SP-R].
- SP0 §3.1 posting column of the document that carries the deposit's tax invoice (RC today: "cash / AR / WHT
  receivable"): adds `CustomerDeposit` and output VAT.
- SP0 §3.1 WT row ("follows its PV / payslip") and §7.11 "Issues | PV / PR → WT": add the netting document, unless
  netting runs through a PV.
- SP4.2 `DOC_TYPES`: no change.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (P-08, P-10, P-11, S-09-2) ·
[R-06](../research/tax/R-06-wht-rates-modes-50tawi.md) · [R-09](../research/tax/R-09-tax-point.md) ·
[HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §5, §7 ·
[ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md) rows 24, 25, 34, ผ.32.
