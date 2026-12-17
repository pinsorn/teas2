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
| 2026-12-10 | SP-R Task 10 follow-up: apply Ham 2026-12-10 rulings (HQ-T10-1 S-14 cash sale, HQ-T10-3 S-25 full-year E-005 + S-22 PIT, HQ-T10-4 SME flags + S-31b 75,000 / 15,000) | 3 × sonnet-implementer, warm (A S-14, B payroll, C inputs + CIT) | same-area follow-ups of the Task 10 groups; scenarios.json serialised through C |
| 2026-12-10 | Record the rulings: HAM-RULINGS §10, fixtures README, accountant question ข้อ 84 (HQ-T10-2) | haiku-laborer | verbatim text from the orchestrator spec, zero judgment |
| 2026-12-10 | Fix the hook that broke the Bash tool (Codex plugin SessionStart appended to CLAUDE_ENV_FILE on every start) | sonnet-implementer (fresh) | user config, different area from the fixtures; ran in parallel |
| 2026-12-10 | Review of the ruling changes (money files only) | opus-reviewer, warm (Task 10 round-3 reviewer) | scoped re-check; knows the fixture conventions |
| 2026-10-14 | SP1c plan draft | opus-designer | plan for every remaining screen (Appendix C + SP0 §11.2) is architecture-level, large-context synthesis — design work, Fable reviews before execution |
| 2026-10-15 | SP1c S3 review (IV ledger, I1 company-aware VAT, BL) | opus-reviewer | money diff: posting, invariants, VAT across every calc caller — CLAUDE.md money → Opus review |
| 2026-10-16 | SP1c S4 review (receipts, WHT, deposits, reissue bank) | opus-reviewer | money diff — CLAUDE.md money → Opus |
| 2026-10-16 | SP1c S5 review (CN/DN, rule B, cap, ม.86/10) | opus-reviewer | money + tax compliance diff — CLAUDE.md money → Opus |
| 2026-10-16 | SP1c P2 review (PB / PCN / PDN, input VAT, claim period) | opus-reviewer | money + tax compliance diff — CLAUDE.md money → Opus |
| 2026-10-16 | SP1c P3 review (PV, WHT certificates, gross-up, settlement) | opus-reviewer | money + WHT compliance diff — CLAUDE.md money → Opus |
| 2026-10-16 | SP1c P4 review (EX posting, 2180, approval gate) | opus-reviewer | money + control (approval) diff — CLAUDE.md money → Opus; fresh reviewer (new area) |
| 2026-10-16 | SP1c FN2 review (reconciliation, inline journals, locks) | opus-reviewer | money + lock diff — plan marks Opus |
| 2026-10-16 | SP1c FN3 review (deposits, prepayments, netting, write-offs) | opus-reviewer | money diff — plan marks Opus |
| 2026-10-16 | SP1c AC1 review (JV, reversals, accruals) | opus-reviewer | money / ledger — plan marks Opus for all AC tasks |
| 2026-10-17 | SP1c AC3 review (opening balances, bank go-live) | opus-reviewer | money / ledger — plan marks Opus |
| 2026-10-17 | SP1c AC4 review (schedules, amortisation runs, source lock) | opus-reviewer | money diff (GL runs on prepaid) — plan marks Opus; warm reviewer |
| 2026-10-17 | SP1c AC5 review (fixed assets, disposals with TI, depreciation runs) | opus-reviewer | money + tax-invoice diff — plan marks Opus; warm reviewer |
| 2026-10-17 | SP1c AC6 review (period close / reopen, year-end close, closing entry) | opus-reviewer | money + control (period locks, closing entry) diff — plan marks Opus; warm reviewer |
| 2026-10-17 | SP1c AC7a review (late registration catch-up, fa-car, asset-register report) | opus-reviewer | money diff (depreciation math, invariants, GL tie) — warm reviewer |
| 2026-10-17 | SP1c AC7b review (recurring schedule template editor, template re-freeze) | opus-reviewer | frozen money data a run turns into a draft — warm reviewer |
| 2026-10-17 | SP1c TX1 review (PP30 filing kit, registers, frozen finalize, filing lock) | opus-reviewer (fresh) | tax + lock diff — plan marks Opus; warm reviewer context full, new area |
| 2026-10-17 | SP1c TX2 implement (WHT returns, PP36, WHT receivable, missing 50 ทวิ, pay-to-RD) | sonnet-implementer | default implementer; Opus review after |
| 2026-10-17 | SP1c TX2a review (PND returns, PP36, voucher filing lock) | opus-reviewer (warm TX1) | tax + lock diff; reviewer holds the TX1 filing kit |
| 2026-10-17 | SP1c TX2c design (pay finalized returns to RD; PP30 netting vs GL tie-outs) | opus-designer | footgun: ledger netting, liability clearing, invariants — design before Sonnet implements |
| 2026-10-17 | SP1c TX2b implement (WHT hub UI, PP36 screen, WHT receivable, missing 50 ทวิ, WT list) | sonnet-implementer | UI + reports on the approved TX2a engine |
| 2026-10-17 | SP1c TX2b review (WHT hub UI, receivable / missing-cert reports) | sonnet-reviewer | UI + read-only money reports; one small engine change (PP36 ack) |
| 2026-10-17 | SP1c TX2c implement (PP30 netting at finalize, pay tax from a bank line) | sonnet-implementer | airtight Opus design spec; Opus review after |
| 2026-10-17 | SP1c TX2c review (PP30 netting, payTax / reverse, payable invariants) | opus-reviewer (fresh) | money + ledger diff; warm reviewer context ~320k |
| 2026-10-17 | SP1c TX3a implement (CIT PND50/51 engine, adjustments, loss carry, credits) | sonnet-implementer | default implementer; Opus review after |
| 2026-10-17 | SP1c TX3a review (CIT PND50/51, profit-loss refactor of close.ts) | opus-reviewer (fresh) | tax + money; touches AC6 closing entry |
| 2026-10-17 | SP1c TX3b implement (tax summary, VAT threshold watch, forms catalogue + history) | sonnet-implementer | UI + read models |
| 2026-10-17 | SP1c TX3a fix1 (PND51 after PND50, loss used once, frozen mapping, tampers) | sonnet-implementer | fix round from Opus REJECT |
| 2026-10-17 | SP1c TX3b review (tax summary, VAT threshold, forms) | sonnet-reviewer | read models + UI |
| 2026-10-17 | SP1c GTX consolidated gate | haiku-gate-runner | Tier 3 run-and-report |
| 2026-10-17 | SP1c TX4 implement (50 ทวิ RD layout, PP30 official boxes 8-12) | sonnet-implementer | Ham gate follow-ups; Opus review after (filing kit) |
| 2026-10-17 | SP1c TX4 review (PP30 official boxes, 50 ทวิ layout) | opus-reviewer (fresh) | filing kit money: carry / cap / netting consumers |
| 2026-10-17 | SP1c PY1 implement (employees, payroll runs, PIT / SSO, posting) | sonnet-implementer | default implementer; Opus review after (money) |
| 2026-10-18 | SP1c PY1 review (payroll engine: PIT / SSO, frozen slips, YTD chain, posting) | opus-reviewer (fresh) | money + payroll tax engine; reviewer never touched it |
| 2026-10-18 | SP1c PY1a fix (Opus REJECT: freeze on revise, OB vs runs, whole-slip invariant, 2190 deductions) | sonnet-implementer (fresh) | fix round from a written brief; Opus re-review after |
| 2026-10-18 | SP1c PY1a re-review | opus-reviewer (warm) | round 2 of the PY1 money review |
| 2026-10-18 | SP1c PY1b fix (2190 clearable; plan refuses PR / OB problems up front) | sonnet-implementer (fresh) | small fix from a written brief; Opus round 3 after |
| 2026-10-18 | SP1c PY1b re-review | opus-reviewer (warm) | round 3 of the PY1 money review |
| 2026-10-18 | SP1c PY2 implement (pay the run, unpay, payslip drawer, payslip paper) | sonnet-implementer (fresh) | default implementer; Opus review after (money) |
| 2026-10-18 | SP1c PY2 review (pay / unpay, payslips) | opus-reviewer (fresh) | money: payment, reversal, settlement invariants |
| 2026-10-18 | SP1c PY3 implement (ภ.ง.ด.1, 1ก, สปส.1-10, employee 50 ทวิ, pay PND1 / SSO; PY2 minors) | sonnet-implementer (fresh) | default implementer; Opus review after (tax) |
| 2026-10-18 | SP1c PY3 review (PND1 / PND1A / SSO 1-10 filings, filing lock, payTax PND1 / SSO, employee 50 tawi, PY2 minors) | opus-reviewer | tax + money diff (frozen returns, payable clearing) — plan marks Opus; fresh reviewer |
| 2026-10-18 | SP1c PY3a fix round (1ก year-end blocker, filing fingerprint, OB lock by filed 1ก, SSO minors) | sonnet-implementer (warm, PY3 worker) | same-area follow-up after Opus REJECT; warm re-review after |
| 2026-10-18 | SP1c PY3b fix (SSO wage base ceiling, v49, fp required) | sonnet-implementer (warm, PY3 worker) | Opus round 2 REJECT on one major; warm re-review after |
| 2026-10-18 | SP1c GPY consolidated gate (typecheck, lint, unit, build, Playwright --workers=1) | haiku-gate-runner | Tier 3 run-and-report |
| 2026-10-18 | SP1c CI1: CI-only e2e reds (screens walk ERR_ABORTED/timeout, ti-loop F4 axe contrast) | sonnet-implementer (fresh) | blocks PR #14 merge; different area from payroll worker |
| 2026-10-18 | SP1c RP1 implement (P&L, balance sheet, GL, dimension columns, comparatives) | sonnet-implementer (fresh) | default implementer; Opus review after (financial statements) |
| 2026-10-18 | SP1c RP1 review (P&L, BS, GL, dimension columns, comparatives) | opus-reviewer | financial statements tie-outs; fresh reviewer |
| 2026-10-18 | SP1c RP1a fix round (partyId on posted lines, honest tie-outs, TB dimension drill) | sonnet-implementer (warm, RP1 worker) | Opus REJECT on M1; warm re-review after |
| 2026-10-18 | SP1c RP2 implement (AR/AP aging, statements, summaries, outstanding PO, asset register tab) | sonnet-implementer (fresh) | new area (RP1 worker context large); Opus review after |
| 2026-10-18 | SP1c RP2 review (aging as-of, tie-outs by partyId, statements, summaries, PO, asset register) | opus-reviewer | money reports with GL tie-outs; fresh reviewer |
| 2026-10-18 | SP1c RP2a design (item-tagged AR/AP control lines, journal-derived as-of aging) | opus-designer | posting-core change after Opus REJECT (B1/M1/M2); footgun zone -> Opus design, Sonnet implements |
| 2026-10-18 | SP1c RP2a implement (from task-RP2a-design.md) | sonnet-implementer (fresh) | spec airtight, Opus-designed; RP2 worker context too large to stay warm; Opus re-review after |
| 2026-10-18 | SP1c RP3 implement (number gaps, audit-log viewer, reopen history; RP2 minors) | sonnet-implementer (fresh) | new area; Opus review after (audit/compliance) |
| 2026-10-18 | SP1c RP3 review (number gaps, audit viewer, append-only, reopen history) | opus-reviewer | audit/compliance diff; fresh reviewer |
| 2026-10-18 | SP1c RP3a fix round (audit time clamp removed, malformed numbers, table focus scope, dated tax rate) | sonnet-implementer (warm, RP3 worker) | Opus REJECT (B1 falsified audit times); warm re-review after |
| 2026-10-18 | SP1c RP3b fix (same-date rate change replaces; month-mismatched numbers) | sonnet-implementer (warm, RP3 worker) | Opus round 2 REJECT on two majors |
| 2026-10-18 | SP1c GRP consolidated gate (typecheck, lint, unit, build, Playwright --workers=1) | haiku-gate-runner | Tier 3 run-and-report |
| 2026-10-18 | SP1c ST1 implement (company settings, users, roles) | sonnet-implementer (fresh) | default implementer; Opus review after (auth/permissions) |
| 2026-10-18 | SP1c ST1 review (company settings, users, roles) | opus-reviewer | auth/permissions + identity snapshot; fresh reviewer |
| 2026-10-18 | SP1c ST1a fix round (role edit last-admin, pending invites, payslip/50 tawi frozen seller, corrections effective perms) | sonnet-implementer (warm, ST1 worker) | Opus REJECT (B1 last admin via role edit); warm re-review after |
| 2026-10-18 | SP1c ST1b (rest of ST1a after the cap stop) | sonnet-implementer (warm, ST1 worker) | same area; Opus re-review of ST1a+ST1b together |
| 2026-10-18 | SP1c ST2 implement (posting rules, preview, dimensions + account rules, expense categories; ST1 carries) | sonnet-implementer (fresh) | new area (ST1 worker context large); Opus review after (ledger rules) |
| 2026-10-18 | SP1c ST2 review (posting rules, preview, dimensions, account rules, expense categories) | opus-reviewer | ledger rules / money; fresh reviewer, read-only on commit a9668d8 |
| 2026-10-18 | SP1c ST2a (ST1 carries r2-m1/m3/m4, reconcile dims from master, item-form categories) | sonnet-implementer (fresh) | ST2 worker stopped at cap; its context 466k — fresh is cheaper; parallel with read-only review |
| 2026-10-18 | SP1c ST2b fix round (control roles default-only, control account per role, schedules/asset register read stored posting, note tags, per-line revise) | sonnet-implementer (warm, ST2a worker) | Opus REJECT ST2 (B1-B4); warm Opus re-review after |
| 2026-10-18 | SP1c ST2 round-2 review (ST2a + ST2b) | opus-reviewer (warm, ST2 reviewer) | re-check B1-B4 / M1-M3 + postedDebit amount heuristic |
| 2026-10-18 | SP1c ST2c fix round (postedAccount frozen per line, no accessor in state) | sonnet-implementer (warm, ST2a worker) | Opus round-2 REJECT (N1 amount guess, N2 toolbar role persisted) |
| 2026-10-19 | SP1c ST2 round-3 review (ST2c) | opus-reviewer (warm, ST2 reviewer) | postedAccount freeze + N2 |
| 2026-10-19 | SP1c ST2e (correction plan sameBody uses sameLines) | sonnet-implementer (warm) | Opus R4 APPROVE minor |
| 2026-10-19 | SP1c ST3 implement (tax / numbering / approvals + policy + tolerance snapshots) | sonnet-implementer (fresh) | new area; Opus review after (numbering / approvals) |
| 2026-10-19 | SP1c ST3 review (numbering frozen format, approval / tolerance snapshots, WHT) | opus-reviewer (fresh) | numbering / approvals / tax compliance |
| 2026-10-19 | SP1c ST3a fix round (WHT row in use, one scope per year + unambiguous parse, stricter revise approval, per-settlement tolerance) | sonnet-implementer (warm, ST3 worker) | Opus REJECT ST3 (B1, M1, M2) |
| 2026-10-19 | SP1c ST3 round-2 review (ST3a) | opus-reviewer (warm, ST3 reviewer) | re-check B1 / M1 / M2 / m1 |
| 2026-10-19 | SP1c ST4 implement (templates + seller / logo / signature / stamp frozen at issue on every paper) | sonnet-implementer (fresh) | new area; parallel with read-only review; Opus review after (freeze rule) |
| 2026-10-19 | SP1c ST3b (WHT row in use by frozen rate; numbering existing-number ambiguity) | sonnet-implementer (warm, ST3 worker) | Opus r2 REJECT R2-B1; parallel with ST4 (disjoint files, no e2e) |
| 2026-10-19 | SP1c ST4 review (templates + paper snapshot at issue) | opus-reviewer (fresh) | freeze rule on papers |
| 2026-10-19 | SP1c ST4a fix round (signature only on issuer line, stamp never on counterparty line, issueLook invariant, PR labels, stamp independent, 50 tawi actor) | sonnet-implementer (warm, ST4 worker) | Opus REJECT ST4 (M1) |
| 2026-10-19 | SP1c GST consolidated gate (typecheck, lint, unit, build, Playwright --workers=1) | haiku-gate-runner | Tier 3 run-and-report |
| 2026-10-19 | SP1c flaky templates e2e (CI run 39180806907) | sonnet-implementer (fresh) | root-cause a flaky test in new ST4 code before merge |
| 2026-10-26 | SP1c HC1 implement (axe settle + role-aware Home, inbox, alerts, KPIs) | sonnet-implementer (fresh) | new group; Opus review after (approval actions, KPI identities) |
| 2026-10-26 | SP1c HC1 review (KPI identities, approval inbox, role-aware sections, axe settle) | opus-reviewer (fresh) | approval actions + money figures |
| 2026-10-26 | SP1c HC1a fix round (tile gates, agent digest, agent rows, cash COA, deadlines, axe bound) | sonnet-implementer (warm, HC1 worker) | Opus REJECT HC1 |
| 2026-10-26 | SP1c HC2 implement (API keys, OAuth, agent policy, frozen agent review reports) | sonnet-implementer (fresh) | new area; Opus review after (auth / secrets / agent limits) |
| 2026-10-26 | SP1c HC2 review (secrets, scopes, agent policy, frozen review reports) | opus-reviewer (fresh) | auth / secrets / agent limits |
| 2026-10-26 | SP1c HC2a fix round (agent limits, report bound to version, member-owned keys / consent, activity link, check gaps) | sonnet-implementer (warm, HC2 worker) | Opus REJECT HC2 |
| 2026-10-26 | SP1c HC2b fix round (agent allowlist choke point, issue gate expiry + current policy, owner-only rotate, own drafts only) | sonnet-implementer (warm, HC2 worker) | Opus r2 REJECT HC2 |
| 2026-10-26 | SP1c HC2c (unlisted types Off, agent create refused when Off; docs-write passes the real actor) | sonnet-implementer (warm, HC2 worker) | Opus r3 REJECT B1 |
| 2026-10-26 | SP1c HC3 implement (login, TOTP, onboarding, session expiry, profile, public link) | sonnet-implementer (fresh) | new area; Opus review after (auth / public links) |
| 2026-10-26 | SP1c HC3 review (credentials, public links, onboarding, session expiry) | opus-reviewer (fresh) | auth / public links |
| 2026-10-26 | SP1c GHC parity checklist (docs only) | sonnet-implementer (fresh) | read-heavy audit, parallel with read-only review |
| 2026-10-26 | SP1c HC3a fix round (anchored session gate, extend / relogin states, public links counterparty types + type check, minors) | sonnet-implementer (warm, HC3 worker) | Opus REJECT HC3 |
| 2026-10-26 | SP1c GHC consolidated gate | haiku-gate-runner | Tier 3 run-and-report |
| 2026-10-27 | SP1c CI axe failures root cause (payroll run new contrast, outstanding PO title) | sonnet-implementer (fresh, systematic-debugging) | recurring CI-only failures block PR #17 merge |
| 2026-10-27 | Next.js 16.4.0 → 16.4.1 security upgrade (3 advisories) | sonnet-implementer (fresh) | Ham approved 2026-10-26; full gate |
| 2026-10-27 | SP2 master plan + SP3 platform spec (contract freeze) | opus-designer | Ham: start with SP3 / SP4.1 / SP4.2 (not SP-R blocked); contract + task list depth; footgun design (schema, RLS, auth) |
| 2026-10-27 | SP3 task P0 (freeze platform contract + set-password mock) | sonnet-implementer (fresh) | worktree T2-sp3; parallel with docs-only designer |
| 2026-10-27 | SP4.1 ledger + SP4.2 masters/documents specs | opus-designer | footgun design (posting kernel, schema, document engine); docs only |
| 2026-10-27 | SP3 P0 review (platform contract, set-password page) | opus-reviewer (fresh) | contract / security |
| 2026-10-27 | SP3 P0a fix round (invite takeover, link lifecycle, table-driven contract test, freeze-hash scope) | sonnet-implementer (warm, P0 worker) | Opus REJECT P0 (HIGH account takeover via invite) |
| 2026-10-27 | SP3 P0 reviews r2–r6 + fix rounds P0a–P0e | opus-reviewer (warm) + sonnet-implementer (warm) | account-takeover paths closed one by one; r6 APPROVE |
| 2026-10-27 | SP2 C0 contract freeze guard (FROZEN.json + check script + CI) | sonnet-implementer (fresh) | small tooling task |
| 2026-10-27 | SP3 P1 backend scaffold + CI | sonnet-implementer (fresh) | new area (.NET); Opus review after |
| 2026-10-27 | SP3 P1 review + P1a fix round (Money invariants, strict parse, BusinessDate offset / JSON, banned-API wiring test) | opus-reviewer (fresh) + sonnet-implementer (warm) | money type carries every amount |
| 2026-10-27 | SP3 P2 roles / migrator / RLS harness / TenantScope / startup guards | sonnet-implementer (fresh) | footgun (schema / RLS); Opus review after |
| 2026-10-27 | SP3 P2 review + P2a fix round (TenantScope mid-transaction, DELETE policies, schema scan, startup guards) | opus-reviewer (fresh) + sonnet-implementer (warm) | tenant isolation |
| 2026-10-27 | SP3 P3 error contract + OpenAPI → TS conformance | sonnet-implementer (fresh) | new area; Opus review after |
| 2026-10-27 | SP3 P3 review (error contract, OpenAPI conformance) | opus-reviewer (fresh) | contract fidelity |
| 2026-10-27 | SP3 P4 idempotency / concurrency / audit | sonnet-implementer (fresh) | money-adjacent primitives; Opus review after |
| 2026-12-10 | Q1 SSO deduction in fixture PIT (Ham ruling 04:41Z) | sonnet-implementer (warm, payroll fixtures) | same area as its previous task; warm worker over cold re-spawn |
| 2026-12-10 | Close SP-R 20/20: R-10 / R-18 rulings, last SP0 markers, STATUS | sonnet-implementer (warm, Task 11) | continues its own audit; docs only |
| 2026-12-10 | Delete the rest of _scratch/teas1-golden | haiku-laborer | mechanical; guarded brief (reparse points, .git, processes) |
| 2026-12-10 | Delivery-history measurement for the roadmap | Explore | read-only table; keeps the designer's input measured |
| 2026-12-10 | Q4 reword SP0 I2 / I7 / I11 from ADR-0014 / 0010 / 0012 / 0009 | sonnet-implementer (warm, Task 11) | same file it just edited; 3-row blast cap |
| 2026-12-10 | Review SP0 I2 / I7 / I11 against the ADRs | opus-reviewer (fresh) | money / tax invariants in the charter; reviewer never touched the rows |
| 2026-12-10 | Fix SP0 I7 no-default scope + I2 VAT rounding (review REJECT) | sonnet-implementer (warm, Task 11) | same rows; findings verified by Fable against ADR-0010 / 0014 text |
| 2026-12-10 | TEAS 2 roadmap to "usable for real" (definition, phases, day / quota estimates, risks) | opus-designer (fresh) | whole-repo planning synthesis; estimates drive Ham's decisions; measured input from a read-only Explore pass |
| 2026-12-10 | SSO projection ruling in fixtures (S-22, README) | sonnet-implementer (warm, payroll fixtures) | same files as its previous task |
| 2026-12-10 | HAM-RULINGS §12 + SP0 G3 / §3.1 WT / §7.11 / §6.3 payment_date from ADR-0009 / 0010 / 0012 | sonnet-implementer (warm, Task 11) | it found the four lines; 4-spot blast cap |
| 2026-12-10 | Review the four SP0 lines against the ADRs | opus-reviewer (warm, SP0 rows) | money / tax invariants; same reviewer as I2 / I7 / I11 |
| 2026-12-10 | Roadmap revision (trial month, D1, D13, D3 options) | opus-designer (warm, roadmap) | its own document; Ham's review |
| 2026-12-10 | SP0 §7.4 WT row (netting document) + §6.6 treaty rate | sonnet-implementer (warm, SP0 rows) | same lines as its previous task; 2-spot blast cap |
| 2026-12-10 | Review SP0 §7.4 / §6.6 against ADR-0010 / 0012 | opus-reviewer (warm) | tax wording against the ADRs; same reviewer |
| 2026-12-10 | Coolify checklist for staging option (a) | opus-designer (warm, roadmap) | it wrote the D3 options; read-only |
| 2026-12-10 | R1/R2: test stack to main, api public routes, README section | sonnet-implementer | deploy files, docs-backed domain string; no commit |
| 2026-12-10 | Review R1/R2 (exposure, forwarded headers, Coolify syntax, secrets) | opus-reviewer | public API exposure on a public repo; REJECT then APPROVE |
| 2026-12-11 | P0 paperwork: STATUS, SP3 routing rows, SP3 ticks with evidence, stale parity totals | sonnet-implementer | docs only; evidence from CI, PRs and the public probe |
| 2026-12-11 | P0 frontend: soft 404 on unknown paths (/internal/v1/me probe line), settings-company-users e2e | sonnet-implementer | frontend only, test-first; mock Playwright needs no DB |
| 2026-12-11 | P1 re-sync SP4.1 with ADR-0009..0014, ADRs 0006-0008, company-create, golden runner, Thai decisions | opus-designer | money / ledger spec (footgun design); docs only |
| 2026-12-11 | P1 re-sync SP4.2 with ADR-0009..0014, Thai decisions | opus-designer | document engine / tax invariants (footgun design); docs only, parallel to SP4.1 |
| 2026-12-11 | Review the proxy soft-404 fix (BFF forwarding, regressions, simplicity) | opus-reviewer | BFF proxy carries the shared secret (security); APPROVE with low findings, fixed by the same worker |
| 2026-12-11 | Staging: 2FA setup showed only "no permission" (SP3 10-minute fresh sign-in rule); clear reauth message + sign-out button + hint, 3 vitest | sonnet-implementer (fresh) | normal frontend UI fix, 4-file cap, no backend/contract change; low risk so no Tier-2 beyond the orchestrator diff review |
| 2026-12-11 | SP3 evidence from Ham's probe run + runbook log-check wording (route template is not a token) | haiku-laborer | docs, exact text given; zero judgment |
| 2026-12-11 | Next 16.4.1 -> 16.4.6 security patch (advisory gate failed local next build) | sonnet-implementer | dependency patch; build + full unit + smoke e2e |
| 2026-12-11 | SP4.1 L0 steps 1-5 (contract before the freeze) | sonnet-implementer | DECISION-FREE per the re-synced spec; freeze (step 6) waits for Ham |
| 2026-12-11 | SP0 charter alignment with ADR 0006-0008 + 0011 (Ham Q8, Q-R1) and Ham's 2026-12-11 answers into HAM-RULINGS §13 | sonnet-implementer | docs; Ham ordered SP0 fix via minion; disjoint files from the L0 worker |
| 2026-12-11 | SP4.1 L0 steps 1-5 follow-up: mock store version bump | sonnet-implementer (warm) | 1-line scope, warm context |
| 2026-12-11 | Review SP4.1 L0 steps 1-5 (contract + mock posting: control roles, CIT accounts) | opus-reviewer | money/posting + contract surface before freeze |
| 2026-12-11 | Review PR #39 Next 16.4.6 patch (lockfile scope, release notes) | sonnet-reviewer | Ham merge rule needs reviewer APPROVE; dependency patch = normal risk |
| 2026-12-11 | Ham decisions into SP4.2 spec + both decisions-th files (Q-R1, Q-R2 one-click) | sonnet-implementer (warm) | docs, warm context from SP0 task |
| 2026-12-11 | SP4.1 L0 review fixes (CIT role fit, §5.3 table test, D-L1 tests, route 6 permission) | sonnet-implementer (warm) | opus APPROVE with should-fix; same area, warm context |
| 2026-12-11 | SP4.1 spec: Ham's D4/D-L1/D-L2 + review rulings (CIT role fit, 5600 sub-class, M-1 inclusive, L0 cap 32) | sonnet-implementer (warm) | docs; disjoint from the code fixes |
| 2026-12-16 | Docs (HAM-RULINGS §13 item 7, D9 re-approval headers, evidence-check design notes) + SP4.1 L0 step 6 (route 36 contract, FROZEN.json) | sonnet-implementer | contract freeze after Ham's D9; small frontend-only diff |
| 2026-12-16 | SP4.1 L1 schema, RLS, append-only journal, template catalog, company initializer | sonnet-implementer | spec airtight (opus-designed §4.9); opus review to follow (schema / RLS) |
| 2026-12-16 | Review SP4.1 L0 step 6 freeze + route 36 contract (company create, D4) | opus-reviewer | frozen surface + auth rule (security) |
| 2026-12-16 | SP4.1 L0 step 6 review fixes (session unchanged after route 36, UUID keys, admin test, FROZEN files incl scalars/route-spec, spec wording, HAM-RULINGS D9 addendum) | sonnet-implementer (warm) | opus APPROVE with should-fix; same area |
| 2026-12-16 | Review SP4.1 L1 schema, RLS, append-only journal, template catalog, company initializer | opus-reviewer | schema / RLS / runtime security; money invariant (balance trigger scope) |
| 2026-12-16 | SP4.1 L1 review round 1 fixes (balance guard: line_count + journal_lines constraint trigger + scope fail-closed; seed year TZ; DI test; year_closes partial reopen; CHECKs) | sonnet-implementer (warm) | opus REJECT on money invariant; Fable amended §4.9 design, worker types it |
| 2026-12-16 | Re-review SP4.1 L1 round 2 (balance guard probes A-F, round-1 findings) | opus-reviewer (warm) | money invariant re-verify |
| 2026-12-16 | SP4.1 L2 posting kernel, resolver, placement, period locks | sonnet-implementer | money footgun; spec airtight (opus-designed §4.2–4.6 + amended §4.9); opus review + blind acceptance tester follow |
| 2026-12-16 | SP4.1 L2 blind acceptance tests (L-I1/I3/I7/I8/I22/I23/I26/I30, spec only) | acceptance-tester | spec §13 L2 Tier 2 requires it; breaks author-tests-own-code bias |
| 2026-12-16 | SP4.1 L2 acceptance tests: adapt to real signatures, split <600 lines, run vs implementation | acceptance-tester (warm) | blind tests now run; divergences adjudicated by Fable |
| 2026-12-16 | Review SP4.1 L2 posting kernel (money, placement, resolver, control exits, Today reversal adjudication, sync IO) | opus-reviewer | money Tier-2 (spec §13 L2) |
| 2026-12-16 | SP4.1 L2 review round 1 fixes (exemption guards B1, signed inputs, floor rule, 40P01, RC assert, Verbatim, async kernel, Preview winners, tests) | sonnet-implementer (warm) | opus REJECT (B1 money exemption trust) + 2 acceptance divergences; Fable amended §4.2/4.3/4.6 |
| 2026-12-16 | Re-review SP4.1 L2 round 2 (B1 guards, async, N3, spec match) | opus-reviewer (warm) | money re-verify |
| 2026-12-16 | SP4.1 L2 round 2 should-fixes (L-I26 AccountLine map, Preview validates, RuleWinner fields beside preview, MCP 5xx detail, nits) | sonnet-implementer (warm) | opus round 2 APPROVE with should-fix; Fable reviews the small diff personally |
| 2026-12-16 | Staging web basic auth labels in compose.coolify.yml + README (Ham 13:47Z) | haiku-laborer | security config but exact text designed by Fable from Coolify source (labels picked up by fqdnLabelsForTraefik; escape-labels must be OFF); sonnet-reviewer to follow |
| 2026-12-16 | Review staging basic-auth compose + README (security, Coolify-source correctness, YAML, README) | sonnet-reviewer | Ham's self-merge rule needs a reviewer APPROVE; config-only diff |
| 2026-12-16 | SP4.1 L3 chart-of-accounts routes and account claims | sonnet-implementer | spec airtight, proven route pattern (SP3); opus review to follow (cap 12) |
| 2026-12-16 | Review SP4.1 L3 accounts (RBAC/PermissionByQuery, contract parity, deactivate race, tests) | opus-reviewer | money/security-adjacent routes + a kernel race question |
| 2026-12-16 | SP4.1 L3 round 1 fixes (in-use freeze race: lock then re-read + kernel FOR SHARE on Post; parent FOR SHARE; 40P01; L-F8 test; cursor 500; nits) | sonnet-implementer (warm) | opus REJECT B1 proven on PG; spec amended (§4.5 Concurrency, cap 14) |
| 2026-12-16 | SP4.1 L4 posting rules, categories, dimensions, account rules, preview | sonnet-implementer | spec section + proven L2/L3 patterns; opus review to follow |
| 2026-12-16 | Review SP4.1 L4 (rules/categories/dimensions/preview; race (f); tests written after code) | opus-reviewer | money + RBAC routes 8-25 |
| 2026-12-16 | SP4.1 L4 round 1 fixes (posting-config shared advisory lock in Post + race test; control_in_use new-account tests; usage/directory fakes; ORDER BY + 40P01 on value locks; no-company 403; preview catch narrowed; spec S7) | sonnet-implementer (warm) | opus REJECT (f) blocking |
| 2026-12-16 | L4 round 2 re-review | opus-reviewer (warm) | after B1 race fix |
| 2026-12-16 | SP4.1 L5 periods, checklist, close / reopen, year close (test-first) | sonnet-implementer (fresh) | money; then blind acceptance tester + opus review per spec |
| 2026-12-16 | SP4.1 L5 blind acceptance tests (L-I19, L-I27, §7 period rows) | acceptance-tester | spec Tier 2 for L5 (money) |
| 2026-12-16 | Review SP4.1 L5 periods / close / year close (no DB while the acceptance tester runs) | opus-reviewer | money + concurrency |
| 2026-12-17 | SP4.1 L5 round 1 fixes (B1 contiguous EnsureYear, B2 year-close account check -> period.blocked, L-I19 tampers, independent oracle, route races, nits) | sonnet-implementer (warm) | opus REJECT 2 blockers |
| 2026-12-17 | L5 round 2 re-review | opus-reviewer (warm) | after B1/B2 fixes |
| 2026-12-17 | SP4.1 L5 round 2 fixes (B3 no below-first rows from GET; G1 Strict before first row refused; barrier year close ∥ AtDate; nits) | sonnet-implementer (warm) | opus round 2 REJECT (B3 from Fable's spec amendment) |
| 2026-12-17 | L5 round 3 re-review (B3/G1/N6-N8/S5/S6) | opus-reviewer (warm) | after round 2 REJECT |
| 2026-12-17 | SP4.1 L5b nothing dated before the first period (kernel) | sonnet-implementer (warm, same area) | opus round 3 G1 remainder; before SP4.2 posters |
| 2026-12-17 | Review SP4.1 L5b (before-first-row gate, Opening exemption, test setup edits) | opus-reviewer (warm) | money gate; spec Tier 2 |
| 2026-12-16 | SP4.1 L5b review fixes (B4 Opening P&L only before first row; S7 exempt only Opening+AtDate / AtOriginalExempt; S8 exit text; nits) | sonnet-implementer (warm) | opus L5b REJECT B4 |
| 2026-12-16 | L5b round 2 re-review | opus-reviewer (warm) | after B4 fix |
| 2026-12-16 | L5b last items (InvariantCulture pin in period/kernel date formats + th-TH test; exit names January) | sonnet-implementer (warm) | opus round 2 APPROVE + culture finding |
| 2026-12-16 | SP4.1 L6 trial balance / GL / GJ / CSV (test-first) | sonnet-implementer (fresh) | report reads; opus review to follow (money tie-outs) |
| 2026-12-16 | Review SP4.1 L6 reports + diagnose flaky YearClose ∥ AtDate (period.closed) | opus-reviewer (fresh) | money tie-outs; flaky in L5 code |
| 2026-12-16 | SP4.1 L6 review fixes (B1 th-TH collection; S1 GJ filter; S2 golden; S4 RBAC paths; S5 TbGlTie + L-I29; S6 GL edges; S7 golden no-write; nits) | sonnet-implementer (warm) | opus L6 REJECT B1 |
| 2026-12-16 | L6 round 2 re-review | opus-reviewer (warm) | after B1 fixes |
| 2026-12-16 | SP4.1 L8 company create via API + retire superuser seeds (test-first) | sonnet-implementer (fresh) | spec designed; tenancy/idempotency/deploy -> opus review to follow |
| 2026-12-16 | Review SP4.1 L8 (tenancy, idempotency, deploy/CI seed removal) | opus-reviewer (fresh) | footgun: tenancy + deploy |
| 2026-12-16 | SP4.1 L8 review fixes (e2e auth rate-limit budget; runbook company create via BFF fetch; probe order; seed-ledger chained in migrator; validate-before-DB test; AgentHook; nits) | sonnet-implementer (warm) | opus L8 REJECT |
| 2026-12-16 | L8 round 2 re-review | opus-reviewer (warm) | after e2e/runbook fixes |
| 2026-12-16 | SP4.1 L7 code part (live routes 1-35 except 12, detail rendering, hybrid e2e, live-screen fixes) | sonnet-implementer (fresh) | frontend; e2e CI-only |
| 2026-12-16 | Review SP4.1 L7 code part (live route set, screens vs live shapes, tree fix, e2e, CI checks) | opus-reviewer (fresh) | release-critical live switch; escalated tier-2 awaits Ham opt-in |
| 2026-12-16 | SP4.1 L7 review fixes (e2e user onto a custom all-rights role, 200 asserts, CI checks split, nits) | sonnet-implementer (warm) | opus L7 REJECT |
| 2026-12-16 | L7 round 2 re-review | opus-reviewer (warm) | after e2e role fix |
