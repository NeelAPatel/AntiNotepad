# T33-release-runs-gate-r2: encoding hole, release procedure, time limits

Card: .coord/tasks/T33-release-runs-gate.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\T33-release-runs-gate
Role: terra, because small script, workflow and doc fixes.

User yes (2027-01-02): "Fix and re-review. One fix run at Codex Terra medium".

## What failed and why
1. `tools/release-check.ps1` accepts unchanged notes holding a non-plain character (a long dash): `git show` output is decoded with the console code page (437 on this PC), the file with UTF-8, so they differ.
2. `docs/releasing.md` and `docs/dev-loop.md` point at each other for moving main; the steps were dropped.
3. Neither job in `release.yml` has a time limit.
4. `tools/try-release.ps1`: when Silver is taken in the instant before launch, it says the trial did not run but not why.

## Fix
- 1: the comparison must not depend on the console's text encoding (a byte-order mark is not a change either). First add a `-SelfTest` case that runs under code page 437 with unchanged notes holding U+2014 (write the character by code, not as a literal), run it against the old comparison and record that it fails; then fix and record that it passes. Restore the console encoding afterwards.
- 2: `releasing.md` holds the whole procedure again. Restore from `git show dev:docs/dev-loop.md` ("Release") the steps that still apply: gate on dev, check `git merge-base --is-ancestor main dev`, move with `git branch -f main dev` (never check main out), annotated tag, push, check GitHub's main and tag show the same commit (an annotated tag needs `refs/tags/<tag>^{}`), and record the release in STATUS. Keep `dev-loop.md` pointing to it. Restore the blank line before "## Product identity" and drop the added trailing blank lines in `dev-loop.md` and `build-channels.md`.
- 3: `timeout-minutes: 30` on both jobs.
- 4: the early-exit message also says a Silver copy may have started, and to close it and try again.

## Files
- `.github/workflows/release.yml`
- `tools/release-check.ps1`
- `tools/try-release.ps1`
- `docs/releasing.md`
- `docs/dev-loop.md`
- `docs/build-channels.md`

Must not change: anything else, including product code and `gate.ps1`. No test-only exception in `release.yml`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | D | 1 | terra:medium | Fix 1: encoding | `release-check.ps1 -SelfTest` fails on the 437 case before the fix, prints PASS after |
| 1 | D | 2 | terra:medium | Fix 2: procedure | `releasing.md` lists every step |
| 1 | D | 3 | terra:medium | Fix 3, 4: limits, message | `try-release.ps1 -SelfTest` prints PASS |

Never switch, merge, commit or tag this repo, call GitHub or run the app. Offline only. Do not run `try-release.ps1` against a real exe. If the sandbox blocks a local check, report "could not run", finish the other steps, and Claude runs it.
Report `.coord/reports/T33-release-runs-gate-r2.md`, short: what changed, the failing-then-passing lines, checks run, deviations.
