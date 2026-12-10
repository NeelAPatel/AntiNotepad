# Lessons archive

Rows moved out of `.coord/lessons.md` by Loop9-loop-slim (2026-11-12); same columns. Older first.

## Misses

| 2026-10-29 | A53-split-divider-height | Hand test | plan | hand-test | findings | dev already did what was asked; nobody checked Now | C26-item-card-loop (Findings "Now") |
| 2026-10-29 | A54-link-hover-click | Check r1 | plan | manager | findings | bug built without a reproduction; r1 claimed no fix | C26-item-card-loop (reproduce first) |
| 2026-10-29 | A54-link-hover-click | Hand test | judgment | hand-test | plan | scope (all URLs) asked only at hand test | C26-item-card-loop (scope questions) |
| 2026-10-29 | A42d-list-commands | Check (gate) | env | gate | none (sandbox has no network) | Check session sandbox cannot reach nuget.org (NU1900); master ran the online gate | - |
| 2026-10-30 | Loop2-loop-v3-1 | Check 3.1a | code | codex-review | codex-review | catch-up passed on a git enumeration failure | - |
| 2026-10-30 | Loop2-loop-v3-1 | Check 3.1b | code | codex-review | codex-review | merge preflight accepted labeled template placeholders | - |
| 2026-10-30 | Loop2-loop-v3-1 | Check 3.1c | code | codex-review | codex-review | RETEST missed incoming paths with spaces | - |
| 2026-10-30 | Loop2-loop-v3-1 | Check 3.1f | code | codex-review | codex-review | report copy broke after failover; capacity match too wide | - |
| 2026-10-30 | Loop2-loop-v3-1 | Build | env | manager | gate | Codex "model is at capacity" did not fail over to the backup | Loop2-loop-v3-1 (3.1f failover) |
| 2026-10-30 | Loop2-loop-v3-1 | Check 3.1g | code | codex-review | codex-review | lint failed escaped Markdown links; file as -Root passed | - |
| 2026-10-30 | T1-roadmap-overview | Check T1a | judgment | manager | manager | builder skipped the live refresh check in Done means; loop chat ran it | - |
| 2026-10-30 | T1-roadmap-overview | Hand test r1 | plan | hand-test | plan | approved lane design never drew where a branch starts or joins | - |
| 2026-10-30 | T1-roadmap-overview | Check r2 | plan | manager | plan | r2 brief set the fork parent as merge-base with dev; wrong for branch-from-branch | - |
| 2026-10-30 | T1-roadmap-overview | Build r3 | env | user | plan | Codex runs kept starting servers its sandbox cannot bind; xhigh on a Low item; user stopped the run; override: loop chat finished r3 on the user's go (rule "Codex implements") | idea: codex-speed-by-tier |
| 2026-10-31 | Loop4-retro-fixes | Build | judgment | manager | manager | a cleanup `rm -rf .coord/reports` in the worktree deleted tracked reports; restored from git at once | - |
| 2026-10-31 | Loop4-retro-fixes | Build | judgment | - | - | override: the loop chat built the item itself on the user's go (rule "Codex implements") | - |
| 2026-11-01 | A1-selftest-split | Check | judgment | reviewer | builder | build report missing the `## Plan deviations` heading; added at review (fill the report from the template headings before committing) | - |
| 2026-11-01 | A1-selftest-split | Build | judgment | - | - | override: the builder ran on Haiku, not Sonnet medium, on the user's go ("replace codex subagents with haiku"; rule: loop.md Sessions builder row) | - |
| 2026-11-01 | A2-store-split | Merge | plan | master | review | merge preflight "stale Head": `/review-task` committed after its gate, gate re-run by the master (second time after A1) | idea: review-gate-stale-head |
| 2026-11-01 | A3-calc-split | Check | env | reviewer | gate | gate Format flags every line of a split's new files; a whitespace pass was needed, so the sorted-lines proof ran before it, not after | idea: gate-format-split-baseline |
| 2026-11-01 | A4a-token-scan | Merge | judgment | - | - | override: steps squash onto umbrella branch `feat/A4-design-tokens`, which lands on dev once at the end, on the user's go ("branch off dev for feat/design-tokens, and then sub branches"; rule: one squashed commit per item onto dev, `docs/loop.md`); `tools/approve.ps1` always bases on dev, so step branches are cut by hand | idea: approve-base-branch |
| 2026-11-02 | A4b-design-dump | Build r1 | plan | reviewer | report | r1 wrote no code: brief left hidden-window cleanup and reaching the private `PadMenu.BuildMenu` undecided; r2 brief decided both | - |
| 2026-11-06 | A5-search-bar-overlap | Check (gate r1) | plan | gate | plan | Files listed the `SelfTest/` directory; name the exact area file | - |
| 2026-11-06 | A5-search-bar-overlap | Check (gate r1) | code | format | codex-review | two properties per line in an initializer; brief "one property per line" | - |
| 2026-11-06 | A5-search-bar-overlap | Check (gate r2) | plan | gate | plan | round brief said "none" under Files; always list a file under round Files | - |
| 2026-11-06 | A5-search-bar-overlap | Merge | plan | master | review | merge preflight "stale Head": catch-up for a STATUS-only dev commit forced a full gate re-run | - |
| 2026-11-06 | A6-note-switch-instant-swap | Check (gate r2) | plan | gate | plan | round brief lacked a Files list (second time after A5 r2) | idea: round-brief-files |
| 2026-11-06 | A6-note-switch-instant-swap | Merge | judgment | - | - | override: merged before the final hand test on the user's go ("Merge A5 and A6, both into dev, then run a new build"; rule: hand test before Merge, docs/loop.md) | - |
| 2026-11-08 | L7-lv4-playbook | Approve | judgment | - | - | override: L7 started with 3 items already building (cap 4, `approve.ps1 -Cap 4`) on the user's go ("yes L7 can start building by itself"; rule: cap 3 past Approve, docs/loop.md) | - |
| 2026-11-08 | L2-lv4-worktree-rules, L5-lv4-status-line | Approve | judgment | - | - | override: both passed Approve with L3, L4 and L7 holding the 3 slots (one-off cap bypass, cap stays 3) on the user's go, given in the "Agentic Levels 4+5 · native features" chat and relayed by it (rule: cap 3 past Approve, docs/loop.md) | - |
| 2026-11-09 | A10-hotkey-recorder | Build r1 (Codex lens review) | plan | codex-review | brief | the brief limited SettingsWindow.cs edits to the editor block while the window's Esc handler was unknown (Esc blocker); for key-capturing controls, Findings list every ancestor key handler | - |
| 2026-11-09 | A10-hotkey-recorder | Build r3 (online gate) | env | gate | gate | Format whitespace failed online; the offline gate does not run the online Format step | - |
| 2026-11-28 | Loop24-loop-check-fixes | Check | code | codex-review | codex-review | Stop-hook pre-scan trusted raw text (escaped isMeta/tool_result); stale-version flagged history lines; fixed r2 | - |
| 2026-11-28 | Loop24-loop-check-fixes | Merge | plan | merge review (director) | codex-review | item said READY with the Medium Codex review skipped; preflight does not test tier gates | Loop27-one-ready-check (planned) |
| 2026-11-28 | Loop24-loop-check-fixes | Rework r2 | env | item chat | brief | r2 Codex run had no work folder and edited the main checkout; reverted; every brief names its work folder | Loop27-one-ready-check brief rule |
| 2026-11-28 | Loop27-one-ready-check | Build | plan | codex (stopped) | plan | Plan assumed Loop15 unmerged, STATUS on the branch, a design review file; read base archive and STATUS rules before planning | - |
| 2026-12-02 | A40-ui-library | Hand test (A40i) | code | user side-by-side vs lab | lab match table | hover lingered then snapped on leave; Settings rail edges off; both passed per-child checks and only showed side by side with the lab | - |

