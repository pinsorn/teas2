# Accountant research 2026-12 — verified test vectors

Prepared 2026-12-08 from the SP-R handoff brief §7 (Sana's review of the accountant-question research). Every expected
value below was recomputed arithmetically on 2026-12-08 (results in the "Check" line of each vector); no vector was added
beyond the brief's list. Primary research file: `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (FR). The per-item
mapping is in [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md); open points for Ham are in
[HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).

**Scenario ids.** `S-NN` here is a golden **scenario** of the SP-R plan Task 7
(`docs/plans/2026-10-14-sp-r-tax-research.md`), not a "settled by source" line `S-NN-n` of `DECISIONS.md`. The scenario
catalogue `fixtures/golden/scenarios.json` now exists (SP-R Task 7, 2026-12-09); each vector names its scenario id there.
No TEAS 1 capture exists yet (Tasks 8–9 not run).

**Status** uses the crosswalk values. A vector whose item is `pending evidence` or `conflicts with a Ham ruling` must
not be frozen into a golden fixture until that point closes. Statuses updated for Ham's rulings of 2026-12-08, rounds 1 to 3.
Dated note 2026-12-08 round 3 (recorded 2026-12-09): V-14 was added after Ham's item 75 ruling, so "no vector was added beyond the brief's list" above is true of V-01 to V-13 only; its Check line was recomputed the same way.

## Summary

| Vector | Item | Subject | Status | Scenario |
|---|---|---|---|---|
| V-01 | 65 | Donation cap, one group (2/102) | Ham ruling (2026-12-08 round 2); mock differs | S-19 |
| V-02 | 65 | Donation cap, both groups (2/104) | Ham ruling (2026-12-08 round 2); mock differs | S-19b |
| V-03 | 47 | ภ.พ.36 base when the payer bears 15% WHT in full | Ham ruling (2026-12-08: in full only for foreign payments); mock differs | S-11 → S-20 |
| V-04 | 55 | SSO contribution rounding per insured person | Ham ruling (2026-12-08); mock differs | engine unit vectors; S-21; feeds S-15 (a fraction in a 31-day month or February) |
| V-05 | 58 | SSO wage floor 1,650 | settled — mock differs (2026-12-09) | S-21 (full month); S-21b (part month) |
| V-06 | 56 | SSO wage-base ceiling by year | Ham ruling (2026-12-08 round 2, D-13-4 B); mock differs | S-15 |
| V-07 | 56 | 9-province SSO relief | Ham ruling (2026-12-08 round 2, D-13-4 B); mock differs | S-22 |
| V-08 | 75 | Tax depreciation, full year in a 366-day year | Ham ruling (2026-12-08 round 3); mock differs | S-23 |
| V-09 | 75 | Tax depreciation, December purchase (31 days) | Ham ruling (2026-12-08 round 3); mock differs | S-23 |
| V-10 | 75 | Tax depreciation, short period (90 days) | Ham ruling (2026-12-08 round 3); mock differs | S-23 |
| V-11 | 60 | Late wage across a month end | Ham ruling (2026-12-09 10:56; mock differs) | S-24 |
| V-12 | 60 | On-time wage due in the next month | Ham ruling (2026-12-09 10:56; same answer either way) | S-24b |
| V-13 | 45 | Filing deadline table (base / online) | settled — mock differs; 1ก online 2570 pending (53) | S-17 |
| V-14 | 75 | Tax depreciation, partial period across 29 ก.พ. | Ham ruling (2026-12-08 round 3); mock differs | S-23 |

## V-01 — Donation cap, one group (item 65)

- **Inputs:** net profit for the year after eligible tax losses, before the donation deduction = 600,000.00; qualifying
  public-charity donations (one group, ม.65 ตรี (3)(ข)) = 50,000.00.
- **Expected:** deductible 11,764.71 (= 600,000 × 2/102); add back 38,235.29.
- **Rule:** deduct eligible tax losses first, then apply ป.52/2537 ข้อ 1–3 (the 2% cap is on net profit *after* the
  donation, hence 2/102). The questionnaire's option of 12,000 uses the wrong formula.
- **Check:** 600,000 × 2 / 102 = 11,764.7058… → 11,764.71; 50,000.00 − 11,764.71 = 38,235.29.
- **Sources:** [ม.65 ตรี (3)(ข)](https://www.rd.go.th/5939.html) · [ป.52/2537 ข้อ 1–3](https://www.rd.go.th/3595.html) ·
  [ตัวอย่างแนบท้าย หน้า 2](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/attechfile_p52.pdf#page=2) ·
  [คำชี้แจง ภ.ง.ด.50 ข้อย่อย 15–20](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf#page=7) (FR §1 ข้อ 65; CR ข้อ 65).
- **Mock today:** `frontend/src/mocks/engine/filings/cit.ts` — `donationExcess = spent − 2% × l16`.
- **Scenario:** **S-19** "CIT year with qualifying donations, one group".

## V-02 — Donation cap, both groups (item 65)

- **Inputs:** same base 600,000.00; both donation groups reach the cap.
- **Expected:** 11,538.46 per group (= 600,000 × 2/104).
- **Rule:** ป.52/2537 (FR §1 ข้อ 65: "หากทั้งสองกลุ่มจ่ายถึงเกณฑ์ ใช้ 2/104 ของฐานเดิมต่อกลุ่ม").
- **Check:** 600,000 × 2 / 104 = 11,538.4615… → 11,538.46.
- **Sources:** as V-01.
- **Mock today / scenario:** as V-01; **S-19b**.

## V-03 — ภ.พ.36 base when the payer bears 15% WHT in full (item 47)

- **Inputs:** net 100,000.00 paid to a foreign service provider; ม.70 WHT 15% borne by the payer **in full**
  (ออกให้ตลอดไป: G = N / (1 − r)).
- **Expected:** gross = ภ.พ.36 base 117,647.06; WHT 17,647.06; VAT 7% = 8,235.29.
- **Rule:** the ภ.พ.36 base is the full consideration before WHT plus the income tax the payer bears
  (ป.104/2544 ข้อ 4; DECISIONS S-07-3, S-19-3).
- **Check:** 100,000 / 0.85 = 117,647.0588… → 117,647.06; × 15% = 17,647.06; 117,647.06 − 17,647.06 = 100,000.00;
  117,647.06 × 7% = 8,235.2942 → 8,235.29.
- **Caveat (HB §3):** the vector assumes the payer bears the tax in full. Ham ruled on 2026-12-08 that a foreign payment
  (ภ.ง.ด.54 / ภ.พ.36) is "in full" only (D-19-2 Rec B), and that for domestic WHT the mode is chosen per contract with no
  default (D-06-1) — see [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md) §2. The income-type classification of the payment
  itself is item 52 (per contract, pending).
- **Fact check 2026-12-09 (FC):** §1 ข้อ 50 confirms 117,647.06 (100,000 ÷ 0.85), WHT 17,647.06, ภ.พ.36 base 117,647.06 ([ป.104/2544 ข้อ 4](https://www.rd.go.th/3549.html)); the 115,000 figure adds the absorbed tax only once and is not the base for this case.
- **Sources:** [ป.104/2544](https://www.rd.go.th/3549.html) (DECISIONS D-07-1; RC ผ.51–52 ยืนยัน).
- **Mock today:** `frontend/src/mocks/engine/filings/pp36.ts` — base = line net.
- **Scenario:** **S-11** is the same transaction with mode `deduct` (the payee bears the tax) →
  **S-20** "S-11 with the payer bearing 15% in full".

## V-04 — SSO contribution rounding (item 55)

- **Inputs → expected (per insured person, after computing the contribution):** 82.50 → 83; 500.525 → 501; 500.49 → 500.
- **Rule:** พ.ร.บ.ประกันสังคม ม.46 **วรรคห้า**: a fraction of 50 satang or more counts as one baht, less is dropped,
  per insured person. (The questionnaire cites วรรคสาม; the rule is in วรรคห้า — HB §3.)
- **Check:** half-up to whole baht: 82.50 → 83, 500.525 → 501, 500.49 → 500.
- **Sources:** [พ.ร.บ.ประกันสังคม ม.46](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14) (FR §1 ข้อ 55).
- **Mock today:** `frontend/src/mocks/engine/payroll.ts` (`ssoOf`) — 5% in satang, no baht rounding.
- **Scenario:** engine-level unit vectors; also changes the SSO lines of **S-15**. Whether the SSO portal accepts
  the exported file is a separate open point (items 80–82). Dated note 2026-12-09: S-15 now hires E-002 on day 2 at a
  salary of 15,000, so the part-month wage stays below the 17,500 ceiling. With calendar-day proration a December run
  gives 30/31 × 15,000 = 14,516.13 → SSO 725.8065 → 726 (725.81 to the satang); February also leaves a fraction, a
  30-day month does not (29/30 × 15,000 = 14,500.00 → 725). S-21 (82.50 → 83) also exercises this rounding.

## V-05 — SSO wage floor (item 58)

- **Inputs:** wage for the month below 1,650.00.
- **Expected:** base 1,650 × 5% = 82.50 → 83.
- **Rule:** SSA ม.46 + the wage-base floor of 1,650 (กฎกระทรวง พ.ศ. 2568 ข้อ 3–5).
- **Check:** 1,650 × 0.05 = 82.50 → 83 (V-04 rounding).
- **Status:** `settled — mock differs` (2026-12-09, crosswalk row 58: กฎกระทรวง พ.ศ. 2568 ข้อ 3 and สปส.1-10 ฉบับ 2
  คำชี้แจง ข้อ 1, 4, 6): anyone paid below 1,650 is computed on 1,650, with no part-month exception, per month per insured
  person. The part-month case may now be frozen.
- **Sources:** [กฎกระทรวง พ.ศ. 2568 ข้อ 3–5](https://ratchakitcha.soc.go.th/documents/98728.pdf) ·
  [พ.ร.บ.ประกันสังคม ม.46](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14).
- **Mock today:** `payroll.ts` + `mocks/fixtures/payroll-tables.ts` — floor per slip, monthly cap 875 (interim, Ham
  2026-10-18 "kept for now as [SP-R]").
- **Scenario:** S-15's mid-month hire earns about 15,000 (about 14,500 since 2026-12-09: salary 15,000, hired on day 2), above the floor → **S-21** "Full-month wage below the SSO
  floor"; **S-21b** "Part-month joiner below the SSO floor".

## V-06 — SSO wage-base ceiling by year (item 56)

- **Inputs → expected:** wage-base ceiling 17,500 (years 2569–2571), 20,000 (2572–2574), 23,000 (2575 onward);
  floor 1,650. At the 5% rate in force for 2569 the maximum monthly contribution per side is 875.
- **Rule:** กฎกระทรวง พ.ศ. 2568 ข้อ 3–5 (ราชกิจจาฯ เล่ม 142 ตอนที่ 81 ก). Keep the wage base and the contribution rate
  as separate dated values (FR §2).
- **Check:** 17,500 × 0.05 = 875.
- **Sources:** [กฎกระทรวง พ.ศ. 2568 ข้อ 3–5](https://ratchakitcha.soc.go.th/documents/98728.pdf).
- **Mock today:** `mocks/fixtures/payroll-tables.ts` — a single 5% rate, no dated table.
- **Scenario:** **S-15** (E-001, salary 45,000 → base capped at 17,500 → 875 in 2569).

## V-07 — 9-province SSO relief (item 56 / ผ.60)

- **Inputs:** employer and insured persons registered in ตรัง, นครศรีธรรมราช, นราธิวาส, ปัตตานี, พัทลุง, ยะลา, สงขลา,
  สตูล or สุราษฎร์ธานี; wage months ธ.ค. 2568 – พ.ค. 2569.
- **Expected:** ม.33 contribution 3% each side (instead of 5%); ม.39 283 baht a month.
- **Rule:** ประกาศกระทรวงแรงงาน ข้อ 1–3 (ข้อ 3 allows a refund of any excess paid). The test is registration in the
  area, by period and insured-person type.
- **Sources:** [ประกาศกระทรวงแรงงาน ราชกิจจาฯ เล่ม 143 ตอนพิเศษ 6 ง หน้า 7 ข้อ 1–3](https://ratchakitcha.soc.go.th/documents/100888.pdf) (FR §1 ข้อ 56).
- **Mock today:** `payroll-tables.ts` — no area or dated rate. Automatic vs manual application was D-13-4, open when this vector was written; ruled 2026-12-08 round 2: B, a dated reduced-rate period per employer.
- **Scenario:** **S-22** "Payroll month for an employer in an SSO relief province".

## V-08 / V-09 / V-10 — Tax depreciation day count (item 75)

| Vector | Inputs | Expected | Check |
|---|---|---|---|
| V-08 | cost 500,000.00, straight line 20%, held the full year, a 366-day accounting year | 100,000.00 | 500,000 × 0.20 |
| V-09 | the same asset bought in December (31 days held) | 8,493.15 | 100,000 × 31 / 365 = 8,493.150… |
| V-10 | a short accounting period of 90 days | 24,657.53 | 100,000 × 90 / 365 = 24,657.534… |

- **Rule:** days / 365, capped at the full-year amount. Both RD examples fall in 366-day years (2527, 2539) and still
  divide by 365 (HB §3).
- **Status:** these three cases are settled by the official examples; item 75 stays `pending evidence` only for a
  **partial holding period that spans 29 ก.พ.** — no vector is given for it. Dated note 2026-12-08 round 3: item 75 is now a Ham ruling (÷ 365, also across 29 ก.พ.); the spanning case is V-14, below.
- **Sources:** [ป.3/2527 ข้อ 3–4](https://www.rd.go.th/3618.html) ·
  [ตัวอย่างกรมสรรพากร ม.65 ทวิ (2) ข้อ 3](https://www.rd.go.th/828.html) · [พ.ร.ฎ. 145 ม.3–4](https://www.rd.go.th/2369.html)
  (FR §1 ข้อ 75; CR ข้อ 75).
- **Mock today:** `frontend/src/mocks/engine/assets.ts` — book depreciation monthly (days / days-in-month). Not urgent.
- **Scenario:** **S-16** is book depreciation over two months → **S-23** "Tax depreciation day count (ภ.ง.ด.50)".

## V-11 / V-12 — Wage paid across a month end (item 60)

| Vector | Wage due / actually paid | ภ.ง.ด.1 period | SSO base due date |
|---|---|---|---|
| V-11 | due 30 ก.ย., paid late on 3 ต.ค. | ต.ค. (month of the actual transfer) | 15 ต.ค. (deemed paid on the due date) |
| V-12 | due 5 ต.ค., paid on time | ต.ค. | 15 พ.ย. |

- **Rule:** ภ.ง.ด.1 uses the month of the actual transfer (ม.50(1), 52); SSO uses the month the wage fell due —
  late pay is deemed paid on the due date (SSA ม.47 วรรคสาม; on-time pay ม.47 วรรคหนึ่ง–สอง). Store work month, wage
  due date and actual pay date as three fields.
- **Status:** `pending evidence` — Ham ruled on 2026-12-08 (superseding 2026-10-18 "work period = pay-date month"): the
  rule above, with the three fields (ADR-0009). The mock uses the scheduled pay date for both forms: V-12 already comes out
  the same; V-11 puts ภ.ง.ด.1 in ก.ย. today. The month field of the สปส.1-10 file stays `pending evidence`, so the vector is not
  frozen yet.

- Dated note 2026-12-09 (10:56): **Ham ruling 2026-12-09** — supersedes the "month field stays `pending evidence`, vector not frozen" wording above: the สปส.1-10 month field is the month the wage fell due (ม.47 วรรคสาม), editable by the user. V-11 (due 30 ก.ย., paid late 3 ต.ค.): field ก.ย.; ภ.ง.ด.1 ต.ค.; SSO due 15 ต.ค. V-12 (due 5 ต.ค., paid on time): field ต.ค.; ภ.ง.ด.1 ต.ค.; SSO due 15 พ.ย. Status `Ham ruling`; the mock still differs (one pay-date month).
- **Not in the base date:** the SSO e-Payment extension of 7 working days (wage months ม.ค. 2568 – ธ.ค. 2572) is a
  separate parameter, and holidays shift the date.
- **Sources:** [ม.50(1) และ 52](https://www.rd.go.th/5937.html) · [ประกาศ 24 ก.ค. 2544 ข้อ 2](https://www.rd.go.th/2625.html) ·
  [พ.ร.บ.ประกันสังคม ม.47](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14) ·
  [ประกาศ e-Payment ข้อ 2](https://ratchakitcha.soc.go.th/documents/54509.pdf) (FR §2 ข้อ 60).
- **Mock today:** `frontend/src/mocks/engine/filings/pnd1.ts` (`runsOf`) — run month = its pay date
  (`header.documentDate`), paid or not.
- **Scenario:** S-15 is one on-time month → **S-24** "Wage paid late across a month end"
  (V-11); **S-24b** (V-12, its control variant).

## V-13 — Filing deadline table (item 45 / ผ.23)

Base deadline before the holiday shift, and the online deadline when the filing and payment qualify and the period's
legal due date falls inside the window the online notice covers (FR §2):

| Form or case | Base | Online, when entitled |
|---|---|---|
| ภ.ง.ด.1, 2, 3 and 53 | 7th of the month after the payment month | 15th of the next month |
| ภ.ง.ด.54, ม.70 | 7 days from the end of the payment month (ม.70 ว.1) | 15 days from the same month-end |
| ภ.ง.ด.54, ม.70 ทวิ | 7 days from the end of the month the profit is remitted (ประกาศ 24 ก.ค. 2544 ข้อ 3) | 15 days from the same month-end |
| ภ.พ.30 | 15th of the next month | 23rd of the next month |
| ภ.พ.36 (payer under ม.83/6) | 7 days from the end of the payment month | 15 days from the same month-end |
| ภ.ง.ด.50 | 150 days from the end of the accounting period | 158 days from the same date |
| ภ.ง.ด.51 | 2 months from the last day of the first six months | 2 months 8 days from the same date |
| ภ.ง.ด.1ก / 1ก พิเศษ | within February of the next year | 8 March of the next year |
| ภ.ง.ด.2ก / 3ก | within January of the next year | 8 February of the next year |

- **Caveats:** base, online and holiday are three separate parameters. The consolidated online notice covers legal due
  dates up to 31 ม.ค. 2570, so **8 มี.ค. 2570 for the ภ.ง.ด.1ก of tax year 2569 is not confirmed** (item 53,
  `pending evidence`) — keep it as a pending dated value.
- **Fact check 2026-12-09 (FC):** do not use 8 มี.ค. 2570 for the ภ.ง.ด.1ก of tax year 2569: notice no. 9's 8 มี.ค. extension covers only due dates 1 ก.พ. 2567 – 31 ม.ค. 2570; the FC reference date is 1 มี.ค. 2570 (28 ก.พ. 2570 is a Sunday, next working day, ป.117/2545). The table row above ("8 March of the next year") is the general online column; for the 2569 return use 1 มี.ค. 2570 as FC reference (item 53 stays pending evidence).
- **Sources:** [ม.58](https://www.rd.go.th/5937.html) · [ประกาศ 2 พ.ย. 2526 ข้อ 1](https://www.rd.go.th/2619.html) ·
  [ม.70 และ 70 ทวิ](https://www.rd.go.th/5939.html) · [ประกาศ 24 ก.ค. 2544 ข้อ 2–3](https://www.rd.go.th/2625.html) ·
  [ประกาศออนไลน์ฉบับรวม](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf) ·
  [กรมสรรพากรเรื่องวันสุดท้ายตรงวันหยุด](https://www.rd.go.th/39808.html) (FR §1 ข้อ 45 / ผ.23 and §2).
- **Mock today:** `filings/pp30.ts`, `filings/pnd-wht.ts`, `filings/pnd1a.ts` — paper dates only (15th, 7th, end of Feb).
- **Scenario:** **S-17** (month returns) — the due-date column of each return; plus a unit table per form.

## V-14 — Tax depreciation, partial period across 29 ก.พ. (item 75)

- **Inputs:** cost 500,000.00; straight line 20% (annual 100,000.00); bought 15 ก.พ. 2571 (2028-02-15); accounting year
  1 ม.ค. – 31 ธ.ค. 2571 (2028-01-01 to 2028-12-31), a 366-day year.
- **Expected:** 87,945.21.
- **Rule:** days held ÷ 365 × the annual amount, capped at the annual amount; the purchase day counts. Ham ruling
  2026-12-08 round 3 (Sana's recommendation, research-backed): the same ÷ 365 applies to a period that spans 29 ก.พ.
- **Check:** days held = 15 (15 to 29 ก.พ. 2028 inclusive; 2028 is a leap year) + 306 (31 + 30 + 31 + 30 + 31 + 31 + 30 +
  31 + 30 + 31, March to December) = 321; 100,000 × 321 / 365 = 87,945.205… → 87,945.21. ÷ 366 would give 87,704.92, so the
  divisor is distinguishable; the full-year cap of 100,000 is not reached.
- **Sources:** as V-08 to V-10 (ป.3/2527 ข้อ 3–4, https://www.rd.go.th/3618.html; https://www.rd.go.th/828.html); no source states the
  29 ก.พ. case, so the ruling extends the same divisor (DECISIONS D-16-3).
- **Mock today:** `frontend/src/mocks/engine/assets.ts:33-50` — book depreciation monthly (days / days-in-month); not changed.
- **Scenario:** **S-23**, fourth step (`"case": "V-14"`).

- **Fact check 2026-12-09 (FC):** §1 ข้อ 75 confirms ÷ 365 (ป.3/2527 ข้อ 3–4): 15 ก.พ. – 31 ธ.ค. 2571 = 321 days, 100,000 × 321 / 365 = 87,945.21, matching this vector ([ป.3/2527](https://www.rd.go.th/3618.html)).