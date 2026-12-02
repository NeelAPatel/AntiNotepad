# A40g-status-feedback-b3b report

## 1 Summary

The save-failure prompt now uses the shared `Dialog` control on a lazily created pad-root layer. Repeated failures replace the prompt and its actions; silent handle closure prevents old actions from running. The Release build, requested selftest and design-token check pass.

## 2 Change list

- `product/AntiNotepad/UI/Controls/Dialogs/Dialog.cs:70-179,201-205` | Return a `DialogHandle`; preserve one-dialog-per-host behavior; allow silent normal or instant close while retaining result-based close, focus return, keyboard trapping and motion.
- `product/AntiNotepad/UI/Controls/Dialogs/DialogHandle.cs:1-21` | Add the dialog lifetime handle with `IsOpen` and `Close(bool instant = false)`.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:86-88,192-193,773-810` | Add the lazy topmost host and handle; use the requested prompt spec and latest actions; close silently on deactivation.
- `product/AntiNotepad/UI/PadWindow.cs:117` | Close the prompt instantly on deactivation.
- `product/AntiNotepad/UI/PadWindow.Keys.cs:20-22` | Let dialog tunnel handling receive keys without pad shortcut handling.
- `product/AntiNotepad/SelfTest/UI.cs:214-321` | Check lazy host, single latest prompt, latest Primary/Secondary actions, optional detail, Enter, Escape and deactivation.
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs:25-40` | Check returned handles preserve the one-dialog rule and silent close does not raise `onClose`.
- `product/AntiNotepad/Theme/ChromeTokens.cs:104` | Remove unused save-failure size tokens; retain `ToastMaxWidth`, which `ToastTokens` still uses.

## 3 Behavior changes

- **Appearance and content:** The prompt now has the shared `.32` light / `.55` dark scrim and 280-420 px card, with 24 px padding and 12 px corners. The title and body stay the same. A nonblank reason appears as muted caption text (`Details: <reason>`); no detail row is built for a blank reason. `Quit anyway` is the outlined Secondary on the left, and filled Primary `Retry` is last on the right. The old card had no scrim, a 240 px minimum, smaller padding, body-size detail and Retry first.
- **Layer and focus:** The prompt sits above the pad chrome and other overlays in a lazily added root panel; it no longer calls `ShowOverlay`, hides the panes/bars, or sets `_overlayOpen`. The dialog focuses Retry when shown and returns focus to the active editor when closed, matching the old default focus and focus destination.
- **Keys and pointer:** The window key handler returns while the dialog remains attached, so the dialog handles Escape, Tab and Enter and pad shortcuts do not run. Escape dismisses without invoking either save action; `ScrimDismiss = false` means clicking outside now leaves the prompt open (the old overlay closed on an outside click). The scrim consumes that pointer press. Enter activates the focused button, with Retry initially focused; the library traps Tab across both buttons.
- **Timing:** The old overlay faded and rose 16 px over 167 ms, then faded and rose out over 83 ms. The library dialog fades in over 167 ms while scaling from `.97` to `1`, and fades out over 83 ms without the rise. Under Reduce motion, the new opacity fades still run; the card scale is skipped. The old decorative overlay transitions were instant under Reduce motion.

## 4 Out-of-scope files

`AGENTS.md`, `.claude/rules/coding.md`, the main task card, `.coord/STATUS.md`, the b2/b3a reports, `Contracts.cs`, `DialogSpec.cs`, `DialogResult.cs`, and every `SettingsWindow*` file were left unchanged. No app or installed copy was launched. The pre-existing untracked `.coord/tasks/A40g-status-feedback-b3b.md` was left untouched.

## 5 Deviations

The requested recursive deletion of `build/A40g-status-feedback-check` was rejected by automatic approval review as blocked by policy. The directory remains; no alternate deletion route was attempted. `ToastMaxWidth` remains because the toast library references it. Contract row IDs were not changed.

## 6 Checks run

- Offline Release build to `build/A40g-status-feedback-check`: passed with 0 warnings and 0 errors.
- Built DLL `--selftest`, with `AVALONIA_TELEMETRY_OPTOUT=1` and a 5-minute process limit: exit 0, `SELFTEST PASS`; 96 contract rows (94 pass, 1 manual, 1 deferred). Design dump hash: `e94e50e91c3fcf344e0eb91b1bc9a51f6f7d32513ce891e02e835291e5f49d5d`.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `git diff --check`: passed; no duration literal found in `UI/Controls/Dialogs/`.
- No `dotnet format` run. The selftest process exited before any subsequent build. Automatic approval review rejected recursive removal of the build output directory as blocked by policy, so it remains in the worktree.
