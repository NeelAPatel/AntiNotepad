# Loop44b-2-limit-resume-r6: a stop record is good for one resume

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Read the card (Plan, Check) and `.coord/reports/Loop44b-2-limit-resume-r5.review.md`. Never switch, merge or commit.

Tier: Medium
Role: terra (gpt-6.1-terra medium), because it is one state rule across the wrapper and feed script.

## Why
Safety must not depend on cleaning up after a failure. A record is retired **before** Codex starts, so a later failed delete or save leaves only a record that cannot be resumed.

## Rules for this run
- **Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** The item chat runs the shell and fake-`codex` checks after you. This is not a reason to stop.
- Finish every step. No other changes. Prefer deleting code to adding branches.

## Behavior to build
1. The record has a `used` flag. A new stop writes it false.
2. Before **any** Codex launch for a task and role, resume or fresh run, an existing record is saved with `used` true and `auto_resume_at` empty. If that save fails, Codex is not launched and the wrapper exits non-zero with one clear line. A fresh run must not change `resume_count`. A run refused before launch, and `CODEX_DRY=1`, change nothing.
3. `resume` refuses a record whose `used` is true.
4. Only a non-limit failure of a resume sets `used` false again, so the user can retry it (the existing refresh of the snapshot stays). A successful run still clears the record.
5. An unreadable existing record never blocks a fresh run if it can be removed; if it can be neither retired nor removed, do not launch.

Keep the r5 behavior otherwise. In `docs/agents.md`, replace the claim that a recording failure leaves no record with what is now true: it can leave a used record, which cannot be resumed.

## Change to the plan
None.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-feed.ps1`
- `docs/agents.md`

## Done means
Offline checks only.
- `-SelfTest` cases, failing on today's code: a record left behind after a resume that hit a second limit, with the delete failing, is refused (hold the file open without delete sharing, or an equivalent real failure); a used record is refused; a non-limit failed resume can be retried; retiring that fails blocks the launch.
- Both `-SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r6 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | used flag: retire before launch, refuse used | selftest cases pass |
| 1 | A | 2 | main | retry after non-limit failure, docs, checks | selftests and gate pass |

Report: `.coord/reports/Loop44b-2-limit-resume-r6.md` with these headings: Summary, Change list, Behavior changes, Out-of-scope files, Plan deviations, Checks run, Hand checks.
