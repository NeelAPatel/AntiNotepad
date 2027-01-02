# A46d-old-notes-check report

## 1 Summary
Added the v0.8.0 storage upgrade selftest; the offline gate passed with a format warning.

## 2 Change list
- `product/AntiNotepad/SelfTest/UpgradeV080.Sample.cs:10` | frozen made-up index, 64 settings, bodies and shortcut expectations | Plan 1, 3, 5.
- `product/AntiNotepad/SelfTest/UpgradeV080.cs:14` | load/save/reload comparisons, shortcut routes and loss cases | Plan 2–6.
- `product/AntiNotepad/SelfTest/Contracts.cs:54` | upgrade-v080 contract | Contracts.
- `docs/testing.md:50` | release sample guidance | Plan 7.

## 3 Behavior changes
Selftest now runs the additional upgrade contract and prints its result. It uses and deletes disposable temporary files. No normal app behavior or UI changes.

## 4 Out-of-scope files
`Model/Settings.cs` and `UI/Shortcuts.cs` were temporarily planted and restored. The gate reported four changed files, all within scope. The gate also wrote its own report.

## 5 Plan deviations
The initial fixture used placeholder cached titles; the first selftest caught this and the sample was corrected to match the saved bodies. The gate's format check could not run: dotnet format exited 1 without diagnostics. Independent lens review remains for the item chat; this implementer cannot review someone else's change.

## 6 Contracts
Added `upgrade-v080` next to `upgrade-v072`. Sample has 64 settings, checked against the current defaults; all differ. `Swipe` uses `other`, the specified stand-in because its UI has one choice. Extra settings are ignored, while sample names and values are checked.

## 7 Lens review
Implementer self-check: no proven outstanding finding. Independent lens review not run; request the planned read-only review in the item chat.

## 8 Checks run
- Debug build: 0 warnings, 0 errors.
- Disposable-data selftest: `upgrade-v080 PASS`, `SELFTEST PASS`; built-in missing body, changed setting and removed setting cases passed their detection checks.
- Tint plant: `upgrade-v080 FAIL Settings.Tint: missing`.
- Shortcut plant: `upgrade-v080 FAIL ShortcutOverrides.help: invalid`.
- `pwsh -NoProfile -File tools/gate.ps1 -Task A46d-old-notes-check -Offline`: GATE PASS; build, selftest, 64 tests, seam, tokens, contract, scope and size passed; format warned as above.
- Removed `build/A46d-old-notes-check-check`.

## 9 Hand checks for the user
None: no visible change. The item chat should arrange the planned independent code review and handle the format warning before merge.
