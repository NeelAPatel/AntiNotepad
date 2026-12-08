# Loop44b-1-run-report: audit (Codex quick, gpt-6-luna medium, read-only, 2026-12-08, 119 s, 70,393 tokens)

## 1. Now

- **Wanted 1, before launch:** The preview already checks approval against a fingerprint covering the brief, card Files section, role/failover tiers, network, sandbox, work folder, and extra args ([codex-preview.ps1](../../.coord/tools/codex-preview.ps1:89), [lines 114–126](../../.coord/tools/codex-preview.ps1:114)). Its output is separate labeled lines, not a headed **Plan for approval** table with Set and Part columns or per-agent criteria ([lines 128–145](../../.coord/tools/codex-preview.ps1:128)). The existing approval check is present; table rendering and its fields are missing.
- **Wanted 2, during:** The wrapper captures ordinary `codex exec` output to a log and the final message separately; it does not request JSON events or generate progress ([codex-run.sh](../../.coord/tools/codex-run.sh:58), [lines 64–67](../../.coord/tools/codex-run.sh:64)). The spike found no built-in to-do feed, but a checklist printed in messages appeared; it also saw command start/end events with silence during long commands ([Loop44-g1-spike.md](../../.coord/reports/Loop44-g1-spike.md:7)). The wrapper does not yet turn such messages into numbered step progress, show it only on request, or report unticked steps as incomplete.
- **Wanted 3, after:** The wrapper records role, model, task, exit code and elapsed seconds in `usage.tsv`, and writes the last message to `.last.md` ([codex-run.sh](../../.coord/tools/codex-run.sh:58), [lines 66–67](../../.coord/tools/codex-run.sh:66)). It does not assemble the requested under-40-line verdict, failed checks, files, open questions, retries, and usage result. `docs/agents.md` describes a short report at `.coord/reports/<ID-slug>.md` ([docs/agents.md](../../docs/agents.md:45)).
- **Wanted 4, trouble alerts:** The wrapper detects timeout and searches the log for usage/rate/capacity phrases to trigger failover; other failures are not retried ([codex-run.sh](../../.coord/tools/codex-run.sh:68), [lines 70–81](../../.coord/tools/codex-run.sh:70)). Silence and repeated errors are not monitored here. The card records a fake-run alert that woke an idle chat while its run continued, but real-run behavior was untested ([item card](../../.coord/tasks/Loop44b-1-run-report.md:32)).
- **Remaining usage:** Not implemented by these scripts. The card requests remaining percentages and reset times, converting `100 - used` ([item card](../../.coord/tasks/Loop44b-1-run-report.md:27)); preview estimates time from ledger seconds, not usage allowance ([codex-preview.ps1](../../.coord/tools/codex-preview.ps1:139)). Usage-limit restart/resume belongs to the separately split Loop44b-2 item ([item card](../../.coord/tasks/Loop44b-1-run-report.md:14)).

## 2. Log consumers

The wrapper currently redirects human-readable output to `<task>.<role>.log`, emits the last response through `--output-last-message`, and appends seven tab-separated ledger fields. Adding `--json` changes the log format while preserving the separate last-message output ([codex-run.sh](../../.coord/tools/codex-run.sh:64)).

