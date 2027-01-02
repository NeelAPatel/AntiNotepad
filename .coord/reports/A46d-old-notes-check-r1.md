# A46d-old-notes-check-r1

## Summary
The v0.8.0 upgrade check detects a renamed cleared New Note shortcut and its restored default route.

## Change list
- `product/AntiNotepad/SelfTest/UpgradeV080.cs`: find the New Note definition by action; require its original ID, an empty label, and no Ctrl+N route to that action.

## Behavior changes
The self-test now fails with `ShortcutOverrides.new-note` when the cleared shortcut is renamed or Ctrl+N routes to New Note. App behavior is unchanged.

## Plan deviations
None. The temporary shortcut ID plant was restored.

## Checks run
- Renamed ID before the fix: build passed with zero warnings; `upgrade-v080 PASS` reproduced the gap. Other shortcut contracts failed under the plant.
- With the fix and rename: build passed with zero warnings; `upgrade-v080 FAIL ShortcutOverrides.new-note: not cleared` and selftest exit 1.
- After restoring the original ID: build passed with zero warnings; `upgrade-v080 PASS`, `SELFTEST PASS`, exit 0. The access-denied fixture ACL could not be applied.
- Offline gate: PASS; 64 tests passed. Format check warned that `dotnet format` exited 1 without diagnostics; it did not run successfully.
- Removed `build/A46d-old-notes-check-r1-check`.
