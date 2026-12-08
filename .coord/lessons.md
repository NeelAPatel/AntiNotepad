# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44a-directors-table | Approve | judgment | approve.ps1 | - | parked Loop33 files blocked Approve again (see Loop42); parked items have no exemption | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat probe | selftest | broken list let a non-director titled "Master ..." merge; its warning printed unseen; probe failure paths | - |
| 2026-12-08 | Loop44a-directors-table | Check | plan | chat probe | Plan | READY check threw until the list reached the main checkout | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat grep | Files | a page still stated director numbers | - |
| 2026-12-08 | Loop44a-directors-table | Check | env | gate | gate | app selftest shortcut-map hit a locked index.json.tmp | - |
| 2026-12-08 | Loop44a-directors-table | Check (Codex review) | code | codex-review | selftest | unreadable card let a non-director push; READY named the wrong director | - |
| 2026-12-08 | Loop44a-directors-table | Ready check | judgment | merge-preflight | Check | a file added by a round brief was not added to the card Files | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Build | plan | Codex report | Plan | card said never launch yet required a full gate; say which side runs it | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Approve | judgment | approve.ps1 | - | user override ("Yes, override"): shared merge-preflight.ps1 with parked Loop33, which has no paused exemption | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (live test) | plan | live test | self-test | spec did not cover a chat with no log yet, so a new chat showed a false error; run one live turn before review | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (Codex review) | code | codex-review | codex-review | parallel calls lost refused messages and a large log beat the hook timeout; brief shared-state and timing cases up front | - |
| 2026-12-07 | Loop32-chat-start-rule | Check | code | item chat diff read | Plan | loosely worded plan line gave a stray word and a lost opt-out; state the exact new line in the card | - |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44a-directors-table | Medium | 3 (r2-r4: guard faults, review findings) | 1 (flaky, passed on rerun) | 2 proven, 2 minor | - | 0 | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-12-07 | Loop40-director-chat-limits | Low | 0 | 0 | - | - | 0 | - |
| 2026-12-07 | Loop39-chat-size-guard | Medium | 1 (r2: lost messages, timeout, five check findings) | 0 | 3 major, 1 minor | - | 0 | - |
| 2026-12-07 | Loop32-chat-start-rule | Low | 1 (r2: wording) | 0 | - | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
