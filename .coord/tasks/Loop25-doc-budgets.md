# Loop25-doc-budgets: Bring docs/loop.md and lessons.md under budget

Item card (`docs/loop.md`).

Tier: Low · docs (loop docs, no product code)
State: approved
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
Tier Low (docs only). Read-only Codex scout (`quick`, brief `.coord/tasks/Loop25-doc-budgets-audit.md`, report `.coord/logs/Loop25-doc-budgets-audit.quick.last.md`), judged by the item chat; its counts replace the first pass.
- **Now:** `docs/loop.md` 9191 B (budget 8192, over 999); `.coord/lessons.md` 15848 B (budget 3072), 34 Misses and 60 Scores rows (Loop24 and T23 merges added rows since the first pass). `tools/loop-lint.ps1:81-90` only warns; lint passes with 2 budget warnings. Lessons has a stray separator line in Misses and a blank line inside Scores.
- **Readers:** none parses rows or order. Scripts (`approve`, `catch-up`, `gate`, `merge-preflight`) only allow the file as dirty; `merge-task/SKILL.md:51,55` and `review-task` docs rely on the headings "Misses" and "Scores" only; `lessons.md` itself points to the archive. Keep both headings and the pointer line.
- **Pointer trap:** "Triage, lessons, scores" is a heading in `.claude/skills/review-task/phases.md:14`, not in `loop.md`; cited by `review-task/SKILL.md:69` and `docs/wiki/Triage-and-Lessons.md`. Keep `loop.md` headings (Rules, One chat per item, IDs and numbering, Branches) unchanged; only paragraphs move, each with a pointer.
- **Movable (no rule lost):** split-or-linear detail in the "One chat per item" bullet (789 B), item-chat title paragraph (494 B), "One asker" bullet (225 B). `docs/loop-sessions.md` already holds child starts, reporting and depth (lines 3, 53-56). Not movable: phases table, tiers, IDs, Approve, Merging bullet (locked).
- **Overlap:** Loop27-one-ready-check lists `docs/loop.md` in Files and adds one sentence to the Merging line (about 120 B). Loop22 works in `docs/loop-sessions.md` per its Request, so moved text goes under its own heading there and Loop22 must rebase. Loop24 excludes both of my files. Loop26 and T23 do not touch them.
- **Margin:** the scout's moves leave `loop.md` only about 299 B under budget, too little for Loop27's sentence, so extra trims are needed (see Plan).
- **Will recur:** each merge adds rows; out of scope, flagged.

## Plan
After: `loop.md` at about 7.6 KB or less (room for Loop27's sentence), `lessons.md` about 2.4 KB; every rule findable.
1. `.coord/lessons.md`: keep intro (same meaning, shorter), headings, column headers, 3 newest Misses, 4 newest Scores, archive pointer. Remove the stray separator and blank line. Move all other rows verbatim to `.coord/lessons-archive.md` under "Moved by Loop25 (2026-11-28)", Misses then Scores (31 Misses and 56 Scores rows). Rows total before = after.
2. `docs/loop-sessions.md`: add the three moved blocks word for word under a new heading "Moved from loop.md (Loop25)" at the end of the Sessions section; no edits to existing text, so Loop22's rebase is trivial.
3. `docs/loop.md`: replace each with a pointer of about 70 B; trim wording in Tiers note, Branches and Where-the-detail-lives with no meaning change; do not touch the Merging bullet (Loop27 edits it). Headings unchanged. Loop stays v6.0.0.
4. Check: `pwsh -NoProfile -File tools/loop-lint.ps1` shows no budget WARN for both files; read-only Codex scout diffs old and new `loop.md` for any missing rule sentence and confirms row totals; then the gate.
- Test plan: byte counts, row counts, lint output. Gate: `tools/gate.ps1 -Task Loop25-doc-budgets`.
- Question for you: keep the lessons budget at 3 KB (assumed) or raise to 4 KB.
- Order note: merge before or after Loop27 works; the edits touch different lines of `loop.md`.

Files:
- `docs/loop.md`
- `docs/loop-sessions.md`
- `.coord/lessons.md`
- `.coord/lessons-archive.md`

## Approve
User, 2026-11-28, in the item chat: "Approve" (answering "Approve this plan, keeping the lessons budget at 3 KB?"; budget stays 3 KB).

