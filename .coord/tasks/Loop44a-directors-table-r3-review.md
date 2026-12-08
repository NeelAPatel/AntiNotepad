# Loop44a-directors-table-r3-review: lens review of the whole item

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table

Role: terra, because this is a normal review of a few loop scripts. Fresh run, read-only for everything but the report.
Branch: `chore/Loop44a-directors-table` (already checked out; never switch, merge, commit or edit any file but the report).
Tier: Medium

## Inputs
- Card (Request, Plan, Files, Contracts, Approve) and round briefs `.coord/tasks/Loop44a-directors-table-r2.md`, `-r3.md`.
- Reports `.coord/reports/Loop44a-directors-table.md`, `-r2.md`, `-r3.md`; gate `.coord/reports/Loop44a-directors-table-r3.gate.md`.
- Diff: `git diff dev...HEAD`. This item changes loop scripts, settings and docs, no product code.
- Use short commands with `login:false`. This is a review run: it is not finished until the report file exists.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item, over the whole diff (not only `product/`).
Look hardest at `tools/merge-guard.ps1` and `Get-Directors` / `Get-DirectorTitleMatch` in `tools/loop-common.ps1`:
- Can any non-director or retired chat get a guarded step allowed? Try healthy, broken, missing and unreadable lists.
- Can any input make the guard throw, which allows the step (its outer catch fails open)?
- Does a current director's normal `/merge-task` still work, including the merge that first brings in the list?
- AI-written slop in the diff (needless code, odd indentation, dead branches), as minor findings.
Prove findings with temporary probes under `build/Loop44a-directors-table-review` only, and delete that folder after.
Never launch AntiNotepad. Never run a real `git push`, `git merge` or `git branch` on this repository.

## Done means
Done means: `.coord/reports/Loop44a-directors-table-r3.review.md` exists in the lens-review format, every finding has evidence, and it ends with one verdict line.

## Write: `.coord/reports/Loop44a-directors-table-r3.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
