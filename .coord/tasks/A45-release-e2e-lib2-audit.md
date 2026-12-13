# A45-release-e2e-lib2-audit: UI library review, half 2

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Role: terra (gpt-6.1-terra medium), read-only. Never switch, merge, commit or write files. Never launch or kill AntiNotepad. Do not build or run tests.

## Task
Read EVERY .cs file under product/AntiNotepad/UI/Controls in: Menus, Settings, Status, Dialogs, Navigation, Styles and any other folder or file under UI/Controls not in the first half. Also check product/AntiNotepad/Motion use by those files, and find uses outside UI/Controls that bypass or misuse these controls.
Judge against docs/design-contract.md and .claude/rules/coding.md: correctness bugs, Reduce motion, motion and design tokens, leaked event handlers or timers, accessibility names, feature logic inside a visual control.

## Final message: the report
Never write a file.
1. A table with one row per file: file | verdict (ok, minor, major) | one line of evidence with file:line.
2. A table of uses outside the library that bypass or misuse these controls, or "none found" with how you searched.
3. Findings ranked, most severe first. Major means lost data, crash, broken feature, slower show, or visibly broken UI. Give the exact way to reproduce each major.
End with READY: yes (every file in your half has a row) or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Library review half 2 | one row per file and a READY line |
