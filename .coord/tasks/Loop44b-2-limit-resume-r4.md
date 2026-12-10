# Loop44b-2-limit-resume-r4: fix the five review findings by these rules

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Read the card (Plan, Check) and `.coord/reports/Loop44b-2-limit-resume-review.review.md`. Never switch, merge or commit.

Tier: Medium
Role: terra (gpt-6.1-terra medium), because the findings are located and each rule is written out below.

## Rules for this run
- **Git Bash cannot start in your sandbox. Do not run `bash` or `codex`, and never ask to run anything outside the sandbox.** The item chat runs the shell and fake-`codex` checks after you. This is not a reason to stop.
- Finish every step. No other changes. Prefer deleting code to adding branches.

## Behavior to build
1. **Reset time.** Delete `Get-NewestOtherUsage` and its selftest: never read another session for a reset. Order: (a) this attempt's own readings, windows at 100% used, latest reset that is still in the future; (b) the "try again at h:mm AM/PM" in this attempt's error; (c) unknown. A reset already past never counts. Usage with no own reading shows "unknown".
2. **Approved settings.** `resume` refuses unless the record's model, effort, sandbox, network and work folder equal the settings the approval check computes for this role and brief now. Have `codex-preview.ps1 check` report them if needed.
3. **Failures inside limit handling.** In `codex-run.sh`, `limit` exit 0 = limit, 1 = not a limit, anything else = limit handling failed: print one `LIMIT-ERROR:` line naming the log and saying nothing will resume by itself, keep any record, exit non-zero. Same on the resume path. If only the file snapshot fails, still print the alert, with `LIMIT: wait-for-user`.
4. **Unknown reset.** Never auto-resumes. `resume` is allowed only with `CODEX_RESUME_EARLY=1` (the user's own request); the other refusals still apply.
5. **One automatic resume.** Each stop record gets a new `stop_id`. `wait` remembers it and, when time is up, re-reads the record: if it is gone, has another `stop_id`, or its automatic resume is used or cleared, print `WAIT: cancelled` and exit. Otherwise print the resume command with `CODEX_RESUME_AUTO=<stop_id>`. A resume with that variable refuses unless the id matches and the automatic resume is unused. **Any** resume, automatic or manual, clears the automatic one before launching Codex.
6. **Dates.** Every reset or resume time shown to the user includes the date when it is not today (e.g. "Dec 10 2:38 AM").

Update `docs/agents.md` to match.

## Change to the plan
None.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-feed.ps1`
- `.coord/tools/codex-preview.ps1`
- `docs/agents.md`

## Done means
Offline checks only.
- `-SelfTest` has a case per rule, failing on today's code: past or other-session reset ignored; changed model in a record refused; snapshot failure still alerts; unknown reset resumes only on request; timer cancelled after a manual resume and after a newer stop; date shown for a later day.
- Both `-SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r4 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | rules 1, 4 and 6: reset choice, manual resume, dates | selftest cases pass |
| 1 | A | 2 | main | rules 2 and 3: approved settings, limit errors | selftest cases pass |
| 1 | A | 3 | main | rule 5, docs, checks | selftests and gate pass |

Report: `.coord/reports/Loop44b-2-limit-resume-r4.md`, in the card's report format.
