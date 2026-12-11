# ADR-0008: Mock-era rulings that amend SP0

| Date | Status | Deciders |
|---|---|---|
| 2026-12-11 (rulings 2026-10-17 … 2026-12-11) | Accepted | Ham, orchestrator |

## Context

- SP0 (the charter) was written before the SP1c mockup. Ham approved the mockup group by group, and some approved
  behaviour differs from or extends the charter's wording.
- The SP2 master plan §6 listed this ADR to record those rulings (Q-M8, Ham 2026-10-27: "Yes"). SP4.1 Q-L6 and SP4.2
  Q-D rulings send their charter rows here too.
- Without one record, a later reader takes the charter text as the rule and "fixes" approved behaviour back.

## Decision

The approved behaviour wins over the SP0 wording for each row below. The owning spec keeps the detail; this ADR is
the index.

| SP0 | Charter says | Approved behaviour | Ruling | Detail in |
|---|---|---|---|---|
| §7.1 | three line editors | four plus `none` (payroll, D-11) | Ham 2026-10-18 | SP4.2 §9 CD-10 |
| §7.6 | the creator may self-approve unless disabled | off also blocks the submitter and the last money editor (P-06); the policy is frozen per document | Ham, SP1c (P-06) | SP4.2 §9 CD-1 |
| §5.11 | netting "with a settlement document" | a settlement record with no legal series (D-13) — wording only | Ham (D-13) | SP4.5 |
| §5.14 / §6.3 | the series month comes from `document_date` | a cross-month revise keeps its number | Ham 2026-10-18 | SP4.2 §9 CD-2 |
| §1.4 | (custom fields not listed as out of scope) | FG-10h custom fields are dropped from v1 | Q-M5, Ham 2026-10-27 | SP2 master plan §5 B-1 |
| §5.2 … §5.9 | ledger rows C-1 … C-11 (manual journals on control accounts, reversal everywhere, reversal date, closed-period posting, class / code edits, control-role levels, dimension rules, fiscal year, corrections in a closed period, journal line fields) | as listed | Q-L6, Ham 2026-10-27 | SP4.1 §9 C-1 … C-11 |
| §5.14, §7 | document engine rows | every row of SP4.2 §9 whose disposition column says ADR-0008 (SP4.2 keeps that list; its CD-7 and CD-12 are recorded there as Q-D4 / Q-D7 rulings) | SP4.2 Q-D rulings 2026-10-27 and its later re-syncs, as Ham approves them | SP4.2 §9 |
| §5.2 item 3, §5.8 | the posting date's period is open; a correction in a closed period posts in the current open period | the ภ.พ.30 VAT closing entry and the CIT year entry (system-posted only) post `AtDate` into a closed month of an open year; the opening balance's `AtDate` is the earlier D-10 exemption (SP4.11); nothing user-posted ever does | D-L2 ก, Ham 2026-12-11 | SP4.1 §9 C-12 |

Rows are added by appending to this table (or to the owning spec's list it points at) with the ruling that made them;
a row is never edited to say something new. A row joins only once Ham has ruled (C-12 joined when Ham ruled D-L2 ก on
2026-12-11).

## Consequences

- Reviewers check approved behaviour against the owning spec, not against the SP0 sentence.
- SP0 text still unaligned at 2026-12-11 (the charter was aligned with ADR-0009..0014 on 2026-12-10, not with
  these): §5.8 (fiscal year, ADR-0006), §11.4 item 2 (ADR-0007), §5.2 item 5 (C-1), §5.9 "one click on any journal
  entry" (C-2). A charter edit pass may fold them in; until then this ADR governs.

## Spec changes (sections of SP0 or later specs updated by this ADR)

- SP0 §1.4, §5.2, §5.8, §5.9, §5.11, §5.14, §6.3, §7.1, §7.6 and the §7 rows of SP4.2 §9 — by reference, not edited.
- SP4.1 §9 (points here); SP4.2 §9 (its ADR-0008 rows).
