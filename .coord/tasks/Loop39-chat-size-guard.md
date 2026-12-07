# Loop39-chat-size-guard: enforce a chat-size limit

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB.

Tier: Medium · a hook that can refuse messages in every chat (confirmed at Approve)
State: accepted
Branch: `chore/Loop39-chat-size-guard` in `.claude/worktrees/chore/Loop39-chat-size-guard`
Overrides: none
Director: Loop Hub 6 local_6e1dee4c-d5ef-42c1-a590-52e274da751f

## Children
None.

## Request
User, 2026-12-07: "I also want automatic reminders to compact instead of waiting for 400k limit autocompaction"; "this has to be a enforcement for it to work 100% of the time"; "block at 200k, with exact set phrase to unblock and continue with what it was doing"; "i MUST have the exact command to type. /compact <optimized text> ... or kicking off a new chat by myself or claude desktop creating a new chat automatically for me with the right prompt". In the test chat: "Silent hard block" (phone). Scope confirmed: "Yes, write it up".

Scope:
1. Warn at 160k. Refuse the next user message at 200k.
2. Block message: ONE recommendation with a short reason and its exact text, not a menu (user, 2026-12-07: "i prefer educated recommendations than options for this compact vs split etc."). Mid-task: a ready `/compact <keep and drop>` line. Phase finished or already compacted once: a new-chat prompt to paste. Findings says how the hook tells these apart. Keep the unblock phrase `continue past limit`.
3. The phrase lets work continue and hands the refused message back; override lasts +40k and is logged. Keep refused messages as a list.
4. Machine messages (finished runs, other chats): warn only, never block, never overwrite the saved message.
5. Tool-time check at about 220k for long turns; the override lifts it too.
6. A compaction marker counts as size 0.
7. A broken guard shows a visible error and lets the message through.
8. Backstop: `autoCompactWindow` about 250k, only if the desktop app honors it.
9. "Open the new chat for me" phrase: only if a first test in Findings passes.

Evidence (read first): `.coord/research/chat-size-guard-test.md`. Plan: `.coord/research/loop-plan-2026-12-07.md` section 1.

Findings must answer: real warn/block numbers against a fresh desktop chat (about 72k); where the keep/drop text comes from (item card, director notes) and what a chat with neither gets; whether the desktop app honors `autoCompactWindow` and where it fires on the main model; the other-chat message tag as the hook receives it; how it fits the `ANTINOTEPAD_LOOP` switch.

Must not: lock a chat out of `/compact`; block machine messages; add text to turns under the warn line; change merge, ready or Codex checks.
Known limits: nothing shows on the phone when blocked (accepted); typed commands such as `/merge-task` are refused in a full chat; document both.
Cost bounds: one Codex build run, no Opus advisor, no Claude subagents; a second fix round stops and asks.

## Findings
Detail (read it): `.coord/reports/Loop39-chat-size-guard-findings.md`.
- 160k warn / 200k block / 220k tool / +40k fit a fresh chat of 84k (99k after compaction).
- Auto-compaction already fires near 202-246k; backstop must raise it: `autoCompactWindow: 340000`, local settings.
- Recommend a new chat if compacted once or a phase is done (card ends at Plan, Check or Hand test); else `/compact`.
- Keep/drop text: item card, else director notes, else a generic list.
- Machine tags: `<task-notification>`, `<cross-session-message>`, `<agent-message>`, "Another Claude session sent a message:".
- Silent unless `ANTINOTEPAD_LOOP=1`.
- Handed-back `/merge-task` would fail the merge guard: retype slash commands.
- "Open the new chat for me": not tested, left out.

## Plan
- **After:** every chat in this project is warned at 160k and refused at 200k, with one recommendation and an unblock phrase.
- **Must not change:** merge, ready and Codex checks; `/compact`; turns under the warn line; machine messages are never blocked.
- **Gates:** guard self-test; `tools/gate.ps1 -Task Loop39-chat-size-guard -Offline`.
1. New `tools/chat-guard.ps1`, modes Prompt and Tool, `-SelfTest`, limits overridable for tests. Reads the log tail; compaction after the last usage = size 0.
2. Under 160k: no output. Warn: notice plus one line in Claude's reply.
3. Block at 200k: one recommendation, reason, exact text, then `continue past limit`. Refused messages saved as a list in `build/chat-guard/`; the phrase (trim, any case) adds +40k, logs it, hands them back (slash commands: "type it again").
4. Machine messages: warn only, never saved.
5. Tool mode at 220k: deny, say stop and tell the user; still allows `.coord` edits, SendMessage and app status tools; skips subagents.
6. Any error: visible "CHAT SIZE GUARD BROKEN", let through.
7. Docs: hook table and limits (phone shows nothing; typed commands refused in a full chat).
8. Check: self-test (under, warn, block, override, expiry, compaction, machine, broken, tool deny); headless haiku run with tiny limits; replay on a real large log. Hand test: user reads that block message. Live other-chat tag: first real warn after merge.
9. Codex: one build run (`terra`, medium, proposed), then the Medium-tier review (Sol, medium); each previewed and OK'd first.

## Files
- `tools/chat-guard.ps1`
- `.claude/settings.json`
- `docs/claude-hooks.md`
- `docs/playbook.md`

## Contracts
None (tooling).

## Approve
User, 2026-12-07: "Approve" (plan above, Medium tier). The local backstop setting is applied by Claude at merge, untracked.

## For Codex
Role: terra (gpt-6.1-terra medium), a new script with several cases across a few files. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then `.coord/tasks/Loop39-chat-size-guard-spec.md` (the full build spec), then the Files.
- Build exactly the spec for the Files above; no drive-by changes. If the spec is wrong about the code, stop and report.
- Offline checks only. Never launch or kill AntiNotepad. No .NET build needed (no product code). Never edit `.coord/STATUS.md`, this card or the spec.
- Done means: `pwsh -NoProfile -File tools/chat-guard.ps1 -SelfTest` passes every case in the spec; `.claude/settings.json` parses; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop39-chat-size-guard -Offline` passes.
- Report `.coord/reports/Loop39-chat-size-guard.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run; hand checks.

## Check
Round r2, 2026-12-07.
- Review r2 (Sol): VERDICT accept; no major or blocker.
- Verdict: accepted.
- Noticed (follow-up): self-test fails when TEMP sits under a worktree folder (test assumption, not a runtime fault).
- Gate r2: PASS (first try in Codex's run failed `visual-rail` exit fade, retry passed: known T31). Self-test 35 PASS.
- Review (Sol): rework, three major; all fixed in r2, with self-test cases. Re-reviewed below.
- Claude live: headless haiku block, then phrase handed the message back; no first-message error. Replay on real logs: 78 MB blocked in 1.2 s (was 6.0 s).
- Within plan: all changed files. Justified: scan reads forward, not backward; the 9.5 s deadline is checked between lines only.
- Not proven: other-chat message text as the hook gets it; desktop view of the warn notice.
- Tidy-up: three commits (card, hook, check) kept as is; caught up with dev.
- At merge (director): set `autoCompactWindow: 340000` in the main checkout `.claude/settings.local.json` (untracked); hooks load in chats started after the merge.
- Misses: new-chat false error (found at live test; spec did not cover a missing log; self-test; lesson: run one live turn before review). Lost messages and timeout (found at review; code; review).

## Hand test
2026-12-07, replayed block message shown in chat (real limits substituted for test limits). Not a dev copy (tooling).
User: "Pass".
