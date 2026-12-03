# A40j-hover-exit-fade

Tier: Medium · shared hover easing across control families
State: accepted
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1
Parent: A40-ui-library (umbrella `refactor/A40-ui-library`, cut at 12938139)
Branch: `refactor/A40j-hover-exit-fade` · worktree `.claude/worktrees/refactor/A40j-hover-exit-fade`

## Request
A40i lab check (user, 2026-12-02): "When i move my mouse away from most elements, the animation doesnt occur to fade out its hovered state back to normal. it kinda hangs in the air then snaps away. ... I think it doesnt happen in the lab." Same for dropdown/list/menus and "some hover state issues" in Settings. Toggles/segments/chips/fields: "Match".

Done: hover fades out over the lab duration on every affected family; a selftest proves the exit fade (value moves over the token duration, not a snap); gate passes; hand test passed side by side with lab out101; READY printed.

## Findings

### F1. The hover exit curve holds still, then jumps (measured math, both apps)
- `MotionTokens.Win11Exit = CubicBezier(1, 0, 1, 1)`. With x1 = x2 = 1 this is x = 1-(1-s)^3, y = 3s^2-2s^3.
- Over 83 ms the eased value is about 0.01 at 50 % of the time, 0.15 at 90 %, then 1.0 at the end. About two thirds of the change lands in the last frame or two. That is "hangs in the air then snaps away".
- The user's hover decision (LOCKED-DECISIONS 20, chose "B" in `hover-feel-demo.html`) was felt in CSS: `transition: opacity 83ms` with no timing function, so CSS `ease` (0.25, 0.1, 0.25, 1) in both directions. The accelerate curve was never what the user picked by feel.

### F2. Per-family path table (lab vs product)
| Family | Lab path | Product path | Exit easing lab / product | User |
|---|---|---|---|---|
| Buttons (Plain/Outlined/Tonal/Filled) | `Proposed/ActionButton.States.cs` `Anim.Run` 83 ms | `UI/Controls/Buttons/UiButton.cs` `SetState` `Anim.Run` 83 ms | Win11Exit / Win11Exit | mismatch |
| Chrome icon highlight, focus ring | `Kit/ChromeButton.cs` | `UiButton.cs` highlightFade / focusFade | Win11Exit / Win11Exit | mismatch (part of row 1) |
| Dropdown face | `Proposed/ChoiceField.cs` Hover() | `UI/Controls/Lists/ChoiceField.cs` wash | Win11Exit / Win11Exit | mismatch |
| List and dropdown popup rows | `Proposed/ListStyles.cs` BrushTransition 83 ms | `ListStyles.cs`, `RowHighlight.cs` BrushTransition 83 ms | linear / linear | mismatch |
| Menu rows | `Proposed/MenuSkin.cs` BrushTransition | `UI/Controls/Menus/MenuSkin.cs` BrushTransition | linear / linear | mismatch |
| Settings rows and sidebar hover | `Proposed/SettingsKit.cs` BrushTransition 83 ms (alpha brush) | `SettingsItem.cs:88`, `SettingsSidebar.cs:59` BrushTransition 83 ms | linear / linear | mismatch |
| Settings selection tint | `SettingsKit.cs` BrushTransition | `SettingsSelectionFade.cs` `Anim.Run` | linear / Win11Exit | (selection, not hover) |
| Toggles, segments, chips, text/number fields | `Proposed/*` `Anim.Run` 83 ms | `UI/Controls/Toggles/*`, `Inputs/*` `Anim.Run` | Win11Exit / Win11Exit | **match** |

- Settings row hover is linear in both apps (corrected 2026-12-02: an earlier draft read the selection fade as the hover path).
- Buttons and the dropdown face run the same curve in both apps, yet only the product was flagged. Family 2 runs the same curve too and matched. So the curve alone does not explain the buttons/face report.
- List and menu rows are linear in both apps, so the curve cannot explain them at all.
- Both apps put the wash strength in brush alpha (`RowPaint.Brush`, `ProposedPaint.Alpha`), so the lab's "Opacity-based brush flashes mid-fade" trap does not apply.
- Same `Anim.Run` frame loop in both apps (`Motion/Anim.cs`; product only adds a test frame driver). No render throttling in `Program.cs` beyond a small Skia GPU cache and opt-in software rendering for Solid material.

