# Accountant research 2026-12 — verified test vectors

Prepared 2026-12-08 from the SP-R handoff brief §7 (Sana's review of the accountant-question research). Every expected
value below was recomputed arithmetically on 2026-12-08 (results in the "Check" line of each vector); no vector was added
beyond the brief's list. Primary research file: `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (FR). The per-item
mapping is in [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md); open points for Ham are in
[HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).

**Scenario ids.** `S-NN` here is a golden **scenario** of the SP-R plan Task 7
(`docs/plans/2026-10-14-sp-r-tax-research.md`), not a "settled by source" line `S-NN-n` of `DECISIONS.md`. The scenario
catalogue `fixtures/golden/scenarios.json` does not exist yet (Task 7 has not run), so each vector maps to a **planned**
scenario S-01…S-18 from the plan text, or to a **proposed** new one (S-19…S-24) to add when Task 7 runs. No file under
`fixtures/golden/` was created: no TEAS 1 capture exists (Tasks 8–9 not run).

**Status** uses the crosswalk values. A vector whose item is `pending evidence` or `conflicts with a Ham ruling` must
not be frozen into a golden fixture until that point closes. Statuses updated for Ham's rulings of 2026-12-08, rounds 1 and 2.

## Summary

| Vector | Item | Subject | Status | Scenario |
|---|---|---|---|---|
| V-01 | 65 | Donation cap, one group (2/102) | Ham ruling (2026-12-08 round 2); mock differs | proposed S-19 |
| V-02 | 65 | Donation cap, both groups (2/104) | Ham ruling (2026-12-08 round 2); mock differs | proposed S-19 (variant) |
| V-03 | 47 | ภ.พ.36 base when the payer bears 15% WHT in full | Ham ruling (2026-12-08: in full only for foreign payments); mock differs | planned S-11 → proposed S-20 |
| V-04 | 55 | SSO contribution rounding per insured person | Ham ruling (2026-12-08); mock differs | engine unit vectors; feeds planned S-15 |
| V-05 | 58 | SSO wage floor 1,650 | pending evidence (mid-month joiner) | proposed S-21 |
| V-06 | 56 | SSO wage-base ceiling by year | Ham ruling (2026-12-08 round 2, D-13-4 B); mock differs | planned S-15 |
| V-07 | 56 | 9-province SSO relief | Ham ruling (2026-12-08 round 2, D-13-4 B); mock differs | proposed S-22 |
| V-08 | 75 | Tax depreciation, full year in a 366-day year | settled core of a pending item | proposed S-23 |
| V-09 | 75 | Tax depreciation, December purchase (31 days) | settled core of a pending item | proposed S-23 |
| V-10 | 75 | Tax depreciation, short period (90 days) | settled core of a pending item | proposed S-23 |
| V-11 | 60 | Late wage across a month end | pending evidence (months ruled 2026-12-08; สปส.1-10 month field open) | proposed S-24 |
| V-12 | 60 | On-time wage due in the next month | pending evidence (months ruled 2026-12-08; same answer either way) | proposed S-24 (variant) |
| V-13 | 45 | Filing deadline table (base / online) | settled — mock differs; 1ก online 2570 pending (53) | planned S-17 |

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
- **Scenario:** none of S-01…S-18 covers a CIT year → **proposed S-19** "CIT year with qualifying donations".

## V-02 — Donation cap, both groups (item 65)

- **Inputs:** same base 600,000.00; both donation groups reach the cap.
- **Expected:** 11,538.46 per group (= 600,000 × 2/104).
- **Rule:** ป.52/2537 (FR §1 ข้อ 65: "หากทั้งสองกลุ่มจ่ายถึงเกณฑ์ ใช้ 2/104 ของฐานเดิมต่อกลุ่ม").
- **Check:** 600,000 × 2 / 104 = 11,538.4615… → 11,538.46.
- **Sources:** as V-01.
- **Mock today / scenario:** as V-01; proposed S-19, variant b.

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
- **Sources:** [ป.104/2544](https://www.rd.go.th/3549.html) (DECISIONS D-07-1; RC ผ.51–52 ยืนยัน).
- **Mock today:** `frontend/src/mocks/engine/filings/pp36.ts` — base = line net.
- **Scenario:** **planned S-11** is the same transaction with mode `deduct` (the payee bears the tax) →
  **proposed S-20** "S-11 with the payer bearing 15% in full".

## V-04 — SSO contribution rounding (item 55)

- **Inputs → expected (per insured person, after computing the contribution):** 82.50 → 83; 500.525 → 501; 500.49 → 500.
- **Rule:** พ.ร.บ.ประกันสังคม ม.46 **วรรคห้า**: a fraction of 50 satang or more counts as one baht, less is dropped,
  per insured person. (The questionnaire cites วรรคสาม; the rule is in วรรคห้า — HB §3.)
- **Check:** half-up to whole baht: 82.50 → 83, 500.525 → 501, 500.49 → 500.
- **Sources:** [พ.ร.บ.ประกันสังคม ม.46](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14) (FR §1 ข้อ 55).
- **Mock today:** `frontend/src/mocks/engine/payroll.ts` (`ssoOf`) — 5% in satang, no baht rounding.
- **Scenario:** engine-level unit vectors; also changes the SSO lines of **planned S-15**. Whether the SSO portal accepts
  the exported file is a separate open point (items 80–82).

## V-05 — SSO wage floor (item 58)

- **Inputs:** wage for the month below 1,650.00.
- **Expected:** base 1,650 × 5% = 82.50 → 83.
- **Rule:** SSA ม.46 + the wage-base floor of 1,650 (กฎกระทรวง พ.ศ. 2568 ข้อ 3–5).
- **Check:** 1,650 × 0.05 = 82.50 → 83 (V-04 rounding).
- **Status:** `pending evidence` — the floor for a **mid-month joiner** (a part-month wage below 1,650) is not settled.
  Do not freeze this vector for a part-month case.
- **Sources:** [กฎกระทรวง พ.ศ. 2568 ข้อ 3–5](https://ratchakitcha.soc.go.th/documents/98728.pdf) ·
  [พ.ร.บ.ประกันสังคม ม.46](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14).
- **Mock today:** `payroll.ts` + `mocks/fixtures/payroll-tables.ts` — floor per slip, monthly cap 875 (interim, Ham
  2026-10-18 "kept for now as [SP-R]").
- **Scenario:** planned S-15's mid-month hire earns about 15,000, above the floor → **proposed S-21** "low-wage /
  part-month employee below 1,650" (add only after the point closes).

## V-06 — SSO wage-base ceiling by year (item 56)

- **Inputs → expected:** wage-base ceiling 17,500 (years 2569–2571), 20,000 (2572–2574), 23,000 (2575 onward);
  floor 1,650. At the 5% rate in force for 2569 the maximum monthly contribution per side is 875.
- **Rule:** กฎกระทรวง พ.ศ. 2568 ข้อ 3–5 (ราชกิจจาฯ เล่ม 142 ตอนที่ 81 ก). Keep the wage base and the contribution rate
  as separate dated values (FR §2).
- **Check:** 17,500 × 0.05 = 875.
- **Sources:** [กฎกระทรวง พ.ศ. 2568 ข้อ 3–5](https://ratchakitcha.soc.go.th/documents/98728.pdf).
- **Mock today:** `mocks/fixtures/payroll-tables.ts` — a single 5% rate, no dated table.
- **Scenario:** **planned S-15** (E-001, salary 45,000 → base capped at 17,500 → 875 in 2569).

## V-07 — 9-province SSO relief (item 56 / ผ.60)

- **Inputs:** employer and insured persons registered in ตรัง, นครศรีธรรมราช, นราธิวาส, ปัตตานี, พัทลุง, ยะลา, สงขลา,
  สตูล or สุราษฎร์ธานี; wage months ธ.ค. 2568 – พ.ค. 2569.
- **Expected:** ม.33 contribution 3% each side (instead of 5%); ม.39 283 baht a month.
- **Rule:** ประกาศกระทรวงแรงงาน ข้อ 1–3 (ข้อ 3 allows a refund of any excess paid). The test is registration in the
  area, by period and insured-person type.
- **Sources:** [ประกาศกระทรวงแรงงาน ราชกิจจาฯ เล่ม 143 ตอนพิเศษ 6 ง หน้า 7 ข้อ 1–3](https://ratchakitcha.soc.go.th/documents/100888.pdf) (FR §1 ข้อ 56).
- **Mock today:** `payroll-tables.ts` — no area or dated rate. Automatic vs manual application was D-13-4, open when this vector was written; ruled 2026-12-08 round 2: B, a dated reduced-rate period per employer.
- **Scenario:** **proposed S-22** "payroll month for a company registered in a relief province".

## V-08 / V-09 / V-10 — Tax depreciation day count (item 75)

| Vector | Inputs | Expected | Check |
|---|---|---|---|
| V-08 | cost 500,000.00, straight line 20%, held the full year, a 366-day accounting year | 100,000.00 | 500,000 × 0.20 |
| V-09 | the same asset bought in December (31 days held) | 8,493.15 | 100,000 × 31 / 365 = 8,493.150… |
| V-10 | a short accounting period of 90 days | 24,657.53 | 100,000 × 90 / 365 = 24,657.534… |

- **Rule:** days / 365, capped at the full-year amount. Both RD examples fall in 366-day years (2527, 2539) and still
  divide by 365 (HB §3).
- **Status:** these three cases are settled by the official examples; item 75 stays `pending evidence` only for a
  **partial holding period that spans 29 ก.พ.** — no vector is given for it.
- **Sources:** [ป.3/2527 ข้อ 3–4](https://www.rd.go.th/3618.html) ·
  [ตัวอย่างกรมสรรพากร ม.65 ทวิ (2) ข้อ 3](https://www.rd.go.th/828.html) · [พ.ร.ฎ. 145 ม.3–4](https://www.rd.go.th/2369.html)
  (FR §1 ข้อ 75; CR ข้อ 75).
- **Mock today:** `frontend/src/mocks/engine/assets.ts` — book depreciation monthly (days / days-in-month). Not urgent.
- **Scenario:** **planned S-16** is book depreciation over two months → **proposed S-23** "tax depreciation day count
  (ภ.ง.ด.50 add-back)".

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
- **Not in the base date:** the SSO e-Payment extension of 7 working days (wage months ม.ค. 2568 – ธ.ค. 2572) is a
  separate parameter, and holidays shift the date.
- **Sources:** [ม.50(1) และ 52](https://www.rd.go.th/5937.html) · [ประกาศ 24 ก.ค. 2544 ข้อ 2](https://www.rd.go.th/2625.html) ·
  [พ.ร.บ.ประกันสังคม ม.47](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/44f803b3b47fc4ff34da59410ae8680c.pdf#page=14) ·
  [ประกาศ e-Payment ข้อ 2](https://ratchakitcha.soc.go.th/documents/54509.pdf) (FR §2 ข้อ 60).
- **Mock today:** `frontend/src/mocks/engine/filings/pnd1.ts` (`runsOf`) — run month = its pay date
  (`header.documentDate`), paid or not.
- **Scenario:** planned S-15 is one on-time month → **proposed S-24** "late wage payment across a month end"
  (V-11; V-12 as its control variant).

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
- **Sources:** [ม.58](https://www.rd.go.th/5937.html) · [ประกาศ 2 พ.ย. 2526 ข้อ 1](https://www.rd.go.th/2619.html) ·
  [ม.70 และ 70 ทวิ](https://www.rd.go.th/5939.html) · [ประกาศ 24 ก.ค. 2544 ข้อ 2–3](https://www.rd.go.th/2625.html) ·
  [ประกาศออนไลน์ฉบับรวม](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf) ·
  [กรมสรรพากรเรื่องวันสุดท้ายตรงวันหยุด](https://www.rd.go.th/39808.html) (FR §1 ข้อ 45 / ผ.23 and §2).
- **Mock today:** `filings/pp30.ts`, `filings/pnd-wht.ts`, `filings/pnd1a.ts` — paper dates only (15th, 7th, end of Feb).
- **Scenario:** **planned S-17** (month returns) — the due-date column of each return; plus a unit table per form.
