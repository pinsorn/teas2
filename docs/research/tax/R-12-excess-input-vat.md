# R-12: Excess input VAT in ภ.พ.30 — carry forward vs cash refund, and how the next month's return shows it

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling | SP0 §6.5 G2 | 2026-10-14 |

## Question
When input VAT exceeds output VAT in a month, may the registrant carry the excess forward or take a cash refund, how is
the choice made, and how does the next month's ภ.พ.30 show it? Answers: `raw/B2/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Excess = tax credit (ม.82/3). Carry forward (พ.ร.ฎ. 242) or refund with the return (ม.84). **Sign the refund box = refund; unsigned = carry forward** (2568 form instructions). Next month: **line 10 "ภาษีที่ชำระเกินยกมา"**; lines 11/12; line 10 not usable in a supplementary return; unsigned supplementary return → **ค.10**. Refund limit 3 years from the filing deadline. Notes ภ.พ.30 e-filing to the 23rd. | ม.82/3, 84; พ.ร.ฎ. 242; ภ.พ.30 form 2568; RD refund guide 2025 | High |
| Codex | Same election, same unsigned = carry-forward rule, line 10/11/12 formulas with a worked example; carry-forward continues month to month with no general expiry; additional returns exclude line 10, unsigned → ค.10; ม.84/1 3-year refund periods. Ruling **กค 0702/พ.1383 ("2021")**: a broken chain cannot simply be repaired by unilateral carry-forward. Decree 242 ม.2 date "1 Jan 2534" flagged as a transcription issue. | ม.82/3, 83/4, 84, 84/1; พ.ร.ฎ. 242 ม.3; ประกาศ 236; ภ.พ.30 form 2568; ruling 1383 | High (election, fields) |
| Gemini (Ham, Gemini app) | Same two options; carry forward indefinitely month to month. **"No partial split"** of line 12 between refund and carry-forward. **Strict chain**: a credit skipped in M+1 cannot be put into M+2; claim it by **ค.10 within 3 years** of the original filing deadline (decree 242 ม.3 วรรคสอง, ม.84/1(1), ruling **กค 0706/พ./5714 dated 22 Jun 2547**). Line table matches the others. Cites the **2560 form** (pp30_300160.pdf). Per-branch tracking if filing separately. | ม.82/3, 84, 84/1(1); พ.ร.ฎ. 242 ม.3; ruling 5714; ภ.พ.30 (2560 version) | High |

## Agreement
**Partial.** All three agree: the excess is a credit; the registrant either takes a refund with that month's return or
carries the credit to the next month (ม.84, พ.ร.ฎ. 242 ม.3); not signing the refund box on an ordinary return means carry
forward; the next ordinary return shows it in line 10 and nets it through lines 11/12; additional returns do not use line 10
and an unsigned additional return needs ค.10; refund claims outside the return run 3 years under ม.84/1; no 2020-2026
amendment changed the rule. They differ on:

1. **"No partial split" (conditions).** Gemini only; no source cited, none found. Unverified.
2. **Broken chain remedy.** Gemini: skipped credit → ค.10 within 3 years (decree 242 ม.3 วรรคสอง; ruling 5714). Codex: chain
   cannot be repaired unilaterally (ruling 1383). Claude: unused credit → ค.10. Spot check: decree 242 ม.3 วรรคสอง and
   ruling 5714 both say a registrant who does not use the credit in the next month files a refund request — **Gemini's
   rule is supported; consistent with Claude and Codex**, but Gemini's sourcing is defective:
   - ruling 5714 is dated **17 Jun 2546** (Gemini: 22 Jun 2547) and its title is "นำภาษีที่ชำระเกินยกมาไม่ถูกต้อง"; Gemini's quote
     ("หากมิได้นำเครดิตภาษี...") is **not in the ruling**;
   - Gemini's decree 242 quote ("ให้ระบุความประสงค์นั้นในแบบ...") is **not in the RD text** (raw HTML searched).
3. **Codex ruling date.** กค 0702/พ.1383 is dated **9 Mar 2565 (2022)**, not 2021; it concerns a minister's extension of a refund
   deadline for a December 2559 return.
4. **Form version.** Claude/Codex cite the current form (version 1 Sep 2568); Gemini links the 2560 form. Line numbering
   is the same.

