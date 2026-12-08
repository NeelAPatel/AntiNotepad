# Loop44b-1-run-report-r4

## 1 Summary
Fixed eight run reporting and preview findings using offline fixtures.

## 2 Change list
- Failover: the limit branch skipped the exit writer; upstream the attempt returned 4, downstream the watcher saw an unfinished log. It now records the exit before following the next tier.
- Missing feed: an empty step list looked complete; upstream a missing log returned no steps, downstream exit 0 appeared finished. The verdict is incomplete and steps unknown.
- Restored file: comparison only visited currently dirty paths; upstream the snapshot contained the prior hash, downstream a now-clean file disappeared. Compare snapshot paths too.
- Watch state: alert files had no completion cleanup; upstream alerts persisted their keys, downstream files accumulated. Results and watchers clear state on completed attempts.
- Late watcher: completed startup logs were ignored forever; upstream there was no launch deadline, downstream a finished run left a watcher waiting. A five-second grace allows a new launch or fallback, then exits quietly.
- Marks: Unicode symbols depended on output encoding; upstream status emitted symbols, downstream pipes garbled them. ASCII marks survive piping.
- Run count: the ledger filter required an exact task name; upstream rounds and reviews have suffixes, downstream the preview undercounted. Count the base item and specified suffixes only.
- Goal: preview cut at a sentence and then a character limit; upstream the full Plan goal was available, downstream the cell lost text. Show the full goal.

## 3 Behavior changes
The watcher follows a later attempt after an earlier exit and never signals the run. Completed logs receive a five-second grace for a new launch. A missing feed cannot produce a finished verdict.

## 4 Out-of-scope files
None changed. The existing untracked rework brief was present before this work. STATUS stays in the main checkout under the item chat's ownership per docs/loop.md; this branch does not edit it.

## 5 Plan deviations
None.

## 6 Checks run
- Feed and preview `-SelfTest`: pass, including offline regression fixtures.
- `tools/gate.ps1 -Task Loop44b-1-run-report-r4 -Offline`: pass; existing budget warnings for lessons and the item card.

## 7 Not checked
Git Bash syntax check was refused by the sandbox (CreateFileMapping, Win32 error 5). No Codex or AntiNotepad process was launched; no live run was checked.
