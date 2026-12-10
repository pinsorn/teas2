# R-05: Input VAT — claim window and month, non-registered vendor, forbidden input VAT (ม.82/5) and its cost treatment, qualifying documents

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 13, 15, 16 | SP0 §6.2 I6 | 2026-10-14 |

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

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-05-1 (item 10): research replaces the Rec; two separate rights, no "earlier-of" deadline, never into a current return: deferral into a later ภ.พ.30 up to 6 months counted from the month after the invoice month; beyond that, an additional return of the original month and a refund within 3 years (ม.84/1). Reason: ม.82/3 ว.4 with ประกาศ 4/76; ม.84/1(1).
- P-01 (item 12): keep as built (claim not before the month recorded, not after invoice month + 6). Reason: the ceiling is law (ม.82/3, ประกาศ 4); the floor is a system limit.

Still open after round 1: D-05-2 (item 11, Round 2 candidate); P-02, P-04, P-05 (items 13, 15, 16, pending evidence).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-05-2 (item 11): B, no hard warning at invoice month + 5; the window runs 6 months from the month after the invoice month (January invoice accepted in July, rejected in August). Reason: ประกาศ VAT 76; ruling 941.
- P-03 (item 14): confirmed, keep as built; the buyer reduces input VAT in the month the credit note is received; debit notes keep the window. Reason: ม.82/10.

Still open in this note: P-02, P-04, P-05 (items 13, 15, 16, pending evidence).

## Implementation consequences
- Purchase document fields: invoice date, invoice month, received date, claim month, late-claim reason (ประกาศ 4 ข้อ 1),
  vendor VAT status at invoice date, document type, original/copy, ม.86/4 completeness.
- Claim-month validation: invoice month ≤ claim month ≤ invoice month + 6; claim month > invoice month needs a reason code
  and prints/stores the endorsement.
- Beyond + 6: route to "additional ภ.พ.30 for invoice month + refund" workflow; never into a current return.
- Three independent flags: VAT-creditable, accounting expense/capitalised, CIT-deductible; forbidden sub-reason drives the CIT flag.
- Tests: Jan invoice claimed Jul accepted, Aug rejected; non-registered vendor VAT → not creditable, not CIT-deductible;
  entertainment VAT → not creditable, CIT-deductible.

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
| 10 | D-05-1 · R-05 | Ham ruling |
| 11 | D-05-2 · R-05 | Ham ruling |
| 12 | P-01 · R-05 | Ham ruling |
| 13 | P-02 · R-05 | pending evidence |
| 14 | P-03 · R-05 | Ham ruling |
| 15 | P-04 · R-05 | pending evidence |
| 16 | P-05 · R-05 | pending evidence |
| ผ.18 | S-05-1 · R-05 | settled — mock differs |
| ผ.19 | S-05-2 · R-05 | settled — mock differs |
| ผ.20 | S-05-3 · R-05 | settled |

#### 10 — Input VAT beyond M+6: which clock
- Finding: Two separate rights. (1) Deferral of input VAT into a later ภ.พ.30 for a necessary reason: capped at 6 months counted from the month after the invoice month (ม.82/3 ว.4, ประกาศ 4 as amended by 76); ม.82/3 ว.4 also carries a 3-year-from-invoice-date outer ceiling. (2) Past that: additional return of the original month and refund (ค.10) within 3 years of that month's filing deadline (ม.84/1(1); ruling 941). Closure group 3: show two statuses (deferral expired / refund-additional-return frame) and do NOT make the earlier of the two a single legal deadline. Never into a current ภ.พ.30.
- Primary sources: ม.82/3 https://www.rd.go.th/5206.html · ม.83/4 and 84/1 https://www.rd.go.th/5207.html · ประกาศ VAT 76 https://www.rd.go.th/3386.html · ประกาศ VAT 4 https://www.rd.go.th/3417.html · กค 0811(กม.06)/พ.941 https://www.rd.go.th/23990.html
- Status: Ham ruling (2026-12-08; research status was settled — mock differs)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-05-1: two separate rights — deferral into a later ภ.พ.30 up to 6 months from the month after the invoice month; beyond that, an additional return of the original month and a refund within 3 years (ม.84/1); no earlier-of deadline; never into a current return. Earlier: D-05-1 answered: partial. Matches Rec on "show both" and "never into a current ภ.พ.30"; reverses Rec on "block at the earlier" (FR §1 ข้อ 10 and CS group 3 say the two rights keep separate deadlines, so the earlier-of date is not a legal deadline). RC grades 10 แก้ (FR §1 ข้อ 10 settles it). Option A (3 years from invoice date) is only the ม.82/3 ceiling for deferral, not the refund clock.

