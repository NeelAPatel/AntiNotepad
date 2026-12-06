# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-06 | Loop29-ready-hook | Medium | 1 (r2: stamp write best effort, wrong-worktree call keeps stamp) | 0 | 2 | - | 0 | - |
| 2026-12-05 | A39-modularity-audit | Medium | per child (A39d stage 1 reworked; see child cards) | 0 | children: A39a, A39d accept; A39c waived (user); no umbrella review | A39c, A39d accept (nits fixed) | 0 | - |
| 2026-12-04 | T29-atlas-retry-builds | Merge | process | merge-preflight (director) | item chat ready check | item said READY with card not accepted, no STATUS row, untidy subject, dirty-tree gate; run merge-preflight -Ready before READY | - |
| 2026-12-04 | T29-atlas-retry-builds | Check (Codex review) | plan | codex-review | brief | restart order (close before spawn) and proxy isolation were in the Plan, not in Done means; put ordering promises in Done means | - |
| 2026-12-04 | T27-roadmap-work-atlas | Hand test | plan | user | plan | two tools joining: ask "one address or two ports?" at Plan | - |
| 2026-12-04 | T27-roadmap-work-atlas | Check (r2) | code | item chat live probe | brief | a proxy brief lists the headers to forward (Content-Length dropped on POST) | - |
| 2026-12-04 | T27-roadmap-work-atlas | Build | env | codex gate | Approve | card `## Files` as backticked bullets at Plan; Codex sandbox blocks Python tempfile | - |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-04 | T29-atlas-retry-builds | Medium | 1 (r2: review fixes) | 0 | 3 | - | 0 | - |
| 2026-12-04 | T27-roadmap-work-atlas | Medium | 1 (r2: one site) | 0 | skipped (user: "Skip review"; preflight FAIL overridden at merge) | - | 1 | - |
| 2026-12-04 | A44-dev-copy-identity | Medium | 1 (preflight: first commit did not build alone) | 0 | skipped (user: "Skip review", Codex at limit) | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
