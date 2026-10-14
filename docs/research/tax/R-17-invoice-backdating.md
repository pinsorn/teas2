# R-17: May a tax invoice be dated earlier than the day it is issued? Back-dating / late-issue rules and consequences; relation to the tax point

| Status | Spec refs | Effective date checked |
|---|---|---|
| Disagree → Ham | SP0 §6.3 | 2026-10-14 |

## Question
May a tax invoice carry a date earlier than the day it is actually produced? What are the rules and consequences of
late issue, and how does the invoice date relate to the tax point (R-09)? Answers: `raw/B1/claude.md`, `codex.md`,
`gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Invoice must be issued "ในทันที" at the tax point and dated on that day. Late issue → ม.89(5) 2x, ม.90/2(3), possibly ม.90/4. Penalty waived if VAT reported before audit notice (ป.81/2542). **A late instalment invoice must carry the tax-point (due) month** (กค 0811(กม.06)/พ.941) — the only support for a back-dated date. Cancel-reissue keeps the original date. Buyer may claim up to 6 months after the month following the invoice month (ฉบับ 4). | ม.78, 78/1, 82/3, 86, 86/4(7), 89(5), 90/2(3), 90/4(5); ฉบับ 4, 76; rulings 7621, 941, 724, 371; ป.81/2542 | Low-Medium |
| Codex | No general permission to create an invoice today and represent it as issued earlier. **Late first invoice: keep the true issue date; correct the tax accounting for the original tax point** (interpretive, no ruling found). Exceptions: paper cancel-reissue (original date), ใบแทน; **e-tax replacement uses the new date** (2023). Penalties ม.89(5), 90/2(3), 89(2)-(4), 89/1 (1.5 %/month, capped), 90(12). Penalty counting now under ป.163/2567 replacing ป.117/2545 (content unreadable). | ม.78-78/1, 86, 86/4(7), 89, 89/1, 90(12), 90/2(3); ป.86/2542 ข้อ 25-26; ฉบับ 36; 2023 e-tax notification ข้อ 6; ป.163/2567 | High (replacement rules); Medium (late first invoice) |
| AGY (Gemini) | Tax point, preparation date and printed date must be the same day. **Both back-dating and late-dating are prohibited**; the **sole lawful exception** is paper cancel-reissue with the original date. Advance issue is not back-dating (it moves the tax point). Output VAT belongs to the true tax-point month; additional ภ.พ.30; ม.89(3)-(5), 89/1, 90/2(3), 90/4. Relief "ท.ป. 81/2542". Buyer claim **within 6 months including the month of issue** (`invoice_month + 5`), endorsement per **ฉบับ 89 ข้อ 8**. | ม.78(1)(ค), 78/1(1)(ก), 82/3, 82/5(1), 86, 86/4(7), 89, 89/1, 90/2(3), 90/4; ป.86/2542 ข้อ 25-26; ฉบับ 89 ข้อ 7, 8, 14 | High |

## Agreement
**Disagree.** All three agree that the invoice is due immediately at the tax point (ม.86), that late issue exposes the
seller to ม.89(5) (2x) and ม.90/2(3), that output VAT belongs to the tax-point month, and that paper cancel-and-reissue
keeps the original date. They disagree on the core question — what date a late first invoice carries:

1. **Date on a late first invoice (the key split).**
   - Claude: the tax-point date (กค 0811(กม.06)/พ.941 says the July 2540 instalment invoice must be dated July 2540).
   - Codex: the true issue date; fix the return for the tax-point month; writing an earlier date does not cure lateness.
   - Gemini: neither is lawful; back-dating and late-dating are both prohibited, only cancel-reissue may carry an earlier date.
   Spot check: ruling 941 contains **both** readings — paragraph 1 says the invoice must bear the due month; paragraph 2
   treats an invoice issued in March 2541 as late (2x penalty) and lets the buyer claim it in the month received,
   which implies the actual date. Ruling 7621 (2560) allows a very late invoice whose contents reflect the tax-point date.
   Ham must rule.
2. **"Sole exception" claim.** Gemini says cancel-reissue is the only case where a document may bear an earlier date.
   Codex adds ใบแทน (ฉบับ 36) and notes the 2023 e-tax replacement uses the **new** date. Spot check confirms the
   2023 rule (see R-08), so Gemini's framing is incomplete.
3. **Buyer input-tax window (timing).** Claude: up to 6 months counted from the month after the invoice month.
   Gemini: 6 months including the issue month (`invoice_month + 5`). Spot check: ฉบับ 4 says
   "ไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี" — **Claude is right; Gemini's window is one month short.**
4. **Endorsement basis.** Gemini attributes "ถือเป็นภาษีซื้อในเดือนภาษี ..." to ฉบับ 89 ข้อ 8; it is in **ฉบับ 4 ข้อ 2**.
   ฉบับ 89 ข้อ 8 governs ordering of input documents.
5. **Penalty-relief basis (2024-2026 amendments).** Claude cites ป.81/2542; Gemini cites "ท.ป. 81/2542" (prefix differs);
   Codex cites ป.163/2567 replacing ป.117/2545. The RD ม.89 page (updated 08-07-2026) also lists ท.ป.348/2565,
   ป.163/2567, **ท.ป.369/2569 and ท.ป.370/2569 (2026)** — **none of the three models researched the 2026 orders.** Any
   waiver/reduction claim is provisional.
6. **Wrong citation in Claude.** The quote "ในวันที่ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น" attributed to กค 0702/พ./724
   at `https://rd.go.th/34722.html` — that page is ฎีกา 4167/2549 on fake invoices; the quote is not there.

