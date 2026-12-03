# A40-ui-library board (queue, order, landed)

Umbrella branch `refactor/A40-ui-library`, cut 2026-11-28 from the A39 umbrella tip c9d3f4c (A39a and A39b in). Children branch from it and merge back `--no-ff`; the umbrella never goes to dev before the user says so. One writer at a time.

| Order | Child | Tier | State | Unblocks |
|---|---|---|---|---|
| 1 | A40b-timing-tokens | Low | landed 18e9b62 | all |
| 2 | A40c-button-tip | Medium | landed 3750526 | rest |
| 3 | A40d-toggles-inputs | Medium | landed d7be9cf1 (Codex review still pending; Survival waived) | A40f |
| 4 | A40e-lists-menus | Medium | landed 9fa8bed5 (menu polish follow-up: cache flyout, dim disabled rows/icons, ease dropdown/hero animation) | A39d |
| 5 | A40f-settings-kit | Medium | landed 470a9fc0 | A39c |
| 6 | A40g-status-feedback | Medium | landed d5a50b97 | |
| 7 | A40h-retire-kit | Low | landed 1d0d0465 | |
| 9 | A40j-hover-exit-fade | Medium | landed 6c00ca63 | |
| 10 | A40k-settings-rail-align | Low | landed 36c90c7f | |
| 8 | A40i-final-lab-check | Low | done; both fixes (A40j, A40k) landed | |
| 11 | A40l-motion-teardown | Medium | starting (Codex sweep 2026-12-03: 4 P2 teardown/guard findings + 3 P3 leftovers; report .coord/reports/A40-ui-library-testsweep.md) | umbrella check |

Plan: `.coord/tasks/A40-ui-library.md` (main checkout).

Lab vs principles audit (A40c helper, 2026-11-29): about 35 disagreements for A40d-A40h in `lab-vs-principles-ALL-other-families.md` in the shared notes folder C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_0e06edbe-a976-4d6f-bbef-dce84b52efb1/. Each brief for A40d-A40h must include its family rows (lab build wins unless the user says otherwise; ask at Plan).

Theme and Settings revamp (own item, user 2026-11-30): not part of A40. Manager starts its Findings and Plan chat after A40f lands (it uses the Settings kit); build only after the user approves its Plan, and sequence with A39c. Spec: colors chat a40c-colors-LOCKED.md (section 4).

From the A40c hand test (user, 2026-11-30): (1) dropdown list shows no hover wash on the SELECTED row (A40e brief). (2) Expandable sections are not in lab format (A40f brief). More expected; user judges once lab schematics are ported. Theme revamp item also gets a new Experimental settings tab (first entry: chrome button size 32/40 px as a live toggle); running list: side-session-notes `experimental-tab-running-list.md` in the A40c notes folder. A40c: Codex r4 accepted, speed after-baseline passes (23.3 vs 26.7 ms; p95 29.8 vs 34.9), waits on the user hand-test pass.

Lab check timing (user via A40d chat, 2026-11-30): per-child hand tests check the controls in the real app; the full side-by-side check against lab out101 happens once at the end (row 8), after A40h. Children still build to the lab match table. A40d accepted on that basis.

From A40f (for the umbrella-to-dev merge, lessons.md Misses): register Avalonia selftests via Contracts.cs, never Run.cs (it hangs); merge-preflight matches the card Files list by exact path, no globs; a failed preflight scratch cleanup can leave the worktree on a detached HEAD (git checkout the branch). Codex runs r3-r5 hit the 45 min limit; the user is trialing shorter runs with Claude running the gate and design hash (memory codex-split-runs-trial). SettingsWindow.cs grew 1033 to 1237 lines (A39c splits it). Unproven, not fixed: short tweens not cancelled when their window closes; focus callback without generation guard; LookFade bitmap not disposed if Render throws. Menu polish from A40e still open. A42-pin-inset starts after A40f (waiting row in STATUS).

From A40g: follow-ups outside A40g: move the shortcut-take dialog onto Dialog; move the DEV/slot/mode chips onto Badge (fold into A40h or its own small item, decide at A40h Plan).

From A40i (2026-12-02): A40j-hover-exit-fade (Medium): on pointer leave the hover lingers then snaps off instead of fading like the lab (buttons, dropdown/list/menu rows, Settings); exit handlers exist, so the cause is in the fade itself. A40k-settings-rail-align (Low): Settings sidebar search box (24-229 px) and Control preview button (32-155 px) do not share the sidebar items' edges (41-211 px at 32 px chrome). 40 px chrome misaligns the pad bars: user says leave it in Experimental, low priority, no child.

From A40j (2026-12-03): root cause was a crash hook touching Dispatcher.UIThread before Avalonia setup, so all animations ran at about 5-9 fps (installed copy too, since at least 2026-10-23). After A40 lands on dev: retake the A39b speed baseline (old show/hide numbers were taken with the slow animations).
