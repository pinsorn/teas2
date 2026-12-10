# R-17: May a tax invoice be dated earlier than the day it is issued? Back-dating / late-issue rules and consequences; relation to the tax point

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 35, ผ.36 | SP0 §6.3 | 2026-10-14 |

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

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-17-2 (item 36): B, show statutory penalty and surcharge rates only, no relief estimate. Reason: relief depends on tax type, conditions and effective date (ท.ป.81/2542 as amended by ท.ป.369/2569).

Still open in this note: D-17-1 / item 35 and S-17-3 / ผ.36 (pending evidence).

## Implementation consequences
- Separate immutable fields: tax-point date, printed document date, creation timestamp, reporting period.
- Default document date = today; earlier date only via cancel-reissue (paper) or a Ham-approved late-issue path.
- Late issue: flag "ออกล่าช้า", post output VAT to the tax-point month, prompt additional ภ.พ.30 if that month is filed.
- Buyer side: claim window = invoice month + 1 through invoice month + 6, endorsement text required when claimed late.
- Do not ship penalty-waiver estimates until the 2024-2026 orders are verified.
- Tests: late invoice posts VAT to the tax-point month; claim in invoice month + 6 accepted, + 7 rejected.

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
| 35 | D-17-1 | pending evidence |
| 36 | D-17-2 | Ham ruling |
| ผ.34 | S-17-1 | settled |
| ผ.35 | S-17-2 | settled |
| ผ.36 | S-17-3 | pending evidence |
| ผ.37 | S-17-4 | settled |

#### 35 — Date printed on late first invoice
- Finding: RC corrected the cited ruling: the link given as 0702/พ./7621 is 80/40495 (late invoice on a goods delivery); 0811(กม.06)/พ.941 is a hire-purchase case. Separate actual preparation date, tax-point month and reissue (ป.86 ข้อ 25). Output VAT stays in the tax-point month; late issue risks 2x penalty. This note reads ruling 941's directive as the tax-point date while its March 2541 scenario describes the penalised consequence of an actual-date invoice. MA leans to not back-dating.
- Primary sources: กค 0811(กม.06)/พ.941 https://www.rd.go.th/23990.html · 80/40495 https://www.rd.go.th/27935.html · ม.87–90 https://www.rd.go.th/5209.html
- Status: pending evidence
- Ham: D-17-1 partial: dates must be kept as separate fields (settled); which date is printed is not decided (A tax-point date vs B actual date flagged ออกล่าช้า); stays Weak, no reversal of Rec B proven.

#### 36 — Penalty-relief estimate on late invoice
- Finding: ม.89 and 89/1 separate penalty and surcharge. ท.ป.369/2569 amends parts of ท.ป.81/2542 (VAT penalty tiers unchanged per MA; adds ข้อ 5/1 for unregistered operators) and ท.ป.370/2569 concerns delegation. RC: check tax type, conditions and effective date before computing relief. Show statutory rates, no estimate.
- Primary sources: ม.87–90 https://www.rd.go.th/5209.html · ท.ป.81/2542 https://www.rd.go.th/3361.html · ท.ป.369/2569 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-17-2 B: statutory penalty and surcharge rates only, no relief estimate. Earlier: D-17-2 answered: matches Rec B (no estimate). MA has now read the 2024-2026 orders; RC still limits the use.

#### ผ.34 — Invoice immediately; VAT in tax-point month
- Finding: ม.86 and 86/4(7): invoice immediately at the tax point showing its issue date; output VAT belongs to the tax-point month whenever produced. RC: duty, actual issue date and penalty are separate facts.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html
- Status: settled
- Ham: none

#### ผ.35 — Penalties for late invoice
- Finding: ม.89(5) 2x penalty, ม.90/2(3) criminal exposure, ม.89/1 surcharge 1.5% per month capped. Check the amendments to ป.86 and the circumstances of each case.
- Primary sources: ม.87–90 https://www.rd.go.th/5209.html
- Status: settled
- Ham: none

#### ผ.36 — Cancel-reissue date: paper vs e-tax
- Finding: Paper cancel and reissue keeps the original date (ป.86 ข้อ 25); e-tax replacement carries the date of the new preparation (2023 notification ข้อ 6(1)). RC: confirm the e-tax channel requirement directly.
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html · 2023 notification https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf
- Status: pending evidence
- Ham: none

#### ผ.37 — Buyer input-VAT claim window 6 months
- Finding: ประกาศ 4 as amended by 76: claim up to 6 months from the month after the invoice month, with the endorsement "ถือเป็นภาษีซื้อในเดือนภาษี..."; invoice month + 5 is wrong. Test: claim at invoice month + 6 accepted, + 7 rejected. Consistent with built P-01.
- Primary sources: ประกาศ VAT 76 https://www.rd.go.th/3386.html · ประกาศ VAT 4 https://www.rd.go.th/3417.html
- Status: settled
- Ham: none (P-01 is consistent)

**Implementation consequences (mock not changed in this session):**
- No mock file named by the research for these items. Keep actual preparation date, tax-point month and reissue as separate fields; show statutory penalty rates only, no relief estimate.
