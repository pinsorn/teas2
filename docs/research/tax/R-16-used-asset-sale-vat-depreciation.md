# R-16: Selling a used fixed asset — VAT and tax-invoice duty; tax depreciation (ม.65 ทวิ(2), พ.ร.ฎ. 145) and first-period proration

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 74, ผ.70 | SP0 §6.5 G4 | 2026-10-14 |

## Question
Does a VAT-registered company charge VAT and issue a tax invoice when it sells a used fixed asset (incl. a passenger car whose
input VAT was disallowed)? What are the tax depreciation rules — method, maximum rates under ม.65 ทวิ(2) and พ.ร.ฎ. ฉบับ 145
(the register calls it "กฎกระทรวง 145"; it is a Royal Decree), the passenger-car cap — and how is the first (and last) period
prorated? Answers: `raw/B4/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Taxable sale of goods: "สินค้า" includes property held "เพื่อใช้" (ม.77/1(9)), ม.77/2; mixed-use vehicle taxable (กค 0811/พ.2710); **exempt-only-use asset not taxable** (กค 0706/พ./0114). Disallowed input VAT does not exempt the sale. Tax invoice immediately at the tax point (ม.78(1), ม.86, ป.86/2542); deemed sales (self-use, deregistration) VAT due without invoice. 7% to 30 Sep 2570 (807, title only). พ.ร.ฎ. 145 (RG 101/24 พิเศษ, 24 Feb 2527): method fixed (ม.3), caps 5/100/5/10 or 100÷n/20% (ม.4), car base ≤ 1M (ม.5, 620/2559), HP limit (ม.7), never to zero (ม.8; 1 baht per RD page). Proration by days (RD page 828: 500,000 × 20% × 31/365 = 8,493.15). **Car sale: only the remaining cost of the 1M base is deductible (กค 0706/5270).** Year-of-sale depreciation: no rule found. | ม.77/1, 77/2, 78, 82/5, 86, 86/4; rulings 0811/พ.2710, 0706/พ./0114, 0706/5270, 0702/2479; ป.86/2542; พ.ร.ฎ. 145; RD 828 | Medium-High |
| Codex | Taxable even if used or fully depreciated; base = consideration, market value if below without reason (ม.79/3); tax invoice at tax point; non-registrant issues none; real property/exempt goods separate. 7% through 30 Sep 2570 (807: given 20 Aug 2569, RG 23 Aug, in force 1 Oct 2569). Disallowed input VAT ≠ output exemption (ฉบับ 42). Caps 5/100/5/20, rights rules, car 1M; **day proration from ป.3/2527 (8,493.15)**; **do not use the old car cap in ป.3/2527**; SME accelerated-depreciation test differs from the CIT 5M/30M test. 145 "issued 15 January 1984". Leap-year denominator open. | ม.77/1, 77/2, 78, 79, 79/3, 86, 86/4; ruling 0811/พ.02174; dc807; ฉบับ 42; พ.ร.ฎ. 145; ป.3/2527; RD SME guide | High (VAT, rate, caps); Medium (proration edges) |
| Gemini (Ham, Gemini app) | Same VAT result incl. passenger cars; below-NBV sale at fair value accepted citing **กค 0706/พ./9916 ("7 Nov 2003")**; exempt-only asset not taxable (กค 0702/พ./4939, "29 Jun 2010"); land "exempt under ม.77/3". **Tax depreciation capped at the lower of the book rate and the decree cap (ม.3, ป.3/2527 ข้อ 2)**; 1 baht residual; car 1M; HP limit; SME initial allowances (40%/25%). Exact daily proration (ป.3/2527 ข้อ 3) with 365/366; prorate to the disposal date. **Car sale: tax NBV = full cost − tax depreciation on the 1M base.** 145 "given 27 Dec 1983, effective for periods ending on/after 31 Dec 1984"; ป.3/2527 "6 June 1984". | ม.65 ทวิ(2), 77/1(9), 77/2(1), 77/3, 86; พ.ร.ฎ. 145 ม.3-8; ป.3/2527 ข้อ 1-9; 0706/พ./9916; 0702/พ./4939 | High |

## Agreement
**Partial.** All three agree: a VAT-registered company selling a business asset makes a taxable sale of goods (ม.77/1(9),
ม.77/2), even when the asset is fully depreciated and even for a passenger car whose input VAT was barred; output VAT at the
current 7% on the price, market value if the price is unreasonably low (ม.79/3); a full tax invoice is issued at the tax point
(delivery, or earlier title/payment/invoice, ม.78(1), ม.86); an asset used only in a VAT-exempt activity is not taxed on sale;
a non-registered company issues no tax invoice. Tax depreciation follows พ.ร.ฎ. 145 under ม.65 ทวิ(2): method and rate chosen
and kept (change needs approval), maximum % of cost — permanent buildings 5, temporary buildings 100, natural-resource
cost 5, lease rights 10 or 100 ÷ lease years, intangible rights 10 or 100 ÷ years of use, other assets except land and stock
20; passenger cars / buses ≤ 10 seats on cost up to 1,000,000; HP assets limited to instalments due; never depreciated to
zero; proration by days held (RD example 500,000 × 20% × 31/365 = 8,493.15). They differ on:

1. **Cost deductible when a car above 1,000,000 is sold (calculation).** Claude: only the remaining cost of the 1M base.
   Gemini: tax NBV = full cost − tax depreciation claimed on the 1M base (so the excess becomes deductible on sale). Codex:
   silent. Spot check: กค 0706/5270 (22 Jun 2549) — car bought 6,775,000, tax depreciation 969,681.78; deductible cost in the year
   of sale "1,000,000 - 969,681.78 = 30,318.22"; the excess over 1M is never an expense (พ.ร.ฎ. 315 ม.4(1)). **Claude right;
   Gemini's formula over-deducts.**
2. **Book-rate cap (calculation).** Gemini only: tax depreciation may not exceed the rate used in the books. Spot check:
   ป.3/2527 ข้อ 2 — not above the ม.4 cap, and if the book method is lower "ก็ให้หักเพียงเท่าอัตราตามวิธีการทางบัญชี".
   **Gemini right** (Claude/Codex omitted); its quote attributed to พ.ร.ฎ. 145 ม.3 is not in ม.3 (which only fixes the method).
3. **Accelerated methods within the caps (calculation).** No model mentioned: พ.ร.ฎ. 145 ม.4 วรรคสอง lets an uneven-rate GAAP
   method exceed the cap in some years if the life is at least 100 ÷ cap; วรรคสาม allows double-declining for ม.4(5) assets other
   than passenger cars, with the remainder written off in the last year. Found in the decree text; flag for Ham.
4. **Year-of-sale depreciation (timing).** Gemini: prorate to the disposal date. Claude: no rule found. Codex: silent. Spot check:
   ป.3/2527 ข้อ 3 prorates "ตามระยะเวลาที่ได้ทรัพย์สินนั้นมา ... เป็นรายวัน" — supports days held as a reading; no text addresses
   disposal explicitly. Ham.
5. **Day-count denominator (calculation).** All use days; RD examples use 365 (ข้อ 3: 31/365; ข้อ 4: 90/365 for a 90-day short
   period). Gemini proposes actual days (366 in leap years); Codex/Claude leave it open. Not settled by any source.
6. **Rulings cited for exceptions and pricing (legal basis).** Gemini's กค 0706/พ./9916 is dated 8 Nov 2547 and concerns VAT on
   cancelled insurance premiums and transfer of a car wreck to the insurer — **not** a below-market asset-sale ruling: **wrong
   citation**. Its กค 0702/พ./4939 is real and on point (exempt-only trailer sale not taxed) but dated **7 Jul 2553**, not
   29 Jun 2010. Claude's 0706/พ./0114 (23 Jan 2546) and 0811/พ.2710 (4 Apr 2543) confirmed. Gemini's "land exempt under ม.77/3":
   ม.77/3 only takes SBT-liable/SBT-exempt businesses out of VAT; it is not a general land exemption (the real-property exemption
   in ม.81 was not opened).
7. **Dates (legal basis).** พ.ร.ฎ. 145: given **15 Jan 2527** (Codex right), RG พิเศษ 101/24, **24 Feb 2527** (Claude right), ม.3-7
   apply to periods beginning on/after 1 Jan 2527. Gemini's "27 Dec 2526 … periods ending on/after 31 Dec 2527" is wrong.
   ป.3/2527 signed **25 Jul 2527** (Gemini's 6 Jun 1984 wrong). ป.3/2527 ข้อ 5, 8 still show the **old 500,000** car cap — Codex's
   warning confirmed; the decree's ม.5 (1,000,000) prevails.
8. **VAT rate.** All three: 7% through 30 Sep 2570 under พ.ร.ฎ. 807 — already verified in R-20 (Gazette 143/50 ก, 23 Aug 2569).

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text. Law stated as of 2026-10-14. gemini.md URLs unwrapped from
`google.com/search?q=`.

- **พ.ร.ฎ. ว่าด้วยการหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน (ฉบับที่ 145) พ.ศ. 2527**, given 15 Jan 2527, ร.จ. ฉบับพิเศษ 101/24, 24 Feb
  2527, RD consolidation (updated 10-02-2022), https://www.rd.go.th/2369.html — ม.3 method/rate "ตลอดไป" unless approved; ม.4
  "คำนวณหักตามระยะเวลาที่ได้ทรัพย์สินนั้นมา", short period prorated, caps as listed, วรรคสอง-สาม accelerated methods; ม.4 จัตวา
  computers within 3 periods (SME 40% initial if fixed assets excl. land ≤ 200M and employees ≤ 200); ม.5 car cost "เฉพาะส่วนที่
  ไม่เกินหนึ่งล้านบาท" (excise-law classification; car-rental exception); ม.7 HP; ม.8 "จะหักจนหมดมูลค่าต้นทุน ... ไม่ได้".
- **คำสั่งกรมสรรพากร ที่ ป.3/2527**, signed 25 Jul 2527, https://www.rd.go.th/3618.html — ข้อ 2 book-rate cap; ข้อ 3 day proration and
  8,493.15 example; ข้อ 4 short period 90/365 → 24,657.53; ข้อ 8 keep "อย่างน้อย 1 บาท"; ข้อ 5, 8 old 500,000 car figures.
- **หนังสือ กค 0706/5270**, RD, 22 Jun 2549, https://www.rd.go.th/31905.html — as in Agreement 1; part 2: assets held when the VAT
  registration is cancelled are a deemed sale (ม.77/1(8)(ช), กฎกระทรวง 188). Confirms Claude.
- **หนังสือ กค 0811/พ.2710**, RD, 4 Apr 2543, https://www.rd.go.th/23883.html — mixed-use vehicle sale taxable under ม.77/2; VAT
  charged under ม.82/4.
- **หนังสือ กค 0706/พ./0114**, RD, 23 Jan 2546, https://www.rd.go.th/24826.html, and **กค 0702/พ./4939**, RD, 7 Jul 2553,
  https://www.rd.go.th/43190.html — vehicles used only in exempt transport (ม.81(1)(ณ)): no VAT on their sale.
- **หนังสือ กค 0706/พ./9916**, RD, 8 Nov 2547, https://www.rd.go.th/25567.html — insurance-premium VAT and wreck transfer; does not
  support Gemini's claim.
- **ประมวลรัษฎากร ม.77/3, 78, 79/3**, https://www.rd.go.th/5205.html — ม.79/3(1) market value where consideration is below market
  "โดยไม่มีเหตุอันสมควร"; ม.77/3 SBT carve-out.
- **พ.ร.ฎ. ฉบับ 807 พ.ศ. 2569** — see R-20 (verified there).

## Outcome
**Partial → Ham.** Settled by the sources:

- VAT-registered seller: sale of any business asset (incl. fully depreciated items and passenger cars with barred input VAT) is
  a taxable sale; output VAT 7% (rate by tax-point date, R-20) on the price, or market value if unreasonably low; full tax
  invoice at the tax point; no VAT where the asset was used solely in a VAT-exempt activity. Assets kept at deregistration =
  deemed sale (VAT, no invoice to a buyer).
- Tax depreciation: lower of the พ.ร.ฎ. 145 cap and the book rate (ป.3/2527 ข้อ 2); method fixed unless approved; day-based
  proration in the acquisition period and short periods; never below 1 baht; passenger cars on cost ≤ 1,000,000; HP limited
  to cumulative instalments due.
- Sale of a car costing above 1M: deductible cost = 1,000,000 − tax depreciation taken; the excess is never deductible.

Ham must rule on:
(a) whether TEAS 2 supports the decree's accelerated options (uneven-rate methods, double-declining for ม.4(5) non-car assets)
   in v1 or only straight line;
(b) depreciation in the year of disposal — days up to the disposal date (reading of ป.3/2527 ข้อ 3) or none;
(c) day-count denominator: always 365 (RD examples) or actual days in the period/year;
(d) whether the SME accelerated allowances (ม.4 จัตวา-4 ทศ, test: fixed assets ≤ 200M and ≤ 200 employees) are in scope.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-16-1 (item 73): A, straight line only in v1. Reason: scope; the decree allows other methods (พ.ร.ฎ. 145 ม.4).
- D-16-4 (item 76): B, the SME 40% allowance is not automated; manual ภ.ง.ด.50 adjustment. Reason: a tax-only allowance with its own test (พ.ร.ฎ. 145 ม.4 จัตวา).

Still open after round 1: D-16-2 / item 74 and S-16-1 / ผ.70, S-16-2 / ผ.71 (pending evidence); D-16-3 / item 75 (accountant).

**Ham ruling 2026-12-08 round 3 (Sana's recommendation, research-backed):**

- D-16-3 (item 75): A, tax depreciation for a partial holding period = days held ÷ 365 × the annual amount, capped at the annual amount; a full year gives the annual amount even in a 366-day year; the same ÷ 365 applies to a period that spans 29 ก.พ. (the case that was open). Vector V-14: cost 500,000.00, 20%, bought 15 ก.พ. 2571 (2028-02-15), year end 31 ธ.ค. 2571: 321 days (15 in February + 306 for March–December), 100,000 × 321 / 365 = 87,945.205… → 87,945.21. Reason (ADR detail, from the research; the ruling states none): the RD examples divide by 365 in 366-day years (ป.3/2527 ข้อ 3–4); no source states the 29 ก.พ. case, so the ruling extends the same divisor.

- S-16-2 (ผ.71): follows item 75, ÷ 365 also across 29 ก.พ.; its only open point was that case.

Still open in this note: D-16-2 / item 74 and S-16-1 / ผ.70 (pending evidence).

## Implementation consequences
- Asset register: tax class + cap, book method/rate, `tax_rate = min(cap, book_rate)`, `depreciable_base` (car: min(cost,
  1,000,000)), acquisition/ready date, disposal date, exempt-only-use flag, HP instalment schedule.
- Tests: truck 500,000 bought 1 Dec, 20% → 8,493.15 (ป.3/2527); 90-day short period → 24,657.53; book 10% vs cap 20% → tax 10%;
  car 6,775,000 sold after 969,681.78 depreciation → deductible cost 30,318.22; sale of a used car by a VAT registrant at
  100,000 ex VAT → output VAT 7,000 with tax invoice; trailer used only in exempt domestic transport → no VAT.
- Disposal workflow: VAT per tax point, tax invoice, gain/loss on the tax basis (car excess non-deductible), add-back of
  book-over-tax depreciation in ภ.ง.ด.50.
- Spec §6.5 G4: correct the reference "กฎกระทรวง 145" to พ.ร.ฎ. ฉบับ 145; cite ป.3/2527 ข้อ 2-3 and กค 0706/5270.

### Accountant research 2026-12

Research of 2026-12-07/08 on the accountant questions (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08.
Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).
Every row: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md). Ham's open list: [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).
Ham rulings of 2026-12-08 (rounds 1 and 3 in this note) are recorded in the Outcome and the item blocks; other recorded Ham outcomes in this note are unchanged. In the item blocks, a "Ham:" line names the Ham decision point the item touches;
"D-xx answered" means the research answers it, not that Ham has decided. Ham decides in HAM-RULINGS-2026-12.md.

| Item | Maps to | Status |
|---|---|---|
| ข้อ 73 accelerated methods in v1 | D-16-1 | Ham ruling |
| ข้อ 74 depreciation in the year of sale | D-16-2 | pending evidence |
| ข้อ 75 divisor 365 or 366 | D-16-3 | Ham ruling |
| ข้อ 76 SME 40% allowance | D-16-4 | Ham ruling |
| ผ.70 VAT on sale of used asset | S-16-1 | pending evidence |
| ผ.71 tax depreciation cap, proration | S-16-2 | Ham ruling |
| ผ.72 passenger-car cap | S-16-3 | settled |
| ผ.73 instrument is พ.ร.ฎ. 145 | S-16-4 | settled |

#### 73 — Accelerated depreciation methods in v1
- Finding: พ.ร.ฎ. 145 ม.4 วรรคสอง-สาม also allows uneven-rate GAAP methods and double-declining for ม.4(5) non-car assets; the method is fixed unless approved. Starting with straight line is a product-scope proposal; the "over 95%" claim is removed (no survey).
- Primary sources: https://www.rd.go.th/2369.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-16-1 A: straight line only in v1. Earlier: product choice; D-16-1 answered: matches Rec A.

#### 74 — Depreciation in the year of sale
- Finding: ป.3/2527 ข้อ 3 prorates by days held in the period; there is no explicit disposal text. The 151-day example needs the purchase date, sale date and a stated start / end day rule. Proration to the sale date does not conflict with the catch-up rule for late registration (Ham 2026-10-17).
- Primary sources: https://www.rd.go.th/3618.html · https://www.rd.go.th/2369.html
- Status: pending evidence
- Ham: D-16-2 answered: partial. The direction matches Rec A (Weak); no source closes the day-count rule.

#### 75 — Day divisor 365 or 366 for depreciation
- Finding: RD examples for 1 ธ.ค. 2527 and 2539 (both 366-day years) use 31/365 = 8,493.15; the short-period example uses 90/365 = 24,657.53; a full year = 100,000 (500,000 × 20%), never × 366/365. Only a partial period spanning 29 ก.พ. has no direct source. Not urgent.
- Primary sources: https://www.rd.go.th/3618.html · https://www.rd.go.th/828.html · https://www.rd.go.th/2369.html
- Status: Ham ruling (2026-12-08 round 3; research status was pending evidence)
- Ham: ruled 2026-12-08 round 3 (Sana's recommendation) — D-16-3 A: days ÷ 365 capped at the full-year amount, also across 29 ก.พ. (V-14: 87,945.21). Earlier: D-16-3 answered: matches Rec A (365) except the case spanning 29 ก.พ.
- Fact check 2026-12-09 (FC) §1 ข้อ 75: ÷ 365 confirmed (ป.3/2527 ข้อ 3: 31/365; ข้อ 4: 90/365); 15 ก.พ. – 31 ธ.ค. 2571 = 321 days, 100,000 × 321 / 365 = 87,945.21, matching V-14; a full 12-month period uses the annual rate of the method the business uses under the tax cap ([ป.3/2527](https://www.rd.go.th/3618.html) · [พ.ร.ฎ. 145 ม.4](https://www.rd.go.th/2369.html)). Agrees with the ruling.

#### 76 — SME accelerated wear allowance (40%)
- Finding: ม.4 จัตวา-ฉ give a tax-only initial allowance (40% for machinery, equipment and computers, 25% for factory buildings, per MA ข้อ 76; RC confirms 40% / 25% by asset class) to taxpayers with fixed assets (excluding land) up to 200M and up to 200 employees (thresholds fixed assets ≤ 200M / employees ≤ 200 per MA and the question text; RC asks to verify eligibility); the test differs from the CIT SME test. Book depreciation stays straight line; the allowance is an ภ.ง.ด.50 adjustment. Whether TEAS 2 automates it is scope.
- Primary sources: https://www.rd.go.th/2369.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-16-4 B: not automated in v1; manual ภ.ง.ด.50 adjustment. Earlier: D-16-4 answered: partial. Matches Rec B (manual adjustment); the own source pass the Rec asked for is now done by RC / MA.

#### ผ.70 — VAT on sale of a registrant's used asset
- Finding: Taxable sale at 7% on the price (market value if unreasonably low, ม.79/3) with a full tax invoice; no VAT for assets used solely in an exempt activity (กค 0702/พ./4939); assets held at deregistration are a deemed sale (กค 0706/5270). Exempt or mixed-use assets need a case check.
- Primary sources: https://www.rd.go.th/5205.html · https://www.rd.go.th/43190.html · https://www.rd.go.th/31905.html · https://www.rd.go.th/23883.html
- Status: pending evidence
- Ham: none.

#### ผ.71 — Tax depreciation cap and day proration
- Finding: Tax depreciation = lower of the พ.ร.ฎ. 145 cap and the book rate (ป.3/2527 ข้อ 2); 500,000 × 20% × 31/365 = 8,493.15; 90/365 for a short period; at least 1 baht; hire purchase limited to instalments due. The 29 ก.พ.-spanning partial period remains open.
- Primary sources: https://www.rd.go.th/3618.html · https://www.rd.go.th/2369.html · https://www.rd.go.th/828.html
- Status: Ham ruling (2026-12-08 round 3; research status was pending evidence)
- Ham: ruled 2026-12-08 round 3 (Sana's recommendation) — follows item 75: ÷ 365 also across 29 ก.พ. (V-14); the 29 ก.พ. case was this row's only open point. Earlier: none.

#### ผ.72 — Passenger-car cap of 1,000,000
- Finding: Depreciable cost of a passenger car is capped at 1,000,000 (พ.ร.ฎ. 145 ม.5), car-rental excepted. Selling a car above 1M: deductible cost = 1,000,000 − depreciation taken (กค 0706/5270). The old 500,000 in ป.3/2527 is superseded.
- Primary sources: https://www.rd.go.th/2369.html · https://www.rd.go.th/31905.html
- Status: settled
- Ham: none.

#### ผ.73 — Instrument is พ.ร.ฎ. 145, not a ministerial regulation
- Finding: The instrument is พ.ร.ฎ. (ฉบับที่ 145) พ.ศ. 2527. Correct SP0 §6.5 G4, which says "กฎกระทรวง 145".
- Primary sources: https://www.rd.go.th/2369.html
- Status: settled
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/assets.ts:33-50` — today monthly depreciation, days / days-in-month → research: days / 365 capped at the full-year amount; partial period spanning 29 ก.พ. open (ข้อ 75, ผ.71).
- Round 3 (2026-12-08; mock not changed): the 29 ก.พ. case is ruled — days ÷ 365 also across it (ข้อ 75, V-14: 100,000 × 321 / 365 = 87,945.21); the mock's monthly days / days-in-month proration differs from the rule for any partial period.
- `frontend/src/mocks/engine/assets.ts:38` — today the disposal month is prorated to the sale day → research: same direction, day-count rule unproven (ข้อ 74).
- `frontend/src/mocks/engine/assets.ts` — straight line only → research: same for v1 (ข้อ 73, 76).
- `docs/specs/SP0-charter.md` §6.5 G4 — fix the "กฎกระทรวง 145" reference (ผ.73).
