# R-01: Is VAT on a tax invoice computed per line or on the invoice total, and how is it rounded to satang?

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I2 | 2026-10-14 |

## Question
Is VAT on a tax invoice computed per line or on the invoice total, how is it rounded to satang, and is per-line
half-away-from-zero acceptable? Answers: `raw/B2/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Rounding: ป.86/2542 ข้อ 4(6) — 3rd decimal < 5 drop, ≥ 5 round up (half-up = half-away for positives). **No source decides per line vs total**; ข้อ 4(6)/ข้อ 9 read best as VAT on the taxable total, rounded once. Per-line half-away is **"conditionally" acceptable**: a rounding-caused difference is tolerated (seller pays computed VAT; buyer claims the lower figure, ข้อ 10). Negatives: round magnitude, apply sign (design choice). | ม.79, 86/4; ป.86/2542 ข้อ 4(6), 9, 10 | Medium |
| Codex | Same rounding rule. **Invoice total is "the defensible default"; per-line acceptability "not established"** (no text approves summing rounded lines as the liability). Gives the 2 × ฿0.50 example (0.08 vs 0.07). Silent on ข้อ 10 buyer rule; negatives not addressed — model CN as reversal of the original. | ม.79, 82/4, 86/4; ป.86/2542 ข้อ 4(6) | Medium (High for positive rounding) |
| Gemini (Ham, Gemini app) | Invoice total is **"the statutory standard"**: quotes ข้อ 4(6) วรรคสาม as requiring output VAT "จากมูลค่ารวมของสินค้า ... ทั้งหมด". Per-line rounding gives a **valid invoice** (rounding exception), but seller pays the higher and buyer claims the lower (ข้อ 10). Cites rulings กค 0811/พ.5044, กค 0706/พ./691 and **กค 0811/6268 as a "non-rounding calculation error" ruling**. Claims ETDA ขมธอ. 3-2560 tolerance. Per-line GL allocation with residual to largest line. | ม.86/4(5)-(6), 82/4; ป.86/2542 ข้อ 4(5)-(6), 9, 10; rulings 5044, 691, 6268 | High |

## Agreement
**Partial.** All three agree on the satang rule (round at the 3rd decimal, half-up; examples 6.542 → 6.54 and
11.775 → 11.78), on 7/107 for VAT-inclusive prices, on exact decimal arithmetic, and that computing once on the invoice
total is the safe default. They differ on:

1. **Is invoice-total computation mandatory?** Gemini: yes, quoting ข้อ 4(6) วรรคสาม. Claude/Codex: not stated anywhere.
   Spot check: ข้อ 4(6) วรรคสาม says the seller pays VAT "คำนวณจากมูลค่าของสินค้าหรือของบริการคูณด้วยอัตรา..." — **the words
   "มูลค่ารวม ... ทั้งหมด" Gemini quotes are not in ข้อ 4(6)** (raw HTML searched; "ทั้งหมดคูณ" absent). "มูลค่าของสินค้าหรือของบริการทั้งหมด"
   appears only in **ข้อ 9** (multi-sheet invoices: total and VAT on the last sheet). Gemini's quote is misattributed.
2. **Is per-line half-away acceptable?** Gemini: yes (valid document, with satang consequences). Claude: conditionally.
   Codex: not established. Same facts, three different conclusions.
3. **Ruling กค 0811/6268 (21 Jun 2544).** Gemini cites it as holding that a non-rounding calculation error disqualifies the
   invoice. Spot check: it is a **Customs import-VAT ruling on baht fractions** under พ.ร.ฎ. ฉบับที่ 10 ม.5; Gemini's quote
   ("อันมิใช่เนื่องจาก...") is not on the page. **Wrong citation.** (The disqualification rule itself is real — ป.86/2542 ข้อ 10 วรรคสอง.)
4. **Ruling กค 0811/พ.5044.** Gemini's quote ("...ใบกำกับภาษีอย่างย่อคูณด้วย 7 หารด้วย 107") is not in it; the ruling only says
   inclusive prices are split at 7/107. **Ruling กค 0706/พ./691** (abbreviated invoices) allows VAT computed "จากยอดรวมทั้งจำนวนในบรรทัดสุดท้าย"
   — supports total computation as *permitted*, not mandatory.
5. **Negative amounts / CN.** Claude: round magnitude then sign. Codex: reverse the original. Gemini: silent. No source.
6. **Missed by all three:** พ.ร.ฎ. ฉบับที่ 10 พ.ศ. 2500 ม.5 (as amended by ฉบับ 238) exempts "เศษของบาทจากการคำนวณภาษี" from VAT.
   It affects the tax *payable*, not the invoice figure; its effect on ภ.พ.30 totals is unresearched.
7. **Amendments 2020-2026:** all three found none to ข้อ 4(6)/10; the RD page shows only ป.155/2560 (ข้อ 1). Consistent.

## Primary-source spot check
Method: RD pages downloaded with curl and read as raw text (not WebFetch summaries). Law stated as of 2026-10-14.
gemini.md URLs unwrapped from `google.com/search?q=`.

- **คำสั่งกรมสรรพากร ที่ ป.86/2542**, กรมสรรพากร, signed 19 Jul 2542, page updated 10-02-2022, amended in ข้อ 1 by
  ป.155/2560 (effective 26 Jan 2560), https://www.rd.go.th/3568.html
  - ข้อ 4(6)(ก): "มีค่าไม่ถึง 5 ให้ปัดเศษนั้นทิ้ง" (6.542 → 6.54); (ข): "มีค่าตั้งแต่ 5 ขึ้นไป ให้ปัดเศษขึ้น" (11.775 → 11.78).
    Confirms all three.
  - ข้อ 4(6) วรรคสาม: seller "ต้องเสียภาษีตามจำนวนภาษีมูลค่าเพิ่มที่คำนวณจากมูลค่าของสินค้าหรือของบริการคูณด้วยอัตรา..." (trimmed).
    Confirms Claude; **does not contain Gemini's "มูลค่ารวม ... ทั้งหมด" wording.**
  - ข้อ 9(1)(ฉ)/(2): total value and VAT "ที่คำนวณจากมูลค่าของสินค้าหรือของบริการทั้งหมด" appear on the last sheet only.
  - ข้อ 10(ก)/(ข): buyer claims the computed VAT if the invoice shows more, the invoice VAT if it shows less;
    ข้อ 10 วรรคสอง: a non-rounding difference → "ไม่มีสิทธินำใบกำกับภาษีไปถือเป็นภาษีซื้อ" until cancelled and reissued.
    Confirms Claude and Gemini.
- **ข้อหารือ กค 0811/6268**, 21 Jun 2544, https://www.rd.go.th/25395.html — importers "ไม่ต้องเสียภาษีมูลค่าเพิ่มสำหรับเศษของบาท".
  **Not what Gemini says it is.**
- **ข้อหารือ กค 0811/พ.5044**, 19 Jun 2543, https://www.rd.go.th/23993.html — "คำนวณภาษีมูลค่าเพิ่มเป็นจำนวน 7/107 ของราคาสินค้าที่รวมภาษี";
  does not decide per line vs total. Gemini's quote absent.
- **ข้อหารือ กค 0706/พ./691**, 26 Jan 2549, https://www.rd.go.th/30745.html — VAT may be computed "จากยอดรวมทั้งจำนวนในบรรทัดสุดท้าย"
  (abbreviated invoice).
- **พ.ร.ฎ. ฉบับที่ 10 พ.ศ. 2500 ม.5**, as amended by พ.ร.ฎ. ฉบับที่ 238 (page says พ.ศ. 2534, effective 1 Jan 2535; the RD
  register lists 238 as พ.ศ. 2521 — discrepancy noted, not resolved), https://www.rd.go.th/2376.html — exempts VAT
  "เฉพาะเศษของบาทจากการคำนวณภาษี". Not cited by any model.

## Outcome
**Partial → Ham.** Settled by the sources:

- Invoice VAT is rounded to 2 decimals at the 3rd decimal: < 5 drop, ≥ 5 round up (ป.86/2542 ข้อ 4(6)).
- The seller's liability is VAT computed on the value × rate, not the printed figure if they differ by rounding
  (ข้อ 4(6) วรรคสาม); the buyer claims the lower of printed and computed (ข้อ 10); a non-rounding difference blocks the claim.
- Total value and VAT on a multi-sheet invoice appear once, on the last sheet (ข้อ 9).
- No source mandates per-line or invoice-total computation; total computation is expressly permitted (ruling 691).

Ham must rule on:
(a) TEAS 2 algorithm — recommend **one rounding on the taxable total per rate**, per-line VAT display-only and
allocated so lines sum to the total (all three models' safe default);
(b) negative amounts (CN) — round magnitude then apply sign (Claude) vs always compute as a reversal of the original
document's figures (Codex);
(c) whether the พ.ร.ฎ. 10 ม.5 baht-fraction exemption touches ภ.พ.30 / ภ.พ.36 payable totals — research before R-12/R-18 formats.

## Implementation consequences
- Decimal arithmetic only; `round_half_up(abs(x), 2) * sign(x)` pending ruling (b).
- Invoice VAT = round(Σ taxable net × rate) per rate group; inclusive mode: round(Σ gross × 7/107), net = gross − VAT.
- Store the invoice-level VAT as authoritative; per-line VAT allocated with a residual line so Σ lines = total.
- Purchase side: compare printed vs computed; rounding-sized gap → claim min(printed, computed); larger gap → block claim,
  request cancel-reissue.
- Tests: 100 incl. → 6.54; 180 incl. → 11.78; 2 × 0.50 net at 7% → 0.07 (not 0.08); buyer claim min rule both directions.
