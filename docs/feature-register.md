# Feature register

Every user-facing feature, the file that owns it and how far it is tested. Update the row when a feature is added, moved or given a switch (`docs/architecture.md`). Setting keys are properties of `product/AntiNotepad/Model/Settings.cs`. A feature is listed once: a setting under the Settings page that changes it, everything else under the area where you use it. IDs are never reused. "Owner" is the file that does the work; a button or setting row drawn elsewhere is named after it. "Tested today" is the automated selftest only (Codex read-only audit): Partly, No, or Not audited (a row added). The /sort-style commands marked Partly have a test of the text change, not of typing the command.


## 1. Top App Bar

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| TB-01 | Search button | Opens Search from the top bar | Not audited | `product/AntiNotepad/UI/PadWindow.Keys.cs` — `ToggleSearch`; button: `product/AntiNotepad/UI/PadWindow.Bar.cs` | None | No |  |
| TB-02 | Split view button | Turns split view on or off | Not audited | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `ToggleSplit`; button: `product/AntiNotepad/UI/PadWindow.Bar.cs` | None | No |  |
| TB-03 | Keep on top button | Pins or unpins; filled icon when pinned | Not audited | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `TogglePin`; button: `product/AntiNotepad/UI/PadWindow.Bar.cs` | `Pinned` | No |  |
| TB-04 | Settings button | Opens Settings | Not audited | `product/AntiNotepad/UI/PadWindow.Keys.cs` — `OpenSettings`; button: `product/AntiNotepad/UI/PadWindow.Bar.cs` | None | No |  |
| TB-05 | Hide button | Hides the pad | Not audited | `product/AntiNotepad/UI/PadWindow.cs` — `HideResident`; button: `product/AntiNotepad/UI/PadWindow.Bar.cs` | None | No |  |
| TB-06 | Stack / slots switch | Swaps the view between the stack and slotted notes | Not audited | `product/AntiNotepad/UI/PadWindow.Bar.cs` — `BuildSwapButton` | None | No |  |
| TB-07 | Search notes | Searches note text and metadata | Partly | `product/AntiNotepad/UI/SearchOverlay.cs` — search overlay; `product/AntiNotepad/Model/Search/Store.Search.cs` — search query | None | No | Opens with a configurable shortcut. |
| TB-08 | Search grid | Displays search results as a grid | No | `product/AntiNotepad/UI/SearchOverlay.cs` — `ToggleGrid` | `SearchGrid` | Yes: toggle Grid view off | Persisted with Settings. |
| TB-09 | Trash and restore | Searches deleted notes and restores or permanently deletes them | Partly | `product/AntiNotepad/Model/Search/Store.Search.cs` — search data; `product/AntiNotepad/UI/SearchOverlay.cs` — trash actions | None | No | Trash view is available from Search. |
| TB-10 | Help overlay | Shows keyboard shortcuts and mode guidance | Partly | `product/AntiNotepad/UI/HelpOverlay.cs` — `HelpOverlay` | None | No | Opens with F1 or its assigned key; Esc closes it. |

## 2. Bottom App Bar

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| BB-01 | Delete and New note buttons | Shows or hides these bottom-bar buttons | Partly | `product/AntiNotepad/UI/Settings/Pages/UiPage.cs` — toolbar controls; `product/AntiNotepad/UI/PadBar.cs` — bar buttons | `ShowDeleteButton`, `ShowNewNoteButton` | Yes: turn the corresponding button setting off | The actions remain accessible through other routes. |
| BB-02 | Delete note and undo | Moves a note to Trash, with an undo option | Partly | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — delete and restore flows | None | No | Deleting a slotted note uses the slot-clearing flow. |
| BB-03 | Create a note | Starts a new note in the temporary stack | Partly | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — new-note navigation | None | No | Also available through the pad and tray. |

