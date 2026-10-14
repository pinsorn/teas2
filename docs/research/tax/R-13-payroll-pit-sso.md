# R-13: Payroll — PIT withholding under ม.50(1), 2026 allowances, SSO rate and wage ceiling 2026, ภ.ง.ด.1/1ก deadlines, employee 50 ทวิ

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I11 | 2026-10-14 |

## Question
How the employer computes monthly PIT withholding under ม.50(1); the personal allowances for tax year 2569 (2026); the SSO
contribution rate and wage floor/ceiling for 2026 (a ceiling increase was scheduled); ภ.ง.ด.1 / ภ.ง.ด.1ก deadlines; and the
50 ทวิ certificate for employees. Answers: `raw/B3/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | ป.96/2543 ("28 มี.ค. 2543"): annualise × periods (joiner: remaining periods), 50% expenses cap 100,000, ล.ย.01 allowances from the start of year except donations, PIT scale with 150,000 exempt, divide, remainder in last period; no bonus method given. Allowances: ม.47 statute amounts (60k self, 60k spouse, 30k child + 30k 2nd child from 2561, 30k parents, 60k disabled, SSO actual); decree-based caps (insurance, PVD, ESG) **not opened**. **SSO 5% + 5%** (บัญชี ข 2565); **ceiling 17,500 from 1 Jan 2569** (gazette **142/81 ก**, 12 Dec 2568; 20,000 from 2572; 23,000 from 2575), max 875/side. **Disaster-area 3% each side, 9 southern provinces, Dec 2568 – May 2569** (gazette 143 พิเศษ 6 ง). SSO due 15th. ภ.ง.ด.1 7th / 15th online; ภ.ง.ด.1ก end Feb / **8 Mar online**, flags the ฉบับ 7 window as an open point. | ม.40, 42 ทวิ, 47, 48, 50(1), 50 ทวิ, 58; ป.96/2543; ป.16/2530; พ.ร.ฎ. 470; SSO ceiling MR 2568; SSO rate MR 2565; MoL disaster notice 2569; MoF ฉบับ 7/9 | High (method, SSO ceiling); Medium/Low (decree caps) |
| Codex | Same ป.96/2543 method (dated 7 Feb 2543), adds bonus incremental method and progressive gross-up for employer-borne tax. Full 2026 allowance table: statute amounts plus life 100k / health 25k (combined 100k), parents' health 15k, mortgage 100k, PVD 15%, RMF 30%, pension 15%/200k, retirement pool 500k, **Thai ESG 30%/300k shared with ESGX**, ESGX carry-forward 50k/yr 2569-2572, political donation 10k, **new solar deduction up to 200,000 (พ.ร.ฎ. 805 / ประกาศ 470, 3 Mar 2569 – 31 Dec 2571)**. SSO 5%/5%, ceiling 17,500 from 2026, max 875 — ceiling PDF **"could not be read"**; disaster 3% Dec 2568 – May 2569 via secondary. ภ.ง.ด.1 7th / 15th; **2026 ภ.ง.ด.1ก (due Feb 2570) is outside the online window ending 31 Jan 2570 — do not promise 8 Mar**. | ม.40, 42 ทวิ, 47-50, 50 ทวิ, 52, 58-59; ป.96/2543; MR 394, 395, 398; พ.ร.ฎ. 805; ประกาศ 470; SSO rate MR 2565; MoF ฉบับ 8, 9 | Medium |
| Gemini (Ham, Gemini app) | Same method incl. joiner ×9, bonus incremental, year-end true-up, employer-borne iteration; severance 400 days / 600,000. Allowance table like Codex but **Thai ESG "separate from" the 500k pool**, NSF 30,000, social-enterprise 100,000, 2× donations; no solar. **SSO ceiling 17,500 from 1 Jan 2569 citing gazette "142 ตอนที่ 80 ก"** and a tax-ez.info link; 5%/5%, govt 2.75%; SSO **rounding to whole baht (ม.46 วรรคสาม)**; SSO due 15th (ม.47). **No disaster-area reduction mentioned.** ภ.ง.ด.1 7th / 15th, "not required in a zero-tax month"; ภ.ง.ด.1ก end Feb / **8 Mar online** without caveat; e-filing mandatory since ฉบับ 438 / 451. ป.96/2543 dated "7 June 2000". | ม.40, 42(17), 42 ทวิ, 47, 48, 50(1), 50 ทวิ, 52, 58; ป.96/2543; MR 126/390/394/395/398; ประกาศ 45, 438, 451; SSO Act ม.33, 46, 47; SSO ceiling MR 2568; PND94-2569 instructions | High |

## Agreement
**Partial.** All three agree: ม.50(1) annualisation per ป.96/2543 (× periods per year, joiner × remaining periods, allowances
as declared on ล.ย.01 from the start of the year except donations, remainder added to the last withholding of the year);
50% expense deduction capped at 100,000; PIT scale 0-150,000 exempt, then 5/10/15/20/25/30/35%; core ม.47 allowances
60,000 / 60,000 / 30,000 (+30,000 2nd child born 2561 on) / 30,000 per parent / 60,000 disabled / SSO as paid; SSO 5% employee
+ 5% employer, wage base 1,650 – 17,500 from 1 Jan 2569 (875 baht max per side), 20,000 from 2572, 23,000 from 2575;
SSO due 15th of next month; ภ.ง.ด.1 due 7th / 15th online; ภ.ง.ด.1ก end of February on paper; employee 50 ทวิ by 15 Feb or
within one month of leaving. They differ on:

1. **SSO disaster-area reduction (rates + conditions).** Claude/Codex: 3% each side in 9 provinces for contribution months
   Dec 2568 – May 2569. Gemini: omitted. Spot check: ประกาศกระทรวงแรงงาน 2569 ข้อ 1 — employers and ม.33 insured registered in
   ตรัง นครศรีธรรมราช นราธิวาส ปัตตานี พัทลุง ยะลา สงขลา สตูล สุราษฎร์ธานี pay "อัตราฝ่ายละร้อยละสาม" for "งวดเดือนธันวาคม
   พ.ศ. ๒๕๖๘ ถึงงวดเดือนพฤษภาคม พ.ศ. ๒๕๖๙"; ข้อ 2 ม.39: 283 baht/month; ข้อ 3 excess refundable. **Claude/Codex right;
   Gemini's 2026 table is incomplete.** Codex's "residence alone should not decide" matches: the test is registration in the area.
2. **Gazette reference for the ceiling regulation (legal basis).** Claude: 142/81 ก, 12 Dec 2568. Gemini: "142 ตอนที่ 80 ก".
   Codex: unread. Spot check: the gazette page reads "เล่ม ๑๔๒ ตอนที่ ๘๑ ก ... ๑๒ ธันวาคม ๒๕๖๘", signed 11 Dec 2568,
   ข้อ 1 in force "ตั้งแต่วันที่ ๑ มกราคม พ.ศ. ๒๕๖๙". **Claude right; Gemini's ตอน number wrong**, its quoted ข้อ 3(1) is a
   paraphrase (the Gazette spells the amounts in words) and its URL is tax-ez.info, not primary.
3. **Online deadline for the 2026 ภ.ง.ด.1ก (timing).** Claude/Gemini: 8 March. Codex: not covered — the statutory February due
   date falls after the window. Spot check: MoF ฉบับ 7 (as amended by ฉบับ 8) covers returns the Code requires
   "ในระหว่างวันที่ ๑ กุมภาพันธ์ พ.ศ. ๒๕๖๗ ถึงวันที่ ๓๑ มกราคม พ.ศ. ๒๕๗๐"; ฉบับ 9 (effective 17 Dec 2568) rewrote ข้อ 1.4 to
   "ภายในวันที่ ๘ มีนาคมของปีถัดไป". ม.58 itself says "ภายในเดือนมกราคมทุก ๆ ปี" (February only by the 2526 MoF notice).
   **Unresolved:** if the window is read on the Code date (January 2570), the 2026 ภ.ง.ด.1ก is inside it and 8 Mar 2570 applies;
   if read on the extended February date, it is outside (Codex). No model raised this reading; Ham to decide (or wait for a new
   MoF notice).
4. **2026 allowance table beyond ม.47 (amounts + conditions).** Claude: not opened. Codex vs Gemini differ on (i) Thai ESG —
   shared with ESGX (Codex) vs separate from the 500k pool (Gemini, which says nothing on ESGX sharing); (ii) solar deduction
   (Codex only); (iii) NSF 30,000 and social-enterprise 100,000 (Gemini only). Spot check: RD ภ.ง.ด.94-2569 instructions p.11 —
   Thai ESG for purchases 1 Jan 2567 – 31 Dec 2569: 30% of income, "เฉพาะส่วนที่ไม่เกิน 300,000 บาท"; ประกาศอธิบดีฯ ฉบับ 470
   ข้อ 2(1) — solar exemption "ตามจำนวนที่จ่ายจริงแต่ไม่เกิน ๒๐๐,๐๐๐ บาท", connection between 3 Mar 2569 and 31 Dec 2571.
   **Codex's solar item confirmed; ESG/ESGX interaction, insurance/PVD/RMF/NSF caps not checked — unverified.**
5. **Bonus / irregular pay (method).** Codex/Gemini: incremental annual-tax method. Claude: silent. Spot check: ป.96/2543
   ข้อ 1(5) and ตัวอย่างที่ 3 (bonus 90,000 × 1; tax with bonus 20,140 − tax without 11,140 = 9,000 added that month).
   **Codex/Gemini right; Claude incomplete.**
6. **SSO rounding (calculation).** Gemini only: whole baht, 50 satang up (SSO Act ม.46 วรรคสาม). SSO Act not opened —
   **unverified**.
7. **Dates and minor citations.** ป.96/2543 signed **7 ก.พ. 2543** (Codex right; Claude's "28 มี.ค. 2543" is its Gazette date,
   ร.จ. 117/25 ง, not the order date — not checked; Gemini "7 June 2000" wrong).
   Gemini-only and unverified: ภ.ง.ด.1 not required in a zero-tax month; ประกาศ ฉบับ 438 as origin of mandatory e-filing.

## Primary-source spot check
Method: Gazette and RD PDFs with broken text layers rendered to images and read visually; RD HTML pages downloaded with curl and
read as text. Law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **กฎกระทรวง กำหนดค่าจ้างขั้นต่ำและขั้นสูงที่ใช้เป็นฐานในการคำนวณเงินสมทบของผู้ประกันตนตามมาตรา ๓๓ พ.ศ. ๒๕๖๘**, รมว.แรงงาน,
  signed 11 Dec 2568, ราชกิจจานุเบกษา 142/81 ก p.5, 12 Dec 2568, in force 1 Jan 2569, https://ratchakitcha.soc.go.th/documents/98728.pdf —
  ข้อ 2 repeals กฎกระทรวง ฉบับที่ 7 (2538); ข้อ 3(1) 1 Jan 2569 – 31 Dec 2571 "ไม่เกินเดือนละหนึ่งหมื่นเจ็ดพันห้าร้อยบาท",
  floor 1,650; (2) 2572-2574 20,000; (3) from 2575 23,000. Confirms all three on the numbers.
- **กฎกระทรวงกำหนดอัตราเงินสมทบกองทุนประกันสังคม พ.ศ. ๒๕๖๕**, รมว.แรงงาน, signed 27 Sep 2565, ราชกิจจานุเบกษา 139/60 ก p.26,
  30 Sep 2565 (Gazette scan hosted by OIC: https://infocenter.oic.go.th/FILEWEB/CABINFOCENTER2/DRAWER056/GENERAL/DATA0000/00000773.PDF) —
  ข้อ 3(2) บัญชี ข from 1 Jan 2566: employer and insured 1.5 + 3 + 0.5 = 5%, government 1.5 + 1 + 0.25 = 2.75%. No later rate
  regulation found. Confirms 5%/5%.
- **ประกาศกระทรวงแรงงาน เรื่อง ... ลดหย่อนการออกเงินสมทบ ... ท้องที่ที่ประสบภัยพิบัติอย่างร้ายแรง พ.ศ. ๒๕๖๙**, รมว.แรงงาน under
  SSO Act ม.46/1, signed 7 Jan 2569, ราชกิจจานุเบกษา 143 พิเศษ 6 ง p.7, 8 Jan 2569, https://ratchakitcha.soc.go.th/documents/100888.pdf —
  as in Agreement 1. Confirms Claude/Codex.
- **คำสั่งกรมสรรพากร ที่ ป.96/2543**, signed 7 Feb 2543, https://www.rd.go.th/3558.html — ข้อ 1(1) joiner "ด้วยจำนวนคราวที่จะต้องจ่ายจริงสำหรับปีนั้น"
  (example 1 Apr → 9); ข้อ 1(2) allowances from the start of the year, donations "เมื่อมีการจ่ายเงินบริจาคจริงเท่านั้น"; ข้อ 1(5) bonus;
  ข้อ 2 December true-up; ข้อ 3 leaver true-up. Note: its worked examples use old figures (40% / 60,000 expenses, 30,000 allowance).
- **ประมวลรัษฎากร ม.47, 50(1), 50 ทวิ(2), 58**, https://www.rd.go.th/5937.html — ม.47(1)(ก) "ผู้มีเงินได้ 60,000 บาท"; (ฌ) SSO
  "ตามจำนวนที่จ่ายจริง"; ม.50 ทวิ(2) 15 Feb / one month after leaving. PIT scale: https://www.rd.go.th/5938.html (from tax year 2560).
- **ประกาศกระทรวงการคลัง ... ผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ 9)**, รมว.คลัง, signed 18 Nov 2568, ราชกิจจานุเบกษา 142 พิเศษ 392 ง,
  16 Dec 2568, in force the next day, https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet9A.pdf — rewrites ข้อ 1.4
  of ฉบับ 7 (8 March for ภ.ง.ด.1ก / 1ก พิเศษ). Window text in ฉบับ 7 (consolidated):
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf.
- **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีเงินได้ (ฉบับที่ ๔๗๐)** (solar), under พ.ร.ฎ. ฉบับที่ 805 พ.ศ. 2569,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dg470A.pdf — as in Agreement 4. Confirms Codex.
- **คำแนะนำการกรอกแบบ ภ.ง.ด.94 ปีภาษี 2569**, RD, https://www.rd.go.th/fileadmin/tax_pdf/pit/2569/Ins94_160669.pdf — p.11 Thai ESG
  terms for 2569 purchases (MR 390 as amended by 395; ประกาศ 458).

## Outcome
**Partial → Ham.** Settled by the sources:

- Monthly PIT withholding per ป.96/2543 (annualise; joiner × remaining periods; ล.ย.01 allowances from January except donations;
  bonus by incremental annual tax; December / leaving-month true-up; remainder in the last period).
- Core ม.47 allowances for 2569 are unchanged from the statute amounts listed under Agreement; SSO deduction = employee
  contributions actually paid (max 10,500 for a full year at the ceiling outside the disaster area).
- SSO 2026: 5% + 5% of wage clamped to 1,650 – 17,500 (dated table: 17,500 to 2571, 20,000 2572-2574, 23,000 from 2575);
  disaster-area 3% + 3% for contribution months Dec 2568 – May 2569 where the employer/insured is registered in the 9 provinces
  (ม.39: 283 baht); remit by the 15th of the following month.
- ภ.ง.ด.1: 7th paper / 15th online; ภ.ง.ด.1ก: end of February paper; employee 50 ทวิ by 15 Feb or within one month of leaving,
  ticking "(1) ภ.ง.ด.1ก" with its row number.

Ham must rule on:
(a) the online date for the 2026 ภ.ง.ด.1ก — 8 Mar 2570 (window read on the ม.58 January date) or end of Feb 2570 until a new
   MoF notice (Codex);
(b) the 2026 allowance set beyond ม.47 the payroll must support (insurance, PVD/RMF/pension pool, Thai ESG/ESGX sharing, NSF,
   social enterprise, solar) — needs a dedicated source pass before caps are coded;
(c) SSO rounding rule (Gemini's ม.46 whole-baht claim, unverified) and whether to compute the disaster-area rate automatically
   or by manual employer flag.

## Implementation consequences
- Dated SSO table (floor, ceiling, rate per side) plus a per-employer reduced-rate period (province, months, rate); tests:
  wage 20,000 in Jul 2569 → 875 each side; wage 20,000 in Feb 2569, Songkhla-registered → 525 each side.
- Payroll engine tests from ป.96/2543 examples re-run with 2569 figures: monthly ×12; joiner 1 Apr ×9; bonus incremental;
  December true-up; employer-borne tax (ตลอดไป iterate, ครั้งเดียว add once).
- Allowance profile per employee per tax year with legal-cap table as data; donation only when paid.
- Deadline table as data: ภ.ง.ด.1 7th/15th; ภ.ง.ด.1ก end Feb / 8 Mar (pending (a)); 50 ทวิ 15 Feb and leaver +1 month; SSO 15th.
- Spec §6.2 I11: replace any hard-coded 15,000 / 750 with the dated table.