## Primary-source spot check
Opened 2026-10-14; law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ข้อหารือ กค 0811(กม.06)/พ.941**, กรมสรรพากร, 9 Jun 2543, https://www.rd.go.th/23990.html — instalment invoice
  "จึงต้องลงวันเดือนปีของเดือนกรกฎาคม 2540"; if issued only in March 2541 → 2x penalty ม.89(5) and ม.90/2(3); no penalty
  if reported "โดยไม่ได้รับคำเตือน หรือคำเรียกตรวจสอบไต่สวนโดยตรงเป็นหนังสือ". Supports Claude's date reading and the penalty
  claims of all three; the same ruling also lets a late invoice be claimed in its receipt month.
- **ข้อหารือ กค 0702/พ./7621**, กรมสรรพากร, 24 Nov 2560, https://www.rd.go.th/27935.html — "ต้องจัดทำในทันทีที่ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น";
  late → "เบี้ยปรับตามมาตรา 89(5) ... ระวางโทษตามมาตรา 90/2 (3)"; contents "ณ วันที่ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น". Does
  not cite ม.90/4. Confirms Claude/Codex on penalties.
- **ประมวลรัษฎากร ม.89, 89/1, 90(12), 90/2(3), 90/4** (RD page updated 08-07-2026), https://www.rd.go.th/5209.html —
  ม.89(5): "มิได้จัดทำใบกำกับภาษีและส่งมอบให้แก่ผู้ซื้อสินค้าหรือผู้รับบริการ" → 2x; ม.89/1: "ร้อยละ 1.5 ต่อเดือน หรือเศษของเดือน",
  capped at the tax; ม.90/2(3): up to 1 month / 5,000 baht. ป.117/2545 marked "ยกเลิกโดย ป.163/2567"; 2026 orders
  ท.ป.369/2569 and ท.ป.370/2569 listed under ม.89 (content not shown). Confirms the penalty grounds all three cite.
- **คำสั่ง ป.163/2567**, กรมสรรพากร, ราชกิจจานุเบกษา เล่ม 141 ตอนพิเศษ 162 ง, 14 Jun 2567,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dn163A.pdf — text extraction yields corrupted glyphs (as Codex
  reported); title and clauses not legible. Existence confirmed, content unverified.
- **ประกาศอธิบดี เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4)**, signed 25 Dec 2534, effective 1 Jan 2535, amended by ฉบับ 76
  (1 May 2541), https://www.rd.go.th/3417.html — "แต่ต้องไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี"; endorsement
  "ถือเป็นภาษีซื้อในเดือนภาษี...". Confirms Claude; contradicts Gemini's window and its ฉบับ 89 attribution.
- **2023 e-tax notification ข้อ 6(1)** (see R-08) — replacement dated "ให้ตรงกับ วัน เดือน ปี ที่ได้จัดทำ" the new document.
  Confirms Codex.
- **https://www.rd.go.th/34722.html** — ฎีกา 4167/2549, not กค 0702/พ./724. Claude's citation wrong.

## Outcome
**Disagree → Ham.** Settled by the sources:

- The invoice must be prepared immediately at the tax point (ม.86) and show its issue date (ม.86/4(7)).
- Output VAT belongs to the tax-point month regardless of when the invoice is produced.
- Late issue: ม.89(5) 2x penalty and ม.90/2(3) criminal exposure; ม.89/1 surcharge on tax paid late.
- Paper cancel-and-reissue keeps the original date; certificate-signed e-tax replacement uses the new date.
- Buyer may claim input VAT up to 6 months counted from the month after the invoice month, with the ฉบับ 4 endorsement.

Ham must rule on:
(a) the date printed on a late first invoice — tax-point date (Claude, ruling 941 ¶1) vs actual issue date with a
late-issue flag (Codex; ruling 941 ¶2) vs block entirely (Gemini). Note for the ruling: 941's *directive* is the
tax-point date ("ต้องลงวันเดือนปีของเดือนกรกฎาคม 2540"); its March-2541 scenario describes the *penalised* consequence
of an invoice bearing its actual late date, not an endorsement of that practice;
(b) whether TEAS 2 shows any penalty-relief estimate before the 2024-2026 orders (ป.163/2567, ท.ป.369/2569,
ท.ป.370/2569) are researched — recommend no relief logic until then.

## Implementation consequences
- Separate immutable fields: tax-point date, printed document date, creation timestamp, reporting period.
- Default document date = today; earlier date only via cancel-reissue (paper) or a Ham-approved late-issue path.
- Late issue: flag "ออกล่าช้า", post output VAT to the tax-point month, prompt additional ภ.พ.30 if that month is filed.
- Buyer side: claim window = invoice month + 1 through invoice month + 6, endorsement text required when claimed late.
- Do not ship penalty-waiver estimates until the 2024-2026 orders are verified.
- Tests: late invoice posts VAT to the tax-point month; claim in invoice month + 6 accepted, + 7 rejected.
