# Loop40-director-chat-limits: remove the chat-size blocks, keep the warning

Item card (`docs/loop.md`).

Tier: Low · one script, hook settings, two docs; removes checks only (proposed)
State: accepted
Branch: chore/Loop40-director-chat-limits (created at Approve)
Overrides: none
Director: Loop Hub 6 local_6e1dee4c-d5ef-42c1-a590-52e274da751f

## Request
Re-scoped 2026-12-07; the ID is kept, the earlier director-limits goal and plan are void.
User, 2026-12-07: "i think we should delete the compacting restrictions"; "just drop the compacting part"; asked whether the live size blocks stay or go: "Remove the blocks".

- **Goal:** in `tools/chat-guard.ps1`, no chat of any kind has a message refused or a tool denied because of its size.
- **Keep:** the one-line size warning from 160k.
- **Goes with the blocks:** the `continue past limit` unblock, and any text that mentions a block line (including the "end your reply with chat size; block at 200k" request).
- **Not wanted:** director-only limits, any `autoCompactWindow` change, idle or compact reminders.
- **Must not change:** merge, ready and Codex checks.
- **Findings must answer:** (a) every place the blocks are wired, documented or tested; (b) whether the tool-call hook can be unwired altogether, which would also remove its roughly 0.7 s per tool call, or is still needed for the warning; (c) whether removing it reaches running chats at once.
- **Cost bounds:** one Codex build run, model and effort approved by the user first; no Opus advisor, no Claude subagents.

## Findings
Earlier (compaction timing): `.coord/reports/Loop40-director-chat-limits-findings.md`.
(a) Wired: `.claude/settings.json`, a `PreToolUse` `*` entry (`-Mode Tool`) and a `UserPromptSubmit` entry (`-Mode Prompt`). Code and self-test: `tools/chat-guard.ps1`. Docs: `docs/claude-hooks.md` (table row, "Chat size guard"), `docs/playbook.md` (blocked-hooks row). Nowhere else; no worktree has a copy.
(b) Unwire the tool hook: yes. Tool mode only denies; the warning comes from the prompt hook alone.
(c) Denials stop at the next call once merged: each call runs the script afresh. Open chats dropping the removed entry: not tested. So `-Mode Tool` stays accepted and exits at once; such a chat still pays pwsh startup until restarted.

## Plan
- **After:** no size refusal or denial anywhere. From 160k each of your messages gets one line, `Chat size: 170k.`
- **Must not change:** merge, ready and Codex checks; other hooks; silence under 160k and when the loop switch is off.
- **Gates:** guard self-test; `tools/gate.ps1 -Task Loop40-director-chat-limits -Offline`.
1. `tools/chat-guard.ps1`: delete block, deny, unblock, state, locks and advice. `-Mode Tool` exits 0 before any work.
2. Warning as today minus the block line: the notice plus the request to end the reply with it. Machine messages: notice only. Errors stay visible and let through.
3. `ANTINOTEPAD_CHAT_LIMITS` (tests) becomes the warn size only.
4. Self-test: under, warn, far over still passes, machine, compaction, Tool silent, broken and missing log, large log, switch off.
5. `.claude/settings.json`: remove the `PreToolUse` chat-guard entry only. Update both docs.
6. Check: self-test, gate, replay of a copy of a large real log in both modes. Hand test after merge: in a chat over 160k a message goes through and the reply ends with the size.
7. Codex: one build run, `quick` (gpt-6-luna medium), no review run.

## Files
- `tools/chat-guard.ps1`
- `.claude/settings.json`
- `docs/claude-hooks.md`
- `docs/playbook.md`

## Contracts
None (tooling).

## Approve
User, 2026-12-07: "Approve" (plan above, Low tier, one gpt-6-luna medium run).

## For Codex
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop40-director-chat-limits`
Role: quick. Never switch, merge or commit. Read `AGENTS.md`, this card, then the Files.
- Build Plan steps 1-5 only. Keep the file name. Docs must not mention `autoCompactWindow`.
- Self-test TEMP outside the worktree. Offline only.
- Done means: self-test and gate pass. Report: `.coord/reports/Loop40-director-chat-limits.md`.

## Check
Verdict: accepted
2026-12-07: Self-test 10/10, offline gate, replay of copied real logs (283k warns, tool mode silent, broken log visible). One-line Claude fix: `-Mode Tool` now exits before setup (276 ms). Follow-ups: report.

## Hand test
After merge, per the approved plan (chats run the main checkout copy): over 160k, a message goes through and the reply ends with the size.
