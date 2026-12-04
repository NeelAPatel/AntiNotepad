# A39c-settings-split-b3b

## 1 Summary
Moved Theme and the three shared Settings parts into their target files; registry order remains unchanged.

## 2 Change list
| File | Lines | What |
| --- | ---: | --- |
| UI/Settings/Pages/ThemePage.cs | 48 | Theme page |
| UI/Settings/Parts/ThemePickers.cs | 102 | Palette and accent pickers |
| UI/Settings/Parts/SettingsPictures.cs | 114 | Pictures and swatches |
| UI/Settings/Parts/SettingsIcons.cs | 91 | Settings icons |
| UI/Settings/SettingsWindow.cs | 1196 | Removed Theme; call extracted parts |
| UI/Settings/SettingsWindow.Parts.cs | 111 | Retained shared wrappers and segment helpers |
| UI/Settings/SettingsPages.cs | 26 | Register ThemePage |
| UI/Settings/SettingsContext.cs | 34 | Forward icon rendering |
| SelfTest/UI.cs | 1471 | Exercise extracted pickers |
| SelfTest/Layers.cs | 555 | Exact setter allowances |
| tools/design-exceptions.tsv | 21 | Move radius allowances |
| tools/size-exceptions.tsv | 8 | Update SettingsWindow count |
| docs/design-contract.md | 626 | Regenerated contract tables |

## 3 Behavior changes
None.

## 4 Left on the window and why
The six other pages and their helpers remain for later rounds. Search, morph, focus, builders, shortcut and notes-folder decisions and state remain as specified. No additional entangled Theme or parts members were left behind.

## 5 SettingsWindow.cs line count and size-line action
1196 lines: window/navigation and rebuild wiring, six remaining pages and their helpers, shortcut and notes-folder workflows. Updated its size exception from 1243 to 1196.

## 6 Checks run
Build to build/A39c-settings-split-check: 0 warnings, 0 errors. SELFTEST PASS; design hash 614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf. Design tokens pass; design contract tables regenerated. Standalone dotnet format whitespace was blocked by named-pipe access denied. Offline gate: PASS, including changed-line format and scope checks.
