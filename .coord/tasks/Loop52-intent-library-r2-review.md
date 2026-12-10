# Loop52-intent-library-r2-review: lens review of the intent library

Card: .coord/tasks/Loop52-intent-library.md
Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/docs/Loop52-intent-library

Role: reviewer (gpt-6.1-terra medium). Branch `docs/Loop52-intent-library` is checked out: never switch, merge or commit; edit nothing except your report.
Tier: Medium

## Inputs
- Item card and round brief `.coord/tasks/Loop52-intent-library-r2.md`
- Reports `.coord/reports/Loop52-intent-library.md` and `-r2.md`
- Diff: `git diff dev...HEAD`
- The item chat's gate run outside the sandbox passed offline (build, selftest, scope, loop-lint). Do not rebuild the app.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including plan bounds. Judge also: every entry in `docs/intent/` against its linked source and the real code (a token, setting or file it names must exist and be the one that governs that behavior), the card's Never lines and Failure rules.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major with its card line. Off-card findings go under `## Pending rows`.

## Write: `.coord/reports/Loop52-intent-library-r2.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Review the diff and every entry against its source | report ends with a VERDICT line |
