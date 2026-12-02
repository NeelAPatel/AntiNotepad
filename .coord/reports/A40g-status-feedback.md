# A40g-status-feedback final report

## 1 Summary

Completed the status controls, library Toast and Dialog, pad-toast and save-failure prompt migrations, deterministic checks, preview examples, and this lab-match review. Added offline checks for scrim pointer behavior, reduced-motion dialog scale, time-bar conditions, toast hover timer pause/resume, and reduced-motion badge pop suppression. The intentional mutation failed as expected and was restored. No production behavior bug was found.

## 2 Change list per commit

- `5f04d703` | Added Badge, ProgressBar and ProgressRing, color math, tokens, preview and initial checks.
- `fa9b51e7` | Added Dialog and Toast controls, severity icons, tokens, preview and initial checks.
- `7a824985` | Migrated the pad toast to the library Toast.
- `3f85b129` | Migrated the save-failure prompt to Dialog and removed its old card implementation.
- Working changes in this run (uncommitted) | Added test seams for deterministic toast timer inspection/driving and the requested status/dialog checks; added this final report.

## 3 Lab-match table

Product and lab files were read side by side. “Match” covers the finding’s specified value/behavior; noted approved overrides and concrete differences appear in the final column.

| Constant | Product file:line | Lab file:line | Match |
|---|---|---|---|
| Badge Dot | `UI/Controls/Status/Badge.cs:21` | `.coord/scratch/a40g-lab/Badge.cs:15-20` | Match: 8 px circular mark using `BadgePaint.Mark`. |
| Badge Count | `Theme/BadgeTokens.cs:7-9`; `UI/Controls/Status/Badge.cs:24,31-36` | `.coord/scratch/a40g-lab/Badge.cs:15,23-25` | Match: 16 px high/minimum, 99+ cap, padding, radius and digit nudge. |
| Badge Label | `Theme/BadgeTokens.cs:7-9`; `UI/Controls/Status/Badge.cs:25` | `.coord/scratch/a40g-lab/Badge.cs:15,26` | Match: 20 px high, padded rounded Caption Strong label. |
| Badge Count motion | `UI/Controls/Status/Badge.cs:31-36` | `.coord/scratch/a40g-lab/Badge.cs:27-34` | Match: enter/pop/exit curves and pop suppression under Reduce motion. |
| Badge Attach | `UI/Controls/Status/Badge.cs:41-44` | `.coord/scratch/a40g-lab/Badge.cs:35-37` | Match: top-right placement, negative margin and noninteractive badge. |
| BadgeColor, BadgePaint | `Theme/BadgeColor.cs:1-15`; `Theme/BadgePaint.cs:1-75`; `Theme/Oklch.cs` | `.coord/scratch/a40g-lab/BadgePaint.cs:7-72`; `.coord/scratch/a40g-lab/ProposedPaint.cs` | Match: color roles and solid/translucent math; contrast is swept over palettes and accents. |
| ProgressBar | `Theme/BadgeTokens.cs:8-10`; `UI/Controls/Status/UiProgressBar.cs:21-50`; `Motion/TimingTokens.cs` | `.coord/scratch/a40g-lab/Progress.cs:12,20-44` | Match to approved product rule: dimensions, easing, tone fade and indeterminate motion persist with Reduce motion. Lab header comment says motion stops, which conflicts with the approved 2026-11-29 override. |
| ProgressRing | `Theme/BadgeTokens.cs:8-10`; `UI/Controls/Status/ProgressRing.cs:20-52`; `Motion/TimingTokens.cs` | `.coord/scratch/a40g-lab/Progress.cs:46-73` | Match to approved product rule: size, stroke, eased arc, tone fade and continuing indeterminate motion; same lab-comment override as ProgressBar. |
| ProgressTone | `Theme/ProgressPaint.cs:7-18` | `.coord/scratch/a40g-lab/Progress.cs:13-18` | Match: Active accent, Paused Alert, Error and Complete Success. |
| Dialog card | `Theme/DialogTokens.cs:7-17`; `UI/Controls/Dialogs/Dialog.cs:24-68` | `.coord/scratch/a40g-lab/Dialog.cs:19-38` | Match: 280-420 px card, padding, radius, border and shadow. |
| Dialog scrim | `Theme/DialogTokens.cs:10`; `UI/Controls/Dialogs/Dialog.cs:74,135-138` | `.coord/scratch/a40g-lab/Dialog.cs:20,43,53` | Match: .32 light/.55 dark and conditional dismissal; pointer consumption and both dismissal values now have deterministic checks. |
| Dialog text and buttons | `UI/Controls/Dialogs/Dialog.cs:24-45` | `.coord/scratch/a40g-lab/Dialog.cs:26-33` | Match: title/body/detail hierarchy, order, spacing and Danger accent. |
| Dialog motion | `Theme/DialogTokens.cs:9`; `UI/Controls/Dialogs/Dialog.cs:83-86,165-177` | `.coord/scratch/a40g-lab/Dialog.cs:44-60` | Match: 167 ms .97-to-1 open scale only without Reduce motion; 83 ms close. Frame-driven checks cover both settings. |
| Dialog keys | `UI/Controls/Dialogs/Dialog.cs:141-163` | `.coord/scratch/a40g-lab/Dialog.cs:53-63` | Match: Escape, Tab trap, Enter default, primary focus and dismissal result. |
| Toast pill | `Theme/ToastTokens.cs:7-15`; `UI/Controls/Dialogs/Toast.cs:91-106` | `.coord/scratch/a40g-lab/Toast.cs:51-52` | Match: card radius, 40 px minimum, bounded width and pill shadow. |
| Toast tint | `Theme/ToastTokens.cs:16`; `UI/Controls/Dialogs/Toast.cs:39-53` | `.coord/scratch/a40g-lab/Toast.cs:22-24,40-45` | Match: inverse severity tint, 20 px icon, Warning Alert. Product ensures text/icon contrast on the composed tint. |
| Toast parts | `Theme/ToastTokens.cs:11,16`; `UI/Controls/Dialogs/Toast.cs:76-89,280-320`; `ToastSpec.cs:5-7` | `.coord/scratch/a40g-lab/Toast.cs:40-49` | Match: dividers, action/close cells, focus wash/ring and persistent close button. |
| Toast time bar | `Theme/ToastTokens.cs:16`; `UI/Controls/Dialogs/Toast.cs:107-125` | `.coord/scratch/a40g-lab/Toast.cs:53-59` | Match: 3 px bar with inset, only for action/nonpersistent timed toast and omitted under Reduce motion; now asserted. |
| Toast timing | `Motion/TimingTokens.cs`; `UI/Controls/Dialogs/Toast.cs:170-218` | `.coord/scratch/a40g-lab/Toast.cs:64-87` | Match: lifetime tokens, pause/resume on hover/focus, Escape and assertive Warning/Error announcement. Deterministic hover pause/resume check added. |
| Disabled, focus, hit box | `UI/Controls/Dialogs/Toast.cs:280-320`; `UI/Controls/Buttons/UiButton.cs` | `.coord/scratch/a40g-lab/Toast.cs:46-49`; `.coord/scratch/a40g-lab/Dialog.cs:31-33` | Match: shared button hosts, whole-control disabled treatment and keyboard focus styling. Hand interaction remains for the user. |
| Saved label | Existing `UI/PadWindow.Layout.cs:344-425` | `.coord/scratch/a40g-lab/Badge.cs:26`; `BadgePaint.cs:56-61` | Match to approved scope: saved label remains the existing plain text label; lab’s proposed badge conversion was explicitly declined. |

