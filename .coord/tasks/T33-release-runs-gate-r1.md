# T33-release-runs-gate-r1: two launcher and draft-job flaws

Card: .coord/tasks/T33-release-runs-gate.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\T33-release-runs-gate
Role: terra, because two small script fixes.

User yes (2027-01-02): "Fix, then review". One fix run, Terra medium.

## What failed and why
1. `release.yml` draft job: the existing-release check calls `releases/tags/{tag}`, which returns published releases only. A re-run would add a second draft.
2. `tools/try-release.ps1`: it checks that Silver is free before unzipping. A Silver copy started after that takes the slot, the downloaded app exits, and the launcher still reports a finished trial.

## Fix
- 1: refuse when any release, draft or published, already has this tag (list releases with `--paginate`). Any failure to read the list refuses.
- 2: check the slot as late as possible before launch. If the launched app ends without having run as the trial (for example it ends within a few seconds), say the trial did not run and exit non-zero; never print the finished message. Still restore the Start with Windows entry. Cover that decision in `-SelfTest`.

## Files
- `.github/workflows/release.yml`
- `tools/try-release.ps1`

Must not change: anything else, including release checks, product code and `gate.ps1`. No test-only exception in `release.yml`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | B | 1 | terra:medium | Fix 1: existing draft | the workflow refuses a tag that already has a draft |
| 1 | B | 2 | terra:medium | Fix 2: trial not run | `try-release.ps1 -SelfTest` prints PASS |

Never switch, merge, commit, tag, call GitHub or run the app. Offline only. Do not run `try-release.ps1` against a real exe. If the sandbox blocks a local check, report "could not run", finish the other step, and Claude runs it.
Report `.coord/reports/T33-release-runs-gate-r1.md`, short: what changed, checks run, deviations.
