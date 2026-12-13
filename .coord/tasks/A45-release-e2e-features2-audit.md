# A45-release-e2e-features2-audit: features on register lines 45-81

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or rerun tests (they pass).
A wider run stopped early and was rejected. Finish every row below; skipping or sampling is a failed run. Major means lost or wrong data, a crash, a broken feature, slower show or hide, or visibly broken UI. Claim a bug only with a quoted code path.

## Task
For every data row on lines 45 to 81 of `docs/feature-register.md`: `line | feature | auto, partial or none | check file:line | what is not proven | hand step`. Search `product/AntiNotepad/SelfTest/` and `product/AntiNotepad/Calc/`. A check counts only if it would fail when the feature breaks. Read each feature's owner code and report bugs you can prove.

Final message is the report (never write a file): the table, then Major bugs, then Minor. End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Features, register lines 45-81 | 37 rows in the report |
