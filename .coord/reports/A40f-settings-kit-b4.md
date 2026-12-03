# A40f-settings-kit-b4 report

Wired SettingsSidebar once per window build, with section selection, search clearing, accessible names, compact behavior and focus restoration through its buttons. The scroll viewer now retains a page host, with PageTransition for animated section changes and immediate replacement for restyles and search. HelpOverlay uses SettingsHeader and SettingsSection; removed the obsolete Kit helpers and page motion token. No library files or Icons.cs changed.

Files: UI/SettingsWindow.cs, UI/HelpOverlay.cs, UI/Kit.cs, Motion/MotionTokens.cs, SelfTest/Controls.Settings.Window.cs, tools/size-exceptions.tsv, this report.

Offline build: 0 warnings, 0 errors. Selftest completed within five minutes: 74 contract checks passed, one manual and one deferred. It ended SELFTEST FAIL solely for the expected design-dump hash mismatch: `2dc9b71580dc48728a9821f20f0f6e19633668c999d2e6496072593c9ee2d745` (24224 bytes). A deliberate mutation setting the search selection to 0 failed the new `search clears sidebar selection` check; the mutation was restored and the build passed again.

Focus restoration, actual animation frames and reduced-motion fade require a dev-copy hand test. No app was launched except the requested isolated selftest. Automatic approval review rejected the cleanup command before execution, so `build/A40f-settings-kit-check` and the four `build/A40f-b4-*.log` files remain.
