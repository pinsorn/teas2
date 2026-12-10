# R-09: Tax point (ม.78, ม.78/1) for goods and services, deposits and advance payments, instalments; when the tax invoice must be issued

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 33 | SP0 §6.3, §5.11 | 2026-10-14 |

## Question
When does VAT liability arise for goods and services, for deposits/advances and for instalments, and when must the
tax invoice be issued? Answers: `raw/B1/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Goods: earliest of delivery, ownership transfer, payment, invoice. Hire-purchase: each instalment due date or earlier payment/invoice. Services: earliest of payment, invoice, use. Advances/deposits for services taxable on receipt (ป.73/2541 ข้อ 2(3)(ข)); rent deposits for immovable property exempt if ป.73 ข้อ 3(2) conditions met. Invoice "ในทันที" (ม.86). Late = ม.89(5) 2x + ม.90/2(3). Cites กค 0702/พ./724 for invoice-date rule. **No same-day aggregation.** | ม.78, 78/1, 86, 89(5), 90/2(3); ป.73/2541; rulings 7621, 941, 724, 371 | Medium |
| Codex | Same goods/services/hire-purchase triggers. Use-of-service not automatic on handover (กค 0706/พ./6743). Deposits/advances linked to consideration enter the base on receipt; exceptions in ป.73/2541 (returnable containers, immovable rent). Invoice at tax point; **same-day aggregation for repeat same-kind supplies to one buyer** (ป.155/2560 amending ป.86/2542 ข้อ 1). | ม.78, 78/1, 78/3, 86; ป.73/2541 ข้อ 2-4, 6; ป.155/2560; กค 0706/พ./6743 | High (goods); Medium (services, deposits) |
| AGY (Gemini) | Same triggers. Goods deposits taxed on receipt (ป.73 ข้อ 2(3)(ก)) except undetermined sale-vs-hire-purchase bookings (ป.36/2536 ข้อ 1) and returnable containers. **Service security deposits taxable on receipt even if refundable**, refund via CN (ฉบับ 82 ข้อ 2(2)). **Retention money taxed on gross progress payment; no VAT on release.** Special points: consignment (ฉบับ 8), utilities, intangibles, credit cards (กฎกระทรวง 189). Same-day aggregation (ป.155/2560). | ม.78, 78/1, 78/3, 86; ป.73/2541; ป.36/2536; ป.86/2542 ข้อ 1; กฎกระทรวง 189; กค 0702/238 (2023); กค 0702/7981 | High |

## Agreement
**Partial.** The ม.78/78/1 triggers (goods: delivery or earlier ownership/payment/invoice; hire-purchase: due date or
earlier payment/invoice; services: payment or earlier invoice/use; staged services by completed part) and "invoice
immediately at the tax point" are agreed by all three and confirmed. Concrete differences for Ham:

1. **Same-day aggregation exception (timing).** Codex and Gemini: one consolidated invoice per buyer per business day
   for repeat same-kind supplies paid on the spot (ป.155/2560). Claude omits it. Confirmed in ป.86/2542 ข้อ 1.
2. **Retention money (conditions).** Gemini only: retention is part of the progress-payment VAT base; no VAT on release.
   Claude and Codex silent. Confirmed in ป.73/2541 ข้อ 1(2)(ข).
3. **Refundable service security deposits (conditions).** Gemini: taxable on receipt even if refundable, with a quoted
   phrase "ไม่ว่าเงินประกันดังกล่าวจะต้องคืน...". Claude/Codex: deposits connected with the price are taxable; refundable
   label alone does not exclude (Codex). Spot check: substance supported by ข้อ 2(3)(ข) (liability on receipt), **but
   Gemini's quoted phrase is not on the RD page** — the quote is not verbatim.
4. **"Use of service" handover.** Codex adds กค 0706/พ./6743: delivery note + billing without payment did not trigger
   VAT on those facts. Not opened here; Claude and Gemini do not address it.
5. **Special tax points (legal basis).** Gemini alone cites กฎกระทรวง 189 (utilities, intangibles, credit cards),
   ป.36/2536 (booking before sale-vs-hire-purchase decided), ฉบับ 8 (consignment) and rulings กค 0702/238 (16 Jan 2566)
   and กค 0702/7981. **Not opened by the consolidator — unverified, neither confirmed nor refuted.**
6. **Wrong citation in Claude.** Claude's `https://rd.go.th/34722.html`, cited as "กค 0702/พ./724 (14 Mar 2551)", is
   actually Supreme Court judgment ฎีกา 4167/2549 on fake input invoices; it says nothing on invoice timing. The ruling
   724 itself was not located.

