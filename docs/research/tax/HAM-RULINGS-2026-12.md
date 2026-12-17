# Ham rulings needed — accountant research 2026-12

Research of 2026-12-07/08 on the 83 accountant questions (ข้อ 1–83) and ผ.1–ผ.77 (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08 on `docs/sp-r`.
Rimi's final review (FR) is primary, per Ham 2026-12-08. Ham answered on 2026-12-08 (decision card: "Use all Sana's recommendations", recorded as rulings except item 1 and the items waiting for the accountant); the list of rulings was relayed by the project coordinator. Ham answered round 2 the same day (decision card: "Use all Sana's recommendations", note "บันทึกทั้งชุดรวมแก้ข้อ 27 เป็น hard block ข้อ 1 กับข้อที่รอหลักฐานยังค้างไว้"; the list relayed by the project coordinator). Ruled entries carry a "Ruled 2026-12-08" or "Ham ruling 2026-12-08" line, "(round 2)" for the second round; the questions, options and research are kept as they were.
This file lists only what Ham decides: conflicts with a recorded ruling, the payer-bears-tax formula question, product choices, the open D-points the research now answers, and the interim items it answers.
How to answer: reply per id with an option letter, or "confirm". D-point rows use the letters of [DECISIONS.md](DECISIONS.md) (A / B / C); rows without a D-id use the questionnaire letters of [ACCOUNTANT-QUESTIONS.md](ACCOUNTANT-QUESTIONS.md) (ก / ข / ค / ง). Full rows of every question: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md).

Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).

Counts at mapping (before the rulings): conflicts 2 · payer-bears-tax 1 · product choices 30 · D-points to confirm 53 · interim items 17 · pending evidence 42.
After the rulings of 2026-12-08 (round 1): conflicts 0 · payer-bears-tax ruled · product choices 2 open (1, ผ.4) · D-points 24 ruled (D-19-3 interim), 29 not · interim items 6 ruled, 11 not · pending evidence 43 (60 added). Round 2 candidates: §7.
After round 2 (2026-12-08): D-points 33 ruled, 20 not (D-08-1 amended to a hard block per tax code) · interim items 13 ruled, 4 not (P-02, P-04, P-05, SSO floor) · product choices 2 open (1, ผ.4) · pending evidence 43.
Round 3 (2026-12-08; recorded 2026-12-09): Ham ruled item 1 / ผ.4 (D-01-1), item 3 (D-01-3) and item 75 (D-16-3) on the card "ข้อ 1 ใช้ยอดรวมต่ออัตรา · ข้อ 3 เศษสตางค์เข้ารายได้อื่น · ข้อ 75 หาร 365" (§9). After round 3: D-points 35 ruled, 18 not (D-01-3 and D-16-3 ruled; D-01-1, one of the 3 the research did not answer, ruled too) · interim items unchanged (13 ruled, 4 not) · product choices 0 open · pending evidence 39 (after the Rev 3 reconciliation, §8, item 75 and ผ.71, which follows it).

## 1. Conflicts with a recorded Ham ruling (both re-ruled 2026-12-08)

### 60 — ภ.ง.ด.1 และ สปส.1-10 งวดเดือนใด

- **Status in the crosswalk:** pending evidence (was: conflicts with a Ham ruling); only the สปส.1-10 month field is open.
- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): B** — ภ.ง.ด.1 uses the month of the actual transfer; SSO uses the month the wage fell due (ม.47 วรรคสาม). Store work month, wage due date and actual pay date. Supersedes the 2026-10-18 group 07 outcome. The สปส.1-10 month field stays pending (accountant).
- **Recorded ruling (superseded):** "2026-10-18 group 07: work period = pay-date month (keep)."
- **Research:** ภ.ง.ด.1 follows the month of the actual transfer (ม.50(1), 52); SSO follows the month the wage fell due (ม.47 วรรคสาม: late pay is deemed paid on the due date). For on-time pay both give the same answer; they differ only for late pay. The mock uses the scheduled pay date (`documentDate`) for both forms, so SSO is right and ภ.ง.ด.1 is wrong whenever pay slips into the next month. Store three fields: work month, wage due date, actual pay date. The SSO e-Payment extension of 7 working days (wage months ม.ค. 2568 – ธ.ค. 2572) is a separate parameter.
  Vectors ([ACCOUNTANT-VECTORS.md](ACCOUNTANT-VECTORS.md)): **V-11** wage due 30 ก.ย., paid late on 3 ต.ค. → ภ.ง.ด.1 งวด ต.ค. (actual transfer), SSO due 15 ต.ค. (deemed paid on the due date); the mock puts ภ.ง.ด.1 in ก.ย. today. **V-12** wage due 5 ต.ค., paid on time → ภ.ง.ด.1 งวด ต.ค., SSO due 15 พ.ย. (same answer in the mock).
- **Options:**
  - A — keep the ruling as recorded (work period = pay-date month).
  - B — Sana's recommendation: ภ.ง.ด.1 by actual transfer date; SSO by wage due date.
  - C — no other option is named in the research; Ham may rule in free text.
- **Sana's recommendation:** "ภ.ง.ด.1 by actual transfer date; SSO by wage due date — keeps Ham's 2026-10-18 result for on-time pay."
- **Still pending inside this item:** the month field in the สปส.1-10 file (pending evidence; HB §4).
- **Evidence:** [ม.50(1) และ 52](https://www.rd.go.th/5937.html) · [พ.ร.บ.ประกันสังคม ม.47](https://lawnode.org/eli/th/act/2533/act_social_security_2533/section/47) · [SSO act, page 14](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14) · [e-Payment notice](https://ratchakitcha.soc.go.th/documents/54509.pdf) · RC ข้อ 60 แก้; HB §4, §6; FR §1.
- **Mock:** `frontend/src/mocks/engine/filings/pnd1.ts`

### 72 — Wrong-side balances in the DBD balance sheet

- **Status in the crosswalk:** Ham ruling (was: conflicts with a Ham ruling).
- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): B** — the ledger stays as built; wrong-side balances are reclassified in statement presentation only, with no netting: an overdraft shows as a liability; a debit-balance payable shows as an asset when it is a prepayment or claim. Supersedes the 2026-10-18 group 08 outcome for presentation.
- **Recorded ruling (superseded for presentation):** "2026-10-18 group 08: aging default = due date; a cross-month revise keeps its number; wrong-side balances, DBD gross profit, outstanding PO residual and per-item control lines kept as built."
- **Research:** an overdraft is a liability (form 2 line 3.1 "เงินเบิกเกินบัญชี…"); a debit-balance payable is an asset when it is a prepayment or a claim; no netting; check per party or item. The mock keeps a wrong-side balance negative in its own section. Sana's review (HB §3) calls the Red Alert overstated: it is presentation, and Ham approved "kept as built" on 2026-10-18.
- **Options:**
  - A — keep the ruling as recorded (wrong-side balances kept as built).
  - B — Sana's recommendation: keep the ledger as built; reclassify wrong-side balances only in statement presentation (overdraft as a liability, debit payable as an asset where it is a prepayment or claim, no netting).
  - C — no other option is named in the research; Ham may rule in free text.
