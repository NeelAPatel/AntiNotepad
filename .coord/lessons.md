# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-06 | T30-headless-visual-selftest | Merge (preflight) | test | merge-preflight | item chat gate | new exit-fade check had a 300 ms deadline and failed on a stalled clean build though it passed in the worktree; run a new timing check from a clean build several times before READY | - |
| 2026-12-06 | Loop31-codex-launch-preview | Check (Codex review) | code | codex-review | brief | guessing a brief's card from its file name failed three rounds (suffix strip ate real names); give briefs an explicit `Card:` line instead of guessing | Card line in brief templates |
| 2026-12-05 | A39-modularity-audit | Medium | per child (A39d stage 1 reworked; see child cards) | 0 | children: A39a, A39d accept; A39c waived (user); no umbrella review | A39c, A39d accept (nits fixed) | 0 | - |
| 2026-12-04 | T29-atlas-retry-builds | Merge | process | merge-preflight (director) | item chat ready check | item said READY with card not accepted, no STATUS row, untidy subject, dirty-tree gate; run merge-preflight -Ready before READY | - |
| 2026-12-04 | T29-atlas-retry-builds | Check (Codex review) | plan | codex-review | brief | restart order (close before spawn) and proxy isolation were in the Plan, not in Done means; put ordering promises in Done means | - |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-06 | T30-headless-visual-selftest | Medium | 1 (b5 review fix, then deadline fix) | 0 | 2 | - | 0 | - |
| 2026-12-06 | Loop31-codex-launch-preview | Medium | 5 (r2-r6: review findings, then explicit Card line) | 0 | 6 | - | 0 | - |
| 2026-12-06 | Loop29-ready-hook | Medium | 1 (r2: stamp write best effort, wrong-worktree call keeps stamp) | 0 | 2 | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
