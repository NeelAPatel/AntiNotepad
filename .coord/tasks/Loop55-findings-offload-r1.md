# Loop55-findings-offload-r1: fix the four review majors

Card: .coord/tasks/Loop55-findings-offload.md
Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/loop/Loop55-findings-offload

Rework round. Read the card and `.coord/reports/Loop55-findings-offload.review.md` first; the card's Plan, Files and
"For Codex" rules still apply.

Tier: Medium
Role: worker (gpt-6.1-terra high), because the step-up rule applies to a code cause.

## Why this round
The review proved four majors: a failed `scout` leaves a worktree and brief behind; `scout -Repro` is refused once a
read brief exists; `scout` writes the brief without the scan inputs that `/next-task` requires; the split-offer rules
disagree.

## Change to the plan
None in scope. Exactly:
1. `scout` removes the brief and worktree it created if anything later fails, and prints the reason. It never removes
   a brief or folder that existed before.
2. A repro brief is named `<ID-slug>-repro-audit` (then `-repro2-audit`, the next free number), so it works beside the
   read brief. The read brief is still never overwritten.
3. If `.coord/research/<slug>.md` exists (slug = ID-slug without its leading ID), `scout` puts the scan path and the
   output of `tools/scan-delta.ps1 -Slug <slug>` in the brief before the preview; if that fails, `scout` refuses and
   writes nothing.
4. `docs/loop-sessions.md` "Split or linear": a split is also offered when two goals can ship apart or Build turns up
   an extra, matching `docs/planning.md`.
`-SelfTest` gets a case for each of 1 to 3 and still writes no `.git`.

## Files
- `.coord/tools/codex-preview.ps1`
- `docs/loop-sessions.md`
- `docs/planning.md`

## Done means
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` passes with the new cases.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop55-findings-offload-r1 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | scout cleanup, repro name, scan inputs, self-test | self-test prints PASS |
| 1 | A | 2 | main | align the split rule | gate passes |

Report: `.coord/reports/Loop55-findings-offload-r1.md`, in the card's report format.
