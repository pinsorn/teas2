# R-07: Reverse charge ม.83/6 — when VAT on imported services is due, ภ.พ.36 filing, and the ภ.พ.30 input-VAT month

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling | SP0 §6.2 I8, §6.5 G2 | 2026-10-14 |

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

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- Items 47 and S-07-3 (ผ.52): foreign payer-borne tax uses "in full" only; net 100,000 at 15% → base 117,647.06, tax 17,647.06, ภ.พ.36 VAT 8,235.29. Reason: ป.104/2544 ข้อ 4 adds the borne tax iteratively.

Still open after round 1: D-07-1 (item 46, Round 2 candidate).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-07-1 (item 46): A, the ภ.พ.36 VAT is claimed as input VAT in the month the ภ.พ.36 is filed and the tax remitted, with the RD receipt; no earlier or later month. Reason: ป.104/2544 ข้อ 5; ruling 868.

Still open in this note: none; every point is ruled or settled by source, so the status is Ham ruling.

## Implementation consequences
- Trigger the ภ.พ.36 item on payment date (not bill date); fields: service type (electronic / other), Thai use, payer VAT
  status at payment, amount paid in THB, WHT absorbed, filing channel.
- Due date = end of payment month + 7 days, or + 15 days if online, while the MoF notice is in force (dated parameter).
- Input VAT posting: in the month of the RD receipt date only; block earlier months; RD receipt number required.
- Tests: paid 20 Sep, remitted 7 Oct → October ภ.พ.30; non-registered company + foreign SaaS → no ภ.พ.36; non-registered +
  foreign consulting → ภ.พ.36, no credit; absorbed WHT increases the base.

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
| 45 | none · R-07 | settled — mock differs |
| 46 | D-07-1 · R-07 | Ham ruling |
| 47 | none · R-07 | Ham ruling |
| 48 | none · R-07 | settled — mock differs |
| ผ.50 | S-07-1 · R-07 | settled — mock differs |
| ผ.51 | S-07-2 · R-07 | settled — mock differs |
| ผ.52 | S-07-3 · R-07 | Ham ruling |
| ผ.53 | S-07-4 · R-07 | settled |

#### 45 — Filing deadlines shown (paper and online) [cross-cutting: all returns]
- Finding: Use the FR §2 deadline table, base and online columns, before the holiday shift. The online extension is a separate dated parameter: the MoF notice covers returns due 1 Feb 2567 to 31 Jan 2570 and applies only to returns filed and paid online; no extension past 31 Jan 2570 found as of 6 Dec 2569. FR §2 rows (base / online): ภ.ง.ด.1, 2, 3, 53 = 7th of next month / 15th; ภ.ง.ด.54 under ม.70 = 7 days from month-end of the payment / 15 days; ภ.ง.ด.54 under ม.70 ทวิ = 7 days from month-end of profit remittance / 15 days; ภ.พ.30 = 15th / 23rd; ภ.พ.36 (ม.83/6 payer) = 7 days from month-end of payment / 15 days; ภ.ง.ด.50 = 150 days after period end / 158 days; ภ.ง.ด.51 = 2 months after month 6 / 2 months 8 days; ภ.ง.ด.1ก and 1ก พิเศษ = within Feb next year / 8 Mar; ภ.ง.ด.2ก and 3ก = within Jan next year / 8 Feb. 8 Mar 2570 for tax year 2569 stays unconfirmed (item 53, not in this range).
- Dated note 2026-12-09 (FC): the 8 Mar 2570 date named in the finding above is not to be used for tax year 2569: notice no. 9's 8 มี.ค. extension covers only due dates 1 ก.พ. 2567 – 31 ม.ค. 2570; the FC reference date is 1 มี.ค. 2570 (28 ก.พ. 2570 is a Sunday, next working day, ป.117/2545). See item 53 and [FC](FACT-CHECK-2026-12-09.md) §1 ข้อ 53. Pointer only, no ruling reworded.
- Primary sources: FR §2 table cites ประกาศ 24 ก.ค. 2544 ข้อ 2–3 https://www.rd.go.th/2625.html · ประกาศออนไลน์ฉบับรวม https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf · วันสุดท้ายตรงวันหยุด https://www.rd.go.th/39808.html · ม.58 https://www.rd.go.th/5937.html · ประกาศ 2 พ.ย. 2526 https://www.rd.go.th/2619.html · ม.70 and 70 ทวิ https://www.rd.go.th/5939.html
- Status: settled — mock differs
- Ham: none. RC grades 45 แก้ (split 2ก/3ก from 1ก; ภ.ง.ด.54 base by ม.70 vs ม.70 ทวิ); FR §1 ข้อ 45 and the FR §2 table settle it.

#### 46 — ภ.พ.36 input VAT credit month
- Finding: The credit is claimed in the month the ภ.พ.36 is filed and the RD receipt obtained (ป.104 ข้อ 5); ruling กค 0706(กม.07)/พ./868 (not "0811/868") supports an additional ภ.พ.30 for the receipt month and says ค.10 alone is not an additional return; the receipt counts as a tax invoice (ม.86/14).
- Primary sources: ป.104/2544 https://www.rd.go.th/3549.html · กค 0706(กม.07)/พ./868 https://www.rd.go.th/25561.html · ม.83-84 https://www.rd.go.th/5207.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-07-1 A: the credit goes in the month the ภ.พ.36 is filed and the tax remitted, with the RD receipt. Earlier: D-07-1 answered: matches Rec A (lock to the remittance month). Gemini's later-month option stays unsourced.

