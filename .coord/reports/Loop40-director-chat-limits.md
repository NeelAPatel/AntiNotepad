# Loop40-director-chat-limits

## Result

Removed chat-size message blocks, tool denials, the `continue past limit` override, saved-message state and compact/new-chat advice. The prompt hook keeps the 160k warning and asks the assistant to end its reply with the notice. Machine prompts get the notice without the reply-ending request. Tool mode exits immediately; the wildcard `PreToolUse` registration is removed, while the existing prompt registration remains.

Updated `.claude/settings.json`, `docs/claude-hooks.md`, and `docs/playbook.md`. Merge, ready and Codex checks were not changed.

## Checks

- `tools/chat-guard.ps1 -SelfTest`: PASS (under threshold, warning, far over threshold, machine prompt, compaction reset, Tool mode, missing/broken log, large log, and switch off).
- `tools/gate.ps1 -Task Loop40-director-chat-limits -Offline`: PASS (build, selftest, seam, tokens, contract, scope, loop lint and cleanup).
- `.claude/settings.json` parses and has no wildcard `PreToolUse` chat guard entry.
- No stale size-block or override wording remains in the changed script, settings or docs.

## Runtime note

The next tool call no longer launches the size guard in sessions using the updated hook settings. Whether already-running chats immediately reload that setting was not verified. If one still invokes Tool mode, the script returns immediately without scanning the transcript or denying the call.

## Hand test

Pending after merge: in a chat over 160k tokens, send a message and confirm it is accepted and the assistant reply ends with the size notice.

## Claude check (2026-12-07)
- Added one line: `-Mode Tool` exits before compiling the scanner (the plan required it). Measured 276 ms (pwsh startup), no output.
- Replay on copies of real logs: largest (283k) warns, `continue past limit` is now an ordinary message, machine notice only; a 132k log is silent; a garbage log shows the broken notice.

## Follow-ups (not fixed here)
- The scanner still collects the first user message and chat title, used only by the removed advice.
- The broken-log self-test builds the notice itself, so it only proves the read throws (the real path was replayed above).
