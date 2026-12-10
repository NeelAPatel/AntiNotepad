# Loop50-spiral-stop-r3 lens review

## Findings (proven)

1. **[major]** [codex-preview.ps1:74](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/tools/codex-preview.ps1:74>) and line 90 refuse existing reworked review briefs. For `Loop44b-2-limit-resume-r6-review-r2`, the code demands a card named `Loop44b-2-limit-resume-r6-review.md`; the [existing brief](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/tasks/Loop44b-2-limit-resume-r6-review-r2.md:3>) names the actual item card. A read-only preview reproduced the refusal. This conflicts with the [plan’s failure rule](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/reports/Loop50-spiral-stop-plan.md:45>) that the guard must not block r2 or read-only review tasks, and with the requested compatibility check. Preserve the item-card association for reworked review briefs while retaining the round limit.

## Pending rows

- None.

## Behavior changes check

- The report describes the new guard, but does not mention the refusal of existing reworked review briefs.
- The unchanged-approval fingerprint and check-mode paths are unchanged in the diff; a live resume was not run.

## Scope and plan check

- The three changed files are within the r3 brief. The prior heading-based finding is addressed under the user’s reserved-suffix decision, subject to the compatibility finding above.

## Unproven risks

- None.

## Checks run

- Read-only guard probe: ordinary item and r2 passed; r4 without a raise was refused; r4 with a bounded raise passed.
- Approve dry run refused `Loop1-demo-r4` with the rename instruction.
- Existing Loop50 audit, plan, round and review previews passed; the reworked Loop44b review preview failed as described.
- Inspected the round and review templates and the resume/check callers. No files were changed; repository-writing selftests were not rerun. Claude reported the outside-sandbox gate and selftests passed.

VERDICT: rework