## 4 Behavior changes

From `A40g-status-feedback-b3a`:

- The pad toast now uses the library's inverse pill, with its rounded shape, dividers, minimum 40 px height, and a separated 40 px action cell with hover wash and keyboard focus ring. Pad toasts use `Neutral`, so no severity icon or tint appears; the library remains tint-capable. There is still no close button.
- Action toasts now show the library's time-left bar. It is hidden when Reduce motion is enabled. The old toast had no bar.
- Pointer hover and keyboard focus pause the toast timer; leaving or losing focus resumes the remaining time. The old pad timer continued while hovered or focused.
- Fade durations remain 167 ms in and 83 ms out, with the same 16 px enter rise in normal motion. The library marks these transitions non-decorative, so they now run with Reduce motion enabled; the old pad animations were skipped in that setting.
- Action, brief, and default lifetime values and the old action-over-brief precedence are preserved. A palette change now closes an open toast instantly instead of recoloring its existing border and shadow.
- Escape still reaches the pad and hides its window; the pad toast opts out of the library Escape handler. The library default remains Escape-dismissible for other callers.

From `A40g-status-feedback-b3b`:

- **Appearance and content:** The prompt now has the shared `.32` light / `.55` dark scrim and 280-420 px card, with 24 px padding and 12 px corners. The title and body stay the same. A nonblank reason appears as muted caption text (`Details: <reason>`); no detail row is built for a blank reason. `Quit anyway` is the outlined Secondary on the left, and filled Primary `Retry` is last on the right. The old card had no scrim, a 240 px minimum, smaller padding, body-size detail and Retry first.
- **Layer and focus:** The prompt sits above the pad chrome and other overlays in a lazily added root panel; it no longer calls `ShowOverlay`, hides the panes/bars, or sets `_overlayOpen`. The dialog focuses Retry when shown and returns focus to the active editor when closed, matching the old default focus and focus destination.
- **Keys and pointer:** The window key handler returns while the dialog remains attached, so the dialog handles Escape, Tab and Enter and pad shortcuts do not run. Escape dismisses without invoking either save action; `ScrimDismiss = false` means clicking outside now leaves the prompt open (the old overlay closed on an outside click). The scrim consumes that pointer press. Enter activates the focused button, with Retry initially focused; the library traps Tab across both buttons.
- **Timing:** The old overlay faded and rose 16 px over 167 ms, then faded and rose out over 83 ms. The library dialog fades in over 167 ms while scaling from `.97` to `1`, and fades out over 83 ms without the rise. Under Reduce motion, the new opacity fades still run; the card scale is skipped. The old decorative overlay transitions were instant under Reduce motion.

