# SP-R — Tri-Model Tax Research + Golden Fixtures Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Settle every legal rule the TEAS 2 compliance core depends on through independent research by three model
families on primary sources, and capture TEAS 1's tax outputs as golden fixtures for TEAS 2's tests.

**Architecture:** A register of 20 rules (R-01…R-20) is researched in 4 batches. For each batch, Claude, Codex and
Gemini (run by Ham in the Gemini app) run the same prompt independently; a fresh consolidator compares the three, spot-checks a primary source per
rule, and writes one note per rule. Consensus is accepted; disagreements go to Ham. Golden fixtures are captured by a
Node script that drives a local TEAS 1 through its REST API (never SQL) and normalises ids, dates and numbers.

**Tech Stack:** Claude subagent (WebSearch / WebFetch), Codex via the `codex:codex-rescue` agent (web search on),
Gemini 4 Argon run by Ham in the Gemini app, Node 24 ESM + `node:test`, local TEAS 1 (.NET 10 API on PostgreSQL 18).

**Spec:** `docs/specs/SP0-charter.md` — §6.4 (oracle), §6.2 (invariants), §6.3 (dates), §6.5 (gap fixes G1–G4),
§6.6–6.7, §5.4, §5.11, §7.12, and every **[SP-R]** marker.

## Global Constraints

- Evidence that decides a rule: ประมวลรัษฎากร, พระราชกฤษฎีกา, กฎกระทรวง, ประกาศ/คำสั่งกรมสรรพากร, ข้อหารือกรมสรรพากร,
  พ.ร.บ.การบัญชี พ.ศ. 2543, ประกาศกรมพัฒนาธุรกิจการค้า, กฎหมายประกันสังคม. Secondary sources only point to primary ones.
- Every finding cites document, section, issuing body, effective date and URL; quotes ≤ 15 words.
- The three runs of a batch are independent: no model sees another model's output before finishing.
- Nothing secret or real-tenant goes to any model. The Gemini prompt contains no secrets or tenant data.
- TEAS 1 (`Y:\ClaudePlayground\TEAS-Project`) is read-only: no commits there. Local runs use a fresh database and
  create data through the API only — never SQL INSERT.
- Thai text is checked for Bengali look-alike glyphs (U+0980–U+09FF) before every commit.
- Research notes follow `docs/research/tax/_TEMPLATE.md` (from P0).

## Review Focus

1. **Outdated law** — a rule amended in 2024–2026 (VAT-rate decree, SSO wage ceiling, WHT rates) must be researched
   at its 2026-10-14 state; every note records the effective date it checked.
2. **Two models agree on a hallucinated section** — the consolidator must open at least one primary source per
   rule and confirm the cited section says what is claimed.
3. **Partial agreement hidden as consensus** — any difference in conditions, rates or timing is "Partial" and goes
   to Ham; the consolidator never averages answers.
4. **TEAS 1 "today" dates and monthly numbers** make raw outputs differ run to run — fixtures must be normalised
   (relative dates, series placeholders) so a re-run produces identical files.
5. **Polluted TEAS 1 database** — golden runs must start from an empty database; a leftover company or seed makes the
   fixtures wrong without failing loudly.

---

### Task 1: Research register and shared prompt

**Files:**
- Create: `docs/research/tax/README.md`, `docs/research/tax/PROMPT.md`

**Interfaces:**
- Produces: rule ids R-01…R-20 and batch ids B1…B4 used by Tasks 2–6; the prompt text used verbatim by all three
  models.

- [ ] **Step 1: Write the register**

```markdown
# Tax research register

| ID | Question | Spec | Batch | Status |
|---|---|---|---|---|
| R-01 | Is VAT on a tax invoice computed per line or on the invoice total, and how is it rounded to satang? Is per-line half-away-from-zero acceptable? | §6.2 I2 | B2 | open |
| R-02 | Required contents of a full tax invoice (ม.86/4), including the buyer TIN + head-office/branch rule for VAT-registered and other buyers; who may use the label "ใบกำกับภาษี"; copies | §6.2 I3 | B1 | open |
| R-03 | Serial-number rules for tax invoices and receipts (เล่มที่/เลขที่): gaps, cancelled numbers, monthly vs continuous series, per-branch series | §6.2 I4, §5.14 | B1 | open |
| R-04 | Retention periods for accounting and tax documents (พ.ร.บ.การบัญชี, ประมวลรัษฎากร), immutability of electronic records, how recorded entries may be corrected | §6.2 I5, §7.12 | B4 | open |
| R-05 | Input VAT: claim window and month, vendor not VAT-registered, forbidden input VAT (ม.82/5) and its treatment as cost, documents that qualify | §6.2 I6 | B2 | open |
| R-06 | WHT: rates by income type for companies vs individuals, payer modes incl. gross-up once vs every time, routing to ภ.ง.ด.2/3/53, 50 ทวิ contents incl. the "ลำดับที่ ในแบบ" box, deadlines | §6.2 I7 | B3 | open |
| R-07 | Reverse charge ม.83/6: when VAT on imported services is due, ภ.พ.36 filing, whether and in which month it is claimable as input VAT in ภ.พ.30 | §6.2 I8, §6.5 G2 | B2 | open |
| R-08 | Cancelling and reissuing a wrong tax invoice / receipt (what may change, date of the new one, reference wording); CN/DN conditions ม.86/9–86/10 (reasons, contents, caps vs the original, timing) | §6.2 I9, §6.5 G3 | B1 | open |
| R-09 | Tax point (ม.78, ม.78/1) for goods and services, deposits and advance payments, instalments; when the tax invoice must be issued | §6.3, §5.11 | B1 | open |
| R-10 | VAT registration threshold (ม.85/1): amount, which revenue counts, when to register; what a non-VAT company should monitor | §6.5 G1 | B2 | open |
| R-11 | Must a juristic person recognise revenue and expenses on an accrual basis (ม.65 and related rules)? Consequences for invoice-time revenue | §6.5 G1, §5.12 | B4 | open |
| R-12 | Excess input VAT in ภ.พ.30: carry forward vs cash refund, how the next month's return shows it | §6.5 G2 | B2 | open |
| R-13 | Payroll: PIT withholding method under ม.50(1), 2026 personal allowances, SSO contribution rate and wage ceiling in 2026, ภ.ง.ด.1/1ก deadlines, 50 ทวิ for employees | §6.2 I11 | B3 | open |
| R-14 | CIT: rates, SME criteria and brackets, ภ.ง.ด.51 half-year estimate and the under-estimate penalty, 5-year loss carry-forward | §6.2 I11 | B4 | open |
| R-15 | DBD prescribed financial-statement format for NPAEs (line items) and its relation to the ภ.ง.ด.50 schedules; account classes needed | §5.4 | B4 | open |
| R-16 | Selling a used fixed asset: VAT and tax-invoice duty for a VAT-registered company; depreciation rules (ม.65 ทวิ(2), rate caps) and first-month proration | §6.5 G4 | B4 | open |
| R-17 | May a tax invoice be dated earlier than the day it is issued? Back-dating / late-issue rules and consequences; relation to the tax point | §6.3 | B1 | open |
| R-18 | Current RD Prep "Format กลาง" layouts for ภ.ง.ด.3, ภ.ง.ด.53, ภ.พ.30 and the SSO e-Service upload format (สปส.1-10) | §6.7 | B4 | open |
| R-19 | Payments abroad (ม.70): ภ.ง.ด.54 rates, treaty relief, gross-up; interaction with ภ.พ.36 | §6.2 I7 | B3 | open |
| R-20 | Current VAT rate, the decree that sets it and its expiry; how rate changes are announced (for effective-dated tax tables) | §6.6 | B2 | open |

Batches: **B1** VAT documents (R-02, R-03, R-08, R-09, R-17) · **B2** VAT returns (R-01, R-05, R-07, R-10, R-12, R-20)
· **B3** WHT and payroll (R-06, R-13, R-19) · **B4** accounting, CIT and formats (R-04, R-11, R-14, R-15, R-16, R-18).
```

