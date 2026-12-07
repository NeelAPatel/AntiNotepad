# chat-size-guard test (2026-12-07)

Test of what a Claude Code hook can enforce. Rows from `loop-plan-2026-12-07.md` section 1. Test only; nothing built in the
repo. Spike folder `F:LocalVSProj_spike-chat-guard` (`guard.js`, `run.sh`, `test.js`, `scan.js`) had all its files deleted on the user's word (empty folder left, in use)
2026-12-07 after the test; the scripts named below no longer exist.
Setup: CLI 2.1.337, headless `claude -p`, haiku, project settings only, block limit 100 tokens.
Labels: **tested** (ran here), **logs** (read from real desktop chat logs), **inferred**, **not tested**.

## Answers
| Check | Answer | Evidence |
|---|---|---|
| Blocked chat still accepts `/compact` | **Yes headless and desktop** (tested; desktop by user). `/compact` typed on the phone: not tested | `/compact` and `/compact <text>` both compacted a blocked chat (33129 to 4515 tokens). `PreCompact` ran with the typed text; `UserPromptSubmit` did not run at all, so the guard cannot block it |
| Block message visible, full, copyable | **Desktop yes, phone NO** (user). Phone shows nothing for a blocked message | The `reason` comes out whole, followed by `Original prompt: <refused text>` added by Claude Code |
| Unblock phrase works once and returns the saved message | **Yes** (tested) | Refused "Reply with only: PINEAPPLE"; after `continue past limit` the model answered PINEAPPLE. Hand-back is hidden context given to the model, not text put back in your box. Override logged. Expiry at +40 and block again: offline script test only |
| Messages from other chats and background runs | **The hook sees them** | Tested: a finished background command fired `UserPromptSubmit` with a `<task-notification>` prompt, and the guard **blocked it**; the model never reacted and the notice replaced the saved message. Logs (28 recent chats): hook ran after 166 of 166 turn-starting messages from other chats, 189 of 193 turn-starting task notices |
| Growth inside one long turn | **Yes, a tool-time check is needed** (tested) | One prompt went 33k to 59k with no new `UserPromptSubmit`. `PreToolUse` deny stopped the second command mid-turn and the model reported it. The size read lags one model call |
| Hook can run `/compact` or open a chat itself | **No `/compact`** (tested, one route). Opening a chat: **not testable here** | A Stop hook printing `/compact` (as message and as context) caused no `PreCompact`. No hook output field for commands (inferred). A hook can start processes, but whether one can create a desktop chat is not tested |
| Built-in setting lowers auto-compaction | **Yes** (tested headless) | `autoCompactWindow: 100000` in project settings, or env `CLAUDE_CODE_AUTO_COMPACT_WINDOW=100000`, auto-compacted at about 70k on haiku. Minimum 100000 (text in the program, not tested). `CLAUDE_AUTOCOMPACT_PCT_OVERRIDE=10` did nothing on a 2-message chat. Whether the desktop app honors the setting: not tested |
| Broken or unreadable log | **Visible error possible** (tested) | Guard prints `systemMessage` "CHAT SIZE GUARD BROKEN" and lets the message through. A guard that **crashes** (exit 1) passes the message; it is marked an error only in the detailed stream, no notice seen in the normal one |

## Also found
- Custom slash commands are blocked like normal messages (tested with a project command). So `/merge-task`,
  `/review-task` and skills typed in a full chat are refused too. `/compact` is the only command tested that passes.
- The refused message does not enter the model's history, but its text stays in the chat log and the block notice (tested).
- Right after a compaction the last usage in the log is the old large one. The guard must treat the compaction marker as
  size 0, or it blocks again at once (handled in the spike; the next message passed).
- Offline `test.js`: under, warn, block, override, allowed under +40, blocks again, broken log: 7 of 7 pass.
- A fresh haiku chat here is already about 33k.

## Recommended design
1. **Prompt hook:** warn at 160k, block at 200k, message with the four copy lines, phrase `continue past limit`,
   override to +40k, every override logged.
2. **Never block machine messages** (`<task-notification>`, `<cross-session-message>`, `<agent-message>`): warn only.
   Blocking one loses a report and wakes nothing. Never let one overwrite the saved message. (Tag text for other-chat
   messages as the hook receives it: inferred from logs, not tested.)
3. **Tool-time check** at a higher line (for example 220k): deny with "stop, summarize, tell the user". Without it a long
   turn or a chain of machine messages passes the block. An override must lift this check too.
4. **Compaction marker = size 0.**
5. **Fail loud:** wrap the whole guard in try/catch that emits a `systemMessage`; a bare crash is silent.
6. **Backstop:** `autoCompactWindow` above the block line (about 250k, so it fires only if the guard fails). Check the
   real trigger point on the main model; on haiku it fired about 30k under the window.
7. **New-chat phrase:** let it through and add context telling Claude to open the chat. Not tested.
8. Save refused messages as a list, not one slot.
9. **Phone: silent hard block** (user decision, 2026-12-07: "Silent hard block"). No notice reply; item 1 stands. A message
   sent from the phone past the limit shows nothing there; read the notice on the desktop. Say so in the guard's docs.

## Not covered
- `/compact` and the unblock phrase typed on the phone.
- Messages queued while Claude is working: logs are mixed (hook seen 5 of 5 other-chat, 13 of 25 task notices).
- Pasted images in a refused message (the hook is given text only; inferred).

## User checks
- Desktop block message (user screenshot, 2026-12-07): **full text shown** under "A hook blocked your prompt", with the
  refused message below in a box with a copy button, plus an **Edit prompt** button. The four choices are plain text, no
  per-line copy button. A fresh desktop chat after one exchange measured 72514 tokens.
- Desktop `/compact` (user, 2026-12-07): **passed** on the blocked chat. Hook log: `PreCompact` manual with the full
  typed text, and no `UserPromptSubmit` for it.
- Desktop unblock phrase (user, 2026-12-07): **passed**. After `continue past limit` Claude answered the refused
  message without a retype.
- Phone (user, 2026-12-07, Remote Control on): **FAILED**. A message sent from the phone was blocked and the notice
  showed on the desktop, but **nothing showed on the phone**. "Approve apps from phone" made no difference. So
  `decision: block` is silent for a phone user. Other refusal styles, sent from the phone:
  `continue: false` + `stopReason` (B) showed **nothing**; exit code 2 + stderr (C) showed **nothing**; letting the
  message through with context "reply with exactly this notice" (D) **showed**. Only a real Claude reply reaches the phone.
  Copying a line on the phone: not reported.
