# Loop55-findings-offload lens review

## Findings (proven)
1. [major] .coord/tools/codex-preview.ps1:227 - A failure after creating a repro worktree leaves it registered and does not print its path or removal command. For example, a missing/unreadable template fails at line 234; a preview error fails at line 241 after the brief is created. In the latter case a retry also fails at line 221 because the brief exists. There is no cleanup handler. This breaks the card's After 1 and first-time preview scenario (.coord/tasks/Loop55-findings-offload.md:35,52). Clean up newly created resources on failure, or print explicit recovery instructions and preserve a usable retry path.
2. [major] .claude/skills/next-task/phases.md:12 - The prescribed cheap test can be `scout -Repro`, but an ordinary Medium/High Findings scout has already created the same `<item>-audit.md`, and scout unconditionally refuses it (.coord/tools/codex-preview.ps1:220-221). Thus a later failed fix or unshown cause cannot use the suggested repro path without manually deleting or changing the existing brief, contrary to the non-overwrite promise and the cheap-test workflow. Card After 1 and 3: .coord/tasks/Loop55-findings-offload.md:35,39. Provide a separately named repro brief or a documented safe alternative.
3. [major] .claude/skills/next-task/SKILL.md:48 - The opening must include the already-generated scout preview, but lines 50-55 require a scan and delta as inputs to that audit when research exists. Scout immediately writes the brief and previews it; the generated template contains no scan or delta, and any subsequent edit changes the fingerprint and requires another preview. Consequently the first reply cannot simultaneously include the final preview before digging and include the required scan inputs. Card After 2: .coord/tasks/Loop55-findings-offload.md:38. Specify an ordering and input mechanism that satisfies both requirements.
4. [major] docs/planning.md:23 - The new rule requires a split offer for two independently shippable goals, while docs/loop-sessions.md:68 still limits the Plan offer to about three or more independent paths. A two-goal item meets one rule and fails the other; neither identifies precedence. This breaks card After 5 (.coord/tasks/Loop55-findings-offload.md:42). Align the split threshold and timing across both instructions.

## Pending rows
- None.

## Behavior changes check
Missing: failed scout setup can leave a registered worktree and an audit brief that blocks retries; the report lists no deviation or failure behavior.

## Scope and plan check
The changed loop files serve the plan. The split rule conflicts with an existing rule, and the opening scout conflicts with existing scan input requirements as described above. No unrelated product hunks found.

## Unproven risks
- Shell quoting for apostrophes in Windows paths was not exercised in a real Git Bash launch.

## Checks run
- `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest`: PASS; source inspection confirms repro worktree creation is stubbed in this test.
- Reviewed `git diff dev...HEAD`, card, implementer and gate reports, scout implementation, wrapper caller and related rules. No worktree was created and no Git metadata was written by this review.
- Real repro and desktop comparison remain assigned to the item chat by the card.

VERDICT: rework
