# Loop50-spiral-stop-r2-review: re-review of round r2

Card: .coord/tasks/Loop50-spiral-stop.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop50-spiral-stop

Role: reviewer (fresh run, read-only). Branch `chore/Loop50-spiral-stop` (checked out; never switch, merge, commit or edit any file). Tier: Medium.

This is a re-review under `docs/stop-rules.md` (on this branch): check the earlier findings' fixes and the lines and paths each fix changed. A new major elsewhere counts only for data loss, acting without the user, or a safety break. Anything else goes under Pending rows.

## Inputs
- First review `.coord/reports/Loop50-spiral-stop.review.md` (3 majors) and round brief `.coord/tasks/Loop50-spiral-stop-r2.md`.
- Round report `.coord/reports/Loop50-spiral-stop-r2.md`. Round diff: `git diff 22f547e4..HEAD -- tools/merge-preflight.ps1 .coord/tools/codex-preview.ps1 .claude/skills/review-task/SKILL.md`.
- Claude ran outside the sandbox: full gate for `Loop50-spiral-stop-r2` PASS (build, selftest), `tools/merge-preflight.ps1 -SelfTest` PASS, `.coord/tools/codex-preview.ps1 -SelfTest` PASS. Do not rerun selftests that write git repos.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Finding 1: limits line numbers must equal the round review's numbered major or blocker findings | fixed or not, with file:line and a read-only probe |
| 1 | A | 2 | terra:medium | Finding 2: a task equal to its card ID is never a round; real rounds still need a raise from `-r4`; the new "round brief needs a Card line" refusal does not block existing briefs (round template, audit, plan and review briefs) | fixed or not; each existing brief shape checked |
| 1 | A | 3 | terra:medium | Finding 3: the plan-cause triage row in `.claude/skills/review-task/SKILL.md` matches `docs/stop-rules.md` | fixed or not |

## Do
Follow `.agents/skills/lens-review/SKILL.md`. Never change any file.

## Final message: the report
Never write a file. The lens-review format, at most 60 lines, plain words. End with one line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