- [ ] **Step 2: Write the shared prompt**

```markdown
# Research prompt (identical for Claude, Codex and Gemini)

You are researching Thai tax and accounting law for the specification of an accounting system used by Thai SMEs
(VAT-registered and non-registered companies). Answer as of 2026-10-14.

Answer each rule below separately, with these sections:
1. **Answer** — the rule in plain terms, with conditions and exceptions.
2. **Legal basis** — for each source: document name in Thai, section/clause, issuing body, date and effective date,
   URL. Quote at most one short phrase (≤ 15 words) per source, only when wording matters.
3. **Amendments** — amendments from 2020 to 2026 and whether they change the answer.
4. **Software implications** — what the system must enforce: inputs, calculations, validations, dates.
5. **Confidence** — High / Medium / Low, and what would change your answer.
6. **Open points** — what the sources leave undecided.

Rules:
- Primary sources decide: ประมวลรัษฎากร, พระราชกฤษฎีกา, กฎกระทรวง, ประกาศ/คำสั่งกรมสรรพากร, ข้อหารือกรมสรรพากร,
  พ.ร.บ.การบัญชี พ.ศ. 2543, ประกาศกรมพัฒนาธุรกิจการค้า, กฎหมายประกันสังคม. Blogs and firm articles may only lead you
  to primary sources.
- Never invent a section number. If you cannot find the primary text, say so and lower your confidence.
- Write in English; keep Thai legal terms in Thai.

## Rules for this batch
{RULES}  ← paste the rows of this batch from docs/research/tax/README.md, one per line: "R-NN — question"
```

- [x] **Step 3: Commit** — 2026-12-10, this commit.

```bash
git add docs/research/tax/README.md docs/research/tax/PROMPT.md
git commit -m "docs(research): tax research register R-01..R-20 and shared prompt"
```

---

### Tasks 2–5: Research batches B1, B2, B3, B4 (one task per batch, same procedure)

Run each batch as its own task, in order B1 → B2 → B3 → B4. The procedure is identical; only `{BATCH}` and the
rules change.

**Files (per batch):**
- Create: `docs/research/tax/raw/{BATCH}/claude.md`, `.../codex.md`, `.../gemini.md` (raw outputs, kept for audit)
- Create: `docs/research/tax/R-NN-<slug>.md` for every rule of the batch
- Modify: `docs/research/tax/README.md` (status column)

**Interfaces:**
- Consumes: `PROMPT.md`, the register rows of the batch.
- Produces: one note per rule with status `Consensus` or `Disagree → Ham`; Task 6 reads every `Disagree`.

- [ ] **Step 1: Build the batch prompt**

Copy `PROMPT.md`, replace `{RULES}` with the batch's rows. Save it as `docs/research/tax/raw/{BATCH}/prompt.md`.

- [ ] **Step 2: Dispatch the three runs in parallel (independent)**

| Run | Agent | Instruction beyond the prompt | Output |
|---|---|---|---|
| Claude | `general-purpose`, model `sonnet` | "Use WebSearch and WebFetch. Write only `docs/research/tax/raw/{BATCH}/claude.md`. No other writes, no test runs." | `claude.md` |
| Codex | `codex:codex-rescue` | "Research task, web search enabled (`--search`). Write the answer to `codex-out/{BATCH}.md` only (pass `--write`)." Then copy to `raw/{BATCH}/codex.md`. | `codex.md` |
| Gemini | **Ham, in the Gemini app (Gemini 4 Argon)** — not `agy-runner`: Argon is not enabled in AGY (Ham, 2026-10-14) | The orchestrator tells Ham the path of `prompt.md`; Ham runs it in the Gemini app and pastes the answer back; the orchestrator saves it verbatim to `raw/{BATCH}/gemini.md`. | `gemini.md` |

Each run receives only `prompt.md`. Expected: three files, each with a section per rule. While waiting for Ham's
Gemini answer, the Claude and Codex runs proceed; consolidation (Step 3) starts only when all three files exist.

- [ ] **Step 3: Consolidate (fresh agent)**

Dispatch `general-purpose`, model `opus`, with: "Read `raw/{BATCH}/claude.md`, `codex.md`, `gemini.md`. For each rule
write `docs/research/tax/R-NN-<slug>.md` from `_TEMPLATE.md`. Fill the verdicts table from the three files. Mark
Agreement **Agree** only if rate, conditions, timing and legal basis all match; any difference is **Partial** or
**Disagree**. For every rule open at least one cited primary source with WebFetch and record what it says (section,
≤ 15-word quote, URL) under 'Primary-source spot check'; if the citation is wrong, say so. Never average answers.
Write only those note files."

