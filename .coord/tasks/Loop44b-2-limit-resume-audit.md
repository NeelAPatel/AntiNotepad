# Loop44b-2-limit-resume-audit: findings for Loop44b-2-limit-resume

Card: .coord/tasks/Loop44b-2-limit-resume.md
Role: quick, a read-only check of three scripts and a findings draft.
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Read-only. You run in the main checkout on `dev`: never switch, merge, commit or write any file. Never launch or kill AntiNotepad. Offline only.
Read `AGENTS.md`, the card, and `.coord/reports/Loop44b-2-limit-resume-findings.md` (a draft to attack, not to trust).

## Answer these
1. Which draft claims are wrong or unproven? Give file:line.
2. What did the draft miss: callers of `codex-run.sh`, `codex-feed.ps1`, `codex-preview.ps1`; shared files (logs, `.ok` records, `usage.tsv`, temp copies); the watcher at a limit stop or a resume?
3. What breaks if a run is resumed rather than relaunched: step markers, changed-file snapshot, result file, run number, approval fingerprint, timeout?
4. How should "files changed while waiting" be detected, including files that were already dirty before the run?
5. How can each Done-when point be shown with a fake `codex`, offline?
6. Smallest change that meets the card, and its riskiest part.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | check the draft findings against the code | questions 1-2 answered |
| 1 | A | 2 | main | resume, changed files, offline proof | questions 3-5 answered |
| 1 | A | 3 | main | recommend | question 6 answered |

## Final message: the report
Your final message is the report; never write it to a file. Short, each claim with evidence. End with `READY: yes` or `READY: no - <what is missing>`.
