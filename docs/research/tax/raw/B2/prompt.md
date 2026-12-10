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
R-01 — Is VAT on a tax invoice computed per line or on the invoice total, and how is it rounded to satang? Is per-line half-away-from-zero acceptable?
R-05 — Input VAT: claim window and month, vendor not VAT-registered, forbidden input VAT (ม.82/5) and its treatment as cost, documents that qualify
R-07 — Reverse charge ม.83/6: when VAT on imported services is due, ภ.พ.36 filing, whether and in which month it is claimable as input VAT in ภ.พ.30
R-10 — VAT registration threshold (ม.85/1): amount, which revenue counts, when to register; what a non-VAT company should monitor
R-12 — Excess input VAT in ภ.พ.30: carry forward vs cash refund, how the next month's return shows it
R-20 — Current VAT rate, the decree that sets it and its expiry; how rate changes are announced (for effective-dated tax tables)
