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
R-02 — Required contents of a full tax invoice (ม.86/4), including the buyer TIN + head-office/branch rule for VAT-registered and other buyers; who may use the label "ใบกำกับภาษี"; copies
R-03 — Serial-number rules for tax invoices and receipts (เล่มที่/เลขที่): gaps, cancelled numbers, monthly vs continuous series, per-branch series
R-08 — Cancelling and reissuing a wrong tax invoice / receipt (what may change, date of the new one, reference wording); CN/DN conditions ม.86/9–86/10 (reasons, contents, caps vs the original, timing)
R-09 — Tax point (ม.78, ม.78/1) for goods and services, deposits and advance payments, instalments; when the tax invoice must be issued
R-17 — May a tax invoice be dated earlier than the day it is issued? Back-dating / late-issue rules and consequences; relation to the tax point
