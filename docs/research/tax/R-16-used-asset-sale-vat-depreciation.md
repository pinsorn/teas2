# R-16: Selling a used fixed asset — VAT and tax-invoice duty; tax depreciation (ม.65 ทวิ(2), พ.ร.ฎ. 145) and first-period proration

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.5 G4 | 2026-10-14 |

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

## Implementation consequences
- Asset register: tax class + cap, book method/rate, `tax_rate = min(cap, book_rate)`, `depreciable_base` (car: min(cost,
  1,000,000)), acquisition/ready date, disposal date, exempt-only-use flag, HP instalment schedule.
- Tests: truck 500,000 bought 1 Dec, 20% → 8,493.15 (ป.3/2527); 90-day short period → 24,657.53; book 10% vs cap 20% → tax 10%;
  car 6,775,000 sold after 969,681.78 depreciation → deductible cost 30,318.22; sale of a used car by a VAT registrant at
  100,000 ex VAT → output VAT 7,000 with tax invoice; trailer used only in exempt domestic transport → no VAT.
- Disposal workflow: VAT per tax point, tax invoice, gain/loss on the tax basis (car excess non-deductible), add-back of
  book-over-tax depreciation in ภ.ง.ด.50.
- Spec §6.5 G4: correct the reference "กฎกระทรวง 145" to พ.ร.ฎ. ฉบับ 145; cite ป.3/2527 ข้อ 2-3 and กค 0706/5270.
