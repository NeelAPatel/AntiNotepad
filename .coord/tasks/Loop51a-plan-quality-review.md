# Loop51a-plan-quality-review: lens review of Loop51a-plan-quality

Card: .coord/tasks/Loop51a-plan-quality.md
Work folder: F:\\LocalVSProj\\Visual Studio Apps\\AntiQuickPad\\.claude\\worktrees\\chore\\Loop51a-plan-quality

Role: reviewer (fresh run, read-only for product code), because Medium builds get a separate review.
Branch: `chore/Loop51a-plan-quality` (already checked out; never switch, merge, commit or edit repo files except your report).
Tier: Medium

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Judge the diff against After 1-8 and Failure rules | every major names its card line |
| 1 | A | 2 | terra:medium | Try card texts against the new check | each hole or false refusal has a concrete text |
| 1 | A | 3 | terra:medium | Replaced instructions | each dropped or contradicting rule is named; report ends with a verdict |

## Inputs
- Item card; `.coord/reports/Loop51a-plan-quality.md`; `.coord/reports/Loop51a-plan-quality.gate.md`
- Diff: `git diff dev...HEAD` (read-only git is allowed)

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. This is a loop-only change: no app build.
Also check: rules the diff removed from `.coord/templates/item.md` and `docs/loop.md` lean rules 1-2 that are not restated in `docs/planning.md`; the two `.claude/skills/next-task` files agree with `docs/planning.md`.
`pwsh -NoProfile -File tools/approve.ps1 -Task Loop51a-plan-quality -Check` must write nothing.

## Severity
Follow [stop rules](../../docs/stop-rules.md): list every proven in-scope major and its card line. Put off-card findings under `## Pending rows`; they never start a fix.

## Write: `.coord/reports/Loop51a-plan-quality.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
