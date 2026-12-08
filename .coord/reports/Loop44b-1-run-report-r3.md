# Loop44b-1-run-report-r3

## 1 Summary
Fixed real-feed activity, usage, UTC dates, watcher alert persistence and current-run selection. Offline checks passed; wrapper execution remains unchecked because Git Bash was refused by the sandbox.

## 2 Change list
- Feed: real-shaped fixtures, activity from log write time, rollout lookup, UTC-preserving JSON, per-run alert memory, current-run selection, and bounded single-line output.
- Preview: preserve UTC in session timestamps and check record age.
- Wrapper: identify each attempt and print the final limit result once.
- Agents guide: describe watcher restart behavior.

## 3 Behavior changes
1. Silence: timestamp-free events were assigned read time; upstream is the JSON feed and log write time, downstream are status age and silence alerts. The log write time now represents activity; command start remains unknown when absent.
2. Usage: the lookup expected a bare thread filename; upstream is the thread ID and rollout session file, downstream is the remaining-usage result. The lookup matches rollout filenames.
3. Times: JSON date conversion followed by string casting lost UTC information; upstream is wrapper and session UTC timestamps, downstream are elapsed time and preview record age. JSON timestamps remain strings until explicitly parsed.
4. Repeated alerts: watcher state was process-local; upstream are repeated failures and silent stretches, downstream is the restarting item chat. Alert keys persist per run, with log activity distinguishing later silence.
5. Old logs: watcher aggregated all roles and accepted any exit; upstream are task role logs, downstream is watcher lifetime and alerts. It selects a current log and waits for an old completed log to be rewritten.

## 4 Out-of-scope files
Existing r2 changes remain. The gate wrote its ignored gate report. No item card or shared STATUS was edited; STATUS belongs to the item chat in the main checkout.

## 5 Plan deviations
The first real-shaped fixture runs against r2 failed for usage and preview age before implementation. The five individual cases were not all run against untouched r2 before fixing; later isolated defect mutations confirmed silence, usage, restart and old-exit regressions. The UTC duration mutation was inconclusive in this environment. This does not substitute for the requested five separate pre-fix failures.

## 6 Checks run
- Feed and preview self-tests: PASS, including timestamp-free events, UTC timestamps, rollout filename, restarted alerts, later silence, old role and delayed rewrite.
- Offline gate: PASS; existing lessons and item-card budget warnings. The gate reports one tracked changed file; it does not establish scope coverage for untracked files.
- git diff --check: PASS, with Git's existing CRLF conversion warning for the wrapper.

## 7 Not checked
Git Bash was refused by the sandbox (CreateFileMapping access denied), so wrapper syntax and simulated final fallback execution were not checked. No Codex or AntiNotepad run, network or live session was used. No independent Codex review was run.
