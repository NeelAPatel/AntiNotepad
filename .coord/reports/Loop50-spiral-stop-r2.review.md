# Loop50-spiral-stop-r2 lens review

## Findings (proven)

1. **[major]** [codex-preview.ps1:74](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/tools/codex-preview.ps1:74>) still refuses an item whose own ID ends in `-r4` if its card lacks `## Approve` or `## Request`. For example, an item card in Findings can have `## Request` and `## Files` but no `## Approve` yet; the missing-`Card:` check refuses it before resolving the card ID. A read-only probe reproduced the refusal. This violates the [failure rule that the Task itself is never blocked](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/reports/Loop50-spiral-stop-plan.md:45>). Distinguish the item card from a round brief without requiring later phase headings, while retaining the raise check for real rounds.

## Pending rows

- None added. The first review’s wiki wording remains pending.

## Behavior changes check

The report describes the changed limits comparison, card-relative round detection and missing-`Card:` refusal. The item-card exception above remains incomplete.

## Scope and plan check

The reviewed changes are within the plan. The limits fix compares the recorded set with numbered major and blocker findings; the plan-cause triage row now matches the stop rules.

## Unproven risks

- None added.

## Checks run

- Read-only limits probe: exact `1, 2` matched; `999` and `1` did not.
- Read-only card-guard probe: an `-r4` item card without `## Approve` was refused; adding both headings avoided that refusal. Code inspection confirms a real `<card ID>-r4` round still requires a raise.
- Checked the round template and current audit, plan and review briefs: each names its card. The older `Loop31-codex-launch-preview-r4` brief lacks a `Card:` line and would be refused by the new rule.
- Compared the triage row with `docs/stop-rules.md`. No files were changed; repository-writing selftests were not rerun. The supplied full gate and both selftests were reported PASS by Claude.

VERDICT: rework