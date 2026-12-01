# A40f-settings-kit-r3b: finish round 3 (run 1 hit the 45 minute limit)

Continuation of `.coord/tasks/A40f-settings-kit-r3.md` (read it and its Files list, `AGENTS.md`, `.claude/rules/coding.md`). The first run edited code but wrote no report and left checks failing. The working tree already holds its edits (`Anim.cs`, `LayoutMorph.cs`, `SettingsTile.cs`, new `SettingsSelectionFade.cs`, `SettingsParts.cs`, `SettingsWindow.cs`, selftests). Do not restart; finish. Same rules: never switch, merge or commit; no STATUS or card edits; offline; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check` and delete it after; `--selftest` 5 minute limit; never launch AntiNotepad; Avalonia checks only via `SelfTest/Contracts.cs`.

Role: worker. Work fast: aim to finish in 25 minutes. Write `.coord/reports/A40f-settings-kit-r3.md` FIRST (as soon as the selftest is green), then run the gate once.

## Known open failures from run 1 (verify, then fix)
1. `contract settings-picture-choice-morph`: Accent dots: `ring=False` (selection ring does not fade). Caret, Background, Open at, Palette chips already pass.
2. `contract settings-control-sources`: direct color use in `Settings/SettingsSelectionFade.cs`; go through `Palette`/`Paint`/`SettingsPaint`, no color literals.
3. `contract settings-labels-reset-search` and `contract bar-reveal-cancel`: "Parameter count mismatch"; a changed method signature (probably `RebuildWithFocus` / `AfterSet` gained a parameter) broke their reflection calls. Fix the callers in the selftests or keep the old signature with an overload; do not weaken the checks.
4. DesignHash last: update `SelfTest/Design.cs` after everything else, then `--selftest` again; run `tools/check-design-contract.ps1 -Write`.

## Done means
Build 0 warnings; `SELFTEST PASS`; one gate run `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r3 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as on the card); report with Change list, Behavior changes, Plan deviations, per-site table (failed before? cause, fix), Not verified (hand test per site).