- **`.coord/tools/codex-run.sh`:** Its usage-limit grep scans the captured log for phrases such as “usage limit”, “rate limit”, “quota”, “try again”, and “limit reached” ([lines 68–71](../../.coord/tools/codex-run.sh:68)). JSONL may not contain those exact human phrases, so detection and failover could stop working. Failover is quick/worker/reviewer → backup; terra/director → worker; backup has no next tier ([lines 37–38](../../.coord/tools/codex-run.sh:37), [lines 78–81](../../.coord/tools/codex-run.sh:78)).
- **`tools/loop-common.ps1`:** Reads task `.log` files and ledger timestamps/exit rows to infer whether a run finished ([lines 32–46](../../tools/loop-common.ps1:32)). A JSONL log can break any logic expecting plain output/markers; ledger remains TSV unless its schema changes.
- **`tools/title-hint.ps1`:** Reads ledger task/exit columns and selects newest task `.log` by filename and modification time ([lines 64–93](../../tools/title-hint.ps1:64)). JSONL breaks any assumptions about human log content; TSV parsing is unaffected by changing only the run log.
- **`tools/codex-use-check.ps1`, `tools/codex-nudge.ps1`:** These consume Claude transcript JSONL and `usage.tsv`, not Codex `.log` or `.last.md` ([codex-use-check.ps1](../../tools/codex-use-check.ps1:10), [codex-nudge.ps1](../../tools/codex-nudge.ps1:15)). They would be affected only if the ledger changed.
- **Roadmap:** `tools/roadmap-data.ps1` parses `usage.tsv` and warns on malformed rows ([roadmap-data.ps1](../../tools/roadmap-data.ps1:408), [lines 443–443](../../tools/roadmap-data.ps1:443)); `tools/roadmap-serve.ps1` passes it through ([roadmap-serve.ps1](../../tools/roadmap-serve.ps1:98)). `tools/atlas/model.py` reads the ledger and globs `.log` files ([model.py](../../tools/atlas/model.py:478), [line 492](../../tools/atlas/model.py:492)). JSON logs could affect Atlas log summaries.
- **`.last.md` / reports:** `docs/research/control-inventory.md` quotes a `.last.md` report verbatim ([control-inventory.md](../../docs/research/control-inventory.md:82)); changing `--output-last-message` or overwriting it with progress data would break that expected final-message content. `docs/wiki/Where-Files-Live.md` documents the current log/last-message locations ([Where-Files-Live.md](../../docs/wiki/Where-Files-Live.md:45)).
- **`codex-ok`:** `codex-preview.ps1` reads/writes JSON approval records and compares their fingerprint; this is not a run log and JSONL logging should not affect it ([lines 114–126](../../.coord/tools/codex-preview.ps1:114)).
- **`.claude` and docs:** `.claude/skills/next-task/SKILL.md` uses ledger history for time estimates ([line 69](../../.claude/skills/next-task/SKILL.md:69)); `docs/agents.md` describes the log and last-message files ([line 45](../../docs/agents.md:45)). No `.claude` reader of Codex `.log` or `.last.md` appeared in the scoped search; `docs/wiki/Who-Does-What.md` describes the DONE line and role-dependent last-message path ([line 157](../../docs/wiki/Who-Does-What.md:157)).

## 3. Event feed

`codex exec --help` documents `--json` as “Print events to stdout as JSONL”; it does not document the event schema. In sampled local session records, structural event types and fields include:

- **Agent messages:** `response_item` → `message`; fields `role`, `content`, `phase`, `status`.
- **Command start/end:** observed spike types `item.started` / `item.completed`; sampled session records include `event_msg` → `item_completed` with `item`, `started_at_ms`, `completed_at_ms`, `thread_id`, `turn_id`. The spike confirms long commands can be silent between start and completion ([spike](../../.coord/reports/Loop44-g1-spike.md:9)).
- **Errors:** sampled structural fields include `status`, `output`, `rate_limits`, and `rate_limit_reached_type`; I could not confirm a stable dedicated error event or exact error field for JSONL `codex exec`.
- **Subagent activity:** records expose `additional_tools` (`tools`) and custom/function tool call fields (`name`, `arguments`, `status`, `call_id`); no stable subagent start/end event or worker identity schema was confirmed.
- **Token usage:** `event_msg` → `token_count` has `info`, `rate_limits`; `token_usage_record` has `usage`, `turn_token_usage`, `thread_token_usage`, `model`, and IDs.
- **Rate limits:** sampled `rate_limits.primary` and `.secondary` fields are `used_percent`, `resets_at`, `window_minutes`; top-level also has `rate_limit_reached_type`, `limit_name`, `limit_id`, `plan_type`, `credits`, `individual_limit`, `spend_control_reached`.

These are observations from local records, not a guarantee that every field appears in the `codex exec --json` stream. I did not verify event schemas for all CLI versions or confirm a structured error/subagent lifecycle event.

## 4. Trouble detection

