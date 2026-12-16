# ADR-0007: The JV document (and its reverse) is built in SP4.2; SP4.1 ships the posting kernel only

| Date | Status | Deciders |
|---|---|---|
| 2026-12-11 (decided 2026-10-27) | Accepted | Ham, orchestrator |

## Context

- SP0 §11.4 item 2 puts "JV + reverse" in SP4.1 Ledger.
- A journal voucher is a document: number series, revisions, lifecycle, approval, activity, print. Those come from
  the SP4.2 document engine, which SP4.1 precedes.
- The SP2 master plan (`docs/plans/2026-10-27-sp2-contract-freeze.md` §3.1, §6) proposed the split; Ham approved it
  as Q-M2 on 2026-10-27.

## Decision

1. SP4.1 ships the posting kernel (`ILedgerKernel.Post` / `Preview` / `Reverse`), used by its own tests, by the period
   close and the year close, and later by every document module. It has no JV screen and no JV number.
2. The JV document type is the first descriptor of the SP4.2 engine (it carries no tax, so it proves the engine). The
   user-facing "กลับรายการ" of a JV is a SP4.2 command that calls the kernel's `Reverse`.
3. Which accounts a JV may touch stays SP4.1's (`ControlExit`, scope `jv`), so the rule lives with the chart.

## Consequences

- SP4.1 can be built and tested without the document engine; SP4.2 has a tax-free first document type.
- Until SP4.2 lands, entries come only from SP4.1's own tests (kernel source kind `Test`) and the period / year
  close; no user can post a journal in P1. That is expected.

## Spec changes (sections of SP0 or later specs updated by this ADR)

- SP0 §11.4 item 2: "JV + reverse" moves to item 3 (SP4.2) — charter text not yet edited (SP2 master plan's SP0-amend
  table).
- SP4.1 §2 (scope: JV document not in SP4.1), §4.4 (`ControlExit` jv scope).
- SP4.2 (JV descriptor; reverse command).