## 5 Out-of-scope files

- `product/AntiNotepad/UI/PadWindow.Keys.cs`, `product/AntiNotepad/UI/ISettingsHost.cs`, existing `SelfTest/Store.cs` and `SelfTest/Bar.cs`, and `product/AntiNotepad/UI/SettingsWindow*.cs` remain unchanged in this run.
- `.coord/STATUS.md`, `.coord/tasks/A40g-status-feedback.md`, prior reports, and Git metadata were not edited. The pre-existing untracked `.coord/tasks/A40g-status-feedback-b4.md` was left untouched.
- No app or installed copy was launched; no hand test or `dotnet format` was run.

## 6 Deviations

- Product ensures toast text and action ink contrast against the composed tinted background; the lab uses its canvas ink directly. Toast shadow consumes the shared product shadow tokens, as the approved implementation requested.
- The lab Progress comment says indeterminate motion stops under Reduce motion; the approved product rule explicitly requires motion to continue, and the product plus checks follow that rule.
- `Toast.cs` gained two internal deterministic-check helpers and stores the existing pause/resume callbacks on its active state so checks exercise those exact callbacks. No user-visible behavior change was needed to satisfy the checks.
- The failure-injection inversion was restored. It failed the dialog-controls contract with `toast hover pauses timer`, as expected.
- Removal of `build/A40g-status-feedback-check` was rejected by automatic approval review as blocked by policy; the folder remains in the worktree.

## 7 Checks run

- Release build to `build/A40g-status-feedback-check`, offline, `--no-restore`: passed, 0 warnings and 0 errors.
- Built DLL `--selftest`, `AVALONIA_TELEMETRY_OPTOUT=1`, with 300-second limit: `SELFTEST PASS`; 96 contract rows, 94 pass, 1 manual, 1 deferred. Design dump: `e94e50e91c3fcf344e0eb91b1bc9a51f6f7d32513ce891e02e835291e5f49d5d`.
- Failure injection: inverted the hover-pause expectation; selftest exited 1 and reported `toast hover pauses timer` under the dialog-controls contract. Restored the expectation, rebuilt, and reran to `SELFTEST PASS`.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `git diff --check`: passed.
- Both selftest processes exited before any subsequent build. No product defect was found; no production behavior change was made.

## 8 Hand checks for the user

- In the dev copy, check action toast countdown and bar, hover/focus pause and resume, action/Undo and Ctrl+Z, and Reduce motion; verify Neutral pad toasts show no tint/icon and no close button.
- Force a save failure; check Retry, Quit anyway, detail/no-detail, Escape, outside click, focus return, and Tab/Enter behavior.
- Repeat in light and dark palettes and with Reduce motion enabled. Confirm shortcut-take remains the separate OS window and the saved label is unchanged.
