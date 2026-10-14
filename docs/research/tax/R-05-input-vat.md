# R-05: Input VAT — claim window and month, non-registered vendor, forbidden input VAT (ม.82/5) and its cost treatment, qualifying documents

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I6 | 2026-10-14 |

## Question
In which month is input VAT claimed and how late may it be claimed; what if the vendor is not VAT-registered; which
input VAT is forbidden under ม.82/5 and how is it treated as cost; which documents qualify? Answers: `raw/B2/claude.md`,
`codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Claim in the invoice month (ม.82/3). Later claim for 3 reasons (ประกาศ 4 ข้อ 1) up to **6 months from the month after the invoice month**, with the "ถือเป็นภาษีซื้อในเดือนภาษี..." endorsement. Beyond that, **ม.82/3 caps at 3 years from the invoice date**; RD slide: supplementary return for the invoice month, **cash refund only**. Unregistered vendor's "VAT" = ม.82/5(5), full amount is cost. Forbidden list ม.82/5(1)-(6) + ประกาศ 42. Cost: 82/5(4) and (6) deductible (ม.65 ตรี(6 ทวิ), พ.ร.ฎ. 243); (1),(2),(3),(5) not (from an RD seminar deck). ประกาศ 244/250/252 concern ข้อ 2(4) building/debt-restructuring. | ม.82/3-82/5; ประกาศ 4, 42, 17; พ.ร.ฎ. 243 (via slides) | High (list); Medium (6-month/3-year) |
| Codex | Same 6-month window ("January invoice → through July, not August"), endorsement. Beyond 6 months: **additional return for the original month + refund claim** (ruling กค 0811(กม.06)/พ.941, ม.84/1); the 3-year limit is not a current-month carry-in. Same forbidden list and ม.65 ตรี(6 ทวิ)/พ.ร.ฎ. 243 split; denied VAT does not automatically become deductible. ประกาศ 244 (19 May 2565) = debt-restructuring exceptions to ข้อ 2(4) for transactions to **31 Dec 2569**; 250, 252 add further 2(4) exceptions; 247 (2023) e-invoice wording. ฉบับ 76 dated 8 Apr 2541. | ม.82/3-82/6, 84/1, 86/4, 86/9-86/14, 65 ตรี; ประกาศ 4, 76, 17, 42, 29, 244, 250, 252, 247; พ.ร.ฎ. 243; ruling 941 | High (core); Medium (specialised) |
| Gemini (Ham, Gemini app) | Same 6-month rule and three reasons, but software should **hard-warn at M+5** because "RD guidance and e-Filing validation" use 6 months inclusive (no source). Endorsement attributed to ฉบับ 4 ข้อ 2 **and ฉบับ 89 ข้อ 8**. Beyond 6 months: ค.10 refund or amend the original month within **3 years from the invoice date under ม.84/1(2)**. Same forbidden list and cost split; adds that unauthorised-invoice VAT is non-deductible "unless the buyer can prove damages". Says **ประกาศ 244/250/252 changed the passenger-car clause 2(1)**. ฉบับ 76 dated 1 Apr 2541. ภ.พ.36 / import receipts claimable "≥ receipt month" within the 6-month window. | ม.82/3, 82/5, 82/6, 84/1(2), 86/14, 77/1(22), 65 ตรี; ประกาศ 4, 17, 42, 89; พ.ร.ฎ. 243 | High |

## Agreement
**Partial.** All three agree: default claim month = invoice month; late claim allowed only for the ประกาศ 4 reasons and
**not later than 6 months counted from the month after the invoice month** (M+1 … M+6); the endorsement is required;
an unregistered vendor's "VAT" is forbidden (ม.82/5(5)) and cannot be credited; the ม.82/5 list and ประกาศ 42 items;
82/5(4) and 82/5(6) input VAT may be deducted for CIT, 82/5(1)(2)(3)(5) may not; qualifying documents are the original
full tax invoice (incl. e-tax), DN/CN, ใบแทน, and RD/Customs receipts deemed invoices (ม.86/14). They differ on:

1. **Gemini's M+5 warning.** Contradicts its own reading of ประกาศ 4 and the two other models; no source cited for the
   "e-Filing validation" claim. Ruling 941 counts the window from the month after issue (July invoice, April = too late).
2. **Endorsement source.** Gemini cites ฉบับ 89 ข้อ 8; spot check: ข้อ 8 governs **entries in the purchase-tax report**,
   no endorsement text — **wrong citation** (same error as R-17). The text is in ฉบับ 4 ข้อ 2 วรรคสอง.
3. **Beyond the 6-month window (timing / legal basis).** Claude: 3-year cap in ม.82/3, supplementary return, refund only.
   Codex: additional return for the original month + refund (ruling 941). Gemini: ค.10 or amendment within 3 years
   from invoice date under ม.84/1(2). Spot check: ม.82/3 วรรคสี่ does say "ไม่เกินสามปีนับจากวันที่ได้มีการออกใบกำกับภาษี";
   ruling 941 directs an additional return of the invoice month "เพื่อขอคืนเป็นเงินสด" (it prints "ภ.พ.03", as Codex flagged);
   ม.84/1(2) runs 3 years "นับแต่วันที่ได้ชำระภาษี". Three different clocks are being cited.
4. **ประกาศ 244 scope.** Gemini: passenger-car clause 2(1). Spot check: 244 added debt-restructuring exceptions under
   **ข้อ 2(4)** (sub-items (ก)(ข), (8)(9)) — **Gemini wrong; Claude/Codex right.**
5. **Dates.** ฉบับ 76: Codex 8 Apr 2541, Gemini 1 Apr 2541 — spot check **8 Apr 2541; Gemini wrong.**
6. **Amendments 2020-2026.** Codex lists 244 (2565), 250, 252 (2566), 247 (2566); Claude lists 244/250/252 without dates;
   Gemini mis-describes 244. None changes the 6-month rule or the ม.82/5 categories (all three agree on that).

## Primary-source spot check
Method: RD pages downloaded with curl and read as raw text (not WebFetch summaries). Law stated as of 2026-10-14.
gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) ข้อ 2**, signed 25 Dec 2534, effective 1 Jan 2535, as amended by
  ฉบับ 76 (signed 8 Apr 2541, effective 1 May 2541), https://www.rd.go.th/3417.html and https://www.rd.go.th/3386.html —
  "แต่ต้องไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี"; วรรคสอง: "ถือเป็นภาษีซื้อในเดือนภาษี... ไว้ในใบกำกับภาษีดังกล่าว".
  Confirms all three on the window; confirms Claude/Codex on the endorsement source.
- **ประกาศอธิบดีฯ (ฉบับที่ 89) ข้อ 8**, https://www.rd.go.th/3374.html — "การลงรายการในรายงานภาษีซื้อตามมาตรา 87(2)"; no endorsement
  wording (raw HTML searched). **Gemini's citation wrong.**
- **ประมวลรัษฎากร ม.82/3 วรรคสี่, ม.82/5, ม.84/1**, https://www.rd.go.th/5206.html, https://www.rd.go.th/5207.html —
  ม.82/3: "แต่ต้องไม่เกินสามปีนับจากวันที่ได้มีการออกใบกำกับภาษี"; ม.82/5(1)-(6) as all three list; ม.84/1(1) 3 years from the
  filing deadline, (2) 3 years "นับแต่วันที่ได้ชำระภาษี".
- **ข้อหารือ กค 0811(กม.06)/พ.941**, 9 Jun 2543, https://www.rd.go.th/23990.html — April 2541 receipt of a July 2540 invoice
  "เนื่องจากเกินกำหนดหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี"; must file an additional return "เพื่อขอคืนเป็นเงินสด". Confirms Codex.
- **ประกาศอธิบดีฯ (ฉบับที่ 42)** consolidated, https://www.rd.go.th/3398.html — ข้อ 2(4) debt-restructuring exceptions
  "(เพิ่มเติมโดยประกาศ ... (ฉบับที่ 244)ฯ)"; ข้อ 2(1) passenger cars not annotated with 244. Confirms Codex/Claude.
- **ม.65 ตรี (6 ทวิ)**, https://www.rd.go.th/5939.html — excludes from non-deductibility "ภาษีซื้อที่ต้องห้าม ... ตามมาตรา 82/5 (4)"
  and other input VAT prescribed by decree; **พ.ร.ฎ. ฉบับที่ 243 พ.ศ. 2534 ม.3**, https://www.rd.go.th/2380.html —
  "ภาษีซื้อตามมาตรา 82/5 (6) ... ไปถือเป็นรายจ่าย". Confirms the cost split all three state.
- **ประกาศอธิบดีฯ (ฉบับที่ 17)**, signed 27 Dec 2534, effective 1 Jan 2535, https://www.rd.go.th/3409.html — exists as cited.

## Outcome
**Partial → Ham.** Settled by the sources:

- Claim month = invoice month; later claim only for ประกาศ 4 ข้อ 1 reasons, up to invoice month + 6 (counted from the month
  after issue), with the "ถือเป็นภาษีซื้อในเดือนภาษี..." endorsement.
- Past invoice month + 6: no claim in a current ภ.พ.30; file an additional return for the invoice month and request a refund
  (ruling 941), within the outer limit of 3 years from the invoice date (ม.82/3).
- Non-registered vendor: no input VAT; any "VAT" shown is forbidden (ม.82/5(5)) and non-deductible for CIT (ม.65 ตรี(6 ทวิ)).
- Forbidden input VAT: 82/5(4) and 82/5(6)/ประกาศ 42 items → CIT-deductible cost; 82/5(1),(2),(3),(5) → not deductible.
- Qualifying documents: original full tax invoice / e-tax invoice, DN, CN, ใบแทน, RD and Customs receipts (ม.86/14);
  abbreviated invoices never (ประกาศ 42 ข้อ 2(2)).

Ham must rule on:
(a) the beyond-window workflow: which limitation clock TEAS 2 enforces — 3 years from invoice date (ม.82/3; Claude, Gemini)
or the refund clock of ม.84/1 (Codex) — recommend showing both and blocking only at the earlier;
(b) Gemini's M+5 hard warning — recommend rejecting (no source; contradicts ประกาศ 4 and ruling 941).

## Implementation consequences
- Purchase document fields: invoice date, invoice month, received date, claim month, late-claim reason (ประกาศ 4 ข้อ 1),
  vendor VAT status at invoice date, document type, original/copy, ม.86/4 completeness.
- Claim-month validation: invoice month ≤ claim month ≤ invoice month + 6; claim month > invoice month needs a reason code
  and prints/stores the endorsement.
- Beyond + 6: route to "additional ภ.พ.30 for invoice month + refund" workflow; never into a current return.
- Three independent flags: VAT-creditable, accounting expense/capitalised, CIT-deductible; forbidden sub-reason drives the CIT flag.
- Tests: Jan invoice claimed Jul accepted, Aug rejected; non-registered vendor VAT → not creditable, not CIT-deductible;
  entertainment VAT → not creditable, CIT-deductible.
