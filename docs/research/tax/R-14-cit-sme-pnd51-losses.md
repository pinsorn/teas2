# R-14: CIT — rates, SME criteria and brackets, ภ.ง.ด.51 half-year estimate and under-estimate surcharge, 5-year losses

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: ผ.65 | SP0 §6.2 I11 | 2026-10-14 |

## Question
Corporate income tax rate; SME eligibility and brackets; how the ภ.ง.ด.51 half-year tax is computed, its deadline and the
ม.67 ตรี under-estimate surcharge (incl. reduction and safe harbours); the 5-year loss carry-forward. Answers:
`raw/B4/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | 20% (พ.ร.บ. ฉบับ 42/2559, periods from 1 Jan 2559, Act not opened). SME: paid-up ≤ 5M at period end and sales/service revenue ≤ 30M; ม.8: never exceeded in any period since 2555 (status lost permanently, "my reading"). From 2560: 0-300,000 exempt, 15% to 3M, 20% above. ภ.ง.ด.51: 2 months after the first 6 months, tax on half of estimated profit; listed/banks on actual 6 months; none for first/last period < 12 months. Surcharge: 20% when the estimate is short by > 25% without reasonable cause, of the ม.67 ทวิ(1) tax / half the year's tax / the shortfall "as applicable"; WHT not offset (training note). Reduction ladder from RD FAQ: 0.10% within 2 days, 0.50% 3-7 days. **SME arithmetic on the half-year base left open.** Losses: 5 years, FIFO. | ม.65 ตรี(12), 67 ทวิ, 67 ตรี, 68; พ.ร.ฎ. 530 ม.4-8 (+555, 564, 603); Ins51 (2559 ed.); RD FAQ 60577; RD law list 21221 | High (rates, mechanics); Medium (SME on ภ.ง.ด.51) |
| Codex | Same rate, SME tests and brackets (603: signed 18 Apr 2559, RG 21 Apr, in force 22 Apr; brackets from 2560); no automatic re-entry after a breach. ภ.ง.ด.51: brackets applied to **half of the estimated taxable profit** — example 2,000,000 → base 1,000,000 → **105,000** (not half of annual tax 127,500). Surcharge 20% of the applicable shortfall; exactly 25% does not trigger. **Safe harbours ป.50/2537 ข้อ 1(1)-(2)** (as amended ป.152/2558), comparison before WHT credits (กค 0702/5319). **ท.ป.369/2569 (2 Jul 2569, in force 3 Jul 2569) amends ท.ป.81/2542 ข้อ 14-15, 17** (reduction requests); reduced-surcharge algorithm "unverified". Losses: five preceding periods. | Rate schedule (2)(ก); ม.65 ตรี(12), 67 ทวิ, 67 ตรี; dc530, dc603; Ins51 2567 ed.; ป.50/2537; กค 0702/5319; ท.ป.369/2569; ป.163/2567 | High (rates, base, losses); Medium (eligibility, reduction) |
| Gemini (Ham, Gemini app) | Same rate, SME tests, permanent disqualification, brackets; 30M cap not prorated for short periods. ภ.ง.ด.51 due 31 Aug paper, **8 Sep e-filing citing "ประกาศกระทรวงการคลัง ฉบับที่ 9"**; SME brackets applied to the half base; WHT credited after. Surcharge 20% of under-paid tax (shortfall between half of actual annual CIT and ภ.ง.ด.51 tax; also mentions "50% of 0.75 × actual"). Safe harbours ป.50/2537 ข้อ 1(1)-(2) with extra conditions (prior period 12 months, tax > 0). **Voluntary additional ภ.ง.ด.51 cuts the surcharge to "0.75%-1.5% per month" under "ท.ป.81/2542 ข้อ 6"**. Losses: quotes ม.65 ตรี(12) as "**ไม่เกินห้ารอบระยะเวลาบัญชี**"; a short period counts as one full period; FIFO; losses before the 2% donation caps (กค 0702/6605). | Rate schedule; ม.65 ตรี(12), 67 ทวิ, 67 ตรี; พ.ร.ฎ. 530 (+564, 583, 603); ป.50/2537; ป.152/2558; กค 0702/2531, 0702/6605; Ins50 2568 ed. | High |

## Agreement
**Partial.** All three agree: CIT 20% of net profit (rate schedule (2)(ก), ฉบับ 42, periods from 1 Jan 2559); SME = paid-up
capital ≤ 5,000,000 on the last day of the period **and** revenue from sales of goods and services ≤ 30,000,000 in the
period, never exceeded in any period beginning on/after 1 Jan 2555 (พ.ร.ฎ. 530 ม.6-8); SME brackets for periods from
1 Jan 2560: 0-300,000 exempt, 300,001-3,000,000 at 15%, above 3,000,000 at 20% (marginal); ภ.ง.ด.51 within 2 months after the
first 6 months, tax on half of the estimated full-year net profit (ม.67 ทวิ(1)); listed companies, banks, finance/securities/
credit-foncier companies use actual 6-month profit (ม.67 ทวิ(2)); no ภ.ง.ด.51 for a first or last period under 12 months; the
ภ.ง.ด.51 tax is a credit against ภ.ง.ด.50; under-estimate by more than 25% without reasonable cause → 20% surcharge (ม.67 ตรี);
tax losses carried forward 5 years (ม.65 ตรี(12)); no 2020-2026 change to rates or brackets. They differ on:

1. **SME arithmetic on the half-year base (calculation).** Codex/Gemini: apply the brackets to half of the estimated profit
   (2,000,000 → 105,000). Claude: open. Spot check: ภ.ง.ด.51 instructions (2567 ed.) รายการที่ 2 ข้อ 1 "กึ่งหนึ่งของประมาณการ ...
   กำไรสุทธิที่ต้องเสียภาษี" feeds ข้อ 4 "การคำนวณภาษี", where the filer ticks general 20% or "SMEs" and applies that rate table;
   worked example 1: half-estimate 2,500,000 × 20% = 500,000. **Codex/Gemini's structure confirmed**; the SME tick applies the
   0/15/20 table to the half base (no SME worked example in the instructions).
2. **Surcharge reduction (rates + legal basis).** Claude: 0.10% / 0.50% from the FAQ. Gemini: "0.75%-1.5% per month" under
   "ท.ป.81/2542 ข้อ 6". Codex: ท.ป.369/2569 amends the request rules; ladder unverified. Spot check: ท.ป.81/2542 **ข้อ 16**
   (not amended): voluntary filing with payment and no written warning — 0.10% of the tax if paid within 2 days after the due
   date, 0.50% if within 2-7 days; "(2) กรณีอื่น ... ร้อยละ 1.5 ต่อเดือน หรือเศษของเดือน" capped at the statutory 20%. ข้อ 6 is a
   VAT ม.89 penalty rule. ท.ป.369/2569 ข้อ 4-5 rewrites ข้อ 14 (written request before assessment; a mid-year return filed
   without a warning counts as the request), ข้อ 15 (only without intent to evade and with cooperation), ข้อ 17 (other cases need
   DG approval); signed 2 Jul 2569, in force 3 Jul 2569. **Claude's ladder and Codex's amendment confirmed; Gemini's clause is
   wrong and 0.75% was not found.**
3. **Surcharge base (formula).** Statute: 20% of the ม.67 ทวิ(1) tax, or of half the year's tax, "หรือของภาษีที่ชำระขาด
   แล้วแต่กรณี" (Claude's three-way reading). Instructions 7.2.1: non-filing/late →
   20% of half the year's tax or of the tax payable; under-estimate → 20% "ของจำนวนเงินภาษีที่ชำระขาดไป", **WHT not used** in either.
   Codex: "applicable shortfall". Gemini: also floats "50% of 0.75 × actual" — not in any source. Neither source defines
   "ภาษีที่ชำระขาด" numerically; all models read it as half of the actual annual tax less the ภ.ง.ด.51 tax (before WHT). Ham to
   confirm the formula.
4. **Safe harbours (conditions).** Codex/Gemini: ป.50/2537 ข้อ 1(1)-(2). Claude: not covered. Spot check: ข้อ 1(1) half-year tax
   filed "ไม่น้อยกว่ากึ่งหนึ่งของภาษีเงินได้นิติบุคคล" of the previous period's return; ข้อ 1(2) estimate ≥ previous period's net profit
   but tax below half because of exemption or rate cut (added by ป.152/2558, periods from 1 Jan 2555). **Confirmed**; Gemini's
   extra conditions (prior period of 12 months, tax > 0) are not in the text.
5. **Loss carry-forward wording (legal basis + condition).** Statute: "เว้นแต่ผลขาดทุนสุทธิยกมาไม่เกินห้าปีก่อนรอบระยะเวลาบัญชีปีปัจจุบัน"
   — **five years**, not five periods. Gemini misquotes it as "ห้ารอบระยะเวลาบัญชี" and derives "a short period counts as one full
   period"; Codex also says "periods"; Claude says years. The ภ.ง.ด.51 form line also reads "ไม่เกิน 5 ปี ก่อน". How a short period
   counts is not settled by the text. FIFO order (Claude/Gemini) is not stated in any source opened; ruling กค 0702/2531 only
   repeats the 5-year rule. Gemini's donation-cap ordering (กค 0702/6605) not verified.
6. **ภ.ง.ด.51 e-filing deadline (timing + legal basis).** Gemini only: +8 days online, citing MoF "ฉบับที่ 9". Spot check:
   ประกาศกระทรวงการคลัง ... ผ่านระบบเครือข่ายอินเทอร์เน็ต **ฉบับที่ 7** (as amended by ฉบับ 8, from 19 Mar 2567) ข้อ 1(2):
   ภ.ง.ด.51 "ภายใน ๒ เดือน ๘ วัน", ข้อ 1(1) ภ.ง.ด.50 158 days, for returns due 1 Feb 2567 – 31 Jan 2570. **Timing right, notice
   number wrong** (ฉบับ 9 rewrote the ภ.ง.ด.1ก item — see R-13).
7. **Unverified extras.** Gemini: 30M cap not prorated for a short period; ม.67 ทวิ(2) election via reviewed half-year accounts
   (ประกาศ ฉบับ 43); changed-year-end short periods. Codex: ป.163/2567 surcharge-period guidance. Not opened.

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text; RD PDFs extracted with PyMuPDF, the ภ.ง.ด.51 worked example page
rendered to an image and read visually. Law stated as of 2026-10-14. gemini.md URLs unwrapped from `google.com/search?q=`.

- **ประมวลรัษฎากร ม.65 ตรี(12), 67 ทวิ, 67 ตรี, 68**, RD law page (ปรับปรุงล่าสุด 14-07-2026), https://www.rd.go.th/5939.html —
  ม.67 ทวิ(1) tax "จากจำนวนกึ่งหนึ่งของประมาณการกำไรสุทธิ"; วรรคท้าย no ภ.ง.ด.51 for first/last period "น้อยกว่าสิบสองเดือน" (พ.ร.ก. ฉบับ 11,
  periods from 1 Jan 2526); ม.67 ตรี "ขาดไปเกินร้อยละ 25" → "เงินเพิ่มอีกร้อยละ 20" (ฉบับ 31, in force 26 Nov 2534), reducible by DG
  rules; ม.65 ตรี(12) as quoted in Agreement 5; ม.68 return within 150 days.
- **บัญชีอัตราภาษีเงินได้ (2)(ก)**, https://www.rd.go.th/5938.html — "ร้อยละ 20", พ.ร.บ. ฉบับ 42 พ.ศ. 2559 for periods from 1 Jan 2559.
- **พ.ร.ฎ. (ฉบับที่ 530) พ.ศ. 2554**, RG 128/93 ก, 21 Dec 2554, in force the next day, RD consolidation (updated 16-05-2023),
  https://www.rd.go.th/28271.html — ม.4 "สินค้า" = property "ที่มีไว้เพื่อขายเท่านั้น"; ม.6(3)(ข) 15% / 20% from 2560 (by 603); ม.7(2)
  exempt first 300,000 from 2556 (by 564); ม.8 "ต้องไม่มีทุนที่ชำระแล้ว...ในรอบระยะเวลาบัญชีใดเกินห้าล้านบาท" and no period with
  sales/services > 30M, from periods beginning 1 Jan 2555. Supports the shared "ever exceeded → out" reading.
- **พ.ร.ฎ. (ฉบับที่ 603) พ.ศ. 2559**, given 18 Apr 2559, RG 133/33 ก p.42, 21 Apr 2559, in force the next day,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc603.pdf — ม.3 replaces 530 ม.6(3) (previously amended by ฉบับ 583).
  Confirms Codex's dates.
- **วิธีกรอกแบบ ภ.ง.ด.51 สำหรับรอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่ 1 มกราคม พ.ศ. 2567**, RD (จัดทำ มิ.ย. 2567),
  https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf — SME tick "ต่อเนื่องกัน ตั้งแต่รอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่
  1 มกราคม พ.ศ. 2555"; rate table 0/15/20; items 7.2.1-7.2.4 (surcharge, WHT excluded, reducible); example 1 as in Agreement 1.
- **คำสั่งกรมสรรพากร ที่ ท.ป.81/2542** (signed 9 Jul 2542; page updated 08-07-2026), https://www.rd.go.th/3361.html — ข้อ 16 ladder as in
  Agreement 2; ข้อ 14, 15, 17 now as amended by ท.ป.369/2569.
- **คำสั่งกรมสรรพากร ที่ ท.ป.369/2569**, อธิบดีกรมสรรพากร with ministerial approval, signed 2 Jul 2569, in force the next day (ข้อ 6),
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf — ข้อ 4-5 as in Agreement 2. Confirms Codex.
- **คำสั่งกรมสรรพากร ที่ ป.50/2537**, signed 31 Aug 2537, amended ป.152/2558, https://www.rd.go.th/3597.html — as in Agreement 4.
- **RD FAQ ภ.ง.ด.51**, https://www.rd.go.th/60577.html — A13 0.10% / 0.50%; A14 over-estimating carries no surcharge.
- **ประกาศกระทรวงการคลัง เรื่อง การขยายกำหนดเวลาการยื่นแบบ ... ผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ ๗)**, consolidated with ฉบับ 8,
  https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf — as in Agreement 6.
- **หนังสือ กค 0702/2531**, RD, 27 Mar 2561, https://www.rd.go.th/26854.html — losses "ไม่เกินห้าปีก่อนรอบระยะเวลาบัญชีปีปัจจุบัน" deductible;
  no ordering rule.
- **RD "อัปเดทกฎหมายใหม่"**, https://www.rd.go.th/21221.html (latest entry 12 Oct 2569) — no CIT rate or พ.ร.ฎ. 530 change; the SME
  items are incentives (พ.ร.ฎ. 802/2569 digital transformation; ประกาศอธิบดี ฉบับ 469, 2 Oct 2569), not rate changes.

## Outcome
**Partial → Ham.** Settled by the sources:

- CIT 20% flat for non-SMEs. SME (paid-up ≤ 5M at period end, sales+services ≤ 30M, never exceeded in any period from 2555):
  0% to 300,000; 15% on 300,000.01-3,000,000; 20% above (marginal).
- ภ.ง.ด.51 (ม.67 ทวิ(1)): base = ½ × estimated full-year taxable profit (after allowable losses); apply the entity's rate table to
  that base; credit WHT afterwards. Due 2 months after month 6 (paper); 2 months 8 days online (MoF ฉบับ 7/8, returns due up to
  31 Jan 2570). Not required for a first/last period under 12 months. ภ.ง.ด.50 due 150 days (158 online, same window).
- Surcharge: if actual profit exceeds the estimate by > 25% of actual without reasonable cause, 20% of the tax shortfall (WHT not
  offset); reasonable cause deemed under ป.50/2537 ข้อ 1(1)-(2). Voluntary corrective filing with payment and no warning:
  0.10% (≤ 2 days late) / 0.50% (2-7 days); other reduced cases 1.5% per month, capped at 20% (ท.ป.81/2542 ข้อ 16); request rules
  per ท.ป.369/2569 from 3 Jul 2569.
- Losses: tax losses (not book losses) from the 5 years before the current period are deductible.

Ham must rule on:
(a) the exact surcharge formula — "ภาษีที่ชำระขาด" = ½ × actual annual tax − ภ.ง.ด.51 tax paid (before WHT), as all models read it;
(b) loss carry-forward with short periods: statute says "ห้าปี" (years) while Codex/Gemini count periods; and whether to enforce
   FIFO (common practice, no source found);
(c) whether TEAS 2 automates the ข้อ 16 reduction or only shows the statutory 20% exposure plus a "voluntary filing" hint.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-14-3 (item 63): A, oldest loss first (FIFO) with a separate BOI loss pool. Reason: ใบแนบ ภ.ง.ด.50 หน้า 2 ข้อ 3–4; FR §1 ข้อ 63.
- Item 79: keep as built, calendar fiscal year for now. Reason: the law facts do not contradict the interim rule.

Still open after round 1: D-14-2 / item 62 (accountant); D-14-1 (item 61) and D-14-4 (item 64), Round 2 candidates; S-14-4 / ผ.65 (pending evidence).

**Ham ruling 2026-12-08 round 2 (Sana's ruling pack, research-backed):**

- D-14-1 (item 61): A, "ภาษีที่ชำระขาด" = ½ × actual annual tax − ภ.ง.ด.51 tax paid, before WHT; the 20% surcharge only when the estimate is short by more than 25% without reasonable cause. Reason: ม.67 ตรี; ภ.ง.ด.51 instructions 7.2.1.
- D-14-4 (item 64): B, show the statutory 20% plus a hint; no automated reduction ladder. Reason: ข้อ 16 relief is discretionary (ท.ป.81/2542).
- Item 65: deduct eligible losses first, then the ป.52/2537 cap (2/102 for one group; 2/104 for each group when both reach the cap); replaces the group 06 interim "[SP-R] donation base". Reason: ป.52/2537.
- Item 67: ภ.ง.ด.51 is paid to prepaid CIT; at year end CIT expense is booked against prepaid CIT and WHT receivable (1180), the rest to CIT payable, cleared when ภ.ง.ด.50 is paid; account codes and timing are TEAS spec; replaces the group 06 interim "[SP-R] CIT journal". Reason: accepted accounting practice (TFRS for NPAEs). ADR-0013.

Still open in this note: D-14-2 / item 62 (accountant); S-14-4 / ผ.65 (pending evidence).

## Implementation consequences
- Effective-dated rate tables: general 20%; SME 0/15/20 with thresholds 300,000 / 3,000,000. Entity flags: `paid_up_capital_at_period_end`,
  `sales_services_revenue` (excludes other income), irreversible `sme_breached_since_2555`.
- ภ.ง.ด.51 calculator tests: SME estimate 2,000,000 → base 1,000,000 → tax 105,000; non-SME 5,000,000 → base 2,500,000 → 500,000
  (RD example 1); first period of 7 months → no ภ.ง.ด.51.
- Year-end check: `shortfall% = (actual − estimate) / actual`; > 25% → surcharge 20% × (½ × actual tax − ภ.ง.ด.51 tax), WHT ignored
  (pending (a)); exactly 25% → none; safe-harbour checks ข้อ 1(1)/(2) need prior-year ภ.ง.ด.50 tax and profit.
- Deadline table as data: ภ.ง.ด.51 month 6 + 2 months (+8 days online), ภ.ง.ด.50 150 days (+8 online), online window end 31 Jan 2570.
- Tax-loss ledger by originating period with expiry per (b).
- Spec §6.2 I11: cite ม.67 ทวิ/ตรี, พ.ร.ฎ. 530 ม.6-8, ท.ป.81/2542 ข้อ 16, ป.50/2537.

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
| ข้อ 61 surcharge base | D-14-1 | Ham ruling |
| ข้อ 62 five years or periods | D-14-2 | settled — mock differs |
| ข้อ 63 oldest loss first | D-14-3 | Ham ruling |
| ข้อ 64 surcharge reduction | D-14-4 | Ham ruling |
| ข้อ 65 donation 2% base | none | Ham ruling |
| ข้อ 66 entertainment cap | none | settled |
| ข้อ 67 year-end CIT journal | none | Ham ruling |
| ข้อ 79 non-calendar fiscal year | none | Ham ruling |
| ผ.62 rate and SME test | S-14-1 | settled — mock differs |
| ผ.63 ภ.ง.ด.51 base | S-14-2 | settled — mock differs |
| ผ.64 surcharge test, safe harbours | S-14-3 | settled — mock differs |
| ผ.65 relief ladder | S-14-4 | pending evidence |

#### 61 — Surcharge base for ภ.ง.ด.51 shortfall
- Finding: Surcharge (ม.67 ตรี) = 20% of "ภาษีที่ชำระขาด", read as ½ × actual annual tax − ภ.ง.ด.51 tax paid, before WHT credit. Example 400,000 → 200,000 − 120,000 = 80,000 → 16,000. Only when the estimate is short by more than 25% without reasonable cause. The statute and instruction 7.2.1 give no numeric definition. RC confirms with conditions: the example holds for the estimate-short case; non-filing and actual six-month profit are separate cases in the ภ.ง.ด.51 instructions.
- Primary sources: https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf · https://www.rd.go.th/5939.html · https://www.rd.go.th/3597.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-14-1 A: ½ × actual annual tax − ภ.ง.ด.51 tax paid, before WHT; 20% only when the estimate is short by more than 25% without reasonable cause. Earlier: D-14-1 answered: matches Rec A (the Ham answer itself is still unrecorded).

#### 62 — Loss carry-forward: five years or periods
- Finding: ม.65 ตรี(12) says "ไม่เกินห้าปีก่อนรอบระยะเวลาบัญชีปีปัจจุบัน" (five years) and กค 0702/2531 repeats it. FR §1 ข้อ 63 says "5 รอบระยะเวลาบัญชี" (five accounting periods); CS group 5 and MA ข้อ 62 say the same and count a short period as one. RC: core confirmed, a short period needs its own ruling or example. No source rules on short periods.
- Primary sources: https://www.rd.go.th/5939.html · https://www.rd.go.th/26854.html · https://www.rd.go.th/fileadmin/tax_pdf/cit/2566/CIT50_attach2_010267.pdf#page=2
- Status: settled — mock differs (2026-12-09 FC; was pending evidence)
- Ham: D-14-2 answered: partial. The statute text supports Rec A (years); FR / CS / MA wording points to periods; short-period counting unresolved. On Ham's list.
- Fact check 2026-12-09 (FC) §1 ข้อ 62: five accounting periods before the current one; a first or changed period under 12 months that is a ม.65 accounting period counts as one (FC table: loss 2566, then periods 1–5 ending 30 มิ.ย. 2571); count from the entity's real period sequence. Sources: [ม.65 ตรี (12)](https://www.rd.go.th/5939.html) · [ใบแนบ ภ.ง.ด.50](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/CIT50_attach2_050369.pdf) · [รอบบัญชี](https://www.rd.go.th/830.html) · [กค 0702/6605](https://www.rd.go.th/48579.html). Settles the short-period point; the mock counts Y+1..Y+5 (differs).
- Dated note 2026-12-09: **Ham ruling 2026-12-09** (D-14-2): count five accounting periods; a short first or changed ม.65 period counts as one. Status stays `settled — mock differs`.

#### 63 — Oldest loss first (FIFO)
- Finding: Ordinary companies set off earlier losses first, in order, within 5 years, never above that period's net profit (ใบแนบ ภ.ง.ด.50 หน้า 2 ข้อ 3-4). BOI: exempt-period losses usable within 5 years from the end of the exemption, year(s) freely chosen; separate pool. The order comes from the form instructions, not the statute.
- Primary sources: https://www.rd.go.th/fileadmin/tax_pdf/cit/2566/CIT50_attach2_010267.pdf#page=2 · https://www.rd.go.th/5939.html · https://www.boi.go.th/upload/content/BOI_July_2013_38418.pdf#page=62
- Status: Ham ruling (2026-12-08; research status was settled — mock differs)
- Mock: frontend/src/mocks/engine/filings/cit.ts:52-54 (lossSetOff) — oldest first matches the ordinary rule, but the mock has no separate BOI pool (5 years from the end of the exemption, years chosen freely).
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-14-3 A: oldest loss first (FIFO), separate BOI loss pool. Earlier: D-14-3 answered: matches Rec A (now sourced to the form instructions).

#### 64 — Surcharge reduction: compute or show only
- Finding: ท.ป.81/2542 ข้อ 16 covers only the ม.67 ตรี surcharge of ภ.ง.ด.51 (0.10% within 2 days, 0.50% within 2-7 days, other cases 1.5% per month, cap 20%), with filing and payment together and no written warning. ท.ป.369/2569 (from 3 ก.ค. 2569) amends ข้อ 14, 15, 17. ม.27 and ม.89/1 have a separate 0.75% per month rule on an approved extension. CS: show the statutory rate plus a hint, no automatic reduction.
- Primary sources: https://www.rd.go.th/3361.html · https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf · https://www.rd.go.th/5943.html · https://www.rd.go.th/5209.html
- Status: Ham ruling (2026-12-08 round 2; research status was settled)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — D-14-4 B: the statutory 20% plus a hint; no automated ladder. Earlier: D-14-4 answered: matches Rec B.

#### 65 — Base for the 2% donation cap
- Finding: Deduct eligible tax losses first, then apply ป.52/2537. Base 600,000, one qualifying group of 50,000 → 600,000 × 2/102 = 11,764.71, add back 38,235.29. Both groups at the cap → 600,000 × 2/104 = 11,538.46 per group. The flat 12,000 is wrong.
- Primary sources: https://www.rd.go.th/3595.html · https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/attechfile_p52.pdf#page=2 · https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf#page=7
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — losses first, then ป.52/2537 (2/102 for one group; 2/104 each when both groups reach the cap); replaces the group 06 interim "donation base". Earlier: interim item answered (2026-10-17 group 06 "donation base / line 17").

#### 66 — Entertainment expense deduction cap
- Finding: Cap = 0.3% of the larger of revenue (before expenses) and paid-up capital at period end, at most 10,000,000 (กฎกระทรวง 143 as amended by 222); gifts at most 2,000 per person per occasion. Example revenue 20M, capital 5M, spent 80,000 → deduct 60,000, add back 20,000 (ภ.ง.ด.50 line 8.2). The cap matches the mock; the 2,000 gift limit is not modelled.
- Primary sources: https://www.rd.go.th/2361.html · https://www.rd.go.th/5939.html
- Status: settled
- Ham: none (not in DECISIONS.md).

#### 67 — Year-end CIT journal entries
- Finding: Accepted accounting practice (option ก of the question; no Ham decision): (1) ภ.ง.ด.51 paid 80,000: Dr prepaid CIT / Cr bank; (2) year end: Dr 5600 200,000 / Cr prepaid CIT 80,000, Cr 1180 30,000, Cr CIT payable 90,000; (3) ภ.ง.ด.50 paid: Dr CIT payable 90,000 / Cr bank. Credits above tax go to a refundable asset. Invariant: 200,000 = 80,000 + 30,000 + 90,000. Codes and timing are TEAS spec, not law.
- Primary sources: https://acpro-std.tfac.or.th/standard/2/-NPAEs · https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf
- Status: Ham ruling (2026-12-08 round 2; research status was settled — mock differs)
- Ham: ruled 2026-12-08 round 2 (Sana's ruling pack) — ภ.ง.ด.51 is paid to prepaid CIT; at year end CIT expense against prepaid CIT and WHT receivable (1180), the rest to CIT payable, cleared when ภ.ง.ด.50 is paid; account codes and timing are TEAS spec (ADR-0013). Earlier: interim item answered (2026-10-17 group 06 "CIT journal").

#### 79 — Non-calendar fiscal year support
- Finding: Product scope. CIT, DBD statements and the VAT 1,800,000 threshold follow the company's accounting period (ม.65, พ.ร.ฎ. 432 ม.5(2)); employee annual returns (ภ.ง.ด.1ก, 50 ทวิ) follow the calendar year. The "over 90%" claim is removed (no survey). The research does not contradict the interim "calendar only for now" rule.
- Primary sources: https://www.rd.go.th/5937.html · https://www.rd.go.th/5939.html · https://www.rd.go.th/22646.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — keep as built: calendar fiscal year for now. Earlier: product choice; interim item answered (fiscal year = calendar "for now").

#### ผ.62 — CIT 20% and the SME test from 2555
- Finding: 20% rate; SME when paid-up capital at period end ≤ 5,000,000 and sales / service revenue ≤ 30,000,000 in every period beginning from 1 ม.ค. 2555 (พ.ร.ฎ. 530 ม.8); brackets 0 / 15% / 20% at 300,000 and 3,000,000. Use the 2555 start only for this right.
- Primary sources: https://www.rd.go.th/28271.html · https://www.rd.go.th/65296.html
- Status: settled — mock differs
- Ham: none.

#### ผ.63 — ภ.ง.ด.51 base, rate table, deadline
- Finding: Base = ½ × estimated profit, then the rate table (SME 2,000,000 → 1,000,000 → 105,000; non-SME 5,000,000 → 2,500,000 → 500,000); WHT credited afterwards; due 2 months after month 6, +8 days online (returns due up to 31 ม.ค. 2570); none for a first or last period under 12 months.
- Primary sources: https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf · https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf · https://www.rd.go.th/5939.html
- Status: settled — mock differs
- Ham: none.

#### ผ.64 — 20% surcharge test and safe harbours
- Finding: Surcharge when actual exceeds the estimate by more than 25% without reasonable cause (exactly 25% none). Safe harbours ป.50/2537 ข้อ 1(1)-(2): half-year tax at least half of the previous period's ภ.ง.ด.50 tax, or estimate not below the previous profit while tax is lower only through exemption or a rate cut.
- Primary sources: https://www.rd.go.th/3597.html · https://www.rd.go.th/5939.html
- Status: settled — mock differs
- Ham: none.

#### ผ.65 — Voluntary-filing surcharge relief ladder
- Finding: The ข้อ 16 ladder is confirmed for the ม.67 ตรี surcharge only. RC grades the row จำกัด: use the consolidated text in force at the event date. This note's Agreement 2 describes ท.ป.369/2569 as rewriting ข้อ 14, 15, 17 (written request, cooperation, DG approval); CS describes a time cap on ข้อ 14 and removal of "งด" in ข้อ 15, 17. Not reconciled.
- Primary sources: https://www.rd.go.th/3361.html · https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf
- Status: pending evidence
- Ham: none.

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/filings/cit.ts:184` — today the ภ.ง.ด.51 takes half of the TAX on the estimated profit (SME 2,000,000 → 127,500) → research: apply the rate table to half of the profit (SME 2,000,000 → base 1,000,000 → 105,000), then credit WHT (ผ.63).
- `frontend/src/mocks/engine/filings/cit.ts:69,133` — today donationExcess = spent − 2% × l16 → research: ป.52/2537 formulas 2/102 and 2/104, lower group first when only one reaches the cap (ข้อ 65).
- `frontend/src/mocks/engine/filings/cit.ts:34` and `frontend/src/mocks/fixtures/cit-year.ts:8,10` — today SME test on the current year's capital and revenue only → research: add an irreversible "ever exceeded since 2555" flag (ผ.62).
- `frontend/src/mocks/engine/filings/cit.ts:170` and `frontend/src/mocks/fixtures/cit-year.ts:23` — today a warning below 75% of actual, no safe-harbour check, no shortfall amount → research: suppress the exposure when ป.50/2537 ข้อ 1(1)-(2) holds; show ½ × actual tax − ภ.ง.ด.51 tax and the 20% amount (ข้อ 61, ผ.64).
- `frontend/src/mocks/engine/filings/cit.ts:52-54` and `frontend/src/mocks/fixtures/cit-year.ts:19-20` — today loss of year Y usable in Y+1..Y+5, oldest first, no separate BOI pool (5 years from the exemption end, years chosen freely) → research: unchanged for ordinary companies, BOI pool missing in the mock; years vs periods and short-period counting open (ข้อ 62, 63).
- `frontend/src/mocks/fixtures/cit-year.ts:4` and `frontend/src/mocks/fixtures/coa.ts:90` — today no CIT journal, 5600 booked by JV, no CIT payable account → research: generate the three entries and add prepaid / payable accounts (ข้อ 67).
- `frontend/src/mocks/engine/filings/cit.ts:66-67` — entertainment cap matches; the 2,000 per person gift limit is not in the rule table (ข้อ 66).
- `frontend/src/mocks/engine/company.ts:109` — today rejects any start month except January → research: unchanged (ruled 2026-12-08: calendar fiscal year for now); keep company period and employee tax year as separate fields (ข้อ 79).
