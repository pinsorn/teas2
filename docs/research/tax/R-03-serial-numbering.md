# R-03: Serial-number rules for tax invoices and receipts (เล่มที่/เลขที่): gaps, cancelled numbers, monthly vs continuous series, per-branch series

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I4, §5.14 | 2026-10-14 |

## Question
What does the law require of tax-invoice and receipt numbering: is a gap allowed, what happens to cancelled numbers,
may a series restart monthly/yearly, and must each branch keep its own series? Answers: `raw/B1/claude.md`,
`codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Running number required, book number only if used (ม.86/4(4)). **No primary source found** on gaps, monthly vs continuous reset, or per-branch format; per-establishment series supported by ป.86/2542 ข้อ 15. Cancelled number stays in the series, never reused. Full invoices must be issued in sequential order (กค 0811/พ.9254). Recommends continuous default; reset as a tenant setting. | ม.86/4(4), 86/6, 86/9, 86/10; ป.86/2542 ข้อ 4(4), 9(2), 15, 25; ฉบับ 39 ข้อ 3; กค 0811/พ.9254; กค 0706/พ./1312 | Medium (number required); Low (gaps, resets) |
| Codex | Serial + book "if any" (ม.86/4(4)); receipts use ม.105 ทวิ(3) wording. **Monthly and customer-category series expressly allowed** (กค 0811/พ./11941, 27 Dec 2544). No primary rule that a gap invalidates later invoices; cancellation ≠ deletion (ป.86/2542 ข้อ 25). Per-branch series = inference only. | ม.86/4(4); ม.105, 105 ทวิ(3); กค 0811/พ./11941; ป.86/2542 ข้อ 25 | High (monthly/category); Medium (gaps); Low (branch, receipt resets) |
| AGY (Gemini) | Serial required for invoices (ม.86/4(4), 86/6(3)) and receipts (ม.105 ทวิ(3); DBD ประกาศ 2544 ข้อ 9(3)). Separate series by channel and **monthly/annual reset permitted** (cites กค 0811/พ./4076 and ฉบับ 89 ข้อ 4). **Numbers must have no unexplained gaps; software must have an immutable trail preventing gaps** (cites ฉบับ 89 ข้อ 7 and 14). Cancelled number kept and listed in the output-tax report. **Per-branch series mandatory** under ม.86 วรรคสาม. | ม.86 วรรคสาม, 86/4(4), 86/6(3), 105 ทวิ(3); ฉบับ 89 ข้อ 4, 7, 14; ฉบับ 34 (stamp duty); กค 0811/พ./4076; DBD ประกาศ 2544; ป.86/2542 ข้อ 25 | High |

## Agreement
**Partial.** All three agree: a serial number is required, book number only if books are used; a cancelled number is
retained, marked "ยกเลิก", never reused or deleted (ป.86/2542 ข้อ 25). Concrete differences for Ham:

1. **Monthly/periodic reset.** Claude: not decided by any source (Low). Codex: allowed, ruling กค 0811/พ./11941.
   Gemini: allowed, but cites กค 0811/พ./4076 and ฉบับ 89 ข้อ 4. Spot check: 11941 expressly allows monthly reset;
   4076 allows two series (cash/credit) but **does not address reset**; ฉบับ 89 ข้อ 4 concerns splitting the *reports*,
   not numbering. Codex's basis is correct; Gemini's conclusion holds only via a source it did not cite.
2. **Gap rule.** Claude and Codex: no primary rule found forbidding gaps. Gemini: gaps forbidden and software must
   prevent them, citing ฉบับ 89 ข้อ 7 and 14. Spot check: **ฉบับ 89 contains no gap rule; ข้อ 14 is about system
   security (flowcharts, passwords, user logs)**. Gemini's gap rule is unsupported by its cited source.
3. **Cancelled invoices in the output-tax report.** Gemini attributes this to ฉบับ 89 ข้อ 7(3); ฉบับ 89 does not mention
   cancelled invoices (ข้อ 7(3) is cash-register timing). The obligation does exist, but in ป.86/2542 ข้อ 25 (note the
   cancellation in the report of the month the new invoice is issued), which all three cite.
4. **Per-branch series.** Claude: supported by practice (ป.86/2542 ข้อ 15). Codex: inference only. Gemini: mandatory
   from ม.86 วรรคสาม. Spot check: ม.86 วรรคสาม says invoices are issued per establishment, which supports a per-branch
   series but does not literally prescribe a separate numbering series. Ham to decide.
5. **Sequential order.** Claude cites กค 0811/พ.9254: full invoices must be issued in sequence. Codex silent; Gemini
   asserts chronological order from ฉบับ 89 ข้อ 7 (that clause governs report-entry order, not numbering). 9254 confirmed.
6. **Receipts.** Codex and Gemini bring in ม.105 ทวิ(3) (ใบรับ numbering). Claude found no VAT rule for receipts. Gemini
   also cites a DBD 2544 notification via lawplayer.com (secondary host, not opened).

## Primary-source spot check
Opened 2026-10-14; law stated as of 2026-10-14. gemini.md URLs were unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.86 วรรคสาม** (Revenue Code, RD consolidation updated 16-09-2025), https://www.rd.go.th/5208.html —
  "ใบกำกับภาษีให้ออกเป็นรายสถานประกอบการ", unless the DG prescribes otherwise. ม.86/4(4) requires serial number and book
  number if any. Says what the models claim on per-establishment issue; does not mention gaps or resets.
- **ข้อหารือ กค 0811/พ./11941**, กรมสรรพากร, 27 Dec 2544, https://www.rd.go.th/25210.html — facts: reset monthly (05/001,
  06/001) and series by customer type; decision: "สามารถกระทำได้โดยไม่มีความผิดแต่อย่างใด" if ม.86/4 items complete.
  Confirms Codex.
- **ข้อหารือ กค 0811/พ./4076**, กรมสรรพากร, 17 May 2545, https://www.rd.go.th/25038.html — "แยกหมายเลขลำดับของใบกำกับภาษีเป็น 2 ชุดนั้นสามารถกระทำได้"
  (cash vs credit). **Does not address monthly reset** — Gemini over-reads it.
- **ประกาศอธิบดี เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89)**, กรมสรรพากร, signed 29 Apr 2542, effective 1 May 2542,
  https://www.rd.go.th/3374.html — ข้อ 4 allows reports split "แยกออกเป็นแต่ละแผนกของสินค้าหรือบริการ"; ข้อ 14 lists security
  controls such as password-use logs. **No clause requires gap-free numbering or software gap prevention; no clause
  on cancelled invoices.** Gemini's citations of ข้อ 7 and ข้อ 14 for a gap rule are wrong.
- **ข้อหารือ กค 0811/พ.9254**, กรมสรรพากร, 20 Sep 2544, https://www.rd.go.th/25290.html — "การออกใบกำกับภาษีแบบเต็มรูปจะต้องออกเรียงตามลำดับที่ได้ออกไปก่อนหน้าแล้ว".
  Confirms Claude.
- **คำสั่ง ป.86/2542 ข้อ 25(3)**, กรมสรรพากร, 19 Jul 2542, https://www.rd.go.th/3568.html — cancellation is noted in the
  output-tax report of the month the new invoice is issued; new invoice gets a new number. Confirms the shared point.

No 2020-2026 amendment touching numbering was found on the pages opened.

## Outcome
**Provisional pending Ham.**

- Every tax invoice, DN and CN carries a serial number; book number only if books are used (ม.86/4(4), 86/9, 86/10).
- Invoices are issued per establishment (ม.86 วรรคสาม); full invoices issued in sequence (กค 0811/พ.9254).
- Monthly reset and separate series by customer category or cash/credit are permitted if every invoice is complete
  (กค 0811/พ./11941; กค 0811/พ./4076).
- A cancelled number stays in its series, marked ยกเลิก, retained with its copy, and noted in the output-tax report of
  the month of the replacement (ป.86/2542 ข้อ 25). Never reused or deleted.
- No primary source found that makes an unexplained gap unlawful per se. Ham to rule whether TEAS 2 treats a gap as a
  hard error (Gemini, unsupported) or a reconciliation warning (Claude/Codex).
- Ham to rule whether per-branch series is mandatory (Gemini) or the default (Claude/Codex).

## Implementation consequences
- Number allocated atomically at issue, not at draft. Uniqueness key: issuer + establishment + document type + series + number.
- Series policy per tenant: continuous, yearly or monthly reset, with a period prefix when resetting.
- Default one series per establishment and document type.
- Cancel = status change; number never freed. Gap report before month-end, each gap explained (cancelled/voided/failed allocation).
- Block saving a normal invoice dated earlier than the latest issued invoice in its series (links R-17).
- Tests: monthly reset produces unique printed numbers; cancelled number never reissued; gap report lists cancelled
  numbers as explained.