### F3. Runtime trace, run 1 (measured, 2026-12-02)
Uncommitted probe (`ANTINOTEPAD_HOVERPROBE`), blue dev slot, user hovered pad bar buttons and Settings. Log kept at `build/hover-probe-run1.log` (not committed).
- Clean exit (1422177): exit event to first frame 0.7 ms; frames every ~4 ms; eased value 0.012 at 18 %, 0.113 at 51 %, 0.568 at 91 %, then 1.0. **The curve alone gives hang-then-snap on healthy frames.**
- Stalled exits (1426460, 1427736, 1428545): first frame, then **no frame for 135-362 ms**, then the end value. Stalls also hit some enter fades (1427208 to 1427509, 300 ms). A better curve cannot fill a gap with no frames.
- Not yet attributable: run-1 probe wrote the log file synchronously on the UI thread every frame (could itself stall), logged no window or control name, and caught no list-row or menu-row exits.

### F4. Runtime trace, runs 2-4 (measured, 2026-12-02)
Probe v2/v3 (uncommitted): buffered background writes; names control and window; class handler on PointerExited (Button, ListBoxItem, MenuItem, SettingsItem) plus the next 12 frames; tooltip open/close; a 5 ms UI-thread heartbeat; every 3 s an idle 40-frame chain on each visible window (no input needed). Logs `build/hover-probe-run2.log`, `-run3-gpu.log`, `hover-probe.log` (software); not committed.
- **Stalls are real, not a probe artifact.** Run 2 (162 user exits, pad and Settings windows): frames repeatedly arrive at a steady ~155 ms cadence; 21 exits had a gap over 60 ms. Same with and without an open tooltip, in both windows, on Button, RepeatButton and SettingsItem.
- **No input needed.** Idle frame chain on the visible, active pad window: 15-19 of 40 frames slow, worst 188-192 ms, every chain. UI-thread heartbeat: a ~187 ms gap every ~187 ms.
- **Not busy, not GPU.** Process CPU 16 ms over 10 s while stalling. Same result with software rendering (`ANTINOTEPAD_RENDER=software`).
- **Product-specific (A/B).** Scratch copy of the lab source with the same probe, launched from the same shell: 0 of 40 slow frames, worst 21-31 ms, no heartbeat gaps after startup. Not yet conclusive: the lab copy was Release and started with Start-Process, while the dev copy is Debug with dev-only runtime code and started by dev.ps1 (runs A-C below).
- Cause not yet found. Not the Avalonia render path (software is the same), not tooltips, not per-frame work (idle). Candidates: something on the product UI thread blocking without CPU (a wait, a Win32 hook or message filter), or a dev-only periodic job. List and menu rows were not hovered in run 2 (no ListBoxItem/MenuItem exits), but they use the same frame clock.

### F4b. Stall A/B runs (measured, 2026-12-02, no user input; script and logs in session scratchpad)
| Run | Build | Launch | Dev flag | Idle chain (40 frames) |
|---|---|---|---|---|
| Lab copy + probe | lab source, Release | Start-Process | n/a | 0 slow, worst 21-31 ms |
| dev.ps1 | A40j tip, Debug dev | dev.ps1 | 1 | 15-19 slow, worst 188-192 ms |
| A | same | Start-Process, fresh data | 1 | 30 slow, worst 126-129 ms |
| B | same | Start-Process, fresh data | unset | 19-21 slow, worst 112-113 ms |
| C | pre-A40 base 1d45fdee (dev tip), Debug dev | Start-Process, fresh data | 1 | 26 slow, worst 221 ms |
- **Pre-existing:** the stall is on dev before any A40 work, so A40 did not cause it. Not the dev flag, not dev.ps1, not GPU (F4).
- The gap length varies by run (112-221 ms) but is steady within a run; heartbeat gaps match the frame gaps, and the process uses almost no CPU. That points to a timed wait or a short-sleep loop on the UI thread, not rendering work.
- Not measured: the Release build (installed copy is off limits; a Release dev build would show it).

