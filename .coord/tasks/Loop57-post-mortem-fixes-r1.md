# Loop57-post-mortem-fixes-r1: finish the build

Card: .coord/tasks/Loop57-post-mortem-fixes.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop57-post-mortem-fixes

Rework round of `Loop57-post-mortem-fixes` (`docs/loop.md`). Read the item card first: its Plan, Files and "For Codex" section still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: terra, because the change is scripts and docs with one shared routine. Effort High by the step-up rule.

## Why this round
Two build runs ended with almost nothing built and no blocker.
- The first stopped because `codex-format.ps1 -SelfTest` did not exist. That is the expected starting state: creating it is step 2.
- The second did part of step 1 (`tools/format-lines.ps1`, already on disk with the `gate.ps1` call) and stopped after the gate's Tests step failed. That failure happens only inside your sandbox: Claude ran the same gate on this tree outside it and it passed (58 tests). Do not stop for it.

## Change to the plan
None.

## How to work
- Do all five steps in this one run. Do not end your turn after one step, and do not end it to report progress.
- If the gate's Tests step reports "Build FAILED" with 0 errors in your sandbox, note it in the report and carry on. Any other new gate failure is yours to fix.
- A check you cannot run (real `dotnet format`, `dotnet test`, packaging, the gate Format comparison that needs the real formatter) is not a reason to stop. Write the code and name the check for Claude.
- Keep the `gate.ps1` extraction; finish what step 1 still needs. `format-lines.ps1` may define or load whatever helpers it needs so the wrapper can call it without the gate.

## Files
Required: every file this round may change.
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-format.ps1`
- `tools/format-lines.ps1`
- `tools/gate.ps1`
- `tools/app-inputs.ps1`
- `global.json`
- `.coord/templates/item.md`
- `.coord/templates/findings.md`
- `docs/agents.md`
- `docs/planning.md`

Not yours: `.codex/agents/lens-reviewer.toml` (Claude's edit, keep it) and `.coord/tools/codex-run.loop57-copy.sh` (the wrapper running you; never touch it).

## Done means
Offline checks only.
- Every After line of the card is implemented.
- `pwsh -NoProfile -File .coord/tools/codex-format.ps1 -SelfTest` prints PASS.
- `pwsh -NoProfile -File tools/app-inputs.ps1 -SelfTest` prints PASS, if the script has that switch; otherwise its existing self-test.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop57-post-mortem-fixes-r1 -Offline` passes, apart from the sandbox-only Tests failure above.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | After 1.a: finish the shared routine | gate calls it; the wrapper can call it too |
| 1 | A | 2 | main | After 1, 1.b, 1.c: post-run check | `codex-format.ps1 -SelfTest` prints PASS |
| 1 | A | 3 | main | After 2, 2.a: test runner setting | `global.json` set; app-inputs self-test prints PASS |
| 1 | A | 4 | main | After 3, 3.a: brief wording | no ban line without the exception |
| 1 | A | 5 | main | After 4, 4.a: planning rules | both rules present |

Report: `.coord/reports/Loop57-post-mortem-fixes-r1.md`, in the card's report format.
