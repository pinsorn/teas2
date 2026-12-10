# R-11: Accrual basis for juristic persons (ม.65) and invoice-time revenue

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling; carried: 37 | SP0 §6.5 G1, §5.12 | 2026-10-14 |

## Question
Must a company or juristic partnership recognise revenue and expenses on the accrual basis (ม.65 and related rules)? What
does that mean for revenue booked when an invoice is issued, and how does it interact with the VAT tax point? Answers:
`raw/B4/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Yes: ม.65 วรรคสอง เกณฑ์สิทธิ; change of method needs DG approval (ม.65 วรรคสาม). Goods revenue on transfer of risks and rewards = delivery (ruling กค 0706/10573). Industry rules in ท.ป.1/2528 ข้อ 3 (3.1 banks as amended by ท.ป.329/2563, 3.4 lessees, 3.5 hire purchase, 3.6 construction, 3.7 real estate). Invoice does not create CIT revenue; an advance invoice can trigger VAT (ม.78(1)). ป.73/2541 seen as title only, "construction-specific, do not generalise". Services not examined. | ม.65; ท.ป.1/2528; กค 0706/10573; ม.77/1, 78(1), 86 | High (accrual, goods); Medium (services) |
| Codex | Yes for companies taxed on net profit; invoice is evidence, not the trigger. Recognition per TFRS for NPAEs (ปรับปรุง 2565, TFAC ประกาศ 48/2565, from 1 Jan 2566) ch.18 (18.6); advance invoice → liability; completed unbilled work → accrued revenue. Tax methods can differ; ท.ป.318/2563 (mutual funds, from 20 Aug 2562) and ท.ป.329/2563 (financial businesses, from 1 Jan 2563) are scoped exceptions, no cash basis for SMEs. VAT tax point separate (ม.78-78/1). | ม.65; ท.ป.1/2528 ข้อ 2-3; TFAC 48/2565; ม.78, 78/1 | High |
| Gemini (Ham, Gemini app) | Yes, all companies. Table of "ท.ป.1/2528" rules incl. general goods on delivery, **general services by stage of completion**, rentals 3.4, HP 3.5, construction 3.6, real estate 3.7 (3 options), consignment 3.3, golf 3.8, **interest/dividends "ข้อ 4.3, 4.9"**; cites "ข้อ 4.1-4.12". Delaying an invoice cannot defer revenue; **advance billing or deposit = liability, no CIT revenue until performance**. Services on credit: revenue at completion, output VAT at payment unless a tax invoice is issued earlier (ม.78/1(1)) — "deferred output VAT" account. Says **ท.ป.318/2563 and 329/2563 amended "ข้อ 4.1-4.2" on non-performing loans**. Annual ภ.ง.ด.50 vs ภ.พ.30 reconciliation. | ม.65; ท.ป.1/2528 "ข้อ 1-4"; ม.78(1), 78/1(1); ป.73/2541 | High |

## Agreement
**Partial.** All three agree: a บริษัทหรือห้างหุ้นส่วนนิติบุคคล computes CIT net profit on เกณฑ์สิทธิ — revenue arising in the
period is included even if unpaid, and related expenses even if unpaid (ม.65 วรรคสอง); a change of basis or method needs DG
approval (ม.65 วรรคสาม); cash basis is not available to ordinary SMEs; issuing an invoice is not by itself the revenue event;
VAT has its own tax point (goods ม.78(1), services ม.78/1(1)) which an early tax invoice brings forward. They differ on:

1. **Source of the transaction-level recognition rule (legal basis).** Claude: RD ruling กค 0706/10573 (goods: transfer of
   significant risks and rewards, i.e. delivery). Codex: TFRS for NPAEs ch.18. Gemini: attributes general goods and general
   services rules to ท.ป.1/2528 and cites its "ข้อ 4". Spot check: the consolidated ท.ป.1/2528 has only ข้อ 1-3 (3.1-3.13,
   industry rules); there is **no ข้อ 4** and no general goods/services rule. **Gemini's ท.ป.1/2528 citations for goods,
   services, interest and dividends are wrong**; ruling 0706/10573 confirms Claude for goods ("โอนความเสี่ยง..." on delivery).
2. **Amending orders (legal basis).** Gemini: ท.ป.318/2563 and 329/2563 amended "ข้อ 4.1-4.2" on non-performing loans.
   Spot check: the order page shows ท.ป.329/2563 amending **ข้อ 3.1** (banks/finance) and ท.ป.318/2563 adding **ข้อ 3.13**
   (mutual funds, in force 20 Aug 2562). **Codex right, Claude right on 329, Gemini wrong.**
3. **Advances, deposits and lump-sum prepayments for CIT (timing).** Gemini: always a liability until performance. Claude: only
   names ป.73/2541 as construction-specific, unread. Codex: advance invoice → liability (accounting view), silent on ป.73.
   Spot check: คำสั่ง ป.73/2541 ข้อ 1(1)(ก) — a contractor "ต้องนำเงินจ่ายล่วงหน้ามารวมคำนวณเป็นรายได้" for CIT; ข้อ 2(1)(ก) —
   lump-sum rent or long-term-service money collected as advance/deposit is revenue of the period the lease/service **starts**,
   or spread over the contract years (services: at most 10). **So for these cases CIT revenue can precede performance;
   Gemini's blanket rule is wrong for them** and Claude's "do not generalise" is incomplete (rentals and long-term services are
   covered too). Ordinary goods/service deposits outside ป.73 follow ม.65 + the ruling/TFRS — no model cited a rule.
4. **Services on credit (VAT timing).** Gemini only spells out: revenue at completion; output VAT at payment unless a tax
   invoice is issued first or the service is used (ม.78/1(1)). Spot check confirms the statutory wording. Codex states the
   principle; Claude did not read ม.78/1. Not a conflict — Gemini's account mechanics ("deferred output VAT") are design,
   consistent with R-09.
5. **Confidence basis.** Gemini's ภ.ง.ด.50-vs-ภ.พ.30 "routinely inspected" reconciliation and CIT penalties "ม.22/27" for
   non-accrual are unsourced; treated as design advice.

## Primary-source spot check
Method: RD HTML pages downloaded with curl and read as text. Law stated as of 2026-10-14. gemini.md URLs unwrapped from
`google.com/search?q=`.

- **ประมวลรัษฎากร ม.65 วรรคสอง-สาม**, RD law page (ปรับปรุงล่าสุด 14-07-2026; ม.65 as amended by พ.ร.ก. ฉบับ 13 พ.ศ. 2527),
  https://www.rd.go.th/5939.html — "การคำนวณรายได้และรายจ่ายตามวรรคหนึ่งให้ใช้เกณฑ์สิทธิ"; revenue "แม้ว่าจะยังไม่ได้รับชำระ"; วรรคสาม
  change "ขออนุมัติต่ออธิบดี". Confirms all three.
- **คำสั่งกรมสรรพากร ที่ ท.ป.1/2528**, RD, signed 28 Aug 2528 (page updated 10-03-2026), https://www.rd.go.th/3480.html — ข้อ 1 repeal,
  ข้อ 2 accrual, ข้อ 3 deemed-approved industry methods 3.1-3.13 (3.3 consignment, 3.4 rentals/lessees as amended ท.ป.299/2561,
  3.5 HP/instalment, 3.6 construction, 3.7 real estate as amended ท.ป.228/2557 and 262/2559, 3.8 golf/long-term membership,
  3.13 mutual funds by ท.ป.318/2563 from 20 Aug 2562; 3.1 banks by ท.ป.329/2563). No ข้อ 4. Contradicts Gemini items 1-2.
- **หนังสือ กค 0706/10573**, RD, 19 Oct 2550, https://www.rd.go.th/36183.html — food distributor issuing tax invoice/delivery note on
  delivery: under ม.65 and ท.ป.1/2528, sales revenue arises "เมื่อบริษัทฯ ได้โอนความเสี่ยง" (and rewards) to the buyer. Confirms
  Claude.
- **คำสั่งกรมสรรพากร ที่ ป.73/2541**, RD, signed 30 Jun 2541, amended ป.74/2541 (28 Jul 2541), https://www.rd.go.th/3580.html —
  as in Agreement 3; ข้อ 1(1)(ค) contractor's advance is a service VAT point on receipt (ม.78/1(1)); ข้อ 3 excludes returnable
  container deposits and short-lease property deposits (3-6 months' rent, lease ≤ 3 years). Its ข้อ 1(1)(ก) still refers to
  "ข้อ 4.4" of ท.ป.1/2528 (an older numbering no longer in the consolidated order).
- **ประมวลรัษฎากร ม.78, 78/1**, https://www.rd.go.th/5205.html — ม.78(1) goods: delivery, earlier (ก) title transfer (ข) payment
  (ค) tax invoice; ม.78/1(1) services "เมื่อได้รับชำระราคาค่าบริการ", earlier (ก) tax invoice (ข) use of the service. Confirms the
  shared VAT reading (see R-09).
- TFAC ประกาศ 48/2565 (TFRS for NPAEs) — not opened by the consolidator; Codex's citation unverified here.

## Outcome
**Partial → Ham.** Settled by the sources:

- Companies and juristic partnerships compute CIT on the accrual basis (ม.65 วรรคสอง, ท.ป.1/2528 ข้อ 2); no cash-basis mode.
  Method changes require DG approval and apply from the period he sets.
- Sale of goods: revenue when significant risks and rewards pass, normally delivery (กค 0706/10573), independent of the invoice
  date. Industry methods in ท.ป.1/2528 ข้อ 3 (HP, construction, real estate, rentals, consignment, long-term membership) are
  per-entity settings, kept consistently.
- VAT tax point is tracked separately (R-09): goods at delivery or earlier title/payment/tax invoice; services at payment or
  earlier tax invoice/use. A tax invoice issued before payment on a service brings VAT forward.
- Construction advance payments: CIT revenue on receipt (ป.73/2541 ข้อ 1(1)(ก)); lump-sum rental / long-term-service advances:
  revenue in the start period or spread over the contract (≤ 10 years for services) (ข้อ 2(1)(ก)).

Ham must rule on:
(a) default treatment of customer advances/deposits outside ป.73/2541 (Gemini's "liability until performance" vs a tax rule
   not found by any model) — accounting deferral is fine for the books, but a tax adjustment may be needed;
(b) whether TEAS 2 implements ป.73/2541 (construction advances; rental/long-term-service lump sums) as a tax-adjustment rule
   in v1 or as a manual adjustment;
(c) whether services default to a non-tax-invoice billing document until payment (Gemini's design) — supported by ม.78/1(1)
   but a UX/product choice.

**Ham ruling 2026-12-08 (Sana's ruling pack, research-backed):**

- D-11-2 (item 38): B, manual ป.73/2541 adjustment in v1 with a warning. Reason: the result depends on the contract type.
- D-11-3 (item 39): A, ใบแจ้งหนี้ default with a warning before an early tax invoice. Reason: an early tax invoice sets the tax point (ม.78/1(1)).

Still open in this note: D-11-1 / item 37 (pending evidence).

## Implementation consequences
- Per sales line store `delivery_or_performance_date`, `invoice_date`, `payment_date`, `vat_tax_point` and
  `revenue_recognition_date`; never derive CIT revenue from `invoice_date` alone.
- Entity setting for the approved ท.ป.1/2528 method (none / HP / construction % / real estate option 1-3 / rental) with an
  approval-record field; block silent changes.
- Year-end cut-off: accrued unbilled revenue, accrued expenses, prepayments; ภ.ง.ด.50 revenue vs ภ.พ.30 sales reconciliation
  report (design aid).
- Tests: goods delivered 28 Dec, invoiced 10 Jan → revenue December; service completed in M, paid in M+1, billing note only →
  revenue M, output VAT M+1; same with tax invoice in M → output VAT M; construction advance received in year 1 → CIT revenue
  year 1 (pending (b)).
- Spec §6.5 G1 / §5.12: cite ม.65 วรรคสอง and ท.ป.1/2528; remove any implication that issuing an invoice books revenue.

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
| 37 | D-11-1 | pending evidence |
| 38 | D-11-2 | Ham ruling |
| 39 | D-11-3 | Ham ruling |
| ผ.38 | S-11-1 | settled |
| ผ.39 | S-11-2 | settled |
| ผ.40 | S-11-4 | settled |

#### 37 — Customer advances outside ป.73/2541
- Finding: TFRS for NPAEs: advance before delivery or performance is a liability, not revenue. Tax: goods revenue follows delivery (กค 0706/10573); services by progress. CIT treatment depends on contract type; no ruling found for ordinary deposits. Keep a year-end review flag.
- Primary sources: ม.65–76 https://www.rd.go.th/5939.html · กค 0706/10573 https://www.rd.go.th/36183.html · TFRS for NPAEs https://acpro-std.tfac.or.th/standard/2/-NPAEs · ป.73/2541 https://www.rd.go.th/3580.html
- Status: pending evidence
- Ham: D-11-1 partial: matches Rec A for the books; the tax side stays open (Weak).

#### 38 — Automatic ป.73/2541 tax adjustment
- Finding: Construction advances are CIT revenue on receipt; lump-sum rent and long-term service advances are revenue in the first period or spread (services up to 10 years). The result depends on the contract, so a manual adjustment on the ภ.ง.ด.50 working paper with a warning is a product decision.
- Primary sources: ป.73/2541 https://www.rd.go.th/3580.html · ม.65–76 https://www.rd.go.th/5939.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-11-2 B: manual in v1 with a warning. Earlier: D-11-2 answered: matches Rec B (manual in v1); remains a product choice.

#### 39 — Service billing document before payment
- Finding: Settled kernel: ม.78/1(1), service VAT arises on payment or earlier tax invoice or use; a ใบแจ้งหนี้ only bills. RC: use of the service before payment must be considered as a fact. Open: making ใบแจ้งหนี้ the default document, with a warning before an early tax invoice, is a product choice. Test: service done in M, paid in M+1, billing note only → revenue M, output VAT M+1; with a tax invoice in M → VAT M.
- Primary sources: ม.77–79 https://www.rd.go.th/5205.html · ม.85–86 https://www.rd.go.th/5208.html
- Status: Ham ruling (2026-12-08; research status was product choice)
- Ham: ruled 2026-12-08 (Sana's ruling pack) — D-11-3 A: ใบแจ้งหนี้ default, warning before an early tax invoice. Earlier: D-11-3 answered on the kernel: matches Rec A; the default-document design stays a product choice.

#### ผ.38 — Accrual basis for companies
- Finding: ม.65 ว.2 and ท.ป.1/2528 ข้อ 2: accrual basis for companies and juristic partnerships; method change needs DG approval; no cash basis for SMEs. RC: separate CIT accrual, accounting standard recognition and VAT.
- Primary sources: ม.65–76 https://www.rd.go.th/5939.html · ท.ป.1/2528 https://www.rd.go.th/3480.html
- Status: settled
- Ham: none

#### ผ.39 — Revenue at delivery, not invoice date
- Finding: Goods revenue when risks and rewards pass, normally delivery, independent of the invoice date (กค 0706/10573, ruling on its own facts); issuing an invoice is not the revenue event. Test: delivered 28 Dec, invoiced 10 Jan → revenue December.
- Primary sources: กค 0706/10573 https://www.rd.go.th/36183.html · TFRS for NPAEs https://acpro-std.tfac.or.th/standard/2/-NPAEs
- Status: settled
- Ham: none

#### ผ.40 — Construction and long-term advances
- Finding: ป.73/2541 ข้อ 1(1)(ก): construction advances are CIT revenue on receipt; ข้อ 2(1)(ก): lump-sum rent or long-term service advances are revenue in the start period or spread over the contract (services up to 10 years).
- Primary sources: ป.73/2541 https://www.rd.go.th/3580.html
- Status: settled
- Ham: none (D-11-2 relates; see item 38)

**Implementation consequences (mock not changed in this session):**
- No mock file named by the research for these items. Item 39: services billed before payment default to ใบแจ้งหนี้ with a warning before an early tax invoice (design choice). Item 38: manual adjustment in v1.