## 3. Pill Bar

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| PB-01 | Temporary note stack | Keeps and navigates through unslotted notes | Partly | `product/AntiNotepad/Model/Store.cs` — `StoreData`; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — navigation | None | No | Notes are stored separately from permanent slots. |
| PB-02 | Permanent note slots | Keeps notes in slots 1–9 for direct access | Partly | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — slot navigation | None | No | Slots can be opened or assigned through shortcuts. |
| PB-03 | Slot pager appearance | Displays slot dots as pills or in a quiet style | Partly | `product/AntiNotepad/UI/PadBar.cs` — pager; `product/AntiNotepad/UI/Settings/Pages/UiPage.cs` — Slot dots control | `SlotDots` | No |  |
| PB-04 | Previous and next arrows | Step through notes; past the last one starts a new note | Not audited | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `Navigate`; button: `product/AntiNotepad/UI/PadBar.cs` | None | No |  |

## 4. Editor - Edits

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| ED-01 | Editor context menu | Provides editor actions such as cut, copy, paste, and note commands | Partly | `product/AntiNotepad/UI/PadMenu.cs` — menu; `product/AntiNotepad/Editor/MenuEntry.cs` — menu entries | None | No | Some menu presentation options have separate settings. |
| ED-02 | Clean Markdown paste | Cleans Markdown content during paste where supported | Partly | `product/AntiNotepad/Editor/PasteEngine.cs` — paste processing | None | No | `CleanMarkdown` controls editor marker display; it is not established as a paste-disable switch. |
| ED-03 | Paste tables | Converts pasted table content into editor-friendly text | Partly | `product/AntiNotepad/Editor/PasteTable.cs` — table conversion; `product/AntiNotepad/Editor/PasteEngine.cs` — paste dispatch | None | No |  |
| ED-04 | Paste HTML | Converts pasted HTML content for editor insertion | Partly | `product/AntiNotepad/Editor/PasteHtml.cs` — HTML conversion; `product/AntiNotepad/Editor/PasteEngine.cs` — paste dispatch | None | No |  |
| ED-05 | Shortened links | Displays long links in shortened form while preserving the full address in text | Partly | `product/AntiNotepad/Editor/Elements.cs` — `LinkGenerator` | `ShortenLinks` | Yes: turn Short links off |  |
| ED-06 | Open a link with Ctrl+click | Opens the link in the browser | Not audited | `product/AntiNotepad/Editor/Pane/LinkHitTesting.cs` — `TryPressUrl`; `product/AntiNotepad/Platform/Native.cs` — `OpenUrl` | None | No |  |
| ED-07 | Copy the whole note | Copies all note text (Ctrl+Shift+C) | Not audited | `product/AntiNotepad/UI/PadWindow.Keys.cs` — `CopyText` | None | No |  |
| ED-08 | Undo, redo, select all | Standard editing keys and menu entries | Not audited | `product/AntiNotepad/Editor/Pane/PadContextMenu.cs` | None | No |  |
| ED-09 | Heading and Markdown styling | Colors and weights headings and marks while writing | Not audited | `product/AntiNotepad/Editor/Colorizers.cs` — `NoteColorizer` | None | No |  |
| ED-10 | Wrapped lines stay under their text | Wrapped list and indented lines line up | Not audited | `product/AntiNotepad/Editor/WrapIndent.cs` | None | No |  |
| ED-11 | Folding | Folds headings, indented sections, and code fences | Partly | `product/AntiNotepad/Editor/Structure.cs` — `NoteStructure`; `product/AntiNotepad/Editor/PadView.cs` — fold commands | `Folding` | Yes: turn Folding off |  |