## Primary-source spot check
Method: RD pages and the ภ.พ.30 PDF downloaded with curl and read as raw text (PDF via PyMuPDF). Law stated as of
2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.84, ม.84/1**, https://www.rd.go.th/5207.html — ม.84: credit may be used per royal decree "หรือมีสิทธิขอคืนพร้อมกับการยื่นแบบแสดงรายการภาษีของเดือนภาษีนั้น";
  ม.84/1(1): refund "ภายในสามปีนับแต่วันพ้นกำหนดเวลายื่นแบบแสดงรายการภาษีสำหรับเดือนภาษีนั้น". Confirms all three.
- **พ.ร.ฎ. ฉบับที่ 242 พ.ศ. 2534 ม.3**, given 25 Dec 2534, https://www.rd.go.th/2381.html — credit used "ในเดือนภาษีถัดจากเดือนภาษีที่คำนวณภาษีนั้น",
  remainder onward month by month; วรรคสอง: if not used in the next month, "ยื่นคำร้องเพื่อขอคืนภาษีมูลค่าเพิ่มตามแบบที่อธิบดีกำหนด".
  ม.2 shows "1 มกราคม พ.ศ. 2534" (decree given Dec 2534 — the transcription issue Claude and Codex flagged; original scan not checked).
- **ข้อหารือ กค 0706/พ./5714**, 17 Jun 2546, https://www.rd.go.th/24671.html — unsigned refund box and credit not brought into the
  next month → refund claim "ภายในกำหนดเวลาสามปี" under ม.84/1(1).
- **ข้อหารือ กค 0702/พ./1383**, 9 Mar 2565, https://rd.go.th/64538.html — exists; date differs from Codex.
- **แบบ ภ.พ.30 and instructions** (version 010968), กรมสรรพากร, https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf —
  line "10. ภาษีที่ชำระเกินยกมา"; "ภาษีที่ชำระเกินยกมา ห้ามนำมาใช้ในการคำนวณภาษีกรณียื่นเพิ่มเติม"; unsigned refund box → "จะถือว่าท่านขอนำภาษีที่ชำระเกินเดือนนี้ไปชำระ...ในเดือนถัดไป";
  additional return unsigned → "ต้องยื่นขอคืนด้วยแบบ ค.10". Confirms all three on the form mechanics.

## Outcome
**Partial → Ham** (core rule settled; one unsourced Gemini condition). Settled by the sources:

- Excess input VAT is a credit; on the ordinary ภ.พ.30 the registrant signs for a refund or, by not signing, carries it to the
  next month (ม.84; พ.ร.ฎ. 242 ม.3; form instructions).
- Next ordinary return: line 10 = prior month's line 12 (if carried); line 11 = max(line 8 − line 10, 0);
  line 12 = max(line 10 − line 8, 0) + line 9. Credit keeps rolling while a balance remains.
- Additional returns never use line 10; unsigned additional return → ค.10.
- A credit not carried into the next month is recovered only by refund request (ค.10) within 3 years of that month's filing
  deadline (decree 242 ม.3 วรรคสอง; ม.84/1(1); ruling 5714); it cannot be dropped into a later month.

Ham must rule on:
(a) Gemini's "no partial split" — recommend enforcing it (all-or-nothing election per return matches the form's single
signature box) but marking it as a design choice until a source is found.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-12-1 (item 43): A, all-or-nothing refund or carry per return, a design choice. Reason: one signature box on the ภ.พ.30; no text on a partial split (ม.84; พ.ร.ฎ. 242 ม.3).
- Item 44: VAT is netted by a month-end closing entry. Reason: no law fixes the posting date (HB §3; RC ข้อ 44).

Still open in this note: none; every open point is ruled or settled by source, so the status is Ham ruling.

## Implementation consequences
- Per period store: line 5, 7, 8, 9, 10, 11, 12, refund elected (bool), filing type (ordinary / additional).
- Line 10 auto-filled only from the immediately preceding ordinary return with carry-forward elected; manual entry blocked.
- Refund elected → next line 10 = 0 and a refund receivable with a ม.84/1 countdown.
- Skipped month → no carry into later months; open a ค.10 task with deadline = original filing deadline + 3 years.
- Tests: prior credit 10,000, output 7,000, input 3,000 → line 8 = 4,000, line 11 = 0, line 12 = 6,000; additional return
  ignores line 10.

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
| 43 | D-12-1 · R-12 | Ham ruling |
| 44 | none · R-12 | Ham ruling |
| ผ.47 | S-12-1 · R-12 | settled — mock differs |
| ผ.48 | S-12-2 · R-12 | settled — mock differs |
| ผ.49 | S-12-3 · R-12 | settled — mock differs |

