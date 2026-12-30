# Loop55-findings-offload-review: lens review of Loop55-findings-offload

Card: .coord/tasks/Loop55-findings-offload.md

Role: reviewer (gpt-6.1-terra medium), fresh run, read-only for the built files.
Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/loop/Loop55-findings-offload
Branch: `loop/Loop55-findings-offload` (checked out; never switch, merge, commit or edit the reviewed files).
Tier: Medium

## Inputs
- The card; the implementer report `.coord/reports/Loop55-findings-offload.md`; the gate report beside it (`.gate.md`).
- Diff: `git diff dev...HEAD` (loop files only; no product code).

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Look hardest at `scout` in real use
(failure part way, leftover worktree or brief, printed commands, quoting of paths with spaces) and at rule lines that
contradict each other. `-SelfTest` must not write any `.git`. Never run `git worktree add`.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major and its card line; off-card findings go under
`## Pending rows`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Review the diff against the card | Report ends with a VERDICT line |

## Write: `.coord/reports/Loop55-findings-offload.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
