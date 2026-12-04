# A39c-settings-split-b3c

## 1 Summary
Moved UI, Editor and Feel pages into registered page classes, preserving the shared preview and page order.

## 2 Change list
| File | Lines | What |
|---|---:|---|
| UI/Settings/Pages/UiPage.cs | 68 | UI page and helpers |
| UI/Settings/Pages/EditorPage.cs | 76 | Editor page and helpers |
| UI/Settings/Pages/FeelPage.cs | 72 | Feel page and helpers |
| UI/Settings/SettingsPages.cs | 26 | Register the three pages |
| UI/Settings/SettingsContext.cs | 41 | Forward rendering state and prepare the shared preview |
| UI/Settings/SettingsWindow.cs | 1029 | Remove moved page bodies and helpers |
| SelfTest/Layers.cs | 558 | Exact page setter allowances |
| tools/size-exceptions.tsv | 8 | Update window size |
| docs/design-contract.md | 626 | Regenerate size table |

## 3 Behavior changes
None intended. Selftests and the design snapshot verify the covered behavior; hand testing remains for the item chat.

## 4 Left on the window and why
Software rendering state and the shared preview remain window-owned because they are shared with window lifecycle. System, Shortcuts, Storage and their workflow state remain for later rounds; navigation, search, morph, focus and builders remain as requested. No page-only member was blocked.

## 5 Window size
1029 lines. Updated its size-exception row and regenerated the design contract table. Remaining content includes window lifecycle, navigation, search, focus and morph wiring, entry builders, and the three later pages and workflows.

## 6 Checks run
- Build to `build/A39c-settings-split-check`: 0 warnings, 0 errors.
- `--selftest`: PASS; design hash `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. One preceding run reported SELFTEST FAIL without captured failure detail; immediate rerun passed.
- `check-design-contract.ps1 -Write`: passed; no moved design-exception rows required.
- `dotnet format whitespace --include`: blocked by named-pipe access denied; gate format check reports separately.
- Offline gate: PASS, including format and scope; size warning records the 1029-line window.