- **Sana's recommendation:** "keep the ledger as built; reclassify wrong-side balances only in statement presentation."
- **Still pending inside this item:** none named in the packet.
- **Evidence:** [DBD notice 2566](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf) · [TFRS for NPAEs](https://acpro-std.tfac.or.th/standard/2/-NPAEs) · RC ข้อ 72 ยืนยันแก่นการนำเสนอ; MA ข้อ 72; HB §3, §6; DBD fs note line 3.1.
- **Mock:** `frontend/src/mocks/engine/reports/balance-sheet.ts:27`

## 2. Payer bears the tax: R-06 / D-06-1 "once" vs item 47 "in full" (ruled 2026-12-08)

Question: when the payer bears the WHT, is the amount added to the base "in full" (iterated) or "once" (a fixed amount added once)? Items 17 (D-06-1; product choice at mapping) and 47 (settled — mock differs at mapping; both `Ham ruling` since 2026-12-08) use two different formulas. Research lists both and picks neither (HB §3: "Do not pick between 'once' and 'in full'"); at mapping this file recorded no Sana recommendation. Sana's ruling pack of 2026-12-08, written after this file was drafted, recommended the ruling below, and Ham accepted it.

| Formula | Case | Base | WHT | Payee nets | ภ.พ.36 VAT 7% |
|---|---|---|---|---|---|
| **In full** (item 47; HB §7 / ACCOUNTANT-VECTORS V-03) | net 100,000.00, 15% borne by the payer in full | 100,000.00 / 0.85 = 117,647.06 | 17,647.06 | 100,000.00 | 8,235.29 |
| **Once** (R-06 / D-06-1; ป.7/2528 ข้อ 3–4; DECISIONS example) | 10,000.00 + first-round tax 300.00 = 10,300.00, WHT 3% | 10,300.00 | 309.00 | 9,991.00 | not stated in the research |

Note: a third row, the mapper's own "once" arithmetic applied to the item-47 case, was removed on 2026-12-08; it was not in the research. D-19-2's option A (Gemini) carried a VAT base that DECISIONS labels "own construction"; D-19-2 Rec B, now ruled, excludes it. The research found no source for a VAT base under "once" (item 50).

- **Options:**
  - A — in full only (item 47 formula).
  - B — once only (D-06-1 formula).
  - C — both, chosen per contract; Ham states the default.
- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):** domestic WHT — the mode (once or in full) is chosen per contract every time; there is no silent default mode; under once, A is user-entered, defaulted to the first-round tax (D-06-1 Rec B). Foreign payments (ภ.ง.ด.54 / ภ.พ.36) — in full only (ป.104/2544 ข้อ 4; D-19-2 Rec B): net 100,000 at 15% → base 117,647.06, tax 17,647.06, VAT 8,235.29. That is option C with no stated default for domestic payments, and option A for foreign payments.
- **Before the ruling:** the R-07 and R-06 notes kept both formulas side by side; nothing was picked.
- **Evidence:** item 17 — [ป.7/2528](https://www.rd.go.th/3616.html) · [ป.96/2543](https://www.rd.go.th/3558.html) · [ท.ป.4/2528](https://www.rd.go.th/3479.html); item 47 — [ป.104/2544 ข้อ 4](https://www.rd.go.th/3549.html) · [ป.7/2528](https://www.rd.go.th/3616.html) · [ป.96/2543](https://www.rd.go.th/3558.html); RC ข้อ 17, 47; HB §3, §7.
- **Mock:** `frontend/src/mocks/engine/wht.ts` (item 17) · `frontend/src/mocks/engine/filings/pp36.ts` (item 47)

## 3. Product choices

### 3a. Named in the brief

#### 1 — VAT once on total or per line (D-01-1)

- **Not ruled 2026-12-08:** item 1 stays open (Ham's card excludes it). (As of rounds 1 and 2; ruled in round 3, next line.)
- **Ham ruling 2026-12-08 round 3 (Sana's recommendation, research-backed): A** — VAT once per document per rate; per-line VAT display-only, allocated by base with the residual on the largest-base line (the first on a tie); line amounts stay rounded per line; VAT-inclusive pricing `round(gross_r × r / (1 + r), 2)`; abbreviated tax invoices the same; a CN / DN's VAT per tax code = the original `VAT_r` − `VAT_r` on the proposed values (rule B and the ADR-0011 cap unchanged). (ADR detail, not ruling; ADR-0014: per tax code, the exclusive / inclusive branches, posting, allocation, notes after issue, and their open points. Not ruled: the purchase-side ข้อ 10 comparison method — recommendation per rate, or accept either legal printed figure; ผ.2 stays pending evidence — and the base with document-level allowances or an applied deposit.) Reason: both methods are legal; ruling 691 allows the total method; Rev 3 item 1 reports that the ETDA e-Tax structure carries the tax total per rate at document level. ADR-0014; §9.
- **Question:** compute invoice VAT once on the taxable total per rate, or per line?
- **Options:** A — one rounding on the taxable total per rate; per-line VAT display-only, with a residual line so the lines sum to the total. B — per-line half-up rounding, summed (built today).
- **Example:** 2 lines of 0.50 at 7% → 0.08 per line (0.04 + 0.04) vs 0.07 on the total of 1.00.
- **Research settles:** both methods are legal; no text mandates per-line or per-total (ป.86/2542 ข้อ 4(6), 10); ruling 691 allows the total but RC reads it as an abbreviated-invoice ruling only; the FlowAccount / PEAK defaults are not evidence.
- **Research leaves open:** the choice itself. A changes SP0 I2 and needs an ADR and an engine rework (DECISIONS orchestrator note); B keeps everything as built. If the total is chosen, per-line VAT becomes display-only with a residual line. Same choice as ผ.4 (§3b).
- **Recommendation:** no recommendation (Sana: "1: no recommendation from Sana; give the options neutrally"). DECISIONS.md Rec A (Strong) predates the research; the research neither confirms nor reverses it. Dated note 2026-12-08 round 3: the "no recommendation" is as at mapping; Sana's recommendation with the round 3 card was A (Rec A), and Ham accepted it.
- **Evidence:** [ป.86/2542](https://www.rd.go.th/3568.html) · [กค 0706/พ./691](https://www.rd.go.th/30745.html) · RC ข้อ 1 จำกัด; HB §4; R-01 Outcome.
- **Mock:** — (built per line, header = sum of lines). Round 3: `frontend/src/mocks/engine/vat.ts:18-39` rounds per line and sums; the ruling is per rate (not changed).

#### 2 — CN/DN VAT calculation method (D-01-2)

- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): A** — keep rule B as recorded.
- **Recorded ruling:** "D-01-2 rule B — CN/DN VAT = VAT delta original vs proposed, per tax code (Ham 2026-10-14)." The research does not change it.
- **Question:** confirm rule B, or revisit?
- **Options:** A — confirm rule B as recorded. B — revisit: compute VAT on the value difference (ม.86/9–10) and round; this was the superseded DECISIONS Rec A (round the magnitude, then apply the sign).
- **Research settles:** no contradiction found; RC says "cannot certify", not "wrong"; no source forbids rule B; no source states how a note is rounded.
- **Research leaves open:** RC cannot certify rule B as the statutory method. ม.86/9–10 show VAT on the value difference, which can differ by 0.01: original 0.50 → VAT 0.04, new 0.30 → VAT 0.02, rule B delta 0.02, against 0.20 × 7% = 0.014 → 0.01.
- **Recommendation:** at mapping, none: the research leaves it unresolved, and the possible 0.01 difference was flagged for Ham or the accountant. Sana's ruling pack of 2026-12-08, written after this file was drafted, recommended A (confirm rule B); Ham accepted it.
- **Evidence:** [ม.85–86](https://www.rd.go.th/5208.html) · [ป.80/2542](https://www.rd.go.th/3574.html) · [ป.86/2542](https://www.rd.go.th/3568.html) · RC ข้อ 2 จำกัด; HB §4; DECISIONS D-01-2.
- **Mock:** — (built per rule B)

#### 26 — Small-difference and bank-fee tolerance (P-09)

- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): ก** — keep as built: 100.00 per document, 1.00 rounding, own cap per role.
- **Question:** are the tolerances for writing off small differences appropriate?
- **Options (questionnaire):** ก — 100.00 baht per document for bank fee and small write-off, 1.00 baht rounding, each role with its own cumulative cap (built). ข — the same amounts but one combined cap per document. ค — other amounts (state per document or per year).
- **Research settles:** the law sets no tolerance; it is system policy; the built 100.00 / 1.00 is usable as a default and adjustable.
- **Research leaves open:** the amounts and the cap structure are Ham's choice.
- **Recommendation:** at mapping, none (P-09 carries no Rec in DECISIONS.md; the built default is kept). Sana's ruling pack of 2026-12-08, written after this file was drafted, recommended ก (keep as built); Ham accepted it.
- **Evidence:** no primary source (RC ข้อ 26 นโยบาย; HB §4).
- **Mock:** `frontend/src/mocks/engine/locks.ts`

#### 44 — VAT netting entry: month-end or filing day

- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): ข** — a month-end VAT closing entry.
- **Question:** when is the output-vs-input VAT netted into the VAT payable account?
- **Options (questionnaire):** ก — on the day the ภ.พ.30 is confirmed (filing day; built). ข — at month-end of the tax month. ค — other (describe).
- **Research settles:** no law fixes the posting date; it is a design choice (HB §3). RC notes that FlowAccount and PEAK treat the VAT closing as a period-end task separate from the payment (practice, not law).
- **Research leaves open:** the choice. Built today: netting on the finalize day, so a payment dated before it leaves 2154 briefly in debit.
- **Recommendation:** Sana recommends ข, a month-end VAT closing entry (no strong legal driver either way).
- **Evidence:** [PEAK](https://app-peak-landing-page-prod.azurewebsites.net/peak-manual/financial-accounting-data/create-journal-entry/recording-sales-tax-transfer-journal-entry) · [FlowAccount](https://flowaccount.com/help-center/category/tax-management/guide-vat-management) · RC ข้อ 44 ยืนยันแนวปฏิบัติ; HB §3, §6.
- **Mock:** `frontend/src/mocks/engine/filings/pp30.ts` · `frontend/src/mocks/fixtures/coa.ts`

#### 73 — Accelerated depreciation methods in v1 (D-16-1)

- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): A** — straight line only in v1.
- **Question:** which depreciation methods does v1 support?
- **Options:** A — straight line only in v1. B — also the methods of พ.ร.ฎ. 145 ม.4 ว.2–3.
- **Research settles:** the decree also allows uneven-rate GAAP methods and double-declining for ม.4(5) non-car assets; a chosen method is fixed unless approved; the "over 95%" SME claim is removed (no survey).
- **Research leaves open:** the scope; straight line first is a product proposal.
- **Recommendation:** Rec A (DECISIONS.md, Medium); the research matches it.
- **Evidence:** [พ.ร.ฎ. 145](https://www.rd.go.th/2369.html) · FR §1 ข้อ 73; RC ข้อ 73 นโยบาย; HB §4.
- **Mock:** `frontend/src/mocks/engine/assets.ts` (straight line only)

#### 79 — Non-calendar fiscal year support

- **Ham ruling 2026-12-08 (Sana's ruling pack, research-backed): ก** — keep as built: calendar fiscal year for now.
- **Question:** which release supports a fiscal year other than the calendar year?
- **Options (questionnaire):** ก — calendar year only for now (built; other periods refused). ข — support other accounting periods (state which, and what to watch).
- **Research settles:** legal facts only: CIT, DBD statements and the VAT 1,800,000.00 threshold follow the company's accounting period (ม.65, พ.ร.ฎ. 432 ม.5(2)); employee-side annual returns (ภ.ง.ด.1ก, 50 ทวิ) stay on the calendar year; the "over 90%" claim is removed. The research does not contradict the interim rule.
- **Research leaves open:** the release. "Fiscal year = calendar for now" (ADR-0006 / Q-M3) is interim, not a ruling.
- **Recommendation:** at mapping, none. Sana's ruling pack of 2026-12-08, written after this file was drafted, recommended ก (calendar fiscal year for now); Ham accepted it.
- **Evidence:** [ม.58](https://www.rd.go.th/5937.html) · [ม.65–76](https://www.rd.go.th/5939.html) · [พ.ร.ฎ. 432](https://www.rd.go.th/22646.html) · FR §1 ข้อ 79; CS กลุ่ม 9; RC ข้อ 79 จำกัด; HB §4.
- **Mock:** `frontend/src/mocks/engine/company.ts:109` · `frontend/src/contract/platform.ts:14`

### 3b. Other product choices

Rec = the Rec line of DECISIONS.md where the D-point has one; "none" = no recommendation in the inputs at mapping. Sana's ruling pack of 2026-12-08, written after this file was drafted, recommended every ruling recorded below, rows marked "none at mapping" included. Letters follow §3a (D-point rows A / B; others ก / ข / ค / ง).

| id | question | options | research | Rec | evidence |
|---|---|---|---|---|---|
| 4 | Are ม.82/16 gross-turnover registrants in TEAS 2 scope? (D-02-1) | A gate the label for them · B out of scope | A scoping choice, not a tax rule: ม.82/16 exists and bars such registrants from charging VAT or issuing tax invoices; MA says the 1.5% regime lapsed (RC did not verify). Direction matches Rec B. | **Ruled 2026-12-08:** B — ม.82/16 registrants out of scope. Rec: B (Medium) | [ม.80–82](https://www.rd.go.th/5206.html) · [ม.85–86](https://www.rd.go.th/5208.html) · [พ.ร.ฎ. 432](https://www.rd.go.th/22646.html) · RC ข้อ 4 |
| 6 | Invoice-number gap: error or report? (D-03-1) | A forbidden, the system prevents it · B gap report, each gap explained | No source makes a gap an offence by itself; a cancelled number stays marked ยกเลิก, never reused (ป.86/2542 ข้อ 25); ฉบับ 89 has no gap rule; no conflict with "a cross-month revise keeps its number" (2026-10-18 group 08). | **Ruled 2026-12-08:** B — gap report, each gap explained; not a hard error. Rec: B (Medium) | [ม.85–86](https://www.rd.go.th/5208.html) · [ประกาศ VAT 89](https://www.rd.go.th/3374.html) · [ป.86/2542](https://www.rd.go.th/3568.html) |
| 7 | Number series per branch: mandatory or default? (D-03-2) | A mandatory, uniqueness key issuer + establishment + document type + series · B default only | ม.86 ว.3 requires issue per establishment; no source requires a separate running series; research leans to B. SP4.2 Q-D6 (branch column fixed at 00000 until D-03-2) is interim; both answers become a setting. | **Ruled 2026-12-08:** B — a separate series per branch is a setting, not mandatory; issue per establishment is required (research replaces Rec A). Rec: A (Medium); research leans B | [ม.85–86](https://www.rd.go.th/5208.html) · [ป.86/2542](https://www.rd.go.th/3568.html) · [ประกาศ VAT 89](https://www.rd.go.th/3374.html) |
| 12 | Late-recorded invoice: which claim month? (P-01) | ก keep the built rule: from the month recorded to invoice month + 6, no month already filed · ข change it | The upper bound invoice month + 6 and the reason are law (ประกาศ 4 ข้อ 1); barring months already filed is a system limit, not law. Store the received date and a reason code. | **Ruled 2026-12-08:** ก — keep as built (P-01). Rec: none at mapping (built default: floor kept); Sana's ruling pack recommended ก | [ม.82/3](https://www.rd.go.th/5206.html) · [ประกาศ VAT 76](https://www.rd.go.th/3386.html) · RC ข้อ 12 จำกัด |
| 17 | "ออกภาษีให้ครั้งเดียว": what is the fixed amount A? (D-06-1) | A first-round tax (10,300.00 / 309.00 / 9,991.00) · B a user-entered fixed amount | Law settles the meaning of "once" (ป.7/2528 ข้อ 3; ป.96/2543 ตัวอย่าง 6); "in full" = N/(1−r): 10,000.00 → 10,309.28, tax 309.28. Open: the default of field A. Linked to §2. Built: `grossup_once` = round(B × (1 + r)). | **Ruled 2026-12-08:** B — the mode (once or in full) is chosen per contract every time, no silent default mode; under once, A is user-entered, defaulted to the first-round tax (see §2). Rec: B with field A defaulted to the first-round tax (Medium) | [ป.7/2528](https://www.rd.go.th/3616.html) · [ป.96/2543](https://www.rd.go.th/3558.html) · [ท.ป.4/2528](https://www.rd.go.th/3479.html) |
| 21 | Interest paid to individuals in v1 scope? (D-06-5) | A include "generally 15%" · B out of v1, manual | General 15% ภ.ง.ด.2 confirmed with conditions (10,000.00 → 1,500.00); exempt or other-rate interest types open. Built INT-IND 15% matches the general case. | **Ruled 2026-12-08:** B — out of v1, manual. Rec: B (Weak) | [ม.50](https://www.rd.go.th/5937.html) · [ท.ป.4/2528](https://www.rd.go.th/3479.html) |
| 27 | Cumulative CN cap against the original invoice (D-08-1) | A enforce as a product guard (soft block, override with reason) · B no cap | ป.80/2542 states no monetary cap; ม.86/10 supports citing original value, new value and difference; a cumulative cap is an in-program consistency rule, labelled a design rule. | **Ruled 2026-12-08:** A — soft block with override and reason, a design rule. **Amended 2026-12-08 (round 2):** a hard block per tax code, no override (ADR-0011). 2026-12-09: the VAT cap counts the live CNs net of the live DNs, per tax code; the per-line credit cap is unchanged (Sana's reading of the round-2 ruling, consistent with its stated reason; Ham may veto): ADR-0014. Rec: A (Medium) | [ป.80/2542](https://www.rd.go.th/3574.html) · [ม.85–86](https://www.rd.go.th/5208.html) |
| 29 | CN/DN dated after event month + 1: warn or block? (D-08-3) | A warn and require a necessity reason · B hard block | Timing rule confirmed (ม.86/9–10: event month, or the next when necessary); a late note may need an additional return. Warn vs block is the product choice. No conflict with revise numbering. | **Ruled 2026-12-08:** A — warn and require a necessity reason. Rec: A (Medium) | [ม.85–86](https://www.rd.go.th/5208.html) · [ป.80/2542](https://www.rd.go.th/3574.html) |
| 32 | Special tax points: automatic or manual? (D-09-1) | A implement now · B defer behind a manual tax-point override | ม.78–78/3 and กฎกระทรวง 189 give special tax points (utilities, intangibles, vending machines, credit cards; consignment and booking contract-specific); the R-09 spot check did not open them; research supports deferring. | **Ruled 2026-12-08:** B — defer behind a manual tax-point override. Rec: B (Medium) | [ม.77–79](https://www.rd.go.th/5205.html) · RC ข้อ 32 นโยบาย |
| 36 | Penalty-relief estimate on a late invoice? (D-17-2) | A show an estimate (ป.81/2542 logic) · B none until the 2024–2026 orders are read | Show only the statutory penalty and surcharge rates plus a note that voluntary filers may get relief; relief depends on tax type, conditions and effective date (ท.ป.81/2542 as amended by ท.ป.369/2569). | **Ruled 2026-12-08:** B — statutory rates only, no estimate. Rec: B (Strong) | [ม.87–90](https://www.rd.go.th/5209.html) · [ท.ป.81/2542](https://www.rd.go.th/3361.html) · [ท.ป.369/2569](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf) |
| 38 | Automatic ป.73/2541 tax adjustment? (D-11-2) | A automatic rule · B manual adjustment in v1 | The result depends on contract type (construction advances taxed on receipt; rent or long-term service lump sums at start or spread, services up to 10 years); manual with a warning. | **Ruled 2026-12-08:** B — manual in v1 with a warning. Rec: B (Medium) | [ป.73/2541](https://www.rd.go.th/3580.html) · [ม.65–76](https://www.rd.go.th/5939.html) |
| 39 | Billing document for services before payment? (D-11-3) | A ใบแจ้งหนี้ default with a warning before an early tax invoice · B tax invoice at completion | VAT timing confirmed (ม.78/1(1): payment, earlier tax invoice or use); a ใบแจ้งหนี้ only bills. Making it the default document is the product choice; use of the service before payment is a fact to consider. | **Ruled 2026-12-08:** A — ใบแจ้งหนี้ default with a warning before an early tax invoice. Rec: A (Medium) | [ม.77–79](https://www.rd.go.th/5205.html) · [ม.85–86](https://www.rd.go.th/5208.html) |
| 43 | Split excess input VAT into refund and carry? (D-12-1) | A all-or-nothing per return · B allow a split | One signature box on the ภ.พ.30 (signed = refund, unsigned = carry; ม.84, พ.ร.ฎ. 242 ม.3); no text on a partial split either way, so all-or-nothing stays a design choice until a source appears. | **Ruled 2026-12-08:** A — all-or-nothing per return, a design choice. Rec: A (Strong as design) | [ม.84 และ 84/1](https://www.rd.go.th/5207.html) · [พ.ร.ฎ. 242](https://www.rd.go.th/2381.html) · [แบบ ภ.พ.30](https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf) |
| 49 | Treaty-rate source for payments abroad (D-19-1) | A maintained per-country table, evidence before a rate under 15% · B the tenant enters the rate per payment with evidence | Never auto-apply 0% or a treaty rate; the user records treaty and residence evidence; fallback 15%, dividends 10%. | **Ruled 2026-12-08:** B — the tenant enters the rate per payment with evidence; never auto-apply 0% or a treaty rate. Rec: B (Medium) | [ม.70](https://www.rd.go.th/5939.html) · [ประกาศ 24 ก.ค. 2544](https://www.rd.go.th/2625.html) |
| 59 | Account for employee deductions paid to third parties (2190) | ก one account 2190 (built) · ข one account per type · ค other | No legal answer which account; a chart-of-accounts policy. | **Ruled 2026-12-08:** ก — keep as built (2190). Rec: none at mapping; Sana's ruling pack recommended ก | no primary source (RC ข้อ 59 นโยบาย) |
| 68 | P&L presentations supported in v1 (D-15-1) | A by nature + by function single-step (the Rec A pair, 2.1 + 2.4) · B all nine | The notice lets a company choose one of nine (ข้อ 6); no evidence which SMEs use most. The 2026-10-17 ruling "DBD P&L format 2.7" answers D-15-1 in part and is not contradicted; the open part is which other presentations v1 supports (built: class view + 2.7). | **Ruled 2026-12-08:** format 2.7 (Ham 2026-10-17); Rec A (2.1 + 2.4) is not adopted. Rec: A (Medium) | [DBD notice 2566](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf) · RC ข้อ 68 จำกัด; MA ข้อ 68 |
| 69 | Cash-flow statement drafted in v1? (D-15-2) | A produce it · B no, attach only if the company prepared one | Optional for NPAEs within the standard's scope under TFRS for NPAEs and the DBD notice (check the duties of specialised businesses, RC); attach to ภ.ง.ด.50 only when prepared. | **Ruled 2026-12-08:** B — no cash-flow draft in v1. Rec: B (Weak) | [DBD notice 2566](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf) · [ภ.ง.ด.50 instructions](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf) · [TFRS for NPAEs](https://acpro-std.tfac.or.th/standard/2/-NPAEs) |
| 71 | Line placement of 5100 / 5120 / 3900 | ก as built (3900 cleared into retained earnings or another line) · ข other lines, e.g. professional fees of a service firm as service cost | The statement face has one line "ต้นทุนขายหรือต้นทุนการให้บริการ", so 5100 / 5120 need a per-company mapping; 3900 is a clearing account to clear before statements are issued; blocking the close on it is an internal-control proposal, not law. | **Ruled 2026-12-08:** ก — keep as built. Rec: none at mapping; Sana's ruling pack recommended ก | [DBD notice 2566](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf) · [ภ.ง.ด.50 instructions](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf) |
| 76 | SME accelerated wear allowance (40%) in v1? (D-16-4) | A in scope in v1 · B out, manual adjustment | A tax-only allowance (ม.4 จัตวา-ฉ; fixed assets up to 200M and up to 200 employees, a test different from the CIT SME test; thresholds per MA and the question text, RC asks to verify eligibility); book depreciation stays straight line; ภ.ง.ด.50 adjustment. | **Ruled 2026-12-08:** B — out of v1, manual ภ.ง.ด.50 adjustment. Rec: B (Weak) | [พ.ร.ฎ. 145](https://www.rd.go.th/2369.html) · RC ข้อ 76 |
| 77 | Opening VAT / WHT payables: how are they cleared? | ก pay with a PV or JV that clears the opening balance directly · ข open by month and form, clear when that period's tax is paid in the program · ค file the month's return in the program retroactively · ง other | No statute prescribes a program step; practice is to open prior-month balances and clear them when the tax is paid, with payment evidence. A direct JV to a control account conflicts with the internal rule. Built: plain trial-balance lines with no way to clear. | **Ruled 2026-12-08:** direct payment with evidence; no back-filing in the program. Rec: none at mapping; Sana's ruling pack recommended it | no primary source (practice question; RC ข้อ 77 นโยบาย; MA ข้อ 77) |
| 78 | Opening PIT / SSO payables (2153 / 2160): how are they cleared? | ก a plain payment voucher clears the opening balance, no return in the program · ข file ภ.ง.ด.1 and สปส.1-10 retroactively · ค other | Same principle as 77: clear through a payment path that records payment evidence and cannot duplicate payroll or tax entries; MA prefers a direct payment over back-filing. Built: no path clears it. | **Ruled 2026-12-08:** direct payment with evidence; no back-filing in the program (ก). Rec: none at mapping; Sana's ruling pack recommended ก | no primary source (practice question; RC ข้อ 78 นโยบาย; MA ข้อ 78) |
| ผ.4 | No mandated per-line or per-total VAT | as item 1 (D-01-1: A total · B per line) | True for the statute and ป.86; ruling 691 concerns an abbreviated invoice only, so it does not prove total computation for every full invoice. Same open choice as item 1. | **Not ruled 2026-12-08** (item 1 stays open). Rec: none (follows item 1). **Ham ruling 2026-12-08 round 3 (Sana's recommendation, research-backed):** A, as item 1 (D-01-1) | [กค 0706/พ./691](https://www.rd.go.th/30745.html) · [ป.86/2542](https://www.rd.go.th/3568.html) |
| ผ.11 | Per-establishment issue; full invoices in sequence | as item 7 (a setting) | ม.86 ว.3 per establishment and ruling 9254 (issue in order) confirmed; a separate series or restart rule is not shown; keep as the D-03-2 setting. | **Ruled 2026-12-08:** B, as item 7 — a setting, not mandatory. Rec: as item 7 (A; research leans B) | [ม.85–86](https://www.rd.go.th/5208.html) · [กค 0811/พ.9254](https://www.rd.go.th/25290.html) · [ประกาศ VAT 89](https://www.rd.go.th/3374.html) |
| ผ.16 | No trace-free edits: apply to all tenants? (D-04-1) | A all tenants · B only where the sources bind | ฉบับ 89 ข้อ 12 and ป.121/2545 ข้อ 6(1)(ค) bind computerised VAT records and electronic Revenue-Code documents; scope beyond them is a design decision. D-04-1 was excluded from the accountant file; its Rec A is not contradicted. | **Ruled 2026-12-08:** A — all tenants (D-04-1). Rec: A (Medium) | [ประกาศ VAT 89](https://www.rd.go.th/3374.html) · [ป.121/2545](https://www.rd.go.th/13489.html) · [RD 02-2566](https://www.rd.go.th/fileadmin/user_upload/tortor/standard/STD-02-2566_Data_Retention_V01.00.0000.pdf) |

## 4. Open D-points the research now answers

Item status is the crosswalk status. "Matches" does not close an item whose own status is pending evidence. Reverses first (bold), then partial, then matches.

| D-point | item | research says | vs Rec | asked of Ham |
|---|---|---|---|---|
| **D-05-1** | 10 (Ham ruling) | Two separate rights: deferral into a later ภ.พ.30 ends at invoice month + 6 (ม.82/3 ว.4, ประกาศ 4/76); past that, an additional return of the original month plus refund within 3 years of its filing deadline (ม.84/1(1)). Never a current ภ.พ.30; no single earlier-of date. | reverses the "block at the earlier" half of the Rec (keeps "show both" and "never into a current ภ.พ.30") | **Ruled 2026-12-08:** two separate rights, no earlier-of deadline, never into a current return (research replaces the Rec). Asked: research reverses the "block at the earlier" half: choose |
| **D-06-4** | 20 (Ham ruling) | A successful e-WHT remittance means no ภ.ง.ด.3/53 line and no 50 ทวิ; keeping the line is a duplicate filing (a filing error to fix, not "illegal"). | reverses Rec B ("file and issue as usual") | **Ruled 2026-12-08:** research replaces Rec B — no ภ.ง.ด.3/53 line and no 50 ทวิ after a successful e-WHT remittance; an ordinary transfer or a failed e-WHT keeps the normal flow. Asked: research reverses Rec B: choose |
| D-01-3 | 3 (Ham ruling) | พ.ร.ฎ. 10 ม.5 exempts the baht fraction; the e-Filing payment page settles that a ภ.พ.30 payment drops the satang and a ภ.พ.36 payment keeps it; how the difference is posted is unruled. | partial (Rec C stays) (dated note 2026-12-08 round 3: Rec C is replaced for the ภ.พ.30 by the ruling, §9) | **Ruled 2026-12-08 round 3:** the satang a ภ.พ.30 payment drops goes to other income (§9). Asked: open part: the posting (Ham); Rec C = keep exact satang meanwhile |
| D-02-2 | 5 (Ham ruling) | A narrow rule exists: rubber stamp barred for the two legends of a document set where the tax invoice is not the first document (ประกาศ 39 as amended by 182); not for generic "ต้นฉบับ" or system-printed legends. | partial — reverses Rec B in part (a narrow legal rule exists) | **Ruled 2026-12-08:** research replaces Rec B — the ban applies only in the ประกาศ 39 / 182 case; legends are system-printed. Asked: open part: whether to state the narrow rule as law for those two legends |
| D-03-2 | 7 (Ham ruling) | ม.86 ว.3 requires issue per establishment; no source requires a separate running series per branch; research leans to default (B). | partial (Rec A) | **Ruled 2026-12-08:** B — a setting, not mandatory (research replaces Rec A). Asked: open part: mandatory (Rec A) vs default; both become a setting |
| D-04-3 | ผ.17 (pending evidence) | ม.13 ว.3: networked books must sit on a computer in the Kingdom; supports Rec A (Thailand-resident copy or inspector permission). A foreign cloud cannot be concluded from ม.13 alone. | partial (Rec A) | open part: the foreign-cloud question (SP3 Q6) |
| D-04-4 | 9 (pending evidence) | ป.121/2545 ข้อ 7–8 name ภ.อ.11, but RC asks to separate that process from RD 02-2566 and DBD storage rules; applicability per tenant unverified. | partial (Rec A, Weak) | open part: one reminder for every company |
| D-06-1 | 17 (Ham ruling) | Law settles the meaning: "once" = a fixed amount A added once, payee bears the rest; "in full" = N/(1−r). The default of field A is not settled. | partial (Rec B) | **Ruled 2026-12-08:** B — A user-entered, defaulted to the first-round tax; the mode is chosen per contract, no silent default (§2). Asked: open part: default of field A (Rec B = first-round tax); see §2 for the link to item 47 |
| D-06-5 | 21 (Ham ruling) | General 15% ภ.ง.ด.2 confirmed with conditions (10,000.00 → 1,500.00); exempt or other-rate interest types are open. | partial (Rec B) | **Ruled 2026-12-08:** B. Asked: open part: v1 scope (Rec B = out of v1, manual) |
| D-08-2 | 28 (pending evidence) | No primary rule found for a paper receipt; ม.105 ทวิ ff. not read; mirroring the invoice procedure is a control practice. | partial (Rec A, Weak) | open part: no primary rule; Rec A stands only as a control rule |
| D-11-1 | 37 (pending evidence) | Books: liability until delivery or performance (matches Rec A); CIT treatment of advances outside ป.73/2541 by contract type is open. | partial (Rec A) | open part: the CIT side; Rec A keeps a year-end review flag |
| D-12-1 | 43 (Ham ruling) | The ภ.พ.30 has one signature box; no text on a partial split. All-or-nothing per return stays a design choice until a source appears. | partial (Rec A) | **Ruled 2026-12-08:** A, as a design choice. Asked: open part: confirm Rec A as a design choice |
| D-14-2 | 62 (settled — mock differs) | Statute text (ม.65 ตรี(12), กค 0702/2531) says "ห้าปี" (Rec A = years); FR §1 ข้อ 63 says "5 รอบระยะเวลาบัญชี" (CS / MA also periods); no source rules on how a short period counts. The opened statute outranks FR (crosswalk precedence rule 4), so the point does not follow FR; it stays pending. | partial (Rec A) | years (Rec A, per the opened statute) vs accounting periods, and short-period counting: pending (accountant, item 62) |
| D-15-1 | 68 (Ham ruling) | The notice lets a company choose one of nine presentations (ข้อ 6); no evidence which SMEs use most; the 2026-10-17 ruling (2.7) is consistent with MA and is not a conflict; it differs from the Rec A pair. | partial (Rec A) | **Ruled 2026-12-08:** format 2.7 (Ham 2026-10-17); Rec A not adopted. Asked: open part: how many of the nine to build beyond 2.7 |
| D-16-2 | 74 (pending evidence) | Proration by days held to the sale date is a reading of ป.3/2527 ข้อ 3; no explicit disposal text; the start / end day rule must be stated. | partial (Rec A, Weak) | open part: the disposal-day rule |
| D-17-1 | 35 (pending evidence) | Dates must be kept as separate facts (confirmed); which date to print is not decided (A tax-point date vs B actual date flagged ออกล่าช้า); no reversal of Rec B proven. | partial (Rec B, Weak) | open part: the printed date (A is the literal ruling-941 directive) |
| D-18-3 | 82 (pending evidence) | 135-character file (SSO sample of 2010) vs the e-Service .xlsx template: neither format confirmed. | partial (Rec B) | open part: Rec B (e-Service template) stands with a live upload test |
| D-19-2 | 50 (pending evidence) | The ภ.ง.ด.54 form has only หักนำส่ง / ออกภาษีให้; a VAT base under "once" has no source. | partial (Rec B) | **Ruled 2026-12-08:** B — foreign payer-borne tax in full only, no BEAR_ONCE for ภ.ง.ด.54; item 50 stays open for the accountant. Asked: open part: whether to open BEAR_ONCE for ภ.ง.ด.54 (Rec B = no); see §2 |
| D-19-3 | 51 (pending evidence) | Treaty-exempt payment: unclear; case by case, no automatic zero filing. | partial (Rec B; consistent only as an optional prompt) | **Interim ruling 2026-12-08:** no automatic zero-amount ภ.ง.ด.54, prompt case by case; the duty question stays pending (accountant). Asked: open part: COR-attachment policy |
| D-02-1 | 4 (Ham ruling) | Scoping choice, not a tax rule; keep ม.82/16 registrants out of scope. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-03-1 | 6 (Ham ruling) | No source makes a gap an offence by itself; gap report with each gap explained. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-04-2 | 8 (Ham ruling) | Floor = max of the legal clocks plus legal hold; 10 years is a policy option, not law. | matches Rec A | **Ruled 2026-12-08 (round 2):** A. Asked: confirm Rec A |
| D-05-2 | 11 (Ham ruling) | Window is invoice month + 1 to + 6; January invoice accepted in July, rejected in August; no warning at month 5. | matches Rec B | **Ruled 2026-12-08 (round 2):** B. Asked: confirm Rec B |
| D-06-2 | 18 (Ham ruling) | Apply 1% (กฎกระทรวง 402) to payments 1 Jan 2569 to 31 Dec 2570 via the ม.3 ปัณรส bank channel only, with an e-WHT flag; ท.ป.371/2569 (opened 2026-12-08: ordered 17 พ.ย. 2569, in force 1 ม.ค. 2569, 1% to 31 ธ.ค. 2570 where remitted under ม.3 ปัณรส) makes Rec A's "order pending" note stale. | matches Rec A | **Ruled 2026-12-08 (round 2):** A, without the "order pending" note. Asked: confirm Rec A |
| D-06-3 | 19 (Ham ruling) | No automatic recalculation of Jan–Oct 2569 payments; keep actual withheld / remitted amounts and flag candidates. Route (FR §1 ข้อ 19): withholding under ม.3 เตรส is credited under ม.60 and refunded under ม.63, applied mutatis mutandis; keep the payee's credit or refund apart from the payer's correction of an over-remittance; check e-WHT rate eligibility per transaction before correcting a past item. | matches the Rec (flag only) | **Ruled 2026-12-08 (round 2):** the flag-only Rec. Asked: confirm Rec (flag only) |
| D-07-1 | 46 (Ham ruling) | ภ.พ.36 input-VAT credit locked to the month of remittance and RD receipt (ป.104 ข้อ 5; ruling กค 0706(กม.07)/พ./868). | matches Rec A | **Ruled 2026-12-08 (round 2):** A. Asked: confirm Rec A |
| D-08-1 | 27 (Ham ruling) | No statutory cap; a cumulative cap is a design rule, soft block with override and reason (research and round 1). | matches Rec A | **Amended 2026-12-08 (round 2):** a hard block per tax code, no override (ADR-0011). 2026-12-09: the VAT cap counts the live CNs net of the live DNs, per tax code; the per-line credit cap is unchanged (Sana's reading of the round-2 ruling, consistent with its stated reason; Ham may veto): ADR-0014. Asked: **Ruled 2026-12-08:** A. Asked: confirm Rec A |
| D-08-3 | 29 (Ham ruling) | Event month, or the next when necessary (ม.86/9–10); beyond that warn and require a necessity reason. | matches Rec A | **Ruled 2026-12-08:** A. Asked: confirm Rec A |
| D-09-2 | 33 (pending evidence) | Ruling 6743: a delivery note and billing without payment did not itself trigger VAT, but it is fact-specific; payment, an earlier tax invoice or use still create the tax point. | matches Rec B (item still pending evidence) | confirm Rec B (manual use-date field); the legal point stays open |
| D-09-1 | 32 (Ham ruling) | Special tax points exist by transaction type; research supports deferring behind a manual tax-point override. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-10-1 | 40 (pending evidence) | Register within 30 days of crossing, VAT owed from the crossing; the two unsourced claims are not modelled until sourced (item still pending evidence). | matches Rec B | confirm Rec B |
| D-11-2 | 38 (Ham ruling) | The result depends on contract type; manual adjustment in v1 with a warning. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-11-3 | 39 (Ham ruling) | Service VAT timing confirmed (ม.78/1(1)); ใบแจ้งหนี้ default with a warning before an early tax invoice. | matches Rec A (timing rule only; the default-document design stays a product choice) | **Ruled 2026-12-08:** A. Asked: confirm Rec A |
| D-13-1 | 53 (pending evidence) | 8 มี.ค. 2570 cannot be confirmed; base is end of ก.พ. 2570 (ประกาศ 2 พ.ย. 2526); keep a dated parameter (item still pending evidence). | matches Rec B | confirm Rec B |
| D-13-2 | 54 (pending evidence) | ม.47 core amounts confirmed (60,000.00 / 60,000.00 / 30,000.00 / 30,000.00 / 60,000.00); other caps not checked (item still pending evidence). | matches Rec A | confirm Rec A |
| D-13-3 | 55 (Ham ruling) | Round per insured person, 50 satang up (ม.46 วรรคห้า): 82.50 → 83, 500.525 → 501, 500.49 → 500. | resolves the Rec "more" (the one-page ม.46 check is done) | **Ruled 2026-12-08:** per insured person, 50 satang up (research replaces the Rec "more"). Asked: confirm: round per insured person, 50 satang up |
| D-13-4 | 56 (Ham ruling) | Dated wage-base table (17,500.00 for 2569–2571; 20,000.00 for 2572–2574; 23,000.00 from 2575; floor 1,650.00) plus the 9-province relief for wage months Dec 2568 to May 2569 by registration province: ม.33 3% each side, ม.39 283 บาท a month; ข้อ 3 lets the excess already paid be refunded ([ประกาศกระทรวงแรงงาน](https://ratchakitcha.soc.go.th/documents/100888.pdf)). | matches Rec B | **Ruled 2026-12-08 (round 2):** B; how the 1,650 floor applies to a part month stays open (item 58; settled 2026-12-09, §8). Asked: confirm Rec B |
| D-14-1 | 61 (Ham ruling) | "ภาษีที่ชำระขาด" = ½ × actual annual tax − ภ.ง.ด.51 tax paid, before WHT; 20% only if the estimate is short by more than 25% without reasonable cause. RC confirms with conditions: the example holds for the estimate-short case; non-filing and the actual six-month profit are separate cases. | matches Rec A | **Ruled 2026-12-08 (round 2):** A. Asked: confirm Rec A |
| D-14-3 | 63 (Ham ruling) | Ordinary companies: oldest loss first, capped at the period's net profit; BOI exception (separate pool). | matches Rec A | **Ruled 2026-12-08:** A — FIFO with a separate BOI loss pool. Asked: confirm Rec A |
| D-14-4 | 64 (Ham ruling) | Show the statutory 20% plus a hint; ท.ป.81/2542 ข้อ 16 covers only the ม.67 ตรี surcharge. | matches Rec B | **Ruled 2026-12-08 (round 2):** B. Asked: confirm Rec B |
| D-15-2 | 69 (Ham ruling) | Cash flow is optional for NPAEs; whether v1 drafts it is scope. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-15-3 | 70 (pending evidence) | No newer notice found, DBD index unreadable by tooling; version stamp plus manual check (item still pending evidence). | matches Rec A | confirm Rec A |
| D-16-1 | 73 (Ham ruling) | Straight line first is scope; the decree also allows other methods; the "over 95%" claim is removed. | matches Rec A | **Ruled 2026-12-08:** A. Asked: confirm Rec A |
| D-16-3 | 75 (Ham ruling) | Days / 365 capped at the full-year amount (31/365 = 8,493.15; 90/365 = 24,657.53); only a partial period spanning 29 ก.พ. is open (item still pending evidence). | matches Rec A except the 29 ก.พ. case | **Ruled 2026-12-08 round 3:** A, ÷ 365 also across 29 ก.พ. (V-14; §9). Asked: confirm Rec A; the 29 ก.พ. case stays open |
| D-16-4 | 76 (Ham ruling) | The allowance is tax-only (fixed assets ≤ 200M, employees ≤ 200; thresholds per MA and the question text, RC asks to verify eligibility); manual ภ.ง.ด.50 adjustment in v1. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-17-2 | 36 (Ham ruling) | Show only statutory rates; relief depends on tax type, conditions and effective date. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-18-1 | 80 (pending evidence) | Central format V2.0 files via RD Prep column mapping to .rdx; real templates and an upload test still needed (item still pending evidence). | matches Rec A | confirm Rec A |
| D-18-2 | 81 (pending evidence) | Two channels; RD publishes no ภ.พ.30 import layout (item still pending evidence; corrected 2026-12-09, §8: RD publishes the RD Prep DataTransfer format). | matches Rec A | confirm Rec A |
| D-18-4 | 83 (pending evidence) | Form dates settled: สปส.1-10 ฉบับ 2 พ.ศ. 2568 from 1 Jan 2569; new ภ.พ.30 from 1 Mar 2569. The RD Prep minimum version 1.3.2+ for the new forms has no release note (item still pending evidence; 2026-12-09, §8: the RD e-Filing banner names V.1.3.2, not a minimum). | matches Rec A on the dates | confirm Rec A; the RD Prep version stays open |
| D-19-1 | 49 (Ham ruling) | Never auto-apply a treaty rate or 0%; the user records treaty and residence evidence; fallback 15%, dividends 10%. | matches Rec B | **Ruled 2026-12-08:** B. Asked: confirm Rec B |
| D-19-4 | 52 (pending evidence) | Classify per contract (กค 0702/1626: A cloud / SaaS, B and C custom programming); default FOR-SVC 40(8) 15% is unsafe (item still pending evidence). | matches Rec C | confirm Rec C |
| D-20-1 | 41 (pending evidence) | 7% to 30 Sep 2570 (พ.ร.ฎ. 807); no default row after expiry, block posting until the new decree is entered; the lawful rate with no decree is open (item still pending evidence). | matches Rec B | confirm Rec B |
| D-20-2 | 42 (Ham ruling) | Adjustment notes take the rate of the original transaction; check the transitional clause of any rate decree. | matches Rec A | **Ruled 2026-12-08 (round 2):** A. Asked: confirm Rec A |

Dated pointer 2026-12-09 (FC): D-14-2 / item 62 is `settled — mock differs` (FC §1 ข้อ 62: five accounting periods, a short period counts as one; the "stays pending" wording of that row is superseded). D-13-1 / item 53: do not use 8 มี.ค. 2570 for the ภ.ง.ด.1ก of tax year 2569: notice no. 9's 8 มี.ค. extension covers only due dates 1 ก.พ. 2567 – 31 ม.ค. 2570; the FC reference date is 1 มี.ค. 2570 (28 ก.พ. 2570 is a Sunday, next working day, ป.117/2545). See item 53 and [FC](FACT-CHECK-2026-12-09.md) §1 ข้อ 53. Pointer only, no ruling reworded.

Not answered by the research (3 of the 56 D-points): D-01-1 and D-01-2 (asked in §3a), D-04-1 (see ผ.16 in §3b). D-01-2 and D-04-1 were ruled 2026-12-08; D-01-1 stays open. Round 3 (2026-12-08): D-01-1 ruled (§9).

## 5. Interim items the research answers (not rulings)

The P-items and the group 06 / 07 leftovers are interim defaults, not rulings. Each row says what the research found and what is built today.

| interim item | item(s) | research | built default today | asked of Ham |
|---|---|---|---|---|
| P-01 input-VAT claim window | 12 (Ham ruling) | Upper bound invoice month + 6 and the reason are law; the recorded-month floor is a system limit. | claim not before the month recorded; kept; add received date and reason code | **Ruled 2026-12-08:** keep as built. Asked: keep or drop the floor (§3b) |
| P-02 expired window | 13 (pending evidence) | VAT to 5170 is the accounting treatment, but check the original-month refund route first; CIT deductibility of expired-window VAT is open. | gross recorded, VAT to cost 5170; kept for booking; add the refund-route check and a CIT flag | nothing now; open part in §6 |
| P-03 vendor credit note | 14 (Ham ruling) | Buyer reduces input VAT in the month the credit note is received (ม.82/10); debit notes keep the window. | reduces input VAT in the month received | **Ruled 2026-12-08 (round 2):** confirmed; keep as built. Asked: confirm the built default |
| P-04 unclaimable VAT on an asset | 15 (pending evidence) | Capitalising into asset cost (TAS 16) is the accounting treatment; tax depreciation depends on the cause of non-claimability. | capitalised; kept for accounting | nothing now; tax side open (§6) |
| P-05 expense-claim VAT | 16 (pending evidence) | Normal case: a full tax invoice in the company name (ม.86/4, 86/14); other ม.86/14 documents and employee-name invoices open. | claimable only on a full tax invoice in the company name; kept for the normal case | nothing now; edge documents open (§6) |
| P-08 settling a bill with WHT-typed lines | 24 (Ham ruling) | An offset counts as a payment, so WHT applies. | prepayment, netting and write-off of such a bill refused | **Ruled 2026-12-08 (round 2):** reversed: WHT applies to an offset; netting is allowed together with WHT (ADR-0012). Asked: confirm: the built default changes (netting allowed with WHT) |
| P-09 bank-fee tolerance | 26 (Ham ruling) | The law sets no tolerance; policy. | 100.00 per document, rounding 1.00; kept | **Ruled 2026-12-08:** keep as built. Asked: see §3a item 26 |
| P-10 deposit output VAT | 34 (Ham ruling), ผ.32 (Ham ruling) | VAT arises when a deposit or advance tied to the price is received (ป.73/2541 ข้อ 2; ม.78/1(1)); exceptions: returnable containers, qualifying rent deposits; retention taxed on the gross progress payment. | no output VAT posted on a deposit | **Ruled 2026-12-08 (round 2):** reversed: output VAT when a deposit or advance that forms part of the price is received; exceptions: returnable-container deposits, qualifying rent deposits; the retention part of ผ.32 is not ruled (ADR-0012). Asked: confirm: the built default is reversed (output VAT and tax invoice at receipt) |
| P-11 WHT on a vendor prepayment | 25 (Ham ruling) | An advance that is consideration is withheld at payment; a refundable deposit is not (ป.73/2541 ข้อ 1). | no WHT on the prepayment PV | **Ruled 2026-12-08 (round 2):** reversed: withheld at payment when the advance is consideration; a refundable deposit is not (ADR-0012). Asked: confirm: the built default changes (WHT when the advance is consideration) |
| group 06 "Still [SP-R]": ภ.พ.36 gross-up base | 47 (Ham ruling), ผ.52 (Ham ruling), ผ.56 (Ham ruling) | The base is the gross-up, not the line net; in full: 117,647.06, VAT 8,235.29. | base = line net (100,000.00, VAT 7,000.00) | **Ruled 2026-12-08 (round 2):** ผ.56: the ภ.พ.36 base is "in full", as §2. Asked: **Ruled 2026-12-08:** in full only for foreign payments (§2). Asked: which formula: §2 |
| group 06 "Still [SP-R]": donation base / line 17 | 65 (Ham ruling) | Deduct eligible losses first, then ป.52/2537: one group at the cap → base × 2/102 (600,000.00 → 11,764.71, add back 38,235.29); both groups → 2/104 each (11,538.46). The flat 12,000 is wrong. | spent − 2% × base | **Ruled 2026-12-08 (round 2):** losses first, then ป.52/2537 (2/102; 2/104 each when both groups reach the cap). Asked: confirm: the built default changes |
| group 06 "Still [SP-R]": OB tax payables | 77 (Ham ruling) | Practice only; no statute. | plain trial-balance lines with no way to clear | **Ruled 2026-12-08:** direct payment with evidence; no back-filing in the program. Asked: choose the clearing path: §3b item 77 |
| group 06 "Still [SP-R]": CIT journal | 67 (Ham ruling) | Accepted practice: Dr prepaid CIT / Cr bank on ภ.ง.ด.51 (80,000.00); at year end Dr 5600 200,000.00 / Cr prepaid 80,000.00 + 1180 30,000.00 + CIT payable 90,000.00; pay ภ.ง.ด.50 Dr payable / Cr bank. Account codes and timing are TEAS spec. | no CIT journal; the user books 5600 by JV; no CIT payable account | **Ruled 2026-12-08 (round 2):** ภ.ง.ด.51 to prepaid CIT; at year end CIT expense against prepaid CIT and WHT receivable (1180), the rest to CIT payable, cleared when ภ.ง.ด.50 is paid; account codes and timing are TEAS spec (ADR-0013). Asked: confirm: the built default changes |
| group 07 "kept for now": withholding method by issue order | 57 (Ham ruling) | Method by pay type: regular salary by the annual-estimate method, bonus incremental; not by issue order. | by issue order (m2) | **Ruled 2026-12-08 (round 2):** by pay type (regular salary by the annual estimate, a bonus by the incremental method), not by issue order. Asked: confirm: the built default changes |
| group 07 "kept for now": 2190 deductions | 59 (Ham ruling) | No legal answer which account. | account 2190 | **Ruled 2026-12-08:** keep as built (2190). Asked: choose: §3b item 59 |
| group 07 "kept for now": SSO floor per slip | 58 (settled — mock differs since 2026-12-09, §8) | The 1,650 floor applies to a mid-month joiner, per month per person, not per slip (1,650.00 × 5% = 82.50 → 83.00). | floor per slip | settled (§8); the mock differs (per slip) |
| OB 2153 / 2160 (opening PIT / SSO payables) | 78 (Ham ruling) | Same principle as 77; clear through a payment path with evidence; MA prefers a direct payment over back-filing. | no path clears it | **Ruled 2026-12-08:** direct payment with evidence; no back-filing in the program. Asked: choose the clearing path: §3b item 78 |

Not touched by the research: P-06 and P-07 (self-approval, approval amount).

## 6. Pending evidence — no decision now

43 rows, all with crosswalk status pending evidence (60 added 2026-12-08: only its สปส.1-10 month field is open). None is treated as decided; each waits for the evidence named. After the Rev 3 reconciliation of 2026-12-09 (§8): 41 rows — 3 and 58 left pending evidence (notes on their rows); 81, 83 and ผ.76 gained evidence and stay. Round 3 (2026-12-08, §9): 39 rows — item 75 and ผ.71 (which follows it) are ruled; their rows stay below with dated notes.

| id | topic | evidence still missing |
|---|---|---|
| 3 | Baht-fraction exemption on returns | a portal test of the e-Filing payment page (is the satang dropped for ภ.พ.30 and ภ.พ.36?) and how the difference is posted (dated note 2026-12-08 round 3, §9: the posting is ruled — to other income; the portal test remains a verification note, not a blocker) (2026-12-09, §8: the e-Filing page, opened, settles that a ภ.พ.30 payment drops the satang and a ภ.พ.36 payment keeps it; now product choice — only the posting is open) |
| 9 | ภ.อ.11 reminder for electronic-only storage | the ภ.อ.11 process separated from RD 02-2566 and DBD storage rules; applicability per company |
| 13 | Expired input VAT: expense and CIT deduction | no source puts expired-window VAT into a forbidden or an allowed CIT group (ม.65 ตรี (6 ทวิ), พ.ร.ฎ. 243 by cause) |
| 15 | Unclaimable VAT on assets: capitalise | tax base and tax depreciation by cause of non-claimability (ม.82/5(2) vs (4) and (6)) |
| 16 | Expense claim: VAT only on full invoice | other ม.86/14 documents and employee-name invoices |
| 23 | ช่องลำดับที่และเล่มที่ใน 50 ทวิ | proof that a blank "ลำดับที่" / "เล่มที่" is acceptable; numbering design tied to items 45 / 53 |
| 28 | Cancel a wrong paper receipt | a primary rule for cancelling a paper receipt (ม.105 ทวิ ff. not read) |
| 30 | Reason wording printed on CN/DN | MA's extra reasons per ฉบับ 82 (CN 5, DN 2) not checked against the notice |
| 31 | Mixed correction: one note or CN + DN | contract evidence for a net combined signed note |
| 33 | Delivery note as use of service | ruling 6743 is fact-specific; no general rule that a delivery note is "use" |
| 35 | Date printed on late first invoice | which date to print on a late first invoice (ruling 941: tax-point date vs actual date) |
| 37 | Customer advances outside ป.73/2541 | CIT treatment of advances outside ป.73/2541 by contract type |
| 40 | Sales over 1.8M before registration | ประกาศ 57 ข้อ 12 not opened: registrant status from the ภ.พ.01 date and full pre-registration input-VAT denial unsourced |
| 41 | VAT rate after 30 Sep 2570, no decree | the lawful VAT rate after 30 Sep 2570 if no decree is made |
| 50 | ภ.ง.ด.54 รองรับออกภาษีให้ครั้งเดียว | a VAT base under "once" for ภ.ง.ด.54 has no source (ruled 2026-12-08: in full only, D-19-2 Rec B; the item stays open for the accountant) |
| 51 | ยกเว้นตามอนุสัญญา ต้องยื่น ภ.ง.ด.54 ศูนย์หรือไม่ | RD guidance on a zero ภ.ง.ด.54 under a treaty; COR-attachment policy (interim ruling 2026-12-08: no automatic zero filing, prompt case by case; the duty stays pending) |
| 52 | SaaS/คลาวด์ต่างประเทศ ประเภทเงินได้ใด | contract-by-contract classification (กค 0702/1626); no general rule for SaaS / cloud |
| 53 | กำหนดยื่น ภ.ง.ด.1ก ออนไลน์ปี 2569 | confirmation of the online due date of ภ.ง.ด.1ก for tax year 2569 (8 มี.ค. 2570) |
| 54 | ค่าลดหย่อนที่ v1 ต้องรองรับ | allowance caps beyond ม.47 not checked |
| 58 | ฐานค่าจ้าง 1,650 ใช้กับเดือนที่จ่ายไม่เต็ม | proof that the 1,650 floor applies to a mid-month joiner (2026-12-09, §8: settled — mock differs on กฎกระทรวง 2568 ข้อ 3 and สปส.1-10 ฉบับ 2 คำชี้แจง ข้อ 1, 4 and 6) |
| 60 | ภ.ง.ด.1 และ สปส.1-10 งวดเดือนใด | the month field in the สปส.1-10 file (HB §4); the rest of the item was ruled 2026-12-08 (§1) |
| 62 | Loss carry-forward: five years or periods | years vs accounting periods, and short-period counting |
| 70 | Is the 2566 DBD notice still current | DBD law index unreadable by tooling; "no newer notice" is not proven |
| 74 | Depreciation in the year of sale | explicit disposal text; start / end day rule |
| 75 | Day divisor 365 or 366 for depreciation | a partial holding period spanning 29 ก.พ. (round 3, 2026-12-08, §9: ruled — ÷ 365 also across 29 ก.พ., V-14; no evidence is still missing) |
| 80 | ยื่น ภ.ง.ด.3/53 ออนไลน์ ไฟล์ใด | real RD Prep templates and an upload test of V2.0 files |
| 81 | ไฟล์ของ ภ.พ.30 | an RD-published ภ.พ.30 import layout; a real template (2026-12-09, §8: RD publishes the RD Prep ภ.พ.30 DataTransfer format V01.00.0001 (24 ก.พ. 2569) for ยื่นรวม filers; a template and an upload test remain) |
| 82 | ส่ง สปส.1-10 ด้วยไฟล์ใด | acceptance of the 135-character file vs the e-Service .xlsx; a real SSO template and an upload test |
| 83 | แบบฟอร์มใหม่ปี 2568-2569 | the RD Prep minimum version (1.3.2+) for the new forms: no release note or official notice; the form dates themselves are confirmed (2026-12-09, §8: the RD e-Filing banner says V.1.3.2 supports the new ภ.พ.30 from 1 มี.ค. 69; it names no minimum) |
| ผ.2 | Buyer claim: lower of printed and computed | materiality under ม.82/5(2) before cutting a claim |
| ผ.7 | English and baht invoices pre-approved | business type and notice conditions before English becomes the default |
| ผ.12 | Monthly reset; series by customer or cash/credit | rulings 11941 and 4076 not confirmed from RC's own sources |
| ผ.17 | 10 years not a minimum; books in Thailand | whether a foreign cloud may hold the books (ม.13 ว.3 alone is not enough) |
| ผ.26 | หนังสือรับรอง 50 ทวิ และกำหนดยื่น | meaning of "ลำดับที่", the 7 tick boxes and the online due date (tied to items 45 / 53) |
| ผ.28 | E-signed invoice replacement | the e-tax channel's file-submission and reference-data rules |
| ผ.36 | Cancel-reissue date: paper vs e-tax | the e-tax channel requirement for the date on a replacement |
| ผ.46 | Rate decree history 646 to 807 | the continuous date range of every decree other than 646 and 807 |
| ผ.61 | กำหนดยื่น ภ.ง.ด.1 และ 50 ทวิ ลูกจ้าง | the online due date and the 1ก tick details (tied to items 45 / 53) |
| ผ.65 | Voluntary-filing surcharge relief ladder | reconciled wording of the ท.ป.369/2569 changes to ข้อ 14, 15, 17 |
| ผ.70 | VAT on sale of a registrant's used asset | exempt and mixed-use asset cases |
| ผ.71 | Tax depreciation cap and day proration | a partial period spanning 29 ก.พ. (round 3, 2026-12-08, §9: ruled with item 75, ÷ 365 also across 29 ก.พ.; no evidence is still missing) |
| ผ.76 | นำเข้า ภ.พ.30 ผู้ยื่นรวม | an RD-published ภ.พ.30 import layout; a real template (2026-12-09, §8: RD publishes the RD Prep ภ.พ.30 DataTransfer format V01.00.0001 (24 ก.พ. 2569) for ยื่นรวม filers; a template and an upload test remain) |
| ผ.77 | ไฟล์ สปส. 135 ตัวอักษร | current acceptance of the 135-character SSO file; a real template and an upload test |

Dated note 2026-12-09: item 62 is closed by **Ham ruling 2026-12-09** (see "Ham rulings 2026-12-09 (FC flags)" below); the row above is kept as recorded.

Dated pointer 2026-12-09 (FC): item 53: do not use 8 มี.ค. 2570 for the ภ.ง.ด.1ก of tax year 2569: notice no. 9's 8 มี.ค. extension covers only due dates 1 ก.พ. 2567 – 31 ม.ค. 2570; the FC reference date is 1 มี.ค. 2570 (28 ก.พ. 2570 is a Sunday, next working day, ป.117/2545). See item 53 and [FC](FACT-CHECK-2026-12-09.md) §1 ข้อ 53. Pointer only, no ruling reworded. Item 62 in this list is settled (see the D-14-2 row above). Items 50, 51, 52, 60: FC §1 notes are on the crosswalk rows; FC's pay-month default for the สปส.1-10 period (item 60) and its "file or correct the original" point for items 77 / 78 are flagged there for Ham, not applied.

## 7. Round 2 candidates

Not rulings when listed (after round 1). D-points and P-items Ham had not ruled where the research confirms the Rec, or reverses an interim P-default; one line each, for Ham's next round. Round 2 (2026-12-08) ruled every group below except "item still pending evidence", which waits for its evidence.
Left out: item 1 / ผ.4, the accountant items (D-13-1, D-14-2, D-16-3, D-19-4, 58) and the template items (D-01-3, D-18-1 to D-18-4). Round 3 (2026-12-08) then ruled item 1 / ผ.4 (D-01-1), D-01-3 and D-16-3 (§9).

Research confirms the Rec (item settled) — all ruled 2026-12-08 round 2:
- D-04-2 (8): confirm Rec A — retention floor = the longest legal clock plus legal hold; 10 years is a policy option.
- D-05-2 (11): confirm Rec B — claim window invoice month + 1 to + 6; no month-5 warning.
- D-06-2 (18): confirm Rec A — 1% only for bank-channel payments of 1 Jan 2569 to 31 Dec 2570, with an e-WHT flag.
- D-06-3 (19): confirm the Rec — flag only; keep actual withheld and remitted amounts.
- D-07-1 (46): confirm Rec A — ภ.พ.36 input VAT in the month of remittance and RD receipt.
- D-13-4 (56): confirm Rec B — dated wage-base table plus the 9-province relief.
- D-14-1 (61): confirm Rec A — ภาษีที่ชำระขาด = ½ × actual annual tax − ภ.ง.ด.51 tax paid.
- D-14-4 (64): confirm Rec B — show the statutory 20% plus a hint.
- D-20-2 (42): confirm Rec A — adjustment notes take the rate of the original transaction.

Research confirms the Rec, item still pending evidence (confirming the Rec does not close the item) — not ruled in round 2:
- D-09-2 (33): Rec B — manual use-date field.
- D-10-1 (40): Rec B.
- D-13-2 (54): Rec A — ม.47 core amounts; other caps unchecked.
- D-15-3 (70): Rec A — version stamp plus a manual check.
- D-20-1 (41): Rec B — no default rate row after 30 Sep 2570; block posting until the decree is entered.

Research reverses an interim P-default (the built default changes) — all ruled 2026-12-08 round 2 (ADR-0012):
- P-08 (24): netting a bill with WHT-typed lines is allowed, with WHT (an offset counts as a payment); built: refused.
- P-10 (34, ผ.32): output VAT and a tax invoice when a deposit or advance tied to the price is received.
- P-11 (25): WHT on a vendor prepayment when the advance is consideration.

Research confirms an interim P-default: P-03 (14) — input VAT reduced in the month the vendor credit note is received. Ruled 2026-12-08 round 2.

Not candidates (partial, an open part remains): D-04-3, D-04-4, D-08-2, D-11-1, D-16-2, D-17-1. Items 57, 65 and 67 reverse
interim group 06 / 07 defaults but carry no D- or P-id (§5); ruled 2026-12-08 round 2 (67: ADR-0013).

## 8. Rev 3 reconciliation (2026-12-09)

Rio's Rev 3 and Rimi's gap evidence (2026-12-08) were checked against this pack. No recorded ruling changed, and Rev 3
contradicts none of them. Primary sources opened on 2026-12-09 are listed in [REV3-EVIDENCE-2026-12.md](REV3-EVIDENCE-2026-12.md).

- Item 3 / D-01-3 is now a product choice for Ham: the RD e-Filing payment page waives the satang on payment except WHT
  returns (ภ.ง.ด.1, 2, 3, 53, 54) and ภ.พ.36, so a ภ.พ.30 payment drops the satang (200.39 → 200.00) and a ภ.พ.36 payment
  keeps it. Ham chooses how the dropped satang is posted; Rec C (exact satang) holds meanwhile. (Dated note 2026-12-08 round 3, §9: Ham ruled the posting — the satang goes to other income; Rec C is replaced for the ภ.พ.30.)
- Item 58 is settled — mock differs (its §5 and §6 rows and the §7 left-out list are superseded for it): กฎกระทรวง 2568
  ข้อ 3 and the สปส.1-10 ฉบับ 2 คำชี้แจง ข้อ 1 compute anyone paid below 1,650 on 1,650, with no part-month exception; the
  floor is per month per insured person. It no longer needs the accountant.
- Items 81 and ผ.76: RD does publish the RD Prep ภ.พ.30 data-transfer format (Version 01.00.0001, 24 ก.พ. 2569); the earlier
  "no published layout" wording is superseded. A real template and an upload test are still open.
- Every other pending row is unchanged; REV3-EVIDENCE-2026-12.md notes what Rev 3 added to 50, 51, 52, 53, 60, 62, 75, 80, 82 and 83.

## 9. Round 3 (2026-12-08)

Ham answered the decision card "Use all three recommendations" ("ข้อ 1 ใช้ยอดรวมต่ออัตรา · ข้อ 3 เศษสตางค์เข้ารายได้อื่น · ข้อ 75 หาร 365").
Each ruling is Sana's recommendation, research-backed, recorded as "Ham ruling 2026-12-08 round 3 (Sana's recommendation, research-backed)"; recorded 2026-12-09, after §8. The
earlier text of this file is kept as it was and carries dated notes. ADR-0014 records items 1 and 3; item 75 changes no
SP0 text.

- Item 1 / ผ.4 (D-01-1): A — VAT once per document per rate, `VAT_r = round_half_away_from_zero(Σ taxable base × r, 2)`; line amounts stay rounded per line; per-line VAT display-only, allocated by base with the residual on the largest-base line (first on a tie); VAT-inclusive pricing `round(gross_r × r / (1 + r), 2)`; abbreviated tax invoices the same. A CN / DN's VAT per tax code = the original `VAT_r` − `VAT_r` on the proposed values: D-01-2 rule B keeps its form and the ADR-0011 cap per tax code holds. (ADR detail, not ruling; ADR-0014: per tax code, the exclusive / inclusive branches, posting, allocation, notes after issue, and their open points. Not ruled: the purchase-side ข้อ 10 comparison method — recommendation per rate, or accept either legal printed figure; ผ.2 stays pending evidence — and the base with document-level allowances or an applied deposit.) Example (golden S-03): 0.03 + 2.33 + 5.29 = 7.65 per line against 109.42 × 7% = 7.6594 → 7.66 on the total.
- Item 3 (D-01-3): the satang a ภ.พ.30 payment drops goes to other income — Dr VAT payable the exact amount, Cr bank the amount paid (truncated to whole baht; 200.39 → 200), Cr an other-income account set in the posting rules the difference (0.39). The ภ.พ.36 and the WHT returns (ภ.ง.ด.1, 2, 3, 53, 54) are paid in full. The mock's exact-match rule at `frontend/src/mocks/engine/filings/payment.ts:60` must accept the truncated amount, for the ภ.พ.30 only (not changed). Verification note, not a blocker: Rev 3 still suggests one real-portal payment test before freezing.
- Item 75 (D-16-3): A — days held ÷ 365 × the annual amount, capped at the annual amount, also across 29 ก.พ. Vector V-14: 500,000.00 at 20%, bought 2028-02-15, 321 days, 100,000 × 321 / 365 = 87,945.21 (scenario S-23).
- ผ.71 (S-16-2): follows item 75 — its only open point, the 29 ก.พ. case, is the item 75 question; ruled with it (÷ 365).
- Counts: crosswalk Ham ruling 59 (was 54), pending evidence 39 (was 41), product choice 0 (was 3).
- Fixtures: S-03 gains a `teas2Delta` (7.66 against TEAS 1's 7.65) and S-17 notes it; neither is held on D-01-1 any more; S-23 gains V-14.

## Ham rulings 2026-12-09 (FC flags)

Ham, 2026-12-09 10:44 Bangkok, answering the six flags of the fact-check report (FACT-CHECK-2026-12-09.md, recorded in commit cef2256): "เอาตามที่เสนอเลย" (go with what was proposed). The outcomes below are those proposals; each is tagged as a Ham ruling or as an orchestrator interim default.

- 62 / D-14-2 — **Ham ruling 2026-12-09**. Count five accounting periods; a short first or changed ม.65 period counts as one. Status stays `settled — mock differs`.
- 53 / D-13-1 — **Ham ruling 2026-12-09**. The ภ.ง.ด.1ก deadline is the end of ก.พ. of the following year, moved to the next working day when it falls on a holiday (ป.117/2545). The online extension applies only while a notice in force covers that due date. As of 2026-12-09 that gives 1 มี.ค. 2570 for tax year 2569, because notice no. 9 covers due dates only up to 31 ม.ค. 2570. The mock (end of Feb, no shift) is to be fixed in the spec, not now. Status stays pending evidence (a renewal notice is not ruled out).
- 3 / D-01-3 — **Ham ruling 2026-12-09**. ADR-0014 and the round-3 truncation stand. Open action: test one real ภ.พ.30 payment through e-Filing to the receipt before the rule is locked. Status is not changed to settled.
- 72 — **Ham ruling 2026-12-09**. Correct-at-origin rule: a mis-recorded balance is corrected at its originating entry; reclassification in the working paper is only for a correct balance whose presentation changes, for example an overdraft shown as a current liability.
- 60 — **Orchestrator interim default (not a Ham ruling)**. FC's case (wage due 5 ต.ค., paid on time) is V-12; the 2026-12-08 ruling gives the same answer there (period ต.ค., SSO due 15 พ.ย.), so nothing in it changes and V-11's SSO due date stays. The สปส.1-10 month field, left pending on 12-08, gets FC's interim default: the month the wage was paid and deducted, editable until the export format is confirmed. In the late-pay case (V-11) the default (ต.ค.) differs from the wage-due month (ก.ย.); that case stays pending evidence, open for Ham.
- 77 / 78 — **Orchestrator interim default (not a Ham ruling)**. "No back-filing in the program" stays. If an original return was never filed or was wrong, filing or correcting it for its own period happens outside TEAS 2. Whether TEAS 2 only warns at opening-balance import or supports that correction is open for Ham.

### Explicit rulings 2026-12-09 10:56

Ham, 2026-12-09 10:56 Bangkok: "ข้อ 60 คง ruling 8 ธ.ค. รวมกรณีจ่ายช้า: งวด สปส. = เดือนที่ค่าจ้างถึงกำหนด (ม.47 วรรคสาม) ช่องงวดแก้ได้ / ข้อ 72 ถ้าบันทึกผิด แก้ด้วยรายการปรับปรุง (กลับรายการแล้วลงใหม่) ไม่แก้รายการที่ post แล้ว / ข้อ 77–78 Ham ruling: ระบบแค่เตือนและบันทึกชำระล้างยอดยกมา ไม่รองรับการแก้แบบงวดเดิม / capture ต่อพรุ่งนี้ตามแผน"

- 60 — **Ham ruling 2026-12-09**. Supersedes the "Orchestrator interim default" for 60 recorded at f7d91c9 (the earlier lines stay). The 2026-12-08 ruling stands and covers late pay: the SSO period, which is the สปส.1-10 month field, is the month the wage fell due (ม.47 วรรคสาม); the field is editable by the user. V-11 (due 30 ก.ย., paid late 3 ต.ค.): field ก.ย.; ภ.ง.ด.1 ต.ค.; SSO due 15 ต.ค. V-12 (due 5 ต.ค., paid on time): field ต.ค. Crosswalk status `pending evidence` → `Ham ruling` (mock differs: one pay-date month).
- 72 — **Ham ruling 2026-12-09**. Supersedes (refines) the "corrected at its originating entry" wording of f7d91c9: a mis-recorded balance is corrected by an adjusting entry (reverse it and re-post); a posted entry is never edited. Working-paper reclassification remains only for a correct balance whose presentation changes.
- 77 / 78 — **Ham ruling 2026-12-09**. Supersedes the "Orchestrator interim default" for 77 / 78 of f7d91c9: the system only warns and records a payment that clears the opening balance; it does not support correcting the original period's return. Status stays `Ham ruling`.
- Capture — the TEAS 1 golden capture continues tomorrow as planned (Ham 2026-12-09). Ham's (ก) answer means no TEAS 1 data migration, which is already SP0 D-03. No plan edit.

## 10. Task 10 follow-up (2026-12-10)

Ham, 2026-12-10 10:45 Bangkok: "ยืนยันข้อตัดสิน Task 10 ทั้ง 3 ข้อ (run model, layout ชั่วคราว, wageMonth) / HQ-T10-1 = (ก) ขายสดเมื่อใบเสร็จมีรายการสินค้าและส่งของแล้ว เงินรับล่วงหน้าใช้เอกสารมัดจำ / HQ-T10-2 ยังไม่ตัดสิน ไม่กระทบค่า เพิ่มในคำถามนักบัญชี / HQ-T10-3 เพิ่มพนักงานทำงานเต็มปี ใช้ค่าลดหย่อนส่วนตัว 60,000 กับหักค่าใช้จ่าย 50% ไม่เกิน 100,000 ไม่ต้องรอข้อ 54 / HQ-T10-4 และ S-19, S-34 เพิ่ม flag SME ทุก scenario ภาษีนิติบุคคล แล้วคิดภาษีและเงินเพิ่มตามอัตราของสถานะนั้น"

- Task 10 decisions: **Ham ruling 2026-12-10** (were orchestrator decisions). Run model: S-01..S-18 and S-20 share one company per key in TEAS 1 capture order; S-19 and S-21..S-34 each run in a fresh company, run month December 2026, D+0 = 2026-12-10. Interim journal layout: `layoutInterim` / `layoutGross` (`fixtures/golden/README.md`). Payroll run month: a `payroll-run` naming `wageMonth` and no `payDate` runs in that month, dated its last day.
- HQ-T10-1: **Ham ruling 2026-12-10**. A receipt with goods lines for goods already delivered is a cash sale: revenue at the receipt date (S-14, input `delivered: true`). Money received in advance uses the deposit document (ADR-0012 decision 1, SP0 §5.11), not a receipt.
- HQ-T10-2: **open**. Whether a bonus is SSO wage (พ.ร.บ.ประกันสังคม ม.5). No asserted fixture value depends on it: every employee paid a bonus (E-001, E-005) earns at or above the SSO wage ceiling; the shown SSO wage and the per-run SSO split of S-25 / S-25b are held under it. Moved to the accountant questions as ข้อ 84.
- HQ-T10-3 (superseded by §11 (SSO deduction): the SSO contribution is also deducted): **Ham ruling 2026-12-10**. S-25 / S-25b get a full-year employee, E-005. Fixture PIT uses only the personal allowance 60,000 and the expense deduction 50% capped at 100,000; the fixtures do not wait for item 54, which stays open for the v1 allowance scope (including the SSO contribution deduction). Orchestrator design: S-25 / S-25b run in January 2026 so both employees are full-year by the annual estimate (12 periods, no year-to-date, no year-end adjustment); S-22 follows the same allowance rule, which lifts its item 54 holds.
- HQ-T10-4: **Ham ruling 2026-12-10**. Every CIT scenario states the SME flag; tax and the ภ.ง.ด.51 surcharge are computed at that status's rates. Refines D-14-1 A (2026-12-08 round 2, "½ × actual annual tax"): the shortfall is the tax at the status's rates on half the actual net profit less the ภ.ง.ด.51 tax paid, the same base as the ภ.ง.ด.51 payment. S-31b: 180,000 − 105,000 = 75,000; surcharge 15,000 (was 97,500 / 19,500). Orchestrator: S-19, S-19b and S-34 take `sme: true`, as S-31 / S-31b (same company `vat`).

## 11. 2026-12-10, second batch

Ham, 2026-12-10 04:41Z (recorded by the coordinator, verbatim):

- "Q1 หักเงินสมทบประกันสังคมเป็นค่าลดหย่อนด้วย ตาม ม.47(1)(ฌ)"
- "Q2 R-10 Ham ruling: ต้องจด VAT ภายใน 30 วันนับจากวันที่ยอดเกินเกณฑ์ (ม.85/1(1)) ระบบเก็บวันที่ถึงเกณฑ์ กำหนดจด และเตือนล่วงหน้า (S-10-3) เริ่มคิด VAT และออกใบกำกับภาษีตั้งแต่วันที่ในใบ ภ.พ.20 (ม.85 วรรคสี่) กรณีจดช้าที่อาจถูกประเมินย้อนหลังใส่ held รอหลักฐานข้อ 40"
- "Q3 R-18 รับ D-18-1 A, D-18-2 A, D-18-3 B, D-18-4 A เป็นค่าชั่วคราว ต้องยืนยันกับแม่แบบจริงก่อนทำฟีเจอร์ส่งออก / ปิด SP-R ให้ครบ 20 ข้อ"

- Q1 — **Ham ruling 2026-12-10**. The SSO contribution is also a PIT allowance (ม.47(1)(ฌ)). Supersedes §10 HQ-T10-3 "two allowances only" for the SSO deduction. Item 54 stays carried for the rest of the v1 allowance scope.
- Q2 — **Ham ruling 2026-12-10** (R-10, D-10-1 / S-10-3). Differs from Rec B: VAT and tax invoices start from the date on the ภ.พ.20 (ม.85 วรรคสี่), NOT from the date sales crossed the threshold. The system stores the crossing date, the registration deadline (30 days) and warns ahead. A late registration that may be assessed back is held under item 40 (evidence pending).
- Q3 — **Ham ruling (interim) 2026-12-10** (R-18). D-18-1 A, D-18-2 A, D-18-3 B, D-18-4 A, as interim values; confirm against the real templates and an upload test before the export feature is built.

## 12. 2026-12-10, third batch

Ham, 2026-12-10 05:34Z (recorded by the coordinator, verbatim):

- "เงินสมทบประมาณการทั้งปีใช้ยอดเดือนปัจจุบันคงที่ (6,300)"
- "แก้ SP0 อีก 4 จุด (G3, แถว WT ใน §3.1, §7.11, payment_date ใน §6.3) ให้ตรงกับ ADR บน docs/sp-r"

- First quote — **Ham ruling 2026-12-10**. The PIT annual estimate holds the current month's SSO contribution constant over the projection; a known later rate change does not enter the projection. This closes the S-22 gap.
- Second quote — **Ham ruling 2026-12-10**. SP0 lines G3 (§6.5), the §3.1 WT row, §7.11 "Issues | PV / PR → WT" and §6.3 `payment_date` are edited to match ADR-0010, ADR-0012 and ADR-0009.

## 13. 2026-12-11 (P1 spec decisions)

Ham, 2026-12-11 05:57Z (recorded by the coordinator, verbatim):

- "ตอบ 9 ข้อตามที่แนะนำ: 1 merge เองได้เป็นกติกาถาวร เมื่อ CI ผ่านครบ + reviewer APPROVE + ไม่ใช่ spec ที่รอผมอนุมัติ / 2 D4 ก / 3 D-L1 ก / 4 D-L2 ก เฉพาะรายการที่ระบบลงเอง / 5 Q-R1 ก / 6 Q-R2 ก และให้เลือก "ไม่จด VAT" ได้ในคลิกเดียว / 7 basic auth ปิดไว้ / 8 แก้ SP0 4 จุดผ่าน minion / 9 /oauth ไปตัดสินตอน SP4.10"

| # | Question | Option | Meaning |
|---|---|---|---|
| 2 | D4 (SP4.1) | ก | Company creation through the API moves into P1; every signed-in user may create a company and becomes its admin. |
| 3 | D-L1 (SP4.1) | ก | The system posts the three CIT entries (ภ.ง.ด.51 payment, year-end tax, ภ.ง.ด.50 payment) from the SP4.8 page; a user cannot post them with a JV; the year cannot close until the year-end tax is recorded. |
| 4 | D-L2 (SP4.1) | ก | A system entry dated into a closed month posts while the year is open and is marked as posted back into the closed month. |
| 5 | Q-R1 (SP4.2) | ก | The existing IV (ใบแจ้งหนี้) is also open to VAT-registered companies for service billing; no new document type (ADR-0011). |
| 6 | Q-R2 (SP4.2) | ก | A counterparty whose VAT status is unknown cannot get a tax invoice or input VAT until its record is set to registered or not registered. |

- Item 4 (D-L2 ก) qualifier — **Ham ruling 2026-12-11**. It applies ONLY to entries the system posts itself: the ภ.พ.30 VAT closing entry and the CIT year entry. Nothing a user posts (JV, documents, bank lines) may enter a closed month.
- Item 6 (Q-R2 ก) qualifier — **Ham ruling 2026-12-11**. A counterparty whose VAT status is "unknown" blocks tax invoices and input VAT, and the block offers a one-click "not VAT registered" (ไม่จด VAT) choice.
- Non-tax rulings — **Ham ruling 2026-12-11**:
  - Item 1: the coordinator may merge a PR on its own, as a standing rule, when all CI checks pass, the reviewer says APPROVE, and the spec is not one awaiting Ham's approval.
  - Item 7: web basic auth on staging is ON, set by Ham on purpose. Corrected by Ham 2026-12-11 14:55 Bangkok: "basic auth ผมเปิดเอง ตั้งใจ ให้แก้บันทึกข้อ 7 เป็นเปิดไว้". His "ปิดไว้" in the answer above meant locked (closed to the public), not switched off.
  - Item 9: `/oauth` routing is decided at SP4.10.
- Addendum — **Ham ruling 2026-12-11 14:50 Bangkok**, two rulings in one message (verbatim): "อนุมัติ spec PR #40 (D9) merge ได้เมื่อ CI ผ่านครบ / ยอดยกมาใต้ D-10 คงไว้ตามที่เสนอ". (1) D9: Ham re-approves the SP4.1 and SP4.2 specs (PR #40), to merge when CI passes. (2) The opening balance's `AtDate` stays under the D-10 exemption, as proposed.
- Item 8: SP0 is edited at 4 places (§5.8, §11.4 item 2, §5.2 item 5, §5.9) to match ADR-0006, ADR-0007 and ADR-0008, through a minion; §3.1 IV row follows ADR-0011 (Q-R1 ก).

## 14. 2026-12-17 (company creator's ledger rights)

Ham, 2026-12-17 09:11 Bangkok, on a decision card (the server's copy, verbatim): Chose "ก สร้าง role เจ้าของเอง" on the
decision card asking "ให้คนที่สร้างบริษัทได้สิทธิ์บัญชี (ledger) ด้วยวิธีไหน". Beside it, the card said: "admin คงเดิม
เจ้าของสร้าง role ทุกสิทธิ์จากหน้าตั้งค่าแล้วย้ายตัวเองไป ไม่แก้ contract มีขั้นตอนใน runbook แล้วค่อยทําให้อัตโนมัติตอน onboarding".

- **Ham ruling 2026-12-17 (ก).** Route 36 keeps making the creator `admin` (no ledger right); admin ≠ accountant is kept;
  no change to the role model, the permission catalog or the frozen contracts. The creator gets ledger rights by making
  a custom `เจ้าของ` role holding every right on the roles screen and moving onto it (`deploy/README.md` §6). The SP4.1
  L7 e2e follows the same path through the API.
- Follow-up for SP4.11: before the pilot company goes live, the onboarding wizard creates this role for the creator and
  assigns it automatically (recorded in `docs/specs/SP4.1-ledger.md`, L8 "Creator's rights").