- [ ] **Step 4: Verify the notes**

```bash
ls docs/research/tax/R-*.md | wc -l          # expected: running total of researched rules
grep -L "Primary-source spot check" docs/research/tax/R-*.md   # expected: no output
node -e "const fs=require('fs');for(const f of fs.readdirSync('docs/research/tax').filter(n=>n.startsWith('R-'))){const s=fs.readFileSync('docs/research/tax/'+f,'utf8');const b=[...s.matchAll(/[\u0980-\u09FF]/g)].length;if(b)console.log(f,'bengali',b)}"
```
Expected: no file without a spot check; no Bengali glyphs.

- [ ] **Step 5: Update the register and commit**

Set each rule's status to `Consensus` or `Disagree → Ham`.

```bash
git add docs/research/tax
git commit -m "docs(research): batch {BATCH} tri-model research notes"
```

---

### Task 6: Ham rulings on disagreements

**Files:**
- Modify: every `docs/research/tax/R-NN-*.md` with status `Disagree → Ham` or `Partial`
- Create (only when a ruling changes SP0): `docs/adr/0002-<slug>.md` (ADR-0001 is reserved for the SP1 rendering
  decision)

- [x] **Step 1: Prepare one decision list for Ham** (44eb294, `docs/research/tax/DECISIONS.md`)

For each open rule: the question, each model's answer in one line, the primary source that the spot check found,
and the consolidator's recommendation. Present them together with AskUserQuestion (one question per rule, options =
the competing answers + "research more").

- [~] **Step 2: Record each ruling** (rounds 1–2 of 2026-12-08 recorded, 28d7e4f..3f5924a; Rev 3 reconciliation
  cf5f8c6; round 3 (items 1 / ผ.4, 3, 75; ADR-0014) recorded 2026-12-09; still open: the pending-evidence rows)

Fill "Outcome" with the ruling, date and reason; set status `Ham ruling`. "Research more" → re-run that rule alone
through Tasks 2–5 Steps 2–4 with the specific doubt added to the prompt.

- [x] **Step 3: ADR for spec-changing rulings, then commit** (ADR-0009..0013: 586c885, b6fb756, 3f5924a)

```bash
git add docs/research/tax docs/adr
git commit -m "docs(research): record Ham rulings on disputed tax rules"
```

---

### Task 7: Golden scenario catalogue

**Files:**
- Create: `fixtures/golden/scenarios.json`, `fixtures/golden/README.md`

**Interfaces:**
- Consumes: `frontend/src/mocks/fixtures/companies.json` — created by SP1ab Task 2 Step 7 (run that step first if
  the file is absent); the golden runs use the same two fictional companies as the mockup.
- Produces: scenario ids S-01…S-18 consumed by Tasks 8–10 and, later, by TEAS 2 backend tests.

- [x] **Step 1: Write `fixtures/golden/scenarios.json`** (ed07835: 43 scenarios, S-01..S-18 from this plan plus
  S-19..S-34 from the vectors, rulings and ADR-0009..0013; follow-ups 41339ff and the capture plan of 2026-12-09)