## Primary-source spot check
Opened 2026-10-14; law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.78, ม.78/1** (Revenue Code, VAT in force 1 Jan 2535; RD page updated 30-10-2023),
  https://www.rd.go.th/5205.html — goods (ข): "ได้รับชำระราคาสินค้า", (ค): "ได้ออกใบกำกับภาษี" as earlier triggers;
  services (ข): "ได้ใช้บริการไม่ว่าโดยตนเองหรือบุคคลอื่น". No amendment notes on ม.78/78/1 — but the page was last updated
  30-10-2023, so it **cannot show 2024-2026 changes**; the ม.86 page (updated 16-09-2025) and ม.89 page (updated
  08-07-2026) show no change to the tax-point rules either. Says what all three claim.
- **ม.86 วรรคหนึ่ง** (https://www.rd.go.th/5208.html) — "และต้องจัดทำในทันทีที่ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น".
  Confirms all three.
- **คำสั่งกรมสรรพากร ที่ ป.73/2541**, กรมสรรพากร, 30 Jun 2541 (effective that date, ข้อ 6), amended by ป.74/2541
  (28 Jul 2541), https://www.rd.go.th/3580.html — ข้อ 2(3)(ข): liability "เกิดขึ้นในขณะได้รับชำระเงินดังกล่าว"; ข้อ 1(2)(ข):
  retention "ไม่ต้องนำเงินประกันผลงานดังกล่าวมาเสียภาษีมูลค่าเพิ่มอีก" on release; ข้อ 3(1) returnable containers refunded
  "ทันทีที่มีการคืนภาชนะบรรจุสินค้า โดยไม่มีเงื่อนไข"; ข้อ 3(2) rent deposit ≤ "3-6 เท่าของค่าเช่ารายเดือน", lease ≤ 3 years.
  Confirms Gemini on retention, Claude/Codex on rent deposits. Gemini's "ไม่ว่าเงินประกัน..." phrase **not found**.
- **คำสั่ง ป.86/2542 ข้อ 1** (as amended by ป.155/2560, in force 26 Jan 2560), https://www.rd.go.th/3568.html — same-kind
  repeat sales to one buyer in one business day may get one consolidated invoice that day. Confirms Codex/Gemini.
- **https://www.rd.go.th/34722.html** — page is ฎีกา 4167/2549 (fake invoices), not กค 0702/พ./724. Claude's citation is wrong.

## Outcome
**Provisional pending Ham.**

- Goods: tax point = delivery, or earlier ownership transfer, payment or tax-invoice issue, to that extent (ม.78(1)).
- Title-retained hire-purchase/instalment sale: each instalment due date, or earlier payment/invoice (ม.78(2)).
  Ordinary credit sale with title passing on delivery: delivery.
- Services: payment, or earlier tax invoice or use of the service (ม.78/1(1)); staged services by part (ม.78/1(2)).
- Advances, deposits, booking money linked to the price: tax point on receipt (ป.73/2541 ข้อ 2), except returnable-
  container deposits and qualifying immovable-property rent deposits (ข้อ 3). Retention money: VAT on the gross progress
  payment; none on release (ข้อ 1(2)(ข)).
- Tax invoice: immediately at the tax point (ม.86); same-day consolidated invoice allowed for repeat same-kind sales to
  one buyer (ป.86/2542 ข้อ 1 as amended 2560).
- Ham to rule: whether to implement Gemini's unverified special cases (กฎกระทรวง 189, ป.36/2536, consignment) now or
  defer them behind a manual override.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-09-1 (item 32): B, special tax points deferred behind a manual tax-point override. Reason: ม.78–78/3 and กฎกระทรวง 189 vary by transaction type.

Still open after round 1: D-09-2 / item 33 (pending evidence); P-10 (item 34, Round 2 candidate).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- P-10 (item 34) and the deposit part of S-09-2 (ผ.32): the interim default is reversed; a deposit or advance that forms part of the price creates output VAT when received; exceptions: returnable-container deposits and qualifying rent deposits. The retention part of ผ.32 is research (settled), not ruled. Reason: ป.73/2541 ข้อ 2; ม.78/1(1). ADR-0012.

Still open in this note: D-09-2 / item 33 (pending evidence).

## Implementation consequences
- Store delivery, title transfer, payment, invoice, instalment-due and use dates; tax point = earliest applicable per
  taxable portion.
- Deposit/advance receipt → tax invoice and output VAT on receipt; final invoice deducts the already-taxed amount.
- Retention: VAT on gross; release receipt carries no VAT.
- Service billing defaults to ใบแจ้งหนี้ (not a tax invoice) until payment; warn that issuing a tax invoice early sets the tax point.
- Same-day consolidation profile only for same buyer + same kind + paid on the spot.
- Tests: deposit 30 % then delivery → VAT on 30 % then 70 %; hire-purchase instalment unpaid on due date still creates
  liability; retention release → zero VAT.

### Accountant research 2026-12

Research of 2026-12-07/08 on the accountant questions (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08.
Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).
Every row: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md). Ham's open list: [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).
Ham rulings of 2026-12-08 are recorded in the Outcome and the item blocks; other recorded Ham outcomes in this note are unchanged. In the item blocks, a "Ham:" line names the Ham decision point the item touches;
"D-xx answered" means the research answers it, not that Ham has decided. Ham decides in HAM-RULINGS-2026-12.md.

