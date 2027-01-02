# A46d-old-notes-check-plan: review the Plan for A46d-old-notes-check

Card: .coord/tasks/A46d-old-notes-check.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad

Role: terra (Terra medium), read-only, because a Medium item needs a pitfall review of its Plan before Approve. Follow the
`interrogate` idea: try to break the Plan. Never write files, build, run the app, commit or switch branches.
Read `AGENTS.md`, the card, then `product/AntiNotepad/SelfTest/Upgrade.cs`, `Model/Store.cs`, `Model/Settings.cs`,
`Model/Note.cs`, `UI/Shortcuts.cs` and `SelfTest/Contracts.cs`.
Load rule: no load or stress runs and no background loops. If one seems needed, stop and say so with ⚠️⚠️.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Ways the planned check passes while v0.8.0 data is lost, fails when nothing is lost, or cannot be built as written | Each finding cites a card line or file:line and gives the smallest card change |

## Look hard at
- Which loss of notes, order, slots, Trash, settings or custom shortcuts would the compare in After 2-4 miss?
- Do `Store.Load` or `Save` change any sample value on their own, so a correct app would fail?
- Is the Format finding true: would today's code write the same files as v0.8.0?
- Do Scenarios 2 and 3 really prove the check can fail? Is a needed file missing from Files?
- Keep the Plan no bigger than the Request. Put extras in one line, marked as extras.

Final message: short findings marked major or minor, then `READY: yes` or `READY: no - <what is missing>`.