```json
{
  "version": 1,
  "companies": "frontend/src/mocks/fixtures/companies.json",
  "parties": {
    "C-001": { "kind": "customer", "name": "บริษัท นาวาพาณิชย์ จำกัด", "taxId": "0105568024684", "branchCode": "00000", "vatRegistered": true, "type": "juristic" },
    "C-002": { "kind": "customer", "name": "นายสมชาย ใจดี", "taxId": "3100600123450", "vatRegistered": false, "type": "individual" },
    "C-003": { "kind": "customer", "name": "Pacific Bay Trading Pte. Ltd.", "foreign": true, "vatRegistered": false, "type": "juristic" },
    "V-001": { "kind": "vendor", "name": "บริษัท ศิลาเครื่องเขียน จำกัด", "taxId": "0105567011228", "branchCode": "00000", "vatRegistered": true, "type": "juristic" },
    "V-002": { "kind": "vendor", "name": "นางสาวมาลี ศรีสุข", "taxId": "1102003456781", "vatRegistered": false, "type": "individual" },
    "V-003": { "kind": "vendor", "name": "บริษัท ชลธีขนส่ง จำกัด", "taxId": "0105566033449", "branchCode": "00000", "vatRegistered": true, "type": "juristic" },
    "V-004": { "kind": "vendor", "name": "CloudNine Software Inc.", "foreign": true, "vatRegistered": false, "type": "juristic", "country": "US" },
    "V-005": { "kind": "vendor", "name": "ร้านป้าแดงอาหาร", "taxId": "3601000555665", "vatRegistered": false, "type": "individual" },
    "E-001": { "kind": "employee", "name": "นายวีระ ทองดี", "taxId": "1100500222336", "monthlySalary": "45000.00", "hiredDay": 1 },
    "E-002": { "kind": "employee", "name": "นางสาวพิมพ์ใจ แสงทอง", "taxId": "1201100778892", "monthlySalary": "15000.00", "hiredDay": 2 }
  },
  "scenarios": [
    { "id": "S-01", "company": "vat", "title": "TI, 1 line, standard 7%, exclusive",
      "steps": [{ "op": "create-and-post", "doc": "tax-invoice", "party": "C-001", "lines": [{ "desc": "ออกแบบอัตลักษณ์องค์กร", "qty": "1", "unitPrice": "60000.00", "tax": "standard" }] }],
      "capture": ["journal", "output-vat-register"] },
    { "id": "S-02", "company": "vat", "title": "TI, mixed standard / zero-rated / exempt lines",
      "steps": [{ "op": "create-and-post", "doc": "tax-invoice", "party": "C-003", "lines": [
        { "desc": "งานออกแบบส่งออก", "qty": "1", "unitPrice": "25000.00", "tax": "zero" },
        { "desc": "หนังสือคู่มือแบรนด์", "qty": "10", "unitPrice": "350.00", "tax": "exempt" },
        { "desc": "ค่าที่ปรึกษา", "qty": "2", "unitPrice": "7500.00", "tax": "standard" }] }],
      "capture": ["journal", "output-vat-register"] },
    { "id": "S-03", "company": "vat", "title": "TI rounding edges: half-satang, thirds, line discount",
      "steps": [{ "op": "create-and-post", "doc": "tax-invoice", "party": "C-001", "lines": [
        { "desc": "สติกเกอร์", "qty": "3", "unitPrice": "0.15", "tax": "standard" },
        { "desc": "งานแบ่งสามงวด", "qty": "1", "unitPrice": "33.33", "tax": "standard" },
        { "desc": "แฟ้มเอกสาร", "qty": "7", "unitPrice": "12.35", "discountPct": "12.5", "tax": "standard" }] }],
      "capture": ["journal", "document-totals"] },
    { "id": "S-04", "company": "vat", "title": "TI, VAT-inclusive pricing",
      "steps": [{ "op": "create-and-post", "doc": "tax-invoice", "party": "C-002", "priceIncludesVat": true, "lines": [{ "desc": "ชุดโปสเตอร์", "qty": "1", "unitPrice": "100.00", "tax": "standard" }] }],
      "capture": ["journal", "document-totals"] },
    { "id": "S-05", "company": "vat", "title": "Receipt for S-01 with customer WHT 3%",
      "steps": [{ "op": "receipt-for", "of": "S-01", "whtPct": "3" }],
      "capture": ["journal", "wht-receivable-register"] },
    { "id": "S-06", "company": "vat", "title": "Cancel and reissue a TI (same total)",
      "steps": [{ "op": "create-and-post", "doc": "tax-invoice", "party": "C-001", "lines": [{ "desc": "พิมพ์แผ่นพับ", "qty": "500", "unitPrice": "8.00", "tax": "standard" }] },
                { "op": "cancel-and-reissue", "reason": "แก้ชื่อผู้ซื้อ" }],
      "capture": ["journal", "output-vat-register"] },
    { "id": "S-07", "company": "vat", "title": "Credit note against S-02 (partial)",
      "steps": [{ "op": "credit-note", "of": "S-02", "amount": "5000.00", "reason": "ลดราคาเนื่องจากงานล่าช้า" }],
      "capture": ["journal", "output-vat-register"] },
    { "id": "S-08", "company": "vat", "title": "Vendor invoice (recoverable VAT) + PV, WHT 1% deduct",
      "steps": [{ "op": "vendor-invoice-and-post", "party": "V-003", "lines": [{ "desc": "ค่าขนส่ง", "amount": "20000.00", "vatPct": "7", "recoverable": true }] },
                { "op": "payment-voucher-for", "of": "previous", "whtType": "transport-1", "mode": "deduct" }],
      "capture": ["journal", "input-vat-register", "wht-certificate"] },
    { "id": "S-09", "company": "vat", "title": "PV to an individual, WHT 3%, gross-up once",
      "steps": [{ "op": "payment-voucher", "party": "V-002", "lines": [{ "desc": "ค่าจ้างออกแบบภาพประกอบ", "amount": "10000.00" }], "whtType": "service-3", "mode": "gross-up-once" }],
      "capture": ["journal", "wht-certificate"] },
    { "id": "S-10", "company": "vat", "title": "PV to an individual, WHT 3%, gross-up every time",
      "steps": [{ "op": "payment-voucher", "party": "V-002", "lines": [{ "desc": "ค่าจ้างถ่ายภาพ", "amount": "8000.00" }], "whtType": "service-3", "mode": "gross-up-forever" }],
      "capture": ["journal", "wht-certificate"] },
    { "id": "S-11", "company": "vat", "title": "Foreign software service: ภ.ง.ด.54 + ภ.พ.36",
      "steps": [{ "op": "vendor-invoice-and-post", "party": "V-004", "lines": [{ "desc": "Design software subscription", "amount": "12000.00", "vatPct": "0", "recoverable": false }] },
                { "op": "payment-voucher-for", "of": "previous", "whtType": "foreign-royalty-15", "mode": "deduct", "reverseCharge": true }],
      "capture": ["journal", "wht-certificate", "pp36"] },
    { "id": "S-12", "company": "vat", "title": "Non-VAT vendor + forbidden input VAT (entertainment)",
      "steps": [{ "op": "vendor-invoice-and-post", "party": "V-005", "lines": [{ "desc": "ค่ารับรองลูกค้า", "amount": "3210.00", "vatPct": "0", "recoverable": false }] }],
      "capture": ["journal", "input-vat-register"] },
    { "id": "S-13", "company": "nonvat", "title": "Invoice (accrual) + receipt",
      "steps": [{ "op": "billing-note-issue", "party": "C-002", "lines": [{ "desc": "ข้าวกล่องจัดเลี้ยง", "qty": "120", "unitPrice": "65.00" }] },
                { "op": "receipt-for", "of": "previous" }],
      "capture": ["journal"] },
    { "id": "S-14", "company": "nonvat", "title": "Standalone receipt (TEAS 1 cash-basis path, G1 delta)",
      "steps": [{ "op": "standalone-receipt", "party": "C-002", "delivered": true, "lines": [{ "desc": "ขนมไทยชุดของฝาก", "qty": "40", "unitPrice": "120.00" }] }],
      "capture": ["journal"], "teas2Delta": "G1 (TEAS 2 has no cash-basis path); HQ-T10-1 (Ham 2026-12-10): a receipt with goods lines for goods already delivered (delivered: true) is a cash sale, revenue at the receipt date; money received in advance uses the deposit document, not a receipt" },
    { "id": "S-15", "company": "vat", "title": "Payroll month: full month + mid-month hire",
      "steps": [{ "op": "payroll-run", "employees": ["E-001", "E-002"] }],
      "capture": ["journal", "pnd1", "sso"] },
    { "id": "S-16", "company": "vat", "title": "Fixed asset: buy, depreciate the run month, dispose",
      "steps": [{ "op": "asset-acquire", "party": "V-001", "desc": "เครื่องพิมพ์ดิจิทัล", "cost": "180000.00", "lifeYears": 5, "acquireDay": 10 },
                { "op": "depreciation-run", "months": 1 },
                { "op": "asset-dispose", "price": "150000.00" }],
      "capture": ["journal"], "teas2Delta": "G4: the sale issues a TI with output VAT; TEAS 1 posts only in the current Bangkok month (period.closed for 2027-01, PeriodCloseService.IsOpenAsync), so the capture covers the run month only; TEAS 2 expects the same steps, and depreciation in the period of sale is item 74 (held)" },
    { "id": "S-17", "company": "vat", "title": "Month returns over S-01..S-12",
      "steps": [{ "op": "preview-filings", "forms": ["pnd30", "pnd3", "pnd53", "pnd54", "pp36"] }],
      "capture": ["pnd30", "pnd3", "pnd53", "pnd54", "pp36"], "teas2Delta": "G2: ภ.พ.36 VAT appears as input VAT" },
    { "id": "S-18", "company": "vat", "title": "Expense claim with forbidden input VAT",
      "steps": [{ "op": "expense-claim-pay", "employee": "E-001", "lines": [{ "desc": "ค่ารับรองลูกค้า", "amount": "1070.00", "vatPct": "7", "recoverable": false }] }],
      "capture": ["journal"] }
  ]
}
```

