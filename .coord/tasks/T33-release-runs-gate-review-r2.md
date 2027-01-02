# T33-release-runs-gate-review-r2: lens re-review

Card: .coord/tasks/T33-release-runs-gate.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\T33-release-runs-gate

Role: reviewer (fresh run, read-only), because the card plans a separate Codex review.
Branch: `chore/T33-release-runs-gate` (already checked out; never switch, merge, commit or edit files).

## Inputs
- Item card: Request, Plan "After", "Must not change", "Failure rules", Approve (all three user messages), Check.
- Diff: `git diff dev...HEAD -- .github tools docs`

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Look hardest at:
- Can any path publish publicly, make a draft after a refused or skipped check, or skip or loosen a check in `release.yml`?
- Will the two-job workflow work on a real tag on a GitHub Windows runner, including in a private copy of this repo?
- Can `try-release.ps1` open the real notes, disturb the installed copy, or leave the Start with Windows entry changed?
- Do the docs give steps that work as written, and do `releasing.md` and `dev-loop.md` agree?

An earlier review said rework (card "Check"); confirm its two findings and the four fixes in the latest Approve message are resolved, then review the whole diff again. Already checked by Claude, do not re-prove: both self-tests PASS; offline gate PASS; a real failing gate was refused; the release-list lookup finds an existing tag on a real repo; unchanged notes with a long dash are refused under code pages 437 and 65001. Known and accepted: GitHub grants write per job, so the draft job's download step has it too.

Nothing may be run against GitHub, and no app may be launched. Offline only.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major with its card line. Put off-card findings under `## Pending rows`.

## Report
Read-only: give the whole review as your final message, ending with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | C | 1 | terra:medium | After 1-6: review the diff | the review ends with a VERDICT line |
