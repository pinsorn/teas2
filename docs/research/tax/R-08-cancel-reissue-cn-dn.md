# R-08: Cancelling and reissuing a wrong tax invoice / receipt; credit and debit notes (ม.86/9-86/10)

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I9, §6.5 G3 | 2026-10-14 |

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

## Implementation consequences
- Reissue workflow branches on channel: paper/PDF-not-certificate → copy original date; certificate-signed e-tax →
  today's date. Store original and replacement number/date and the creation timestamp separately.
- Edit lock after issue; only official address change (1-year window) as a signed correction.
- CN/DN: mandatory link to issued invoice(s), reason enum, original/correct/difference/VAT fields, event date, necessity
  reason when issued in the next month; buyer TIN/branch copied from the original.
- Tests: paper reissue keeps the original date; e-tax reissue uses today's date and prints "ลงวันที่" of the original;
  CN issued two months after the event is warned/blocked.