## 5. Editor Movement

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| MV-01 | Swipe between notes | Horizontal touchpad movement changes the current note | Partly | `product/AntiNotepad/UI/NoteSwipe.cs` — `NoteSwipe`; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — navigation | `Swipe`, `SwipeLength`, `SwipeFiresAt` | No | Only “Follow-through” is currently offered for swipe style. |
| MV-02 | Horizontal wheel paging | Horizontal wheel clicks change notes | Partly | `product/AntiNotepad/UI/NoteSwipe.cs` — `Input` | None | No | Shares horizontal paging behavior with touchpad swipes. |
| MV-03 | Move notes and reorder stack | Moves a stack note earlier or later | No | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `MoveCurrent` | None | No | Move shortcuts are unassigned by default but bindable. |
| MV-04 | First note, latest note, back to stack | Jumps through notes by shortcut (unassigned by default) | Not audited | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `JumpTo`; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `ShowStack` | None | No |  |
| MV-05 | Scroll to top of note | Ctrl+Home scrolls to the top | Not audited | `product/AntiNotepad/Editor/ScrollableTopInset.cs` | None | No |  |

## 6. Editor - Keyword toggles

### Math

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KM-01 | Math notes | Evaluates variables and expressions in a note with line 1 set to `math` | Partly | `product/AntiNotepad/Editor/MathNotes.cs` — `MathNotes`; `product/AntiNotepad/Calc/Calculator.cs` — `Calculator` | None | No | Includes units, percentages, and date calculations. |
| KM-02 | Inline math answers | Shows computed answers for eligible lines ending in `=` | Partly | `product/AntiNotepad/Editor/NoteAnalysis.cs` — `NoteAnalysis`; `product/AntiNotepad/Editor/Renderers.cs` — `ResultRenderer` | `InlineMath` | Yes: turn Answers off | Shares analysis and rendering paths with math notes. |
| KM-03 | Units and conversions | Calculates values with unit conversions | Partly | `product/AntiNotepad/Calc/Calculator.Units.cs` — unit definitions and conversions | None | No | Available within calculator-backed math features. |
| KM-04 | Dates and durations in math | Calculates date expressions such as days until a date | Partly | `product/AntiNotepad/Calc/Calculator.Dates.cs` — date evaluation | None | No | Available within math notes. |

### List (list, todo, checklist, bullet, bulletlist, numberlist)

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KL-01 | Bullets, numbers, and checklists | Creates and edits list items, including nested items and checkboxes | Partly | `product/AntiNotepad/Editor/DocumentCommands.cs` — list commands; `product/AntiNotepad/Editor/ListEditing.cs` — editing | `ListDefault` | No | Setting chooses the default kind for new list lines. |

### Code (code, code py ...)

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KC-01 | Code syntax colors | Highlights fenced code blocks by language | Partly | `product/AntiNotepad/Editor/Structure.cs` — `CodeColors`, `FenceColorizer` | `DisabledLanguages` | Yes: disable each language in Code languages settings | Settings describes disabled languages as plain text and removes them from the language picker. |

### OCR

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KO-01 | OCR from clipboard image | Reads text from an image on the clipboard and inserts it into a note | No | `product/AntiNotepad/Platform/Ocr.cs` — `ReadClipboardImage`; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — OCR flow | None | No | Invoked through the screen-snip shortcut; uses Windows OCR. |

### Timer (not in your list)

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KT-01 | Timers | Displays countdowns and starts, pauses, or resets them | Partly | `product/AntiNotepad/Model/Timers.cs` — `Timers`; `product/AntiNotepad/Editor/PadView.cs` — timer interaction | None | No | Timer note mode; completion can quietly show the pad. |

### Clipboard (not in your list)

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KB-01 | Clipboard capture | Appends copied text to the most recently edited clipboard-mode note | Partly | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — clipboard handler; `product/AntiNotepad/Editor/ClipboardCapturePolicy.cs` — capture filtering | None | No | No user setting to disable capture was found. |

### All keywords

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| KW-01 | Line-based note modes | Switches a note into math, list, code, timer, or clipboard mode from line 1 | Partly | `product/AntiNotepad/Model/Modes.cs` — `Modes.Detect` | None | No | The mode is selected by note content. |


## 7. Editor - Commands

### Insert

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| CI-01 | /date | Inserts today's date | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CI-02 | /time | Inserts the time | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CI-03 | /now | Inserts date and time | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CI-04 | /week | Inserts this week's days | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CI-05 | /todo | Inserts a checkbox | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CI-06 | /uuid | Inserts a new UUID | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |

### Formatting

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| CF-01 | /sort | Sorts the note's lines | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-02 | /dedupe | Removes duplicate lines | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-03 | /reverse | Reverses line order | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-04 | /checklist | Makes every line a checkbox | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-05 | /bullets | Makes every line a bullet | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-06 | /numbered | Numbers every line | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-07 | /plain | Removes list markers | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-08 | /uncheck | Unticks every checkbox | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-09 | /tidy | Trims spaces and extra blank lines | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-10 | /upper | Uppercases the line | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-11 | /lower | Lowercases the line | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-12 | /title | Title-cases the line | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-13 | /json | Pretty-prints JSON | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CF-14 | /clear | Removes done checklist items | Partly | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |

### Other

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| CX-01 | /count | Shows words, lines and characters | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CX-02 | /ocr | Reads text from a screen snip | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CX-03 | /showcase | Inserts the feature showcase page | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CX-04 | /lorem | Inserts placeholder text | Not audited | `product/AntiNotepad/Editor/Completion.cs` — `Commands` | None | No |  |
| CX-05 | Run commands and completions | Offers slash commands and completion assistance while editing | Partly | `product/AntiNotepad/Editor/Completion.cs` — completion; `product/AntiNotepad/Editor/DocumentCommands.cs` — document commands | None | No |  |