#### 47 — ภ.พ.36 base when payer bears WHT
- Finding: Base = full fee before WHT; the tax the payer bears is added into the base (ป.104/2544 ข้อ 4; R-07 reads it as iterated to convergence). Vector (HB §7): net 100,000, payer bears 15% in full, base 117,647.06 (= 100,000 / 0.85), WHT 17,647.06, VAT 7% = 8,235.29 (RC ข้อ 47 same). The "once" wording of DECISIONS D-06-1 describes a different mode: tax added once, first-round tax only (DEC example: base 10,300, tax 309, payee nets 9,991). R-07 (b) and S-07-3 say the method belongs with R-06 / D-06-1. Not picked here.
- Primary sources: ป.104/2544 ข้อ 4 https://www.rd.go.th/3549.html · ป.7/2528 (D-06-1 evidence) https://www.rd.go.th/3616.html · ป.96/2543 (D-06-1 evidence) https://www.rd.go.th/3558.html
- Status: Ham ruling (2026-12-08; research status was settled — mock differs)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — foreign payer-borne tax is "in full" only: net 100,000 at 15% → base 117,647.06, tax 17,647.06, VAT 8,235.29. Earlier: interim item answered (2026-10-17 group 06 "Still [SP-R]": ภ.พ.36 gross-up base): base is the gross-up, not the line net. Ham to choose: how R-06 / D-06-1 "once" (first-round tax added once, 10,300 / 309 / 9,991 in the DEC example) and the in-full formula (100,000 / 0.85 = 117,647.06) relate to the ภ.พ.36 base; both formulas listed, none chosen.

#### 48 — VES-registered provider: ภ.พ.36 still due
- Finding: RC: a payer registered for VAT in Thailand still remits ภ.พ.36 on a foreign e-service where the provider is registered under VES; check the VES status apart from an ordinary Thai-registered seller. MASTER adds that a seller with a Thai VAT registration issuing a full tax invoice removes the ภ.พ.36 duty (MASTER only; RC says to check separately).
- Primary sources: ม.83/6 https://www.rd.go.th/5207.html · RD e-Service guide https://www.rd.go.th/fileadmin/user_upload/lorkhor/newsbanner/2021/09/220964-about_eservice.pdf#page=2 · แบบและคำแนะนำ ภ.พ.36 https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp36_010968.pdf
- Status: settled — mock differs
- Ham: none.

#### ผ.50 — ภ.พ.36 liability and due date
- Finding: Liability arises when the fee is paid (ม.78/1(3)); filing due day 7 after the payment month, day 15 online (MoF ฉบับ 7 ข้อ 1.6(2)), valid for returns due to 31 Jan 2570, a dated parameter.
- Primary sources: ประกาศออนไลน์ฉบับรวม https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf · ป.104/2544 https://www.rd.go.th/3549.html · แบบ ภ.พ.36 https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp36_010968.pdf
- Status: settled — mock differs
- Ham: none.

#### ผ.51 — ภ.พ.36 scope by payer registration
- Finding: Since 1 Sep 2564 a VAT-registered payer remits on e-services and other services; a non-registered payer remits only on non-electronic services (ม.83/6 as amended by Act 53). R-07 test: non-registered company + foreign SaaS means no ภ.พ.36.
- Primary sources: ม.83/6 https://www.rd.go.th/5207.html · RD e-Service guide https://www.rd.go.th/fileadmin/user_upload/lorkhor/newsbanner/2021/09/220964-about_eservice.pdf#page=2
- Status: settled — mock differs
- Ham: none.

#### ผ.52 — ภ.พ.36 base: absorbed WHT added
- Finding: Base is the full fee before WHT; WHT the payer absorbs is added by iteration (ป.104/2544 ข้อ 4). See item 47 for the vector; the once / in-full question is ruled 2026-12-08 ("in full" only for foreign payments).
- Primary sources: ป.104/2544 https://www.rd.go.th/3549.html
- Status: Ham ruling (2026-12-08; research status was settled — mock differs)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — foreign payer-borne tax is "in full" only: net 100,000 at 15% → base 117,647.06, tax 17,647.06, VAT 8,235.29. Earlier: interim item answered (2026-10-17 group 06 "Still [SP-R]": ภ.พ.36 gross-up base) — same as item 47.

#### ผ.53 — Penalties not input VAT; unregistered payer cost
- Finding: Penalties and surcharges are not input VAT; a payer that is not VAT-registered bears the ภ.พ.36 VAT as cost.
- Primary sources: ม.87-90 https://www.rd.go.th/5209.html · ม.82/3-82/5 https://www.rd.go.th/5206.html
- Status: settled
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/filings/pp36.ts` — today `dueDate` reuses the ภ.พ.30 `dueDateOf`, so the ภ.พ.36 shows the 15th instead of the 7th (paper); no online column → research: 7th paper / 15th online as dated parameters, holiday shift applied after (items 45, ผ.50)
- `filings/pp30.ts` (`dueDateOf`), `filings/pnd-wht.ts` (`pndDue`), `filings/pnd1a.ts` (`due`), `filings/cit.ts` — today paper dates only; no online column, no holiday shift, no ภ.ง.ด.2ก/3ก, no ม.70 / ม.70 ทวิ split → research: FR §2 table (item 45)
- `filings/pp36.ts` (`pp36RowOf`) — today base = line net (100,000, VAT 7,000); skips ภ.พ.36 for any payee flagged `vatDRegistered`; builds a row for any payer and service type → research: gross-up base, "in full" only (ruled 2026-12-08, see item 47); VES-registered provider with a VAT-registered Thai payer still files; scope split by payer registration (items 47, 48, ผ.51, ผ.52)
- `filings/pp30.ts` (`pp36VatOf`) — today claims the ภ.พ.36 of the payment month in the next ภ.พ.30 = remittance month → research: same (item 46)
