# A39c-settings-split-b5

## 1 Summary
Moved notes-folder state and decisions to a model workflow, with a UI adapter for saving and session operations.

## 2 Change list
| File | Lines | What |
| --- | --- | --- |
| Model/Notes/NotesFolderWorkflow.cs | 5-90 | Port, state, selection, move, next-start and cancellation decisions. |
| UI/Settings/NotesFolderPort.cs | 7-23 | Adapts host and session operations. |
| UI/Settings/SettingsWindow.cs | 68-80, 717-739 | Owns workflow, picker and refresh wiring. |
| UI/Settings/SettingsContext.cs | 16-19 | Exposes workflow to pages. |
| UI/Settings/Pages/StoragePage.cs | 30-55 | Reads workflow and cancels through it. |
| SelfTest/Notes.cs | 453-577 | Adapts disk checks and adds pure workflow checks. |
| SelfTest/Contracts.cs | 395 | Registers pure checks. |
| SelfTest/Layers.cs | 49 | Guards Model.Notes against Avalonia. |
| tools/size-exceptions.tsv; docs/design-contract.md | 8; 49 | Records and mirrors window size. |

## 3 Behavior changes
None.

## 4 Branch table
Each before and after entry is identical; unmentioned fields remain unchanged. P = Pending, E = Error, S = Success, N = Notice, R = RestartPending.

| Branch | Before | After |
| --- | --- | --- |
| Choose null, blank, same | no changes | no changes |
| Choose new | P=full path; E,S,N=null; R=false | P=full path; E,S,N=null; R=false |
| Choose failure | E=picker prefix + message | E=picker prefix + message |
| Save failure | E=save prefix + message | E=save prefix + message |
| Move failure | E=message; N=null | E=message; N=null |
| Move success | P,E=null; S=old-copy message; N=location error | P,E=null; S=old-copy message; N=location error |
| Use success | P,E,N=null; S=message; R=true | P,E,N=null; S=message; R=true |
| Use failure | P,S,N=null; E=message; R=false | P,S,N=null; E=message; R=false |
| Cancel | P,E,N=null; R=false | P,E,N=null; R=false |

## 5 Tests added
Pure fake-port checks cover save-before-move, failure and success transitions, selection, picker errors, next-start and cancel. They could not pass before this round because the model workflow and port did not exist. The existing temporary-folder window checks remain registered and pass.

## 6 SettingsWindow.cs line count
753 lines (previous exception 816).

## 7 Checks run
- Offline build: 0 warnings, 0 errors. Selftest: PASS; design dump SHA-256 `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`.
- `dotnet format whitespace --include` was blocked by sandbox named-pipe access denial. The offline gate's changed-line Format check passed.
- Offline gate: PASS after regenerating the size table in the design contract; size warning remains for the oversized window.
- Check build folder removed. `git diff --check` passed.

## Design review (Claude design-reviewer, 2026-12-04)
ACCEPT WITH NITS. Behavior equal branch by branch; layering clean; no data risk. Nits carried to the cleanup round: drop unused `INotesFolderPort.DataFolder`; strengthen the Cancel check (Choose and ChooseFailed first); assert `RestartPending` survives a move.
