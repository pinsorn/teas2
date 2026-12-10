# R-15: DBD prescribed financial-statement format for NPAEs and its relation to the ภ.ง.ด.50 schedules

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 70 | SP0 §5.4 | 2026-10-14 |

## Question
Which DBD notice currently prescribes the line items (รายการย่อ) of an NPAE limited company's financial statements, what the
lines are, how they relate to the ภ.ง.ด.50 schedules, and which account classes the chart of accounts therefore needs.
Answers: `raw/B4/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | ประกาศ DBD กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566, signed 27 Oct 2566, RG 140 ตอนพิเศษ 288 ง **17 Nov 2566**, periods from 1 Jan 2567 (ข้อ 9), repeals 2554/2559/2562. บริษัทจำกัด → แบบ 2 (NPAE basis); PAE or voluntary TFRS for PAEs → แบบ 3. Nine P&L presentations (ข้อ 6); **omit inapplicable lines (ข้อ 7)**; follow TFRS where it differs (ข้อ 8). Transcribes แบบ 2 balance sheet 1.1-5.7 and P&L by nature 1-15 / by function 1-12. **Cash-flow status unresolved** (table glyphs lost). ภ.ง.ด.50 schedules 1-9 from the **2562** instructions; schedule 9 "ห้ามแก้ไขหรือเพิ่มเติมรายการขึ้นใหม่". Account classes: DBD line map + schedule-9 buckets + tax attributes. | DBD 2566 notice + annex; DBD explanatory note; Accounting Act ม.11; Ins50 (2562 ed.); ม.68, 68 ทวิ | Medium-High |
| Codex | Same notice, dates (17 Nov 2566) and applicability; DBD prescribes presentation, not a chart of accounts; แบบ 2 for NPAE limited companies; grouped index only (no line transcription). Package: financial position, P&L, changes in equity, notes, comparatives; **cash flow and consolidated not universally required**. ภ.ง.ด.50 is a separate return (2568 instructions, file dated 30 Jan 2569). Notes the explanatory PDF carries draft markings. Two versioned mappings (TB → DBD, workpapers → ภ.ง.ด.50). | DBD 2566 notice + note; Accounting Act ม.11; TFAC NPAE (ปรับปรุง 2565); Ins50 2568 ed. | High (notice); Medium (line coverage) |
| Gemini (Ham, Gemini app) | Same notice, signed 27 Oct 2566, but **RG "14 November 2023"**; note "updated 17 March 2025". แบบ 2; statements incl. **cash flow optional**; omission of inapplicable lines under **"ข้อ 5"**. Full แบบ 2 line table mapped to ภ.ง.ด.50 schedule 9 and schedules 3-8, incl. equity mapping "ข้อ 1 ทุนจดทะเบียน, ข้อ 2 ทุนที่ชำระแล้ว, ข้อ 3 กำไรสะสม (จัดสรร/ยังไม่จัดสรร), ข้อ 4 อื่นๆ"; schedule 7 with 23 SG&A lines; lists "what changed" in 2566 (biological assets etc.). Four attributes per account. | DBD 2566 notice (dbd.go.th/law/2128) + note; Ins50 2568 ed. | High |

## Agreement
**Partial.** All three agree: the governing notice is ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566,
issued under Accounting Act ม.11 วรรคสาม, signed 27 Oct 2566, applying to financial statements for periods beginning on/after
1 Jan 2567 and repealing the 2554 notice and its 2559/2562 amendments; a บริษัทจำกัด that is an NPAE uses **แบบ 2**; a PAE or an
NPAE opting for TFRS for PAEs uses แบบ 3; DBD prescribes presentation lines, not a numbered chart of accounts; ภ.ง.ด.50 is a
separate return whose schedules need their own mapping, with accounting profit reconciled to taxable profit. They differ on:

1. **Gazette date (legal basis).** Claude/Codex: 17 Nov 2566. Gemini: 14 Nov 2023. Spot check: page header "เล่ม ๑๔๐ ตอนพิเศษ
   ๒๘๘ ง ... ๑๗ พฤศจิกายน ๒๕๖๖", pp. 24-26. **Gemini wrong.**
2. **Clause allowing omission of inapplicable lines (legal basis).** Claude: ข้อ 7. Gemini: ข้อ 5. Spot check: ข้อ 7 "ให้งดเว้นไม่ต้อง
   แสดงรายการย่อที่ไม่มีดังกล่าว"; ข้อ 5 is the six P&L choices for แบบ 3 users; ข้อ 6 the nine choices for แบบ 1, 2, 4, 5.
   **Claude right; Gemini wrong citation.**
3. **Cash-flow statement and consolidated statements for บริษัทจำกัด (conditions).** Claude: unresolved. Codex: not universally
   required. Gemini: cash flow optional. Spot check (DBD explanatory note table, rendered): บริษัทจำกัด — financial position,
   P&L, changes in equity, comparatives, notes ✓ required; comprehensive income, **cash flow** and consolidated/equity-method
   statements ☑ "เป็นทางเลือกสำหรับกิจการ NPAEs". **Codex/Gemini right; Claude's open point closed.** Note: the RD ภ.ง.ด.50
   attachment list still names "งบกระแสเงินสด" (item 4) — attach it only if prepared (reading; not stated).
4. **ภ.ง.ด.50 schedule 9 equity and liability buckets (line items).** Claude (2562 ed.): equity = issued and paid-up capital;
   other; retained earnings or deficit. Gemini maps to "ทุนจดทะเบียน / ทุนที่ชำระแล้ว / กำไรสะสม จัดสรรแล้ว-ยังไม่ได้จัดสรร / อื่นๆ" and
   current liability (3) as "short-term loans and current portion of long-term loans". Spot check (2568 instructions): equity
   "(1) ทุนที่ออกและชำระแล้ว (2) อื่นๆ (3) กำไรสะสม / ขาดทุนสะสม"; current liabilities (1) overdrafts and short-term bank loans
   (2) เจ้าหนี้การค้า (3) "เงินกู้ยืม" (4) other; non-current (1) long-term loans (2) other. **Claude right; Gemini's equity mapping
   (registered capital, appropriated split) does not exist on the form.** Assets match all: current (1) cash and equivalents,
   (2) trade receivables net, (3) inventory, (4) other; non-current (1) long-term loans to related persons/directors/
   shareholders/employees, (2) land and buildings net, (3) other depreciable assets net, (4) lease / right-of-use, (5) other.
5. **ภ.ง.ด.50 edition (timing).** Claude used the 2562 instructions; Codex/Gemini the 2568 edition (periods from 1 Jan 2568).
   Spot check: 2568 edition opened — schedule 7 has items 1-23 plus total 24 (incl. 2 ค่าตอบแทนกรรมการ, 8 ค่ารับรอง, 13 ค่าทำบัญชี,
   14 ค่าสอบบัญชี, 21 depreciation, 23 double-deductible items); schedule 9 as above; opening rule "ห้ามแก้ไขหรือเพิ่มเติมรายการ
   ขึ้นใหม่". Gemini's schedule 7 list matches in substance.
6. **Level of line detail (scope).** Claude transcribed แบบ 2 lines; Codex gave a grouped index only and says to use the annex;
   Gemini gave a full table. Spot check of annex p. 2-1 (balance sheet 1.1-1.10, 2.1-2.11) matches Claude's transcription;
   the multi-step P&L, equity statement and notes pages were not transcribed by any model.
7. **Unverified extras.** Gemini: explanatory note "updated 17 March 2025" (the file read carries "ชุดล่าสุด – ธัญพร 26-09-66",
   a draft-style marking Codex flagged); list of 2566 changes vs 2554 (biological assets added, receivables combined, etc.) — not
   compared with the repealed notice.

Currency: no newer รายการย่อ notice was found (dbd.go.th/law is JavaScript-rendered and could not be read; a web search on
2026-10-14 found only the 2566 notice and 2568/2569 filing-deadline news). Treat "no amendment after 17 Nov 2566" as not
contradicted, not proven.

## Primary-source spot check
Method: DBD PDFs downloaded with curl; the notice's text layer is broken (custom font), so pages 1-3 and annex p. 2-1 were
rendered to images and read visually; the explanatory-note table rendered likewise. RD PDF extracted as text. Law stated as of
2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. ๒๕๖๖**, รองอธิบดี จิตรกร ว่องเขตกร รักษาราชการแทน อธิบดี,
  with the Commerce Minister's approval, signed 27 Oct 2566, ราชกิจจานุเบกษา 140 ตอนพิเศษ 288 ง pp. 24-26, 17 Nov 2566,
  https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf — ข้อ 1 repeals 2554 (28 Sep 2554), ฉบับ 2 (11 Oct 2559),
  ฉบับ 3 (26 Dec 2562); ข้อ 2(2) "บริษัทจำกัด ต้องมีรายการย่อตามที่กำหนดในแบบ ๒"; ข้อ 3-4 PAE / voluntary TFRS for PAEs → แบบ 3;
  ข้อ 6 nine presentations; ข้อ 7 omit; ข้อ 8 follow TFRS, aggregate, disclose in notes; ข้อ 9 "รอบปีบัญชีเริ่มต้นในหรือหลังวันที่
  ๑ มกราคม พ.ศ. ๒๕๖๗". Annex แบบ 2 p. 2-1 lines as listed by Claude.
- **คำชี้แจงประกาศกรมพัฒนาธุรกิจการค้า ... พ.ศ. ๒๕๖๖**, DBD, file marked 26-09-66,
  https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf — §1.2 แบบ 1, 2, 4, 5 built on TFRS for NPAEs; §2.2(1)
  table as in Agreement 3.
- **วิธีกรอกแบบ ภ.ง.ด.50 สำหรับรอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่ 1 มกราคม พ.ศ. 2568**, RD,
  https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf — schedules 7 and 9 and attachment list (ใบแนบ, บัญชีงบดุล, บัญชีทำการ
  and P&L with details, งบกระแสเงินสด, annual report) as in Agreement 3-5.
- **พระราชบัญญัติการบัญชี พ.ศ. ๒๕๔๓ ม.11**, https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf — basis for
  the notice (named in its preamble "มาตรา ๑๑ วรรคสาม").

## Outcome
**Partial → Ham.** Settled by the sources:

- A Thai บริษัทจำกัด reporting under TFRS for NPAEs prepares statements with the แบบ 2 line items of the DBD 2566 notice for periods
  from 1 Jan 2567: financial position, P&L (one of nine presentations), changes in equity, notes, comparatives required; cash flow,
  comprehensive income, consolidated/equity-method statements optional. Inapplicable lines are omitted (ข้อ 7); TFRS-required
  extra lines are aggregated into the nearest prescribed group with note detail (ข้อ 8).
- ภ.ง.ด.50 (2568 ed.) has fixed schedules that may not be edited or extended; schedule 9 is coarser than แบบ 2 in some places and
  finer in others (land & buildings vs other fixed assets vs right-of-use; related-party long-term loans; trade AR/AP separate
  from other receivables/payables).
- Each GL account therefore needs a แบบ 2 line, a ภ.ง.ด.50 schedule line, current/non-current status and a tax attribute; DBD and
  RD numbering are not the TEAS 2 chart of accounts.

Ham must rule on:
(a) which of the nine P&L presentations TEAS 2 supports in v1 (by nature 1-15 and by function single-step 1-12 are transcribed;
   multi-step, equity statement and notes still need transcription from the annex);
(b) whether TEAS 2 produces the optional cash-flow statement (RD lists it as a ภ.ง.ด.50 attachment);
(c) whether to treat the 2566 notice as current without a primary DBD index check (the DBD law page could not be read).

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-15-1 (item 68): DBD P&L format 2.7 (Ham 2026-10-17); Rec A (2.1 + 2.4) is not adopted. Reason: the notice lets a company choose one of nine (ข้อ 6).
- D-15-2 (item 69): B, no cash-flow statement in v1. Reason: optional for NPAEs.
- Item 71: keep as built. Reason: placement and the close control are design (RC ข้อ 71).
- Item 72 (supersedes the 2026-10-18 group 08 "kept as built" for presentation): the ledger stays as built; wrong-side balances are reclassified only in statement presentation, with no netting: an overdraft shows as a liability; a debit-balance payable shows as an asset when it is a prepayment or claim. Reason: DBD form 2 line 3.1; TFRS for NPAEs.

Still open in this note: D-15-3 / item 70 (pending evidence).

## Implementation consequences
- Mapping tables as versioned data: `dbd_form2_line` (BS 1.1-5.7; P&L nature 1-16, function 1-12 …), `pnd50_line` (schedules 3-9,
  2568 ed.), `current_flag`, `tax_attribute`. Block closing when a posting account with a balance is unmapped.
- Seed chart of accounts with separate accounts for: trade vs other receivables/payables; land & buildings vs other fixed assets
  vs right-of-use; loans to related persons/directors/shareholders/employees; directors' remuneration, entertainment, accounting
  fee, audit fee, depreciation (schedule 7 standalone rows).
- Tests: trial balance → แบบ 2 balance sheet totals equal ภ.ง.ด.50 schedule 9 totals; an empty line is omitted; equity split into
  paid-up capital / other / retained earnings for schedule 9.
- Spec §5.4: cite the DBD 2566 notice (RG 140 ตอนพิเศษ 288 ง, 17 Nov 2566) and the 2568 ภ.ง.ด.50 instructions; mark the version on
  every export.

### Accountant research 2026-12

Research of 2026-12-07/08 on the accountant questions (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08.
Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).
Every row: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md). Ham's open list: [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).
Ham rulings of 2026-12-08 are recorded in the Outcome and the item blocks; the 2026-10-18 group 08 outcome on item 72 is superseded for presentation; other recorded Ham outcomes in this note are unchanged. In the item blocks, a "Ham:" line names the Ham decision point the item touches;
"D-xx answered" means the research answers it, not that Ham has decided. Ham decides in HAM-RULINGS-2026-12.md.

| Item | Maps to | Status |
|---|---|---|
| ข้อ 68 P&L presentations in v1 | D-15-1 | Ham ruling |
| ข้อ 69 cash-flow statement | D-15-2 | Ham ruling |
| ข้อ 70 is the 2566 notice current | D-15-3 | pending evidence |
| ข้อ 71 placement of 5100 / 5120 / 3900 | none | Ham ruling |
| ข้อ 72 wrong-side balances | none | Ham ruling |
| ผ.66 notice 2566 and form 2 | S-15-1 | settled |
| ผ.67 required statements, nine formats | S-15-2 | settled |
| ผ.68 omitted lines, TFRS extras | S-15-3 | settled |
| ผ.69 ภ.ง.ด.50 schedules fixed | S-15-4 | settled |

#### 68 — P&L presentations supported in v1
- Finding: The 2566 notice (ข้อ 6) lets a company pick one of nine presentations; no source says which SMEs use most. Ham's 2026-10-17 ruling (2.7, by function, multi-step) is consistent with MA, which advises adding the multi-step form. D-15-1 Rec A listed 2.1 and 2.4. Not a conflict.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-15-1: DBD P&L format 2.7 (Ham 2026-10-17); Rec A (2.1 + 2.4) not adopted. Earlier: product choice; D-15-1 answered: partial. Ruling 2.7 differs from the Rec A pair (2.1 + 2.4); the research does not contradict the ruling.

#### 69 — Cash-flow statement for non-public entities
- Finding: Under TFRS for NPAEs and the DBD notice the cash-flow statement is optional for NPAEs within the standard scope (check duties of specialised businesses, RC); the ภ.ง.ด.50 attachment list names it, so attach it when the company prepared one. Whether TEAS 2 drafts it is a product decision.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf · https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf · https://acpro-std.tfac.or.th/standard/2/-NPAEs
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-15-2 B: no cash-flow statement in v1; attach only if the company prepared one. Earlier: D-15-2 answered: partial. Optionality settled, v1 scope open; matches Rec B.

#### 70 — Is the 2566 DBD notice still current
- Finding: No newer notice was found by web search; the DBD law index is JavaScript-rendered and unreadable, so "not contradicted, not proven". Tie the claim to the check date and entity type; stamp the notice version on every export and keep a manual check task.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf · https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf
- Status: pending evidence
- Ham: D-15-3 answered: matches Rec A (version stamp plus manual check); not closed.

#### 71 — Line placement of 5100 / 5120 / 3900
- Finding: The statement face has one line "ต้นทุนขายหรือต้นทุนการให้บริการ"; service-firm professional fees may be service cost, so 5120 needs a per-company mapping. 3900 is a clearing account; after substance review it must be cleared before issuing statements. Blocking the close on 3900 is an internal-control proposal, not law. Consistent with Ham's "DBD gross profit as built".
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf · https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — keep as built. Earlier: product choice (no recorded ruling; 3900 / 5100 / 5120 sit on the O-3 ledger-carry list, not on the interim list).

#### 72 — Wrong-side balances in the DBD balance sheet
- Finding: An overdraft is a liability (form 2 line 3.1); a debit-balance payable is an asset when it is a prepayment or a claim; no netting; check per party or item. Sana recommends keeping the ledger as built and reclassifying only in the statement presentation (product choice).
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf · https://acpro-std.tfac.or.th/standard/2/-NPAEs
- Status: Ham ruling (2026-12-08; research status was conflicts with a Ham ruling)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — the ledger stays as built; wrong-side balances are reclassified only in statement presentation, no netting (overdraft as a liability; debit-balance payable as an asset when a prepayment or claim); supersedes the 2026-10-18 group 08 "kept as built" for presentation. Earlier: CONFLICT — needs Ham re-ruling: wrong-side balances kept as built, 2026-10-18 (group 08).
- Dated note 2026-12-09: **Ham ruling 2026-12-09**: correct-at-origin rule — a mis-recorded balance is corrected at its originating entry; reclassification in the working paper is only for a correct balance whose presentation changes (for example an overdraft shown as a current liability).
- Dated note 2026-12-09 (10:56): **Ham ruling 2026-12-09** — supersedes (refines) the "corrected at its originating entry" wording of f7d91c9: a mis-recorded balance is corrected by an adjusting entry (reverse it and re-post); a posted entry is never edited. Working-paper reclassification remains only for a correct balance whose presentation changes.

#### ผ.66 — DBD notice 2566 and form 2
- Finding: The notice (RG 140 ตอนพิเศษ 288 ง, 17 พ.ย. 2566) applies to periods from 1 ม.ค. 2567; ข้อ 2(2): limited companies use form 2.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf
- Status: settled
- Ham: none.

#### ผ.67 — Required statements and nine P&L formats
- Finding: Required: financial position, P&L (nine presentations), changes in equity, notes, comparatives. Optional: cash flow, comprehensive income, consolidated.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf · https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf
- Status: settled
- Ham: none.

#### ผ.68 — Omitted lines and TFRS extra lines
- Finding: ข้อ 7: omit lines with nothing to show; ข้อ 8: TFRS-required extras are aggregated into the nearest prescribed group and detailed in the notes.
- Primary sources: https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf
- Status: settled
- Ham: none.

#### ผ.69 — ภ.ง.ด.50 2568 schedules are fixed
- Finding: Schedules cannot be edited or extended; schedule 9 equity = paid-up capital / other / retained earnings; each account needs a form 2 line, a ภ.ง.ด.50 line, a current flag and a tax attribute. Consistent with Ham's 2026-10-17 mapping basis.
- Primary sources: https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf
- Status: settled
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/reports/balance-sheet.ts:27` — today a wrong-side balance stays negative in its own section → research: reclassify in the filed statement only (ข้อ 72, ruled 2026-12-08: presentation only, no netting).
- `frontend/src/mocks/engine/reports/profit-loss.ts:68,111` and `frontend/src/mocks/engine/reports/balance-sheet.ts:13` — today class view plus DBD format 2.7, gross profit follows the account mapping, 3900 not blocked → research: no change; per-company mapping for 5100 / 5120, decide on blocking the close on 3900 (ข้อ 68, 71).
- `docs/specs/SP0-charter.md:253` — spec text only → research: no change (ผ.69).
- Version-stamp the DBD notice on every export and keep a manual DBD index check (ข้อ 70).