- [x] **Step 2: Write `fixtures/golden/README.md`** (ed07835, with the scenario map and notes for Tasks 8–9)

```markdown
# Golden fixtures

`scenarios.json` defines the scenarios; `teas1/S-NN.json` holds TEAS 1 v2.5.0 outputs captured by
`tools/golden-capture`. TEAS 2 tests must reproduce them exactly, except where a scenario carries `teas2Delta` or a
research note (`docs/research/tax/R-NN-*.md`) changes the expected value — those expectations live in
`teas2-expected/S-NN.json`. Dates are relative (`D+0` = the run day) and document numbers are series placeholders
(`{TI}#1`), so re-runs produce identical files.
```

- [x] **Step 3: Validate checksums and commit** (`TINs ok 43 scenarios`; `companies.json` is not yet on this branch:
  it is on main and feat/sp1ab, see the SDD ledger; dated note 2026-12-09: copied from main in 4671c9d)

```bash
node -e "
const s=require('./fixtures/golden/scenarios.json');
const ok=t=>{const d=t.split('').map(Number);const sum=d.slice(0,12).reduce((a,x,i)=>a+x*(13-i),0);return (11-sum%11)%10===d[12];};
for(const [k,p] of Object.entries(s.parties)) if(p.taxId&&!ok(p.taxId)) {console.error('bad TIN',k);process.exit(1);}
console.log('TINs ok', s.scenarios.length, 'scenarios');"
git add fixtures/golden/scenarios.json fixtures/golden/README.md
git commit -m "test(golden): scenario catalogue S-01..S-18"
```
Expected: `TINs ok 18 scenarios`.

---

### Task 8: Golden capture tool

**Files:**
- Create: `tools/golden-capture/normalize.mjs`, `tools/golden-capture/normalize.test.mjs`
- Create: `tools/golden-capture/teas1-client.mjs`, `tools/golden-capture/endpoints.mjs`,
  `tools/golden-capture/scenarios.mjs`, `tools/golden-capture/run.mjs`

**Interfaces:**
- Produces: `normalize(output, ctx) → object` (pure); `run.mjs` CLI:
  `node tools/golden-capture/run.mjs --base http://localhost:5080 --only S-01,S-02` writing
  `fixtures/golden/teas1/S-NN.json` and `fixtures/golden/teas1/pdf/*.pdf`.
- Consumes: `TEAS1_ADMIN_USER`, `TEAS1_ADMIN_PASSWORD`, loaded from the gitignored `tools/golden-capture/.env.local`
  (b8cf101; generated test values, never printed, never committed).

**Order (2026-12-09):** Task 8 Steps 1–4 → Task 9 Steps 1–3 → Task 8 Steps 5–7 → Task 9 Steps 4–5. Step 5 checks each
route with an authenticated call, so it needs a booted TEAS 1 with an admin. Capture set (2026-12-09,
`fixtures/golden/README.md`): S-01…S-18 except S-11, plus S-20; S-11 still runs in TEAS 1, in the in-full mode TEAS 1
forces, only so that S-17's month totals are complete, and no `teas1/S-11.json` is written. The runner creates only
the parties of the scenarios it runs.

- [x] **Step 1: Write the failing normaliser test** (58cb33b)

```js
// tools/golden-capture/normalize.test.mjs
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { normalize } from './normalize.mjs';

const ctx = { runDate: '2026-10-14', series: new Map() };

test('dates become offsets from the run day', () => {
  assert.deepEqual(normalize({ docDate: '2026-10-14', dueDate: '2026-11-13' }, ctx),
    { docDate: 'D+0', dueDate: 'D+30' });
});

test('document numbers become per-prefix placeholders, stable across calls', () => {
  const c = { runDate: '2026-10-14', series: new Map() };
  const out = normalize({ a: '10-2026-TI-0007', b: '10-2026-TI-0008', c: '10-2026-TI-0007', d: '10-2026-RC-0002' }, c);
  assert.deepEqual(out, { a: '{TI}#1', b: '{TI}#2', c: '{TI}#1', d: '{RC}#1' });
});

test('ids, timestamps and versions are dropped; money strings are kept', () => {
  const out = normalize({ id: 991, companyId: 3, createdAt: '2026-10-14T09:01:02+07:00', version: 4, amount: '64200.00' }, ctx);
  assert.deepEqual(out, { amount: '64200.00' });
});

test('arrays are normalised element-wise and keep order', () => {
  const out = normalize({ lines: [{ id: 1, debit: '64200.00' }, { id: 2, credit: '60000.00' }] }, ctx);
  assert.deepEqual(out, { lines: [{ debit: '64200.00' }, { credit: '60000.00' }] });
});
```

- [x] **Step 2: Run it to verify it fails** (58cb33b)

Run: `node --test tools/golden-capture/normalize.test.mjs`
Expected: FAIL — module not found.

- [x] **Step 3: Implement the normaliser** (58cb33b)

