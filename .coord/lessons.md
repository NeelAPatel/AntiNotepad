# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-07 | Loop42-checks-by-changed-files | Build | plan | Codex report | Plan | card said never launch yet required a full gate; say which side runs it | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Approve | judgment | approve.ps1 | - | user override ("Yes, override"): shared merge-preflight.ps1 with parked Loop33, which has no paused exemption | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (live test) | plan | live test | self-test | spec did not cover a chat with no log yet, so a new chat showed a false error; run one live turn before review | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (Codex review) | code | codex-review | codex-review | parallel calls lost refused messages and a large log beat the hook timeout; brief shared-state and timing cases up front | - |
| 2026-12-07 | Loop32-chat-start-rule | Check | code | item chat diff read | Plan | loosely worded plan line gave a stray word and a lost opt-out; state the exact new line in the card | - |
| 2026-12-06 | T30-headless-visual-selftest | Merge (preflight) | test | merge-preflight | item chat gate | new exit-fade check had a 300 ms deadline and failed on a stalled clean build though it passed in the worktree; run a new timing check from a clean build several times before READY | - |
| 2026-12-06 | Loop31-codex-launch-preview | Check (Codex review) | code | codex-review | brief | guessing a brief's card from its file name failed three rounds (suffix strip ate real names); give briefs an explicit `Card:` line instead of guessing | Card line in brief templates |
| 2026-12-05 | A39-modularity-audit | Medium | per child (A39d stage 1 reworked; see child cards) | 0 | children: A39a, A39d accept; A39c waived (user); no umbrella review | A39c, A39d accept (nits fixed) | 0 | - |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-07 | Loop42-checks-by-changed-files | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-12-07 | Loop40-director-chat-limits | Low | 0 | 0 | - | - | 0 | - |
| 2026-12-07 | Loop39-chat-size-guard | Medium | 1 (r2: lost messages, timeout, five check findings) | 0 | 3 major, 1 minor | - | 0 | - |
| 2026-12-07 | Loop32-chat-start-rule | Low | 1 (r2: wording) | 0 | - | - | 0 | - |
| 2026-12-06 | Loop30-merge-chat-guard | Medium | 4 (r2-r5: false blocks, untitled chat, role names) | 0 | n/a (r5 review skipped by user) | - | 0 | - |
| 2026-12-06 | T30-headless-visual-selftest | Medium | 1 (b5 review fix, then deadline fix) | 0 | 2 | - | 0 | - |
| 2026-12-06 | Loop31-codex-launch-preview | Medium | 5 (r2-r6: review findings, then explicit Card line) | 0 | 6 | - | 0 | - |
| 2026-12-06 | Loop29-ready-hook | Medium | 1 (r2: stamp write best effort, wrong-worktree call keeps stamp) | 0 | 2 | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
