# A45-release-e2e-upgrade-audit: upgrade safety from v0.7.2 and merged work

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (gpt-6.1-terra medium), read-only. Main checkout on dev: never switch, merge, commit or write files. Read-only git is fine. Never launch or kill AntiNotepad. Do not build or rerun tests (they pass).
A wider run stopped early and was rejected. Finish all three sections. Major means lost or wrong data, a crash, a broken feature, slower show or hide, or visibly broken UI. Claim a bug only with a quoted code path.

## Task
1. Read the whole `git diff v0.7.2..HEAD` for `product/AntiNotepad/` outside `UI/Controls/` and `SelfTest/`. Every change to saved notes, settings keys or defaults, folders, instance identity, startup, quit and save timing: `change | file:line | can a v0.7.2 user lose or see anything change | Major or Minor`. For the removed Antipad migration, say whether v0.7.2 itself could still leave Antipad-only data.
2. For each item ID in `git log v0.7.2..HEAD -- product/`: `item | promise from its card in .coord/tasks/ | check file:line | what is not proven`.
3. User-facing features in code but missing from `docs/feature-register.md` (walk the Settings pages and `product/AntiNotepad/UI/Shortcuts.cs`).

Final message is the report (never write a file). End with READY: yes or READY: no - <what is missing>.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Upgrade safety, merged items, missing features | sections 1-3 complete |