```js
// tools/golden-capture/normalize.mjs
const DROP = new Set(['id', 'companyId', 'createdAt', 'updatedAt', 'postedAt', 'version', 'rowVersion', 'traceId', 'createdBy', 'updatedBy']);
const DATE = /^\d{4}-\d{2}-\d{2}$/;
const DOCNO = /^\d{2}-\d{4}-([A-Z]{2,5})(?:-[A-Z0-9-]+)?-\d{4,6}$/;

const dayDiff = (a, b) => Math.round((Date.parse(b) - Date.parse(a)) / 86400000);

function normValue(v, ctx) {
  if (typeof v !== 'string') return v;
  if (DATE.test(v)) { const d = dayDiff(ctx.runDate, v); return `D${d >= 0 ? '+' : ''}${d}`; }
  const m = v.match(DOCNO);
  if (m) {
    const prefix = m[1];
    if (!ctx.series.has(v)) {
      const n = [...ctx.series.values()].filter((x) => x.startsWith(`{${prefix}}#`)).length + 1;
      ctx.series.set(v, `{${prefix}}#${n}`);
    }
    return ctx.series.get(v);
  }
  return v;
}

export function normalize(value, ctx) {
  if (Array.isArray(value)) return value.map((x) => normalize(x, ctx));
  if (value && typeof value === 'object') {
    const out = {};
    for (const [k, v] of Object.entries(value)) {
      if (DROP.has(k) || k.endsWith('Id') && typeof v === 'number') continue;
      out[k] = normalize(v, ctx);
    }
    return out;
  }
  return normValue(value, ctx);
}
```

- [x] **Step 4: Run the tests** (58cb33b, b8cf101)

Run: `node --test tools/golden-capture/normalize.test.mjs`
Expected: 4 pass.

- [x] **Step 5: Map the TEAS 1 endpoints** (live authenticated GETs answered as mapped on 2026-12-10, non-VAT pnd30 pdf 422 as expected; 58cb33b: routes mapped from the TEAS 1 source; the authenticated GET
  checks wait for Task 9 Steps 1–3)

Write `tools/golden-capture/endpoints.mjs` exporting one object `E` with every route the runner needs. Fill it from
`Y:\ClaudePlayground\TEAS-Project\backend\src\Accounting.Api\Endpoints\*.cs` and `docs\api\openapi.yaml`. Known
groups: `/auth`, `/companies`, `/customers`, `/vendors`, `/products`, `/employees`, `/tax-invoices`
(`POST /tax-invoices`, `POST /tax-invoices/{id}/post`, `GET /tax-invoices/{id}`), `/receipts`
(`POST /receipts`, `POST /receipts/{id}/post`), `/billing-notes`, `/tax-adjustment-notes`, `/vendor-invoices`,
`/payment-vouchers`, `/wht-certificates`, `/expense-claims`, `/fixed-assets`, `/depreciation-runs`,
`/payroll/runs`, `/journals`, `/reports` (`/reports/output-vat-register`, `/reports/input-vat-register`),
`/tax-filings` (`POST /tax-filings/pnd30|pnd3|pnd53|pnd54|pnd36` preview, `GET /tax-filings/{form}/pdf`),
`/wht-receivable-register`. Verify each GET route with one authenticated call and record the HTTP status in a comment
next to it.

- [x] **Step 6: Write the client, scenario runners and CLI** (live run 2026-12-10, no tool change; 58cb33b, b8cf101: written and unit-tested; the live
  run waits for the capture day: Task 9 Steps 1–3 passed as a smoke test on 2026-12-09, and Steps 5–7 run from
  10 December. Dated note 2026-12-09: each output file is normalised with its own series, so placeholders restart per
  file, not one shared `ctx` as written below; `companies.json` was copied from main the same day, 4671c9d)

- `teas1-client.mjs`: `login(base, user, password) → token`; `call(method, path, body?) → json` with
  `Authorization: Bearer`, `Idempotency-Key: crypto.randomUUID()` on POST, throws with status + problem body on ≥ 400.
- `scenarios.mjs`: one async function per `op` in `scenarios.json` (`create-and-post`, `receipt-for`,
  `cancel-and-reissue`, `credit-note`, `vendor-invoice-and-post`, `payment-voucher-for`, `payment-voucher`,
  `billing-note-issue`, `standalone-receipt`, `payroll-run`, `asset-acquire`, `depreciation-run`, `asset-dispose`,
  `preview-filings`, `expense-claim-pay`), each returning the created document ids so later steps (`"of": "S-01"`,
  `"of": "previous"`) can refer to them.
- `run.mjs`: parse args, read `frontend/src/mocks/fixtures/companies.json` + `scenarios.json`, create both
  companies and all parties
  through the API (onboarding / company endpoints, never SQL), run scenarios in order, collect each `capture` item
  (journal lines of the scenario's documents, register rows, filing preview payloads, certificate data), normalise
  with one shared `ctx`, write `fixtures/golden/teas1/S-NN.json` as
  `{ "scenario": "S-NN", "teas1": { "version": "<from /system/info>", "commit": "712db15" }, "outputs": { ... } }`,
  and save RD PDFs (`pnd30`, `pnd3`, `pnd53`, `pp36`, WT certificate, payslip) to `fixtures/golden/teas1/pdf/`.

- [x] **Step 7: Commit** (tool already in 58cb33b, b8cf101; unchanged by the live run, nothing new to commit)

```bash
git add tools/golden-capture
git commit -m "test(golden): TEAS 1 capture tool with normaliser"
```

---

### Task 9: Boot a clean TEAS 1 locally and capture

**Files:**
- Create: `fixtures/golden/teas1/S-01.json` … `S-18.json` without `S-11.json`, plus `S-20.json` (capture set,
  Task 8), `fixtures/golden/teas1/pdf/*.pdf`

- [x] **Step 1: Create an empty database** (2026-12-10: final pair `teas_golden_run4`, `teas_golden_run5`; smoke test passed 2026-12-09 on `teas_golden`; repeat on the capture day)

Changed 2026-12-09 (Ham supplies no Postgres passwords): the capture runs on its own disposable PostgreSQL 18
cluster, not the existing one on port 5432. Data directory `Y:\ClaudePlayground\_scratch\teas1-golden\pg18-5433`
(outside every repo and the TEAS 1 tree), listening on 127.0.0.1:5433 only, scram-sha-256, superuser `golden_su`.
The app role `accounting` is LOGIN CREATEDB NOSUPERUSER NOBYPASSRLS (TEAS 1's production role shape, so RLS applies)
and owns the database. The generated passwords and the settings live only in the gitignored
`tools/golden-capture/.env.local` (`TEAS1_PG_HOST`, `TEAS1_PG_PORT`, `TEAS1_PG_DATA`, `TEAS1_PG_SU_USER`,
`TEAS1_PG_SU_PASSWORD`, `TEAS1_DB_NAME`, `TEAS1_DB_USER`, `TEAS1_DB_PASSWORD`, `TEAS1_INSTANCE_SECRETS`); never
print them. Created once on 2026-12-09: `initdb -A scram-sha-256 -E UTF8 --locale=C` with the superuser password
read from a temporary file (deleted after), `listen_addresses = '127.0.0.1'` and `port = 5433` appended to
`postgresql.conf`, then the role. Each capture run gets a new database: `teas_golden` holds the smoke test's admin
and is not reused.

```bash
set -a; . tools/golden-capture/.env.local; set +a   # Git Bash, from the T2-spr worktree; values are never echoed
PG="/s/Program Files/PostgreSQL/18/bin"
"$PG/pg_ctl.exe" -D "$TEAS1_PG_DATA" -l "$TEAS1_PG_DATA/../pg.log" -w start
DB=teas_golden_run1   # teas_golden_run2 for the second run
echo "CREATE DATABASE $DB OWNER $TEAS1_DB_USER;" | PGPASSWORD="$TEAS1_PG_SU_PASSWORD" "$PG/psql.exe" \
  -h "$TEAS1_PG_HOST" -p "$TEAS1_PG_PORT" -U "$TEAS1_PG_SU_USER" -d postgres -w -v ON_ERROR_STOP=1
```
Expected: `CREATE DATABASE`. Never reuse a populated database.

- [x] **Step 2: Boot TEAS 1 against it** (2026-12-10 with `instance-run4`, `instance-run5`; smoke test passed 2026-12-09 at 712db15)

Read `Y:\ClaudePlayground\TEAS-Project\README.md` §การติดตั้ง and `troubles-wiki.md` (grep `boot`, `seed`, `onboard`,
`SeedDemoData`, `role`) first. A known trap: TEAS 1 must create its role templates and permissions on the **first**
boot of an **empty** database — get the flags wrong and nobody can log in. Confirm from the wiki which settings
create the role templates without demo companies, and set them below (the values shown are the starting guess):

```bash
# same shell as Step 1 (.env.local loaded, DB set); a new secrets file per run (Step 4), outside the TEAS 1 tree
# Database__SeedDemoData = config key Database:SeedDemoData (default already false)
SECRETS="${TEAS1_INSTANCE_SECRETS%/*}-${DB##*_}/appsettings.Secrets.json"; mkdir -p "${SECRETS%/*}"
cd /y/ClaudePlayground/TEAS-Project/backend
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5080 Database__SeedDemoData=false \
InstanceSecrets__Path="$SECRETS" \
ConnectionStrings__Postgres="Host=$TEAS1_PG_HOST;Port=$TEAS1_PG_PORT;Database=$DB;Username=$TEAS1_DB_USER;Password=$TEAS1_DB_PASSWORD;Include Error Detail=true" \
dotnet run --project src/Accounting.Api -p:NuGetAudit=false
```
Run it in the background; poll `http://localhost:5080/health` until 200. Expected: migrations and bootstrap scripts
applied once, no demo companies. Smoke test 2026-12-09: health 200 after about 40 s; one `fail:` line for
`SELECT … FROM sys.__ef_migrations` on the empty database (the history table does not exist yet; expected); 20
`Skip DEMO … SeedDemoData=false` lines. Dated notes 2026-12-09:
- At 712db15 the build fails with NU1902 / NU1903 (known vulnerabilities in System.Security.Cryptography.Pkcs and
  .Xml, warnings as errors). `-p:NuGetAudit=false` skips the audit for this local loopback build only; no TEAS 1 file
  changes.
- `InstanceSecrets__Path` only moves where `POST /system/setup/instance-keys` writes: `Program.cs:37-38` still reads
  `appsettings.Secrets.json` from the content root, so the written MFA key and token lifetime are not read back.
  Harmless here: the admin has no MFA, and the Development `Jwt:AccessTokenMinutes` is already 60.
- `GET /system/info` reports version `2.4.1-alpha.0.4` at 712db15, whose release commit says backend 2.5.0: name the
  capture by the commit (the runner records `TEAS1_COMMIT` = 712db15).

- [x] **Step 3: Create the super-admin through onboarding** (2026-12-10 via `run.mjs --onboard`; smoke test passed 2026-12-09)

Use the onboarding endpoint (per README: a clean install starts in the onboarding wizard). Store the chosen
credentials in the gitignored `tools/golden-capture/.env.local` (`TEAS1_ADMIN_USER`, `TEAS1_ADMIN_PASSWORD`; dated
note 2026-12-09, replacing "the shell env only": not in chat, a commit or Ham's user environment). TEAS 1's API onboarding is
`BootstrapAdminEndpoints` (super-admin with no company, then the create-company step) and `InstanceSetupEndpoints`
(MFA AES key, access-token lifetime); never SQL. The credentials are generated test values: never print them and never
write them into a committed file. Smoke test 2026-12-09, through the API only: `GET /system/setup/status` →
`needs_setup: true`, bootstrap-admin, login, instance-keys, `GET /system/info` 200, then `needs_setup: false`. On the
capture day `run.mjs --onboard` does the same on each new database (it refuses one that already has users).

- [x] **Step 4: Run the capture twice and compare** (2026-12-10: run4 vs run5 `diff -r --exclude=pdf` empty; 18 files S-01..S-10, S-12..S-18, S-20 + 13 pdf; run1 stopped at S-16 month 2, see the dated note below; S-17 holds one free-text absolute date, "Last day of filing: 2027-01-15", which the normaliser leaves as is)

```bash
node tools/golden-capture/run.mjs --base http://localhost:5080 --onboard
cp -r fixtures/golden/teas1 "$SCRATCH/run1"
# stop TEAS 1, then Steps 1–2 with DB=teas_golden_run2 (a new database and a new secrets file), then:
node tools/golden-capture/run.mjs --base http://localhost:5080 --onboard
diff -r "$SCRATCH/run1" fixtures/golden/teas1 --exclude=pdf
```
Expected: no differences (Review Focus 4). Any difference = a normaliser gap → fix in Task 8 and re-run.
Dated note 2026-12-09: onboarding against a secrets file that already holds an MFA key fails with 409
`already_configured` (`InstanceSetupEndpoints.cs:134-143`), so the second run needs a new secrets file as well as a
new database; dropping only the database is not enough.

Capture day (2026-12-09): TEAS 1 refuses a payment voucher not dated Bangkok today
(`PaymentVoucherDtos.cs:102-104`), so a back-dated November 2026 capture is not possible. Run on day 10 or later of
the run month (Bangkok): E-002 is hired on day 2 at a salary of 15,000 (S-15, amended 2026-12-09 from day 16 and 30,000) and S-16's asset is acquired
on day 10, while the payroll and the disposal fall on the run day. Both runs on the same Bangkok day without
crossing midnight (dates are normalised as offsets from the run day); record the capture date in the Step 5 commit
message.
Dated note 2026-12-10: S-16 depreciates the run month only. TEAS 1 refuses a posting to a month with no period row unless it is the current Bangkok month (`PeriodCloseService.cs` `IsOpenAsync`; the depreciation run posts on the month's last day, `FixedAssetService.cs:306-308`), so month 2 (2027-01) answers 422 `period.closed`; TEAS 2 expects the same steps (2026-12-10: no run after the sale; depreciation in the period of sale is item 74, held).

- [x] **Step 5: Stop TEAS 1 and the cluster, and commit** (2026-12-10: TEAS 1 and the cluster stopped, data dir kept; DBs run1–run5 remain in it)

```bash
"$PG/pg_ctl.exe" -D "$TEAS1_PG_DATA" -m fast -w stop   # keep the data directory until Sana says to delete it
git add fixtures/golden/teas1
git commit -m "test(golden): capture TEAS 1 v2.5.0 outputs for S-01..S-18"
```
Dated note 2026-12-09: name TEAS 1 by its commit (712db15) and the capture date in the message; the instance reports
version 2.4.1-alpha.0.4 (Step 2), and the capture set is S-01..S-18 without S-11, plus S-20.

---

### Task 10: TEAS 2 expected values (deltas)

**Files:**
- Create: `fixtures/golden/teas2-expected/S-NN.json` for every scenario whose expected TEAS 2 output differs
  (at least S-14, S-16, S-17; plus any scenario a research note changes)

- [x] **Step 1: List the deltas** — 2026-12-10: 33 files in `fixtures/golden/teas2-expected/` (deltas S-03, S-06, S-07, S-14..S-17, S-20; computed S-11, S-19..S-34), every value with a formula and a source (`derivations`), open points `held` (pending-evidence items 54 / 74, SP4.x spec points, Ham questions HQ-T10-1..4). Rules in `fixtures/golden/README.md` "Notes for Task 10" (run model, held, interim layout).

For each scenario with `teas2Delta`, and for each research note whose "Implementation consequences" names a
scenario, write the TEAS 2 expected output in the same shape as the TEAS 1 file, with a `"because"` field citing
`G1`–`G4` or `R-NN`.

- [x] **Step 2: Review with a fresh agent** — 2026-12-10: three fresh `opus-reviewer` rounds (REJECT 12 / 9 / 11 blocking), each finding verified and fixed; the round-3 reviewer confirmed its findings closed. Gate: `t10check` 33 files, 62 entries, Dr = Cr, derivations recompute; only S-14 (held whole for HQ-T10-1).
  Follow-up 2026-12-10 (Ham rulings, `HAM-RULINGS-2026-12.md` §10): HQ-T10-1 / 3 / 4 answered and applied (S-14 asserted
  as a cash sale; S-25 / S-25b in January 2026 with E-005; S-22 PIT asserted; `sme` on every CIT scenario, S-31b
  75,000 / 15,000); HQ-T10-2 stays open as accountant question ข้อ 84. Reviewed (warm round-3 reviewer, APPROVE);
  `t10check` problems 0.

Dispatch `opus-reviewer`: "Check every file in `fixtures/golden/teas2-expected/` against the cited research note and
SP0 §6.5. Dr = Cr per entry; VAT and WHT arithmetic; dates and forms. Report mismatches; do not edit." Fix what it
confirms.

- [ ] **Step 3: Commit**

```bash
git add fixtures/golden/teas2-expected
git commit -m "test(golden): TEAS 2 expected values for G1-G4 and research deltas"
```

---

### Task 11: Close SP-R

**Files:**
- Modify: `docs/specs/SP0-charter.md` (§6.2 "Source" column: add the R-ids; remove each resolved `[SP-R]` marker
  or replace it with a link to its note), `STATUS.md`, `docs/research/tax/README.md`

- [x] **Step 1: Link the spec to the notes**
  Done 2026-12-10: all 17 `[SP-R` replaced (14 R-NN links with ADR links and "(open: item N)" where the point is carried; legend lines 20, 399, 922 reworded); `[SP-R` count 0. I2 / I7 / I11 wording still differs from ADR-0014 / ADR-0010 / ADR-0009 (next task).

Every `[SP-R]` in SP0 becomes `[R-NN](../research/tax/R-NN-<slug>.md)` once its note is `Consensus` or
`Ham ruling`. A marker whose rule changed the spec gets the ADR link as well.

- [x] **Step 2: Verify nothing is left open**
  Done 2026-12-10: all 20 notes ruled by Ham (R-10, R-18 on 2026-12-10, second batch; R-18 interim); README status grep returns no output; carried items listed in README "Carried after SP-R".

```bash
grep -c "\[SP-R" docs/specs/SP0-charter.md     # expected: 0
grep -E "\| (open|Researching|Disagree|Partial)" docs/research/tax/README.md   # expected: no output
```

- [ ] **Step 3: Commit**

```bash
git add docs/specs/SP0-charter.md docs/research/tax/README.md STATUS.md
git commit -m "docs: close SP-R — research notes linked from SP0, golden fixtures captured"
```
