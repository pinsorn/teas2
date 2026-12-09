# ROUTING-LOG — TEAS 2

| Date | Task | Worker | Why this worker |
|---|---|---|---|
| 2026-12-09 | Backfill: the rows below (SP-R, 2026-12-08 to 2026-12-09, Bangkok dates) were logged after the fact from the session transcripts and the SP-R ledger; "why" is reconstructed where the dispatch did not record it | — | the coordinator first barred ROUTING-LOG edits, then lifted the bar on 2026-12-09 |
| 2026-12-08 | SP-R accountant-research mapping W1–W4 (crosswalk + evidence notes, one topic each: VAT documents; input VAT / ภ.พ.36; WHT / payroll files; CIT / FS / assets) | sonnet-implementer ×4, parallel; kept warm for phase 2 and the review fixes | normal docs work; one topic per worker, no tests or DB, so parallel-safe; warm for same-area follow-ups |
| 2026-12-08 | HAM-RULINGS-2026-12.md from the approved crosswalk | sonnet-implementer (fresh) | normal docs drafting |
| 2026-12-08 | Tier-2 sample audit of the crosswalk | sonnet-reviewer (fresh) | fresh cross-review of docs-only work (no code, no money formula of its own); every finding verified by the orchestrator before the fixes |
| 2026-12-08 | Read RD order ท.ป.371/2569 (PDF) | web-fetch | page / PDF reading kept off the orchestrator's context |
| 2026-12-08 | Find spec conflicts for Ham's rulings (SP0 / SP3 / SP4.x) | Explore (read-only) | read-only sweep across the specs; named read-only type |
| 2026-12-09 | Rev 3 vs SP-R reconciliation digest; map local evidence files to R-notes | general-purpose (sonnet) ×2, read-only by prompt | digest of large inputs kept off the orchestrator's context; why Claude rather than AGY was not recorded |
| 2026-12-09 | SP-R Task 7 golden scenario catalogue | sonnet-implementer (warm, 3 rounds) | normal implementation from the plan (fixtures + README) |
| 2026-12-09 | RD e-Filing payment page (satang rule) | web-fetch | page reading kept off the orchestrator's context |
| 2026-12-09 | Review Task 7 golden scenario catalogue | opus-reviewer (fresh) | money expectations (VAT / WHT / SSO / CIT figures) that every later golden test compares against: money lens → Opus |
| 2026-12-09 | SP-R Task 8 golden-capture tool | sonnet-implementer (warm, 3 rounds) | normal tooling; unit tests only, no DB |
| 2026-12-09 | Record round 3 Ham rulings (ADR-0014 + 13 docs) | sonnet-implementer (warm through the remediation) | docs from Ham's rulings; parallel with Task 8: disjoint files, neither runs a DB suite |
| 2026-12-09 | Review round 3 ruling records (REJECT → remediation → re-review) | opus-reviewer (fresh, kept warm for the re-review) | tax-compliance money rules (VAT once per rate, CN cap): money lens → Opus |
| 2026-12-09 | Review Task 8 golden-capture tool | sonnet-reviewer (fresh) | normal-risk tooling diff: it records TEAS 1's output and computes no money |
| 2026-12-09 | Read ETDA Rec. 3-2560 English V03 (PDF) | web-fetch | PDF reading kept off the orchestrator's context; the worker could not read the PDF, so the orchestrator extracted it locally with pdftotext |
| 2026-12-09 | SP-R Task 9 Steps 1–3 (disposable PG 18 cluster, TEAS 1 boot, API onboarding smoke test) | orchestrator, no dispatch | ops on a running local stack with generated credentials: no source code, and the secrets stay with one session |
| 2026-12-09 | Record Ham's tax fact check 2026-12-09 into SP-R (crosswalk, R-notes, vectors, dated pointers) | sonnet-implementer | docs-only bulk edit across 9 files with gate scripts; scope set by the orchestrator, no ruling reworded |
| 2026-12-09 | Record Ham's 2026-12-09 rulings on the fact-check flags (62, 53, 3, 72; interim defaults 60, 77/78) | sonnet-implementer (warm, same worker) | same-area follow-up to the fact-check dispatch; docs-only, provenance tagged per item |
| 2026-12-09 | Record Ham's explicit 2026-12-09 rulings (60 incl. late pay, 72 adjusting entry, 77/78 warn only) | sonnet-implementer (warm, same worker) | same-area follow-up; docs-only, supersedes f7d91c9 interim defaults |
| 2026-12-10 | SP-R Task 8 Steps 5-6 + Task 9 Steps 1-5: TEAS 1 golden capture (run1 blocked at S-16, final pair run4/run5) | sonnet-implementer (then warm follow-up) | scripted ops on the local disposable stack; keeps the long boot/capture output off the orchestrator context; secrets read from .env.local by a Claude worker, never printed |
| 2026-12-10 | SP-R Task 10 Step 1: TEAS 2 expected values (33 files in fixtures/golden/teas2-expected; derivation + source per value, open points held) | 3 × sonnet-implementer in parallel (A VAT/WHT/foreign, B payroll, C CIT/assets), then warm fix rounds | Ham's order ("ทุกค่ามีสูตรและอ้างที่มา"); disjoint file sets, no DB or test run, so parallel is safe; warm workers kept for two fix rounds |
| 2026-12-10 | SP-R Task 10 Step 2: fresh review ×3 (round 1 REJECT 12 blocking, round 2 REJECT 9, round 3 REJECT 11, then the warm round-3 reviewer re-checked only its own findings until closed) | opus-reviewer (fresh each round) | money/compliance expected values; plan Step 2 names opus-reviewer; mode (a) kept over the escalated workflow because the diff is fixtures only and each round's findings were narrow and verified by the orchestrator |
