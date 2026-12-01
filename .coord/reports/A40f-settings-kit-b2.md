# A40f-settings-kit-b2: implementation report

Implemented shared row button, sidebar, columns, tab bar, page transition and gallery examples. Registered the run 1 settings check through the contracts table; the earlier selftest hang no longer occurs. The row control now exposes its minimum height, fixing the run 1 geometry checks. No installed application was launched.

## Lab match

Source comparison; animation frames and real keyboard focus need a dev-copy hand test.

| Constant | Product file:line | Lab file:line | Match |
|---|---|---|---|
| Sidebar row 36, gap 2, icon 20 | Theme/SettingsTokens.cs:8; Settings/SettingsSidebar.cs:47 | SettingsKit.cs:135 | Yes |
| Sidebar selected tint and 83 ms wash | Settings/SettingsSidebar.cs:47,90; Buttons/RowButton.cs:28 | SettingsKit.cs:145,167 | Yes |
| Sidebar 3 x 16 bar, 167 ms | Settings/SettingsSidebar.cs:56,101 | SettingsKit.cs:157,170 | Yes |
| Sidebar Up/Down | Settings/SettingsSidebar.cs:53 | SettingsKit.cs:155 | Source match; focus not exercised |
| Sidebar compact | Settings/SettingsSidebar.cs:62,73 | SettingsKit.cs:162 | Yes; host width threshold added |
| Tab 36, 3 px bar, 12 px padding | Theme/SettingsTokens.cs:9; Navigation/TabBar.cs:39 | TabBar.cs:19,32 | Yes |
| Tab bar slide, width, keys, fades | Navigation/TabBar.cs:54,62,97 | TabBar.cs:41,49,68 | Source match; rendered layout not exercised |
| Page transition 6 px, 167 ms; reduced rise snaps | Motion/PageTransition.cs:15 | TabBar.cs:79 | Source match; rendered frames not exercised |

## Verification

- Offline build: 0 warnings, 0 errors.
- Selftest completed within five minutes: 73 contract checks passed, one manual, one deferred; only the expected design-dump hash mismatch remained. New hash: `8d8f1ae13918d3818f83fc9be4d662bb62cb6199005e0949016e81288df54c0a` (20744 bytes). Thus the process reports `SELFTEST FAIL` until the manager updates the hash.
- Mutation: adding one pixel to `TabBar.BarWidth` caused `settings-kit-structure: tab bar width` to fail. Restored and rebuilt; the check passed.
- Offline checks cover bar target arithmetic, selected tint, no selection, compact labels, disabled-tab skipping and opacity, tab width, and reduced page final offset/opacity. They do not dispatch Up/Down to a realized window or verify displayed animation frames; those remain for hand test. The normal-motion page completion is not separately exercised.
- Automatic policy rejected the cleanup command before execution. The temporary `build/A40f-settings-kit-check` folder and selftest logs remain.
