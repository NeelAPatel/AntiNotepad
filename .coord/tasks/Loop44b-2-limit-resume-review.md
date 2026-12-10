# Loop44b-2-limit-resume-review: lens review of the whole item

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Role: terra (gpt-6.1-terra medium), fresh read-only review; Sol is not used unless the user asks.
Branch: `chore/Loop44b-2-limit-resume` (checked out; never switch, merge, commit or write any file). Tier: Medium.

**Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** Read the shell script instead.

## Inputs
- The card (Request, Plan, Check) and rounds `.coord/tasks/Loop44b-2-limit-resume-r2.md`, `-r3.md`; reports `.coord/reports/Loop44b-2-limit-resume*.md`.
- Diff: `git diff dev...HEAD -- .coord/tools docs/agents.md`

## Do
Follow `.agents/skills/lens-review/SKILL.md`, including the plan-bounds item. Attack especially:
- every path where a limit could still switch model, retry or auto-resume more than once;
- resume keeping the approved model, effort, sandbox, network and folder, and the approval check that cannot be skipped;
- the wrapper-to-feed seam: exit codes, output, parameters, and failures inside the `limit` or `resume` modes;
- broken or unreadable records, missing session files, no thread id, weekly limit, a stale reset time taken from another session;
- what the next two items (parts run one at a time; fix-round limits) will rely on.
Known already: reset times show no date, so a reset days away reads like today.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | review wrapper, feed and preview changes | findings with file:line |
| 1 | A | 2 | main | plan bounds and verdict | verdict line written |

## Final message: the review
Your final message is the report; never write it to a file. Each finding: severity, file:line, how it happens. End with one line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
