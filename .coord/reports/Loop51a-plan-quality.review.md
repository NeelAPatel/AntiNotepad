# Loop51a-plan-quality lens review

## Findings (proven)
1. [major] tools/approve.ps1:61 - Restricted paths can bypass the check. With `Codex:` followed by ``- `.\.claude\settings.json` `` or ``- `foo/../.claude/settings.json` ``, `Get-FileErrors` returns no error: it strips only `./` and matches only a restricted directory at the beginning. This breaks After 6, card line 38, which requires refusal of restricted paths outside Claude before launch. Normalize both separators and path components, or refuse noncanonical paths, before checking the restriction.
2. [major] tools/approve.ps1:37 - An uncited After bullet is ignored if it lacks a number. A Plan containing `- 1. Covered` and `- Unnumbered uncovered`, with a Steps row citing only `After 1`, produces no coverage error in a direct parser probe. After 6, card line 38, requires refusal of an After line no step cites. Reject unnumbered After bullets or include them in the coverage check.
3. [major] .claude/skills/next-task/SKILL.md:81 - The instruction to record the user's answer verbatim under Approve also applies to the newly listed `wait`, contradicting docs/planning.md:17, which requires leaving Approve unfilled. This breaks After 7, card line 39. Explicitly exclude wait from recording in Approve and follow the waiting procedure.
4. [major] .claude/skills/next-task/SKILL.md:69 - It directs the Medium/High Plan review before filling the Plan, Files, Contracts and For Codex fields at line 71. That directs review of an unfinished card, while docs/planning.md:12 says the Plan review judges contradictions and weak scenarios. This defeats the Plan review required by After 3, card line 35, and the checkable plan goal at line 17. Fill the draft card before the review and apply its findings before the check.

## Pending rows
- .coord/templates/item.md:16 and docs/loop.md:57 replace the rule that the ticket playback is at most five lines and the user corrects or approves it; docs/planning.md does not restate those limits or the correction step.
- .coord/templates/item.md:16 removes the explicit requirement that Your words, Change, Never and You will see are mandatory and other fields apply only when relevant; the fields remain in the template, but docs/planning.md does not restate that rule.
- .coord/templates/item.md:57 removes the explicit Files scope rule and the requirement to report other changed files as out-of-scope; the report template still requests that section, and the stop instruction still forbids out-of-scope changes.

## Behavior changes check
The report identifies check mode, read-only preview, normal approval and wait/launch documentation. It omits the changed planning and review workflow and the replacement of earlier ticket rules.

## Scope and plan check
Implementation hunks map to After 1-8; the card and planning/audit artifacts in the diff document the item. The two next-task files are explicitly assigned to Claude in card lines 71-73. The report says no deviations, but the removed instructions listed in Pending rows are not identified there. Normal approval's existing coverage parser is also used by the new check; the new check's coverage limitation is finding 2.

## Unproven risks
- Git status and index comparisons do not independently establish that every ignored or external file remains unchanged.

## Checks run
- Real `pwsh -NoProfile -File tools/approve.ps1 -Task Loop51a-plan-quality -Check`: PASS; missing-card check: refusal. Git porcelain status and index SHA-256 unchanged across both.
- `-ParserSelfTest`: PASS. In-memory calls to the actual parser demonstrated the path and unnumbered-bullet holes; a numbered uncited After was correctly refused.
- Compared the template and lean-rule deletions with docs/planning.md and both next-task files. No app build: loop-only review.
VERDICT: rework