#### 11 — Input VAT claim through which month
- Finding: Claim window = invoice month, then up to 6 months counted from the month after issue (January invoice: accepted in July, rejected in August), only for a ประกาศ 4 ข้อ 1 reason with the endorsement. No source for a hard warning at month 5.
- Primary sources: ประกาศ VAT 76 https://www.rd.go.th/3386.html · กค 0811(กม.06)/พ.941 https://www.rd.go.th/23990.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-05-2 B: no warning at invoice month + 5; the window runs 6 months from the month after the invoice month. Earlier: D-05-2 answered: matches Rec B (reject the M+5 warning). MASTER cites PEAK for the count; not design evidence, not used.

#### 12 — Late-recorded invoice: which claim month
- Finding: Legal frame is invoice month to invoice month + 6 with a necessary reason (ประกาศ 4 ข้อ 1) and the endorsement. The lower bound (not before the month the bill is recorded, not into a closed period) is a program limit, not law; RC asks to store the date the document was received and the reason. RC grade จำกัด, so not settled.
- Primary sources: ม.82/3 https://www.rd.go.th/5206.html · ประกาศ VAT 76 https://www.rd.go.th/3386.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — P-01 keep as built. Earlier: interim item answered (P-01): upper bound V+6 matches; the floor D is a design rule Ham keeps or drops (product choice).

#### 13 — Expired input VAT: expense and CIT deduction
- Finding: RC (ยืนยันในหลักการ): expiry of the deferral window affects VAT and the bookkeeping write-off separately from CIT. Check the original-month refund route (ข้อ 10) before writing the VAT off to 5170. CIT: if the VAT falls in a forbidden-expense class, add it back (ม.65 ตรี (6 ทวิ)); พ.ร.ฎ. 243 sets exceptions by type. No research file puts expired-window VAT into either class, so CIT deductibility stays open. MASTER's blanket add-back answer is not used (RC limits it by type).
- Primary sources: ม.65 ตรี (6 ทวิ) https://www.rd.go.th/5939.html · พ.ร.ฎ. 243 https://www.rd.go.th/2380.html · ม.82/3 https://www.rd.go.th/5206.html
- Status: pending evidence
- Ham: interim item answered (P-02): record gross, VAT to cost 5170 stands as accounting; refund-route check and CIT deductibility are open, so partial.

#### 14 — Vendor credit note reduces input VAT when
- Finding: Buyer reduces input VAT in the month the credit note is received (ม.82/10); seller reports in the issue month. Keep ม.82/9 (debit note) and 82/10 (credit note) apart; vendor debit notes stay inside the six-month window.
- Primary sources: ม.82/3-82/10 https://www.rd.go.th/5206.html · ป.80/2542 https://www.rd.go.th/3574.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — P-03 confirmed: keep as built. Earlier: interim item answered (P-03): matches the built default.

