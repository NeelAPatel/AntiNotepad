# Loop44b-2-limit-resume-review-r2: re-review after fix round r4

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Role: terra (gpt-6.1-terra medium), fresh read-only review; Sol is not used unless the user asks.
Branch: `chore/Loop44b-2-limit-resume` (checked out; never switch, merge, commit or write any file). Tier: Medium.

**Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** Read the shell script instead.

## Inputs
- The card (Request, Plan, Check) and rounds `.coord/tasks/Loop44b-2-limit-resume-r2.md`, `-r3.md`, `-r4.md`; earlier verdict `.coord/reports/Loop44b-2-limit-resume-review.review.md`; reports `.coord/reports/Loop44b-2-limit-resume*.md`.
- Diff: `git diff dev...HEAD -- .coord/tools docs/agents.md`

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. First check each of the five earlier majors and the missing date: fixed or not, with file:line. Then look only for defects r4 added or left on these paths: an early or second resume, a changed model or setting at resume, a limit-handling failure that reads as success or "not a limit".
Known already, judge severity: resume needs the launch's `CODEX_*` settings but the printed command and `docs/agents.md` omit them; a failed snapshot with no earlier stop leaves no record to resume.
Report as major only what can cause a wrong resume, a model switch, a lost stop or a missed "Done when" point.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | review wrapper, feed and preview changes | findings with file:line |
| 1 | A | 2 | main | plan bounds and verdict | verdict line written |

## Final message: the review
Your final message is the report; never write it to a file. Each finding: severity, file:line, how it happens. End with one line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
