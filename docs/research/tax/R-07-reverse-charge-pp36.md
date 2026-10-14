# R-07: Reverse charge ม.83/6 — when VAT on imported services is due, ภ.พ.36 filing, and the ภ.พ.30 input-VAT month

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I8, §6.5 G2 | 2026-10-14 |

## Question
When is VAT on services from abroad due under ม.83/6, how and by when is ภ.พ.36 filed, and whether and in which month the
remitted VAT is claimable as input VAT in ภ.พ.30? Answers: `raw/B2/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Since Act 53 (payments from 1 Sep 2564): ม.83/6(2) covers e-services to VAT registrants and non-electronic services to anyone; e-services to non-registrants go to the ม.82/13 foreign-provider regime. Due on **payment**; ภ.พ.36 within **7 days after the payment month**; **unsure whether e-filing extends it**. Claim as input VAT in the **month the ภ.พ.36 tax is remitted** (ป.104/2544 ข้อ 5; rulings 868, 2693). Non-registered payer still remits, VAT is cost. Cites "MoF notice ฉบับที่ 8 of 1 Mar 2567" for the ภ.พ.30 e-filing extension. | ม.83/6 (English translation of Act 53), 77/1(18); ป.104/2544; ภ.พ.36 form 2568; rulings 868, 2693 | High |
| Codex | Same Act 53 split (table by recipient/service). Tax point = payment (ม.78/1(3)). ภ.พ.36 by day 7 after payment month; **e-filing to the 15th** under MoF notice ฉบับที่ 7 ข้อ 1.6(2) (filings 1 Feb 2567 – 31 Jan 2570, amended by 8 and 9). Claim in the **month actually remitted**, not payment month, not month after remittance (ruling 868). Example: paid 20 Sep, remitted 7 Oct → October ภ.พ.30. Penalty/surcharge not input VAT. | ม.77/1(18)(ค), 77/2, 78/1(3), 82/13, 83/6, 86/14; Act 53; ภ.พ.36 instructions; ประกาศ 236; MoF ฉบับ 7; ruling 868 | High (deadline, month); Medium (classification) |
| Gemini (Ham, Gemini app) | Same Act 53 split; describes ม.83/6(1) temporary foreign operator and **ม.83/6(3) as transfer of 0%-rated goods to exempt persons**. Due on payment; ภ.พ.36 by the 7th, **15th via e-filing**. Base = gross fee **before WHT; absorbed WHT added to the base** (ป.104/2544 ข้อ 4). FX per ม.79/4 and ประกาศ 131. Claim in the **month ภ.พ.36 is filed and the RD receipt issued** (ป.104 ข้อ 5, ruling 868) — **"or any subsequent month within the 6-month window"**. Non-registered payer expenses it. | ม.77/1(10/1), 78/1(3), 82/13, 83/6(1)-(3), 86/14; ป.104/2544 ข้อ 1-5; rulings 868, 5015 | High |

## Agreement
**Partial.** All three agree: tax point is payment of the service fee; after Act 53 a VAT-registered buyer remits for both
e-services and other services, a non-registered buyer only for non-electronic services; ภ.พ.36 is due within 7 days after
the end of the payment month; a registered payer claims the VAT as input tax in the month the ภ.พ.36 tax is remitted
(RD receipt = tax invoice), not the payment month; a non-registered payer cannot claim and bears it as cost. They differ on:

1. **E-filing deadline (timing).** Codex and Gemini: 15th of the next month online. Claude: not confirmed, form says 7 days.
   Spot check: MoF notice ฉบับที่ 7 ข้อ 1.6(2) extends ภ.พ.36 to "ภายใน ๑๕ วัน นับแต่วันสิ้นเดือน" — **Codex/Gemini right**.
   Claude's "ฉบับที่ 8 of 1 Mar 2567" is imprecise: ฉบับ 8 is an amendment effective 19 Mar 2567; the base notice is ฉบับ 7.
2. **Later claim month.** Gemini allows the remittance-month credit to move to a later month within the ประกาศ 4 six-month
   window; Claude and Codex fix it to the remittance month. Spot check: ป.104/2544 ข้อ 5 names only "เดือนภาษีที่มีการยื่นแบบนำส่ง..."
   and ruling 868 only "ในเดือนที่มีการนำส่งภาษี"; neither mentions a later month. Gemini's extension is **unsourced** here.
3. **WHT gross-up in the VAT base (conditions).** Gemini only. Spot check: ป.104/2544 ข้อ 4 — VAT on the amount "ทั้งจำนวนก่อนหักภาษีเงินได้",
   and absorbed WHT is added "จนกว่าจะไม่มีเงินค่าภาษีที่ต้องออกแทนให้อีก". **Gemini right; Claude/Codex omitted it.**
4. **ม.83/6(3).** Gemini: transfer of 0%-rated goods to exempt persons. Spot check: (3) reads "ผู้ประกอบการอื่นตามที่กำหนดโดยพระราชกฤษฎีกา".
   **Gemini wrong.** (Its ม.83/6(2)(ก) quote is not verbatim either, though the substance matches.)
5. **Legal-basis text.** Claude read Act 53 only in an unofficial English translation; spot check of the Thai consolidated
   ม.83/6 confirms the split it described.
6. **Amendments 2020-2026.** All three: Act 53 (effective for payments from 1 Sep 2564) is the substantive change. Codex
   adds ประกาศ 236 (2563, forms) and the 2567 e-filing notice with 2567/2568 amendments; Claude/Gemini do not.

## Primary-source spot check
Method: RD pages downloaded with curl and read as raw text; the MoF PDF has no usable text layer and was rendered to
images and read visually. Law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.83/6** (as amended by พ.ร.บ.แก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564), https://www.rd.go.th/5207.html —
  "(ก) ผู้ประกอบการที่ได้ให้บริการทางอิเล็กทรอนิกส์แก่ผู้ใช้ซึ่งเป็นผู้ประกอบการจดทะเบียน"; "(ข) ... บริการอื่นนอกจากบริการทางอิเล็กทรอนิกส์แก่ผู้ใช้ทุกราย";
  payment provisions apply "ตั้งแต่วันที่หนึ่งของเดือนที่เจ็ดถัดจากเดือนที่ประกาศ" (Gazette Feb 2564 → 1 Sep 2564). Confirms the
  shared split; (3) contradicts Gemini.
- **คำสั่งกรมสรรพากร ที่ ป.104/2544**, signed 7 Feb 2544, amended by ป.116/2545, https://www.rd.go.th/3549.html —
  ข้อ 3: "ภายในเจ็ดวันนับแต่วันสิ้นเดือนของเดือนที่จ่ายเงิน"; ข้อ 4 WHT gross-up (above); ข้อ 5: input tax "ในเดือนภาษีที่มีการยื่นแบบนำส่งภาษีมูลค่าเพิ่ม (ภ.พ.36)".
  Note: ข้อ 3 still says filing at "ที่ว่าการอำเภอ" and refers to the pre-Act-53 ม.83/6(2); the order has not been rewritten.
- **ข้อหารือ กค 0706(กม.07)/พ./868**, 13 Oct 2547, https://www.rd.go.th/25561.html — receipt "ถือเป็นใบกำกับภาษี"; credit "ในเดือนที่มีการนำส่งภาษี";
  claiming in the royalty-payment month was wrong. Confirms all three on the month.
- **ประกาศกระทรวงการคลัง เรื่อง การขยายกำหนดเวลาการยื่นแบบ ... ผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ 7)** (consolidated with
  ฉบับ 8 effective 19 Mar 2567 and ฉบับ 9 effective 17 Dec 2568), รัฐมนตรีว่าการกระทรวงการคลัง,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf — applies to returns due
  1 Feb 2567 – 31 Jan 2570; ข้อ 1.6(1) ภ.พ.30 to the 23rd; ข้อ 1.6(2) ภ.พ.36 to "๑๕ วัน นับแต่วันสิ้นเดือนของเดือนที่จ่ายเงิน";
  ข้อ 2: only for returns filed online (a paper original forfeits it). Confirms Codex/Gemini.

## Outcome
**Partial → Ham.** Settled by the sources:

- Liability arises when the service fee is paid (in whole or part); the payer remits via ภ.พ.36 by day 7 after the payment
  month, or day 15 if filed online (MoF ฉบับ 7, for returns due up to 31 Jan 2570 — a dated parameter).
- Scope from 1 Sep 2564: registered payer — e-services and other services; non-registered payer — non-electronic services only.
- VAT base = full fee before WHT; WHT absorbed by the payer is added to the base (ป.104 ข้อ 4).
- A registered payer claims the remitted VAT in the ภ.พ.30 of the month it was remitted (RD receipt = tax invoice);
  penalties and surcharges are not input tax; a non-registered payer bears it as cost.

Ham must rule on:
(a) whether the ภ.พ.36 credit may be moved to a later month under ประกาศ 4 (Gemini) or is locked to the remittance month
(Claude, Codex; the only primary texts found) — recommend lock, pending a ruling that says otherwise;
(b) the WHT gross-up method for "ออกให้ตลอดไป" (iterative to convergence per ข้อ 4) — belongs with R-06/R-19.

## Implementation consequences
- Trigger the ภ.พ.36 item on payment date (not bill date); fields: service type (electronic / other), Thai use, payer VAT
  status at payment, amount paid in THB, WHT absorbed, filing channel.
- Due date = end of payment month + 7 days, or + 15 days if online, while the MoF notice is in force (dated parameter).
- Input VAT posting: in the month of the RD receipt date only; block earlier months; RD receipt number required.
- Tests: paid 20 Sep, remitted 7 Oct → October ภ.พ.30; non-registered company + foreign SaaS → no ภ.พ.36; non-registered +
  foreign consulting → ภ.พ.36, no credit; absorbed WHT increases the base.
