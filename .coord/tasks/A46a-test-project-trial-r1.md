# A46a-test-project-trial-r1: fix the two review findings

Card: .coord/tasks/A46a-test-project-trial.md
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A46a-test-project-trial`

Rework round of `A46a-test-project-trial` (`docs/loop.md`). Read the item card first: its Plan, Files and "For Codex" section still apply.

Tier: Medium, same as the card.
Role: terra, because it is a two-file fix inside the approved plan.

## Why this round
Separate review (2026-12-31), verdict rework:
1. Major: `.github/dependabot.yml` has three separate groups, but the app, tests and vendored editor reference each other and each pins an Avalonia package, so one updated alone gives a NuGet downgrade error. Use one `nuget` entry with `directories` covering all three, `target-branch: dev`, monthly, and one group matching `Avalonia*`; group the other packages together. Check the keys against GitHub's Dependabot options reference.
2. Minor: `tools/gate.ps1` Format can report PASS when `dotnet format` fails, because a nonzero exit counts only when the combined output is empty. Judge each project's exit code and diagnostics separately; report the step as it reported failures before (WARN "could not run") when the output of a failed run holds no diagnostic lines.

## Change to the plan
None.

## Files
- `.github/dependabot.yml`
- `tools/gate.ps1`

## Done means
Offline checks only.
- One Dependabot entry as above.
- A failed `dotnet format` with unreadable output no longer reports PASS; show it once with a temporary fault, then remove the fault.
- Build 0 warnings, `SELFTEST PASS`, Tests PASS. `pwsh -NoProfile -File tools/gate.ps1 -Task A46a-test-project-trial-r1 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Fix both findings and run the gate | gate prints GATE: PASS; fault run does not print Format PASS |

Report: `.coord/reports/A46a-test-project-trial-r1.md`, in the card's report format.
