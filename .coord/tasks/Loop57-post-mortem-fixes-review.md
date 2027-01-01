# Loop57-post-mortem-fixes-review: lens review

Card: .coord/tasks/Loop57-post-mortem-fixes.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop57-post-mortem-fixes

Role: reviewer (fresh run, read-only for the change itself), because the card plans a Codex review.
Branch: `chore/Loop57-post-mortem-fixes` (already checked out; never switch, merge, commit or edit the reviewed files).
Tier: Medium

## Inputs
- Item card (Request, Plan with "After" and "Must not change", Files) and the round brief `.coord/tasks/Loop57-post-mortem-fixes-r1.md`
- Report: `.coord/reports/Loop57-post-mortem-fixes-r1.md`
- Diff: `git diff dev...HEAD` (scripts, settings and docs; there is no product code)

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Look hardest at `.coord/tools/codex-run.sh`
and `.coord/tools/codex-format.ps1`: every exit path, every file the formatter may rewrite, and what the result says when
something could not be checked. Bash cannot start in your sandbox; read the shell script instead.

Already known, and going into the next fix run. Do not spend effort re-proving these; list other findings:
- The self-test mocks the classification and does not drive the real wrapper.
- A limit-handling error now exits with Codex's code instead of 3.
- "problems left" includes lines the item did not change, and the result line is very long.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major with its card line. Put off-card findings under `## Pending rows`.

## Files
- `.coord/reports/Loop57-post-mortem-fixes-review.review.md`

## Write: `.coord/reports/Loop57-post-mortem-fixes-review.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
