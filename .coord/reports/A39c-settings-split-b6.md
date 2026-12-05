# A39c-settings-split-b6

## 1 Summary
Moved focus decisions and shortcut and notes window wiring into their planned files; the window is 598 lines.

## 2 Change list
| File | Lines | What |
| --- | --- | --- |
| UI/Settings/FocusRestore.cs | 1-36 | Focus identity and target helpers. |
| UI/Settings/SettingsWindow.cs | 1-598 | Calls focus helpers; retains window state and rebuild wiring. |
| UI/Settings/SettingsWindow.Shortcuts.cs | 1-111 | Shortcut window wiring. |
| UI/Settings/SettingsWindow.Notes.cs | 1-43 | Notes-folder window wiring. |
| Model/Notes/NotesFolderWorkflow.cs; UI/Settings/NotesFolderPort.cs | interface and adapter | Removed unused DataFolder port member. |
| SelfTest/Notes.cs; Controls.Settings.Window.cs; UI.cs; Motion.Teardown.cs | focus and folder checks | Updated focus callers and strengthened folder checks. |
| SelfTest/Controls.Settings.Rail.cs; Design.cs; Settings.Pages.cs; Shortcuts.cs; UI/PadWindow.Keys.cs | headers | Moved misplaced usings below file headers. |
| tools/size-exceptions.tsv; docs/design-contract.md | size table | Removed window exception and regenerated contract. |
| docs/architecture.md; docs/feature-register.md | area and feature rows | Updated Settings and model paths. |

## 3 Behavior changes
None.

## 4 UI/Settings/*.cs line counts
| File | Lines |
| --- | ---: |
| FocusRestore.cs | 36 |
| ISettingsPage.cs | 11 |
| NotesFolderPort.cs | 22 |
| SettingsContext.cs | 53 |
| SettingsEntry.cs | 25 |
| SettingsPages.cs | 19 |
| SettingsWindow.cs | 598 |
| SettingsWindow.Experimental.cs | 21 |
| SettingsWindow.Notes.cs | 43 |
| SettingsWindow.Parts.cs | 111 |
| SettingsWindow.Shortcuts.cs | 111 |

## 5 Docs rows changed
Architecture: Model and UI area rows and add-a-setting step. Feature register: Settings window, shortcut editor, appearance mode, light and dark palettes, accent and paper tone, split pane palette, background material and tint, font and text size, text width and line spacing, caret style, vertical scrolling styles, scroll tuning, toolbar and pager fade, bar placement, Delete and New note buttons, slot pager appearance, notes folder, and Windows startup.

## 6 Checks run
- Offline build: 0 warnings, 0 errors; selftest PASS; design dump SHA-256 `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`.
- `dotnet format whitespace --include` blocked by sandbox named-pipe access denial; gate changed-line Format check passed.
- Offline gate: PASS; Size PASS with no warning. Git diff --check passed.
- The separate build/A39c-settings-split-check folder remains: automatic policy rejected its removal.
