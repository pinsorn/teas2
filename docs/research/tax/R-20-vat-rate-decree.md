# R-20: Current VAT rate, the decree that sets it and its expiry; how rate changes are announced

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 41, ผ.46 | SP0 §6.6 | 2026-10-14 |

## Question
What VAT rate applies on 2026-10-14, which royal decree sets it, when does it expire, and how are rate changes
announced (for effective-dated tax tables)? Answers: `raw/B2/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | ม.80 rate 10%, reduced to 6.3% + 1/9 local = 7%. Current decree **ฉบับที่ 807 พ.ศ. 2569**, Gazette เล่ม 143 ตอนที่ 50 ก pp. 20-22, **23 Aug 2569**, reduction to **30 Sep 2570**. Effective date and 6.3% taken from a **secondary summary** (lookuptax.com); decree body unread. On expiry "the statutory 10% would apply". Chain 646, 669, 684, 715, 724, **an unnamed 2022 decree**, 780, 790, 799, 807. Rate chosen by tax-point date. | ม.80; พ.ร.ฎ. 646, 799, 807 (header only); RD 59935, 1603, 21221 | High (7% to 30 Sep 2570); Medium (807 text) |
| Codex | 7% (6.3% + 0.7% local) through **30 Sep 2570**; 807 given **20 Aug 2569**, Gazette เล่ม 143 ตอนที่ 50 ก pp. 20-22, **23 Aug 2569**, effective **1 Oct 2569**; replaces ม.4 of 646. Full table 715/724/780/790/799/807 with given/Gazette dates; **724 ran to 30 Sep 2566 (no 2022 decree)**. **Refuses to infer the post-expiry rate.** Select by VAT liability date. | ม.80, 80/1, 81; Gazette 126052.pdf; RD dc715-dc807; RD SME guide | High (7%, expiry); Medium (image-level metadata) |
| Gemini (Ham, Gemini app) | 7% (6.3% + 0.7%) through **30 Sep 2570** under 807. Quotes ม.80 as "**ร้อยละ 9.0**"; fallback from 1 Oct 2570 = **9% + 1% = 10%**. 807 given 20 Aug 2569, **published 22 Aug 2569, หน้า 1-2**. Table of 646/684/715/724/780/790/799 with dates that differ from Codex for every row; omits 669. Cites 807 via **lawplayer.com** (secondary), not the Gazette. CN/DN keep the original invoice's rate. | ม.80, 80/1, 80/2; พ.ร.ฎ. 646 (via RD 59935); 807 via lawplayer.com | High |

## Agreement
**Partial.** All three agree on the current rate (7% = 6.3% + 0.7% local), the current decree (807), its expiry
(30 Sep 2570 = 30 Sep 2027), the royal-decree-under-ม.80 mechanism, and rate selection by tax-point date. They differ on:

1. **Statutory rate in ม.80 (two agree, Gemini contradicts).** Claude: 10%. Gemini quotes ม.80 as "ร้อยละ 9.0". Spot check:
   ม.80 reads "ร้อยละ 10.0" — **Gemini's quote is fabricated** (string "ร้อยละ 9.0" not on the RD page, raw HTML checked).
2. **Rate after 30 Sep 2570 if no new decree.** Claude: "statutory 10%". Gemini: 9% + 1% local = 10%. Codex: do not infer.
   Spot check: the current consolidated 646 contains only the 6.3% clause (ม.4, as replaced by 807); the 9% clause that
   the original 646 set from 1 Oct 2561 (per the RD register title) was replaced by ฉบับ 669. So neither "9%" nor a
   "10% combined" figure is stated in any source opened; ม.80 = 10.0 plus a 1/9 local surcharge would not give 10%
   combined. **Codex's position (no inferred fallback) is the only one the sources support.**
3. **807 Gazette metadata.** Claude/Codex: 23 Aug 2569, pp. 20-22. Gemini: 22 Aug 2569, pp. 1-2. Spot check: **23 Aug 2569,
   หน้า 20 onward — Gemini wrong.**
4. **Decree history.** Claude names an unidentified 2022 decree; spot check: **724 extended to 30 Sep 2566, there was no
   2022 decree — Claude wrong.** Gemini's given/published dates for 646, 715, 724, 780, 790, 799 are **all wrong**
   against the rendered Gazette pages; Codex's dates for 715, 724, 780, 790, 799, 807 are **all correct**. Gemini omits 669.
5. **Source quality.** Claude's effective date came from a secondary site; Gemini cited lawplayer.com. Both conclusions
   happen to match the Gazette.
6. **Amendments 2024-2026.** All three list 790 (2024), 799 (2025), 807 (2026); none changed the 7% rate.

## Primary-source spot check
Method: pages downloaded with curl and read as raw text (not WebFetch summaries). The 807 and other decree PDFs have
broken text layers (pdftotext yields garbage glyphs), so each page was **rendered to an image and read visually** —
verified, not provisional. Law stated as of 2026-10-14.

- **พ.ร.ฎ. ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569**, ราชกิจจานุเบกษา
  เล่ม 143 ตอนที่ 50 ก หน้า 20-21, 23 Aug 2569; given 20 Aug 2569; https://ratchakitcha.soc.go.th/documents/126052.pdf
  (byte-identical to https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf, `cmp`). ม.2: "ให้ใช้บังคับตั้งแต่วันที่
  ๑ ตุลาคม พ.ศ. ๒๕๖๙"; ม.3 replaces ม.4 of 646: "ร้อยละหกจุดสาม ... ตั้งแต่วันที่ ๑ ตุลาคม พ.ศ. ๒๕๖๐ ถึงวันที่ ๓๐ กันยายน พ.ศ. ๒๕๗๐".
  Countersigned อนุทิน ชาญวีรกูล. **Confirms Claude's claim (decree 807, 7% to 30 Sep 2570) from the Gazette itself;
  confirms Codex's metadata; contradicts Gemini's 22 Aug / pp. 1-2.**
- **ประมวลรัษฎากร ม.80**, กรมสรรพากร, https://www.rd.go.th/5206.html — "ให้ใช้อัตราภาษีร้อยละ 10.0 ในการคำนวณภาษีมูลค่าเพิ่ม".
  Confirms Claude; **contradicts Gemini's "ร้อยละ 9.0" quote.**
- **พ.ร.ฎ. ฉบับที่ 646 พ.ศ. 2560** (consolidated), given 30 Sep 2560, effective 1 Oct 2560,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc646.pdf — ม.4 as amended by 807 is the only rate clause;
  note "แก้ไขเพิ่มเติมโดย ... (ฉบับที่ ๘๐๗)". Gemini's 28 Sep 2560 date is wrong.
- **RD decree register**, https://www.rd.go.th/1603.html — 807 "ขยายเวลา ... ถึงวันที่ 30 กันยายน พ.ศ.2570"; 646 title
  "ลดอัตราเป็นร้อยละเก้า ตั้งแต่วันที่ 1 ตุลาคม พ.ศ. 2561"; no decree between 724 and 780.
- **พ.ร.ฎ. ฉบับที่ 669 พ.ศ. 2561**, Gazette เล่ม 135 ตอนที่ 80 ก, 10 Oct 2561, given 8 Oct 2561,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc669.pdf — replaces ม.4 of 646 (6.3% to 30 Sep 2562);
  the 9% clause is gone.
- **Extension decrees (rendered page 1 of each)**: 715 given 21 Sep 2563, Gazette 23 Sep 2563 (เล่ม 137 ตอนที่ 75 ก);
  724 given 26 Aug 2564, Gazette 27 Aug 2564 (เล่ม 138 ตอนที่ 54 ก), new ม.4 "ถึงวันที่ ๓๐ กันยายน พ.ศ. ๒๕๖๖";
  780 given 15 Sep 2566, Gazette 16 Sep 2566 (เล่ม 140 ตอนที่ 55 ก); 790 given 19 Sep 2567, Gazette 20 Sep 2567
  (เล่ม 141 ตอนที่ 57 ก); 799 given 13 Sep 2568, Gazette 14 Sep 2568 (เล่ม 142 ตอนที่ 59 ก). URLs:
  `https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc715.pdf` (and dc724, dc780, dc790, dc799). All match Codex.
- **RD explanation of 646**, https://www.rd.go.th/59935.html (updated 09-01-2021) — local share "ในอัตรา 1 ใน 9 ของอัตราภาษีที่จัดเก็บ",
  total "ร้อยละ 7.0". Confirms the 6.3 + 0.7 composition all three state.

## Outcome
**Partial → Ham.** Settled by the sources:

- Combined rate 7% (6.3% under ม.80 as reduced by พ.ร.ฎ. 646 ม.4, plus 1/9 local) for every sale, service and import
  whose VAT liability arises 1 Oct 2560 – 30 Sep 2570, per พ.ร.ฎ. 807 (Gazette 23 Aug 2569, effective 1 Oct 2569).
- Rate changes are made by royal decree under ม.80, published in the Royal Gazette; the decree text keys the rate to the
  date "ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น" (tax point), not the invoice print date.
- History rows: 646 (eff. 1 Oct 2560), 669, 684, 715, 724 (to 30 Sep 2566), 780, 790, 799, 807; no 2022 decree.

Ham must rule on:
(a) what the tax table shows from 1 Oct 2570 if no decree is made — recommend **no default row**: block posting with
a tax point after 30 Sep 2570 until an operator enters the new decree (Codex), since ม.80's 10.0 plus the 1/9 local share
does not yield either model's "10%";
(b) whether to adopt Gemini's (unsourced but plausible) rule that CN/DN inherit the original invoice's rate — this
belongs with R-08 and needs its own source.

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-20-2 (item 42): A, a CN or DN uses the VAT rate of the original invoice; check the transitional clause of any rate-changing decree. Reason: ม.82/9–82/10, 86/9–86/10.

Still open in this note: D-20-1 / item 41 and S-20-3 / ผ.46 (pending evidence).

## Implementation consequences
- Effective-dated rate table: `national_rate 6.3`, `local_share 1/9`, `combined 7.00`, `from 2017-10-01`, `to 2027-09-30`
  (inclusive), source `พ.ร.ฎ. 646 ม.4 as replaced by 807, ราชกิจจาฯ 143/50ก/20, 2026-08-23`; keep one row per amending
  decree for audit.
- Rate lookup by tax-point date; no rate selection by print date, posting date or filing month.
- Expiry alert ahead of 2027-09-30; adding a new row must need no code change.
- Tests: tax point 2027-09-30 → 7%; tax point 2027-10-01 with no new row → blocked with a clear message.
- Spec §6.6: cite 807 from the Gazette, not secondary sites.

### Accountant research 2026-12

Research of 2026-12-07/08 on the accountant questions (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08.
Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).
Every row: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md). Ham's open list: [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).
Ham rulings of 2026-12-08 (round 2) are recorded in the Outcome and the item blocks; other recorded Ham outcomes in this note are unchanged. In the item blocks, a "Ham:" line names the Ham decision point the item touches;
"D-xx answered" means the research answers it, not that Ham has decided. Ham decides in HAM-RULINGS-2026-12.md.

| Item | Maps to | Status |
|---|---|---|
| 41 | D-20-1 · R-20 | pending evidence |
| 42 | D-20-2 · R-20 | Ham ruling |
| ผ.44 | S-20-1 · R-20 | settled — mock differs |
| ผ.45 | S-20-2 · R-20 | settled |
| ผ.46 | S-20-3 · R-20 | pending evidence |

#### 41 — VAT rate after 30 Sep 2570, no decree
- Finding: RC (แก้): the 7% rate to 30 Sep 2570 under พ.ร.ฎ. 807 is confirmed; ม.80 states 10.0, and the Gemini 9% + 1% fallback has no legal basis. So no default row after the expiry; block posting with a tax point after 30 Sep 2570 until an operator enters the new decree; expiry alert before 2570-09-30.
- Primary sources: ม.80 https://www.rd.go.th/5206.html · พ.ร.ฎ. 807 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf · พ.ร.ฎ. 646 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc646.pdf
- Status: pending evidence
- Ham: D-20-1 answered: matches Rec B (no default row) as a design consequence; legal rate after expiry stays open.

#### 42 — CN/DN: original invoice rate or own date
- Finding: FR §1: an adjustment of the original transaction takes the rate of that transaction and refers to the original invoice; if the rate changes, check the transitional clause of the instrument. CS group 8: keep answer A and cite ม.82/9–82/10 and ม.86/9–86/10. MASTER 42 is stale and not used. RC grades 42 จำกัด; FR §1 ข้อ 42 settles it.
- Primary sources: ม.82/9–82/10 https://www.rd.go.th/5206.html · ม.86/9–86/10 https://www.rd.go.th/5208.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-20-2 A: a CN or DN uses the original invoice's VAT rate. Earlier: D-20-2 answered: matches Rec A (inherit the original rate); Rec was Weak, now backed by FR and CS.

#### ผ.44 — VAT rate 7% to 30 Sep 2570
- Finding: 7% (6.3% under ม.80 as reduced plus 1/9 local) for liability arising 1 Oct 2560 to 30 Sep 2570, พ.ร.ฎ. 807 (Gazette เล่ม 143 ตอนที่ 50 ก, 23 Aug 2569, effective 1 Oct 2569).
- Primary sources: พ.ร.ฎ. 807 Gazette https://ratchakitcha.soc.go.th/documents/126052.pdf · same text https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf · RD explanation https://www.rd.go.th/59935.html
- Status: settled — mock differs
- Ham: none.

#### ผ.45 — ม.80 states 10.0; rate by tax point
- Finding: RC (แก้): ม.80 states ร้อยละ 10.0; the 9% + 1% formula has no source; the decree text keys the rate to the date VAT liability arises (tax point), not the print date (R-20 spot check; DEC S-20-2).
- Primary sources: ม.80 https://www.rd.go.th/5206.html · พ.ร.ฎ. 807 https://ratchakitcha.soc.go.th/documents/126052.pdf
- Status: settled
- Ham: none.

#### ผ.46 — Rate decree history 646 to 807
- Finding: Decree list 646, 669, 684, 715, 724 (to 30 Sep 2566), 780, 790, 799, 807; no 2022 decree. RC grade จำกัด: 646 and 807 are confirmed; the continuous date range of every other decree must be checked from the real decree before the system uses history rows. R-20 rendered page 1 of 715, 724, 780, 790, 799 and read 669; 684 not shown as checked.
- Primary sources: RD decree register https://www.rd.go.th/1603.html · พ.ร.ฎ. 646 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc646.pdf · พ.ร.ฎ. 669 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc669.pdf · พ.ร.ฎ. 715 https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc715.pdf
- Status: pending evidence
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/vat.ts` (`RATE_BP` S7 = 700) — today a flat 7% with no dates, no expiry block, no history rows → research: effective-dated table from 2017-10-01 to 2027-09-30, lookup by tax-point date, block posting after 2570-09-30 with an expiry alert (items 41, ผ.44, ผ.45, ผ.46)
- `frontend/src/mocks/engine/notes.ts` — today CN/DN VAT uses the flat rate of the line tax code → research: when the dated table exists, read the rate from the referenced original invoice (item 42)
