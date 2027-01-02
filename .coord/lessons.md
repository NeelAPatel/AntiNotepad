# Lessons

What the loop missed and how each reviewer scored, so rules improve from evidence (`.claude/skills/review-task/phases.md`, "Triage, lessons, scores"). One line per row, newest first. Only the director writes it, at Merge: the card's "Misses" lines plus the item's Scores row; branches never edit it. When a cause repeats, the director proposes a rule change. Keep recent rows here (budget 3 KB); older rows go to `.coord/lessons-archive.md`.

## Misses
Every failed gate, rework round, ask-user stop, failed hand test and bug found after merge. Cause: `plan` (findings or plan wrong), `code`, `test` (test or contract wrong), `env` (tooling, build, flaky), `conflict`, `judgment` (a call only the user could make). Caught by / should have caught: `gate`, `format`, `codex-review`, `design-review`, `contract`, `hand-test`, `user-later`.

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2027-01-02 | T33-release-runs-gate | Build (run 1) | plan | Codex | item chat | card lines contradicted each other and stopped the build | idea: card-wording-check |
| 2027-01-02 | T33-release-runs-gate | Check (review) | code | codex-review | selftest | the docs rewrite dropped release steps that still apply | - |
| 2027-01-02 | T33-release-runs-gate | Check | code | Advisor | selftest | unchanged notes with a long dash passed under code page 437 | - |
| 2027-01-02 | T33-release-runs-gate | Check (after accept) | code | Advisor | codex-review | release steps named the wrong version field and had no refused-tag step | - |
| 2027-01-02 | T33-release-runs-gate | Hand test | plan | user | item chat | hand steps expected a slot name a downloaded build cannot show | - |
| 2027-01-02 | A53-failed-save-retry | Gate | plan | gate | Plan | Files left out a selftest that expected the old behavior and a file at its size limit | idea: plan-files-check |
| 2027-01-02 | A53-failed-save-retry | Check (review, then re-review) | code | codex-review | selftest | ordering and in-flight save cases | - |
| 2027-01-02 | A53-failed-save-retry | Fix run 1 | plan | run result | item chat | the card wording asked Codex to wait for a yes, so the run did nothing | - |
| 2027-01-01 | A46d-old-notes-check | Build | plan | Codex | Plan review | the plan asked for a non-default value where a setting has one choice; check choices first | - |
| 2027-01-01 | A46d-old-notes-check | Build (3 stops) | plan | run result | Plan review | Terra medium stopped three times (load-rule wording, model check, no reason); Terra High with a short brief finished | idea: codex-brief-ban-wording |
| 2027-01-01 | A46d-old-notes-check | Check (review) | code | codex-review | selftest | a cleared-shortcut check passed on a rename; look up by action, not id | - |
| 2027-01-01 | A46c-note-safety-journeys | Check | env | user | item chat (reviewer brief) | reviewer ran 16 busy loops in 7 runs for about 30 min (PC at 100% CPU) without asking; the brief set no resource limit | pending: user runs /pstack:correct |
| 2027-01-01 | Loop58-gate-build-reliability | Build (run 1) | env | gate | Plan | a hover test flaked and Codex stopped after the first step; name known flakes in the build brief | - |
| 2027-01-01 | Loop58-gate-build-reliability | Check (review, then re-review) | code | codex-review | selftest | helper self-test did not use quoted paths, real tool wording or a failing load; helper dropped | idea: selftest-real-inputs |
| 2027-01-01 | Loop58-gate-build-reliability | Approve | override | user | - | Medium Findings audit and Plan review skipped at Approve; the item chat had probed the causes | - |
| 2027-01-01 | Loop57-post-mortem-fixes | Build (runs 1, 2) | env | run result | Plan | build brief said stop on a failing check, and a test step always fails inside the Codex sandbox; name expected failures | idea: codex-build-stop-on-sandbox-tests |
| 2027-01-01 | Loop57-post-mortem-fixes | Check (review and real runs) | code | codex-review | selftest | a failed verify counted as checked, and the self-test did not drive the real wrapper | - |
| 2026-12-31 | A52-selftest-icon-fade-lock | Merge (gate) | env | gate | gate | test build denied on a locked build file; passed with build reuse off | idea: gate-build-servers-off |
| 2026-12-31 | A52-selftest-icon-fade-lock | Check | code | item chat diff read | Codex build | new method inserted under another method's doc comment | - |
| 2026-12-31 | A51-hover-helper | Build (run 1) | plan | Codex | Plan review | "never launch the app" read as also banning the gate self-test; say what a ban covers | planned: Loop57-post-mortem-fixes |
| 2026-12-31 | A51-hover-helper | Build (two runs) | code | run result | build run | one run ended early and one hit its third-major stop | - |
| 2026-12-31 | A51-hover-helper | Build (fix 2) | plan | Codex | Plan review | one run over about 11 controls was too big; slice by control family | - |
| 2026-12-31 | A51-hover-helper | Check (review) | test | codex-review | guard test | a guard excluded a file by name, not by path | - |
| 2026-12-31 | A51-hover-helper | Check (readiness) | env | preflight | - | a self-test file-lock flake failed one commit once | planned: selftest-icon-fade-lock |
| 2026-12-31 | A46a-test-project-trial | Check (review) | plan | codex-review | Plan review | separate Dependabot groups would let pinned Avalonia versions drift apart; group across projects | - |
| 2026-12-31 | A46a-test-project-trial | Check (review) | code | codex-review | build run | a gate step over several projects must read each exit code, not the joined output | - |
| 2026-12-31 | A48-dev-exe-bare-launch | Build (two runs) | env | run result | - | two runs after a Files stop ended early with no blocker; next run treated as code | - |
| 2026-12-31 | A48-dev-exe-bare-launch | Check (guard review) | code | codex-review | Plan review | a rename destination was not checked against the protected folders; recorded as a limit | - |
| 2026-12-31 | A48-dev-exe-bare-launch | Build (step 3) | code | Claude | build run | no script had been run past the first check; `$Home` broke the installer | idea: build-run-runs-scripts |
| 2026-12-31 | A48-dev-exe-bare-launch | Gate | code | gate | build run | format errors left in test code | idea: build-run-runs-scripts |
| 2026-12-30 | Loop55-findings-offload | Build (run 1) | plan | Codex | Plan review | card did not say which steps are Claude's (`git worktree`) and pointed at a moved report | - |
| 2026-12-30 | Loop55-findings-offload | Check (review) | code | codex-review | selftest | a failed scout left a worktree and brief; `-Repro` refused once a read brief existed | - |
| 2026-12-30 | Loop55-findings-offload | Check (review) | plan | codex-review | Findings | scan inputs and the existing split threshold were missed; search callers of a rule before changing it | - |
| 2026-12-30 | T32-selftest-flake | Build | plan | Codex | Findings | a wait-based fix could not work: Avalonia holds the animation clock until the frame is composed | - |
| 2026-12-30 | T32-selftest-flake | Findings | env | user | Findings | Claude ran the 40-run repro and log search itself instead of Codex | planned: findings-offload |
| 2026-12-30 | A50-ui-guideline-fixes | Check (review, 2 rounds) | test | codex-review | the card's scenarios | press, gap and release checks must send real pointer input, not set the state | - |
| 2026-12-30 | A50-ui-guideline-fixes | Check (Codex use) | env | reviewer | build report | Codex gave no per-line checklist evidence and made no doc lookups although the card asked | - |
| 2026-12-13 | A45-release-e2e | Check (design review) | test | design-review | card inventory list | a data fixture names every container it must fill | - |
| 2026-12-13 | A45-release-e2e | Hand test | code | user | codex-review (library review) | hover and pressed looks follow properties, not pointer events | - |
| 2026-12-13 | A45-release-e2e | Hand test | code | user | hand-test (menu item) | compare a replaced control with Windows behavior, including a second right-click | - |
| 2026-12-13 | A45-release-e2e | Merge (preflight) | env | merge-preflight | - | one selftest run failed, then passed; the failing check was not captured | idea: selftest-flake |
| 2026-12-10 | Loop53-reset-tidy | Build (run 1) | plan | Codex | Claude before launch | launched before Claude's own edits and the script yes; the worktree write guard blocked those edits | - |
| 2026-12-10 | Loop52-intent-library | Build (run 1) | env | run result | - | run ended after step 1 with no blocker; rerun as -r2 | - |
| 2026-12-10 | Loop52-intent-library | Gate (item and merge) | env | gate | gate | build failed: access denied with build servers on; passed with them off (twice) | idea: gate-build-servers-off |
| 2026-12-10 | Loop52-intent-library | Check (review) | code | codex-review | - | wrong source in one entry | - |
| 2026-12-10 | Loop51b-launch-check | Findings | plan | user | planning doc | chat asked the user to start sharpen instead of reading its SKILL.md | done: Loop51b rule in docs/planning.md and subchat template |
| 2026-12-10 | Loop51a-plan-quality | Check (review) | plan | codex-review | Plan review | format check listed bad forms; specify what it accepts | - |
| 2026-12-10 | Loop51a-plan-quality | Check (re-review) | code | codex-review | selftest | block end matched any bold bullet; test where a parsed block ends | - |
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

