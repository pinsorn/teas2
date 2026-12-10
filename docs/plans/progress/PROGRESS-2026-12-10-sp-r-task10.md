# PROGRESS — SP-R Task 10 (TEAS 2 expected values), 2026-12-10

Ham's order (2026-12-10 02:16): "ทำ Task 10: scenario ที่ไม่ได้ capture จาก TEAS 1 ให้คำนวณจาก ruling และตัวบท ทุกค่ามีสูตรและอ้างที่มา".
Precedence amended by Ham 02:19: Ham ruling > ADR > opened statute > research > TEAS 1; research vs statute conflict → held + report.
Ham went to sleep ~03:00 ("ฝากด้วยนะ"); finish Task 10 to commit + push docs/sp-r, report, Task 11 waits for Ham.

## State (worktree `Y:\ClaudePlayground\T2-spr`, branch `docs/sp-r`, uncommitted)

- `fixtures/golden/teas2-expected/` — 33 files (S-03, S-06, S-07, S-11, S-14..S-17, S-19..S-34 incl. b variants).
- `fixtures/golden/README.md` — "Notes for Task 10" (run model, held meaning, shape changes, free text not compared,
  interim layout `layoutInterim`, Ham questions HQ-T10-1..4, payroll run month).
- `fixtures/golden/scenarios.json` — S-16 teas2Delta (one run, item 74); S-25 / S-25b capture += `sso`.
- `docs/plans/2026-10-14-sp-r-tax-research.md` — S-16 copy + dated note reworded.
- Gate: `node Z:/temp/claude/s/564354693704/scratchpad/t10check.mjs` (only S-14 expected) and `gates2.mjs`.

## Review history

- Round 1 (fresh opus): REJECT, 12 blocking — S-06/S-07 missing; ruled items held. Fixed.
- Round 2 (fresh opus): REJECT, 9 blocking — holds wider than the open field. Fixed.
- Round 3 (fresh opus): REJECT, 11 blocking — layout pinned by asserted positions (closed by `layoutInterim`),
  S-32 bank invariant, S-22 PIT vs run date, item 52 code, bonus SSO wage label.
- Fix round 3 dispatched to warm workers A / B / C. Then: warm round-3 reviewer re-checks only its B1–B11 against
  the amended README; only money-wrong / ruling-conflict blocks; if one survives, stop and report to Ham (no round 5).

## Round 3 follow-up (05:10 Bangkok)

- Fix round 3 applied (`layoutInterim`, S-32 clearing entry, S-22 January run + item 54 holds, HQ-T10-n items).
- Warm round-3 reviewer re-check: 10 of 11 resolved; REJECT on S-32 only (under net-only comparison the ruled 1%
  e-WHT rate was asserted nowhere). Closed by README bullet "Interim layout, comparison detail (round 4)": gross Dr
  and gross Cr per account, held paths inside `layoutInterim` drop that account / date. Last touches dispatched:
  A S-16 hold `journal[0].docDate`/`postingDate` (item 74); B S-22 note names SSO-year 8,750 → PIT 1,218.75;
  C scenarios.json S-31b `pnd50-pay` `"pays": "cit-payable"` + note.
- Remaining before commit: gate; warm round-3 reviewer confirms ONLY S-32 + the round-4 README rule (no new round);
  personal check; then the resume order below.
- Non-blocking residue to report to Ham: role-keyed nets assume TEAS 2 roles (ADR-0013 user-JV candidate has none);
  per-entry totals rely on the SP4.1 kernel enforcing Dr = Cr.

## Resume order

1. Gate (`t10check.mjs`, `gates2.mjs`).
2. Warm round-3 reviewer: re-check B1–B11.
3. Personal diff review (tracked diffs + held / notes / because dump).
4. Tick plan Task 10 Steps 1–3 with evidence; append ROUTING-LOG rows (draft in scratchpad `routing-t10.txt`).
5. Commit `test(golden): TEAS 2 expected values for G1-G4 and research deltas`, explicit file list; push docs/sp-r.
6. Report to Ham (Thai): results, my decisions (run model, interim layout, payroll run month), HQ-T10-1..4.
