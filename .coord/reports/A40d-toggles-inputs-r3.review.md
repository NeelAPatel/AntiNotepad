# A40d-toggles-inputs-r3: review (Claude reviewer, Sonnet, read-only; Codex was rate-limited)

Diff ff9290e8..5c22ed76 (r3a Settings close and panel header follow the chrome button size; r3b live sample strip). Verified by reading; build, selftest and gate evidence is the per-part PASS plus the final gate.
- `Kit.IconButton` default is `size ?? ButtonTokens.Box` (`Kit.cs:22-23`); only Settings close and `PanelHeader` close omit the size; `SearchOverlay` passes an explicit 32 so no row mixes sizes (minor: state this exception in the report).
- Settings restyle (`SettingsWindow.cs:192-198,252-256`): `_builtBox` prevents loops; nothing in ShowResident or HideResident.
- Sample strip is inert and repaints on the `rows: true` rebuild; `ApplyExperimental(S)` in `AfterSet` is idempotent.
- Selftests are real (`Controls.ChromeBox.cs` rebuilds the real pad top row at 40 and 32; the Controls.Toggles flip check picks a palette where strict differs from lab).
- Size exceptions match real line counts.
Minors: no test asserts the sample row exists or is inert; the Settings-close check calls `Kit.IconButton` directly, not `SettingsWindow.Build`; the flip check uses its own `Changed` handler, not `AfterSet`; search overlay buttons stay 32 at the 40 setting.
VERDICT: accept
