# รายการตัดสินใจ — SP-R Task 6 (decision list for Ham)

Prepared 2026-10-14 from the 20 notes `R-01 … R-20` and the register `README.md`. All evidence is copied from the notes'
"Primary-source spot check"; nothing new was researched. Models: Claude, Codex, Gemini (Gemini = Ham's Gemini app run).

## วิธีตอบ (how to answer)

- Reply per id, e.g. `D-03-2: A`. Several are fine in one line: `D-01-1: A, D-01-2: B, D-20-1: A`.
- `ok-rec` = accept the consolidator's recommendation. `ok-rec R-05` = accept all recommendations in that rule.
- `more` = research more (that rule is re-run alone, plan Task 6 Step 2). `C`/free text = your own ruling.
- "Settled by source" lines (`S-NN-n`) need no answer; reply `S-NN-n: no` only if you disagree.
- Recommendation strength: **Strong** = primary source settles or all models converge; **Medium** = source supports part,
  rest is design judgment; **Weak** = no primary source, judgment call or unverified.

## สรุป (summary)

| Rule | Topic | Open points | Settled by source | Recommendation strength |
|---|---|---|---|---|
| R-01 | การปัดเศษ VAT (per line vs total) | 3 | 4 | Medium |
| R-02 | เนื้อหาใบกำกับภาษีเต็มรูป | 2 | 5 | Strong |
| R-03 | เลขที่ใบกำกับภาษี/ใบเสร็จ | 2 | 4 | Medium |
| R-04 | ระยะเวลาเก็บเอกสาร / ความไม่เปลี่ยนแปลง | 4 | 5 | Medium |
| R-05 | ภาษีซื้อ | 2 | 4 | Strong |
| R-06 | หัก ณ ที่จ่าย / 50 ทวิ | 5 | 6 | Medium |
| R-07 | Reverse charge ม.83/6 / ภ.พ.36 | 1 | 4 | Strong |
| R-08 | ยกเลิก/ออกใหม่, ใบลดหนี้/เพิ่มหนี้ | 3 | 4 | Medium |
| R-09 | จุดความรับผิดภาษี | 2 | 4 | Medium |
| R-10 | เกณฑ์จดทะเบียน VAT | 1 | 3 | Strong |
| R-11 | เกณฑ์สิทธิ / รายได้ตอนออกใบแจ้งหนี้ | 3 | 4 | Weak |
| R-12 | ภาษีซื้อเกิน ภ.พ.30 | 1 | 3 | Strong |
| R-13 | เงินเดือน PIT / SSO | 4 | 4 | Weak |
| R-14 | CIT / ภ.ง.ด.51 / ขาดทุนสะสม | 4 | 4 | Medium |
| R-15 | งบการเงิน DBD แบบ 2 | 3 | 4 | Medium |
| R-16 | ขายสินทรัพย์ใช้แล้ว / ค่าเสื่อมราคา | 4 | 4 | Medium |
| R-17 | วันที่ในใบกำกับภาษี / ออกย้อนหลัง | 2 | 4 | Weak |
| R-18 | รูปแบบไฟล์ RD / สปส. | 4 | 4 | Medium |
| R-19 | จ่ายเงินไปต่างประเทศ ม.70 / ภ.ง.ด.54 | 4 | 4 | Medium |
| R-20 | อัตรา VAT / พ.ร.ฎ. | 2 | 3 | Strong |
| **Total** | 20 rules | **56** | **81** | |

---

## R-01 · การปัดเศษ VAT (per line vs total; SP0 §6.2 I2)
**Strength:** Medium

Settled by source:
- S-01-1: round at the 3rd decimal, < 5 drop, ≥ 5 round up (ป.86/2542 ข้อ 4(6)); inclusive prices use 7/107.
- S-01-2: seller owes VAT computed on value × rate; buyer claims the lower of printed/computed; a non-rounding gap blocks the claim (ข้อ 4(6) ว.3, ข้อ 10).
- S-01-3: multi-sheet invoice shows total value and VAT once, on the last sheet (ข้อ 9).
- S-01-4: no source mandates per-line or total computation; total expressly permitted (กค 0706/พ./691). Gemini's "มูลค่ารวม…ทั้งหมด" quote is misattributed; กค 0811/6268 is a Customs ruling (wrong cite).

**D-01-1** Compute invoice VAT once on the taxable total per rate, or per line?
- A (Codex "defensible default", Gemini "statutory standard", Claude's best reading): one rounding on the taxable total per rate; per-line VAT display-only, allocated with a residual line so lines sum to the total.
- B (Claude "conditionally acceptable", Gemini "valid invoice"): per-line half-up rounding, summed.
- Evidence: no text decides; ruling 691 permits total (https://www.rd.go.th/30745.html); ข้อ 10 only tolerates the rounding gap (https://www.rd.go.th/3568.html).
- Rec: A (Strong) — legal under every reading; 2 × ฿0.50 at 7% gives 0.07 not 0.08.
- Impact: invoice engine SP0 §6.2 I2, output VAT and ภ.พ.30 totals.
- **Orchestrator note:** A **changes SP0 I2** (today: per line, header = Σ lines) and needs an ADR + engine rework; the
  SP1ab mock and Ham's CN/DN rule B (2026-10-14) are built on per-line VAT. B keeps everything as built. Both are legal.

**D-01-2** Negative amounts (CN): how to round?
- A (Claude): round the magnitude, then apply the sign (CN VAT = VAT on its own difference).
- B (Codex): always compute as a reversal of the original document's figures. Gemini silent.
- Evidence: none in any source opened.
- Rec: A (Weak) — matches ม.86/10 "VAT on the difference"; add a test that CN VAT never exceeds the original's.
- Impact: CN/DN engine SP0 §6.2 I9 / §6.5 G3 (R-08).
- **Already decided by Ham (2026-10-14, SP1b gate): rule B** — each CN/DN line per tax code carries that code's actual
  VAT change (original vs proposed), so note total = |delta|. Confirm or override here.

**D-01-3** Does the พ.ร.ฎ. 10 ม.5 baht-fraction exemption ("เศษของบาท") change ภ.พ.30 / ภ.พ.36 payable totals?
- A: apply it (drop satang in the payable). B: ignore it, pay exact satang. C: research more. No model addressed it.
- Evidence: exempts "เศษของบาทจากการคำนวณภาษี" (https://www.rd.go.th/2376.html); effect on returns unresearched.
- Rec: C (Weak) — implement exact satang meanwhile; research before R-12 / R-18 return formats are frozen.
- Impact: ภ.พ.30 / ภ.พ.36 payable line, export formats §6.7.

## R-02 · เนื้อหาใบกำกับภาษีเต็มรูป (SP0 §6.2 I3)
**Strength:** Strong

Settled by source:
- S-02-1: eight ม.86/4 items, "ใบกำกับภาษี" prominent, seller establishment (สำนักงานใหญ่/สนญ/HO/HQ/00000 or สาขาที่ NNNNN) — ม.86/4, ฉบับ 39 ข้อ 8.
- S-02-2: buyer 13-digit TIN + branch only when the buyer is VAT-registered, invoices from 1 Jan 2558; non-registered buyer = name and address (ฉบับ 39 ข้อ 7, 9). Claude's 2557 doubt resolved.
- S-02-3: English + THB is pre-approved (ฉบับ 92 ข้อ 2; ป.86/2542 ข้อ 8 ว.1); other language/currency needs DG approval. Claude wrong. Confirm to accept.
- S-02-4: only an entitled VAT registrant may issue the label (ม.86/13); consequences ม.89(6) 2x, ม.90/4(3).
- S-02-5: e-signed invoice printed on paper carries the ฉบับ 39 ข้อ 11 sentence (ฉบับ 247, from 6 Jan 2566).

**D-02-1** Are ม.82/16 gross-turnover registrants in TEAS 2 scope (Gemini says they are barred from issuing)?
- A (Gemini): barred issuers; gate the label for them. B (Claude, Codex do not list): out of scope for TEAS 2.
- Evidence: Gemini-only, not checked by the consolidator.
- Rec: B (Medium) — outside the SME core; revisit when sourced.
- Impact: tenant eligibility / label gating SP0 §6.2 I3.

**D-02-2** Adopt Gemini's "document-set legends must be pre-printed/computer-generated, rubber stamp invalidates input tax"?
- A (Gemini, unverified): adopt as a hard rule. B: do not adopt as a rule (system-generated legends anyway).
- Evidence: unverified; no source opened.
- Rec: B (Medium) — printing legends from the system is harmless, but do not state it as law.
- Impact: invoice copy/legend template.

## R-03 · เลขที่ใบกำกับภาษี/ใบเสร็จ (SP0 §6.2 I4, §5.14)
**Strength:** Medium

Settled by source:
- S-03-1: serial number required, book number only if books are used (ม.86/4(4), 86/9, 86/10).
- S-03-2: invoices issued per establishment (ม.86 ว.3); full invoices issued in sequence (กค 0811/พ.9254).
- S-03-3: monthly reset and separate series by customer category or cash/credit are permitted (กค 0811/พ./11941, 4076).
- S-03-4: cancelled number stays in the series, marked ยกเลิก, never reused, noted in the report of the replacement month (ป.86/2542 ข้อ 25).

**D-03-1** Is an unexplained number gap a hard error or a reconciliation warning?
- A (Gemini): forbidden; software must prevent it (cites ฉบับ 89 ข้อ 7, 14). B (Claude, Codex): no primary rule; warning + explanation per gap.
- Evidence: ฉบับ 89 contains no gap rule (ข้อ 14 is system security) — https://www.rd.go.th/3374.html.
- Rec: B (Medium) — month-end gap report, each gap explained (cancelled/voided/failed allocation); allocation atomic at issue.
- Impact: numbering and month-end close SP0 §6.2 I4 / §5.14.

**D-03-2** Is a separate series per branch mandatory or a default?
- A (Gemini): mandatory (ม.86 ว.3). B (Claude, Codex): default only (ป.86/2542 ข้อ 15 / inference).
- Evidence: ม.86 ว.3 "ออกเป็นรายสถานประกอบการ" supports per-establishment issue but does not prescribe a numbering series (https://www.rd.go.th/5208.html).
- Rec: A (Medium) — key uniqueness on issuer + establishment + document type + series; format/reset stays a tenant setting.
- Impact: numbering schema SP0 §5.14.

## R-04 · ระยะเวลาเก็บเอกสาร / ความไม่เปลี่ยนแปลง (SP0 §6.2 I5, §7.12)
**Strength:** Medium

Settled by source:
- S-04-1: books and accounting vouchers ≥ 5 yrs from closing date, ≤ 7 if DBD orders (พ.ร.บ.การบัญชี ม.14).
- S-04-2: VAT reports/invoices/copies ≥ 5 yrs from filing or report date, +2 yrs after cessation, ≤ 7 by RD order (ม.87/3); receipt stubs, daily small-sale records, delivery-note copies ≥ 5 yrs (ม.105 ทวิ/ตรี/จัตวา).
- S-04-3: computerised VAT records and any electronically kept Revenue-Code document: no deletion, no trace-free edit; corrections by adjusting entries + automatic correction report (ฉบับ 89 ข้อ 12; ป.121/2545 ข้อ 6(1)(ค)). Claude missed this.
- S-04-4: 10 years is assessment exposure (ป.พ.พ. 193/31), not a minimum (กค 0706/4151); networked books must sit on a computer in Thailand (ม.13 ว.3).
- S-04-5: Gemini's manual strike-through rule and penalty figures are unsupported/wrong (พินัย ≤ 5,000) — not adopted.

**D-04-1** Apply the append-only / correction-report standard to all tenants, or only VAT registrants?
- A (Codex, Gemini; recommended in note): all tenants. B: only where the sources bind (VAT registrants via ฉบับ 89; electronic Revenue-Code docs via ป.121). Claude: design choice only.
- Evidence: ฉบับ 89 ข้อ 10-12 (https://www.rd.go.th/3374.html); ป.121/2545 (https://www.rd.go.th/13489.html); no source forbids wider use.
- Rec: A (Medium) — one ledger model, no per-tenant branch.
- Impact: ledger schema (no UPDATE/DELETE of posted lines) SP0 §7.12 / §6.2 I5.

**D-04-2** Default retention horizon?
- A (Claude, Codex): legal floor = max of the applicable clocks, plus a legal-hold flag. B (Gemini): 10-year default when losses carry forward or an audit is open.
- Evidence: no source makes 10 years a minimum (กค 0706/4151, https://www.rd.go.th/28312.html).
- Rec: A (Medium) — floor + legal hold; 10 years as a selectable tenant policy.
- Impact: retention engine, storage cost SP0 §7.12.

**D-04-3** Hosting outside Thailand?
- A (Claude, Codex): require a Thailand-resident copy or an inspector-permission route. B (Gemini, unsourced): cloud accepted in "modern practice".
- Evidence: ม.13 ว.3 limits networked keeping to a computer "ในราชอาณาจักร" (DBD text of the Act).
- Rec: A (Medium).
- Impact: infrastructure / data residency SP0 §7.12.

**D-04-4** Prompt tenants to notify the DG (form ภ.อ.11) when they keep tax documents only electronically?
- A: yes, in-app reminder (ป.121/2545 ข้อ 7-8 advise it). B: no. No model raised it.
- Evidence: https://www.rd.go.th/13489.html.
- Rec: A (Weak) — cheap reminder, no logic.
- Impact: onboarding checklist.

## R-05 · ภาษีซื้อ (SP0 §6.2 I6)
**Strength:** Strong

Settled by source:
- S-05-1: claim month = invoice month; late claim only for ประกาศ 4 ข้อ 1 reasons, up to invoice month + 6 counted from the month after issue, with the "ถือเป็นภาษีซื้อในเดือนภาษี…" endorsement (ฉบับ 4 ข้อ 2; Gemini's ฉบับ 89 ข้อ 8 cite is wrong).
- S-05-2: non-registered vendor "VAT" is forbidden (ม.82/5(5)) and not CIT-deductible; ม.82/5(4),(6) are deductible cost (ม.65 ตรี(6 ทวิ), พ.ร.ฎ. 243); (1),(2),(3),(5) are not.
- S-05-3: qualifying documents: original full/e-tax invoice, DN, CN, ใบแทน, RD/Customs receipts (ม.86/14); abbreviated invoices never (ประกาศ 42 ข้อ 2(2)).
- S-05-4: ประกาศ 244/250/252 concern ข้อ 2(4) debt restructuring, not passenger cars (Gemini wrong).

**D-05-1** Past invoice month + 6: which limitation clock does TEAS 2 enforce?
- A (Claude, Gemini): 3 years from the invoice date (ม.82/3 ว.4). B (Codex): the refund clock of ม.84/1 (3 years from filing deadline / payment), via additional return + cash refund (กค 0811(กม.06)/พ.941).
- Evidence: ม.82/3 (https://www.rd.go.th/5206.html); ม.84/1 (https://www.rd.go.th/5207.html); ruling 941 (https://www.rd.go.th/23990.html).
- Rec: show both, block at the earlier (Medium) — never into a current ภ.พ.30.
- Impact: purchase workflow SP0 §6.2 I6, additional-return task.

**D-05-2** Gemini's hard warning at invoice month + 5?
- A (Gemini): adopt. B: reject.
- Evidence: contradicts ฉบับ 4 and ruling 941 (window counted from the month after issue); "e-Filing validation" claim has no source.
- Rec: B (Strong) — window is M+1…M+6 (Jan invoice accepted in Jul, rejected in Aug).
- Impact: claim-month validation SP0 §6.2 I6.

## R-06 · หัก ณ ที่จ่าย / 50 ทวิ (SP0 §6.2 I7)
**Strength:** Medium

Settled by source:
- S-06-1: rates (กฎกระทรวง 144 ข้อ 2 / ท.ป.4/2528): rent 5%, professions/hire of work/services/promotion 3%, advertising 2%, transport and non-life premium 1%, prizes 5%, 40(2)/(3) to a company 3%, foundation 10%; pre-VAT base; ≥ 1,000 baht per contract.
- S-06-2: rent, professions, hire of work, advertising, services bind juristic payers only (ท.ป.4 ข้อ 6-12/1; Gemini "any payer" wrong); prizes/performers bind any payer; 40(2) to an individual = ม.50(1) (ภ.ง.ด.1), 40(3)/(4) = ม.50(2) (ภ.ง.ด.2).
- S-06-3: routing: individual 40(5)-(8) → ภ.ง.ด.3, juristic → ภ.ง.ด.53; private payer annuals ภ.ง.ด.1ก / 2ก; 3ก and 1ก พิเศษ are government forms (ม.58).
- S-06-4: mode semantics: ตลอดไป iterates until no tax (ป.7/2528 ข้อ 2; ป.96/2543 ข้อ 1(7)); ครั้งเดียว adds a fixed borne amount once, payee bears the rest (ป.7/2528 ข้อ 3; ป.96/2543 ข้อ 1(8), ตัวอย่าง 6). Claude "no source" wrong; Gemini's quoted sentence not in the order.
- S-06-5: 1% e-WHT legal basis is กฎกระทรวง 402 (Gazette 143/63 ก, 9 Oct 2569), payments 1 Jan 2569 – 31 Dec 2570, only via the ม.3 ปัณรส bank channel; Gemini's MR 389 is stale.
- S-06-6: 50 ทวิ on the ฉบับ 62 form: two identical copies + payer's copy, "ลำดับที่" = row in the return, seven checkboxes (no ภ.ง.ด.1 box); deadlines 7th paper / 15th online (ฉบับ 7/8, returns due to 31 Jan 2570).

**D-06-1** "ออกให้ครั้งเดียว": what is the amount added once?
- A (Claude, Gemini): the first-round tax (B·r; 10,300 base / 309 tax / payee nets 9,991). B (Codex): a user-entered fixed amount.
- Evidence: ป.7/2528 ข้อ 3 "จำนวนเงินที่แน่นอน" (https://www.rd.go.th/3616.html); ป.96/2543 ตัวอย่าง 6 first-round tax added once (https://www.rd.go.th/3558.html).
- Rec: B with the field defaulted to the first-round tax (Medium) — covers both readings.
- Impact: WHT mode BEAR_ONCE, 50 ทวิ payer box, payroll employer-borne tax (R-13).

**D-06-2** Apply the 1% e-WHT rate now, before ท.ป.4/2528 is amended?
- A: apply from MR 402 (effective-dated rows 2026-01-01..2027-12-31, e-WHT flag required). B: wait for the ท.ป.4 amendment. No model decided.
- Evidence: MR 402 (https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf); ท.ป.4/2528 page still ends the 1% windows 31 Dec 2568 (https://www.rd.go.th/3479.html).
- Rec: A (Medium) — the regulation is law; show an "order pending" note.
- Impact: WHT rate table SP0 §6.2 I7, every services/rent payment from 1 Jan 2569.

**D-06-3** Jan–Oct 2569 payments already withheld at normal rates, now that MR 402 is retroactive?
- A: refund/correct (amended returns + new 50 ทวิ). B: leave as filed. No model decided.
- Evidence: MR 402 gazetted 9 Oct 2569 for payments from 1 Jan 2569; no RD guidance on corrections found.
- Rec: flag-only (Weak) — list affected payments as correction candidates, tenant decides; no automatic change.
- Impact: historical data, amended ภ.ง.ด.3/53.

**D-06-4** Do e-WHT transactions skip the ภ.ง.ด.3/53 line and the 50 ทวิ?
- A (Gemini): yes. B (Claude, Codex, implicit): no, file and issue as usual.
- Evidence: MR 364 ข้อ 5 only says the bank issues electronic evidence; no waiver notice opened (https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr364.pdf).
- Rec: B (Strong) until an RD notice says otherwise.
- Impact: ภ.ง.ด.3/53 export, 50 ทวิ issuance.

**D-06-5** Individual-interest rate set (15% under ม.48(3) cases vs PIT scale)?
- A (Codex, Gemini): include "generally 15%". B: out of v1 scope, manual.
- Evidence: rests on ม.50(2)(ข) → ม.48(3); which interest falls there not checked.
- Rec: B (Weak) — outside the SME core; confirm scope.
- Impact: WHT rate table breadth.

## R-07 · Reverse charge ม.83/6 / ภ.พ.36 (SP0 §6.2 I8, §6.5 G2)
**Strength:** Strong

Settled by source:
- S-07-1: liability arises when the fee is paid (ม.78/1(3)); ภ.พ.36 due day 7 after the payment month, day 15 if filed online (MoF ฉบับ 7 ข้อ 1.6(2), returns due to 31 Jan 2570 — dated parameter).
- S-07-2: scope since 1 Sep 2564: registered payer — e-services and other services; non-registered payer — non-electronic only (ม.83/6 as amended by Act 53). Gemini's ม.83/6(3) description is wrong.
- S-07-3: base = full fee before WHT; absorbed WHT is added iteratively (ป.104/2544 ข้อ 4). Gemini right; the gross-up method question is closed (mode semantics in D-06-1).
- S-07-4: penalties and surcharges are not input VAT; a non-registered payer bears the VAT as cost.

**D-07-1** May the ภ.พ.36 input-VAT credit move to a later month?
- A (Claude, Codex): locked to the month of remittance / RD receipt (ป.104 ข้อ 5; ruling 868). B (Gemini, unsourced): any later month within the ประกาศ 4 six-month window.
- Evidence: ป.104/2544 ข้อ 5 (https://www.rd.go.th/3549.html); ruling 868 (https://www.rd.go.th/25561.html) name only the remittance month.
- Rec: A (Strong) — block earlier months; revisit if a ruling says otherwise.
- Impact: ภ.พ.30 input-VAT posting SP0 §6.2 I8 / §6.5 G2.

## R-08 · ยกเลิก/ออกใหม่, ใบลดหนี้/เพิ่มหนี้ (SP0 §6.2 I9, §6.5 G3)
**Strength:** Medium

Settled by source:
- S-08-1: paper cancel-and-reissue: recall, mark ยกเลิก, new number, original date, wording per ป.86/2542 ข้อ 25(3), note in the report of the reissue month; no deadline (กค 0811/พ.9254).
- S-08-2: certificate-signed e-tax invoice/receipt replacement: new number, date of the new preparation, no recall (2023 notification ข้อ 6, rd.go.th pae_TaxInvoiceA.pdf). Claude and Gemini missed this.
- S-08-3: CN/DN grounds ม.82/9-82/10 (+ฉบับ 82), contents ม.86/9-86/10 + ฉบับ 194/195 (buyer TIN/branch from 2558 for registered buyers), event month or next month "when necessary"; one note may cite several invoices (ป.80/2542 ข้อ 4); seller reports in issue month, buyer in receipt month.
- S-08-4: address correction by crossing-out only after an official change within 1 year (ป.86/2542 ข้อ 12).

**D-08-1** Enforce a cumulative CN cap (CN ≤ original value and VAT)?
- A (Gemini states 100% as law; Claude/Codex as inference "cannot reverse more than remains"): enforce as a product guard. B: no cap.
- Evidence: ป.80/2542 states no monetary cap (https://www.rd.go.th/3574.html).
- Rec: A (Medium) — soft block with override and reason; label it a design rule, not law.
- Impact: CN workflow SP0 §6.5 G3.

**D-08-2** Procedure to cancel a wrong paper receipt (ใบเสร็จ)?
- A (Gemini): mirror the invoice procedure — reissue with a new number and "ยกเลิกและออกแทน…" wording. B (Claude/Codex): no primary rule; block cancel or leave to the user.
- Evidence: no primary rule found for paper receipts; e-receipts follow the 2023 notification.
- Rec: A (Weak).
- Impact: receipt module SP0 §6.2 I9.

**D-08-3** CN/DN dated later than event month + 1: warn or block?
- A: warn and require a necessity reason. B: hard block.
- Evidence: ม.86/9, 86/10 allow next-month issue "ในกรณีจำเป็น" (https://www.rd.go.th/5208.html); no further text.
- Rec: A (Medium).
- Impact: CN/DN validation.

## R-09 · จุดความรับผิดภาษี (SP0 §6.3, §5.11)
**Strength:** Medium

Settled by source:
- S-09-1: goods — delivery or earlier title/payment/invoice; hire-purchase — each instalment due date; services — payment or earlier invoice/use; staged services by part (ม.78, 78/1). Invoice "ในทันที" (ม.86).
- S-09-2: advances/deposits linked to the price taxable on receipt, except returnable containers and qualifying immovable-rent deposits (ป.73/2541 ข้อ 2-3); retention money taxed on the gross progress payment, none on release (ข้อ 1(2)(ข)).
- S-09-3: same-day consolidated invoice for repeat same-kind sales to one buyer (ป.86/2542 ข้อ 1 as amended ป.155/2560).
- S-09-4: Claude's "กค 0702/พ./724" link is ฎีกา 4167/2549 (wrong cite); Gemini's refundable-deposit quote is not verbatim (substance supported by ข้อ 2(3)(ข)).

**D-09-1** Implement Gemini's special tax points now (กฎกระทรวง 189 utilities/intangibles/credit cards, ป.36/2536 booking, consignment ฉบับ 8, rulings กค 0702/238, 7981)?
- A (Gemini): implement. B (Claude, Codex silent): defer behind a manual tax-point override.
- Evidence: not opened by the consolidator — unverified.
- Rec: B (Medium).
- Impact: tax-point engine SP0 §6.3.

**D-09-2** Does handover/delivery note alone count as "use of service"?
- A (no model states it; the simple reading of ม.78/1(1)(ข)): handover counts as use automatically. B (Codex): not automatic (กค 0706/พ./6743: delivery note + billing without payment did not trigger).
- Evidence: ruling 6743 not opened.
- Rec: B (Weak) — separate manual "use date" field.
- Impact: service tax point SP0 §6.3.

## R-10 · เกณฑ์จดทะเบียน VAT (SP0 §6.5 G1)
**Strength:** Strong

Settled by source:
- S-10-1: threshold > 1,800,000 baht/year of VAT-taxable base (พ.ร.ฎ. 432 ม.4); exactly 1,800,000 is under; company year = accounting period (ม.5(2)).
- S-10-2: base counted at the VAT tax point (กค 0702/พ./1315), zero-rated included, exempt (ม.81) and out-of-scope excluded, branches aggregated. Claude's receipts-vs-accrual question closed.
- S-10-3: register within 30 days of the day the base first exceeds the ceiling (ม.85/1(1)(ก)); VAT is owed from the crossing even if registered within 30 days (ruling 1315); late registration ม.89(1)/89/1 (ruling 7643). Ham to confirm.

**D-10-1** Model Gemini's unverified claims (registrant status from the ภ.พ.01 filing date; all input VAT disallowed in the unregistered period)?
- A (Gemini): model them. B (Claude, Codex): do not until sourced.
- Evidence: ประกาศ 57 ข้อ 12 not opened; ruling 7643 confirms only the penalty/surcharge (https://www.rd.go.th/54144.html).
- Rec: B (Strong).
- Impact: non-VAT company monitor SP0 §6.5 G1.

## R-11 · เกณฑ์สิทธิ / รายได้ตอนออกใบแจ้งหนี้ (SP0 §6.5 G1, §5.12)
**Strength:** Weak

Settled by source:
- S-11-1: companies and juristic partnerships use the accrual basis (ม.65 ว.2); method change needs DG approval (ว.3); no cash basis for SMEs.
- S-11-2: goods revenue arises when risks and rewards pass, normally delivery, independent of the invoice date (กค 0706/10573); issuing an invoice is not the revenue event.
- S-11-3: ท.ป.1/2528 has only ข้อ 1-3 (industry methods 3.1-3.13); Gemini's "ข้อ 4" goods/services/interest rules and its ท.ป.318/329 "ข้อ 4.1-4.2" claim are wrong.
- S-11-4: construction advances are CIT revenue on receipt; lump-sum rent / long-term-service advances are revenue in the start period or spread (services ≤ 10 yrs) (ป.73/2541 ข้อ 1(1)(ก), 2(1)(ก)). Gemini's blanket "liability until performance" is wrong for these.

**D-11-1** Default CIT/book treatment of customer advances and deposits outside ป.73/2541?
- A (Gemini; Codex "advance invoice → liability"): liability until performance, no revenue. B: no rule found by any model — treat as book liability plus a manual tax-adjustment flag.
- Evidence: ม.65 + กค 0706/10573 only for goods; no ruling cited by any model for ordinary deposits.
- Rec: A for the books with a year-end review flag (Weak).
- Impact: revenue recognition SP0 §5.12, ภ.ง.ด.50 reconciliation.

**D-11-2** Implement ป.73/2541 (construction advances; rent/long-term-service lump sums) as an automatic tax-adjustment in v1?
- A: automatic rule. B: manual adjustment in v1.
- Evidence: https://www.rd.go.th/3580.html (older ข้อ 4.4 numbering inside).
- Rec: B (Medium) — automate later with a source pass.
- Impact: tax-adjustment module SP0 §5.12.

**D-11-3** Default billing document for services until payment: non-tax-invoice (ใบแจ้งหนี้)?
- A (Gemini design): yes, default ใบแจ้งหนี้; warn that a tax invoice sets the tax point. B: tax invoice at completion.
- Evidence: ม.78/1(1) — an early tax invoice brings VAT forward (https://www.rd.go.th/5205.html).
- Rec: A (Medium) — product choice, consistent with R-09.
- Impact: sales document flow SP0 §6.5 G1 / §6.3.

## R-12 · ภาษีซื้อเกิน ภ.พ.30 (SP0 §6.5 G2)
**Strength:** Strong

Settled by source:
- S-12-1: excess is a credit; refund by signing the box on the ordinary return, unsigned = carry forward (ม.84; พ.ร.ฎ. 242 ม.3; ภ.พ.30 form instructions).
- S-12-2: next ordinary return: line 10 = prior line 12; line 11 = max(8−10, 0); line 12 = max(10−8, 0)+9; additional returns never use line 10, unsigned additional → ค.10.
- S-12-3: a credit not carried into the next month is recovered only by ค.10 within 3 years of that month's filing deadline (พ.ร.ฎ. 242 ม.3 ว.2; ม.84/1(1); ruling 5714). Gemini's ruling date/quote defective, rule supported.

**D-12-1** Allow a partial split of line 12 between refund and carry-forward?
- A (Gemini "no partial split", unsourced): all-or-nothing election per return. B: allow a split.
- Evidence: the form has a single signature box (https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf); no text on partial.
- Rec: A (Strong as design) — mark as a design choice until a source is found.
- Impact: ภ.พ.30 builder SP0 §6.5 G2.

## R-13 · เงินเดือน PIT / SSO (SP0 §6.2 I11)
**Strength:** Weak

Settled by source:
- S-13-1: ม.50(1) method per ป.96/2543: annualise, joiner × remaining periods, ล.ย.01 allowances from January (donations when paid), bonus by incremental annual tax, December/leaver true-up, remainder in last period.
- S-13-2: core ม.47 allowances 60,000 / 60,000 / 30,000 (+30,000 2nd child from 2561) / 30,000 per parent / 60,000 disabled / SSO as paid; 50% expenses cap 100,000.
- S-13-3: SSO 5% + 5% on wage 1,650 – 17,500 from 1 Jan 2569 (20,000 from 2572, 23,000 from 2575; Gazette 142/81 ก); disaster-area 3% each side for 9 provinces, months Dec 2568 – May 2569 (Gemini omitted); remit by the 15th.
- S-13-4: ภ.ง.ด.1 7th paper / 15th online; 50 ทวิ by 15 Feb or within one month of leaving, ticking ภ.ง.ด.1ก; solar deduction ≤ 200,000 confirmed (ประกาศ 470).

**D-13-1** Online due date for the 2026 ภ.ง.ด.1ก?
- A (Claude, Gemini): 8 Mar 2570 (MoF ฉบับ 9 rewrote ข้อ 1.4; window read on the ม.58 January date). B (Codex): end Feb 2570 until a new MoF notice (window ends 31 Jan 2570 if read on the extended Feb date).
- Evidence: ฉบับ 7/8/9 (https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf); consolidator: both readings possible, no model raised the January reading.
- Rec: B (Weak) — conservative; show 8 Mar as "if extended" and keep it a dated parameter.
- Impact: payroll deadline table SP0 §6.2 I11.

**D-13-2** Which 2026 allowances beyond ม.47 must payroll support in v1 (insurance, PVD/RMF/pension pool, Thai ESG/ESGX, NSF, social enterprise, solar)?
- A: ม.47 + SSO only; the rest manual input. B: build the full table now. Codex vs Gemini conflict on ESG/ESGX sharing; NSF/social-enterprise Gemini-only.
- Evidence: only Thai ESG 30%/≤ 300,000 (ภ.ง.ด.94-2569 p.11) and solar (ประกาศ 470) checked; other caps unverified.
- Rec: A (Medium) — dedicated source pass before coding caps.
- Impact: payroll allowance profile SP0 §6.2 I11.

**D-13-3** SSO rounding rule?
- A (Gemini, SSO Act ม.46 ว.3 unverified): whole baht, 50 satang up. B: exact satang.
- Evidence: SSO Act not opened.
- Rec: more (Weak) — one-page check of ม.46 before coding.
- Impact: SSO contribution calc, สปส.1-10 export (R-18).

**D-13-4** Disaster-area SSO rate: automatic or manual?
- A: automatic from employer province + dated table. B: manual employer flag per period.
- Evidence: test is registration in the 9 provinces, not residence (ประกาศกระทรวงแรงงาน 2569); current window ended May 2569.
- Rec: B (Medium) — dated reduced-rate period per employer.
- Impact: SSO table design.

## R-14 · CIT / ภ.ง.ด.51 / ขาดทุนสะสม (SP0 §6.2 I11)
**Strength:** Medium

Settled by source:
- S-14-1: CIT 20%; SME (paid-up ≤ 5M at period end, sales/services ≤ 30M, never exceeded since periods from 1 Jan 2555): 0% to 300,000, 15% to 3,000,000, 20% above (พ.ร.ฎ. 530, 603).
- S-14-2: ภ.ง.ด.51 base = ½ × estimated profit, rate table applied to that base (SME 2,000,000 → 1,000,000 → 105,000), WHT credited afterwards; due 2 months after month 6 (+8 days online, ฉบับ 7/8); none for a first/last period under 12 months.
- S-14-3: surcharge 20% when actual exceeds the estimate by > 25% without reasonable cause (exactly 25% none); safe harbours ป.50/2537 ข้อ 1(1)-(2).
- S-14-4: voluntary filing relief: 0.10% (≤ 2 days) / 0.50% (2-7 days), other cases 1.5%/month capped at 20% (ท.ป.81/2542 ข้อ 16; Gemini's "ข้อ 6 / 0.75%" wrong); request rules per ท.ป.369/2569.

**D-14-1** Surcharge formula: what is "ภาษีที่ชำระขาด"?
- A (all models' reading): ½ × actual annual tax − ภ.ง.ด.51 tax paid, before WHT; surcharge 20% of it. B (Gemini floats): "50% of 0.75 × actual" — in no source.
- Evidence: ม.67 ตรี; ภ.ง.ด.51 instructions 7.2.1 (https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf) — "ภาษีที่ชำระขาด" not defined numerically.
- Rec: A (Strong) — confirm.
- Impact: year-end check SP0 §6.2 I11.

**D-14-2** Loss carry-forward: five years or five periods?
- A (statute text; Claude, กค 0702/2531): "ไม่เกินห้าปีก่อนรอบระยะเวลาบัญชีปีปัจจุบัน" — five years. B (Codex, Gemini): five periods; a short period counts as one.
- Evidence: ม.65 ตรี(12) (https://www.rd.go.th/5939.html); short-period counting not settled by text.
- Rec: A (Medium) — years, expiry by date.
- Impact: tax-loss ledger SP0 §6.2 I11.

**D-14-3** Enforce oldest-loss-first (FIFO)?
- A (Claude, Gemini): yes, common practice. B: no ordering.
- Evidence: no source states an order (กค 0702/2531 repeats the 5-year rule only).
- Rec: A (Weak) — maximises use before expiry; label as practice.
- Impact: tax-loss ledger.

**D-14-4** Automate the ข้อ 16 surcharge reduction?
- A: compute the reduction ladder. B: show only the statutory 20% exposure plus a "file voluntarily" hint.
- Evidence: ท.ป.81/2542 ข้อ 16 and ท.ป.369/2569 rewrite the request rules from 3 Jul 2569 (https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf).
- Rec: B (Medium) — relief is discretionary.
- Impact: ภ.ง.ด.51 module.

## R-15 · งบการเงิน DBD แบบ 2 (SP0 §5.4)
**Strength:** Medium

Settled by source:
- S-15-1: governing notice = ประกาศ DBD กำหนดรายการย่อ พ.ศ. 2566 (RG 140 ตอนพิเศษ 288 ง, 17 Nov 2566; Gemini's 14 Nov wrong), periods from 1 Jan 2567; บริษัทจำกัด NPAE uses แบบ 2.
- S-15-2: required: financial position, P&L (one of nine presentations), changes in equity, notes, comparatives; cash flow, comprehensive income, consolidated are optional (explanatory note table) — Claude's open point closed.
- S-15-3: inapplicable lines are omitted (ข้อ 7; Gemini's ข้อ 5 wrong); TFRS-required extras aggregated (ข้อ 8).
- S-15-4: ภ.ง.ด.50 (2568 ed.) schedules are fixed and may not be edited; schedule 9 equity = paid-up capital / other / retained earnings (Gemini's mapping does not exist); each GL account needs a แบบ 2 line, ภ.ง.ด.50 line, current flag, tax attribute.

**D-15-1** Which P&L presentations in v1?
- A: by nature (1-15) and by function single-step (1-12) — already transcribed. B: all nine (multi-step, equity statement, notes need annex transcription).
- Evidence: DBD annex (https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf).
- Rec: A (Medium).
- Impact: financial-statement export SP0 §5.4.

**D-15-2** Produce the optional cash-flow statement?
- A: yes (RD ภ.ง.ด.50 attachment list names it). B: no, attach only if prepared.
- Evidence: Ins50 2568 attachment list (https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf); optional per DBD note.
- Rec: B (Weak) for v1.
- Impact: report scope SP0 §5.4.

**D-15-3** Treat the 2566 notice as current without a primary DBD index check?
- A: yes, with a version stamp on every export. B: Ham checks the DBD law index first (page is JavaScript-rendered, unreadable by tooling).
- Evidence: no newer notice found by web search 2026-10-14; "not contradicted, not proven".
- Rec: A (Medium) — plus a manual check task.
- Impact: seeded mapping tables SP0 §5.4.

## R-16 · ขายสินทรัพย์ใช้แล้ว / ค่าเสื่อมราคา (SP0 §6.5 G4)
**Strength:** Medium

Settled by source:
- S-16-1: sale of a business asset by a VAT registrant (fully depreciated, or a car with barred input VAT) is a taxable sale at 7% on the price, market value if unreasonably low (ม.79/3); full tax invoice at the tax point; no VAT if the asset was used solely in an exempt activity (กค 0702/พ./4939); assets held at deregistration = deemed sale.
- S-16-2: tax depreciation = lower of the พ.ร.ฎ. 145 cap and the book rate (ป.3/2527 ข้อ 2, Gemini right); method fixed unless approved; day-based proration (500,000 × 20% × 31/365 = 8,493.15); never below 1 baht; HP limited to instalments due.
- S-16-3: passenger car depreciable on cost ≤ 1,000,000 (ม.5); selling a car above 1M: deductible cost = 1,000,000 − depreciation taken (กค 0706/5270; Gemini's formula over-deducts); ป.3/2527's old 500,000 figure is superseded.
- S-16-4: the instrument is พ.ร.ฎ. ฉบับ 145, not "กฎกระทรวง 145" (correct SP0 §6.5 G4); Gemini's กค 0706/พ./9916 citation is wrong.

**D-16-1** Support the decree's accelerated methods (uneven-rate GAAP methods; double-declining for ม.4(5) non-car assets)?
- A: straight line only in v1. B: support ม.4 ว.2-3 methods. No model raised it.
- Evidence: พ.ร.ฎ. 145 ม.4 ว.2-3 (https://www.rd.go.th/2369.html).
- Rec: A (Medium).
- Impact: asset register SP0 §6.5 G4.

**D-16-2** Depreciation in the year of disposal?
- A (Gemini): prorate by days to the disposal date. B (Claude: no rule found; Codex silent): none in the year of sale.
- Evidence: ป.3/2527 ข้อ 3 prorates by days held, no explicit disposal text (https://www.rd.go.th/3618.html).
- Rec: A (Weak) — reading of ข้อ 3.
- Impact: disposal workflow gain/loss on tax basis.

**D-16-3** Day-count denominator?
- A (RD examples): always 365. B (Gemini): actual days (366 in leap years). Claude/Codex left it open.
- Evidence: ป.3/2527 ข้อ 3 (31/365) and ข้อ 4 (90/365 → 24,657.53).
- Rec: A (Medium) — matches the golden figures.
- Impact: depreciation calc golden tests.

**D-16-4** SME accelerated allowances (ม.4 จัตวา-ทศ: 40% initial; fixed assets ≤ 200M and employees ≤ 200) in scope?
- A: in scope v1. B: out, manual adjustment.
- Evidence: พ.ร.ฎ. 145 ม.4 จัตวา (https://www.rd.go.th/2369.html); test differs from the CIT 5M/30M SME test.
- Rec: B (Weak) — needs its own source pass.
- Impact: depreciation module, ภ.ง.ด.50 add-back.

## R-17 · วันที่ในใบกำกับภาษี / ออกย้อนหลัง (SP0 §6.3)
**Strength:** Weak

Settled by source:
- S-17-1: invoice due immediately at the tax point and shows its issue date (ม.86, 86/4(7)); output VAT belongs to the tax-point month regardless of when produced.
- S-17-2: late issue: ม.89(5) 2x penalty, ม.90/2(3), ม.89/1 surcharge 1.5%/month capped (https://www.rd.go.th/5209.html).
- S-17-3: paper cancel-reissue keeps the original date; certificate-signed e-tax replacement uses the new date (R-08). Gemini's "sole exception" is incomplete.
- S-17-4: buyer claims up to 6 months from the month after the invoice month with the ฉบับ 4 endorsement; Gemini's invoice month + 5 is wrong.

**D-17-1** Date printed on a late first invoice?
- A (Claude; ruling 941 ¶1): the tax-point date. B (Codex; ruling 941 ¶2): the actual issue date, flagged "ออกล่าช้า", VAT posted to the tax-point month. C (Gemini): block — both back-dating and late-dating prohibited.
- Evidence: กค 0811(กม.06)/พ.941 contains both readings (https://www.rd.go.th/23990.html); its directive is the tax-point date, its March-2541 scenario is the penalised consequence; ruling 7621 (https://www.rd.go.th/27935.html).
- Rec: B (Weak) — writing an earlier date does not cure lateness; A is the literal ruling-941 directive, so get a tax adviser's view if exposure matters.
- Impact: invoice date model SP0 §6.3, additional ภ.พ.30 prompt, penalty exposure.

**D-17-2** Show a penalty-relief estimate?
- A (Claude, Gemini): yes, ป.81/2542 waiver logic. B (Codex): none until the 2024-2026 orders are read.
- Evidence: ม.89 page lists ป.163/2567, ท.ป.369/2569, ท.ป.370/2569 — none of the three models researched them; ป.163/2567 text unreadable.
- Rec: B (Strong).
- Impact: late-invoice UI.

## R-18 · รูปแบบไฟล์ RD / สปส. (SP0 §6.7)
**Strength:** Medium

Settled by source:
- S-18-1: ภ.ง.ด.3/3ก and 53 have an RD-published layout: Format กลาง V2.0 (16/06/2568) — UTF-8, pipe, H record + D records, (15,2) amounts, BE ddmmyyyy dates, 6-digit branch, ≤ 3 income items per sequence (https://www.rd.go.th/63724.html). Gemini's vendor layouts are contradicted.
- S-18-2: V2.0 is the SWC / media-filing interface (Codex right); RD Prep imports delimited files by column mapping; the new e-Filing accepts only .rdx (.xml spec not announced, .txt not uploadable).
- S-18-3: no RD-published ภ.พ.30 import layout; RD Prep imports only ยื่นรวม filers via mapping; Gemini's 7-column file does not match.
- S-18-4: SSO 135-char layout exists in an SSO-hosted 2010 file (header totals at 98-111 / 112-123 / 124-135; prefix 003/004/005); Gemini's header totals and prefix codes wrong; current acceptance unconfirmed.

**D-18-1** WHT export target?
- A (Claude, Codex confirm the spec): RD Format กลาง V2.0 files, loaded through RD Prep mapping into .rdx. B (Gemini): vendor-style RD Prep column layouts.
- Evidence: https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf and FormatPND53V2_0.pdf.
- Rec: A (Strong) — the only primary spec; golden fixtures checked field-by-field and imported into RD Prep before release.
- Impact: ภ.ง.ด.3/53 export SP0 §6.7.

**D-18-2** ภ.พ.30 output?
- A: in-app return + printable worksheet only. B: plus an optional ยื่นรวม CSV once the RD Prep target-field list is captured from the program.
- Evidence: RD Prep manual v1.0 ch. 9 (https://efiling.rd.go.th/content/download/RDPrep.pdf) — full target list not retrievable; new ภ.พ.30 form from 1 Mar 2569 not obtained.
- Rec: A for v1, B later (Medium).
- Impact: ภ.พ.30 export SP0 §6.7.

**D-18-3** SSO สปส.1-10 export?
- A: ship the 135-char exporter (SSO-file offsets) behind a "verify with SSO template" gate. B: export the e-Service's own downloaded template (.xlsx).
- Evidence: SSO ZIP "Format 1-10" (2010) vs E-Services manual 21 Aug 2026 listing .txt/.dat/.csv/.xls/.xlsx and its own upload template (https://www.sso.go.th/eservices/web/UserManual.pdf).
- Rec: B (Weak) — the live format; either needs a live upload test.
- Impact: SSO export SP0 §6.7, payroll (R-13).

**D-18-4** Chase the claimed 2568 SSO form notice and the 2569 ภ.พ.30 form notice before §6.7 is frozen?
- A: yes. B: freeze with "pending live test" marks.
- Evidence: Gemini's SSO notice (ฉบับ 2 พ.ศ. 2568) unverified; ภ.พ.30 notice not retrieved.
- Rec: A (Medium).
- Impact: SP0 §6.7 freeze date.

## R-19 · จ่ายเงินไปต่างประเทศ ม.70 / ภ.ง.ด.54 (SP0 §6.2 I7)
**Strength:** Medium

Settled by source:
- S-19-1: ม.70 covers 40(2)-(6) paid to a foreign company not carrying on business in Thailand, by any payer: 15%, dividends 10%, ม.70 ทวิ 10%, treaty rate where applicable; listed government/institution interest exempt (ม.70 ว.2); due 7th, 15th online (ฉบับ 7 ข้อ 1.2(3)). 40(7)/(8) outside ม.70.
- S-19-2: payer-borne tax iterates (G = N/(1−r)); the ภ.ง.ด.54 form records only "หักนำส่ง / ออกภาษีให้" (Gemini's Box 2/3 wrong).
- S-19-3: ภ.พ.36 base = full consideration before WHT plus borne income tax (ป.104 ข้อ 4; Claude wrong); treaty or 0% WHT never switches off ภ.พ.36; 100,000 net at 15% → 117,647.06 / 8,235.29.
- S-19-4: no 50 ทวิ for ม.70 withholding (ม.50 ทวิ omits ม.70); e-remittance via MR 364 applies, MR 402's 1% does not.

**D-19-1** Treaty-rate source for the system?
- A (Codex): maintained per-country table, evidence required (residence certificate, beneficial ownership) before applying < 15%. B (Claude, form note): tenant enters the treaty rate per payment with evidence attached. Gemini's "typical rates" unsourced.
- Evidence: ภ.ง.ด.54 instructions ข้อ 3 (https://www.rd.go.th/fileadmin/tax_pdf/cit/2565/100266CIT54.pdf); treaties and พ.ร.ฎ. 18 not opened.
- Rec: B (Medium) — never auto-apply 0%; fallback 15% / 10%.
- Impact: ภ.ง.ด.54 calc SP0 §6.2 I7.

**D-19-2** Support a "once" absorption for ภ.ง.ด.54?
- A (Gemini; VAT base 115,000 — own construction): yes. B: WITHHOLD and BEAR_ALL only.
- Evidence: single "ออกภาษีให้" box; ป.104 ข้อ 4 iterative only.
- Rec: B (Medium) — ties to D-06-1.
- Impact: WHT mode enum.

**D-19-3** Nil return when a treaty fully exempts the payment?
- A (Gemini, unsourced): no ภ.ง.ด.54 filed. B: file/prompt anyway.
- Evidence: instructions silent on nil returns.
- Rec: B (Weak) — prompt the user until RD guidance.
- Impact: ภ.ง.ด.54 workflow.

**D-19-4** Classification of software / SaaS / cloud fees (40(3) royalty vs 40(8) outside ม.70)?
- A (Gemini): off-the-shelf SaaS = 40(8). B: 40(3). C (Codex, Claude open): per-supplier manual classification with a ruling reference.
- Evidence: no ruling or judgment opened by any model (Codex mentions กค 0706/392, facts-bound).
- Rec: C (Weak).
- Impact: supplier setup, ภ.ง.ด.54 trigger.

## R-20 · อัตรา VAT / พ.ร.ฎ. (SP0 §6.6)
**Strength:** Strong

Settled by source:
- S-20-1: 7% (6.3% under ม.80 as reduced + 1/9 local) for liability arising 1 Oct 2560 – 30 Sep 2570, พ.ร.ฎ. 807 (Gazette 143/50 ก, 23 Aug 2569, effective 1 Oct 2569).
- S-20-2: ม.80 states "ร้อยละ 10.0" (Gemini's "9.0" quote fabricated); rate keyed to the tax point, not print date.
- S-20-3: decree history 646, 669, 684, 715, 724 (to 30 Sep 2566), 780, 790, 799, 807; no 2022 decree (Claude wrong); Gemini's dates wrong, Codex's correct. Spec §6.6 must cite 807 from the Gazette.

**D-20-1** Rate for a tax point after 30 Sep 2570 if no new decree?
- A (Claude; Gemini "9% + 1%"): fall back to 10%. B (Codex): no default row — block posting until an operator enters the new decree.
- Evidence: current 646 holds only the 6.3% clause; ม.80 10.0 + 1/9 local does not give "10% combined" (https://www.rd.go.th/5206.html, dc646.pdf).
- Rec: B (Strong) — expiry alert ahead of 2027-09-30.
- Impact: tax table SP0 §6.6, hard date 2027-10-01.

**D-20-2** Do CN/DN inherit the original invoice's rate?
- A (Gemini, unsourced): yes. B: rate by the CN/DN's own date.
- Evidence: none opened; belongs with R-08.
- Rec: A (Weak) — consistent with a CN reversing the original supply; needs its own source.
- Impact: CN/DN engine SP0 §6.2 I9 / §6.6.


## P · Interim rulings made during SP1c group 03 purchases (2026-10-16)

The orchestrator made these during implementation; they are built and tagged `[SP-R]`. Ham answers them with this list.
Default = what is built now.

- **P-01 · Input VAT claim window.** Built: the claim period is not before the month we record the bill, and not later
  than the vendor tax-invoice month + 6 (ม.82/3). Source to confirm: ม.82/3 paragraph on late claims.
- **P-02 · Expired window.** Built: the bill is still recorded at the gross (AP = what the vendor billed); its VAT is
  cost (5170), never 1170.
- **P-03 · Vendor credit note.** Built: reduces input VAT in the month it is received, no deferral. Debit notes keep the window.
- **P-04 · Unclaimable VAT on an asset.** Built: capitalised into the asset cost (TAS 16), not expensed.
- **P-05 · Expense claim VAT.** Built: claimable only on a line carrying a full tax invoice in the company's name
  (vendor name, TIN, number, date + confirmation, ม.86/4); otherwise cost.
- **P-06 · Self-approval off.** Built: blocks the creator, the submitter and the last person who changed the money
  (stricter than SP0 §7.6 wording).
- **P-07 · Approval amount.** Built: what the company pays out = settled total + WHT the company bears (gross-up).

## P (cont.) · Interim rulings made during SP1c group 04 finance (2026-10-16)

- **P-08 · Settling a bill with WHT-typed lines.** Built: prepayment, netting and write-off of a PB with WHT-typed lines are
  refused; the bill must be paid by a PV (WHT is withheld at payment). Cost: the last satang of a WHT bill cannot be written off.
- **P-09 · Bank-fee tolerance.** Built: 100.00 per document (same as a small write-off; rounding 1.00). Each role has its own
  cumulative cap per document — one combined cap per document is the alternative.
- **P-10 · Deposit output VAT.** Built: no output VAT posted on a customer deposit (screen note). Tax point for deposits is open.
- **P-11 · WHT on a vendor prepayment.** Built: none posted on the prepayment PV.