### F4c. Stall root cause (measured, 2026-12-02)
Bisect in a scratch copy of the A40j tip with switches (`ANTINOTEPAD_BISECT`), 22 s idle runs, idle 40-frame chain:
| Switch | Slow frames / 40 | Worst gap |
|---|---|---|
| control | 18-20 | 142 ms |
| no tray / no window hooks / no single-instance attach / all three | 18-21 | 112-128 ms |
| no window material (TransparencyLevel None) | 19-21 | 113 ms |
| extra plain `Window` beside the pad | 18-30 (plain window too) | 113 ms |
| **skip `Dispatcher.UIThread.UnhandledException +=` in `Program.RunApplication`** | **0** | **31-34 ms** (lab: 21-31) |
| **P1 prototype: same hook moved to `AppBuilder.AfterSetup`** | **0** | **29-32 ms** (control in the same session: 17-18 slow, 126-129 ms) |
- Measured: touching `Dispatcher.UIThread` in `Program.RunApplication` before `AppBuilder...StartWithClassicDesktopLifetime` causes the stall; wiring the same hook after setup removes it. While stalled the UI thread sits in a plain wait with near-zero CPU, so every timer, `RequestAnimationFrame` and `BrushTransition` in the process runs in 110-220 ms steps.
- Inferred, not measured: the exact Avalonia mechanism. Both builds end with the same `Win32DispatcherImpl` (reflection on the dispatcher's impl fields), so it is not a wrong implementation; the early-created dispatcher's wake-up state is the likely culprit.
- Introduced no later than 2026-10-23 (`git log -S`, 791d59ec N1-antinotepad-identity). The line runs in every build, so the **installed copy has it too**: all its animations step at about 5-9 fps.
- Pre-existing on dev (run C), product-wide: pad, Settings, popups; all animations, not only hover. The lab subscribes nothing before setup.

### F5. What explains the user's report
- Every family: the late-woken dispatcher (F4c) turns an 83 ms fade into one or two steps 110-220 ms apart: "hangs in the air then snaps away". The lab has the same curves (F2) on a healthy dispatcher, which is why only the product was flagged.
- Buttons, dropdown face, fields, toggles also use the accelerate exit curve (F1), which back-loads the change even on healthy frames. The lab uses the same curve and the user accepted the lab, so it stays (see Plan).
- (Inference) Family 2 "Match" fits: those controls were judged on enter, selection and focus more than hover-out, and stalls are intermittent.

## Plan
Goal: hover fades out like lab out101 on every family. Smallest change: create the UI dispatcher only after Avalonia's platform is set up; keep the lab's curves.

### P1. Dispatcher after platform setup (the fix)
- `product/AntiNotepad/Program.cs`: move the `Dispatcher.UIThread.UnhandledException` crash-log subscription out of `RunApplication` (before AppBuilder) into `AppBuilder.AfterSetup(...)` on the same builder chain (prototyped: F4c). Crash logging keeps the same behavior and the same `log.LogCrash` call. Nothing else in `Main`/`RunApplication` may touch `Dispatcher.UIThread` before setup.
- No control, token or curve changes. `MotionTokens.Win11Exit` stays (dialogs, toasts, overlay, and hover all match the lab's curves).

### P2. Selftest (registered in `Contracts.cs`, never `Run.cs`)
- `dispatcher-after-setup`: the startup code path does not touch `Dispatcher.UIThread` before the Avalonia builder starts (structural check of `Program.RunApplication` order), and the crash hook is still wired after setup. This is the guard that fails on today's code.
- `hover-exit-fade`: with the test frame driver, a `UiButton` hover exit moves the wash over `MotionTokens.HoverWash` (value strictly between rest and hover at 50 % and 90 % of 83 ms, rest at 100 %), and a list/menu row wash uses an 83 ms BrushTransition. Proves "fade, not snap" at the control level; it uses fake frames, so it already passes today and is not the regression guard.
- `dispatcher-after-setup` is the guard that fails first. It scans `Main` and `RunApplication` up to the builder call for any `Dispatcher.` use. Gap: a static initializer elsewhere could still touch the dispatcher early; the real proof is the idle frame-chain probe, failing before and passing after, pasted in the report.
- Repro outside the selftest (not committed): the idle frame-chain probe, failing before (18-20 slow of 40) and passing after (0 slow), pasted in the report with the gate output.

### P3. Checks
- `tools/speed-baseline.ps1` before and after (startup and show/hide timing go through the same dispatcher; expect equal or better).
- Gate: `tools/gate.ps1 -Task A40j-hover-exit-fade -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`.
- Hand test (user): side by side with lab out101, hover exit on pad bar buttons, a Settings row, a dropdown popup row, a pad menu row, a toggle; plus a quick pad show/hide feel check (all animations get smoother). Reduced motion: hover snaps in both apps (unchanged, L12/30).

### Build
- Codex implements P1 and P2 in one short run (one commit `A40j-hover-exit-fade: create the UI dispatcher after platform setup`, the guard selftest and the fix together). Claude runs the probe A/B, speed baseline, gate and DesignHash. The uncommitted probe is reverted before Codex starts.
## Files
- `product/AntiNotepad/Program.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Startup.cs`
- `.coord/tasks/A40j-hover-exit-fade.md`
- `.coord/tasks/A40j-hover-exit-fade-b1.md`
- `.coord/tasks/A40j-hover-exit-fade-review.md`
- `.coord/reports/A40j-hover-exit-fade.review.md`
- `.coord/reports/A40j-hover-exit-fade.md`
- No design-contract or size-exception change expected.

## Notes for READY
- A39b-speed-baseline show/hide numbers were taken on the stalled dispatcher; the baseline shifts after this lands.
- Risk: other pre-setup `Dispatcher` access in static initializers (none found by the bisect: the single skip restored lab timing). Follow-up only if the user still feels the accelerate exit curve as a snap once frames are healthy: a hover-only exit easing, lab-first.

## Approve
Approved by the user, 2026-12-02 ("Approve"). Curves stay as the lab's; curve softening only if the hand test asks for it.
- Speed baseline: `tools/speed-baseline.ps1 -Run` needs hands off keyboard and mouse, so before/after runs happen with the user at hand test (before = pre-fix build, after = fix build).

## Build
- b1 (Codex terra): `.coord/tasks/A40j-hover-exit-fade-b1.md`.

## Check
- b1 (Codex terra) diff reviewed: `Program.cs` moves the crash hook into `AfterSetup` exactly as prototyped; `SelfTest/Startup.cs` adds `dispatcher-after-setup` (source order guard) and `hover-exit-fade` (driven frames); both registered in `Contracts.cs`. Codex also edited the worktree `.coord/STATUS.md`; reverted (STATUS lives in the main checkout).
- Guard failing before fix (Codex run): `contract dispatcher-after-setup: startup: early Dispatcher reference=True; AfterSetup crash hook=False; startup order=True` then `SELFTEST PASS` after (100 rows, 98 pass, 1 manual, 1 deferred).
- Live repro (Claude, uncommitted probe on scratch copies, same session, idle 40-frame chain on the visible pad window, 22 s):
  - before (fix absent): `worst=144 slow=18`, `worst=142 slow=17`, `worst=142 slow=17`; UI heartbeat gaps 141
  - after (b1): `worst=31 slow=0`, `worst=31 slow=0`, `worst=29 slow=0`; UI heartbeat gaps 2 (lab: worst 21-31, slow 0)
- Design tokens and contract checks: PASS (Codex run).
- Gate (`-LooseScope -Umbrella -Offline`, at cd06056f): build 0 warnings, selftest (100 rows, 98 pass, 1 manual, 1 deferred), layers, seam, tokens, contract, format, scope, size PASS. Survival FAIL, expected: 75 lines (A40c 44, A40d 15, A40f 10, A40e 5, A40g 1) already missing at the branch base because earlier children replaced them (A40k recorded the same, 67 then plus its own `settings-corner-gap` row edit). None are this child's: the only removed lines in `git diff refactor/A40-ui-library` are the moved crash hook, which is not in the survival list.
- Ready gate without `-Umbrella` (Survival waived by the A40 manager as for A40d-A40k, T24-survival-exceptions): GATE PASS (build, selftest, seam, tokens, contract, format, scope, size).
- Codex review (Sol, `.coord/reports/A40j-hover-exit-fade.review.md`): VERDICT accept, no proven findings; no early dispatcher access in startup dependencies; guard replayed fail-old/pass-new.
- Verdict: accepted.
- This child's survival reasons: the `Dispatcher.UIThread.UnhandledException` block moves from `RunApplication` into `AfterSetup` (same handler); no DesignHash change.

## Hand test
Passed (user, 2026-12-03, blue dev copy side by side with lab out101): "congrats you fixed it".
- Speed baseline not run: no pad-chrome file changed (brief's condition), and `-Run` needs hands off for a minute. The dispatcher fix affects every animation, so A39b-speed-baseline's show/hide numbers (taken on the stalled dispatcher) should be retaken after the umbrella lands.

## Outcome
Accepted. Root cause: a crash hook touched the UI dispatcher before Avalonia's platform setup (since at least 2026-10-23), so every animation in the app, including the installed copy, stepped at about 5-9 fps. Fixed by wiring the hook in `AfterSetup`; curves unchanged.