#### 43 — Split excess input VAT: refund and carry
- Finding: The ภ.พ.30 has one signature box: signed = refund of line 12, unsigned = carry forward (ม.84, พ.ร.ฎ. 242 ม.3). The form text has no partial split; no source says it is allowed or barred. RC: keep ordinary and additional returns apart.
- Primary sources: ม.84 and 84/1 https://www.rd.go.th/5207.html · พ.ร.ฎ. 242 https://www.rd.go.th/2381.html · แบบ ภ.พ.30 https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-12-1 A: all-or-nothing refund or carry per return (design choice). Earlier: D-12-1 answered: partial. Research gives no source for a split; it supports Rec A only as a design choice (Rec A text: mark design choice until a source is found). Status is product choice although RC grades 43 ยืนยันตามแบบที่ตรวจ.

#### 44 — VAT netting entry: month-end or filing day
- Finding: No law fixes the posting date of the output-versus-input VAT closing entry. HB §3 calls it a design choice; Sana recommends a month-end closing entry (HB §6). RC cites vendor help pages that treat VAT closing as a period-end task, separate from the payment, as practice, not law.
- Primary sources: PEAK https://app-peak-landing-page-prod.azurewebsites.net/peak-manual/financial-accounting-data/create-journal-entry/recording-sales-tax-transfer-journal-entry · FlowAccount https://flowaccount.com/help-center/category/tax-management/guide-vat-management
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — VAT is netted by a month-end closing entry. Earlier: product choice.

#### ผ.47 — Excess input VAT: refund or carry
- Finding: Excess input VAT is a credit; the registrant signs the refund box on the ordinary ภ.พ.30 to refund; unsigned carries to the next month (ม.84; พ.ร.ฎ. 242 ม.3).
- Primary sources: ม.84 https://www.rd.go.th/5207.html · พ.ร.ฎ. 242 https://www.rd.go.th/2381.html · แบบ ภ.พ.30 https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf
- Status: settled — mock differs
- Ham: none.

#### ผ.48 — ภ.พ.30 lines 10 to 12 roll-forward
- Finding: Ordinary return: line 10 = prior line 12; line 11 = max(8 - 10, 0); line 12 = max(10 - 8, 0) + 9. Additional returns never use line 10; an unsigned additional return is refunded by ค.10. R-12 vector: prior credit 10,000, output 7,000, input 3,000 gives line 8 = 4,000, line 11 = 0, line 12 = 6,000.
- Primary sources: แบบ ภ.พ.30 https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf · ม.84/1 https://www.rd.go.th/5207.html · ภ.พ.30 new form info https://rd.go.th/fileadmin/user_upload/lorkhor/newsbanner/2025/10/info_new_PP30_and_Attach_PP3031102568f.pdf
- Status: settled — mock differs
- Ham: none.

#### ผ.49 — Missed carry: refund by ค.10 in 3 years
- Finding: A credit not carried into the next month is recovered only by a refund request ค.10 within 3 years of that month's filing deadline (พ.ร.ฎ. 242 ม.3 ว.2; ม.84/1(1); ruling 5714); it cannot be dropped into a later month. Skipped month: open a ค.10 task with deadline = original deadline + 3 years.
- Primary sources: พ.ร.ฎ. 242 https://www.rd.go.th/2381.html · ม.84/1 https://www.rd.go.th/5207.html · กค 0706/พ./5714 https://www.rd.go.th/24671.html
- Status: settled — mock differs
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/filings/pp30.ts` (`pp30Boxes`) — today the ordinary line 10 to 12 formula gives the same results; carry only, no refund election, no ค.10 task, additional returns outside the system → research: refund election per return (all-or-nothing, design choice), additional return ignores line 10, ค.10 task with deadline = original deadline + 3 years (items 43, ผ.47, ผ.48, ผ.49)
- `pp30.ts` (`pp30Netting`), `frontend/src/mocks/fixtures/coa.ts` — today netting on the finalize day; a payment dated before it leaves 2154 briefly in debit → research: product choice, month-end closing entry recommended by Sana; ruled 2026-12-08: month-end closing entry (item 44)
- Filing deadlines incl. ภ.พ.30: see R-07 note, item 45, and ACCOUNTANT-VECTORS.md V-13.