## 8. System (windowing)

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SY-01 | Show or hide with global hotkey | Summons or hides the pad from any app | Partly | `product/AntiNotepad/Platform/GlobalHotkey.cs` — `GlobalHotkey`; `product/AntiNotepad/UI/PadWindow.cs` — `ToggleResident` | `Hotkey` | No | Configurable chord; it cannot be disabled through the current Settings control. |
| SY-02 | Open a new note with a hotkey | Summons the pad directly to a new note | Partly | `product/AntiNotepad/UI/PadWindow.cs` — new-note hotkey registration; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `OpenFreshNote` | `NewNoteHotkey` | Yes: set to `null` (Settings offers an off binding) | Separate from the show/hide hotkey. |
| SY-03 | Split view | Shows a permanent slot beside the current note | Partly | `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `ToggleSplit`, `BindPanes` | `Split`, `SplitSlot` | Yes: turn Split off | The side pane can use a separate palette. |
| SY-04 | Tray menu | Provides Show, New note, Slots, Settings, and Quit actions | No | `product/AntiNotepad/Platform/Tray.cs` — `Tray` | None | No | No user setting to turn the tray icon off was found. |
| SY-05 | Single instance | Routes subsequent launches to the resident instance | No | `product/AntiNotepad/Platform/SingleInstance.cs` — `SingleInstance` | None | No |  |
| SY-06 | Session-end save | Drains pending writes when Windows ends the session | Partly | `product/AntiNotepad/Platform/SessionEnd.cs` — `SessionEnd`; `product/AntiNotepad/UI/PadWindow.cs` — `PrepareForSessionEnd` | None | No |  |
| SY-07 | Welcome notes | Seeds first-run demo notes into permanent slots | Partly | `product/AntiNotepad/Model/Welcome.cs` — `Welcome.SeedIfNew` | `Welcomed` | No | The flag records whether first-run notes were seeded; no user-facing disable control was found. |

## 9. Settings - Theme

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| ST-01 | Appearance mode | Follows Windows or selects light/dark mode | No | `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs` — Appearance page; `product/AntiNotepad/UI/PadWindow.cs` — `ResolvePalette` | `Theme` | No | Choice is System, Light, or Dark. |
| ST-02 | Light and dark palettes | Selects separate color palettes for light and dark | Partly | `product/AntiNotepad/Theme/Palette.cs` — `Palette`; `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs` — palette controls | `LightPalette`, `DarkPalette` | No | Palette selection is always available. |
| ST-03 | Accent and paper tone | Customizes accent and palette-derived paper tone | No | `product/AntiNotepad/Theme/Palette.cs` — `Palette.Customize`; `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs` — accent and tone controls | `Accent`, `Tone` | No | Accent can be reset to the palette default with `null`; this is not an off switch for theming. |
| ST-04 | Split pane palette | Gives the side pane its own palette or matches the main pane | No | `product/AntiNotepad/UI/PadWindow.cs` — `SplitPalette`; `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs` — side pane palette control | `SplitPalette` | No | “Same as main” is a palette choice. |
| ST-05 | Caret style | Displays a bar or block caret | Partly | `product/AntiNotepad/Editor/Motion.cs` — `SmoothCaret`; `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs` — caret controls | `CaretStyle` | No | Style choice, not a disable switch. |
| ST-06 | Caret blink | Blinks or holds the caret steady | No | `product/AntiNotepad/Editor/Motion.cs` — `SmoothCaret` | `CaretBlink` | Yes: turn Blink off |  |
| ST-07 | Caret glide | Animates the caret between positions | No | `product/AntiNotepad/Editor/Motion.cs` — `SmoothCaret` | `CaretGlide` | Yes: turn Glide between positions off | Reduce Motion also suppresses animations. |

## 10. Settings - UI

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SU-01 | Background material and tint | Selects Acrylic, Mica, or Solid and adjusts transparency | Partly | `product/AntiNotepad/UI/PadWindow.cs` — appearance application; `product/AntiNotepad/UI/Settings/Pages/UiPage.cs` — material controls | `Material`, `Tint` | No | Solid makes tint inapplicable. |
| SU-02 | UI scale | Scales the toolbar, panels, and text together | No | `product/AntiNotepad/UI/PadWindow.cs` — appearance scaling | `UiScale` | No | Adjustable in Settings. |
| SU-03 | Toolbar and pager fade | Fades controls while typing or keeps them visible | Partly | `product/AntiNotepad/UI/PadWindow.Bar.cs` — chrome behavior; `product/AntiNotepad/UI/Settings/Pages/UiPage.cs` — toolbar controls | `Chrome`, `FadeAfterMs` | No | “Always visible” is an available style. |
| SU-04 | Bar placement | Places bars docked, overlayed, or floating below | Partly | `product/AntiNotepad/UI/PadBar.cs` — bar; `product/AntiNotepad/UI/Settings/Pages/UiPage.cs` — bar style | `Bars` | No |  |
| SU-05 | Text edge fade | Fades text at scrollable top and bottom edges | Partly | `product/AntiNotepad/Motion/EdgeBand.cs` — edge behavior; `product/AntiNotepad/Editor/Renderers.cs` — editor rendering | `EdgeFade` | Yes: turn Edge fade off |  |
| SU-06 | Menu action row | Shows Cut, Copy, Paste, and Delete buttons across the menu top | Partly | `product/AntiNotepad/UI/PadMenu.cs` — menu | `MenuActionRow` | Yes: turn Menu action row off |  |
| SU-07 | Colored menu icons | Accents selected menu icons | No | `product/AntiNotepad/UI/PadMenu.cs` — menu icon styling | `MenuColorIcons` | Yes: turn Colored menu icons off |  |
| SU-08 | Pin and dim | Keeps the pad on top and optionally fades it while inactive | Partly | `product/AntiNotepad/UI/PadWindow.cs` — pin and window policy | `Pinned`, `DimWhenPinned` | Yes: turn Keep on top off; separately disable dim with `DimWhenPinned` | Dim setting applies when pinned. |

## 11. Settings - Editor

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SE-01 | Font and text size | Changes editor font and text size | No | `product/AntiNotepad/Editor/PadView.cs` — `ApplyLook`; `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs` — writing controls | `Font`, `FontSize` | No | Text-size shortcuts also exist. |
| SE-02 | Text width and line spacing | Controls centered text column width and vertical spacing | No | `product/AntiNotepad/Editor/PadView.cs` — layout; `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs` — writing controls | `TextWidth`, `LineSpacing` | No | Width 0 uses the whole pad. |
| SE-03 | Paper patterns | Shows blank, lined, dotted, grid, or big-grid backing | Partly | `product/AntiNotepad/Editor/Renderers.cs` — `PaperLayer` | `Paper` | Yes: choose `blank` | Pattern strength is separately adjustable when a pattern is selected. |
| SE-04 | Paper pattern strength | Adjusts pattern visibility | No | `product/AntiNotepad/Editor/Renderers.cs` — `PaperLayer` | `PaperStrength` | No | Settings offers Subtle, Clear, and Bold. |
| SE-05 | Answer position | Puts answers in one column or at the right edge | Not audited | `product/AntiNotepad/Editor/Renderers.cs` — `Bubbles`; setting row: `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs` | `Bubbles` | No |  |
| SE-06 | Indent guides | Displays guides for indented text | No | `product/AntiNotepad/Editor/Structure.cs` — `IndentGuideRenderer` | `IndentGuides` | Yes: turn Indent guides off |  |
| SE-07 | Clean Markdown | Hides selected Markdown markers when the line is not being edited | No | `product/AntiNotepad/Editor/Elements.cs` — `MarkerGenerator` | `CleanMarkdown` | Yes: turn Clean markdown off |  |

## 12. Settings - Feel

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SF-01 | Vertical scrolling styles | Chooses Lines, Free, Rate-matched, or Wheel-driven scrolling | No | `product/AntiNotepad/Editor/Motion.cs` — `SmoothScroll`; `product/AntiNotepad/UI/Settings/Pages/FeelPage.cs` — scrolling controls | `Scrolling` | No | Tuning controls depend on the chosen style. |
| SF-02 | Scroll tuning | Adjusts line count, distance, boost, and coast | No | `product/AntiNotepad/Editor/Motion.cs` — `SmoothScroll`; `product/AntiNotepad/UI/Settings/Pages/FeelPage.cs` — `TuningRows` | `LinesPerNotch`, `ScrollDistance`, `ScrollBoost`, `FreeFriction` | No | These tune scrolling; they do not disable it. |
| SF-03 | Reduce Motion | Removes glides, coasts, slides, and horizontal overscroll | Partly | `product/AntiNotepad/Editor/Motion.cs` — `SmoothScroll`; `product/AntiNotepad/UI/NoteSwipe.cs` — reduced-motion behavior | `ReduceMotion` | No | This is a reduced-motion mode rather than an off switch for scrolling or paging. |

## 13. Settings - System

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SS-01 | Open position | Opens at the remembered position or a selected screen location | No | `product/AntiNotepad/UI/PadWindow.cs` — open-position calculation | `OpenAt` | No | Options include center, mouse, tray, and dropdown. |
| SS-02 | Taskbar presence | Shows a taskbar icon while visible, always, or never | Partly | `product/AntiNotepad/Platform/TaskbarPresence.cs` — `ShouldShow`; `product/AntiNotepad/UI/PadWindow.cs` — `ApplyTaskbarSetting` | `Taskbar` | Yes: set to `never` | Tray presence is a separate feature. |
| SS-03 | Fresh note after time away | Opens a fresh page after a configured time away | No | `product/AntiNotepad/UI/PadWindow.cs` — visibility handling; `product/AntiNotepad/UI/PadWindow.Navigation.cs` — `OpenFreshNote` | `FreshNoteAfterMinutes` | Yes: set to `0` (Never) |  |
| SS-04 | Hide when focus is lost | Hides the pad when another window takes focus | No | `product/AntiNotepad/UI/PadWindow.cs` — blur handling | `HideOnBlur` | Yes: turn Hide when I click away off | The feature does not apply while pinned. |
| SS-05 | Start with Windows | Adds or removes the app from Windows startup | No | `product/AntiNotepad/Platform/Native.cs` — `Startup`; `product/AntiNotepad/UI/Settings/Pages/SystemPage.cs` — startup control | None | Yes: turn Start with Windows off |  |
| SS-06 | Save delay | Saves after the selected quiet period | Partly | `product/AntiNotepad/UI/PadWindow.cs` — save scheduling; `product/AntiNotepad/UI/SaveTiming.cs` — `SaveTiming` | `SaveDelayMs` | No | Settings offers a default delay and longer delays. |

## 14. Settings - Shortcuts

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SK-01 | Shortcut editor | Records, clears, or resets in-app shortcuts | Partly | `product/AntiNotepad/UI/Settings/Pages/ShortcutsPage.cs` — shortcut page; `product/AntiNotepad/Model/Shortcuts/ShortcutBindings.cs` — shortcut decisions; `product/AntiNotepad/UI/Shortcuts.cs` — `ShortcutMap` | `ShortcutOverrides` | Yes: clear a binding or reset the table | A cleared binding leaves the action available to rebind. |

## 15. Settings - Storage

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SG-01 | Choose or move notes folder | Chooses a notes location and moves existing notes | Partly | `product/AntiNotepad/NotesSession.cs` — `MoveNotes`; `product/AntiNotepad/Platform/NotesLocation.cs` — move and pointer operations; `product/AntiNotepad/UI/Settings/Pages/StoragePage.cs` — storage page | None | No |  |
| SG-02 | Notes as files | Stores notes as individual plain files | Partly | `product/AntiNotepad/Model/Store.cs` — store persistence; `product/AntiNotepad/Model/Note.cs` — `Note` | None | No |  |
| SG-03 | Save retry and failure prompt | Retries failed writes and offers Retry or Quit after save failure | Partly | `product/AntiNotepad/UI/PadWindow.cs` — save and failure handling | None | No | No setting to disable retries or failure handling was found. |
| SG-04 | Open recovered notes and app data folders | Opens those folders from Storage | Not audited | `product/AntiNotepad/UI/Settings/SettingsWindow.Notes.cs` — `OpenFolder`; button: `product/AntiNotepad/UI/Settings/Pages/StoragePage.cs` | None | No |  |

## 16. Settings - About

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| SA-01 | Settings window | Changes appearance, behavior, and shortcuts | Partly | `product/AntiNotepad/UI/Settings/SettingsWindow.cs` — Settings pages | None | No | The settings window itself has no off switch. |
| SA-02 | Restore default settings | Resets settings, with undo from the pad's notice | Not audited | `product/AntiNotepad/UI/PadWindow.Keys.cs` — `ResetSettings`; button: `product/AntiNotepad/UI/Settings/Pages/AboutPage.cs` | None | No |  |
| SA-03 | Shortcut list from About | Shows every shortcut on one page | Not audited | `product/AntiNotepad/UI/PadWindow.Keys.cs` — `OpenHelp`; button: `product/AntiNotepad/UI/Settings/Pages/AboutPage.cs` | None | No |  |

## 17. Misc and experimental

| ID | Feature | What you see | Tested today | Owner | Setting | Can be off | Notes |
|---|---|---|---|---|---|---|---|
| MX-01 | Showcase note | Provides an editor-feature demonstration note in dev and showcase contexts | No | `product/AntiNotepad/Model/Showcase.cs` — `Showcase` | None | No | Dev-specific insertion is gated by runtime context, not a user setting. |
| MX-02 | Control colors (experimental) | Lab or stricter-contrast control colors | Not audited | `product/AntiNotepad/UI/Settings/SettingsWindow.Experimental.cs` — `ControlColors`; setting row: `product/AntiNotepad/UI/Settings/Pages/ExperimentalPage.cs` | `ControlColors` | No |  |
| MX-03 | Chrome button size (experimental) | Changes the size of bar buttons | Not audited | `product/AntiNotepad/UI/Settings/SettingsWindow.Experimental.cs` — `ChromeButtonSize`; setting row: `product/AntiNotepad/UI/Settings/Pages/ExperimentalPage.cs` | `ChromeButtonSize` | No |  |

## Shared parts

Entangled and not switchable: clipboard capture with OCR; inline answers with math notes; swipe with horizontal wheel paging.
