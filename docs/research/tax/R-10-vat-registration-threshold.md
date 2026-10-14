# R-10: VAT registration threshold (ม.85/1) — amount, which revenue counts, when to register, what a non-VAT company monitors

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.5 G1 | 2026-10-14 |

## Question
What is the VAT registration threshold, which revenue counts toward it, when must a company register, and what should a
non-VAT company monitor? Answers: `raw/B2/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | **1,800,000 baht/year** tax base (ม.81/1 + พ.ร.ฎ. 432 "ข้อ 4"); year = accounting period for companies, calendar year for individuals, start-up from commencement. Register **within 30 days** of exceeding (ม.85/1; ruling กค 0702/7643). Exempt (ม.81) supplies excluded; **0%-rated sales "my reading: they count" — Low confidence**. Open point: **receipts vs accrual** basis. Voluntary registration ม.81/3. | ม.81/1, 81/3, 85/1; พ.ร.ฎ. 432 (rd.go.th/22674); ruling 7643 | High (amount, 30 days); Medium (revenue); Low (0%) |
| Codex | 1.8 M per year, "exactly 1.8 M does not exceed"; accounting period for companies, not rolling 12 months. Count taxable sales **including zero-rated**, exclude exempt/out-of-scope; branches aggregated; asset sales may count; loans/capital do not. **Measure on the VAT tax point**, not accrual revenue; registering within 30 days does **not** remove VAT exposure from the crossing date (ruling กค 0702/พ./1315). 2022 ประกาศ 245/246 changed procedure only. | ม.77/1-79, 81/1, 81/3, 85/1(1); พ.ร.ฎ. 432 (dc432.pdf); ruling 1315; ประกาศ 245, 246 | High (amount, period, deadline); Medium (unusual receipts) |
| Gemini (Ham, Gemini app) | 1.8 M (พ.ร.ฎ. 432 ม.4-5); same period rules; count taxable incl. **0%**, deposits/advances that trigger a tax point; exclude ม.81 exempt and SBT; **tax-point basis**, show both tax-point and billed totals. Register within 30 days (ม.85/1(1)(ก)). Adds: registrant status **from the date ภ.พ.01 is filed** (ประกาศ ฉบับ 57 ข้อ 12, 159); late registration → **ม.89(1) 2x penalty, ม.89/1 surcharge, all input VAT disallowed**; alerts at 80%/95%. | ม.81, 81/1, 81/3, 85, 85/1, 89(1), 89/1; พ.ร.ฎ. 432 (rd.go.th/22646) | High |

## Agreement
**Partial.** All three agree on the amount (1,800,000 baht), the measuring year (accounting period for a company; calendar
year for individuals; from commencement for a new business), the 30-day deadline from the day the base first exceeds the
ceiling, exclusion of exempt supplies, voluntary registration below the threshold, and that no 2020-2026 amendment changed
the ceiling. They differ on:

1. **Zero-rated sales (conditions).** Codex and Gemini: count. Claude: probably count, Low confidence. Spot check: ม.81/1
   applies to supplies "ที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม" — zero-rated supplies are taxable at 0%, so they count. Supports Codex/Gemini.
2. **Counting basis (timing).** Codex and Gemini: tax point. Claude: left open (receipts vs accrual). Spot check: ruling 1315
   says "ให้ถือมูลค่าของฐานภาษีเมื่อความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้นตามมาตรา 79/3" — **tax-point basis; Claude's open point is resolved.**
3. **VAT exposure between crossing and registration.** Codex (ruling 1315) and Gemini (penalties) say VAT is owed from the
   crossing; Claude says tax from the crossing date only for *late* registration. Spot check: ruling 1315 — even when
   registering within 30 days, the business "ยังคงมีหน้าที่ต้องเสียภาษีมูลค่าเพิ่มตามมาตรา 77/2(1)". **Codex right; Claude incomplete.**
4. **Gemini-only claims (unverified):** registrant status from the ภ.พ.01 filing date (ประกาศ 57 ข้อ 12); all input VAT
   disallowed for the unregistered period. Ruling 7643 confirms the ม.89(1) penalty and ม.89/1 surcharge on late registration.
5. **Citation form.** Claude cites decree "ข้อ 4"; the decree uses **มาตรา 4**. Both RD URLs cited (22674 by Claude, 22646 by
   Gemini) carry the same decree text.
6. **Amendments 2020-2026.** Codex adds ประกาศ 245/246 (14 Sep 2565, registration procedure); Claude/Gemini do not list them.
   None changes the threshold.

## Primary-source spot check
Method: RD pages downloaded with curl and read as raw text (not WebFetch summaries). Law stated as of 2026-10-14.
gemini.md URLs unwrapped from `google.com/search?q=`.

- **พ.ร.ฎ. ออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดมูลค่าของฐานภาษีของกิจการขนาดย่อมฯ (ฉบับที่ 432) พ.ศ. 2548**, given
  21 Jan 2548, effective 1 Apr 2548 (ม.2), repeals ฉบับ 354 (ม.3), https://www.rd.go.th/22646.html (same text at
  https://www.rd.go.th/22674.html) — ม.4: "จะต้องไม่เกินหนึ่งล้านแปดแสนบาทต่อปี"; ม.5(2) juristic person "ให้นับตามรอบระยะเวลาบัญชี",
  start-up from commencement to period end. Confirms all three; RD register https://www.rd.go.th/1603.html shows no later decree.
- **ประมวลรัษฎากร ม.81/1, ม.85/1(1)**, https://www.rd.go.th/5206.html, https://www.rd.go.th/5208.html — ม.81/1 exempts
  businesses "ที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม" under the ceiling; ม.85/1(1)(ก) clock runs from "วันที่มูลค่าของฐานภาษีในการประกอบกิจการเกิน...";
  (ข) a new or lowered ceiling starts the clock from the decree's effective date.
- **ข้อหารือ กค 0702/พ./1315**, Feb 2552, https://www.rd.go.th/40589.html — crossing 13 Jun 2551, applied 9 Jul 2551 = within
  30 days; base measured at the tax point (ม.79/3); VAT still due for the gap (ม.77/2(1)), assessable under ม.88(1).
  Confirms Codex.
- **ข้อหารือ กค 0702/7643**, 14 Oct 2557, https://www.rd.go.th/54144.html — late registration assessed under ม.88, 89(1), 89/1.
  Confirms Claude's citation and Gemini's penalty grounds.

## Outcome
**Partial → Ham** (differences are small and the primary sources resolve them; recommended rulings below). Settled:

- Threshold: tax base of VAT-taxable supplies (standard and zero-rated) > 1,800,000 baht per year; exactly 1,800,000 is under.
- Year: company = accounting period (start-up: commencement to period end); no rolling 12 months.
- Counting: at the VAT tax point (ม.78/78/1/79/3), all branches; exempt (ม.81) and out-of-scope receipts excluded.
- Register (ภ.พ.01) within 30 days of the day the base first exceeds the ceiling; VAT is owed on supplies from the crossing
  regardless (ruling 1315); late registration adds ม.89(1)/89/1 exposure.

Ham to confirm:
(a) adopt the tax-point counting basis and the "VAT owed from crossing" warning (Codex; ruling 1315) over Claude's open point;
(b) whether TEAS 2 models Gemini's unverified claims (registrant date = ภ.พ.01 filing date; input VAT disallowed pre-registration)
— recommend not until sourced.

## Implementation consequences
- Non-VAT company: per-period running total of the taxable base on tax-point dates, by revenue line tagged taxable /
  zero-rated / exempt / out-of-scope; branches aggregated.
- Crossing detection `> 1,800,000.00`; store crossing date and transactions; deadline = crossing date + 30 days; banner
  stating VAT is owed from the crossing, not from registration.
- Threshold and ceiling decree as dated parameters (432 from 2005-04-01); a new decree also starts a 30-day clock.
- Tests: exactly 1,800,000 → no flag; 1,800,000.01 → flag; zero-rated export counts; exempt rent does not; new period resets.
