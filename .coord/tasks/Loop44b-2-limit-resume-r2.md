# Loop44b-2-limit-resume-r2: build what the first run left out

Card: .coord/tasks/Loop44b-2-limit-resume.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44b-2-limit-resume

Read the card first: its Plan, Files and "For Codex" still apply unless this file says otherwise. Also read `.coord/reports/Loop44b-2-limit-resume-findings.md`.
Never switch, merge or commit.

Tier: Medium
Role: worker (gpt-6-luna xhigh), because it is shared state and timing across three scripts and the first run ended early.

## Why this round
The first run built only the usage-reading fix (already committed; keep it). It then asked to run `bash -n` outside the sandbox, was refused, and stopped.

## Rules for this round
- **Git Bash cannot start in your sandbox. Do not run `bash`, do not run `codex`, and never ask to run anything outside the sandbox.** The item chat runs `bash -n` and the fake-`codex` end-to-end runs after you. This is not a reason to stop.
- Finish all three steps before your final message. A check you cannot run is listed as "not run" and the work continues.
- Put the logic (limit detection, reset choice, stop record, resume refusals, wait) in `codex-feed.ps1` modes so `-SelfTest` covers it. Keep `codex-run.sh` thin: call those modes and run `codex`.

## Change to the plan
None. Details the Plan leaves to you, fixed here:
- Limit check runs after any non-zero exit, on this attempt only. `codex_error_info = "usage_limit_exceeded"` can sit at `payload.error` of a `task_complete` session row. Ignore rows older than the attempt start.
- Reset: among windows with 100% used, the latest `resets_at`. Sessions started after a limit hold only empty readings: then use the newest reading in other recent sessions, then "try again at h:mm AM/PM" (today, or tomorrow if past), else unknown.
- Alert text: "Codex expired, waiting for refresh @ <time> | Current time: <time> | resets <left> from now", then 5h remaining, weekly remaining, and the step table (done, remaining, count left). Say "waiting for you" when over 2 h or unknown.
- Machine-readable last line: `LIMIT: auto-resume-at <ISO time>` or `LIMIT: wait-for-user`.
- `resume` refuses (non-zero, reason printed) when: no record, no thread id, extra args were used, worktree files or HEAD differ from the record (list them), or the approval check fails. It refuses before the reset time unless the user's own request is passed with `-Now`-style env `CODEX_RESUME_EARLY=1`.
- A limit during a resume never prints `auto-resume-at`.
- Resume command: run from the work folder, `codex exec resume --json -m <model> -c model_reasoning_effort=... -c windows.sandbox="unelevated" -c approval_policy="never" -c sandbox_mode="<sandbox>"` plus the network setting, `--output-last-message`, then the thread id and a short continue prompt on stdin that repeats the step-marker request. Append to the same log; the parser must treat the run as open again after a resume record.

## Files
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-feed.ps1`
- `.coord/tools/codex-preview.ps1`
- `docs/agents.md`

## Done means
Offline checks only.
- Both `-SelfTest` pass and cover: real-shaped limit stop, empty readings only, over 2 h, unknown reset, changed file, moved HEAD, second limit, words like "quota" in command output not counting, no failover anywhere.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44b-2-limit-resume-r2 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | limit detection, stop record, alert; remove failover | selftest stop shows reset and steps, no switch |
| 1 | A | 2 | main | resume mode and wait mode | selftest builds the resume command with the same settings |
| 1 | A | 3 | main | refusals, selftests, preview row, docs | refusal cases covered, both selftests pass |

Report: `.coord/reports/Loop44b-2-limit-resume-r2.md`, in the card's report format.