## Scores

| 2026-10-29 | A55-split-view-clip | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-10-29 | A42c-checkbox-indent | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-10-29 | A42d-list-commands | Medium | 0 | 0 (1 env, offline pass) | 0 | - | 0 | - |
| 2026-10-29 | C30-loop-docs-v22-plan | Low | 1 (dormant follow-up) | 0 | - | - | - | - |
| 2026-10-29 | Loop1-process-v3 | Low | 0 | 0 | - | - | - | - |
| 2026-10-30 | Loop2-loop-v3-1 | Low | 5 (-r2 on a, b, c, f, g) | 0 | 7 | - | - | - |
| 2026-10-30 | T1-roadmap-overview | Low | 2 (-r2, -r3; r3 finished by the loop chat) | 0 | - | - | 1 | - |
| 2026-10-31 | Loop4-retro-fixes | Low | 1 (-r2: wording the user asked for) | 0 | - | - | - | - |
| 2026-11-01 | A1-selftest-split | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | A2-store-split | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | A3-calc-split | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T2-hot-files-stale-path | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T3-codex-unpause-docs | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T5-review-gate-stale-head | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T7-paused-state | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T4-selftest-diff-skip-timing | Low | 0 | 0 | - | - | - | - |
| 2026-11-01 | T6-gate-format-split-baseline | Low | 0 | 0 | - | - | - | - |
| 2026-11-02 | Loop5-reply-style | Low | 0 | 0 | - | - | - | - |
| 2026-11-04 | Loop6-loop-v5-wiki | Low | 0 | 0 | - | - | - | 0 |
| 2026-11-06 | T9-roadmap-step-rows | Low | 0 | 1 | - | - | - | - |
| 2026-11-06 | Loop7-top-level-rules | Low | 1 | 0 | - | - | - | - |
| 2026-11-06 | Loop8-merge-policy | Medium | 0 | 0 | 4 | - | - | - |
| 2026-11-06 | T10-roadmap-live-reload | Low | 0 | 0 | - | - | - (user said "merge it" before reporting checks) | - |
| 2026-11-06 | A5-search-bar-overlap | Medium | 1 (-r2 whitespace) | 2 | 0 | - | 0 | - |
| 2026-11-06 | A6-note-switch-instant-swap | Medium | 1 (-r2 lab removal) | 1 | 0 | - | - (merged before hand test) | - |
| 2026-11-06 | A7-version-rc2 | Low | 0 | 0 | - | - | - (no visible change) | - |
| 2026-11-06 | T11-roadmap-hide-rows | Low | 0 | 0 | - | - | 0 | - |
| 2026-11-28 | Loop23-dev-loop-neostack | Medium | 0 (umbrella; children below) | 0 | - | - | 0 (live check after dev) | - |
| 2026-11-28 | Loop23h-approve-cap-by-activity | Low | 0 | 1 (selftest tmp-file lock, env, rerun pass) | - | - | 0 (not visible) | - |
| 2026-11-28 | Loop24-loop-check-fixes | Medium | 1 | 0 | 2 | - | 0 (not visible) | - |
| 2026-11-28 | Loop25-doc-budgets | Low | 0 | 0 | - | - | 0 (not visible) | - |
| 2026-11-28 | Loop27-one-ready-check | Medium | 1 | 0 | 2 | - | 0 (not visible) | - |
| 2026-11-28 | T23-ci-gate-warn | Low | 0 | 0 (preflight failed twice on missing card sections) | - | - | 0 (not visible) | - |
| 2026-12-03 | A40-ui-library | Medium | 0 at umbrella (fix children A40j, A40k, A40l) | 0 | accepted | - | 0 (final pass) | - |