- **Silence:** Detectable from the last event/log write time, but a long command produces no output between start and end (spike, `.coord/reports/Loop44-g1-spike.md:9`). The card calls ~10 minutes a guess, so alerting risks false alarms during a build or other quiet work. Alert only; never stop for silence.
- **Crash:** Detectable from the wrapper process exit/timeout and the final ledger `exit=<code>` field (`codex-run.sh:66–69`). Nonzero exits can also represent ordinary command/runtime failures, so they do not alone prove a crash.
- **Same error twice:** Can compare normalized error events or repeated error lines in logs; current `docs/agents.md` says to stop when the same sandbox/environment failure appears twice (`docs/agents.md:60–61`). Repeated text may be harmless retries or duplicate reporting; distinct errors may also normalize alike. This item’s requested alert-only behavior should not inherit the existing stop instruction without clarification.

## 5. Preview table

The preview self-test asserts the first output line is exactly `Goal: First sentence.` and checks that allowed-path drift flags appear while must-not-touch paths do not ([codex-preview.ps1](../../.coord/tools/codex-preview.ps1:164), [lines 166–168](../../.coord/tools/codex-preview.ps1:166)). A Markdown table changes the asserted output shape and likely breaks that first-line assertion. Since the fingerprint hashes brief and launch metadata, not rendered preview text, a purely presentational table change should not alter it; adding Set/Part or plan data to hashed inputs would. Drift flags are computed separately from the plan’s Files paths and brief text ([lines 97–110](../../.coord/tools/codex-preview.ps1:97)). Docs that quote or instruct users to paste the current preview unchanged—especially `docs/agents.md:11`—would need updated examples/instructions.

## 6. Where

Smallest likely scope: change `.coord/tools/codex-run.sh` to capture/parse JSONL while preserving final-message and ledger contracts; change `.coord/tools/codex-preview.ps1` plus its self-test for the headed approval table; update `docs/agents.md` for the new preview/report/log behavior. Add a small offline parser test fixture if preview self-test is not the right place.

Offline proof should cover: preview output includes table heading and Set/Part/agent criteria while OK fingerprint and drift behavior remain valid; fixture JSONL produces numbered progress, completion/incomplete checklist, short report and remaining-usage conversion; usage-limit phrase and structured limit events preserve failover; silence/crash/repeated-error alerts are emitted without stopping the run; existing TSV readers continue to parse the unchanged ledger.

**Sandbox:** `pwsh` is present, but I did not run `codex-preview.ps1 -SelfTest`. Its self-test creates and deletes a temporary fixture (`codex-preview.ps1:150–155`, `201`); this session’s filesystem permission is read-only, so it cannot be run here.

## 7. Risk and recommendation

The riskiest change is treating sampled session-record structures as the stable `codex exec --json` protocol, especially for structured rate-limit detection and failover. Keep the existing text search as a fallback and preserve TSV, `.last.md`, and approval-record contracts until parser fixtures demonstrate compatibility.

Smallest design: add a JSONL reader that writes progress to a separate run-status artifact or in-memory state, leaving `.log` / `.last.md` / `usage.tsv` formats intact; derive remaining usage only from present `rate_limits` fields; alert on silence and repeated errors without interrupting Codex. Verify that the chat can be woken while the tracked run continues before relying on alerts—the card says the real-run case remains untested.

Open questions: should usage display include both primary and secondary windows, and what reset-time format is preferred? Should same-error-twice alert only, given current docs instruct the chat to stop on repeated environment errors? Can a structured rate-limit event trigger existing failover, or should phrase matching remain authoritative?

**Recommendation:** keep this as one item if it only adds reporting and alerts around one wrapper run; split only if the alert/wakeup lifecycle needs a separate integration proof. The card’s usage-limit timed restart/resume and set/part approval work are already assigned to separate items.

READY: yes
## Item chat checks (Claude, 2026-12-08)
- Real `--json` feed (spike files): `thread.started{thread_id}`, `turn.started`, `item.started|completed` with `item.type` `command_execution{command,aggregated_output,exit_code,status}`, `agent_message{text}`, `error{message}`; `turn.completed{usage}`. No rate limits in the feed.
- `item.type=error` also carries harmless warnings, and every command output starts with a PowerShell profile error: count repeats by failed command and exit code, never by output text.
- Log readers (`loop-common.ps1` Test-CodexRunning, `title-hint.ps1`, `atlas/model.py`) use log name and write time; none seen reading content. Only the wrapper's limit search reads text.
- Not seen in any sample: `turn.failed`, top-level `error`, subagent events.
