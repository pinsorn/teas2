# R-03: Serial-number rules for tax invoices and receipts (เล่มที่/เลขที่): gaps, cancelled numbers, monthly vs continuous series, per-branch series

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: ผ.12 | SP0 §6.2 I4, §5.14 | 2026-10-14 |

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

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-03-1 (item 6): B, gap report with each gap explained; not a hard error. Reason: no source makes a gap an offence; cancelled numbers stay marked ยกเลิก (ป.86/2542 ข้อ 25).
- D-03-2 (items 7, ผ.11): research replaces Rec A; a separate series per branch is a setting, not mandatory; issue per establishment is required. Reason: ม.86 ว.3 requires per-establishment issue and prescribes no series.

Still open in this note: S-03-3 / ผ.12 (pending evidence).

## Implementation consequences
- Number allocated atomically at issue, not at draft. Uniqueness key: issuer + establishment + document type + series + number.
- Series policy per tenant: continuous, yearly or monthly reset, with a period prefix when resetting.
- Default one series per establishment and document type.
- Cancel = status change; number never freed. Gap report before month-end, each gap explained (cancelled/voided/failed allocation).
- Block saving a normal invoice dated earlier than the latest issued invoice in its series (links R-17).
- Tests: monthly reset produces unique printed numbers; cancelled number never reissued; gap report lists cancelled
  numbers as explained.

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
| 6 | D-03-1 | Ham ruling |
| 7 | D-03-2 | Ham ruling |
| ผ.10 | S-03-1 | settled |
| ผ.11 | S-03-2 | Ham ruling |
| ผ.12 | S-03-3 | pending evidence |
| ผ.13 | S-03-4 | settled |

#### 6 — Invoice-number gap: error or report
- Finding: Serial number required (ม.86/4(3)); cancelled number stays marked ยกเลิก and is never reused (ป.86/2542 ข้อ 25). ฉบับ 89 contains no gap rule (ข้อ 14 is system security). A gap is not an offence by itself; an unexplained gap draws scrutiny. Month-end gap report, each gap explained.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ประกาศ VAT 89 https://www.rd.go.th/3374.html · ป.86/2542 https://www.rd.go.th/3568.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-03-1 B: gap report, each gap explained; not a hard error. Earlier: D-03-1 answered: matches Rec B (warning plus explanation). Consistent with Ham 2026-10-18 "a cross-month revise keeps its number": a revise creates no gap.

#### 7 — Number series per branch
- Finding: ม.86 ว.3 issue per establishment confirmed. No source requires a separate running series per branch. Uniqueness key issuer + establishment + document type + series + number; one series per establishment by default. Research leans to B (default); the key shape of Rec A stays valid.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ป.86/2542 https://www.rd.go.th/3568.html · ประกาศ VAT 89 https://www.rd.go.th/3374.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-03-2: a separate series per branch is a setting, not mandatory; issue per establishment is required. Earlier: D-03-2 partial: research does not prove the "mandatory" reading of Rec A (leans B). Consistent with SP4.2 Q-D6 (Ham 2026-10-27, interim: branch fixed at 00000 until SP-R rules; both answers become a setting).

#### ผ.10 — Serial number; book number only if books
- Finding: Serial number on tax invoice, DN and CN; book number only if books are used (ม.86/4(3), 86/9, 86/10).
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html
- Status: settled
- Ham: none

#### ผ.11 — Per-establishment issue; full invoices in sequence
- Finding: ม.86 ว.3 issue per establishment; ruling 9254: full invoices issued in the order already issued. RC: establishment is a legal dimension; a rule for separate series or restart is not shown by the sources it read. MA warns that 9254 is cited for numbering; this note's spot check quotes it as confirming sequence.
- Primary sources: ม.85–86 https://www.rd.go.th/5208.html · ข้อหารือ กค 0811/พ.9254 https://www.rd.go.th/25290.html · ประกาศ VAT 89 https://www.rd.go.th/3374.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — with D-03-2: a separate series per branch is a setting; issue per establishment is required. Earlier: follows D-03-2 (a setting); no Ham outcome beyond the Q-D6 holding rule.

#### ผ.12 — Monthly reset; series by customer or cash/credit
- Finding: Primary text supports it: ruling 11941 (monthly reset and customer-type series allowed if every invoice is complete) and ruling 4076 (cash and credit series allowed; says nothing about reset), both opened in this note. RC did not confirm them from its own sources and grades ผ.11–12 จำกัด, so not locked; implement as a tenant setting. ฉบับ 89 ข้อ 4 concerns splitting reports, not numbering.
- Primary sources: กค 0811/พ./11941 https://www.rd.go.th/25210.html · กค 0811/พ./4076 https://www.rd.go.th/25038.html · ประกาศ VAT 89 https://www.rd.go.th/3374.html
- Status: pending evidence
- Ham: none

#### ผ.13 — Cancelled number stays; noted at reissue
- Finding: Cancelled number stays in the series, marked ยกเลิก, kept with its copy, never reused, noted in the output-tax report of the replacement month (ป.86/2542 ข้อ 25).
- Primary sources: ป.86/2542 https://www.rd.go.th/3568.html
- Status: settled
- Ham: none; consistent with "a reissue takes a new number in the new period; cancelled numbers stay" (SP4.2) and with the 2026-10-18 ruling.

**Implementation consequences (mock not changed in this session):**
- No mock file named by the research for these items. Number-gap audit (RP3) is already built; warning plus explanation is acceptable. Branch series: no change, both answers stay a setting.
