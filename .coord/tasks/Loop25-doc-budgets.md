# Loop25-doc-budgets: Bring docs/loop.md and lessons.md under budget

Item card (`docs/loop.md`).

Tier: Low · docs (loop docs, no product code)
State: checking
Branch: created at Approve (`approve.ps1`)
Overrides: none

## Request
User, 2026-11-28 (to Loop Hub 5): "Start the Loop23 follow-ups and any remaining items that we need to run post loop23 deployment".
- **Goal:** `docs/loop.md` back under its 8 KB budget (now 9.2 KB) and `.coord/lessons.md` under its 3 KB budget (now 14.7 KB), so `loop-lint` stops warning every run.
- **Ideas to weigh in Findings:** move detail from `docs/loop.md` into the skill files or `docs/playbook.md` it already points to (no rule may be lost or changed); archive older `lessons.md` rows to a `lessons-archive` file, keeping the Scores table and recent Misses; or ask the user to raise a budget.
- **Must not change:** any rule's meaning; locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`); Loop version stays v6.0.0 unless a rule changes.
- **Owns:** `docs/loop.md`, `.coord/lessons.md`. Other Loop24-26 items stay out of these files.
- **Constraints:** docs-only; Claude may write the text (docs-only exception in `docs/agents.md`); a Codex read-only scout may check that no rule went missing.

## Findings
Tier Low, docs only. Read-only Codex scout (`.coord/tasks/Loop25-doc-budgets-audit.md`) judged by the item chat.
- **Now:** `docs/loop.md` 9191 B (budget 8192); `.coord/lessons.md` 15848 B (budget 3072), 34 Misses and 60 Scores rows. `tools/loop-lint.ps1` only warns.
- **Readers:** nothing parses lessons rows or their order; only the headings "Misses" and "Scores" are named (`merge-task/SKILL.md:51,55`). `loop.md` headings are cited elsewhere and stay.
- **Overlap:** Loop27 edits the Merging line of `loop.md` (about 120 B); Loop22 works in `loop-sessions.md`; moved text sits under its own headings.

## Plan
1. `lessons.md`: keep intro, definitions, 3 newest Misses, 4 newest Scores; move all other rows unchanged to `lessons-archive.md`.
2. `loop-sessions.md`: add moved blocks word for word; `loop.md`: pointers. Loop stays v6.0.0.
3. Check: lint, read-only Codex no-rule-lost scout, gate.

## Files
- `docs/loop.md`
- `docs/loop-sessions.md`
- `.coord/lessons.md`
- `.coord/lessons-archive.md`

## Approve
User, 2026-11-28, in the item chat: "Approve" (answering "Approve this plan, keeping the lessons budget at 3 KB?"; budget stays 3 KB).

## Check
Item chat, 2026-11-28. Bounds: request met (loop.md 8032 B, lessons.md 2499 B, both under budget; no rule changed; locked sections untouched; loop stays v6.0.0). Read-only Codex scout (`.coord/tasks/Loop25-doc-budgets-check.md`): no rule lost, 7 moved blocks word for word, pointers resolve, 94 baseline lessons rows all present once (153 rows across lessons and archive before and after), `READY: yes`. loop-lint: no budget warning for the two files.

## Hand test
Not visible (docs only); none needed.