#### 15 — Unclaimable VAT on assets: capitalise
- Finding: Accounting: unclaimable VAT is part of the asset cost (TAS 16 / TFRS for NPAEs). Tax: base and tax depreciation must be checked by the cause of non-claimability; ม.82/5(2) differs from the (4) and (6) exceptions. RC grade จำกัด.
- Primary sources: TFAC standards https://acpro-std.tfac.or.th/standard/2/-NPAEs · ม.82/3-82/5 https://www.rd.go.th/5206.html · ม.65 ตรี https://www.rd.go.th/5939.html · พ.ร.ฎ. 243 https://www.rd.go.th/2380.html
- Status: pending evidence
- Ham: interim item answered (P-04): partial. Capitalising matches; tax depreciation treatment is open.

#### 16 — Expense claim: VAT only on full invoice
- Finding: Normal case is a full tax invoice in the company name (ม.86/4); ม.86/14 lists other documents treated as tax invoices; abbreviated invoices never (ป.42 ข้อ 2(2)). CIT payee evidence is a separate test from VAT. RC grade จำกัด: other ม.86/14 documents and employee-name invoices are not settled.
- Primary sources: ม.85-86 https://www.rd.go.th/5208.html · ป.42 consolidated https://www.rd.go.th/3398.html · ม.82/3-82/5 https://www.rd.go.th/5206.html
- Status: pending evidence
- Ham: interim item answered (P-05): partial. Matches the normal case; the edge documents are open.

#### ผ.18 — Late input VAT claim: six months and endorsement
- Finding: Claim in the invoice month; late claim only for ประกาศ 4 ข้อ 1 reasons, up to 6 months counted from the month after issue, with the endorsement text; the right to file an additional return or refund is separate.
- Primary sources: ประกาศ VAT 4 https://www.rd.go.th/3417.html · ประกาศ VAT 76 https://www.rd.go.th/3386.html · ม.82/3 https://www.rd.go.th/5206.html
- Status: settled — mock differs
- Ham: none (S-05-1 settled by source). The Gemini cite to ฉบับ 89 ข้อ 8 for the endorsement is wrong (ข้อ 8 covers the purchase-tax report, https://www.rd.go.th/3374.html).

#### ผ.19 — Unregistered vendor VAT and CIT treatment
- Finding: Unregistered vendor VAT is forbidden (ม.82/5(5)) and not CIT-deductible; ม.82/5(4) and (6) VAT is deductible (ม.65 ตรี (6 ทวิ), พ.ร.ฎ. 243); (1), (2), (3), (5) are not. RC: split VAT credit from CIT deductibility by type.
- Primary sources: ม.82/5 https://www.rd.go.th/5206.html · ม.65 ตรี https://www.rd.go.th/5939.html · พ.ร.ฎ. 243 https://www.rd.go.th/2380.html · ป.42 https://www.rd.go.th/3398.html
- Status: settled — mock differs
- Ham: none.

#### ผ.20 — Documents that qualify for input VAT
- Finding: Original full tax invoice or e-tax invoice, debit note, credit note, ใบแทน, RD or Customs receipt (ม.86/14); abbreviated invoices never (ป.42 ข้อ 2(2)).
- Primary sources: ม.86/14 https://www.rd.go.th/5208.html · ป.42 https://www.rd.go.th/3398.html
- Status: settled
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/domain/claim-window.ts`, `frontend/src/mocks/engine/purchase-vat.ts` — today a bill recorded after invoice month + 6 is forfeited (VAT to 5170) with no second status and no route to an additional return or refund (`filings/index.ts`: an additional return is outside the system) → research: two separate statuses (deferral expired / refund and additional-return frame of ม.84/1(1)), route to additional return of the invoice month plus refund, never into a current ภ.พ.30 (items 10, 13, ผ.18)
- same files — today no late-claim reason field, no received date and no endorsement text → research: store received date and reason code (ประกาศ 4 ข้อ 1), print the endorsement; claim floor at the recorded month stays a design rule (items 12, ผ.18)
- `purchase-vat.ts` — today unclaimable VAT sits in one 5170 bucket with no CIT flag → research: three independent flags (VAT credit, accounting, CIT) driven by the ม.82/5 sub-reason; tax depreciation of capitalised VAT by cause (items 13, 15, ผ.19)
