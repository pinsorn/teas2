# R-12: Excess input VAT in ภ.พ.30 — carry forward vs cash refund, and how the next month's return shows it

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.5 G2 | 2026-10-14 |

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

## Implementation consequences
- Per period store: line 5, 7, 8, 9, 10, 11, 12, refund elected (bool), filing type (ordinary / additional).
- Line 10 auto-filled only from the immediately preceding ordinary return with carry-forward elected; manual entry blocked.
- Refund elected → next line 10 = 0 and a refund receivable with a ม.84/1 countdown.
- Skipped month → no carry into later months; open a ค.10 task with deadline = original filing deadline + 3 years.
- Tests: prior credit 10,000, output 7,000, input 3,000 → line 8 = 4,000, line 11 = 0, line 12 = 6,000; additional return
  ignores line 10.
