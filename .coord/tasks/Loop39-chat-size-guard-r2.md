# Loop39-chat-size-guard-r2: fix the review and live-check findings

Card: .coord/tasks/Loop39-chat-size-guard.md

Rework round of `Loop39-chat-size-guard`. Read the card and `.coord/tasks/Loop39-chat-size-guard-spec.md` first; both still apply.
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop39-chat-size-guard`

Tier: Medium
Role: terra, a fix in one script that needs care with shared state and timing. The branch is checked out: never switch, merge or commit.

## Why this round
Review findings (details and proofs: `.coord/reports/Loop39-chat-size-guard.review.md`):
- R1. Parallel hook calls lose refused messages. One cross-process lock per session around the whole read-change-write, and atomic file replace. If the lock cannot be had in a few seconds, show the broken notice and let through.
- R2. An override clears saved messages before the event-log write can fail. Event logging must never abort a response; clear the list only when nothing that can throw remains before the hand-back.
- R3. Full-log parsing can pass the 15 s hook timeout. Do not JSON-parse or keep every line: parse only lines that can matter (usage, compact_boundary, custom-title, the first user message), and stop as early as possible. Add an internal deadline of about 10 s that ends with a visible notice. A prompt already judged over the limit must still be blocked if only the advice runs out of time (use the generic advice).

Found by live checks:
- C1. On a chat's first message `transcript_path` names a file that does not exist yet, so every new chat shows CHAT SIZE GUARD BROKEN. A missing file is size 0 and silent. A file that exists but cannot be read or parsed stays a visible error.
- C2. The director notes slug must come from the matched director name, not the whole title (`Loop Hub 6 · x` finds `loop-hub-6.md`).
- C3. The first user message used as the goal or searched for `ID:` must have `<system-reminder>` blocks removed; skip meta entries and entries left empty.
- C4. `error` lines in `build/chat-guard.log` include the reason (one line, no message text).
- C5. Leave out `Worktree:` and `Director:` in the new-chat prompt when empty.

## Change to the plan
None.

## Files
- `tools/chat-guard.ps1`
- `docs/claude-hooks.md`

## Done means
Done means: the guard self-test with the new cases and the round gate both pass.
Offline checks only.
- `pwsh -NoProfile -File tools/chat-guard.ps1 -SelfTest` passes, with new cases for R1 (two parallel calls keep both messages), R2 (locked event log still hands back), C1, C2, C3, and a large log (600,000 short entries after one usage entry) answered in under 10 s. The missing-file broken-log case becomes silent; keep a broken case with an unreadable or garbage file.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop39-chat-size-guard-r2 -Offline` passes.
- Temporary test files are removed.

Report: `.coord/reports/Loop39-chat-size-guard-r2.md`, in the card's report format.
