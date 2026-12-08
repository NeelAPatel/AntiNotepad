# Loop44a-directors-table-r4-review: re-review of the round-four fixes

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table

Role: terra, because this re-checks a small fix in two loop scripts. Fresh run, read-only for everything but the report.
Branch: `chore/Loop44a-directors-table` (already checked out; never switch, merge, commit or edit any file but the report).
Tier: Medium

## Inputs
- Card, brief `.coord/tasks/Loop44a-directors-table-r4.md`, report `.coord/reports/Loop44a-directors-table-r4.md`.
- Earlier review `.coord/reports/Loop44a-directors-table-r3.review.md` (finding 3 was kept as within plan).
- Gate `.coord/reports/Loop44a-directors-table-r4.gate.md`.
- Diff of the fix: `git diff 2a624846..HEAD -- tools`; whole item: `git diff dev...HEAD`.
- Use short commands with `login:false`. This is a review run: it is not finished until the report file exists.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item.
- Confirm findings 1, 2 and 4 of the earlier review are fixed.
- Search the new guard for any other path where this item adds an exception that lands in the outer fail-open catch for a
  chat that should be refused. Errors that already failed open on `dev` belong to Loop44r; name them under unproven risks.
- Check the fix did not change what a current director's `/merge-task` is allowed to do.
Prove findings with temporary probes under `build/Loop44a-directors-table-review` only. Never launch AntiNotepad. Never
run a real `git push`, `git merge` or `git branch` on this repository.

## Done means
Done means: `.coord/reports/Loop44a-directors-table-r4.review.md` exists in the lens-review format, every finding has evidence, and it ends with one verdict line.

## Write: `.coord/reports/Loop44a-directors-table-r4.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
