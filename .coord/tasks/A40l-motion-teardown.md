# A40l-motion-teardown: end tweens and stale Settings callbacks at teardown; drop Kit leftovers

Tier: Medium · shared tween engine guard and Settings callbacks; no Platform, timers, save paths
State: accepted
Branch: `refactor/A40l-motion-teardown` in `.claude/worktrees/refactor/A40l-motion-teardown` (off `refactor/A40-ui-library` at Approve; merges back `--no-ff`)
Overrides: none
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Request
User, 2026-12-03 (via the A40 manager): fix the 4 P2 and 3 P3 findings of the umbrella test sweep in this child before A40's own check, hand test and merge to dev.

## Findings
- **Kind:** lifecycle bugs, source-proven, none seen live.
- **Source:** Codex Sol sweep `.coord/reports/A40-ui-library-testsweep.md` (umbrella branch) is the audit; Claude re-read each site at 13a9f189.
- **Root cause of P2 #3 and #4:** `Motion/Anim.cs:40-46` stops a tween only on `handle.Cancelled`. It never notices its owner leaving the TopLevel it captured. So discarded handles (PageTransition, LayoutMorph, MenuSkin, MenuStyle) and handles never cancelled on detach (SettingsSidebar, TabBar, UiToggle, TextField, progress) keep stepping detached controls.
- **P2 #1:** `LookFade.Capture` (26-28) renders before an owner exists; a throwing `Render` leaks the bitmap until GC.
- **P2 #2:** `SettingsWindow.RebuildWithFocus` (289) posts a Loaded callback with no generation or closed check; the recorder refocus (896) also has none. `Closed` (118) only disposes LookFade.
- **Open (settled in build step 1):** does closing a window detach its content, and do frames fire after close?
- **P3:** no `plain` class producer remains (C#, axaml), yet a selftest requires its selector; `Line` has no reader. A39c STATUS text: told to the parent.

## Plan
- **After:**
  - Anim: in each real frame, if `TopLevel.GetTopLevel(owner)` no longer equals the captured top, the tween ends at its final state (`step(1)`, `done` once) and stops. Ending (not dropping) runs `done`, which frees resources, and matches today's no-TopLevel rule. Test-driver path applies the same check only when the owner had a TopLevel at start. Covers every P2 #3/#4 site; those control files do not change.
  - Close: build step 1 probes a headless SettingsWindow. Detaches: Anim rule covers it. Else no frame after close: the row proves it inert. Else `Closed` ends them.
  - LookFade: dispose the bitmap and rethrow if `Render` throws.
  - SettingsWindow: `_rebuildGeneration` bumped per rebuild and at `Closed`, plus `_closed`. A stale or post-close callback skips focus. A stale morph settles to its end state (shells it inserted are not left at 0 height). The 896 callback captures its generation after `AfterSet`.
  - P3: drop `"plain"` from `LibraryStyles` and its selftest clause in one commit; delete `Line`.
- **Must not change:** pad summon/hide motion (its owner is the window, so the guard never trips), all tween curves and timings, Settings look.
- **Scope questions:** none. Linear, no split.
- **Test plan:** contract rows in `SelfTest/Contracts.cs`, behavior tests on a real headless window: `anim-ends-on-detach` (final state, done once), `settings-close-tweens` (per the probe), `lookfade-render-throw` (bitmap disposed; seam like `FrameDriverForTesting` if needed), `settings-stale-focus` (two rebuilds before Loaded: only the newest focuses and morphs; none after close). Hand: open/close Settings fast, switch pages fast, change theme, summon/hide the pad; nothing stuck or slower.
- **Gates:** `tools/gate.ps1 -Task A40l-motion-teardown -Base refactor/A40-ui-library -Offline` (build, selftest, Files, per commit); survival waived for earlier A40 lines. Codex review.
- **Commits:** P3; Anim; LookFade; Settings guard. Each builds and passes selftest.
- **Needs from you:** Approve; then the hand test.

## Files
- `product/AntiNotepad/Motion/Anim.cs`
- `product/AntiNotepad/UI/Motion/LookFade.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Parts.cs`
- `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Motion.Teardown.cs`

## Contracts
Four new rows; see Test plan.

## Approve
User, 2026-12-03: "Approve"

## For Codex
Brief: `.coord/tasks/A40l-motion-teardown-brief.md` (role worker). Commits: P3 alone, then the P2 fixes with their rows (shared Contracts.cs makes a 4-way split impractical).

## Check
- Verdict: accepted.
- Gate (`-Base/-Umbrella refactor/A40-ui-library -Offline`, 869fb745): build, selftest 102/104 (1 manual, 1 deferred), seam, tokens, contract, format, scope, size PASS. Survival FAIL only on A40c-A40h lines (waived by the brief).
- Codex lens review: accept, no proven findings. Rows: `anim-ends-on-detach`, `settings-close-tweens`, `lookfade-render-throw`, `settings-closed-callbacks`.
- Bounds: within plan except one justified deviation. P2 #2 narrowed to closed-window only: one palette/accent click queues two rebuild callbacks and the older one must start its once-only morph on the current page (`settings-picture-choice-morph` and two others fail under a generation or page guard). Probe: closed Settings content stayed attached and frames fired, so `Closed` clears Content.
- Commits: P3 alone; P2 fixes with rows; briefs/report; whitespace fix (gate format).
- Misses: brief r1 timed out (shown-window dispatcher pump hung 13 min); r2/r3 guard designs regressed morph rows; caught by selftest. Lesson: probe callback ordering before choosing a stale guard. Codex edited STATUS once on the branch; reverted.

## Hand test
Red slot dev copy (branch at dfa8922d). User, 2026-12-03: "Hand test passed"
