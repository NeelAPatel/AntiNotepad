# A39c-settings-split-b4 report

## 1 Summary
Extracted shortcut decisions and reset undo state into a per-window, UI-independent model class. Settings retains persistence, refresh, confirmation and focus wiring.

## 2 Change list

| File | Lines | What |
| --- | ---: | --- |
| Model/Shortcuts/ShortcutBindings.cs | 75 | Shortcut decisions, overrides and reset snapshots |
| UI/Settings/SettingsWindow.cs | 816 | Delegates decisions and undo to bindings |
| SelfTest/Shortcuts.cs | 82 | Pure binding checks; window check uses property |
| SelfTest/Contracts.cs | 571 | Registers pure checks |
| SelfTest/Layers.cs | 562 | Guards Model.Shortcuts against Avalonia; existing Model rule covers UI |
| tools/size-exceptions.tsv | 8 | Updates window line count |
| docs/design-contract.md | 626 | Updates size table |

## 3 Behavior changes
None.

## 4 Tests added and why they could not pass before
Pure checks cover all decisions, default and owner clearing, single and all resets, exact undo, save invalidation and refresh invalidation. They could not compile before this round because ShortcutBindings did not exist. Existing window shortcut and reset checks pass.

## 5 SettingsWindow.cs line count
816 lines, down from 850; size exception and design table updated.

## 6 Checks run
- Offline build in build/A39c-settings-split-check: 0 warnings, 0 errors; SELFTEST PASS.
- Design snapshot SHA-256: 614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf, unchanged.
- Offline gate: PASS, including format, scope, layers and selftest; window size warning remains.
- dotnet format whitespace --include for changed C# files: blocked by sandbox named-pipe access denial; gate changed-line format check passed.
- git diff --check: passed.
