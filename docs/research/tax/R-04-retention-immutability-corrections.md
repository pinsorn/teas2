# R-04: Retention periods (พ.ร.บ.การบัญชี vs ประมวลรัษฎากร), electronic-record immutability, correcting recorded entries

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 9, ผ.17, D-04-3 | SP0 §6.2 I5, §7.12 | 2026-10-14 |

## Question
How long accounting records and tax documents must be kept, and from which date (พ.ร.บ.การบัญชี พ.ศ. 2543 vs ประมวลรัษฎากร);
whether electronic records must be immutable; how a recorded entry may be corrected. Answers: `raw/B4/claude.md`,
`codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Books + vouchers ≥ 5 yrs from วันปิดบัญชี, DG may require > 5 ≤ 7 (ม.14); VAT reports/invoices ≥ 5 yrs from filing or report date, ≤ 7 by DG (ม.87/3), names the (1)/(2) sub-rules without stating them. Assessment horizon 2/5 yrs (ม.19), 10 yrs if no return (ป.พ.พ. 193/31). ม.13 วรรคสาม networked computer "ในราชอาณาจักร"; offshore hosting not covered. Loss notice 15 days (ม.15), presumption (ม.16), handover 90/180 days (ม.17). **Immutability: "no provision found"**; correction method not statutory — only ใบเพิ่มหนี้/ใบลดหนี้ for tax invoices. Receipt stubs not covered. | Accounting Act ม.13-17; DBD 2544 bookkeeping notice; ประมวลรัษฎากร ม.87/3, 86/9; rulings 0811(กม.04)/พ.17, 0811/8629, 0706/4151 | High (periods); Low (immutability) |
| Codex | Same 5/7-yr clocks; VAT docs also **+2 yrs after cessation**; **receipt stubs / daily small-receipt records 5 yrs (ม.105 ทวิ-105 ตรี)**; 10-yr exposure is policy, not minimum (0706/4151). **Posted entries must not be erased; corrections by adjusting entries + automatic correction report (VAT ฉบับ 89 ข้อ 11-12)**; e-storage integrity per ป.121/2545. Notes พ.ร.บ.ปรับเป็นพินัย 2565 penalty conversion. | Accounting Act ม.13-17, 20-21; ม.87/3; ม.105 ทวิ-ตรี; VAT ฉบับ 89; ป.121/2545; 0706/4151 | High (periods, correction); Medium (e-archive) |
| Gemini (Ham, Gemini app) | Same 5/7-yr clocks, +2 yrs after VAT cessation (ม.87/3(2)), receipt stubs 5 yrs citing **"ม.105 วรรคสาม"**; practical 7-10 yr window for loss years; **posted entries append-only, no delete/no trace-free edit, adjustment report (ฉบับ 89 ข้อ 12; ป.121/2545 ข้อ 6(1)(ค))**; e-tax docs per ประกาศอธิบดี ฉบับ 15. Adds a **manual-ledger rule (no scraping, single strike-through, sign and date) cited to Accounting Act ม.20, 39 and the DBD 2544 notice**; penalties "ม.31 ≤ 10,000" and "ม.33 6 months" for not reporting loss; cloud storage "accepted in modern practice". Act gazette 117/41 ก, 12 May 2543, in force 10 Aug 2543. | Accounting Act ม.7, 13-17, 20, 31, 38, 39; DBD 2544; ม.19, 21, 87/3, 88/6, 105; VAT ฉบับ 89; ป.121/2545; ประกาศอธิบดี ฉบับ 15 | High |

## Agreement
**Partial.** All three agree on the core clocks: books and accounting vouchers ≥ 5 years from the closing date (Accounting Act
ม.14 วรรคหนึ่ง), extendable by the DBD Director-General with ministerial approval to at most 7 years for a business type
(ม.14 วรรคสอง); VAT reports, tax invoices, copies and supporting documents ≥ 5 years from the return-filing date or report
date (ม.87/3), extendable by the RD Director-General to at most 7; 15-day loss notice (ม.15); 90-day handover on cessation
without liquidation (ม.17); the 10-year assessment exposure under ป.พ.พ. ม.193/31 is a risk horizon, not the statutory
minimum. They differ on:

1. **Immutability of electronic records (legal basis + conditions).** Claude: no provision found, append-only is only a design
   choice. Codex/Gemini: computerised VAT records may not be erased; corrections by added adjusting entries with an automatic
   correction report. Spot check: ประกาศอธิบดีฯ VAT ฉบับ 89 ข้อ 12(ข) "การแก้ไขรายการไม่ให้ใช้วิธีลบทิ้ง หรือล้างรายการออก";
   (ค) automatic correction report with document reference, date, time, user ID, count, amount; (ง) must refuse hiding that
   report. ป.121/2545 ข้อ 6(1)(ค) repeats the rule ("แก้ไขรายการนั้นๆ โดย ไร้ร่องรอยไม่ได้") for any Revenue-Code document
   kept electronically. **Codex/Gemini right; Claude missed both.** Scope matters for TEAS 2: ฉบับ 89 ข้อ 10 attaches the
   software standard to VAT reports kept "ด้วยระบบคอมพิวเตอร์" (VAT registrants); ป.121/2545 reaches any taxpayer storing
   Revenue-Code documents electronically. Neither is an Accounting-Act rule.
2. **VAT retention after cessation (timing).** Codex/Gemini: +2 years from cessation. Claude: names the sub-rules, does not state
   them. Spot check: ม.87/3(2) "...ที่ตนมีหน้าที่ต้องเก็บรักษาอยู่ในวันเลิกประกอบกิจการต่อไปอีกสองปี"; (3) is the ≤ 7-year power.
   **Codex/Gemini right.**
3. **Receipt stubs (scope + legal basis).** Codex: ม.105 ทวิ (stub/copy ≥ 5 years from issue) and ม.105 ตรี (daily record of
   small receipts ≥ 5 years). Gemini: same period but cites **"ม.105 วรรคสาม" — wrong citation**; the rule is ม.105 ทวิ วรรคหนึ่ง.
   Claude: omitted. Spot check confirms Codex (and adds ม.105 จัตวา: delivery-note copy ≥ 5 years from issue).
4. **Manual-ledger correction method (method + legal basis).** Gemini only: no scraping/correction fluid, single strike-through
   kept legible, signed and dated, citing Accounting Act ม.20, ม.39 and the DBD 2544 notice. Spot check: ม.20 is the duty to keep
   accounts true and per standards; ม.39 punishes false entries or edits "เพื่อให้ผิดความเป็นจริง"; the 2544 notice ข้อ 1-13
   (read in full) has no correction method. **Gemini's rule is unsupported by the cited sources** (it may be practice, not law).
   Claude's "no statutory correction method under the Accounting Act" is right for paper books.
5. **Penalty amounts (citations).** Gemini: ม.31 fine ≤ 10,000 for breaching ม.14; ม.33 prison ≤ 6 months for not reporting loss.
   Spot check: ม.31 (as converted by พ.ร.บ.ว่าด้วยการปรับเป็นพินัย 2565) — breach of ม.13, 14, 15 or 17 is a พินัย fine
   "ไม่เกินห้าพันบาท"; ม.33 punishes a **false** loss report. **Gemini wrong on both**; Codex correctly flags the พินัย conversion.
6. **Retention horizon in software (policy).** Gemini: auto-extend to 10 years when losses are carried forward or an audit is open.
   Claude/Codex: 5 is the floor, longer retention is a configurable policy / legal hold. No source makes 10 years a minimum (see
   0706/4151 below). Policy choice for Ham.
7. **Offshore / cloud hosting (condition).** Claude: ม.13 วรรคสาม deems networked keeping only for a computer "ในราชอาณาจักร";
   otherwise the inspector's permission route (ม.13 วรรคหนึ่ง-สอง). Gemini: "modern DBD and RD practice accepts cloud" — no
   source. Codex: needs its own approval. Spot check confirms the Kingdom limitation in the Act text. **Claude/Codex right;
   Gemini unsourced.**
8. **Minor citations.** Gemini places "no posting of sales without VAT" in ฉบับ 89 ข้อ 14(ฉ); it is **ข้อ 13(ฉ)**. Gemini's
   Gazette reference for the Act (117/41 ก, 12 May 2543 → in force 10 Aug 2543) was not verified (the DBD text gives only ม.2
   "เมื่อพ้นกำหนดเก้าสิบวัน").

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text; DBD/DIP PDFs extracted with PyMuPDF and read as text. Law stated as of
2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=` (its DBD PDF link `dbd.go.th/data-storage/attachment/90abc...` was
not used; the DBD-hosted Act below was read instead).

