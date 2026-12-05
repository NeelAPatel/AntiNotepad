# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-05 | A39-modularity-audit | Medium | per child (A39d stage 1 reworked; see child cards) | 0 | children: A39a, A39d accept; A39c waived (user); no umbrella review | A39c, A39d accept (nits fixed) | 0 | - |
| 2026-12-04 | T29-atlas-retry-builds | Merge | process | merge-preflight (director) | item chat ready check | item said READY with card not accepted, no STATUS row, untidy subject, dirty-tree gate; run merge-preflight -Ready before READY | - |
| 2026-12-04 | T29-atlas-retry-builds | Check (Codex review) | plan | codex-review | brief | restart order (close before spawn) and proxy isolation were in the Plan, not in Done means; put ordering promises in Done means | - |
| 2026-12-04 | T27-roadmap-work-atlas | Hand test | plan | user | plan | two tools joining: ask "one address or two ports?" at Plan | - |
| 2026-12-04 | T27-roadmap-work-atlas | Check (r2) | code | item chat live probe | brief | a proxy brief lists the headers to forward (Content-Length dropped on POST) | - |
| 2026-12-04 | T27-roadmap-work-atlas | Build | env | codex gate | Approve | card `## Files` as backticked bullets at Plan; Codex sandbox blocks Python tempfile | - |
| 2026-12-02 | A40-ui-library | Hand test (A40i) | code | user side-by-side vs lab | lab match table | hover lingered then snapped on leave; Settings rail edges off; both passed per-child checks and only showed side by side with the lab | - |
| 2026-11-28 | Loop27-one-ready-check | Build | plan | codex (stopped) | plan | Plan assumed Loop15 unmerged, STATUS on the branch, a design review file; read base archive and STATUS rules before planning | - |
| 2026-11-28 | Loop24-loop-check-fixes | Merge | plan | merge review (director) | codex-review | item said READY with the Medium Codex review skipped; preflight does not test tier gates | Loop27-one-ready-check (planned) |
| 2026-11-28 | Loop24-loop-check-fixes | Check | code | codex-review | codex-review | Stop-hook pre-scan trusted raw text (escaped isMeta/tool_result); stale-version flagged history lines; fixed r2 | - |
| 2026-11-28 | Loop24-loop-check-fixes | Rework r2 | env | item chat | brief | r2 Codex run had no work folder and edited the main checkout; reverted; every brief names its work folder | Loop27-one-ready-check brief rule |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-04 | T29-atlas-retry-builds | Medium | 1 (r2: review fixes) | 0 | 3 | - | 0 | - |
| 2026-12-04 | T27-roadmap-work-atlas | Medium | 1 (r2: one site) | 0 | skipped (user: "Skip review"; preflight FAIL overridden at merge) | - | 1 | - |
| 2026-12-04 | A44-dev-copy-identity | Medium | 1 (preflight: first commit did not build alone) | 0 | skipped (user: "Skip review", Codex at limit) | - | 0 | - |
| 2026-12-03 | A40-ui-library | Medium | 0 at umbrella (fix children A40j, A40k, A40l) | 0 | accepted | - | 0 (final pass) | - |
| 2026-11-28 | Loop27-one-ready-check | Medium | 1 | 0 | 2 | - | 0 (not visible) | - |
| 2026-11-28 | Loop25-doc-budgets | Low | 0 | 0 | - | - | 0 (not visible) | - |
| 2026-11-28 | Loop24-loop-check-fixes | Medium | 1 | 0 | 2 | - | 0 (not visible) | - |
| 2026-11-28 | T23-ci-gate-warn | Low | 0 | 0 (preflight failed twice on missing card sections) | - | - | 0 (not visible) | - |
| 2026-11-28 | Loop23-dev-loop-neostack | Medium | 0 (umbrella; children below) | 0 | - | - | 0 (live check after dev) | - |
| 2026-11-28 | Loop23h-approve-cap-by-activity | Low | 0 | 1 (selftest tmp-file lock, env, rerun pass) | - | - | 0 (not visible) | - |
Older rows: `.coord/lessons-archive.md`.

## 2026-11-24 A39-modularity-audit rule override
Umbrella item whose children merge into the umbrella branch before the director merges it to dev, ahead of Loop21 landing. User approved in chat 2026-11-24.
