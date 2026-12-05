# A39c-settings-split-b3d report

## 1 Summary
Moved System, Shortcuts and Storage into registered page classes; all nine pages are direct registry entries and Adapter is removed.

## 2 Change list

| File | Lines | What |
| --- | ---: | --- |
| UI/Settings/Pages/SystemPage.cs | 82 | System page and its controls |
| UI/Settings/Pages/ShortcutsPage.cs | 66 | Shortcuts page and its controls |
| UI/Settings/Pages/StoragePage.cs | 104 | Storage page and its controls |
| UI/Settings/SettingsWindow.cs | 850 | Removed page bodies; exposed retained state and decisions |
| UI/Settings/SettingsContext.cs | 57 | Forwarded retained state and decisions |
| UI/Settings/SettingsPages.cs | 19 | Registered page classes; removed Adapter |
| SelfTest/Layers.cs | 558 | Allowed SystemPage.Build settings setters |
| tools/size-exceptions.tsv | 8 | Updated window line count |
| docs/design-contract.md | 626 | Regenerated size table |

## 3 Behavior changes
None.

## 4 Left on the window and why
Shortcut decisions and undo state, notes-folder decisions and state remain as directed for later extraction. Search, morph, fade, focus and builders remain there as directed. No additional page-only helpers were left behind.

## 5 SettingsWindow.cs line count and size-line action
850 lines; updated the size exception from 1029 to 850. The window retains navigation, search, building, look and motion, focus, shortcut decisions and notes-folder workflow.

## 6 Checks run
- Offline build: 0 warnings, 0 errors; selftest: SELFTEST PASS.
- Design dump SHA-256: 614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf, unchanged.
- Design contract regenerated; exception remains on the window because its literal did not move.
- dotnet format whitespace --include: blocked by sandbox named-pipe access denial. Gate format check passed.
- Offline gate: PASS, including build, selftest, seam, tokens, contract, format and scope. Size warning notes the 850-line window.
- git diff --check: passed.
