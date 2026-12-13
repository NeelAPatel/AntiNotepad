# A45-release-e2e-library-audit: UI and motion library quality and use

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or rerun tests (they pass).
A wider run stopped early and was rejected. Cover every file and every search term. Major means a crash, a control that does not work, slower show or hide, or visibly broken UI. Claim a problem only with file:line.

## Task
1. Read every file in `product/AntiNotepad/UI/Controls/` and `product/AntiNotepad/Motion/`. One row per file: `file | problems (leaks, timers or tweens outliving their window, reduced motion ignored, keyboard or focus gaps, work on the show path, dead code, duplicated values) | Major or Minor | evidence`.
2. In all other product code (outside those folders and `SelfTest/`), find hand-rolled copies of what the library provides: `place | what it duplicates | library type to use | Major or Minor`. Cover every hit of `new Button`, `Border` used as a button, `Transitions`, `Animation`, `DispatcherTimer`, `TimeSpan.From`, `ToggleSwitch`, `ComboBox`, `ContextMenu`, `ToolTip`.

Final message is the report (never write a file): Major problems first. End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Library quality and hand-rolled copies | a row per library file and a search table |
