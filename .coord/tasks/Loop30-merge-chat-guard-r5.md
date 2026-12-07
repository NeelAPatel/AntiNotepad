# Loop30-merge-chat-guard-r5: refusal names a role, not a numbered chat

Rework round of `Loop30-merge-chat-guard` (`docs/loop.md`). Read the item card `.coord/tasks/Loop30-merge-chat-guard.md` first: Plan, Files, Contracts and "For Codex" still apply. Work folder: this worktree. Never commit.

Tier: Medium (same as the card)
Role: terra, because one message change in one script plus selftest edits.

## Why this round
The refusal text hardcodes "Loop Hub 5 / Master 8 / Roadmap Hub 2". After a renumber it names chats that no longer exist (user, 2026-12-06: "what happens when I make Loop Hub 6, Master 9?"). Loop Hub 5 decided: ship Loop30 with role names only; a directors registry becomes a later item (Loop35-directors-registry).

## Change to the plan
- Message names the role without a number: `Go to the Loop Hub director chat and type /merge-task <ID-slug>` (Loop, T, L), `the Master director chat` (A, D), `the Roadmap Hub director chat` (other). Keep the item ID in the command. No digits in role names anywhere in the message.
- Update the selftest expectations that match `Loop Hub 5` in the message (keep `Loop Hub 5` as a director title fixture where it is a title).
- The director title regex stays as is (numbers already free). `docs/claude-hooks.md`: say the director test is by title pattern, any number, and the message names roles.

## Files
- `tools/merge-guard.ps1`
- `docs/claude-hooks.md`

## Done means
Offline checks only (`docs/agents.md`).
- Item-chat probe message contains no chat number; selftest passes; `build/replay.py` still 23 allowed of 40.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r5 -Offline` passes.

Report: `.coord/reports/Loop30-merge-chat-guard-r5.md`, in the card's report format.
