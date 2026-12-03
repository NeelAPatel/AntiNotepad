# A40g-status-feedback-b3a report

## 1 Summary

`PadWindow` now uses the library `Toast` through an empty host and a `ToastHandle`. Undo state clears on timeout, action, explicit hide, and replacement; stale handles and fading action buttons cannot affect a replacement or withdrawn undo. The Release build and design-token check pass. `--selftest` reaches the icon check at 69 icons, then ends in `SELFTEST FAIL` on the manager-owned design hash mismatch documented below. No design hash was changed.

## 2 Change list

- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:128` | Added dismiss notification, immediate dismissal for palette restyles, stale-action guarding, empty-host hit testing, and conditional Escape hookup.
- `product/AntiNotepad/UI/Controls/Dialogs/ToastSpec.cs:5` | Added `EscDismisses`, defaulting to `true` for existing library behavior.
- `product/AntiNotepad/UI/Controls/Dialogs/ToastHandle.cs:8` | Added an immediate-dismiss path while preserving stale-handle checks.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:56` | Replaced the eager toast border and timer with an empty, non-hit-testable panel host and nullable handle.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:204` | Kept the host at the old toast layer position.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:305` | Closes an open toast instantly during palette rebuilds and removes the old toast restyle path.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:736` | Maps pad toast arguments to `ToastSpec`, preserves old duration precedence, and clears undo state when the library closes the toast.
- `product/AntiNotepad/Icons.cs:106` | Registered Info, Success, Warning, and ErrorCircle in the icon list.
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs:38` | Checks that `EscDismisses = false` ignores Escape.
- `product/AntiNotepad/SelfTest/UI.cs:32` | Checks the pad host starts empty and hit testing is off; toast assertions now inspect the host and handle.

## 3 Behavior changes

- The pad toast now uses the library's inverse pill, with its rounded shape, dividers, minimum 40 px height, and a separated 40 px action cell with hover wash and keyboard focus ring. Pad toasts use `Neutral`, so no severity icon or tint appears; the library remains tint-capable. There is still no close button.
- Action toasts now show the library's time-left bar. It is hidden when Reduce motion is enabled. The old toast had no bar.
- Pointer hover and keyboard focus pause the toast timer; leaving or losing focus resumes the remaining time. The old pad timer continued while hovered or focused.
- Fade durations remain 167 ms in and 83 ms out, with the same 16 px enter rise in normal motion. The library marks these transitions non-decorative, so they now run with Reduce motion enabled; the old pad animations were skipped in that setting.
- Action, brief, and default lifetime values and the old action-over-brief precedence are preserved. A palette change now closes an open toast instantly instead of recoloring its existing border and shadow.
- Escape still reaches the pad and hides its window; the pad toast opts out of the library Escape handler. The library default remains Escape-dismissible for other callers.

## 4 Out-of-scope files

- `product/AntiNotepad/UI/PadWindow.Keys.cs` and `product/AntiNotepad/UI/ISettingsHost.cs` were left unchanged; their Ctrl+Z and settings toast routes continue through the existing methods.
- `product/AntiNotepad/SelfTest/Store.cs` and `product/AntiNotepad/SelfTest/Bar.cs` were left unchanged; `_toastAction` and `_undoArmed` remain available for their checks.
- `product/AntiNotepad/UI/SettingsWindow*.cs`, the save-failure prompt, `.coord/STATUS.md`, and `.coord/tasks/A40g-status-feedback.md` were not edited. The pre-existing untracked `.coord/tasks/A40g-status-feedback-b3a.md` was left alone.
- `ChromeTokens.Size.ToastMaxWidth` remains because `ToastTokens.MaxWidth` still references it.
- No interactive app or installed copy was launched; no hand test or `dotnet format` was run.

## 5 Deviations

- The requested `SELFTEST PASS` was not reached. The only reported selftest failure was the design dump comparison: actual `e94e50e91c3fcf344e0eb91b1bc9a51f6f7d32513ce891e02e835291e5f49d5d` (25,400 bytes), expected `fac62b50946d8c2a1e4dc078c47d870e35b20ebc6b0b65700f02106ed4938015`. The task identifies these hash lines as manager-owned, so they were left unchanged.

## 6 Checks run

- Offline Release build to `build/A40g-status-feedback-check`: succeeded with 0 warnings and 0 errors.
- Built `AntiNotepad.exe --selftest`, with `AVALONIA_TELEMETRY_OPTOUT=1` and a 300-second limit: exited 1 in about 13 seconds; output ended in `SELFTEST FAIL` on the hash mismatch above. The icon registry reported 69 icons.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- `git diff --check`: passed.
- No build was run after the selftest process ended.
- The verified `build/A40g-status-feedback-check` directory remains: automatic approval review rejected the requested recursive `Remove-Item` cleanup as `blocked by policy`, and it was not retried through another deletion path.
