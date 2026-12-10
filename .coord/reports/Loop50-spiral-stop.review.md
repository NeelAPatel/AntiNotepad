# Loop50-spiral-stop lens review

## Findings (proven)

1. **[major]** [merge-preflight.ps1:310](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/tools/merge-preflight.ps1:310>) accepts any syntactically valid finding numbers without comparing them to the review. A read-only regex probe showed `findings: 999` matches even when finding 999 is not open. READY can therefore pass with the wrong limits, contrary to [plan lines 24 and 41](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/reports/Loop50-spiral-stop-plan.md:24>). Compare the recorded numbers with the review’s open findings and refuse mismatches.

2. **[major]** [codex-preview.ps1:23](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/tools/codex-preview.ps1:23>) treats a valid item named `Loop1-example-r4` as a fourth fix round even when it is the item itself. A read-only regex probe confirms the match; without a raise line, preview refuses the initial task. This breaks the [failure rule that the Task itself is never blocked](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/reports/Loop50-spiral-stop-plan.md:45>). Identify the round relative to the actual item card.

3. **[major]** [review-task/SKILL.md:77](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.claude/skills/review-task/SKILL.md:77>) still directs every plan-caused failure to a new user approval. For a correction within the approved scope, this conflicts with the adopted rule that Claude fixes the card first and the build decides matters outside the ask list: [plan lines 22 and 30](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/.coord/reports/Loop50-spiral-stop-plan.md:22>). Align the triage route with the stop and ask rules.

## Pending rows

- [Triage-and-Lessons.md:15](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/docs/wiki/Triage-and-Lessons.md:15>) and [Parallel-and-Branches.md:44](</F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/chore/Loop50-spiral-stop/docs/wiki/Parallel-and-Branches.md:44>) retain the old plan-approval route; the wiki diagrams also show it.

## Behavior changes check

The report lists the principal changes and explicitly discloses the finding-number limitation. The full gate report says PASS, but its recorded head is dirty, so it is not a clean-tip preflight record.

## Scope and plan check

The remaining After lines and failure rules were checked against the diff; the proven exceptions are above. The reported implementation files are within the approved plan.

## Unproven risks

- None added.

## Checks run

- Read-only code-path and regex probes: unrelated limits numbers match; the item-name collision matches; `-r3` and `-r4-audit` follow the intended patterns.
- Bounded raises, resume’s `check` path, and overlap ancestry/status handling inspected; no further bypass proven. No Git-writing selftests rerun.
- Stale wording searched in the requested directories. `git diff --check dev...HEAD` reports trailing whitespace in the plan-review report; the working tree is clean.

VERDICT: rework