- **พระราชบัญญัติการบัญชี พ.ศ. ๒๕๔๓**, Parliament, given 4 May 2543, in force 90 days after Gazette publication (ม.2), DBD
  consolidated text: https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf — ม.14 "ไม่น้อยกว่าห้าปีนับแต่วันปิดบัญชี"
  (or until handover under ม.17), วรรคสอง "เกินห้าปีแต่ต้องไม่เกินเจ็ดปี"; ม.13 วรรคสาม networked computer "ในราชอาณาจักร";
  ม.15 notice "ภายในสิบห้าวัน"; ม.16 presumption of intent; ม.17 handover 90 days, extensions ≤ 180 days in total; ม.31 พินัย
  ≤ 5,000; ม.38-39 criminal penalties for destroying/falsifying. Confirms the common clocks; contradicts Gemini's penalty figures.
- **ประกาศกรมทะเบียนการค้า เรื่อง กำหนดชนิดของบัญชีที่ต้องจัดทำ ... พ.ศ. ๒๕๔๔**, อธิบดีกรมทะเบียนการค้า, 19 Jun 2544, in force the
  day after Gazette publication (ข้อ 2), amended ฉบับ 2 (2552) and ฉบับ 3 (2560), in DBD compilation
  https://www.dip.go.th/uploadcontent/boom_LAW/GNB_022.pdf — ข้อ 5-6 entry contents; ข้อ 7 posting deadlines (journals 15 days;
  ledgers 15 days after month end); ข้อ 12 keep "สำเนาเก็บไว้อย่างน้อย ๑ ฉบับ"; ข้อ 13(1) every entry backed by a voucher. **No
  correction or strike-through rule** — contradicts Gemini item 4.
