# Loop39-chat-size-guard build spec

New `tools/chat-guard.ps1 -Mode Prompt|Tool [-SelfTest]`, PowerShell 7. Follow the style of `tools/merge-guard.ps1`.

## Common
- Silent exit 0 unless `ANTINOTEPAD_LOOP` is `1` (or `-SelfTest`). Always exit 0 as a hook.
- Root = `$env:CLAUDE_PROJECT_DIR`, else the script's parent folder.
- Limits in tokens: warn 160000, block 200000, tool 220000, extra 40000. Env `ANTINOTEPAD_CHAT_LIMITS="warn,block,tool,extra"` overrides (tests only).
- Hook JSON on stdin: `prompt` or `tool_name`/`tool_input`, `transcript_path`, `session_id`, `agent_id` (subagents).
- Size = `input_tokens + cache_creation_input_tokens + cache_read_input_tokens` of the last log entry with `type` assistant, not `isSidechain`, nonzero sum. A `type` system, `subtype` compact_boundary entry after it means size 0. Logs reach tens of MB: read the tail first (share ReadWrite), the whole file only if the tail has neither. A new chat with no usage yet is size 0, not an error.
- State per session: `build/chat-guard/<session_id>.json` = `{overrideUntil, saved:[{at,size,text}]}`. Events (block, override, machine pass, tool deny, error) append to `build/chat-guard.log` without message text. Size under block resets `overrideUntil` to 0.
- Any error (unreadable or unparseable log or state, bad input): output `{"systemMessage":"CHAT SIZE GUARD BROKEN: <reason>"}` and let it through. Parse errors of single log lines (a half-written last line) are skipped, not errors.

## Prompt mode
- Under warn: no output at all.
- Machine message: after removing leading whitespace and `<system-reminder>...</system-reminder>` blocks, the prompt starts with `<task-notification`, `<cross-session-message`, `<agent-message`, `Another Claude session sent a message:`, `<side-sessions-event`, `<ci-monitor-event` or `<scheduled-task`. At or over warn: `systemMessage` only. Never block, never save, never change state.
- Phrase: prompt equals `continue past limit` (trimmed, any case) and size >= block: `overrideUntil = size + extra`, log it, return `additionalContext` with every saved message in order, telling Claude to carry on with them; then clear the list. A saved slash command (starts with `/` or has `<command-name>`) is not to be run: tell the user to type it again. Nothing saved: say the limit is lifted.
- Block when size >= block and size >= overrideUntil: append the prompt to `saved`, output `{"decision":"block","reason":...}`.
- Otherwise at or over warn: `systemMessage` plus `additionalContext` asking Claude to end its reply with one line: chat size in k and the size where it blocks.

## Block reason (plain words, ONE recommendation, no menu)
Size and limit; `Recommended:` compact or new chat, with a one-line reason; the exact text alone on its own lines; then `Or type exactly: continue past limit` (+40k, brings this message back).
- New chat when the log has any compaction marker, or the item card's newest filled section is Plan, Check or Hand test. Otherwise compact.
- Item: ID-slug (like `Loop39-chat-size-guard`) from the last `custom-title` entry (`customTitle`), else an `ID: <ID-slug>` line in the first user message; only if its card exists. Card: `.claude/worktrees/*/<id>/.coord/tasks/<id>.md` first, else `.coord/tasks/<id>.md`. Section order Request, Findings, Plan, Approve, Check, Hand test; filled = non-empty and not a `<placeholder>`.
- Director: title (after any `[...]` prefix) starts `Master N`, `Loop Hub N`, `Roadmap Hub N` or `PStack Manager`: notes `.coord/directors/<lowercase-hyphenated>.md`, if the file exists.
- Compact text is one line starting `/compact Keep:`. Item: ID, phase, card path, worktree path and branch if any, the user's decisions in their own words, open question, next step. Director: title, notes path, open items, decisions, next step. Neither: goal, user decisions, files changed, open question, next step. All end with `Drop:` file contents, command output, diffs, logs, finished detail.
- New-chat prompt: item starts `/pstack:poteto-mode`, then `Continue <ID-slug> from its card <absolute path>`, phase, worktree if any, the card's `Director:` line. Director: read the notes file and take over from the title. Neither: the first user message (first 300 characters) as the goal. Say to start it from the main checkout `<root>`.

## Tool mode
- Skip when `agent_id` is present. Deny when size >= tool line (`overrideUntil + (tool - block)` when an override is active) via `hookSpecificOutput.permissionDecision: "deny"`; reason: stop, summarize where things stand, tell the user to compact or type `continue past limit`.
- Always allow: Edit/Write whose resolved path is inside a `.coord` folder under root; `SendMessage`; `ToolSearch`; `mcp__ccd_turn__*`; `mcp__ccd_session_mgmt__set_session_title`.
- Under the line: no output. No git or other processes in this path.

## Self-test (`-SelfTest`, temp folder, prints PASS/FAIL, exit 1 on failure)
under, warn, block, both recommendations, override returns saved messages, slash command case, blocks again at +extra, compaction = 0, machine tags never blocked or saved, broken log, tool deny, tool allow-list, switch off is silent.

## Wiring and docs
- `.claude/settings.json`: add a UserPromptSubmit entry (`-Mode Prompt`) and a PreToolUse entry with matcher `*` (`-Mode Tool`), same form as the merge-guard entries, timeout 15. Change nothing else.
- `docs/claude-hooks.md`: one table row and a short "Chat size guard" note: limits, phrase, known limits (a blocked message shows nothing on the phone; typed commands are refused in a full chat and must be retyped; a pasted image in a refused message is not saved).
- `docs/playbook.md`: one row in the blocked-hooks table.