| Item | Maps to | Status |
|---|---|---|
| 32 | D-09-1 | Ham ruling |
| 33 | D-09-2 | pending evidence |
| 34 | P-10 | Ham ruling |
| ผ.31 | S-09-1 | settled |
| ผ.32 | S-09-2 | Ham ruling |
| ผ.33 | S-09-3 | settled |

#### 32 — Special tax points: automatic or manual
- Finding: ม.78–78/3 and กฎกระทรวง 189 give special tax points (utilities, intangibles, vending machines, credit-card payments); consignment and booking have contract-specific conditions. The spot check in this note did not open them; RC grades the matter a policy choice. Defer behind a manual tax-point override.
- Primary sources: ม.77–79 https://www.rd.go.th/5205.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-09-1 B: deferred behind a manual tax-point override. Earlier: D-09-1 supports Rec B (defer, manual override); remains a product choice.

#### 33 — Delivery note as use of service
- Finding: Ruling 6743 treats made-to-order work as a service; a delivery note and billing without payment did not itself create the tax point. Facts matter: issue of a tax invoice or actual use earlier still creates it (ม.78/1(1)). Keep the use date as its own field.
- Primary sources: กค 0706/พ./6743 https://www.rd.go.th/32686.html · ม.77–79 https://www.rd.go.th/5205.html
- Status: pending evidence
- Ham: D-09-2 partial: matches Rec B (not automatic, manual use-date field), but the ruling is fact-specific so the legal point is not closed.

#### 34 — VAT on customer deposits and advances
- Finding: Deposits, advances and booking money linked to the price are taxable when received (ป.73/2541 ข้อ 2; ม.78/1(1)), with an invoice at receipt and deduction at the final invoice. Exceptions: returnable containers, rent deposits meeting ป.74/2541 conditions. Retention money: VAT on the gross progress payment, none on release. Test: 30% deposit then delivery → VAT on 30% then on 70%. MA example: receipt 10,700 → output VAT 700.
- Primary sources: ป.73/2541 https://www.rd.go.th/3580.html · ป.74/2541 https://rd.go.th/3578.html · ม.77–79 https://www.rd.go.th/5205.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — P-10 reversed: a deposit or advance that forms part of the price creates output VAT when received; exceptions: returnable-container deposits, qualifying rent deposits (ADR-0012). Earlier: interim item P-10 answered, REVERSED: the built default (no VAT on a deposit, tax point open) is wrong. Not a conflict with a recorded ruling.

#### ผ.31 — Tax points by sale type
- Finding: Goods: delivery, or earlier title transfer, payment or invoice (ม.78(1)); hire-purchase: each due date or earlier payment or invoice (ม.78(2)); services: payment or earlier invoice or use (ม.78/1(1)), staged by part; invoice immediately (ม.86). Keep delivery, title, payment, invoice, due and use dates.
- Primary sources: ม.77–79 https://www.rd.go.th/5205.html · ม.85–86 https://www.rd.go.th/5208.html
- Status: settled
- Ham: none

#### ผ.32 — Deposits and retention money
- Finding: Same rule as item 34 (ป.73/2541 ข้อ 2–3, ข้อ 1(2)(ข)). RC: confirm the business type and the retention conditions before applying exceptions.
- Primary sources: ป.73/2541 https://www.rd.go.th/3580.html · ป.74/2541 https://rd.go.th/3578.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — the deposit and advance part, as P-10; the retention part is research (settled), not ruled. Earlier: interim item P-10 answered (reversed).

#### ผ.33 — Same-day consolidated invoice
- Finding: Repeat same-kind sales to one buyer may be covered by one same-day invoice (ป.86/2542 ข้อ 1 as amended by ป.155/2560). Test profile: same buyer, same kind, paid on the spot.
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html
- Status: settled
- Ham: none

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/ledger.ts` — today the deposit is credited to CustomerDeposit with `depositAmount` and no OutputVat is posted (plan note `docs/plans/sp1c/04-finance.md` line 137) → research: output VAT and tax invoice on receipt, deducted at the final invoice; no VAT on retention release (items 34, ผ.32, P-10).
