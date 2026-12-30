# Loop56-codex-sandbox-sdk-pin-review: lens review of Loop56-codex-sandbox-sdk-pin

Card: .coord/tasks/Loop56-codex-sandbox-sdk-pin.md

Role: reviewer (fresh run, read-only). Branch `loop/Loop56-codex-sandbox-sdk-pin` (already checked out; never switch, merge, commit or edit repo files other than your report).
Tier: Medium
Work folder: `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/loop/Loop56-codex-sandbox-sdk-pin`

## Inputs
- Item card (Request, Plan "After" and "Must not change", Files, Approve): `.coord/tasks/Loop56-codex-sandbox-sdk-pin.md`
- Implementer report: `.coord/reports/Loop56-codex-sandbox-sdk-pin.md`
- Gate report: `.coord/reports/Loop56-codex-sandbox-sdk-pin.gate.md`
- Diff: `git diff dev...HEAD -- global.json tools .claude`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | gpt-6.1-terra:medium | Review the pin, the two scripts and the skill text, especially script folder handling and failure paths | report ends with a VERDICT line |

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Never run `tools/install.ps1` or `tools/package-release.ps1` for real and never launch or kill AntiNotepad. Offline only. Claude already ran, outside the sandbox: `tools/setup.ps1` (selftest pass) and `.coord/research/Loop56-script-folder-check.ps1` from the main checkout (PASS for both scripts, stub dotnet).

## Severity
Follow [stop rules](../../docs/stop-rules.md): list every proven in-scope major and its card line. Put off-card findings under `## Pending rows`.

## Write: `.coord/reports/Loop56-codex-sandbox-sdk-pin.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