## Moved by Loop25-doc-budgets (2026-11-28)
Rows moved unchanged out of `.coord/lessons.md`, newest first.

### Misses

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-11-28 | T23-ci-gate-warn | Merge | plan | merge preflight (director) | gate | card reached /merge-task with no `## Check`, then no `## Hand test`; two merge tries | Loop24-loop-check-fixes card-section check (planned) |
| 2026-11-28 | Loop23c-pstack-update | Merge review | plan | merge review (director) | brief | stale peer names (Master 7, Roadmap Hub 1); take live director names from the director chats, not docs or memory | - |
| 2026-11-28 | Loop23e-codex-use | Build start | plan | Codex stop | brief | card misdescribed `usage.tsv` readers and asked for an online probe under "offline only"; the brief's Done must match its constraints | - |
| 2026-11-28 | Loop23d-chat-tree-template | Merge preflight | env | gate | gate | READY sent while the newest gate report was for an older dirty head; READY only after a gate at the clean tip | - |
| 2026-11-28 | Loop23d-chat-tree-template | Merge review | judgment | merge review (director) | codex-review | Medium item merged with no Codex review, and the item chat fixed a hook script itself; tier defaults and Codex-builds apply to tooling too | - |
| 2026-11-28 | Loop23-dev-loop-neostack | Cleanup | code | director | gate | a glob deleted ~120 tracked `*.codex.md` in a child worktree (restored, nothing lost); delete only what `git ls-files --others` lists | - |
| 2026-11-28 | Loop23-dev-loop-neostack | Approve and preflight | test | gate | test | `files-overlap.ps1` treats a card with no `## Files` as missing; umbrella preflight needs `## Children`; note both in the umbrella template | - |
| 2026-11-27 | Loop21-umbrella-items | Review round 2 | code | codex-review | test | the survival check passed falsely when git `diff.noprefix` was on, and umbrella autosquash flattened merge commits; run script tests with non-default git config | - |
| 2026-11-21 | Loop21-umbrella-items | Chain test | plan | user | brief | row parsers took only plain Child-of rows, not the `&nbsp;` indent real A39 rows use; test parsers against live STATUS rows, not made-up ones | - |
| 2026-11-19 | Loop16-poteto-trigger | Live check, review | test, code | codex-review | test | Stop self-tests were built from a hand-made transcript, so the real `isMeta` skill message, CRLF and a lowercase marker slipped; build hook self-tests from real transcript shapes | - |
| 2026-11-19 | Loop16-poteto-trigger (merge) | Merge | plan | merge-preflight | brief | the card heading was `## Check (item chat, date)`; preflight needs a bare `## Check` | - |
| 2026-11-19 | Loop17-chat-title-selfheal | Check | code | codex-review | test | paused/parked rows were skipped, a bare `paused` row lost its phase, and `done` gave no `[Merged]`; build title-hint self-tests from real STATUS row shapes | - |
| 2026-11-19 | Loop17-chat-title-selfheal | Build | plan | user | item chat | the chat changed its title before its STATUS row; set the row and the title in the same step | - |
| 2026-11-18 | A26-tab-at-text-start | Build | plan | codex-review | brief | Findings said Alt+Shift+arrows were unbound; they were taken at window level (first/latest note). Grep window-level key handlers in `UI/` before proposing any new shortcut | - |
| 2026-11-17 | A21-save-delay-setting (merge) | Merge | judgment | user-later | brief | the director staged A22/A23 cards and launch.json into the A21 merge commit; approve.ps1 then refused the next item (card must be untracked). At merge, `git add` only STATUS, lessons, pending, archive and the item's own files | - |
| 2026-11-17 | A23-paste-keep-structure | Review r4 | code | codex-review | brief | deep-nesting stack overflow, quadratic parse and dropped overlapping Ctrl+V found at review; a stress selftest (deep nesting, big input, overlapping calls) should have caught them; paste and parse briefs need size and depth checks up front | - |
| 2026-11-17 | A21-save-delay-setting | Build r1, r3 | env | gate, hand-test | brief | r1 ended without a green selftest and r3 hit the 45-minute limit with no report; ask Codex for a draft report after the first green selftest (done from r4). Preflight stale Head again (T16, A21): item chat edits the card after the gate | - |
| 2026-11-09 | A9-pinned-accent-ring | Build r1 (gate) | test | gate | brief | the new ring selftest hung the whole selftest (it set up Avalonia differently from the Design dump and stalled a later contract); a PadWindow selftest must install the Fluent theme, use a loaded seeded store and run last among contracts | - |
| 2026-11-06 | A7-version-rc2 | Merge | plan | master | review | merge preflight "stale Head" again (third time: A2, A5, A7); master re-ran the gate in the worktree | - |
| 2026-11-06 | Loop8-merge-policy | Build (scratch test) | code | builder | brief | per-commit selftest always failed: the app is a GUI-subsystem exe, so `& $exe` returns no output; copy the gate's process runner whenever a script launches the app | - |
| 2026-11-17 | A24-save-delay-cleanup | Build | plan | item chat | codex-review | plan step "clear the flag when a note is dropped" not implemented (a deleted note keeps its own unused flag, no store state left); card edit silently missed on CRLF line endings, so preflight failed on empty Check | - |
| 2026-11-19 | A32-selection-convert-menu | Check | process | item chat | codex-review | format failure got past Codex review; brief should have run dotnet format first | - |
| 2026-11-19 | A29-shortcut-map | Build run 1 | env | gate, run overlap | brief | Codex worker run 1 timed out on a hung selftest (gate and run overlapped) and wrote no report | - |
| 2026-11-19 | A29-shortcut-map | Hand test | plan | user | lab | lab export kept Ctrl+Enter as a default and the Help row icon was off; the user wanted no default key | - |
| 2026-11-20 | A31-list-default-type | Check | code | gate | brief | gate Scope and Format failed on the card; lesson: one path per Files bullet | - |
| 2026-11-20 | A34-pill-bar-per-mode | Approve | plan | files-overlap tool | card writer | card had no `## Files` section so approve.ps1 failed; add Files bullets when writing the Plan | - |
| 2026-11-20 | A34-pill-bar-per-mode | Build | plan | Codex run 1 stopped | card writer | brief named a file outside Files; check the Files list against the brief | - |
| 2026-11-20 | A34-pill-bar-per-mode | Gate | code | gate Format | brief | Codex edits could not be gate-formatted offline; run `dotnet format whitespace --include <file>` before reporting | - |
| 2026-11-20 | A34-pill-bar-per-mode | Build r11 | plan | item chat | plan | r11 on terra produced no changes twice for a large refactor; a refactor over 4 files with shared state starts on `worker` | - |
| 2026-11-20 | A34-pill-bar-per-mode | Check | brief | codex-review | brief | brief did not forbid eager data reads on the hide path; briefs for chrome code state no new work on the show/hide path | - |
| 2026-11-20 | A34-pill-bar-per-mode | Merge | env | merge-preflight | - | per-commit selftest failed once then passed on retry (flaky); design-hash updates sat in later commits and were folded into the first bar commit | - |

