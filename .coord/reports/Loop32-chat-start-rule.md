# Loop32-chat-start-rule

## 1 Summary
Updated chat start authorization, parent reporting cadence, self-renaming, and main-checkout startup guidance. Dropped the post-Findings tier report; tier remains on the item row.

## 2 Change list
- `.coord/templates/subchat.md:2,10-12` | Added refused-skill folder check, explicit user-word start rule, report cadence, and title ToolSearch procedure | Plan 1-4
- `docs/loop-sessions.md:3,5,53-56,79,82` | Clarified umbrella and item-chat start/report rules, tier storage and title procedure | Plan 1-4
- `.claude/skills/next-task/SKILL.md:41-45` | Kept launch cwd in trusted main checkout; updated child/helper start and director reporting instructions | Plan 1, 2, 4
- `docs/loop.md:30` | Tier line now points to the item's row | Plan 2

## 3 Behavior changes
Chats now start only on the user's explicit words and start from the trusted main checkout. Parent messages are limited to READY, a major task completion, a request, or a block only the parent can clear. Chats use ToolSearch to rename themselves at the specified events; refusal does not block work.

## 4 Out-of-scope files
None.

## 5 Plan deviations
None. Existing card budget warning retained: `.coord/tasks/Loop32-chat-start-rule.md` is 6,185 bytes against 4,096; Codex was instructed not to edit the card.

## 6 Contracts
None; documentation and process text only.

## 7 Lens review
Not run; quick docs-only role, no product or behavioral code.

## 8 Checks run
- `pwsh -NoProfile -File tools/loop-lint.ps1` — PASS (71 files; card budget warning noted above).
- `pwsh -NoProfile -File tools/poteto-gate.ps1 -SelfTest` — PASS.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop32-chat-start-rule -Offline` — PASS (build, selftest, scope and cleanup included).
- `git diff --check` — PASS.
- `docs/loop.md` size — 8,103 bytes (limit 8,192).

## 9 Hand checks for the user
None (not visible).
