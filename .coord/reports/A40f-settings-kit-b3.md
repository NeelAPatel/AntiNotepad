# A40f-settings-kit-b3 implementation report

Migrated Settings cards, rows, nested rows, expanders, and text buttons to the existing library. Page content, section order, search tags, settings callbacks, and expanded-state tracking remain in `SettingsWindow`.

## Files

- Added `UI/SettingsEntry.cs` for neutral row/sub-row entries and card metadata.
- Updated `UI/Controls/Settings/SettingsItemSpec.cs` and `SettingsItem.cs` to accept drawn icon controls in the icon slot.
- Updated `UI/SettingsWindow.cs` to collect entries, build `SettingsGroup` cards with `SettingsItem`, `SettingsSubItem`, and `SettingsExpander`, and create text buttons through `UiButton`.
- Updated `UI/SettingsWindow.Experimental.cs` to wrap its wide sample strip in the library sub-row.
- Removed the old card/row/sub-row/expander/text-button builders from `UI/SettingsParts.cs`; kept headings, groups, illustrations, and other unrelated controls.
- Added `SelfTest/Controls.Settings.Window.cs`, registered its contract in `SelfTest/Contracts.cs`, and updated the `SettingsWindow.cs` size exception to 1188 lines.

## Search collection choice

While each section is scanned, `Card` stores the entries in its `Tag` and returns an empty placeholder card. `BuildSearchResults` selects entries by their existing tags, flattens nested matches into sub-items, and keeps matching expander entries with their matching children. The final per-section card materializes the selected library controls once. This avoids assigning the same control to temporary and result-card parents.

## Verification

- Offline Debug build to `build/A40f-settings-kit-check`: 0 warnings, 0 errors.
- `--selftest` completed in 12 seconds. All automated checks passed; the only failure was the expected design-dump hash mismatch. New hash: `24e4b05d5716bf19cbffa01c0fcdeb5af423b88e91a8dba79676a5099b57b14e` (21,728 bytes).
- The new card check rejects a separator-first card, confirming it detects a broken first-child structure.
- The registered window check builds all nine sections in light and dark palettes at both `ButtonTokens.Target` and `ButtonTokens.LargeTarget`, and checks nested-row search, expander-title search, and the shared text-button implementation.

## Not verified

The full task gate and visible Settings hand test were not run in this worker pass. Actual Windows layout, focus rings, and animation rendering still need a dev-copy check.
