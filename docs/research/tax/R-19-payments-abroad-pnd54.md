# R-19: Payments abroad (ม.70) — ภ.ง.ด.54 rates, treaty relief, gross-up; interaction with ภ.พ.36

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 50, 51, 52 | SP0 §6.2 I7 | 2026-10-14 |

## Question
When a Thai company pays a foreign company abroad: when ม.70 withholding applies, the ภ.ง.ด.54 rates, how treaty relief is
applied, how a payer-borne (grossed-up) tax is computed, and how ภ.ง.ด.54 interacts with reverse-charge VAT on ภ.พ.36
(ม.83/6). Answers: `raw/B3/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | ม.70: foreign company not doing business in TH receiving 40(2)-(6) paid from/in TH; **15%**, dividends **10%**, ม.70 ทวิ 10%; 40(7)/(8) outside ม.70; foreign individuals → ม.50 / ภ.ง.ด.1-3, not 54. Exempt interest per the form. Treaty: compute at treaty rate (form note), payer keeps evidence; foreign payee gets a tax certificate via ร.อ.01. Gross-up: add borne tax (form note), N·15/85. Due 7th / 15th online (ฉบับ 7 ข้อ 1.2(3)). ภ.พ.36 independent; 7% (พ.ร.ฎ. 807 to 30 Sep 2570, **title only**); **"whether borne income tax enlarges the ภ.พ.36 base was not resolved in primary text"**. | ม.70, 70 ทวิ, 83/6; rate schedule (2)(ข)-(ง); ภ.ง.ด.54 form + instructions (2556); พ.ร.ฎ. 299; MoF ฉบับ 7 | High (scope, rates); Medium-Low (treaty) |
| Codex | Same scope and rates; government-interest exemption in ม.70 + bond exemption via พ.ร.ฎ. 705; no general 1,000-baht de minimis. Treaty via **พ.ร.ฎ. 18 ม.3** + actual treaty/MLI; no universal treaty rate; residence certificate + beneficial ownership; never auto-apply 0%. Gross-up: gross / guaranteed-net G = N/(1−r) / fixed once. **VAT base = full fee before WHT including borne income tax (ป.104/2544 ข้อ 4)**: worked table 100,000 → 7,000; net-100,000 → 117,647.06 → 8,235.29; treaty 0% WHT still 7,000 VAT. Credit per ป.104 ข้อ 5. 7% VAT via **พ.ร.ฎ. 807 (given 20 Aug 2569, gazette 23 Aug 2569, 1 Oct 2569 – 30 Sep 2570)**. e-WHT channel (MR 364) available for 54, but MR 402's 1% does not apply. Due 7th / 15th. | ม.66, 70, 70 ทวิ, 76 ทวิ, 77/1-2, 79, 82/5, 83/6; ภ.ง.ด.54 instructions; พ.ร.ฎ. 18, 705, 807; ป.104/2544; MR 364; ruling 0706/392; MoF ฉบับ 8 | High (framework); Medium (implementation) |
| Gemini (Ham, Gemini app) | Same scope and rates; "any payer"; 40(4)(ค)-(ฌ) gains 15%; typical treaty outcomes (Art. 7 0% no PE, royalties 5-15%, interest 10%) without naming a treaty. Self-assessed treaty relief; **no ภ.ง.ด.54 filed when 100% exempt**; SaaS = 40(8) outside ม.70 ("RD practice and Supreme Court"). Gross-up via ป.7/2528: ตลอดไป A/(1−r) **"Box 2 on ภ.ง.ด.54"**, ครั้งเดียว A(1+r) **"Box 3"**. VAT base includes WHT and borne WHT (ป.104 ข้อ 4, quoted): same 117,647.06 / 8,235.29 numbers, plus a "once" case (base 115,000, VAT 8,050). DTAs never exempt VAT; dividends/interest no ภ.พ.36. **No 50 ทวิ for ภ.ง.ด.54**. Due 7th / 15th (cites ฉบับ 9). | ม.39, 40, 50 ทวิ, 70, 83/6; rate schedule (2)(ข)-(ค); พ.ร.ฎ. 18, 299; ป.7/2528; ป.104/2544 ข้อ 4; ภ.ง.ด.54 instructions | High |

## Agreement
**Partial.** All three agree: ม.70 covers a foreign company not carrying on business in Thailand receiving 40(2)-(6) income paid
from or in Thailand; rates 15%, 10% for 40(4)(ข) dividends; ม.70 ทวิ profit remittance 10% on the same form; 40(7)/(8)
receipts are outside ม.70; foreign individuals are not ภ.ง.ด.54 payees; a treaty may reduce or remove the tax and the payer
keeps residence evidence; a payer-borne tax is added to the income base; ภ.ง.ด.54 is due 7 days after the payment month,
15 days online; ภ.ง.ด.54 and ภ.พ.36 are separate taxes and one payment can need both, and a treaty never removes ภ.พ.36.
They differ on:

1. **ภ.พ.36 base when the payer bears the income tax (conditions).** Codex/Gemini: base includes the borne WHT (ป.104 ข้อ 4).
   Claude: "not resolved in primary text". Spot check: ป.104/2544 ข้อ 4 — VAT on "เงินได้พึงประเมินที่จ่ายทั้งจำนวนก่อนหักภาษีเงินได้",
   borne tax added "จนกว่าจะไม่มีเงินค่าภาษีที่ต้องออกแทนให้อีก". **Codex/Gemini right; Claude wrong** (and inconsistent with
   R-07, which already relied on this clause). Gemini's quoted wording ("...ซึ่งผู้ประกอบการได้รับนอกเหนือจากราคาค่าบริการ...") is
   not verbatim and it labels the paragraph "วรรคสอง"; the borne-tax rule is the fourth paragraph. Substance correct.
2. **Payer modes on ภ.ง.ด.54 (calculation + form).** Gemini: "Box 2 ออกให้ตลอดไป / Box 3 ออกให้ครั้งเดียว" on ภ.ง.ด.54, and a
   "once" case with VAT base 115,000. Spot check: both RD ภ.ง.ด.54 versions (printed 2556 and the 2565 file) have only
   "ผู้จ่ายเงินได้ □ หักนำส่ง □ ออกภาษีให้". **Gemini wrong on the form.** ป.104 ข้อ 4 describes only the iterate-to-convergence
   case; a VAT base for a "once" absorption is Gemini's own construction — **unsourced**.
3. **Where the interest exemption sits (legal basis).** Codex: "Section 70 includes a specified exemption"; Gemini: "ม.70 วรรคสอง";
   Claude: "per the form". Spot check: ม.70 วรรคสอง (ประกาศของคณะปฏิวัติ ฉบับที่ 206, from 16 Sep 2515) — "ความในวรรคหนึ่งมิให้ใช้บังคับ"
   for interest "จากรัฐบาลหรือสถาบันการเงินที่มีกฎหมายโดยเฉพาะของประเทศไทยจัดตั้งขึ้น" for agriculture, commerce or industry.
   The ภ.ง.ด.54 instructions repeat it as item (1) and add bond / debenture items (2)-(4), whose decree basis (พ.ร.ฎ. 10 / 705)
   was not opened. **Codex/Gemini right on the statutory source; Claude's "per the form" is incomplete, not wrong.**
4. **Treaty relief mechanics (conditions).** Codex: identify the treaty, protocol and MLI; no universal rate; no auto 0%.
   Gemini: lists "typical" treaty rates without a treaty, and says no ภ.ง.ด.54 is filed when fully exempt. Claude: form note
   only. Spot check: ภ.ง.ด.54 instructions — for a treaty-country payee "ให้คำนวณภาษีตามที่ระบุในอนุสัญญาฯ"; nothing on nil
   returns. Gemini's typical rates and nil-filing practice are **unsourced**; Codex's position is consistent with the form.
5. **50 ทวิ for ภ.ง.ด.54 (conditions).** Gemini: none is issued. Claude: payee may obtain an RD certificate via ร.อ.01 (search
   result only). Codex: silent. Spot check: ม.50 ทวิ lists only ม.3 เตรส, ม.50(1) and ม.50(2)-(4). **Gemini right**; the ร.อ.01
   route is unverified.
6. **VAT rate citation (legal basis).** Claude: พ.ร.ฎ. 807 from the title only. Codex: full metadata. Gemini: "7%" without a
   decree. Spot check: พ.ร.ฎ. ฉบับที่ 807, given 20 Aug 2569, ราชกิจจานุเบกษา 143/50 ก, 23 Aug 2569, in force 1 Oct 2569;
   rate "ร้อยละหกจุดสาม" for liability arising 1 Oct 2560 – 30 Sep 2570. **Codex right in full; Claude right; Gemini incomplete.**
7. **e-remittance (conditions).** Codex: ภ.ง.ด.54 can go through the e-WHT bank channel but MR 402's 1% does not apply.
   Spot check: กฎกระทรวง 364 ข้อ 3 names "ภาษีเงินได้ตามมาตรา ๗๐ และมาตรา ๗๐ ทวิ และภาษีมูลค่าเพิ่มตามมาตรา ๘๓/๕ และมาตรา ๘๓/๖";
   MR 402 rewrites only (17/5) of กฎกระทรวง 144 (ม.3 เตรส). **Codex right**; others silent.
8. **Classification of SaaS / software (conditions).** Gemini: off-the-shelf SaaS is 40(8), outside ม.70 ("Supreme Court");
   Codex: ruling 0706/392 shows 40(8) can fall outside ม.70, facts-bound; Claude: open. No ruling or judgment was opened —
   **unverified for all three**.

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text; RD form PDFs and Gazette PDFs rendered to images and read
visually. Law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.70** (as amended by พ.ร.ก. ฉบับที่ 16 พ.ศ. 2534, from 1 Jan 2535), https://www.rd.go.th/5939.html —
  "มิได้ประกอบกิจการในประเทศไทยแต่ได้รับเงินได้พึงประเมินตามมาตรา 40 (2)(3) (4) (5) หรือ (6)"; remit within seven days after
  the payment month; วรรคสอง exempts government / specified-institution interest. Confirms the shared scope.
- **บัญชีอัตราภาษีเงินได้ (2)(ข)-(ง)** (RD page updated 7 Feb 2024), https://www.rd.go.th/5938.html — "(ข) ภาษีตามมาตรา 70 นอกจากที่ระบุใน (ค) ร้อยละ 15";
  (ค) 40(4)(ข) 10%; (ง) ม.70 ทวิ 10%. Confirms the rates.
- **แบบ ภ.ง.ด.54 และคำชี้แจง** (RD, printed 2556), https://www.rd.go.th/fileadmin/tax_pdf/cit/CIT54_260257.pdf, and the 2565 file
  https://www.rd.go.th/fileadmin/tax_pdf/cit/2565/100266CIT54.pdf — payer row "หักนำส่ง / ออกภาษีให้"; ข้อ 3: treaty rate; borne tax
  "ต้องนำภาษีเงินได้ที่ออกให้รวมเป็นเงินได้"; exempt-interest list; 1% international ship charter only for 29 Mar – 31 Dec 2556
  (พ.ร.ฎ. 560).
- **คำสั่งกรมสรรพากร ที่ ป.104/2544** ข้อ 4-5, https://www.rd.go.th/3549.html — as in Agreement 1; ข้อ 5 input credit in the
  month of the ภ.พ.36 filing with an RD receipt.
- **ประมวลรัษฎากร ม.50 ทวิ**, https://www.rd.go.th/5937.html — "(1) ในกรณีตามมาตรา 3 เตรส ... (3) ในกรณีตามมาตรา 50 (2) (3) หรือ (4)"; ม.70 absent.
- **พระราชกฤษฎีกา ... ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ ๘๐๗) พ.ศ. ๒๕๖๙**, ราชกิจจานุเบกษา 143/50 ก, 23 Aug 2569,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf — as in Agreement 6.
- **กฎกระทรวง ฉบับที่ 364 (พ.ศ. 2563)**, ราชกิจจานุเบกษา 137/44 ก, 19 Jun 2563,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr364.pdf — ข้อ 3 as in Agreement 7.
- **ประกาศกระทรวงการคลัง ... ผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ 7)** ข้อ 1.2(3) and 1.6(2), consolidated with ฉบับ 8,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf — ภ.ง.ด.54 and ภ.พ.36 "ภายใน ๑๕ วัน นับแต่วันสิ้นเดือน",
  for returns due 1 Feb 2567 – 31 Jan 2570. Gemini attributes this to ฉบับ 9, which only rewrote ข้อ 1.4 (ภ.ง.ด.1ก).
- Not opened: พ.ร.ฎ. ฉบับที่ 18 พ.ศ. 2505 ม.3 (treaty exemption), the treaties themselves, ruling 0706/392, พ.ร.ฎ. 705.

## Outcome
**Partial → Ham.** Settled by the sources:

- ม.70 applies to payments of 40(2)-(6) income to a foreign company not carrying on business in Thailand, by any payer
  (VAT-registered or not); rate 15%, 10% for dividends, at the treaty rate where a treaty applies; listed government/
  specified-institution interest is not withheld; ภ.ง.ด.54 due 7th, 15th online (returns due up to 31 Jan 2570).
- Payer-borne tax: added to the base until no further tax (G = N/(1−r)); the ภ.ง.ด.54 form only records "ออกภาษีให้".
- ภ.พ.36 is computed separately on the full consideration before WHT, plus any borne income tax (ป.104 ข้อ 4), at 7% (6.3% +
  municipal) to 30 Sep 2570; a treaty or 0% WHT never switches off ภ.พ.36; dividends and interest do not trigger ภ.พ.36.
- No 50 ทวิ is issued for ม.70 withholding.
- Example: guaranteed net 100,000 at 15% → base 117,647.06, WHT 17,647.06, ภ.พ.36 8,235.29.

Ham must rule on:
(a) treaty-rate source for the system (per-country table maintained by whom, required evidence before applying < 15%);
(b) whether to support a "once" absorption for ภ.ง.ด.54 at all (form has a single "ออกภาษีให้" box; ป.104 ข้อ 4 is iterative);
(c) nil-return practice when a treaty fully exempts the payment (Gemini says no filing; unsourced);
(d) classification policy for software/SaaS/cloud fees (40(3) royalty vs 40(8)) pending an opened RD ruling.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-19-1 (item 49): B, the user enters the treaty rate per payment with treaty and residence evidence; never automatic; fallback 15%, dividends 10%. Reason: ม.70; ภ.ง.ด.54 instructions.
- D-19-2: B, foreign payer-borne tax is "in full" only, no "once" for ภ.ง.ด.54; net 100,000 at 15% → base 117,647.06, tax 17,647.06, ภ.พ.36 VAT 8,235.29. Reason: ป.104/2544 ข้อ 4. Item 50 stays pending evidence for the accountant.
- D-19-3 (interim): no automatic zero-amount ภ.ง.ด.54; prompt the user case by case. Reason: the instructions are silent on nil returns. The filing duty (item 51) stays pending (accountant).

Still open after round 1: items 50 and 51 (duty) and D-19-4 / item 52 (accountant).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- S-19-3 (ผ.56): the ภ.พ.36 base when the payer bears the tax is "in full" (full consideration + borne tax; net 100,000 at 15% → 117,647.06, VAT 8,235.29), as the round-1 D-19-2 ruling. Reason: ป.104/2544 ข้อ 4.

Still open in this note: items 50 and 51 (duty) and D-19-4 / item 52 (accountant).

## Implementation consequences
- Supplier fields: foreign juristic, carries on business in TH (Y/N), treaty country, residence-certificate ref/date.
- Rate lookup (income type, treaty country, article, payment date) with fallback 15% / 10%; 40(7)/(8) → no ภ.ง.ด.54.
- Payment-level calc: WHT mode WITHHOLD / BEAR_ALL; ภ.พ.36 base = gross before WHT + borne WHT; tests: 100,000 gross →
  WHT 15,000, wire 85,000, VAT 7,000; net-100,000 → 17,647.06 / 8,235.29; treaty 0% → VAT 7,000.
- No 50 ทวิ for ภ.ง.ด.54 rows; separate ภ.ง.ด.54 and ภ.พ.36 due dates (7th / 15th online, dated parameter).
- Spec §6.2 I7 and R-07 implementation: feed borne WHT into the ภ.พ.36 base.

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
| 49 | D-19-1 · R-19 | Ham ruling |
| 50 | D-19-2 · R-19 | pending evidence |
| 51 | D-19-3 · R-19 | pending evidence |
| 52 | D-19-4 · R-19 | pending evidence |
| ผ.54 | S-19-1 · R-19 | settled — mock differs |
| ผ.55 | S-19-2 · R-19 | settled |
| ผ.56 | S-19-3 · R-19 | Ham ruling |
| ผ.57 | S-19-4 · R-19 | settled — mock differs |

#### 49 — อัตราตามอนุสัญญาภาษีซ้อน
- Finding: ห้ามใช้ 0% หรืออัตราอนุสัญญาอัตโนมัติ; ผู้ใช้ระบุอนุสัญญาพร้อมหนังสือรับรองถิ่นที่อยู่; ค่าสำรอง 15% / เงินปันผล 10%.
- Primary sources: https://www.rd.go.th/5939.html (ม.70); https://www.rd.go.th/2625.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Mock: frontend/src/mocks/engine/settlement.ts — today ต่างประเทศ grossup_always → research: อัตราจากผู้ใช้ ไม่อัตโนมัติ
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-19-1 B: the user enters the treaty rate per payment with evidence; never automatic; fallback 15%, dividends 10%. Earlier: D-19-1 answered: matches Rec B

#### 50 — ภ.ง.ด.54 รองรับออกภาษีให้ครั้งเดียว
- Finding: แบบมีเพียง หักนำส่ง / ออกภาษีให้; ฐาน VAT เมื่อใช้ครั้งเดียวไม่มีแหล่ง. เปิด BEAR_ONCE สำหรับ ภ.ง.ด.54 เป็นทางเลือกผลิตภัณฑ์.
- Primary sources: https://www.rd.go.th/5939.html; https://www.rd.go.th/3616.html
- Status: pending evidence
- Mock: frontend/src/mocks/engine/settlement.ts:97 — today ต่างประเทศ gross-up เสมอ → research: ยังไม่ยืนยัน once
- Ham: D-19-2 ruled 2026-12-08 (B, "in full" only); this item stays pending evidence for the accountant. Earlier: D-19-2 answered: partial (consistent with Rec B only as default; "once" for ภ.ง.ด.54 unproven)

#### 51 — ยกเว้นตามอนุสัญญา ต้องยื่น ภ.ง.ด.54 ศูนย์หรือไม่
- Finding: ยังไม่ชัด; ตัดสินเป็นรายกรณี ไม่ยื่นศูนย์อัตโนมัติ; ข้อความ FR เปิดให้นโยบายแนบ COR.
- Primary sources: https://www.rd.go.th/5939.html
- Status: pending evidence
- Mock: —
- Ham: D-19-3 interim ruling 2026-12-08: no automatic zero-amount ภ.ง.ด.54, prompt case by case; the filing duty stays pending (accountant). Earlier: D-19-3 answered: partial (Rec B consistent only as optional prompt)

#### 52 — SaaS/คลาวด์ต่างประเทศ ประเภทเงินได้ใด
- Finding: จำแนกตามสัญญา; กค 0702/1626: A = cloud/SaaS, B และ C = เขียนโปรแกรมเฉพาะ. ค่าตั้งต้น FOR-SVC 40(8) 15% ภ.ง.ด.54 ไม่ปลอดภัย; ผู้ใช้เลือกต่อสัญญาพร้อมข้อบทอนุสัญญาและหนังสือรับรองถิ่นที่อยู่.
- Primary sources: https://www.rd.go.th/67737.html (0702/1626); https://www.rd.go.th/28754.html (0706/392); https://www.rd.go.th/43057.html (0702/3370)
- Status: pending evidence
- Mock: frontend/src/kit/doc-editor/DocEditor.tsx:191 — today ค่าตั้งต้น FOR-SVC → research: ผู้ใช้เลือกต่อสัญญา
- Ham: D-19-4 answered: matches Rec C

#### ผ.54 — ม.70 ขอบเขตและอัตรา
- Finding: ม.70 ครอบคลุม ม.40(2)–(6) จ่ายบริษัทต่างประเทศที่ไม่ประกอบกิจการในไทย 15%; ปันผล 10% (ม.70 ทวิ); หรืออัตราอนุสัญญา; ยื่น 7 (กระดาษ) / 15 (ออนไลน์).
- Primary sources: https://www.rd.go.th/5939.html
- Status: settled — mock differs
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today FOR-SVC 40(8) 15% → research: ไม่ตรงประเภทเงินได้
- Ham: none

#### ผ.55 — ออกภาษีให้ต่างประเทศและแบบ ภ.ง.ด.54
- Finding: ตลอดไป: เงินได้ = สุทธิ / (1 − อัตรา); แบบมีเพียง หักนำส่ง / ออกภาษีให้. 100,000 ที่ 15% → หัก 15,000, โอน 85,000.
- Primary sources: https://www.rd.go.th/5939.html; https://www.rd.go.th/3616.html
- Status: settled
- Mock: frontend/src/mocks/engine/settlement.ts — today grossup_always → research: ยืนยัน
- Ham: none

#### ผ.56 — ฐาน ภ.พ.36
- Finding: ฐาน = ค่าตอบแทนเต็มก่อนหัก + ภาษีที่ออกให้ (ป.104/2544 ข้อ 4); สุทธิ 100,000 ที่ 15% → ฐาน 117,647.06 ภาษี 8,235.29; อนุสัญญา/0% ไม่ยกเว้น ภ.พ.36. (VAT 7,000 ที่ฐาน 100,000)
- Primary sources: https://www.rd.go.th/3549.html; https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp36_010968.pdf
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Mock: frontend/src/mocks/engine/filings/pp36.ts — today base = line net under a gross-up (lines 18, 22) → research: base = full consideration + borne tax
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — the ภ.พ.36 base when the payer bears the tax is "in full", as the round-1 D-19-2 ruling. Earlier: interim item answered (ภ.พ.36 gross-up base)

#### ผ.57 — ไม่ออก 50 ทวิ ตาม ม.70
- Finding: ม.50 ทวิ ไม่รวม ม.70 จึงไม่ออก 50 ทวิ; e-remittance กฎกระทรวง 364 ใช้ได้; 1% ตาม 402 ใช้ไม่ได้.
- Primary sources: https://www.rd.go.th/5937.html; https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr364.pdf; https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf
- Status: settled — mock differs
- Mock: frontend/src/mocks/engine/wht-certificates.ts — today a 50 ทวิ for every WHT line incl. ภ.ง.ด.54 (`syncWts`, no form filter) → research: none for ม.70
- Ham: none

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/settlement.ts` — today foreign payee is grossed up always (grossup_always), no treaty input → research: treaty rate chosen by the user with residence evidence, never automatic 0% (items 49, 50); BEAR_ONCE for ภ.ง.ด.54 unproven.
- `frontend/src/kit/doc-editor/DocEditor.tsx:191` and `frontend/src/mocks/fixtures/wht-types.ts` — today default FOR-SVC 40(8) 15% ภ.ง.ด.54 → research: classify per contract (cloud/SaaS vs custom programming), user picks (item 52, ผ.54).
- `frontend/src/mocks/engine/filings/pp36.ts` — today ภ.พ.36 base = line net under a gross-up (lines 18, 22) → research: full consideration plus borne tax; net 100,000 at 15% → 117,647.06 / 8,235.29 (ผ.56).
- `frontend/src/mocks/engine/wht-certificates.ts` — today `syncWts` issues a 50 ทวิ for every WHT line incl. ภ.ง.ด.54 → research: none for ม.70 rows (ผ.57).
