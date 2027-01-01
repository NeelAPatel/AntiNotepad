# Loop58-gate-build-reliability-r1: two proven review majors in the lock report

Card: .coord/tasks/Loop58-gate-build-reliability.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop58-gate-build-reliability

Rework round of `Loop58-gate-build-reliability`. Read the item card first: its Plan, Files, Failure rules and "For Codex" still apply.

Tier: Medium, as the card
Role: worker (`docs/agents.md`), because this fixes proven review majors and the step-up rule starts fixes at high.

## Why this round
`.coord/reports/Loop58-gate-build-reliability-review.review.md`:
1. `tools/lock-holders.ps1` path regex stops at an apostrophe inside a double-quoted path (`"C:\Users\O'Brien\obj\ref.dll"` reads as `C:\Users\O`). Match each quote pair, allowing the other quote inside. A single-quoted .NET message (`path 'C:\O'Brien\x.dll' is denied`) must also give the full path.
2. `tools/gate.ps1`: if loading the helper fails (`Add-Type`), the running-worker list is never printed. The fallback must work then too.
This is the only fix round for the lock report (user's limit): keep the change minimal and the script small.

## Change to the plan
None.

## Files
Codex:
- `tools/gate.ps1`
- `tools/lock-holders.ps1`

## Done means
- The self-test also covers a path containing an apostrophe, double-quoted and single-quoted, shown failing before the fix.
- A forced `Add-Type` failure still prints the worker list (or that it is unavailable); say how you forced it.
- `lock-holders.ps1 -SelfTest`: run it and report; inside the sandbox the Windows lookup is known to fail, so check the parsing part separately. Claude runs the full self-test outside.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop58-gate-build-reliability-r1 -Offline`. Known: `HoverControlTests.ToggleFamilyReversesFadeFromCurrentPaint` fails inside Codex runs only. If it is the only failure, record it, do not re-run or edit it, and finish the round.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | worker:high | After 2: apostrophe paths | parsing check returns the full path for both quote styles |
| 1 | A | 2 | worker:high | After 2: fallback when loading fails | forced failure prints the worker line |

Report `.coord/reports/Loop58-gate-build-reliability-r1.md`, short, in the card's report format.
