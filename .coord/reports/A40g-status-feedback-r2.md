# A40g-status-feedback-r2

## 1 Summary

Fixed the hidden-Quit focus loss and the two review findings. Tier remains Medium and the approved Plan is unchanged.

## 2 Change list

- `product/AntiNotepad/UI/PadWindow.cs:360-364` | `FocusActive` leaves focus alone while a save-failure dialog is open.
- `product/AntiNotepad/UI/PadWindow.Layout.cs:774-792` | Capture the current focused control as the save dialog's return target.
- `product/AntiNotepad/SelfTest/UI.SaveFailure.cs:118-226` | Exercise queued hidden-Quit focus and focus over Search and Help.
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:20-35, 194-219, 230-249` | Replace stored pause callbacks with live pause state updated by routed pointer and focus handlers.
- `product/AntiNotepad/UI/Controls/Dialogs/ToastHandle.cs:5-28` | Expose the read-only `IsPaused` state.
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs:104-130` | Raise routed pointer-enter, pointer-exit, got-focus and lost-focus events against the real pill.
- `product/AntiNotepad/UI/Controls/Status/Badge.cs:13-166` | Reformat fields and methods to project style; keep behavior and values.
- `product/AntiNotepad/UI/Controls/Status/UiProgressBar.cs:15-137` | Reformat to project style and correct the reduced-motion comment.
- `product/AntiNotepad/UI/Controls/Status/ProgressRing.cs:15-153` | Reformat fields and methods to project style; keep behavior and values.
- `product/AntiNotepad/Theme/BadgePaint.cs:7-139` | Reformat color calculations and document the methods.
- `product/AntiNotepad/Theme/Oklch.cs:7-77` | Reformat color conversion and document the methods.

## 3 Behavior changes

- After hidden Quit opens the save prompt, queued editor focus no longer overrides Retry. The dispatcher regression asserts Retry is focused and the editor is not.
- Save prompts opened over Search or Help focus Retry and return focus to the overlay's prior target when closed.
- Toast pause checks now exercise the actual routed handlers. `ToastHandle.IsPaused` reports their live state; product test-only callback storage and `ForTesting` members are gone.
- The five status/color files retain their numeric literal sequences. Determinate progress continues easing under Reduce motion.

## 4 Out-of-scope files

No out-of-scope files were modified. `.coord/STATUS.md`, this item's task card, `Dialog.cs`, and `SelfTest/Controls.Status.cs` remain untouched.

## 5 Deviations

None to the approved Plan or Tier. No app/dev copy was launched, no commit or branch operation was performed, and `dotnet format` was left to the manager. Live hand testing remains outside this offline worker run.

## 6 Checks run

- Test before the focus fix:

  ```text
  SELFTEST FAIL
  contract save-failure-enter-focus: save failure Enter: refreshed=True; content=True; primary=True; secondary=True; no detail=True; Enter=True; Escape=True; deactivated=True; hidden-quit focus expected Retry; focused Retry=False; editor focused=True
  ```

- Test after the fix:

  ```text
  CONTRACTS: 96 rows, 94 pass, 1 manual, 1 deferred
  SELFTEST PASS
  ```

- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad -c Debug -o build/A40g-status-feedback-check` — PASS, 0 warnings and 0 errors.
- `pwsh tools/check-design-tokens.ps1` — PASS (`TOKENS PASS`).
- `git diff --check` — PASS.
- Compared numeric literal sequences in Badge, UiProgressBar, ProgressRing, BadgePaint and Oklch against the branch versions — unchanged.
- Selftest harness corrections before the passing run: use `PadView.IsKeyboardFocusWithin` and Avalonia `FocusChangedEventArgs` for routed focus events.