### Scores

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-11-28 | Loop23d-chat-tree-template | Medium | 1 (terra second run after a stale Finding) | 1 (stale dirty report at preflight) | - (skipped) | - | 0 (live check passed after dev) | - |
| 2026-11-28 | Loop23e-codex-use | Medium | 1 (r1: Windows-path selftest, network notes) | 0 | 0 (1 major disputed, disproved) | - | 0 (not visible) | - |
| 2026-11-28 | Loop23c-pstack-update | Low | 1 (director-name fix at merge review) | 0 | - (docs-only, no Codex) | - | 0 (not visible) | - |
| 2026-11-27 | Loop21-umbrella-items | Medium | 4 (r2-r5; r4 added the mock run at the user's ask) | 1 (r3: locked DLL, env) | 5 (3 in round 1, 2 in round 2, all fixed) | - | 0 (mock run 12/12 accepted in place of a live test) | - |
| 2026-11-19 | Loop16-poteto-trigger | Medium | 1 | 0 | 2 | - | 0 | - |
| 2026-11-19 | A29-shortcut-map | Medium | 4 | 0 | 5 | - | 2 | - |
| 2026-11-20 | A31-list-default-type | Medium | 1 | 1 | 0 | - | 0 | - |
| 2026-11-20 | A33-help-toggle-f1 | Low | 0 | 0 | 0 | - | 0 | - |
| 2026-11-20 | A34-pill-bar-per-mode | Medium | 4 | 2 | 4 | - | 4 | - |
| 2026-11-20 | A36-version-rc4 | Low | 0 | 0 | 0 | - | 0 | - |
| 2026-11-20 | A37-version-0-7-0 | Low | 0 | 1 | 0 | - | 0 | - |
| 2026-11-20 | T20-install-selftest-root | Low | 0 | 0 | 0 | - | 0 | - |
| 2026-11-22 | A38-version-0-7-1 | Low | 0 | 0 | 0 | - | 0 | - |
| 2026-11-22 | A35-ux-pass | High | 8 (A35a 1, A35b 2, A35c 4, A35g 1) | - | - | - | 1 (A35g) | - |
| 2026-11-19 | A32-selection-convert-menu | Medium | 4 | 1 | 1 | - | 0 | - |
| 2026-11-19 | Loop17-chat-title-selfheal | Medium | 1 | 0 | 2 | - | 0 | - |
| 2026-11-19 | Loop20-codex-labs-and-scout | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-11-19 | Loop19-review-task-chat-runnable | Low | 0 | 0 | 0 | - | 0 | - |
| 2026-11-08 | L1-lv4-native-guards | Medium | 0 | 0 | - | - | 0 | - |
| 2026-11-08 | L2-lv4-worktree-rules | Medium | 0 | 0 | - | - | 0 | - |
| 2026-11-08 | L3-lv4-agent-roster | Low | 1 (round 2 tests) | 0 | - | - | 0 | - |
| 2026-11-08 | L4-lv4-skill-diet | Low | 0 | 0 | - | - | 0 | - |
| 2026-11-08 | L5-lv4-status-line | Low | 1 (r2 wrap global line) | 0 | - | - | 0 | - |
| 2026-11-08 | L6-lv4-docs-diet | Low | 1 (r2) | 0 | - | - | 0 | - |
| 2026-11-08 | L7-lv4-playbook | Low | 0 | 0 | - | - | 0 | - |
| 2026-11-09 | A9-pinned-accent-ring | Medium | 3 (r2 selftest hang, r3 pin must not fade chrome) | 1 | 0 | - | 1 (pin button faded toolbar; fixed in r3) | - |
| 2026-11-12 | A10-hotkey-recorder | Medium | 4 (r2 Esc routing, r3 format, r4 no Windows key) | 1 | 0 | - | 1 (Windows key allowed; fixed in r4) | - |
| 2026-11-12 | A12-version-rc3 | Low | 0 | 0 | - | - | 0 | - |
| 2026-11-12 | Loop9-loop-slim | Medium | 0 (override: one umbrella branch for steps a-g instead of one branch per step, user "Approve, start it") | 0 | - | - | 0 | - |
| 2026-11-12 | Loop10-status-split | Medium | 1 (Check missing at merge; builder ran bounds check itself, /review-task is user-only) | 0 | - | - | 0 | - |
| 2026-11-12 | T12-settings-drift-readers | Low | 1 (Hand test line missing at preflight) | 0 | - | - | 0 | - |
| 2026-11-12 | T13-roadmap-fingerprint | Low | 0 (stale gate head at preflight; re-gated at tip) | 0 | - | - | 0 | - |
| 2026-11-12 | A13-search-toggle-off | Low | 0 (Check section missing at preflight; build chat filled it) | 0 | - | - | 0 | - |
| 2026-11-12 | A14-search-open-fade-up | Low | 0 (builder fixed Codex flaw: hide must end overlay at once; stale gate head at preflight) | 0 | - | - | 0 | - |
| 2026-11-12 | A15-notes-edge-pills | Low | 0 (scope widened at Approve: Win11 toast motion, by user) | 0 | - | - | 0 | - |
| 2026-11-12 | A16-saved-label-fade | Low | 0 | 0 | - | - | 0 (pass taken from user's /merge-task words, not a direct reply) | - |
| 2026-11-12 | A17-settings-toggle-animation | Low | 0 | 0 | - | - | 0 (hover fill tried and dropped at user request) | - |
| 2026-11-12 | A18-settings-segment-animation | Medium | 1 (round 2: glide lost on Settings rebuild) | 0 | - | - | 0 | - |
| 2026-11-13 | A19-settings-scroll-feel | Medium | 0 | 0 | - | - | 0 | - |
| 2026-11-15 | A20-overscroll-speed | Medium | 2 (r2 carry-over, r3 vertical overscroll dropped by user) | 0 | - | - | 0 | - |
| 2026-11-12 | Loop11-one-chat-flow | Low | 0 (user asked to fix then merge: card intro typo and lost sentence fixed on branch) | 0 | - | - | 0 | - |
| 2026-11-13 | T14-dirty-allowlist-codex-wake | Low | 0 (A16/A17 launched Codex detached with & or nohup, so no exit wake-up; Hand test section was missing at preflight) | 0 | - | - | 0 | - |
| 2026-11-16 | T16-roadmap-table-columns | Low | 0 (scope grew twice at the user's word: groups/filters, Excel-style filters; Check and Hand test sections missing and gate stale after the card commit at preflight) | 0 | - | - | 0 | - |
| 2026-11-17 | A21-save-delay-setting | High | 5 (r2, r4, r5, r6 plus r3 timed out) | 1 (Scope: Design.cs missing from Files) | 3 (2 major, 1 minor, fixed r5) | accept-with-followup (3, in pending) | 2 | - |
| 2026-11-17 | Loop12-chat-title-scheme | Medium | 0 (gate stale after the hand-test card commit at preflight) | 0 | - | - | 0 | - |
| 2026-11-17 | Loop12-chat-title-scheme-r2 | Medium | 0 (rework of a merged item) | 0 | - | - | 0 | - |
| 2026-11-17 | A22-wrap-hanging-indent | High | 1 (r2: format gate, result chips on wrapped lines) | 1 (Scope: directory Files entry; Check and Hand test sections missing and branch behind dev at preflight) | - | - | 0 | - |
| 2026-11-17 | A23-paste-keep-structure | Medium | 4 (r2-r5; scope grew to tables, marks, emoji, toast) | 0 | 3 (2 major, 1 minor, fixed r5) | - | 0 (1 emoji drawing gap logged, not a paste fault) | - |
| 2026-11-17 | A24-save-delay-cleanup | High | 0 | 0 | 0 | 0 | 0 | -
| 2026-11-17 | T17-multi-dev-instances | High | 0 | 0 | 0 | 1 (accept; tooltip removed) | 0 | -
| 2026-11-18 | A25-page-edge-stuck-after-hide | Low | 0 | 0 | - | - | 0 | -
| 2026-11-18 | Loop15-preflight-stale-head | Low | 0 | 0 | - | - | 0 | -
| 2026-11-18 | D3-release-checklist | Low | 0 | 0 | - | - | 0 | -
| 2026-11-18 | A21b-save-scheduler-extract | High | 0 | 0 | 0 | 0 | 0 | -
| 2026-11-18 | A27-recovered-folder-always-open | Medium | 0 | 1 | 0 | - | 0 | -
| 2026-11-18 | A26-tab-at-text-start | Medium | 2 | 0 | 1 | - | 0 | -

## 2026-11-24 A39-modularity-audit rule override
Umbrella item whose children merge into the umbrella branch before the director merges it to dev, ahead of Loop21 landing. User approved in chat 2026-11-24. (A39 merged to dev 2026-12-05; moved here by Loop Hub 5.)
| 2026-12-04 | T27-roadmap-work-atlas | Medium | 1 (r2: one site) | 0 | skipped (user: "Skip review"; preflight FAIL overridden at merge) | - | 1 | - |
| 2026-12-04 | A44-dev-copy-identity | Medium | 1 (preflight: first commit did not build alone) | 0 | skipped (user: "Skip review", Codex at limit) | - | 0 | - |
| 2026-12-04 | T27-roadmap-work-atlas | Hand test | plan | user | plan | two tools joining: ask "one address or two ports?" at Plan | - |
| 2026-12-04 | T27-roadmap-work-atlas | Check (r2) | code | item chat live probe | brief | a proxy brief lists the headers to forward (Content-Length dropped on POST) | - |
| 2026-12-04 | T27-roadmap-work-atlas | Build | env | codex gate | Approve | card `## Files` as backticked bullets at Plan; Codex sandbox blocks Python tempfile | - |
| 2026-12-04 | T29-atlas-retry-builds | Medium | 1 (r2: review fixes) | 0 | 3 | - | 0 | - |

| 2026-12-04 | T29-atlas-retry-builds | Check (Codex review) | plan | codex-review | brief | restart order (close before spawn) and proxy isolation were in the Plan, not in Done means; put ordering promises in Done means | - |
| 2026-12-04 | T29-atlas-retry-builds | Merge | process | merge-preflight (director) | item chat ready check | item said READY with card not accepted, no STATUS row, untidy subject, dirty-tree gate; run merge-preflight -Ready before READY | - |

## Moved 2026-12-08: Misses
| 2026-12-06 | T30-headless-visual-selftest | Merge (preflight) | test | merge-preflight | item chat gate | new exit-fade check had a 300 ms deadline and failed on a stalled clean build though it passed in the worktree; run a new timing check from a clean build several times before READY | - |
| 2026-12-06 | Loop31-codex-launch-preview | Check (Codex review) | code | codex-review | brief | guessing a brief's card from its file name failed three rounds (suffix strip ate real names); give briefs an explicit `Card:` line instead of guessing | Card line in brief templates |
| 2026-12-07 | Loop32-chat-start-rule | Check | code | item chat diff read | Plan | loosely worded plan line gave a stray word and a lost opt-out; state the exact new line in the card | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (Codex review) | code | codex-review | codex-review | parallel calls lost refused messages and a large log beat the hook timeout; brief shared-state and timing cases up front | - |
| 2026-12-07 | Loop39-chat-size-guard | Check (live test) | plan | live test | self-test | spec did not cover a chat with no log yet, so a new chat showed a false error; run one live turn before review | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Build | plan | Codex report | Plan | card said never launch yet required a full gate; say which side runs it | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Approve | judgment | approve.ps1 | - | user override ("Yes, override"): shared merge-preflight.ps1 with parked Loop33, which has no paused exemption | - |

## Moved 2026-12-08: Scores
| 2026-12-05 | A39-modularity-audit | Medium | per child (A39d stage 1 reworked; see child cards) | 0 | children: A39a, A39d accept; A39c waived (user); no umbrella review | A39c, A39d accept (nits fixed) | 0 | - |
| 2026-12-06 | Loop30-merge-chat-guard | Medium | 4 (r2-r5: false blocks, untitled chat, role names) | 0 | n/a (r5 review skipped by user) | - | 0 | - |
| 2026-12-06 | T30-headless-visual-selftest | Medium | 1 (b5 review fix, then deadline fix) | 0 | 2 | - | 0 | - |
| 2026-12-06 | Loop31-codex-launch-preview | Medium | 5 (r2-r6: review findings, then explicit Card line) | 0 | 6 | - | 0 | - |
| 2026-12-06 | Loop29-ready-hook | Medium | 1 (r2: stamp write best effort, wrong-worktree call keeps stamp) | 0 | 2 | - | 0 | - |
| 2026-12-07 | Loop32-chat-start-rule | Low | 1 (r2: wording) | 0 | - | - | 0 | - |
| 2026-12-07 | Loop42-checks-by-changed-files | Medium | 0 | 0 | 0 | - | 0 | - |
| 2026-12-07 | Loop40-director-chat-limits | Low | 0 | 0 | - | - | 0 | - |
| 2026-12-07 | Loop39-chat-size-guard | Medium | 1 (r2: lost messages, timeout, five check findings) | 0 | 3 major, 1 minor | - | 0 | - |

## Moved at the Loop44b-2-limit-resume merge (2026-12-08)
Misses:

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44a-directors-table | Approve | judgment | approve.ps1 | - | parked Loop33 files blocked Approve again (see Loop42); parked items have no exemption | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat probe | selftest | broken list let a non-director titled "Master ..." merge; its warning printed unseen; probe failure paths | - |
| 2026-12-08 | Loop44a-directors-table | Check | plan | chat probe | Plan | READY check threw until the list reached the main checkout | - |
| 2026-12-08 | Loop44a-directors-table | Check | code | chat grep | Files | a page still stated director numbers | - |
| 2026-12-08 | Loop44a-directors-table | Check | env | gate | gate | app selftest shortcut-map hit a locked index.json.tmp | - |
| 2026-12-08 | Loop44a-directors-table | Check (Codex review) | code | codex-review | selftest | unreadable card let a non-director push; READY named the wrong director | - |
| 2026-12-08 | Loop44a-directors-table | Ready check | judgment | merge-preflight | Check | a file added by a round brief was not added to the card Files | - |

Scores:

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44a-directors-table | Medium | 3 (r2-r4: guard faults, review findings) | 1 (flaky, passed on rerun) | 2 proven, 2 minor | - | 0 | - |

## Moved at the Loop51a-plan-quality merge (2026-12-10)

| Date | Item | Found at | Cause | Caught by | Should have caught | Lesson (one line) | Rule change |
|---|---|---|---|---|---|---|---|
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

| Date | Item | Tier | Rework rounds | Gate fails | Codex review (proven) | Design review (findings) | Hand-test fails | Misses after merge |
|---|---|---|---|---|---|---|---|---|
| 2026-12-08 | Loop44b-2-limit-resume | Medium | 5 (r2-r6) and 1 small Claude fix | 0 | 10 major across 4 rework verdicts (1 accepted as a limit) | - | 0 | - |
| 2026-12-08 | Loop44b-1-run-report | Medium | 2 Codex fix rounds (r3, r4) after r2, 4 small Claude fixes | 0 | 6 proven in first review, 1 major in final | - | 0 | - |
