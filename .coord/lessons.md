# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44b-1-run-report | Build | env | item chat | - | Terra build ended early with 3 of 5 steps not started; Luna xhigh finished | - |
| 2026-12-08 | Loop44b-1-run-report | Check (r2 probe) | code | chat probe | selftest | fixtures passed while five bugs showed on a real recorded feed; test against a real recording | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Check (Codex review) | code | codex-review | selftest | eight faults in watcher, result and preview, mostly failure paths | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Check (final review) | code | codex-review | selftest | the word "quota" in a task or folder name turned a crash into model failover | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Ready check | plan | merge-preflight | Plan | a chat inside its worktree cannot update its STATUS row | planned: Loop44k |
| 2026-12-08 | Loop44a-directors-table | Approve | judgment | approve.ps1 | - | parked Loop33 files blocked Approve again (see Loop42); parked items have no exemption | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat probe | selftest | broken list let a non-director titled "Master ..." merge; its warning printed unseen; probe failure paths | - |
| 2026-12-08 | Loop44a-directors-table | Check | plan | chat probe | Plan | READY check threw until the list reached the main checkout | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat grep | Files | a page still stated director numbers | - |
| 2026-12-08 | Loop44a-directors-table | Check | env | gate | gate | app selftest shortcut-map hit a locked index.json.tmp | - |
| 2026-12-08 | Loop44a-directors-table | Check (Codex review) | code | codex-review | selftest | unreadable card let a non-director push; READY named the wrong director | - |
| 2026-12-08 | Loop44a-directors-table | Ready check | judgment | merge-preflight | Check | a file added by a round brief was not added to the card Files | - |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44b-1-run-report | Medium | 2 Codex fix rounds (r3, r4) after r2, 4 small Claude fixes | 0 | 6 proven in first review, 1 major in final | - | 0 | - |
| 2026-12-08 | Loop44a-directors-table | Medium | 3 (r2-r4: guard faults, review findings) | 1 (flaky, passed on rerun) | 2 proven, 2 minor | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
