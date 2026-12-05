# A39c-settings-split-b2

## 1 Summary
Moved the four Settings files into `UI/Settings` and namespace `AntiNotepad.UI.Settings`.

## 2 Change list
| File | What |
| --- | --- |
| `UI/Settings/{SettingsWindow,SettingsWindow.Parts,SettingsWindow.Experimental,SettingsEntry}.cs` | Moved from `UI`; updated namespace and Settings type qualifications. |
| `UI/{PadWindow,PadWindow.Keys,MotionPreview,PadMenu,Shortcuts}.cs` | Updated window references and qualified model Settings types. |
| `SelfTest/{UI,Design,Layers,Notes,Settings.Pages,Shortcuts,Controls.Settings.Rail,Controls.Settings.Window,Controls.Toggles,Motion.Teardown}.cs` | Updated type references and source paths; layer rules retain their exact type targets. |
| `tools/{size-exceptions,design-exceptions}.tsv`, `docs/design-contract.md` | Updated paths and regenerated the contract. |

## 3 Behavior changes
None.

## 4 Pure-move proof
- Untouched and final selftest outputs have an empty diff after excluding two wall-clock timing lines and normalizing the `savedAt` timestamp. Both pass.
- Sorted moved lines have an empty diff after excluding namespace and using lines and normalizing the explicitly allowed `Model.Settings` qualifications.
- Design snapshot unchanged: `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf` (25400 bytes).

## 5 Plan deviations
Standalone `dotnet format whitespace` was blocked by sandbox named-pipe access; the gate Format step passed. Baseline output was captured via the built DLL because redirecting the Windows executable produced an empty file. `PadWindow.cs` uses fully qualified window references to keep its existing size exception valid.

## 6 Checks run
- Debug build: 0 warnings, 0 errors; final `--selftest`: `SELFTEST PASS`.
- `tools/check-design-contract.ps1 -Write`: regenerated; snapshot unchanged.
- `tools/gate.ps1 -Task A39c-settings-split -Offline`: PASS (size advisory for the moved 1243-line file; NuGet audit disabled offline).
- `git diff --check`: pass.
