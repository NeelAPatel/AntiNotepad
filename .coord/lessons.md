# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-10 | Loop50-spiral-stop | Build (run 1) | plan | Codex | Plan review | brief banned all git; `.agents/` read-only to the sandbox (3rd protected-folder miss) | done: Loop50 preview refuses restricted Files |
| 2026-12-10 | Loop50-spiral-stop | Build (run 2) | plan | gate | Claude before launch | Files not in the gate's list-item format | - |
| 2026-12-10 | Loop50-spiral-stop | Build (run 3) | plan | Codex | Claude | a fix-wording line contradicted the plan | - |
| 2026-12-10 | Loop50-spiral-stop | Check (review) | code | codex-review | selftest | limits numbers unchecked; item ID ending -r4 read as a round | - |
| 2026-12-10 | Loop50-spiral-stop | Check (r2, r3) | code | codex-review | Plan | round names ambiguous ("-rN" item or round) | idea: rxyz-round-names |
| 2026-12-10 | Loop50-spiral-stop | Merge | env | merge-preflight | Plan | dev's old preflight cannot read the new limits verdict; merged on the branch's own PASS (user) | - |
| 2026-12-10 | Loop49-codex-first-routing | Build (run 1) | env | run report | Plan | sandbox cannot write `.claude/`, `.codex/`; make those edits before launch (2nd sandbox miss) | planned: Loop50-spiral-stop |
| 2026-12-10 | Loop49-codex-first-routing | Build (run 1) | env | exit error | Plan | the run edited the wrapper running it; launch an untouched copy | - |
| 2026-12-10 | Loop49-codex-first-routing | Build (run 1) | plan | Claude | Plan review | a "never" failure rule contradicted today's behavior | - |
| 2026-12-10 | Loop49-codex-first-routing | Fix run 1 | plan | lens review | Findings | Files missed two docs with old role names; search old names before Plan | - |
| 2026-12-10 | Loop49-codex-first-routing | Check (review) | plan | codex-review | Plan review | step-up rule said "resume", which the wrapper cannot do | - |
| 2026-12-08 | Loop44b-2-limit-resume | Approve | env | approve.ps1 | - | files-overlap counted a merged worktree | idea: parked-items-exemption |
| 2026-12-08 | Loop44b-2-limit-resume | Build (run 1) | plan | codex | Plan | brief required Git Bash, which the sandbox cannot start | - |
| 2026-12-08 | Loop44b-2-limit-resume | Check (run 2) | code | chat probe | selftest | selftests passed while the alert never printed; run the real wrapper | planned: Loop44c |
| 2026-12-08 | Loop44b-2-limit-resume | Check (Codex reviews) | plan | codex-review | Plan | reset, approval and timer rules were not in the brief | idea: plan-lines-have-steps |
| 2026-12-08 | Loop44b-2-limit-resume | Hand-over | plan | item chat | Plan | offered to skip a review the ready check requires | - |
| 2026-12-08 | Loop44b-2-limit-resume | Check (r6) | plan | chat probe | Plan | brief did not say which reader trusts each kept field | idea: plan-lines-have-steps |
| 2026-12-08 | Loop44b-2-limit-resume | Hand-over | code | item chat | Plan | a Plan line had no step; the takeover rule was missed | idea: plan-lines-have-steps |
| 2026-12-08 | Loop44b-1-run-report | Build | env | item chat | - | Terra build ended early with 3 of 5 steps not started; Luna xhigh finished | - |
| 2026-12-08 | Loop44b-1-run-report | Check (r2 probe) | code | chat probe | selftest | fixtures passed while five bugs showed on a real recorded feed; test against a real recording | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Check (Codex review) | code | codex-review | selftest | eight faults in watcher, result and preview, mostly failure paths | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Check (final review) | code | codex-review | selftest | the word "quota" in a task or folder name turned a crash into model failover | planned: Loop44c |
| 2026-12-08 | Loop44b-1-run-report | Ready check | plan | merge-preflight | Plan | a chat inside its worktree cannot update its STATUS row | planned: Loop44k |

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-10 | Loop50-spiral-stop | Medium | 3 rework verdicts, 2 fix runs; 3 build runs stopped on card faults | 0 | 3 + 1 + 1 majors; 1 accepted as a limit | - | 0 (none needed) | - |
| 2026-12-10 | Loop49-codex-first-routing | Medium | 1 fix run, 1 review rework (r2 accepted) | 0 | 1 major (step-up "resume") | - | 0 (none needed) | - |
| 2026-12-09 | Loop47-lean-text | Medium | 3 review rounds (r1-r3 rework, r4 accepted) | 0 | majors found in r1, r2, r3, all text | - | 0 | - |
| 2026-12-09 | Loop46-reply-format-lock | Medium | 3 review fix rounds (text) | 0 | see review report | - | 0 | - |
| 2026-12-09 | Loop45-remove-phone-tailscale | Low | 0 | 0 | - | - | 0 | - |
| 2026-12-08 | Loop44b-2-limit-resume | Medium | 5 (r2-r6) and 1 small Claude fix | 0 | 10 major across 4 rework verdicts (1 accepted as a limit) | - | 0 | - |
| 2026-12-08 | Loop44b-1-run-report | Medium | 2 Codex fix rounds (r3, r4) after r2, 4 small Claude fixes | 0 | 6 proven in first review, 1 major in final | - | 0 | - |
Older rows: `.coord/lessons-archive.md`.