- **ประมวลรัษฎากร ม.87/3**, RD law page (ปรับปรุงล่าสุด 08-07-2026), https://www.rd.go.th/5209.html — "ไม่น้อยกว่าห้าปี นับแต่วันที่ได้ยื่นแบบแสดงรายการภาษีหรือวันทำรายงาน";
  (1) temporary registrants ≤ 5 yrs as DG sets; (2) +2 years after cessation; (3) DG may require "เกินห้าปีก็ได้ แต่ต้องไม่เกินเจ็ดปี".
  No 2020-2026 amendment marked. Confirms all three on 5/7; Codex/Gemini on +2.
- **ประมวลรัษฎากร ม.105 ทวิ, 105 ตรี, 105 จัตวา**, https://www.rd.go.th/5203.html — ม.105 ทวิ stub/copy "ไม่น้อยกว่าห้าปีนับแต่วันที่ออกใบรับ"
  (พ.ร.ก. ฉบับ 5 พ.ศ. 2521, in force 31 Dec 2521); ม.105 ตรี daily small-receipt record ≥ 5 years from the record date (ฉบับ 30, in
  force 1 Jan 2535); ม.105 จัตวา delivery-note copy ≥ 5 years. Confirms Codex; Gemini's "ม.105 วรรคสาม" is a wrong citation.
- **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89)**, RD Director-General under ม.87 and ม.87/3 วรรคสอง, dated
  29 Apr 2542, in force 1 May 2542 (page updated 05-09-2025), https://www.rd.go.th/3374.html — ข้อ 10 software standards ก-ง for
  computerised VAT reports, each with (1) "จะแก้ไขรายการนั้น ๆ โดยไร้ร่องรอยไม่ได้"; ข้อ 12(ข)-(ง) as quoted above; ข้อ 13(ฉ) sales
  cannot post without VAT; ข้อ 14 access control and edit logs. Confirms Codex/Gemini.
- **คำสั่งกรมสรรพากร ที่ ป.121/2545**, RD, 26 Dec 2545, https://www.rd.go.th/13489.html — ข้อ 5(1) retrievable "โดยความหมายของข้อความไม่เปลี่ยนแปลง";
  ข้อ 5(4) printable immediately on an assessor's order; ข้อ 5(5) exportable monthly/per period; ข้อ 6(1)(ค) no trace-free edit,
  no deletion, adjusting entries, correction report; ข้อ 7-8 taxpayer is advised to notify the DG on form ภ.อ.11. Confirms
  Codex/Gemini; the ภ.อ.11 notice was raised by no model.
- **หนังสือ กค 0706/4151**, RD, 20 Apr 2550, https://www.rd.go.th/28312.html — VAT documents 5-7 years; where the Code sets no period
  (ม.23, 83/6, 91/16) the assessor may act "ภายใน 10 ปี" under ป.พ.พ. ม.193/31; books fall under the Accounting Act. Confirms the
  shared reading that 10 years is exposure, not the minimum.

