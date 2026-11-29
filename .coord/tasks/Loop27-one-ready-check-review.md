# Loop27-one-ready-check-review: review of Loop27-one-ready-check

Role: reviewer (fresh run, read-only). Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop27-one-ready-check` (branch `chore/Loop27-one-ready-check`, checked out; never switch, merge, commit or edit files except the report). Tier: Medium. Loop tools and text only, no product code.

## Inputs
- Card `.coord/tasks/Loop27-one-ready-check.md` (Plan "After", corrections, Files); report `.coord/reports/Loop27-one-ready-check.md`; gate `.coord/reports/Loop27-one-ready-check.gate.md` (PASS).
- Diff: `git diff dev...HEAD` (tools/merge-preflight.ps1 is the main change).

## Do
Review for bugs that matter: a check that can pass when it should fail, or fail when it should pass; READY printed with a gap; `-Ready` in an item worktree vs the director's plain run diverging; plan-bounds (nothing outside Files, `/merge-task` text untouched, no button or merge offer, Loop15 items not redone). Offline only; you may run `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest`. Report only proven findings with `file:line`, tagged [blocker], [major] or [minor].

## Write: `.coord/reports/Loop27-one-ready-check.review.md`
Findings, then one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
