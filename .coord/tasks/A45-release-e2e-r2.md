# A45-release-e2e-r2: finish the blocked build

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Rework round of `A45-release-e2e` (`docs/loop.md`). Read the item card first: its Plan, Files and "For Codex" section
still apply unless this file says otherwise.

Tier: High
Role: terra, because this is the card's Build row, run once more after a sandbox stop

## Why this round
The first run stopped in step 1: `dotnet build` failed in the Codex sandbox (access denied on a .NET compiler pipe).
Claude built the draft outside the sandbox: 0 warnings, 0 errors. The selftest has not run. Steps 2 and 3 are not started.

## Change to the plan
You do not have to build or run anything. Try the build once; if the pipe is denied, do not ask to leave the sandbox
and do not stop: finish all steps by reading code. Claude builds and runs the selftest and gate afterwards.
The draft `product/AntiNotepad/SelfTest/Upgrade.cs` and its row in `Contracts.cs` are uncommitted in this checkout:
check them against the v0.7.2 source (`git show v0.7.2:<path>`) and fix what differs from the card's After lines.
The check must cover the card's listed inventory and must run as part of `--selftest`.

## Files
- `product/AntiNotepad/SelfTest/Upgrade.cs`
- `product/AntiNotepad/SelfTest/Run.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/AppInfo.props`
- `.github/release-notes-template.md`
- `docs/feature-register.md`

## Done means
Offline checks only.
- All three After lines of the card are written; the report says what was compiled or run and what was not.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | After 2: check and fix the upgrade selftest | Matches v0.7.2 formats and the card's inventory |
| 1 | A | 2 | main | After 1: version 0.8.0 and release notes | Both files changed |
| 1 | A | 3 | main | After 3: feature register from the feature table | Register replaced |

Report: `.coord/reports/A45-release-e2e-r2.md`, in the card's report format.