## Scores
One row per merged item: what each check found. Empty rows on items that later had misses mean the reviewer is not earning its run.

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2027-01-02 | T33-release-runs-gate | Medium | 1 review rework, 2 fix runs; 1 build stop | 0 | 1 major (fixed, re-reviewed); 2 minors accepted | - | 0 (1 wrong step) | - |
| 2027-01-02 | A53-failed-save-retry | High | 2 fix rounds; 1 build stop | 1 | 5 majors, then 1 (all fixed; r2 accept) | accept-with-followup (local major fixed; save-coordinator noted) | 0 | - |
| 2027-01-01 | A46d-old-notes-check | Medium | 1 review rework verdict, 1 fix run; 4 build stops | 0 | 1 major (fixed, re-reviewed) | - | none (no hand test) | - |
| 2027-01-01 | A46c-note-safety-journeys | Medium | 1 review follow-up round (accept-with-followup) | 0 | none (no Codex; Claude review, 3 follow-ups done) | - | none (no hand test) | - |
| 2027-01-01 | A46b-steady-hover-tests | Low | 0 | 0 | - (no Codex run) | - | 0 (none needed) | - |
| 2027-01-01 | Loop58-gate-build-reliability | Medium | 2 build runs, 1 fix round, then the lock report dropped | 0 at merge (hover test flaked during the item) | 3 majors (2 fixed, 1 gone with the dropped code; final accept) | - | 0 (none needed) | - |
| 2027-01-01 | Loop57-post-mortem-fixes | Medium | 1 rework, 2 fix runs, then Claude edits on a yes; 2 build runs ended early | 1 (merge: locked build file, passed after the idle process was gone) | 2 majors (fixed, re-review accept) | - | 0 (none needed) | - |
| 2026-12-31 | A52-selftest-icon-fade-lock | Low | 0 | 1 (locked build file at merge) | - (no review) | - | - (nothing visible) | - |
| 2026-12-31 | A51-hover-helper | Medium | 2 fix runs, 5 slice runs | 2 (format, file size) | 1 major (accepted as a limit) | - | 0 | - |
| 2026-12-31 | A46a-test-project-trial | Medium | 1 fix run | 0 | 1 major, 1 minor (both fixed; re-review accept) | - | 0 | - |
| 2026-12-31 | A48-dev-exe-bare-launch | High | 2 fix runs | 1 (format) | guard review 1 major (limit) and 1 minor; code review 1 minor (fixed) | accept with follow-ups | 0 | - |
| 2026-12-30 | Loop56-codex-sandbox-sdk-pin | Medium | 0 | 0 | 0 (accepted, no findings; plan review 3 majors before Approve) | - | 0 (none needed) | - |
| 2026-12-30 | Loop55-findings-offload | Medium | 1 rework, 1 fix run; 1 build run stopped on a card fault | 0 | 4 majors (fix run accepted); later rule edits not reviewed | - | 0 (none needed) | - |
| 2026-12-30 | T32-selftest-flake | Medium | 2 fix runs | 1 (sandbox could not download packages) | 0 (accepted) | - | - (nothing visible) | - |
| 2026-12-30 | A50-ui-guideline-fixes | Medium | 2 review rework verdicts (tests only), accepted third | not recorded (final PASS) | test findings only, all fixed | - | 0 | - |
| 2026-12-16 | Loop54-item-numbering | Medium | 13 build runs; 1 re-plan (version 2); 2 review rework verdicts | not recorded | 5 findings (v1), 1 major (v2, fixed, not re-reviewed) | - | 0 | - |
| 2026-12-13 | A45-release-e2e | High | 4 fix rounds (r2 to r5) | 0 | 0 (accepted; 1 minor fixed) | 3 (2 fixed by r3, 1 wording) | 2 (steps 6 and 9; fixed) | - |
| 2026-12-10 | Loop53-reset-tidy | Low | 0 | 0 | 0 (accepted; 1 minor fixed) | - | 0 (none needed) | - |
| 2026-12-10 | Loop trial (rules 9-10) | - | PASS: Loop51b-launch-check and Loop52-intent-library ran the full new process (0 and 1 rework, 4 stops each, 0 card-fault build stops). User: "Record as passed". Separate review stays until one UI item passes | - | - | - | - | - |
| 2026-12-10 | Loop52-intent-library | Medium | 1 rework, 1 fix run | 2 (env, build servers) | 1 major (wrong source) | - | 0 | - |
| 2026-12-10 | Loop51b-launch-check | Medium | 0 | 0 | 0 (accepted first review) | - | 0 (none needed) | - |
| 2026-12-10 | Loop51a-plan-quality | Medium | 3 rework verdicts (majors 4, 2, 1), fix runs per stop rule; 0 build stops from card faults | 0 | 4 + 2 + 1 majors | - | 0 (none needed) | - |
| 2026-12-10 | Loop50-spiral-stop | Medium | 3 rework verdicts, 2 fix runs; 3 build runs stopped on card faults | 0 | 3 + 1 + 1 majors; 1 accepted as a limit | - | 0 (none needed) | - |
| 2026-12-10 | Loop49-codex-first-routing | Medium | 1 fix run, 1 review rework (r2 accepted) | 0 | 1 major (step-up "resume") | - | 0 (none needed) | - |
| 2026-12-09 | Loop47-lean-text | Medium | 3 review rounds (r1-r3 rework, r4 accepted) | 0 | majors found in r1, r2, r3, all text | - | 0 | - |
| 2026-12-09 | Loop46-reply-format-lock | Medium | 3 review fix rounds (text) | 0 | see review report | - | 0 | - |
| 2026-12-09 | Loop45-remove-phone-tailscale | Low | 0 | 0 | - | - | 0 | - |
Override (user, 2026-12-10): A45-release-e2e's item chat cuts the release; the director does not.
Older rows: `.coord/lessons-archive.md`.
