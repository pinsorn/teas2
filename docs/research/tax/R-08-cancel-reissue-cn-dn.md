# R-08: Cancelling and reissuing a wrong tax invoice / receipt; credit and debit notes (ม.86/9-86/10)

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 28, 30, 31, ผ.28 | SP0 §6.2 I9, §6.5 G3 | 2026-10-14 |

## Question
How is a wrong tax invoice or receipt cancelled and reissued (what may change, date of the new one, reference
wording)? When may a ใบเพิ่มหนี้ / ใบลดหนี้ be issued (reasons, contents, caps vs the original, timing)?
Answers: `raw/B1/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Paper cancel-and-reissue per ป.86/2542 ข้อ 25: recall, mark ยกเลิก, new number, **same date as original**, reference original number/book, note in output report of reissue month; ข้อ 26 software workaround; no deadline (กค 0811/พ.9254). Minor address/TIN fixes by signed correction (ป.46/2537 as amended). CN/DN: reasons ม.82/9-82/10 + ป.80/2542; contents ม.86/9-86/10; buyer TIN/branch per ฉบับ 194/195 "from 1 Jan 2557"; issue in event month or next; seller reports in issue month, buyer in receipt month. **No cap stated** (inference only). **Does not mention the 2023 electronic replacement rule.** | ม.82/9, 82/10, 86/9, 86/10, 86/12; ป.86/2542 ข้อ 25-26; ป.80/2542; ป.46/2537; ฉบับ 36, 194, 195; rulings 1312, 9254, 5045 | Medium-High (CN/DN); Medium-Low (reissue trigger) |
| Codex | Same paper ข้อ 25-26 procedure, same-date rule, wording "เป็นการยกเลิกและออกใบกำกับภาษีฉบับใหม่แทนฉบับเดิมเลขที่ ... เล่มที่ ...". **Certificate-signed electronic invoices/receipts: new number and the actual new preparation date, no recall needed** (2023 RD notification ข้อ 6; กฎกระทรวง 384 ข้อ 17). Lost documents → ใบแทน (ฉบับ 36). CN/DN reasons, contents, timing as Claude, plus ฉบับ 82 extra CN grounds; ฉบับ 194/195 apply from 2015 (2558). **No express cap**; CN cannot reverse more than remains (inference). No universal paper-receipt rule. | ม.82/9-82/10, 86/9-86/12; ป.86/2542 ข้อ 25-26; ป.80/2542; ฉบับ 36, 82, 194, 195, 248, 249; กฎกระทรวง 384; ประกาศกรมสรรพากร 7 Jun 2566 | High |
| AGY (Gemini) | Same paper procedure, same-date rule and wording; crossing-out allowed only for government address changes within 1 year (ป.86/2542 ข้อ 12). e-Tax: only the abbreviated-to-full legend (ฉบับ 39 ข้อ 10); **no mention of new-date rule for e-replacement**. Non-VAT receipt may be reissued with new number. CN/DN reasons (ม.82/9-10, ฉบับ 82), contents (ฉบับ 194/195/248/249), effective 2015. **States CN cumulative cap ≤ 100 % of original value and VAT as a rule**; DN no cap. Timing as others. | ม.82/9, 82/10, 86/9, 86/10; ป.86/2542 ข้อ 12, 24-26; ป.80/2542 ข้อ 1-5; ฉบับ 39 ข้อ 10, 82, 194, 195, 200, 201, 248, 249 | High |

## Agreement
**Partial.** All three agree on: paper cancel-and-reissue (recall, mark ยกเลิก, new number, original date, reference
wording, note in output report of the reissue month); CN/DN reasons; CN/DN contents (original value, correct value,
difference, VAT on difference, reason); timing (event month, next month if necessary); seller reports in issue month,
buyer in receipt month. Concrete differences for Ham:

1. **Electronic replacement date (timing differs).** Codex: certificate-signed e-tax invoice/receipt replacement bears
   the **new preparation date**, no recall. Claude and Gemini: silent; their paper "same date" rule would be applied to
   all channels. Spot check confirms Codex verbatim (below). Gemini's R-17 statement that cancel-and-reissue with the
   original date is the "sole lawful exception" is contradicted for e-documents.
2. **CN cap (legal basis differs).** Gemini states a cumulative 100 % cap as law. Claude and Codex: no express cap, only
   an inference. Spot check: ป.80/2542 states no cap.
3. **Effective date for ฉบับ 194/195 buyer TIN/branch.** Claude: invoices from 1 Jan 2557 (flagged unsure). Codex and
   Gemini: 2015 (2558). Spot check: 2558.
4. **Minor-correction basis.** Claude: ป.46/2537 (address after official change, TIN after RD notice, 1-year window).
   Gemini: ป.86/2542 ข้อ 12 (address after official change, 1 year). Codex: not covered. Both sources appear valid for
   the address case; Claude's TIN case not opened.
5. **Receipt (ใบเสร็จ) cancellation.** Claude: no VAT rule. Codex: no paper rule; e-receipts follow the 2023 notification.
   Gemini: replacement with new number and "ยกเลิกและออกแทน..." wording, no ban. No primary rule for paper receipts found.
6. **Citations.** Claude's ฉบับ 194/195 URLs (`48230`, `48231`) differ from Codex/Gemini (`48272`, `48267`); 48267 was
   confirmed as ฉบับ 195; Claude's not opened (unverified, not proven wrong).

## Primary-source spot check
Opened 2026-10-14; law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **คำสั่งกรมสรรพากร ที่ ป.86/2542 ข้อ 25-26, 12**, กรมสรรพากร, 19 Jul 2542, https://www.rd.go.th/3568.html — trigger:
  "รายการในส่วนที่เป็นสาระสำคัญไม่ถูกต้องครบถ้วน" and a request to cancel; new number, same day-month-year as original;
  ข้อ 25(3) wording "เป็นการยกเลิกและออกใบกำกับภาษีฉบับใหม่แทนฉบับเดิมเลขที่ ... เล่มที่ ..."; ข้อ 26 lets auto-posting software
  issue on the ข้อ 8 printed format. ข้อ 12: address crossing-out only after official change, "ไม่เกิน 1 ปี". Says what the
  models claim for paper.
- **ประกาศกรมสรรพากร เรื่อง การจัดทำ ส่ง หรือเก็บรักษา ใบกำกับภาษี หรือใบรับ โดยใช้ใบรับรองอิเล็กทรอนิกส์ในการลงลายมือชื่อ**,
  อธิบดีกรมสรรพากร, signed 7 Jun 2566, ราชกิจจานุเบกษา เล่ม 140 ตอนพิเศษ 167 ง, 12 Jul 2566, under กฎกระทรวง 384
  (effective 19 Aug 2565), https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf — ข้อ 6: new
  document issued "โดยไม่จำต้องเรียกคืนใบกำกับภาษีหรือใบรับฉบับเดิม"; ข้อ 6(1): date "ให้ตรงกับ วัน เดือน ปี ที่ได้จัดทำ"
  the new document; ข้อ 6(2): "ฉบับใหม่แทนฉบับเดิมเลขที่ ... ลงวันที่ ..". **Confirms Codex; Claude and Gemini missed
  this 2023 rule.** (PDF text extracted locally with pdftotext.)
- **คำสั่ง ป.80/2542**, กรมสรรพากร, 21 Jan 2542, https://www.rd.go.th/3574.html — ข้อ 4: one note may "อ้างถึงใบกำกับภาษีเดิมมากกว่า 1 ฉบับก็ได้";
  ข้อ 5: seller in issue month, recipient in receipt month; ข้อ 6: missing items → ม.90(12) but recipient keeps input
  credit. **No monetary cap** — Gemini's 100 % cap is not stated here.
- **ประมวลรัษฎากร ม.86/9, 86/10** (https://www.rd.go.th/5208.html) — next-month issue "ในเดือนภาษีถัดจากเดือนที่มีเหตุการณ์เกิดขึ้น"
  when necessary. Confirms all three.
- **ประกาศอธิบดี (ฉบับที่ 195)**, signed 28 May 2556, in force on announcement, https://www.rd.go.th/48267.html — buyer TIN
  only for buyers "ซึ่งเป็นผู้ประกอบการจดทะเบียน"; applies to notes referencing invoices "ตั้งแต่วันที่ 1 มกราคม พ.ศ. 2558";
  amended by ฉบับ 201 (26 Dec 2556) and ฉบับ 249 (6 Jan 2566, adds e-printout sentence). Confirms Codex/Gemini;
  corrects Claude's 2557.

## Outcome
**Provisional pending Ham.**

- **Paper full invoice, material error:** recall original, mark ยกเลิก, keep with copy; new number; **original date**;
  wording per ป.86/2542 ข้อ 25(3); note cancellation in output-tax report of the month the new invoice is issued; buyer
  keeps a photocopy. No deadline (กค 0811/พ.9254).
- **Certificate-signed electronic invoice/receipt, material error:** new number, **date of the new preparation**, no
  recall, wording "...ฉบับใหม่แทนฉบับเดิมเลขที่ ... ลงวันที่ ..", note in the tax report of the month of the new document
  (2023 notification ข้อ 6).
- **Value change after issue:** DN (ม.82/9) or CN (ม.82/10, ฉบับ 82) by a ม.82/3 registrant referencing an issued
  invoice; contents per ม.86/9-86/10 + ฉบับ 194/195 (registered buyer TIN/branch, invoices from 2558); issue in the event
  month or, if necessary, the next; may reference several invoices (ป.80/2542 ข้อ 4).
- **Cap:** no statutory cap found. Ham to rule whether TEAS 2 enforces a cumulative CN ≤ original as a design rule.
- **Paper receipt (ใบเสร็จ) cancellation:** no primary rule found; Ham to rule on the TEAS 2 procedure.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-08-1 (item 27): A, cumulative CN cap as a soft block with override and reason, a design rule. Reason: ป.80/2542 states no cap.
- D-08-3 (item 29): A, warn and require a necessity reason. Reason: ม.86/9–10 "ในกรณีจำเป็น".

Still open after round 1: D-08-2 / item 28, items 30, 31 and S-08-2 / ผ.28 (pending evidence).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-08-1 (item 27), amending round 1: a hard block per tax code with no override; the cumulative credit notes against an invoice never exceed its value and VAT per tax code; if the original is wrong, fix the invoice reference. Reason: a CN reduces the value of the original supply (ม.82/10, 86/10), so it cannot reduce output VAT beyond what was charged; an override would reopen the defect ADR-0002 closed. ADR-0011. 2026-12-09: the VAT cap counts the live CNs net of the live DNs, per tax code; the per-line credit cap is unchanged (Sana's reading of the round-2 ruling, consistent with its stated reason; Ham may veto): ADR-0014.

Still open in this note: D-08-2 / item 28, items 30, 31 and S-08-2 / ผ.28 (pending evidence).

## Implementation consequences
- Reissue workflow branches on channel: paper/PDF-not-certificate → copy original date; certificate-signed e-tax →
  today's date. Store original and replacement number/date and the creation timestamp separately.
- Edit lock after issue; only official address change (1-year window) as a signed correction.
- CN/DN: mandatory link to issued invoice(s), reason enum, original/correct/difference/VAT fields, event date, necessity
  reason when issued in the next month; buyer TIN/branch copied from the original.
- Tests: paper reissue keeps the original date; e-tax reissue uses today's date and prints "ลงวันที่" of the original;
  CN issued two months after the event is warned/blocked.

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
| 27 | D-08-1 | Ham ruling |
| 28 | D-08-2 | pending evidence |
| 29 | D-08-3 | Ham ruling |
| 30 | none (O-3 CN reason wording) | pending evidence |
| 31 | none | pending evidence |
| ผ.27 | S-08-1 | settled |
| ผ.28 | S-08-2 | pending evidence |
| ผ.29 | S-08-3 | settled |
| ผ.30 | S-08-4 | settled |

#### 27 — Cumulative CN cap vs original invoice
- Finding: ป.80/2542 states no monetary cap. ม.86/10 lets the note cite original value, correct value and difference, so a total above the original is illogical by nature. A cumulative cap and residual handling across several notes is a program consistency rule: soft block with override and reason, labelled a design rule. Built: per-line credit cap G3 (ADR-0002 context).
- Primary sources: ป.80/2542 https://www.rd.go.th/3574.html · ม.85–86 https://www.rd.go.th/5208.html
- Status: Ham ruling (2026-12-08, amended in round 2; research status was product choice)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-08-1 amended: a hard block per tax code, no override; if the original is wrong, fix the invoice reference (ADR-0011). Round 1 (2026-12-08, Sana's ruling pack): D-08-1 A: soft block with override and reason, labelled a design rule. Earlier: D-08-1 answered: matches Rec A (soft block, design rule). No recorded Ham outcome on the cap itself.

#### 28 — Cancel a wrong paper receipt
- Finding: ป.86/2542 ข้อ 25 is a tax-invoice rule; receipts (ใบรับ) have separate provisions (ม.105 ทวิ ff.) that RC says must be read. No primary rule found for a paper receipt. Mirroring the invoice procedure (recall, ยกเลิก mark, new number, reference) is a control practice. Checked against Ham 2026-10-16 (D-13 settlements are records without a legal series): unrelated.
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html · ม.105 ทวิ–จัตวา https://www.rd.go.th/5203.html
- Status: pending evidence
- Ham: D-08-2 partial: no primary rule yet; Rec A (Weak) stands as a control rule.

#### 29 — CN/DN dated after event month + 1
- Finding: Settled kernel: ม.86/9–10, issue in the event month or, when necessary, the next month; a later note may need an additional return (RC: judged case by case). Open: warn and require a necessity reason vs hard block is a product choice (Rec A: warn).
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ป.80/2542 https://www.rd.go.th/3574.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-08-3 A: warn and require a necessity reason. Earlier: D-08-3 answered on the kernel: matches Rec A (warn and require a reason). Consistent with Ham 2026-10-18 "a cross-month revise keeps its number": numbering of a revise is unrelated to the note's date check.

#### 30 — Reason wording printed on CN/DN
- Finding: Grounds in ม.82/9–10 and notice ฉบับ 82 are separate from the text that ม.86/9–10 requires on the note. MA lists extra reasons (CN: price calculated too high, short quantity, service contract cancelled or not provided, refund of advance or deposit, statutory compensation; DN: price calculated too low, service beyond agreement), but they are unverified against the notice: RC did not check them. Built list: RETURN, PRICE_REDUCTION, DISCOUNT, SERVICE_SHORT, PRICE_INCREASE, QTY_EXCESS, OTHER.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ม.80–82 https://www.rd.go.th/5206.html · ฉบับ 195 https://www.rd.go.th/48267.html
- Status: pending evidence
- Ham: none (no D-xx; research finding for list O-3 "CN reason wording")

#### 31 — Mixed correction: one note or CN + DN
- Finding: CN (ม.82/10) and DN (ม.82/9) are different documents with different effects; no source or ป.80/2542 clause allows one note with both increasing and decreasing lines. Separate CN and DN, rule-B VAT each. Open: showing several grounds net in one signed note needs contract-specific evidence (RC); also: product choice (Ham, signed combined note).
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ป.80/2542 https://www.rd.go.th/3574.html · ม.80–82 https://www.rd.go.th/5206.html
- Status: pending evidence
- Ham: consistent with ADR-0002 (2026-10-16): research agrees with separate CN + DN. Signed combined note stays Ham's choice; no D-xx.

#### ผ.27 — Cancel and reissue a paper invoice
- Finding: Recall original, mark ยกเลิก, keep with the copy, new number, original date, wording ป.86/2542 ข้อ 25(3), note in the report of the reissue month, no deadline (ruling 9254). RC: confirmed for paper.
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html · ข้อหารือ กค 0811/พ.9254 https://www.rd.go.th/25290.html
- Status: settled
- Ham: none

#### ผ.28 — E-signed invoice replacement
- Finding: Certificate-signed e-tax replacement: no recall, new number, date of the new preparation, wording "ฉบับใหม่แทนฉบับเดิมเลขที่ ... ลงวันที่ ..", noted in the report of the replacement month (2023 notification ข้อ 6). RC: for e-tax, compare the channel's file submission and reference-data rules.
- Primary sources: 2023 notification https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf · RD 02-2566 https://www.rd.go.th/fileadmin/user_upload/tortor/standard/STD-02-2566_Data_Retention_V01.00.0000.pdf
- Status: pending evidence
- Ham: none

#### ผ.29 — CN/DN grounds, contents, reporting month
- Finding: Grounds ม.82/9–10; contents ม.86/9–10 plus buyer TIN and branch from 2558 for registered buyers (ฉบับ 194, 195); issue in event month or next when necessary; one note may cite several invoices (ป.80/2542 ข้อ 4); seller reports in issue month, buyer in receipt month.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ป.80/2542 https://www.rd.go.th/3574.html · ฉบับ 195 https://www.rd.go.th/48267.html
- Status: settled
- Ham: none

#### ผ.30 — Address correction by strike-through
- Finding: Strike-through only after an official address change and within 1 year (ป.86/2542 ข้อ 12). Edit lock after issue; the official change is the only signed correction.
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html
- Status: settled
- Ham: none

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/fixtures/reason-codes.ts` — today 7 codes (Thai wording, OTHER prints typed text) → research: extend only after the notice text is read (item 30; MA's extra reasons unverified).
- `frontend/src/mocks/engine/corrections.ts` — holds the CN/DN plan (items 29, 30, 31) → research: warn plus necessity reason for a late note; keep separate CN and DN.
