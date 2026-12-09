# troubles-wiki.md — project-specific known issues

Workers: when you hit an unexpected error, **grep this file for the symptom
FIRST** — before debugging from scratch and before asking the orchestrator.
If your issue is here, apply the known fix and move on.

Adding entries: when you confirm a NEW root cause that future workers in
this repo could hit again, append an entry (worker appends, orchestrator
curates at diff review). Project-specific lessons live here; lessons that
apply to every project belong in the agent/template files instead.

Entry format — terse, greppable by symptom:

```
## <one-line symptom, as it appears in errors/logs>
- **Root cause:** <what actually broke>
- **Fix:** <what to do>
- **Seen:** <date, task>
```

---

<!-- entries below — newest on top -->

## gh pr checks --watch exit code is NOT a pass signal
- **Symptom:** `gh pr checks <n> --watch --fail-fast` exits 0 while a check has FAILED; an exit-code-gated merge proceeds on red (merged a red main, 2026-07-07).
- **Root cause:** the watch subcommand's exit status does not reflect the aggregate check conclusion.
- **Fix:** after any watch, re-run plain `gh pr checks <n>` and READ each line's pass/fail text before merging. Never gate a merge on watch's exit code.

## StringBuilder.AppendLine breaks cross-platform text snapshots (.NET)
- **Symptom:** CSV/text endpoint passes tests on Windows dev, fails on Linux CI ("expected N lines, found 1") or vice versa.
- **Root cause:** `AppendLine` emits `Environment.NewLine` — `\r\n` on Windows, `\n` on Linux. Fixed-delimiter consumers (RFC 4180 CSV, snapshot tests) break on the other OS.
- **Fix:** emit the delimiter explicitly: `sb.Append(x).Append("\r\n")`.

## TEAS 1 (712db15) will not build for the golden capture: NU1902 / NU1903
- **Symptom:** `dotnet run --project src/Accounting.Api` in TEAS-Project stops with `error NU1902` / `error NU1903: Warning As Error: Package 'System.Security.Cryptography.Pkcs' ... has a known ... vulnerability` (also `.Xml`) (2026-12-09).
- **Root cause:** NuGet audit now flags those package versions, and TEAS 1 treats warnings as errors. TEAS 1 is reference only and is never edited.
- **Fix:** add `-p:NuGetAudit=false` to the `dotnet run` for the local loopback capture build only (plan SP-R Task 9 Step 2).

## Second TEAS 1 onboarding fails with 409 `already_configured`
- **Symptom** (read from the code 2026-12-09, not yet hit): `run.mjs --onboard` on a fresh TEAS 1 database gets 409 `already_configured` from `POST /system/setup/instance-keys`.
- **Root cause:** the instance-secrets file at `InstanceSecrets__Path` survives the database; it already holds an MFA key, and TEAS 1 refuses to rotate it (`InstanceSetupEndpoints.cs:134-143`).
- **Fix:** give every capture run a new database AND a new secrets path (plan SP-R Task 9 Steps 1–2: `teas_golden_runN`, `instance-runN`).