## Outcome
**Partial → Ham.** Settled by the sources:

- Accounting records and vouchers: keep ≥ 5 years from the closing date of the accounting period (≤ 7 if DBD orders it for the
  business type; none found). VAT reports, tax invoices, copies and support: ≥ 5 years from the ภ.พ.30 filing date or report
  date; +2 years from cessation for records still held then; ≤ 7 by RD order. Receipt stubs/copies (ม.105 ทวิ), daily small-sale
  records (ม.105 ตรี) and delivery-note copies (ม.105 จัตวา): ≥ 5 years from issue/record date.
- Computerised VAT records (ฉบับ 89) and any Revenue-Code document kept electronically (ป.121/2545): no deletion and no
  trace-free edit after posting; corrections by additional adjusting entries showing before/after; an automatic correction
  report with document reference, date, time, user ID, count and amount that cannot be hidden; access control and edit logs;
  printable on demand; exportable per month/period.
- Tax invoices are not edited; they are corrected through ใบเพิ่มหนี้/ใบลดหนี้ or cancel-and-reissue (see R-08).
- Books may be kept on a networked computer elsewhere **in Thailand**; other places need the accounts inspector's permission.

Ham must rule on:
(a) whether TEAS 2 applies the ฉบับ 89 / ป.121 append-only standard to **all** tenants (non-VAT companies included) — the
   sources bind VAT registrants (ฉบับ 89) and electronic Revenue-Code records (ป.121); recommended, as no source forbids it;
(b) default retention horizon: legal floor (max of the clocks above) vs a 10-year policy default (Gemini) plus legal hold;
(c) hosting outside Thailand — not covered by ม.13 วรรคสาม; requires a Thailand-resident copy or an inspector permission route;
(d) whether the product prompts tenants to file ภ.อ.11 when they store tax documents only electronically (ป.121/2545 ข้อ 7-8).
Gemini's manual strike-through rule and penalty amounts are not adopted (unsupported / wrong).

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-04-1 / S-04-3 (ผ.16): A, the no-trace-free-edit standard applies to all tenants (accepted Rec of ผ.16, whose question is D-04-1). Reason: binding for the named regimes (ฉบับ 89 ข้อ 12; ป.121/2545 ข้อ 6(1)(ค)); no source forbids the wider scope.

Still open after round 1: D-04-2 (item 8, Round 2 candidate); D-04-3 with ผ.17 and D-04-4 / item 9 (pending evidence).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-04-2 (item 8): A, the retention floor is the longest applicable legal clock with a legal-hold flag; 10 years is a selectable tenant policy, not law. Reason: no source makes 10 years a minimum (กค 0706/4151).

Still open in this note: D-04-3 with ผ.17 and D-04-4 / item 9 (pending evidence).

## Implementation consequences
- Retention engine as data: per record class store `closing_date`, `filing_date`/`report_date`, `issue_date`, `cessation_date`,
  `extension_order`, `legal_hold`; `retain_until = max(applicable clocks)`; block hard delete before it. Tests: Dec 2569 tax
  invoice filed 15 Jan 2570 → ≥ 15 Jan 2575; FY 2569 ledger (close 31 Dec 2569) → ≥ 31 Dec 2574; VAT cessation 30 Jun 2573 with
  documents still in retention → ≥ 30 Jun 2575 or their own 5-year date, whichever is later (conservative reading: ม.87/3(2)
  says "ต่อไปอีกสองปี" and does not say whether it can shorten the 5-year clock).
- Posted journal lines immutable (no UPDATE/DELETE of financial columns); correction = reversing/adjusting entry linked to the
  original; correction report (ref, date, time, user, count, amount) with no hide option; access log for every edit.
- Export per month/period and on-demand print of retained documents.
- Loss/damage incident log with a 15-day countdown (ม.15).
- Spec §6.2 I5 / §7.12: replace "immutability as design choice" wording with the ฉบับ 89 ข้อ 12 / ป.121 ข้อ 6(1)(ค) citation.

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
| 8 | D-04-2 | Ham ruling |
| 9 | D-04-4 | pending evidence |
| ผ.14 | S-04-1 | settled |
| ผ.15 | S-04-2 | settled |
| ผ.16 | S-04-3 | Ham ruling |
| ผ.17 | S-04-4 | pending evidence |

