# Loop44b-1-run-report: design (read with the card)

## Data
- **Steps table**, in a brief under `## Steps`: `| Set | Part | Step | Who | What | Done when |`. Step numbers are 1..n. Who = `main` or a subagent name with its criteria.
- **Run state**, derived from the feed on demand, never stored by Codex: thread id; each step `todo | started | done`; command in progress and since when; time of last event; failed commands counted by (command, exit code); turn errors; tokens.

## Preview (`codex-preview.ps1 preview`)
Markdown, pasted outside a code block. Heading `## Plan for approval`; a two-column summary (goal, role/model/effort, every fallback with effort, run number for this item from `usage.tsv`, sandbox, network, time estimate, Codex usage left with reset times and the record's age, drift flags); the Steps table; may touch / must not touch; then work folder, brief, log, report, fingerprint last. No Steps table: one row "whole brief" plus a visible warning (no refusal). The fingerprint inputs do not change.

## Wrapper (`codex-run.sh`)
- Adds `--json`. `.log` keeps its name and gets the feed plus stderr. `.last.md`, `usage.tsv`, `codex-ok`, exit codes, timeout, failover and the limit text search stay as they are.
- After the approval check, appends to its brief copy a fixed request: print `[STEP n START]` and `[STEP n DONE]` for the numbered steps. Only markers inside `agent_message` events count.
- Records the work folder's changed files before the run; on every exit writes `<task>.<role>.result.md` and prints it.

## `codex-feed.ps1` (new; one script, modes)
- `status <task>`: Level 1, the Steps table with ticks, current command, minutes since last event. Shown only when asked. Level 2: `status -Sample` reads twice, 30 s apart. Level 3: the chat reads the log.
- `result`: under 40 lines: verdict (`finished` = exit 0 and every step done; else `incomplete`, `failed`, `timeout`), unticked steps, failed commands, files changed, open questions from the last message, time, failovers, tokens, usage left (from the session file named by the thread id; "unknown" if absent).
- `watch <task>`: exits with one `ALERT:` line on silence over 10 min (setting; says which command is still running) or the same failure twice (same command and exit code, or same turn error). Ignores `item.type=error` warnings and output text. Ends quietly when the run ends. Never stops or signals the run.
- `-SelfTest`: fixture feeds for each case.

## Who starts the watcher
The item chat, as a second background call beside the Codex run; after an alert it starts it again. A crash needs no watcher: the wrapper's exit already wakes the chat. This is a written rule, not enforced by a script.
