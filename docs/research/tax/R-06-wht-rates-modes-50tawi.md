# R-06: WHT — rates for companies vs individuals, payer modes (gross-up once vs every time), ภ.ง.ด.1/2/3/53 routing, 50 ทวิ incl. "ลำดับที่ ในแบบ", e-WHT, deadlines

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 23, ผ.26 | SP0 §6.2 I7 | 2026-10-14 |

## Question
Domestic withholding tax: rates by income type for company vs individual payees, the payer modes on the certificate
(หัก ณ ที่จ่าย / ออกให้ตลอดไป / ออกให้ครั้งเดียว / อื่น ๆ) and how each is computed, routing to ภ.ง.ด.1/2/3/53, required
contents of the 50 ทวิ certificate including the "ลำดับที่ ... ในแบบ" box, the 2026 e-WHT reduced rate, and filing / issue
deadlines. Answers: `raw/B3/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Rate table from กฎกระทรวง 144 ข้อ 2 + ท.ป.4/2528: rent 5%, professions / hire of work / services / 40(2)-(3) to companies 3%, advertising 2%, transport and non-life premium 1%, prizes 5%, foundations/associations 10%. Most categories bind **juristic payers only**. 40(2)/(3) to **individuals left open**. **e-WHT 1% for payments 1 Jan 2569 – 31 Dec 2570 under กฎกระทรวง 402** (gazette 9 Oct 2569, retroactive); payer order ท.ป.4 not yet amended. 1,000-baht threshold per contract. Gross-up: ตลอดไป = N·r/(100−r); ครั้งเดียว = add first-round tax once — **"no primary text found", Low**. Routing: payee type decides 3 vs 53; ภ.ง.ด.3ก/1ก พิเศษ are ม.58(1) government forms. 50 ทวิ fields incl. 7 return checkboxes; form base cited as **ประกาศ ฉบับ 100** (+121, 146). Deadlines 7th / 15th online (MoF ฉบับ 7 window to 31 Jan 2570). ป.96/2543 dated "28 มี.ค. 2543". | ประมวลรัษฎากร ม.3 เตรส, 40, 50, 50 ทวิ, 52, 58; กฎกระทรวง 144, 402; ท.ป.4/2528; ประกาศอธิบดี 100/121/146, 451, 457/459; MoF 2544 notice, ฉบับ 7/9 | High (rates, routing); Medium (e-WHT retro); Low (once formula) |
| Codex | Same rate matrix; **40(2) to individuals → ม.50(1) progressive, ภ.ง.ด.1**; 40(3) to individuals → ม.50(2) PIT scale, ภ.ง.ด.2; interest to individuals "generally 15%". e-WHT 1% via **กฎกระทรวง 402** (1 Jan 2569 – 31 Dec 2570), ท.ป.4 amendment not located; ordinary bank transfer / e-filing is not e-WHT. Modes: recipient bears; payer bears fixed amount A once; payer guarantees net N → G = N/(1−r) — "derivation", anchored on ม.39 and **ป.96/2543 ข้อ 1(7)-(8)**. 50 ทวิ under **ประกาศ ฉบับ 62** (payments from 1 Jul 2539); "ลำดับที่" = row in the return attachment, not the certificate serial. Deadlines 7th / 15th; window to 31 Jan 2570 (cites ฉบับ 8). ป.96/2543 dated 7 Feb 2543. | ม.3 เตรส, 3 ปัณรส, 39, 40, 50, 50 ทวิ, 52, 58-59; กฎกระทรวง 144, 364, 402; ท.ป.4/2528; ประกาศ 62; ป.96/2543; MoF ฉบับ 8 | Medium overall; High for framework |
| Gemini (Ham, Gemini app) | Same matrix plus individual 40(2) → ภ.ง.ด.1, 40(3)/(4) → ภ.ง.ด.2 (interest 15%), dividends 10%; rent/professions/hire of work/advertising also withheld **"when paid by an individual or any other payer"**. e-WHT 1% for 2569-2570 based on **กฎกระทรวง 389 + Cabinet news ปชส.14/2569** (no MR 402); e-WHT **relieves the SME from ภ.ง.ด.3/53 and paper 50 ทวิ**. Modes per **ป.7/2528 ข้อ 2-3** ("31 May 1985"): ตลอดไป A/(1−r); ครั้งเดียว base A(1+r), WHT A(1+r)r, payee bears A·r² (10,300 / 309 / 9,991); quotes ป.7/2528 wording. 50 ทวิ under ประกาศ 62 ("effective 1 Apr 1996") + 100/131/146; three copies incl. payer's สำเนาคู่ฉบับ; quotes the "ลำดับที่" footnote. Same-day consolidated certificate (ป.91/2542). ท.ป.266/2559 "effective 1 Oct 2016". Deadlines 7th / 15th, window attributed to "ฉบับ 6, 7, 9". | ม.3 เตรส, 39, 40, 50, 50 ทวิ, 52, 59, 65 ตรี; กฎกระทรวง 144/389; ท.ป.4/2528; ป.7/2528; ป.91/2542; ประกาศ 62/100/131/146/451; RD news 14/2569 | High |

## Agreement
**Partial.** All three agree: ordinary rates 5% rent and prizes, 3% professions / hire of work / services / 40(2)-(3) to
companies, 2% advertising, 1% transport and non-life premium, 10% to income-earning foundations/associations; rates on the
amount before VAT; the 1,000-baht threshold is per contract (ท.ป.4 ข้อ 12/7); payee type decides ภ.ง.ด.3 (individual) vs
ภ.ง.ด.53 (juristic); 50 ทวิ issued at once for ม.3 เตรส and ม.50(2)-(4), by 15 Feb or within 1 month of leaving for ม.50(1);
returns due 7 days after month-end, 15 days if filed online; a 1% e-WHT rate applies to qualifying 2569 payments. They differ on:

1. **Legal basis of the 2569-2570 e-WHT 1% (legal basis).** Claude/Codex: กฎกระทรวง 402. Gemini: MR 389 + Cabinet news only.
   Spot check: MR 402 is in the Gazette (143/63 ก, 9 Oct 2569), payments "ตั้งแต่วันที่ ๑ มกราคม พ.ศ. ๒๕๖๙ ถึงวันที่ ๓๑ ธันวาคม พ.ศ. ๒๕๗๐".
   **Claude/Codex right; Gemini's citation is stale** (MR 389 ended 31 Dec 2568) and the news item is secondary.
   ท.ป.4/2528 (RD page updated 25 Jun 2026) still ends its 1% windows "31 ธันวาคม พ.ศ. 2568" — **Claude/Codex right that the
   payer-order amendment is pending**.
2. **Scope of e-WHT 1% (conditions).** MR 402 (ก)-(ช): 40(2) and 40(3) only to companies; 40(5)(ก) rent, 40(6)-(7), prizes,
   resident performers, hire of work / promotion / advertising / other services to individuals or companies; foundations and
   associations excluded; ship charter excluded. Claude's list matches; Gemini's "all 5%/3%/2% ม.3 เตรส rates" overstates (40(2)
   and 40(3) to individuals are not covered). Gemini's claim that e-WHT removes the ภ.ง.ด.3/53 and 50 ทวิ duty is **unverified**:
   กฎกระทรวง 364 ข้อ 5 only says the bank issues electronic evidence to payer and payee; no waiver notice was opened.
3. **Gross-up "once" vs "every time" (rates/method + legal basis).** Claude: no primary source, once-formula Low. Codex: fixed
   amount A added once; guaranteed-net N/(1−r); anchors ป.96/2543 ข้อ 1(7)-(8). Gemini: ป.7/2528 ข้อ 2-3 with closed forms.
   Spot check: ป.7/2528 ข้อ 2 — payer bears all tax, add and recompute "จนกว่าจะไม่มีเงินค่าภาษีเงินได้"; ข้อ 3 — payer bears
   "เป็นจำนวนเงินที่แน่นอน" (fixed amount), any further tax borne by the payee; ข้อ 4 extends both to all ม.40 income.
   ป.96/2543 ตัวอย่างที่ 6 labels the fixed-amount case "(ออกภาษีให้ครั้งเดียว)": first-round tax 8,800 added once, tax
   recomputed (9,680), no further round. **Primary anchor exists — Claude wrong that none was found; Gemini right on the source
   but its quoted ป.7/2528 sentence ("...เพียงครั้งเดียว แล้วนำจำนวนภาษี...") does not appear in the order — fabricated quote;
   date wrong (order signed 6 มี.ค. 2528, not 31 May 1985).** The closed forms N/(1−r) and A(1+r)r are correct flat-rate
   derivations of the orders, not text in them. Codex's "fixed A" is the general case; Claude/Gemini's A = first-round tax is
   the usual instance (10,300 base / 309 tax / payee nets 9,991) — this reconciles the 9,991 figure Claude could not.
4. **40(2) / 40(3) / 40(4) paid to individuals (rates + routing).** Claude: open. Codex/Gemini: 40(2) → ม.50(1) progressive,
   ภ.ง.ด.1; 40(3)/(4) → ม.50(2), ภ.ง.ด.2. Spot check: ท.ป.4 ข้อ 3/1 binds payers of 40(2) only to company and
   foundation payees; ม.50(2) — 40(3),(4) "ให้คำนวณหักตามอัตราภาษีเงินได้" except listed 15%/10% cases. **Codex/Gemini right.**
   The "interest to individuals generally 15%" claim (Codex/Gemini) rests on ม.50(2)(ข) → ม.48(3)(ก) and (ค); which interest
   falls there was not checked — **unverified**; ม.50(2)(ง): a non-juristic payer of interest to a resident need not withhold.
5. **Who must withhold (conditions).** Gemini: rent, professions, hire of work and advertising also when an individual pays.
   Spot check: ท.ป.4 ข้อ 6, 7, 8, 10, 12/1 open with "ให้บริษัทหรือห้างหุ้นส่วนนิติบุคคล หรือนิติบุคคลอื่น"; only ข้อ 9
   (prizes, performers) starts "ให้บุคคล บริษัท ...". **Claude right; Gemini wrong.**
6. **Annual forms.** Claude: ภ.ง.ด.3ก and 1ก พิเศษ are ม.58(1) government-payer forms; a private payer's annual duty is
   ภ.ง.ด.1ก / 2ก. Spot check: ม.58(2) covers 40(1),(2),(4) for payers under ม.50. **Claude right**; others silent.
7. **50 ทวิ legal basis and copies.** Claude: ประกาศ ฉบับ 100 (+121, 146), two copies. Codex/Gemini: ฉบับ 62 as amended.
   Spot check: ฉบับ 62 "กำหนดแบบหนังสือรับรองการหักภาษี ณ ที่จ่าย" applies to payments from 1 Jul 2539, amended by
   ฉบับ 100 (from 1 Jan 2545), 121, 131, 146. **Codex right; Claude names an amendment as the base; Gemini's "effective
   1 April 1996" wrong.** ม.50 ทวิ requires "สองฉบับมีข้อความตรงกัน"; the RD guide adds a payer-kept สำเนาคู่ฉบับ
   ("ฉบับที่ 3"). Gemini's third copy is RD guidance, not statute.
8. **"ลำดับที่ ... ในแบบ" box.** All three: the payee's row number in the filed return plus one of seven checkboxes. Spot check:
   form footnote "สอบยันกันได้ระหว่างลำดับที่ตามหนังสือรับรองฯ กับแบบยื่นรายการภาษีหักที่จ่าย" (Gemini's
   quote is verbatim). Checkboxes: 1ก, 1ก พิเศษ, 2, 3, 2ก, 3ก, 53 — **no box for monthly ภ.ง.ด.1** (Gemini right that employee
   certificates tick ภ.ง.ด.1ก). How to number when a payment is voided before filing is not addressed by any source.
9. **Dates and minor citations.** ป.96/2543 is signed **7 ก.พ. 2543** (Codex right; Claude gives its Gazette date "28 มี.ค. 2543,
   ร.จ. 117/25 ง", not the order date — not checked; Gemini "7 June 2000" wrong).
   ท.ป.266/2559 (ข้อ 12/7) applies to payments from **6 ส.ค. 2559** (Gemini "1 Oct 2016" wrong). The online window
   1 Feb 2567 – 31 Jan 2570 was inserted into ฉบับ 7 by ฉบับ 8 (effective 19 Mar 2567); Gemini's "ฉบับ 6, 7, 9" misattributes it.
10. **Gemini-only claims, not verified:** same-day consolidated certificate (ป.91/2542); ม.65 ตรี deductibility of borne WHT;
    "no withholding under ม.50(1)/(2) if annual tax < 1,000" (statement in its R-06 text, no source opened).

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text; Gazette PDFs with broken Thai text layers (MR 402, MR 364, MoF
ฉบับ 7/9, 50 ทวิ form) rendered to images and read visually. Law stated as of 2026-10-14. gemini.md URLs unwrapped from
`google.com/search?q=`.

- **กฎกระทรวง ฉบับที่ 402 (พ.ศ. 2569)**, กระทรวงการคลัง, signed 1 Oct 2569, ราชกิจจานุเบกษา 143/63 ก, 9 Oct 2569,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf — replaces (17/5) of กฎกระทรวง 144 ข้อ 2: rate
  "ร้อยละ ๑.๐" for payments 1 Jan 2569 – 31 Dec 2570 remitted via ม.3 ปัณรส; items (ก)-(ช) as in Agreement 2.
  Confirms Claude/Codex.
- **คำสั่งกรมสรรพากร ที่ ท.ป.4/2528** (26 Sep 2528, as amended; RD page updated 25 Jun 2026), https://www.rd.go.th/3479.html —
  ข้อ 3/1: 40(2) payer rule names only company and foundation payees; ข้อ 12/7: "ตามสัญญารายหนึ่งๆ มีจำนวนตั้งแต่หนึ่งพันบาทขึ้นไป";
  ข้อ 13: remit "ภายในเจ็ดวันนับแต่วันสิ้นเดือนของเดือนที่จ่ายเงินได้พึงประเมิน"; 1% windows end 31 Dec 2568.
- **คำสั่งกรมสรรพากร ที่ ป.7/2528**, signed 6 Mar 2528, https://www.rd.go.th/3616.html — ข้อ 2 (iterate until no tax),
  ข้อ 3 (fixed amount, payee bears the rest), ข้อ 4 (all ม.40 income). Confirms the mode semantics; Gemini's quote not found.
- **คำสั่งกรมสรรพากร ที่ ป.96/2543**, signed 7 Feb 2543, https://www.rd.go.th/3558.html — ข้อ 1(7) payer bears all tax
  "จนกว่าจะไม่มีเงินค่าภาษีที่นายจ้างต้องออกแทนให้อีก"; ข้อ 1(8) fixed amount; ตัวอย่างที่ 6 "(ออกภาษีให้ครั้งเดียว)".
- **ประมวลรัษฎากร ม.50, 50 ทวิ, 52, 58**, https://www.rd.go.th/5937.html — ม.50 ทวิ(1) "ให้ออกในทันทีทุกครั้งที่มีการหักภาษี ณ ที่จ่าย";
  ม.50(2) 40(3)/(4) at the PIT scale; ม.58(2) annual return for 40(1),(2),(4).
- **ประกาศอธิบดีฯ เกี่ยวกับภาษีเงินได้ (ฉบับที่ 62)**, payments from 1 Jul 2539, https://www.rd.go.th/3171.html; (ฉบับที่ 100),
  from 1 Jan 2545, https://www.rd.go.th/2914.html — two copies with the "ฉบับที่ 1 / ฉบับที่ 2" legends.
- **แบบหนังสือรับรองการหักภาษี ณ ที่จ่าย ตามมาตรา 50 ทวิ** (RD form file dated 8 Nov 2556),
  https://www.rd.go.th/fileadmin/tax_pdf/withhold/approve_wh3_081156.pdf — "ลำดับที่" box, 7 return checkboxes, income rows 1-6,
  payer row "(1) หัก ณ ที่จ่าย (2) ออกให้ตลอดไป (3) ออกให้ครั้งเดียว (4) อื่น ๆ"; RD guide
  https://www.rd.go.th/fileadmin/images/image_law/images/guide100248.pdf p.1 — สำเนาคู่ฉบับ "ฉบับที่ 3".
- **ประกาศกระทรวงการคลัง การขยายกำหนดเวลา ... ผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ 7)** (consolidated with ฉบับ 8, effective
  19 Mar 2567), รมว.คลัง, https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf — returns due
  "๑ กุมภาพันธ์ พ.ศ. ๒๕๖๗ ถึงวันที่ ๓๑ มกราคม พ.ศ. ๒๕๗๐"; ข้อ 1.3 ภ.ง.ด.1/2/3/53 to 15 days; ข้อ 1.5 ภ.ง.ด.2ก/3ก to 8 Feb.
- **กฎกระทรวง ฉบับที่ 364 (พ.ศ. 2563)**, gazette 137/44 ก, 19 Jun 2563,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr364.pdf — ข้อ 3 e-remittance via bank; ข้อ 5 bank issues
  electronic evidence to payer and payee. Does not itself waive returns or certificates.
- **ข่าวกรมสรรพากร ปชส.14/2569**, 16 Jun 2569, https://www.rd.go.th/fileadmin/user_upload/news/2569thai/news14_2569.pdf —
  Cabinet approval of the 2-year extension; secondary to MR 402.

## Outcome
**Partial → Ham.** Settled by the sources:

- Rates (กฎกระทรวง 144 ข้อ 2 / ท.ป.4/2528): rent 5%; professions, hire of work, other services, promotion rewards 3%;
  advertising 2%; transport and non-life premium 1%; prizes 5%; 40(2) and 40(3) to a company 3%; income-earning
  foundation/association 10%; rate on the pre-VAT amount; withhold only if the contract total is ≥ 1,000 baht.
- Payers: rent, professions, hire of work, advertising, services, 40(2)/(3) duties bind juristic payers; prizes/performers bind any
  payer. 40(2) to an individual = ม.50(1) progressive (ภ.ง.ด.1); 40(3)/(4) to an individual = ม.50(2) (ภ.ง.ด.2).
- Routing: individual payee 40(5)-(8) → ภ.ง.ด.3; juristic payee → ภ.ง.ด.53; private payer annuals = ภ.ง.ด.1ก (40(1),(2)) and
  ภ.ง.ด.2ก (40(4)); ภ.ง.ด.3ก / 1ก พิเศษ are not SME forms.
- e-WHT: 1% for MR 402 categories, payments 1 Jan 2569 – 31 Dec 2570, only when remitted via the ม.3 ปัณรส bank channel.
- Modes: ตลอดไป = payer bears all tax, iterate to convergence (flat rate: G = N/(1−r)); ครั้งเดียว = payer adds a fixed borne
  amount once and the payee bears any further tax.
- 50 ทวิ: ฉบับ 62 form; two identical copies to the payee plus payer's copy; "ลำดับที่" = row in the return; 7 checkboxes.
- Deadlines: 7th of next month paper, 15th online (returns due up to 31 Jan 2570); 50 ทวิ at once (non-payroll).

Ham must rule on:
(a) the ครั้งเดียว amount — always the first-round tax (A = B·r, the usual practice) or a user-entered fixed amount (Codex);
(b) treatment of Jan–Oct 2569 payments already withheld at normal rates through e-WHT now that MR 402 is retroactive
   (refund/correction vs leave), and whether to apply 1% before ท.ป.4/2528 is amended;
(c) whether e-WHT transactions skip ภ.ง.ด.3/53 lines and 50 ทวิ issuance (Gemini) — needs an RD notice before adoption;
(d) the individual-interest rate set (15% under ม.48(3) cases vs PIT scale) — out of SME core; confirm scope.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-06-1 (item 17) and payer-borne tax: B; for domestic WHT the mode ("once" or "in full") is chosen per contract every time, with no silent default mode; under "once" A is a user-entered fixed amount defaulted to the first-round tax. Reason: ป.7/2528 ข้อ 3; ป.96/2543 ตัวอย่าง 6. Foreign payments use "in full" only (R-07, R-19).
- D-06-4 (item 20): research replaces Rec B; a successful e-WHT remittance gets no ภ.ง.ด.3/53 line and no 50 ทวิ; an ordinary transfer or a failed e-WHT keeps the normal flow. Reason: listing it again is a duplicate filing (กฎกระทรวง 402; ม.3 ปัณรส).
- D-06-5 (item 21): B, interest to individuals out of v1, manual. Reason: the general 15% case holds only with conditions (ม.50).
- P-09 (item 26): keep as built. Reason: the law sets no tolerance.
- Item 77: opening VAT / WHT payables are cleared by direct payment with evidence; no back-filing inside the program. Reason: no statute prescribes a program step (RC / MA ข้อ 77).

Still open after round 1: D-06-2 (item 18) and D-06-3 (item 19), Round 2 candidates; P-08 and P-11 (items 24, 25, Round 2 candidates); items 23 and ผ.26 (pending evidence).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-06-2 (item 18): A without the "order pending" note; 1% for payments 1 ม.ค. 2569 to 31 ธ.ค. 2570 remitted through the ม.3 ปัณรส bank channel only, as effective-dated rows with an e-WHT flag. Reason: กฎกระทรวง 402; ท.ป.371/2569 is in force.
- D-06-3 (item 19): the flag-only Rec; no automatic recalculation; keep the amounts withheld and remitted and flag candidates; the payee credits under ม.60 or claims a refund under ม.63; the payer's correction of an over-remittance is kept apart. Reason: no RD guidance prescribes a correction (กค 0811/07926).
- P-08 (item 24): the interim refusal is reversed; an offset counts as a payment, so WHT applies; netting is allowed together with WHT. Reason: ม.50; ป.73/2541. ADR-0012.
- P-11 (item 25): the interim default is reversed; an advance to a vendor that is consideration is withheld at payment; a refundable deposit is not. Reason: ป.73/2541 ข้อ 1. ADR-0012.

Still open in this note: items 23 and ผ.26 (pending evidence).

## Implementation consequences
- Rate table keyed by (income type, payee class, payer class, payment date, e-WHT flag) with effective_from/to; MR 402 rows
  2026-01-01..2027-12-31; never 1% for foundations/associations, 40(4), or 40(2)/(3) to individuals.
- Mode enum on each payment: WITHHOLD / BEAR_ALL / BEAR_ONCE(amount) / OTHER; tests: B = 10,000, r = 3% → 300 / 9,700;
  ตลอดไป 10,309.28 / 309.28; ครั้งเดียว 10,300 / 309 / payee nets 9,991.
- Routing tests: individual 40(2) commission → ภ.ง.ด.1, not ภ.ง.ด.3; company rent → ภ.ง.ด.53; individual payer of rent → no WHT.
- 50 ทวิ: stable per-return row number assigned before filing; checkbox from return type; no "ภ.ง.ด.1" box.
- Due-date table as data (7th / 15th, holiday roll); the 15th rule expires with returns due 31 Jan 2570.
- Spec §6.2 I7: add the payer-class predicate and the e-WHT flag.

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
| 17 | D-06-1 · R-06 | Ham ruling |
| 18 | D-06-2 · R-06 | Ham ruling |
| 19 | D-06-3 · R-06 | Ham ruling |
| 20 | D-06-4 · R-06 | Ham ruling |
| 21 | D-06-5 · R-06 | Ham ruling |
| 22 | none · R-06 | settled — mock differs |
| 23 | none · R-06 | pending evidence |
| 24 | P-08 · R-06 | Ham ruling |
| 25 | P-11 · R-06 | Ham ruling |
| 26 | P-09 · R-06 | Ham ruling |
| ผ.21 | S-06-1 · R-06 | settled |
| ผ.22 | S-06-2 · R-06 | settled |
| ผ.23 | S-06-3 · R-06 | settled — mock differs |
| ผ.24 | S-06-4 · R-06 | settled — mock differs |
| ผ.25 | S-06-5 · R-06 | settled — mock differs |
| ผ.26 | S-06-6 · R-06 | pending evidence |
| 77 | none · R-06 (also R-12) | Ham ruling |

#### 17 — ออกภาษีให้ครั้งเดียว จำนวนที่ออก
- Finding: "ครั้งเดียว" = บวกจำนวนคงที่ A เข้าฐานหนึ่งครั้ง ผู้รับรับส่วนที่เหลือ. A = ภาษีรอบแรก, B = 10,000, r = 3% → ฐาน 10,300, ภาษี 309, ผู้รับสุทธิ 9,991. "ตลอดไป" (in full) = N/(1−r): 10,000 → 10,309.28, ภาษี 309.28. อธิบายทั้งสองสูตรให้ Ham เลือกค่าเริ่มต้นของช่อง A; ไม่เลือกแทน. STATUS ยังรอ Ham เรื่องสูตร gross-up-once.
- Primary sources: https://www.rd.go.th/3616.html (ป.7/2528); https://www.rd.go.th/3558.html (ป.96/2543); https://www.rd.go.th/3479.html (ท.ป.4/2528)
- Status: Ham ruling (2026-12-08; research status was product choice)
- Mock: frontend/src/mocks/engine/wht.ts — today `grossup_once` = round(B×(1+r)) (เฉพาะกรณี A = ภาษีรอบแรก) → research: A เป็นช่องกำหนดได้; ค่าเริ่มต้นเป็นของ Ham
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-06-1 B: the payer-borne mode (once / in full) is chosen per contract every time, no silent default mode; under "once" A is user-entered, defaulted to the first-round tax. Earlier: D-06-1 answered: partial (law settles the "once" meaning; Rec B "field defaulted to first-round tax" stays Ham's choice)

#### 18 — ใช้ 1% ผ่านธนาคารทันทีหรือไม่
- Finding: กฎกระทรวง 402 ให้หัก 1% กับการจ่าย 1 ม.ค. 2569 ถึง 31 ธ.ค. 2570 ผ่านช่องทางธนาคาร ม.3 ปัณรส เท่านั้น; ท.ป.371/2569 แก้ ท.ป.4/2528 (เปิดอ่านแล้ว 2026-12-08: สั่ง 17 พ.ย. 2569 ใช้บังคับ 1 ม.ค. 2569 อัตรา 1.0% เมื่อนำส่งด้วยวิธีตาม ม.3 ปัณรส สำหรับเงินได้ที่จ่ายถึง 31 ธ.ค. 2570; ดู DECISIONS D-06-2). ต้องมีแฟลก e-WHT + ขอบเขตประเภทเงินได้.
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf; https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp371A.pdf; https://www.rd.go.th/5951.html (ม.3 ปัณรส); https://www.rd.go.th/3479.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today ไม่มีแฟลก e-WHT, ไม่มี 1% → research: อัตรา 1% เมื่อจ่ายผ่านช่องทางธนาคาร ภายในช่วงวันที่
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-06-2 A without the "order pending" note: 1% to 31 ธ.ค. 2570 through the ม.3 ปัณรส bank channel only (ท.ป.371/2569). Earlier: D-06-2 answered: matches Rec A

#### 19 — แก้รายการ ม.ค.-ต.ค. 2569 ที่หักปกติ
- Finding: ห้ามคำนวณใหม่อัตโนมัติ; เก็บยอดที่หักและนำส่งจริง; แสดงแฟลกรายการที่เข้าข่ายให้ตัดสินใจ. MA ล้าสมัยข้อนี้. ตัวเลขประกอบ: 100,000 หัก 3,000 vs 1,000 ต่างกัน 2,000.
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf; https://www.rd.go.th/5937.html (ม.50, 52)
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Mock: — (ไม่มีพฤติกรรมเทียบเท่า)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-06-3 flag-only Rec: no automatic recalculation; the payee credits under ม.60 or claims under ม.63; the payer's correction of an over-remittance is kept apart. Earlier: D-06-3 answered: matches Rec (flag only, no auto-recalculate button)

#### 20 — หัก 1% ผ่านธนาคาร ยังลง ภ.ง.ด.3/53 และ 50 ทวิ
- Finding: เมื่อนำส่งผ่าน e-WHT สำเร็จ ไม่ต้องลงบรรทัด ภ.ง.ด.3/53 และไม่ออก 50 ทวิ; การลงซ้ำ = ยื่นซ้ำ (duplicate filing ไม่ใช่ "ผิดกฎหมาย" แต่ต้องแก้). Only for a successful e-WHT remittance; an ordinary transfer or an unsuccessful item keeps the normal ภ.ง.ด.3/53 + 50 ทวิ flow (RC). กฎกระทรวง 402 scope per item 18.
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf; https://www.rd.go.th/5951.html; https://www.rd.go.th/5937.html; ประกาศอธิบดีฯ ภาษีเงินได้ (ฉบับที่ 20) ข้อ 5 วรรคสี่ https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgg20.pdf (opened 2026-12-09: the bank's e-receipt is the WHT evidence and the 50 ทวิ is exempted)
- Status: Ham ruling (2026-12-08; research status was settled — mock differs)
- Mock: frontend/src/mocks/engine/wht.ts; frontend/src/mocks/engine/wht-certificates.ts; frontend/src/mocks/engine/filings/pnd-wht.ts — today ลงบรรทัดและออก 50 ทวิ ตามปกติ → research: ข้ามบรรทัด/ไม่ออก 50 ทวิ เมื่อ e-WHT สำเร็จ
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-06-4: a successful e-WHT remittance gets no ภ.ง.ด.3/53 line and no 50 ทวิ; an ordinary transfer or a failed e-WHT keeps the normal flow. Earlier: D-06-4 answered: reverses Rec B ("file as usual")

#### 21 — ดอกเบี้ยที่จ่ายให้บุคคลธรรมดา
- Finding: กรณีทั่วไป 15% แบบ ภ.ง.ด.2 (10,000 → 1,500) ยืนยันแบบมีเงื่อนไข; ดอกเบี้ยบางประเภทยกเว้น/อัตราอื่น. ขอบเขต v1 ตาม D-06-5 เป็นทางเลือกผลิตภัณฑ์.
- Primary sources: https://www.rd.go.th/5937.html; https://www.rd.go.th/3479.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today INT-IND 15% ภ.ง.ด.2 → research: ตรงกรณีทั่วไป; ประเภทยกเว้นอยู่นอก v1 ถ้า Rec B
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-06-5 B: interest to individuals out of v1, manual. Earlier: D-06-5 answered: partial (general 15% confirmed; v1 scope per Rec B remains Ham's)

#### 22 — ตารางประเภทเงินได้และอัตรา
- Finding: ตารางต้องแก้ตามอัตราและแบบที่ยืนยัน (ผ.21–22): ผูกผู้จ่ายนิติบุคคลกับบางประเภท; ม.40(2) บุคคลธรรมดา → ภ.ง.ด.1; เพิ่มเงื่อนไขขอบเขตต่อแถว. ถ้อยคำเฉพาะแถวดู RC ข้อ 22.
- Primary sources: https://www.rd.go.th/3479.html; https://www.rd.go.th/5937.html
- Status: settled — mock differs
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today 16 types, ไม่มีเงื่อนไขผู้จ่าย → research: ตารางมีเงื่อนไขผู้จ่าย/ขอบเขต
- Ham: none

#### 23 — ช่องลำดับที่และเล่มที่ใน 50 ทวิ
- Finding: ยังไม่มีหลักฐานว่าเว้นว่าง ลำดับที่/เล่มที่ ได้ตามกฎหมาย; ผ.26 ว่าลำดับที่ = ลำดับในแบบ ภ.ง.ด. ซึ่งรู้หลังออก. ออกแบบเลขเอกสารผูกข้อ 45/53.
- Primary sources: https://www.rd.go.th/3171.html (ประกาศ 62)
- Status: pending evidence
- Mock: frontend/src/kit/paper/WhtCertificatePaper.tsx:104 — today เว้นว่างลำดับที่ → research: ยังไม่ยืนยันว่ายอมรับ
- Ham: none

#### 24 — หักกลบหรือตัดเงินล่วงหน้ากับใบแจ้งหนี้
- Finding: การหักกลบถือเป็นการจ่าย จึงต้องหัก ณ ที่จ่ายตามปกติ; P-08 ที่ปฏิเสธการหักกลบ/ตัดล่วงหน้าของบิลที่มี WHT ไม่ตรง.
- Primary sources: https://www.rd.go.th/5937.html (ม.50); https://www.rd.go.th/3580.html (ป.73/2541)
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Mock: frontend/src/mocks/engine/settlement-records.ts:160 — today refuses netting → research: อนุญาต พร้อมหัก WHT
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — P-08 reversed: an offset counts as a payment, so WHT applies; netting is allowed together with WHT (ADR-0012). Earlier: interim item answered (P-08)

#### 25 — มัดจำ/เงินล่วงหน้าผู้ขายต้องหักหรือไม่
- Finding: ป.73/2541 ข้อ 1: เงินล่วงหน้าที่เป็นค่าตอบแทน → หักตอนจ่าย (20,000 × 3% = 600); มัดจำที่คืนได้ → ไม่หัก; ตรวจตามสัญญา.
- Primary sources: https://www.rd.go.th/3580.html; https://www.rd.go.th/5937.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Mock: frontend/src/mocks/engine/settlement-records.ts — today prepayment PV ไม่ลง WHT → research: หักเมื่อเป็นค่าตอบแทน
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — P-11 reversed: an advance that is consideration is withheld at payment; a refundable deposit is not (ADR-0012). Earlier: interim item answered (P-11)

#### 26 — วงเงินตัดส่วนต่างและค่าธรรมเนียมธนาคาร
- Finding: กฎหมายไม่กำหนด; เป็นนโยบายระบบ. ค่าตั้งต้น 100.00 (ค่าธรรมเนียมธนาคาร) / 1.00 (ปัดเศษ) เป็นทางเลือกของ Ham.
- Primary sources: — (RC ข้อ 26 นโยบาย)
- Status: Ham ruling (2026-12-08; research status was product choice)
- Mock: frontend/src/mocks/engine/locks.ts:109 — today 100.00 / 1.00 → research: ใช้ได้เป็นค่าตั้งต้น ปรับได้
- Ham: ruled 2026-12-08 (Sana's ruling pack) — P-09 keep as built (100.00 per document, rounding 1.00, own cap per role). Earlier: interim item answered (P-09)

#### ผ.21 — อัตราหัก ณ ที่จ่ายหลัก
- Finding: เช่า 5%; วิชาชีพ จ้างทำของ บริการ ส่งเสริมการขาย 3%; โฆษณา 2%; ขนส่ง เบี้ยประกันวินาศภัย 1%; รางวัล 5%; ม.40(2),(3) จ่ายบริษัท 3%; มูลนิธิ 10%.
- Primary sources: https://www.rd.go.th/3479.html; https://www.rd.go.th/5937.html
- Status: settled
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today ตรงส่วนใหญ่ → research: ยืนยัน
- Ham: none

#### ผ.22 — ผู้จ่ายที่ผูกพันและแบบที่ใช้
- Finding: ค่าเช่า วิชาชีพ จ้างทำของ โฆษณา บริการ ผูกเฉพาะผู้จ่ายนิติบุคคล; รางวัล/นักแสดงผูกทุกผู้จ่าย; ม.40(2) ให้บุคคลธรรมดาใช้ ม.50(1) แบบ ภ.ง.ด.1.
- Primary sources: https://www.rd.go.th/3479.html; https://www.rd.go.th/5937.html
- Status: settled
- Mock: frontend/src/mocks/fixtures/wht-types.ts — today ไม่มีเงื่อนไขผู้จ่าย → research: เพิ่มเงื่อนไข (ดูข้อ 22)
- Ham: none

#### ผ.23 — ภ.ง.ด.3/53 และแบบรายปี
- Finding: ภ.ง.ด.3 = บุคคลธรรมดา (ม.40(5)–(8)), ภ.ง.ด.53 = นิติบุคคล, รายเดือน; รายปี 1ก (ภ.ง.ด.1ก พิเศษ ก.พ.), 2ก/3ก ม.ค.; ไม่ใช่เส้นตายเดียว. MA ล้าสมัย.
- Primary sources: https://www.rd.go.th/5937.html; https://www.rd.go.th/2619.html (ประกาศ 2 พ.ย. 2526)
- Status: settled — mock differs
- Mock: frontend/src/mocks/engine/filings/pnd-wht.ts; frontend/src/mocks/engine/filings/pnd1a.ts — today กำหนดเดียว (pndDue 7; 1ก สิ้น ก.พ.) → research: กำหนดต่างกันตามแบบ
- Ham: none

#### ผ.24 — ออกให้ตลอดไปกับครั้งเดียว
- Finding: ตลอดไป = คำนวณซ้ำจนไม่มีภาษีเพิ่ม; ครั้งเดียว = บวกจำนวนคงที่ครั้งเดียว; ผู้รับรับที่เหลือ. ป.7/2528 ข้อ 2–3; ป.96/2543 ข้อ 1(7)–(8) ตัวอย่าง 6.
- Primary sources: https://www.rd.go.th/3616.html; https://www.rd.go.th/3558.html
- Status: settled — mock differs
- Mock: frontend/src/mocks/engine/wht.ts — today `grossup_once` รองรับเฉพาะ A = ภาษีรอบแรก → research: A ตั้งได้ (ดูข้อ 17)
- Ham: none

#### ผ.25 — ฐานกฎหมายของ 1% ผ่านธนาคาร
- Finding: กฎกระทรวง 402 จ่าย 1 ม.ค. 2569 ถึง 31 ธ.ค. 2570 ช่องทางธนาคาร ม.3 ปัณรส เท่านั้น; ท.ป.371/2569 แก้ ท.ป.4.
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr402.pdf; https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp371A.pdf
- Status: settled — mock differs
- Mock: frontend/src/mocks/engine/wht.ts — today no 1% e-WHT rate or channel flag → research: 1% under กฎกระทรวง 402 with channel flag and scope (see item 18)
- Ham: none

#### ผ.26 — หนังสือรับรอง 50 ทวิ และกำหนดยื่น
- Finding: แบบตามประกาศ 62 ออก 2 ฉบับ; ความหมาย "ลำดับที่", ช่องติ๊ก 7 ช่อง และกำหนดยื่นออนไลน์ยังไม่ยืนยันครบ; ผูกข้อ 45/53.
- Primary sources: https://www.rd.go.th/3171.html
- Status: pending evidence
- Mock: frontend/src/kit/paper/WhtCertificatePaper.tsx — today 2 ฉบับ → research: ตรง; ที่เหลือรอหลักฐาน
- Ham: none

#### 77 — Opening VAT / WHT payables and clearing
- Finding: No statute prescribes a program step. Practice: open prior-month input / output VAT and WHT payables by month and form, clear them when the tax is paid, with payment evidence. Posting straight to a control account by JV conflicts with the internal rule that uses document or kernel channels. Options A-D remain Ham's.
- Primary sources: none cited in research (practice question)
- Status: Ham ruling (2026-12-08; research status was product choice)
- Mock: frontend/src/mocks/engine/opening.ts:20 and filings/pp30.ts:144 — today plain trial-balance lines with no way to clear → research: add a clearing workflow.
- Ham: ruled 2026-12-08 (Sana's ruling pack) — opening VAT / WHT payables are cleared by direct payment with evidence; no back-filing inside the program. Earlier: product choice; interim item answered (2026-10-17 group 06 "OB tax payables", direction only)
- Dated note 2026-12-09: **Orchestrator interim default (not a Ham ruling)**: "no back-filing in the program" stays. If an original return was never filed or was wrong, filing or correcting it for its own period happens outside TEAS 2. Whether TEAS 2 only warns at opening-balance import or supports that correction is open for Ham.
- Dated note 2026-12-09 (10:56): **Ham ruling 2026-12-09** — supersedes the interim "warn or support is open" of f7d91c9: the system only warns and records a payment that clears the opening balance; it does not support correcting the original period's return. Status stays `Ham ruling`.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/wht.ts` — today `grossup_once` = round(B x (1+r)) only; no e-WHT 1% flag → research: field A for "once" (items 17, ผ.24); 1% e-WHT with channel flag and category scope (items 18, ผ.25).
- `frontend/src/mocks/engine/wht-certificates.ts`, `frontend/src/mocks/engine/filings/pnd-wht.ts` — today e-WHT payments are still listed and certified → research: no ภ.ง.ด.3/53 line and no 50 ทวิ after a successful e-WHT remittance (item 20).
- `frontend/src/mocks/fixtures/wht-types.ts` — today 16 types without payer-class conditions → research: payer predicate and scope per row (items 21, 22, ผ.21-22).
- `frontend/src/mocks/engine/filings/pnd-wht.ts`, `filings/pnd1a.ts` — today one due-date rule → research: due dates per form (item ผ.23).
- `frontend/src/mocks/engine/settlement-records.ts` — today netting / prepayment of a WHT bill refused (P-08), prepayment PV posts no WHT (P-11) → research: offset counts as payment; advance that is consideration is withheld at payment (items 24, 25).
- `frontend/src/kit/paper/WhtCertificatePaper.tsx` — today "ลำดับที่" / "เล่มที่" left blank → research: not proven acceptable (items 23, ผ.26).
- Payer-bears-tax mode (item 47): in-full gross-up 100,000/0.85 = 117,647.06 vs D-06-1 'once' (10,300 / 309 / 9,991) — ruled 2026-12-08: domestic mode chosen per contract (D-06-1 B), foreign payments "in full" only; see R-07 note item 47 and HAM-RULINGS-2026-12.md.
- Opening VAT / WHT payables (item 77): `frontend/src/mocks/engine/opening.ts`, `filings/pp30.ts` — plain trial-balance lines, no clearing path → add a clearing workflow (ruled 2026-12-08: direct payment with evidence, no back-filing in the program).