#### 8 — Default retention horizon
- Finding: Accounts and vouchers at least 5 years from the closing date, max 7 if DBD orders (พ.ร.บ.การบัญชี ม.14). VAT reports, invoices, copies at least 5 years from filing or report date, +2 years after cessation, max 7 by RD order (ม.87/3). 10 years is not a legal minimum (กค 0706/4151); keep it as a tenant policy. Test: Dec 2569 invoice filed 15 Jan 2570 → keep until at least 15 Jan 2575; FY2569 ledger closed 31 Dec 2569 → at least 31 Dec 2574.
- Primary sources: พ.ร.บ.การบัญชี https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf · ม.87–90 https://www.rd.go.th/5209.html · กค 0706/4151 https://www.rd.go.th/28312.html · ม.105 ทวิ–จัตวา https://www.rd.go.th/5203.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-04-2 A: legal floor plus legal hold; 10 years a selectable tenant policy. Earlier: D-04-2 answered: matches Rec A (floor plus legal hold; 10 years selectable as a policy option).

#### 9 — ภ.อ.11 reminder for electronic-only storage
- Finding: ป.121/2545 ข้อ 7–8 refer to filing ภ.อ.11 for electronic keeping. RC: separate that process from the RD 02-2566 electronic-document standard and DBD accounting storage before showing a single warning to every company.
- Primary sources: ป.121/2545 https://www.rd.go.th/13489.html · RD 02-2566 https://www.rd.go.th/fileadmin/user_upload/tortor/standard/STD-02-2566_Data_Retention_V01.00.0000.pdf · พ.ร.บ.การบัญชี https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf
- Status: pending evidence
- Ham: D-04-4 partial: the form exists, applicability to each tenant unverified; Rec A (cheap reminder, Weak) is not yet confirmed.

#### ผ.14 — Accounts kept 5 years, max 7
- Finding: ม.14: at least 5 years from closing date, up to 7 if the DBD Director-General orders. Separate from VAT-document clocks.
- Primary sources: พ.ร.บ.การบัญชี https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf
- Status: settled
- Ham: none

#### ผ.15 — VAT reports and invoices 5 years
- Finding: ม.87/3: 5 years from filing or report date, +2 after cessation, max 7 by RD order; stubs, daily small sales records, delivery-note copies at least 5 years (ม.105 ทวิ–จัตวา). RC: keep the VAT clock apart from the accounts clock and the receipt rules. This note keeps the conservative reading of the cessation line.
- Primary sources: ม.87–90 https://www.rd.go.th/5209.html · ม.105 ทวิ–จัตวา https://www.rd.go.th/5203.html · กค 0706/4151 https://www.rd.go.th/28312.html
- Status: settled
- Ham: none

#### ผ.16 — No trace-free edits; correction report
- Finding: ฉบับ 89 ข้อ 12 and ป.121/2545 ข้อ 6(1)(ค): no deletion or trace-free edit of computerised VAT records or electronic Revenue-Code documents; corrections by adjusting entries plus an automatic correction report (reference, date, time, user, count, amount). RC: backup, access and storage differ by regime; scope beyond the binding regimes (all tenants) is a design decision.
- Primary sources: ประกาศ VAT 89 https://www.rd.go.th/3374.html · ป.121/2545 https://www.rd.go.th/13489.html · RD 02-2566 https://www.rd.go.th/fileadmin/user_upload/tortor/standard/STD-02-2566_Data_Retention_V01.00.0000.pdf
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-04-1 A (accepted Rec of ผ.16): no trace-free edits for all tenants. Earlier: D-04-1 is excluded from the accountant file; its Rec A (apply to all tenants) is not contradicted.

#### ผ.17 — 10 years not a minimum; books in Thailand
- Finding: 10 years is assessment exposure, not a retention minimum (กค 0706/4151). ม.13 ว.3: networked books must be on a computer in the Kingdom. RC: do not infer a right to use a foreign cloud from ม.13 alone.
- Primary sources: กค 0706/4151 https://www.rd.go.th/28312.html · พ.ร.บ.การบัญชี https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf · RD 02-2566 https://www.rd.go.th/fileadmin/user_upload/tortor/standard/STD-02-2566_Data_Retention_V01.00.0000.pdf
- Status: pending evidence
- Ham: D-04-3 (Thailand hosting, interim, open at SP3 Q6) answered in part: research supports Rec A (Thailand-resident copy or inspector permission), but the foreign-cloud question stays open.

**Implementation consequences (mock not changed in this session):**
- No mock file named by the research for these items. Retention default = floor (max of the clocks) plus legal hold, 10 years selectable. No single ภ.อ.11 warning for every company until applicability is checked.
