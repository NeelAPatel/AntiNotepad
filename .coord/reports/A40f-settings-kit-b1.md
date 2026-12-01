# A40f-settings-kit-b1: implementation report

State: blocked on selftest completion. The offline build succeeded with 0 warnings and 0 errors. Two `--selftest` runs reached the contrast report and then produced no further output; neither returned `SELFTEST PASS`. The check processes were stopped. Automatic approval review rejected removal of the temporary check output directory. No hand test was run.

Files changed: `Theme/SettingsTokens.cs`, `Theme/ChromeTokens.cs`, `UI/Controls/Settings/SettingsPaint.cs`, `SettingsItemSpec.cs`, `SettingsItem.cs`, `SettingsGroup.cs`, `SettingsSubItem.cs`, `SettingsExpander.cs`, `SettingsHeader.cs`, `SettingsSection.cs`, `UI/Controls/ControlsPreview.cs`, `SelfTest/Controls.Settings.cs`, `SelfTest/Run.cs`, and `.coord/STATUS.md`. Existing Layers rules cover Controls to Model and feature UI.

## Lab match (source comparison; runtime behavior not verified)

| Constant | Product file:line | Lab file:line | Match |
|---|---|---|---|
| Card | Settings/SettingsGroup.cs:19 | SettingsKit.cs:25 | Source match |
| Hairline | Settings/SettingsGroup.cs:10 | SettingsKit.cs:21 | Source match |
| Row | Settings/SettingsItem.cs:41 | SettingsKit.cs:27 | Source match; geometry test added |
| Thin row | Settings/SettingsItem.cs:93 | SettingsKit.cs:38 | Source match; runtime unverified |
| Sub row | Settings/SettingsSubItem.cs:13 | SettingsKit.cs:52 | Source match; wide option added |
| Whole-row wash | Settings/SettingsItem.cs:41 | SettingsKit.cs:65 | Source match |
| Keyboard ring | Settings/SettingsItem.cs:43 | SettingsKit.cs:67 | Source match; actual focus events unverified |
| Disabled | Settings/SettingsItem.cs:59 | ProposedPaint.cs:31 | Decision 32 override; fade unverified |
| Chevron | Settings/SettingsItem.cs:38 | SettingsKit.cs:63 | Source match |
| Chevron turn | Settings/SettingsItem.cs:67 | SettingsKit.cs:80 | Source match; animation unverified |
| Expander body | Settings/SettingsExpander.cs:30 | SettingsKit.cs:103 | Source match; animation unverified |

The new checks include construction, geometry, separators, reduced-motion state, disabled opacity, focus-method mapping and palette sweeps. The focus test invokes the method used by the focus handler, rather than dispatching a real focus event. The line check currently checks nonzero alpha rather than a contrast ratio. The requested deliberate mutation test was not performed. The selftest stall needs diagnosis and a complete passing run before this run is done.
