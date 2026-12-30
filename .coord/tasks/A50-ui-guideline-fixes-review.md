# A50-ui-guideline-fixes-review: lens review of A50-ui-guideline-fixes (re-review)

Card: .coord/tasks/A50-ui-guideline-fixes.md
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\A50-ui-guideline-fixes`

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `fix/A50-ui-guideline-fixes` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card (Request, Plan with "After" and "Must not change", Files, Contracts, Approve)
- Implementer report: `.coord/reports/A50-ui-guideline-fixes.md`
- Gate report: `.coord/reports/A50-ui-guideline-fixes.gate.md`
- Diff: `git diff c4192c09117b27e9098a9d5c9b8af2408a9d9dbd HEAD -- product docs`

## The first review's findings to re-check
Verdict was fix needed, three test gaps, no behavior bug found. Fixed in commit `623c0e4d`:
1. Presses were tested only through private helpers; a removed press handler could pass.
2. The sidebar gap click raised `Click` directly instead of going through the pointer.
3. The menu shortcut text was never asserted to exist, so its color check could pass with nothing to compare.
Judge each as fixed or not. The user has since passed the hand test.

The second review (in git history of the review report) found finding 1 partly open: the release check could pass with a
release handler removed. Fixed in the latest commit. The item chat broke all six release handlers and the check named
each. Judge this fix.

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Do not build unless you need to prove a
finding; never change files under `product/`, never launch or kill AntiNotepad.

## Severity
Follow `docs/stop-rules.md`: a re-review checks the fixes and the lines and paths they changed. A new major elsewhere
counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows`.

## Write: `.coord/reports/A50-ui-guideline-fixes.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | R | 1 | terra:medium | Re-check the three fixes and the lines they changed | Review file ends with a verdict |
