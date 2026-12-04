# A39c-settings-split-b3a

## 1 Summary
Registry and window-backed context introduced; About and Experimental page bodies extracted.

## 2 Change list
| File | What |
| --- | --- |
| UI/Settings/ISettingsPage.cs, SettingsPages.cs, SettingsContext.cs | Page contract, registry, forwarding context |
| UI/Settings/SettingsWindow.cs, SettingsWindow.Parts.cs | Registry-driven sidebar, search and build; exposed forwarding targets |
| UI/Settings/Pages/AboutPage.cs, ExperimentalPage.cs | Extracted page bodies |
| UI/Settings/SettingsWindow.Experimental.cs | Retained runtime ApplyExperimental |
| SelfTest/Settings.Pages.cs, Layers.cs | Registration probe and exact setter allowance |
| SelfTest/Controls.Settings.Window.cs, Controls.Toggles.cs | Updated registry and access-modifier assertions |

## 3 Behavior changes
None intended; offline selftests and snapshot pass. Hand testing remains for the item chat.

## 4 SettingsContext
Holds a reference to the window; forwards Window (for adapters), P, S, SettingsService, Shortcuts, Host, Notes, Preview, Set, SetLanguageEnabled, Refresh, RebuildWithFocus, Row, SubRow, Expander, Card, TextButton, Choices, Dropdown, ReadOnlyPath, Tile, Heading, Group and Fl. All state and builder bodies remain on the window, including search recording, morph, fade, focus, search query, control title, segment positions, section and expanded state.

## 5 Plan deviations
Experimental's partial file remains because ApplyExperimental is called by other code; the page and sample moved. The requested standalone dotnet format was blocked by sandbox named-pipe access. The explicit check-folder removal was rejected by command policy; build/A39c-settings-split-check remains. Gate's own cleanup passed for its task folders.

## 6 Checks run
- Build: zero warnings, zero errors. SELFTEST PASS; design hash 614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf.
- Registration probe passes with registered page present and built and absent from the normal sidebar. Pre-round source has no ISettingsPage or SettingsPages, so this test cannot compile there.
- Temporarily added an unlisted AboutPage setter: selftest reported one setter violation naming AboutPage.SetterProbe; removed the probe and reran successfully.
- Offline gate PASS, including its format and scope checks. Standalone dotnet format whitespace failed to connect to the build-host pipe (access denied).
