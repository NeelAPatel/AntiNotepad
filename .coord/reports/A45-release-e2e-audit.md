# A45-release-e2e audit reports (read-only Codex, Terra medium, 2026-12-10, dev 8ab7de08)

Raw final messages, unedited. Claude's verdicts are on the card.

---
# Run: features1
Coverage is **source-inspected**, not a test result from this run. **Partial** means the cited check exercises a relevant part of the feature but would not catch every way the registered feature could break. **None** means I found no check that directly tests the feature’s behavior; a check of an adjacent control or setting alone is not counted.

Check paths below are relative to `product/AntiNotepad/`. All hand steps are for a **dev copy with disposable data**.

| Line | Feature | Coverage | Check file:line | What is not proven | Hand step |
|---:|---|---|---|---|---|
| 9 | Show or hide with global hotkey | partial | `SelfTest/Platform.cs:47` | Uses fake registrations; Windows delivery, visibility and speed are unproven. | From another app, summon and hide repeatedly; check responsiveness. |
| 10 | Open a new note with a hotkey | partial | `SelfTest/Platform.cs:47` | Real Windows delivery and opening a fresh note are unproven. | Configure the chord, invoke it from another app, then disable it and retry. |
| 11 | Create a note | partial | `SelfTest/UI.cs:1216` | The check focuses on saving the departing body, not every creation route or resulting UI. | Create notes from the pad and tray; enter distinct text and navigate back. |
| 12 | Temporary note stack | partial | `SelfTest/UI.cs:1217` | Complete ordering, boundary navigation and restart persistence are unproven. | Create several notes, navigate both directions, restart and verify their contents and order. |
| 13 | Permanent note slots | partial | `SelfTest/Bar.cs:452` | Assignment, all nine slots and persistence are not comprehensively checked. | Assign distinct notes to slots, open them by shortcut, restart and verify. |
| 14 | Move notes and reorder stack | none | — | No direct `MoveCurrent` behavior check found. | Bind move shortcuts, reorder three notes in both directions and verify after restart. |
| 15 | Delete note and undo | partial | `SelfTest/UI.cs:189` | Slot-clear undo is checked; the complete stack deletion and undo flow is not. | Delete a stack note and a slot note; undo each and verify text. |
| 16 | Trash and restore | partial | `SelfTest/UI.cs:131` | Permanent-delete safety and undo are checked; actual restore through Search is not fully covered. | Find a deleted note in Trash, restore it; separately permanently delete and undo. |
| 17 | Swipe between notes | partial | `SelfTest/ScrollFeel.cs:13` | Projection decisions are checked; real touchpad delivery and reduced-motion behavior are not. | Swipe both directions and at stack edges, then repeat with Reduce Motion enabled. |
| 18 | Horizontal wheel paging | partial | `SelfTest/UI.cs:1372` | Synthetic input checks one click and repeat lock, not device delivery or all boundaries. | Use a horizontal wheel in both directions and at stack boundaries. |
| 19 | Split view | partial | `SelfTest/UI.cs:1222` | Saves on split transitions are checked; pane display, editing and slot selection are not fully proven. | Open split, edit both panes, change side slot, close and reopen; verify contents. |
| 20 | Search notes | partial | `SelfTest/Store.cs:160` | Matching and cache behavior are checked; complete overlay interaction and all metadata searches are not. | Search body text and metadata, open a result, edit it and search again. |
| 21 | Search grid | none | — | No direct check of grid toggle, layout or persistence found. | Toggle list/grid, inspect results, close and reopen Search and restart. |
| 22 | Settings window | partial | `SelfTest/Settings.Pages.cs:15` | Page structure is checked; every control and live application is not. | Open Settings, visit each page, change a setting and reopen it. |
| 23 | Shortcut editor | partial | `SelfTest/Shortcuts.cs:58` | Save, refusal, clear and reset decisions are checked; real recording and end-to-end key dispatch remain. | Record, use, clear and reset a shortcut; check conflict handling. |
| 24 | Help overlay | partial | `SelfTest/UI.cs:532` | List descriptions are checked; opening, closing and rendered guidance are not fully proven. | Open with F1, inspect current bindings and mode guidance, close with Esc. |
| 25 | Appearance mode | none | — | No direct check establishes System/Light/Dark selection through to the displayed pad. | Switch all three modes; change Windows appearance while System is selected. |
| 26 | Light and dark palettes | partial | `SelfTest/UI.cs:492` | A palette selection is checked; both modes’ rendered colors and persistence are not. | Choose different light and dark palettes, switch modes and restart. |
| 27 | Accent and paper tone | none | — | No direct check found for both customizations reaching the rendered pad. | Change accent and each paper tone; reset accent and inspect the pad. |
| 28 | Split pane palette | none | — | No direct check found for applying a different or matching side palette. | In split view choose a different side palette, then Same as main. |
| 29 | Background material and tint | partial | `SelfTest/Controls.Settings.Window.cs:262` | Settings choice/morph behavior does not prove Windows material and tint rendering. | Compare Acrylic, Mica and Solid; adjust tint and inspect each applicable material. |
| 30 | Paper patterns | partial | `SelfTest/Controls.Settings.Window.cs:369` | Settings row transitions do not prove the editor renders all patterns correctly. | Select blank, lined, dotted, grid and big-grid; inspect while scrolling. |
| 31 | Paper pattern strength | none | — | No direct check found for rendered strength differences. | With a pattern selected, compare Subtle, Clear and Bold. |
| 32 | Font and text size | none | — | Layout tests set editor fonts directly; they do not establish Settings-to-editor application. | Change font and size in Settings, use size shortcuts and reopen the pad. |
| 33 | Text width and line spacing | none | — | No direct check found for the Settings-to-editor width and spacing behavior. | Compare full width and a narrow column; cycle spacing choices. |
| 34 | UI scale | none | — | No direct check found for scaling the pad and its controls together. | Change UI scale and inspect toolbar, panels and text at each size. |
| 35 | Caret style | partial | `SelfTest/Controls.Settings.Window.cs:247` | Selection tile behavior is checked; editor caret rendering is not. | Switch bar/block and inspect the focused editor caret. |
| 36 | Caret blink | none | — | No direct check found for the focused caret’s timed blink and steady states. | Turn blink on and off; observe the focused caret at rest. |
| 37 | Caret glide | none | — | No direct check found for caret movement animation or its suppression. | Move the caret with glide on and off, including under Reduce Motion. |
| 38 | Vertical scrolling styles | none | — | Surface helpers are checked, but the four user-facing scrolling modes are not directly exercised. | Use a long note and compare all four styles with wheel and touchpad. |
| 39 | Scroll tuning | none | — | No direct check found connecting tuning values to scrolling behavior. | Change each available tuning value and compare distance, boost and coast. |
| 40 | Reduce Motion | partial | `SelfTest/PadMotion.cs:26` | Selected motion paths are checked; fractional touchpad paging and overscroll are not. | Enable it and check caret, vertical scroll, page transitions and touchpad edges. |
| 41 | Toolbar and pager fade | partial | `SelfTest/Bar.cs:415` | Interaction state is checked; actual timed appearance and visual fade need observation. | Type with Fade enabled, wait for the configured delay, reveal controls, then select Always visible. |
| 42 | Bar placement | partial | `SelfTest/Bar.cs:144` | Layout checks cover constructed bars; actual window placement and appearance need observation. | Compare docked, overlay and floating styles at different window sizes. |
| 43 | Delete and New note buttons | partial | `SelfTest/Bar.cs:24` | Bar decisions are checked; settings interaction and actual visible controls need confirmation. | Toggle each button independently and verify its visibility and remaining action routes. |
| 44 | Slot pager appearance | partial | `SelfTest/Bar.cs:31` | Quiet setting serialization is checked; the two rendered appearances are not directly asserted. | Open slots and compare Pills and Quiet, including after restart. |

**Major bugs**

1. **Reduced Motion can prevent a completed fractional touchpad swipe from changing notes.** In [NoteSwipe.cs](product/AntiNotepad/UI/NoteSwipe.cs:99>), fractional input can commit during deceleration, but on the quiet path the code requires `!Anim.Reduced` before committing: `if (!Anim.Reduced && canNavigate(direction) && ShouldCommit(...)) Commit(...)`; otherwise it calls `StartReturn(...)` ([line 141](product/AntiNotepad/UI/NoteSwipe.cs:141>)). Thus, with Reduce Motion enabled, a sufficiently long fractional gesture that reaches quiet without committing during deceleration returns instead of navigating. This is a code-path finding; actual touchpad behavior was not run.

**Minor**

- With Reduce Motion enabled, fractional input still calls `Show(_pull)` and can push and show the edge band in [NoteSwipe.cs](product/AntiNotepad/UI/NoteSwipe.cs:71>). That conflicts with the Settings description “No glides, coasts, slides or horizontal overscroll” in [FeelPage.cs](product/AntiNotepad/UI/Settings/Pages/FeelPage.cs:39>). Visual impact needs a hand check.

READY: yes

---
# Run: features2
The table covers all 37 register rows. **Partial** means a relevant assertion checks part of the feature but does not establish the complete user-facing behavior. **None** means I did not find a qualifying check in the requested search. The hand steps are proposed checks for a dev copy; they were not performed.

Check paths below are relative to `product/AntiNotepad/`. The existing test-pass statement comes from the A45 card; I did not run tests.

| Line | Feature | Coverage | Check file:line | What is not proven | Hand step |
|---:|---|---|---|---|---|
| 45 | Text edge fade | Partial | `SelfTest/PadParts.cs:55` | Actual scrolling, rendering and setting integration | Scroll a long note at both edges; toggle fade. |
| 46 | Menu action row | Partial | `SelfTest/Controls.Menus.cs:29` | Setting-to-menu wiring and action execution | Toggle the setting; open menu and use each action. |
| 47 | Colored menu icons | None | — | Icon colors and setting integration | Toggle the setting and compare menu icons. |
| 48 | Pin and dim | Partial | `SelfTest/Contracts.cs:308` | Actual topmost and inactive dim behavior | Pin, switch windows, compare dim on/off, then unpin. |
| 49 | Taskbar presence | Partial | `SelfTest/Platform.cs:290` | Windows taskbar integration and click behavior | Try visible, always and never; show and hide using taskbar. |
| 50 | Tray menu | None | — | Native menu actions and slot refresh | Use Show, New note, Slots and Settings; verify Quit in a disposable dev session. |
| 51 | Open position | None | — | Window positioning for each option | Try remembered, center, mouse, tray and dropdown locations. |
| 52 | Hide when focus is lost | None | — | Blur behavior and pinned exception | Click another window with setting on/off and while pinned. |
| 53 | Fresh note after time away | None | — | Elapsed-time threshold and note selection | Set a short interval, hide past it, reopen; also try Never. |
| 54 | Save delay | Partial | `SelfTest/UI.cs:978` | Real dispatcher scheduling and durable writes after editing | Edit with default and longer delays; inspect the dev note file after the interval. |
| 55 | Save retry and failure prompt | Partial | `SelfTest/UI.SaveFailure.cs:53`; `SelfTest/Store.cs:364` | Complete failure-to-retry/quit flow in a running window | In disposable dev data, make the folder unwritable, edit, restore access and retry. |
| 56 | Choose or move notes folder | Partial | `SelfTest/Notes.cs:174` | Folder picker and complete live move/restart experience | Move disposable dev notes to an empty folder; restart and verify contents. |
| 57 | Notes as files | Partial | `SelfTest/Store.cs:309` | Full user editing and restart path across notes | Create two dev notes, inspect their files, restart and verify both. |
| 58 | Start with Windows | None | — | Registry integration and startup launch | In an appropriate disposable dev environment, toggle and inspect the Run entry and launch behavior. |
| 59 | Single instance | None | — | Interprocess routing and resident activation | Launch the same dev instance twice; verify the resident responds. |
| 60 | Session-end save | Partial | `SelfTest/UI.cs:1303` | Real Windows sign-out timing and persistence | In a disposable Windows session, edit immediately before sign-out; verify after sign-in. |
| 61 | Welcome notes | Partial | `SelfTest/App.cs:171` | First-run application startup and visible navigation | Start with fresh dev data; inspect seeded slots and restart. |
| 62 | Showcase note | None | — | Dev insertion, duplicate prevention and showcase command in the app | Start fresh dev data, inspect showcase; restart and check for duplicates. |
| 63 | Line-based note modes | Partial | `SelfTest/Run.cs:81`; `SelfTest/Lists.cs:33` | All modes through editing and their visible behavior | Enter each mode keyword on line 1 and exercise its behavior. |
| 64 | Bullets, numbers, and checklists | Partial | `SelfTest/Lists.cs:14`; `SelfTest/Lists.cs:149` | Full keyboard and pointer interaction in the visible editor | Create each kind, nest/outdent, toggle checkbox and undo. |
| 65 | Folding | Partial | `SelfTest/PadFolding.cs:18` | All fold types, setting and visible chevrons | Fold/unfold heading, indented block and fence; toggle setting. |
| 66 | Indent guides | None | — | Guide rendering, placement and setting | Indent several levels; toggle guides and inspect. |
| 67 | Code syntax colors | Partial | `SelfTest/Editor.cs:418` | Actual language-specific color output and disabled-language UI | View fenced code in several languages; disable one and verify plain text. |
| 68 | Clean Markdown | None | — | Marker hiding, caret behavior and setting | Move caret onto/off formatted lines; toggle setting. |
| 69 | Shortened links | Partial | `SelfTest/Editor.cs:18` | Visible rendering, full text preservation and interaction in a live window | Enter a long URL, move caret, copy it and verify the full address. |
| 70 | Inline math answers | Partial | `Calc/Calculator.SelfTest.cs:174`; `SelfTest/Editor.cs:539` | Answer rendering and setting integration | Enter `12*4 =`, check 48; toggle Answers off. |
| 71 | Math notes | Partial | `Calc/Calculator.SelfTest.cs:132`; `SelfTest/Editor.cs:383` | Complete visible note and live update behavior | Create a math note with variables and expressions; edit a variable and check results. |
| 72 | Units and conversions | Partial | `Calc/Calculator.SelfTest.cs:148`; `Calc/Calculator.SelfTest.cs:180` | Broad unit coverage and visible output | Calculate `5 km in m` and a mixed-unit sum. |
| 73 | Dates and durations in math | Partial | `Calc/Calculator.SelfTest.cs:224` | Real-clock behavior and visible rendering | Calculate days until a known date and add a week to today. |
| 74 | Timers | Partial | `SelfTest/Run.cs:85`; `SelfTest/PadKeys.cs:36` | Visible countdown, reset, completion and quiet show | Start, pause, resume and reset a short timer; let one finish. |
| 75 | Clipboard capture | Partial | `SelfTest/Platform.cs:173` | Windows clipboard events, target selection and persistence | Copy external text to a clipboard note; switch notes and check the intended target. |
| 76 | OCR from clipboard image | None | — | Windows OCR, shortcut and insertion/error flow | Snip legible text and invoke OCR; verify insertion and a no-image case. |
| 77 | Clean Markdown paste | Partial | `SelfTest/Paste.cs:22` | Live clipboard dispatch and insertion across sources | Paste formatted and already-Markdown content; verify output and undo. |
| 78 | Paste tables | Partial | `SelfTest/Paste.cs:54` | Actual clipboard formats, editor insertion and undo | Copy a table from another app; paste and inspect alignment and contents. |
| 79 | Paste HTML | Partial | `SelfTest/Paste.cs:28` | Live clipboard and editor integration across applications | Copy a formatted HTML list and heading; paste and verify. |
| 80 | Editor context menu | Partial | `SelfTest/PadMenus.cs:19` | Popup presentation and action execution | Right-click with and without selection; execute edit and conversion actions. |
| 81 | Run commands and completions | Partial | `SelfTest/Lists.cs:43` | Command execution and completion popup behavior | Type `/`, select commands and verify their effects and undo. |

### Major bugs

None proven in the code paths I inspected. This is **not a complete owner-code bug audit**: I did not finish reading every feature’s owner implementation, so this is not a finding that all 37 are free of major bugs.

### Minor

None proven in the code paths I inspected. The row classifications are a source-based coverage inventory, not a live pass.

READY: no - finish reading and tracing the owner code for every row, including the complete paths behind the checks, before treating this as the requested audit.

---
# Run: upgrade
**The audit is incomplete; it is not a release pass.** I found a consequential upgrade path involving the removed Antipad migration, but I did not finish reading the entire requested diff or checking every item card and Settings page. The findings below are source inspection only.

### 1. Upgrade safety

| Change | Code | What a v0.7.2 user can see | Severity |
|---|---|---|---|
| Removed default Antipad-folder migration | [Program.cs](product/AntiNotepad/Program.cs:56) | **Yes, v0.7.2 could leave Antipad-only data.** Its migration returned the old folder when the rename failed, or when the new path existed as a file. The new code selects `Path.Combine(localAppData, AppInfo.DataFolderName)` and no longer performs that fallback. A user in that state can start the new version without seeing their old data. The old folder is not shown to be deleted by this path. | **Major** |
| Removed legacy `antipad.json` import | [Store.cs](product/AntiNotepad/Model/Store.cs:101) | v0.7.2 attempted the import when it had no usable index, but migration could fail or be skipped; the new loader checks `index.json` and its backup and no longer imports the legacy file. Antipad-only notes can therefore be absent after upgrade. | **Major** |
| Removed legacy Windows Run-entry migration | [Native.cs](product/AntiNotepad/Platform/Native.cs:137), [Program.cs](product/AntiNotepad/Program.cs:56) | A legacy `Antipad` Run entry left behind after an unsuccessful v0.7.2 migration is no longer converted on startup. The resulting startup behavior depends on what executable that entry points to; I did not verify it live. | **Major risk**, not a reproduced failure |
| Added `ControlColors` and `ChromeButtonSize` settings | [Settings.cs](product/AntiNotepad/Model/Settings.cs:50) | Existing settings without these keys receive `lab` and `32`; users can see changed control styling and select alternatives. Invalid values normalize to those defaults. No data loss established. | Minor |
| Changed document cache ownership | [PadWindow.Navigation.cs](product/AntiNotepad/UI/PadWindow.Navigation.cs:15), [PadWindow.cs](product/AntiNotepad/UI/PadWindow.cs:556) | The cache is now owned by the window and used in navigation and eviction. I have not established a data loss or behavior change, but have not completed the necessary comparison of every affected path. | **Unresolved** |
| Moved UI exception-handler registration | [Program.cs](product/AntiNotepad/Program.cs:105) | Registration now occurs in `AfterSetup`. A change in exception coverage before that point has not been established. | **Unresolved** |

The two migration findings describe concrete source paths, not a reproduced upgrade. In particular, a normal v0.7.2 user whose migration succeeded and whose current index is readable is not shown by this evidence to lose data.

### 2. Merged items

The product log contains **A39a, A39c, A39d, A40b–h, A40j–l, A44 and T30**. I identified their cards and inspected portions of their requests, but did **not** complete the required promise-by-promise code check for each item. Consequently I cannot state that their promises are proven, or supply a complete “what is not proven” row for each one.

Examples of the remaining verification include behavioral equivalence and show/hide speed for A39d’s cache and editor split; lab parity and interaction behavior for the A40 controls; A44’s complete dev-copy isolation; and T30’s visual-test coverage and limitations. The card reports passing checks, but I did not rerun them, as requested.

### 3. Features missing from the register

These visible controls or actions appear in code but do not have explicit entries in [feature-register.md](docs/feature-register.md):

- **Control colors and chrome button size:** Experimental choices, including a live sample strip. [ExperimentalPage.cs](product/AntiNotepad/UI/Settings/Pages/ExperimentalPage.cs:21)
- **Answer position:** a separate writing-aid choice. [EditorPage.cs](product/AntiNotepad/UI/Settings/Pages/EditorPage.cs:53)
- **Restore default settings, with undo from the notice.** [AboutPage.cs](product/AntiNotepad/UI/Settings/Pages/AboutPage.cs:23)
- **Open Recovered notes and App data locations.** [StoragePage.cs](product/AntiNotepad/UI/Settings/Pages/StoragePage.cs:85)
- **Copy the whole note** and **Ctrl+click to open a link.** [Shortcuts.cs](product/AntiNotepad/UI/Shortcuts.cs:54)

This is a partial list: I did not finish the full Settings-page and shortcut walk.

No files were written, no app was launched or stopped, and no tests or builds were run.

READY: no - the full scoped diff, all merged-item card checks, and the complete Settings and shortcuts inventory remain unfinished.

---
# Run: contract
The audit is **incomplete**. The table gives a verdict for each prose rule and custom-control entry, but a verdict of **not checkable** means the available source inspection and previously recorded checks do not establish the full behavior. I did not inspect every registry entry, exception, control state, label, or screen individually.

The card records a prior full gate and selftest pass at dev `8ab7de08`; I did not rerun them or verify the current checkout’s commit. “Selftest” and “script” below identify checks present in source, not checks executed during this audit. Hand steps refer to a dev copy, subject to the item’s Computer Use restriction.

| Section | Rule | Verdict | Evidence | Enforced by | Hand step |
|---|---|---|---|---|---|
| Rules | Space scale and practical 4 px grid | Not checkable | [Space.cs](product/AntiNotepad/Theme/Space.cs:5>) | Script, partially | Inspect layouts at normal and compact sizes. |
| Rules | 32 px default targets; stable, non-overlapping hit areas | Not checkable | [ButtonTokens.cs](product/AntiNotepad/Theme/ButtonTokens.cs:27>) | Selftest, partially | Exercise adjacent targets at narrow sizes and both target settings. |
| Rules | Editor insets 36/30 | Pass, source | [Space.cs](product/AntiNotepad/Theme/Space.cs:11>), [PadView.cs](product/AntiNotepad/Editor/PadView.cs:86>) | Selftest, partially | Check existing notes do not rewrap unexpectedly. |
| Rules | Docked row, pill inset, corner gap, Float gaps, text fade, pager strip and compact dot target | Not checkable | [ChromeTokens.cs](product/AntiNotepad/Theme/ChromeTokens.cs:74>), [Run.cs](product/AntiNotepad/SelfTest/Run.cs:63>) | Selftest, partially | Compare docked, overlay and Float layouts, including pager targets. |
| Rules | Typography ramp and chrome weights; editor follows settings and chip scales | Not checkable | [Typography.cs](product/AntiNotepad/Theme/Typography.cs:7>), [Renderers.cs](product/AntiNotepad/Editor/Renderers.cs:255>) | Script and selftest, partially | Inspect every surface and change editor font and size. |
| Rules | Corner and stroke roles, round geometry, hover/search radii and checkbox pens | Not checkable | [Shape.cs](product/AntiNotepad/Theme/Shape.cs:5>), [Renderers.cs](product/AntiNotepad/Editor/Renderers.cs:400>) | Script and selftest, partially | Inspect hover, search and checkbox at several font sizes. |
| Rules | Palette and Paint roles for chrome; user tint | Not checkable | [check-design-tokens.ps1](tools/check-design-tokens.ps1:8>) | Script, with named exceptions | Inspect themes and tint changes. |
| Rules | Default Amber colors | Pass, source | [Palette.cs](product/AntiNotepad/Theme/Palette.cs:34>) | Script, registry | Compare Paper and Ink. |
| Rules | Top backdrop stops, blur and tint | Pass, source | [ChromeTokens.cs](product/AntiNotepad/Theme/ChromeTokens.cs:123>), [PadWindow.TopBlur.cs](product/AntiNotepad/UI/PadWindow.TopBlur.cs:100>) | Selftest | Inspect against varied desktop backgrounds. |
| Rules | Typed Fluent Regular icons at 20 px, 1:1; filled pin; meaningful glyphs | Not checkable | [Icons.cs](product/AntiNotepad/Icons.cs:33>), [Icons selftest](product/AntiNotepad/SelfTest/Icons.cs:39>) | Selftest, partially | Inspect icons and their meanings across screens. |
| Rules | Visible 2 px focus rings and field bottom line; no clipping | Not checkable | [SegmentedControl.cs](product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs:146>), [TextField.cs](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:51>) | Selftest, partially | Tab through all controls; focus fields by mouse and keyboard. |
| Rules | Model text at 4.5:1 and marks at 3:1 across stated palette/accent combinations | Not checkable | [Contrast.cs](product/AntiNotepad/SelfTest/Contrast.cs:17>) | Selftest, with documented exceptions | Review report and inspect representative palettes, including Clear. |
| Rules | Concise US English; accessible names, tooltips, shortcuts, context and disabled dependencies | Not checkable | [UiButton.cs](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:122>), [PadWindow.Bar.cs](product/AntiNotepad/UI/PadWindow.Bar.cs:76>) | Selftest, partially | Inspect all actions with keyboard, pointer and accessibility tooling, including disabled states. |
| Rules | Motion and timing tokens; 83 ms wash and 450 ms tooltip delay | Not checkable | [Controls.Tooltips.cs](product/AntiNotepad/SelfTest/Controls.Tooltips.cs:29>), [UiButton.cs](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:132>) | Selftest, partially | Exercise hover, press and tooltip timing. |
| Rules | Preserve fast show/hide | Not checkable | [design-contract.md](docs/design-contract.md:17>) | Nothing established by this audit | Compare dev-copy show/hide against the speed baseline. |
| Rules | C# files ≤600 lines or within named maximum | Not checkable | [check-design-contract.ps1](tools/check-design-contract.ps1:59>) | Script | No hand step; verify a current gate result. |
| How to extend | Add constants or reasoned exceptions and regenerate registry; declare controls and add screens to walk | Not checkable | [design-contract.md](docs/design-contract.md:20>), [Design.cs](product/AntiNotepad/SelfTest/Design.cs:226>) | Script for registry; selftest walk is curated | Review new changes against the extension procedure. |
| Shared controls | Selection tint .30 dark/.24 light | Pass, source | [Paint.cs](product/AntiNotepad/Theme/Paint.cs:11>) | Script, registry | Compare selected controls on light and dark palettes. |
| Shared controls | Segments reserve strong-label width, 32 px face, 40 px hit height, arrow navigation | Not checkable | [SegmentedControl.cs](product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs:113>) | Selftest, partially | Switch segments with arrows and inspect width and hit area. |
| Shared controls | Keyboard focus fades in 83 ms; fields show accent line for mouse and keyboard | Not checkable | [SegmentedControl.cs](product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs:201>), [TextField.cs](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:55>) | Selftest, partially | Check focus transitions on all shared controls. |
| Shared controls | Whole disabled control fades to .5 over 160 ms; fields retain gray fill and muted text | Not checkable | [SegmentedControl.cs](product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs:294>), [TextField.cs](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:126>) | Selftest, partially | Trigger enabled/disabled transitions for each control type. |
| Shared controls | Rounded 1.5 px geometric marks and 20 px Fluent Search/Dismiss | Not checkable | [Controls.Toggles.cs](product/AntiNotepad/SelfTest/Controls.Toggles.cs:35>) | Selftest, partially | Inspect field marks at normal and scaled display settings. |
| Shared controls | Derived corner gap shared by top, bottom and Settings | Not checkable | [ButtonTokens.cs](product/AntiNotepad/Theme/ButtonTokens.cs:27>), [SettingsWindow.cs](product/AntiNotepad/UI/Settings/SettingsWindow.cs:314>) | Selftest, partially | Compare corners at both target sizes. |
| Known gaps | Marker contrast, Clear hint exception, B-9 dimming and file-size exceptions remain explicitly tracked | Pass, documentation | [design-contract.md](docs/design-contract.md:31>) | Selftest/script for stated portions | Review the two contrast limitations and dependent controls. |
| Custom controls | Checkbox and result chip scale with editor text | Not checkable | [Renderers.cs](product/AntiNotepad/Editor/Renderers.cs:255>) | Selftest, partially | Change editor font size and inspect both. |
| Custom controls | Caret artwork and motion preview use proportional sample geometry | Not checkable | [SettingsPictures.cs](product/AntiNotepad/UI/Settings/Parts/SettingsPictures.cs:27>), [MotionPreview.cs](product/AntiNotepad/UI/MotionPreview.cs:136>) | Script, partially | Inspect samples and motion preview. |
| Custom controls | Settings swatches and sample artwork use roles and geometry-specific radii | Not checkable | [design-contract.md](docs/design-contract.md:58>) | Script, with exceptions | Inspect swatches and artwork on light and dark themes. |
| Custom controls | Pager/pill and editor structural marks use named roles and derived geometry | Not checkable | [ChromeTokens.cs](product/AntiNotepad/Theme/ChromeTokens.cs:74>) | Script and selftest, partially | Inspect pager states and editor marks. |
| Custom controls | UiButton variants share approved state recipe | Not checkable | [UiButton.cs](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:145>) | Selftest, partially | Exercise each variant’s rest, hover, press, focus and disabled states. |
| Custom controls | Tip uses shared tooltip tokens and one stock-popup card | Not checkable | [Controls.Tooltips.cs](product/AntiNotepad/SelfTest/Controls.Tooltips.cs:16>) | Selftest | Inspect placement, wrapping and shortcuts. |
| Custom controls | ChoiceField uses stock ComboBox and approved 32/40 face | Not checkable | [Controls.Lists.cs](product/AntiNotepad/SelfTest/Controls.Lists.cs:13>) | Selftest, partially | Open and operate choices by pointer and keyboard. |
| Custom controls | List selection tint stays beneath independent pointer wash | Not checkable | [Controls.Lists.cs](product/AntiNotepad/SelfTest/Controls.Lists.cs:13>) | Selftest | Hover selected and unselected rows. |
| Custom controls | Menu uses stock flyout rows and prebuilt first-open presenter | Not checkable | [MenuStyle.cs](product/AntiNotepad/UI/Controls/Menus/MenuStyle.cs:129>) | Selftest, partially | Inspect first and subsequent opens, including submenus. |
| Custom controls | SettingsTile has fixed inset, rest/selected rings and selection fade | Not checkable | [Controls.Settings.Window.cs](product/AntiNotepad/SelfTest/Controls.Settings.Window.cs:505>) | Selftest, partially | Switch tiles and observe ring, label and picture. |
| Custom controls | Settings group/expander clips and tweens height; rows fade; Reduce motion settles | Not checkable | [design-contract.md](docs/design-contract.md:68>) | Selftest, partially | Expand and collapse with Reduce motion on and off. |
| Custom controls | Float bar uses shared gap and morphs centered pill on stack/slot changes | Not checkable | [PadBar.cs](product/AntiNotepad/UI/PadBar.cs:213>), [Bar.cs](product/AntiNotepad/SelfTest/Bar.cs:171>) | Selftest, partially | Change stack and slot in Float mode. |
| Custom controls | Pinned border matches frame thickness and radius | Not checkable | [PadWindow.Layout.cs](product/AntiNotepad/UI/PadWindow.Layout.cs:31>), [UI.cs](product/AntiNotepad/SelfTest/UI.cs:282>) | Selftest, partially | Pin and inspect the trace at corners. |
| Registry and exceptions | Generated token/icon and exception tables match source; exceptions do not authorize unrelated literals | Not checkable | [check-design-contract.ps1](tools/check-design-contract.ps1:31>), [check-design-tokens.ps1](tools/check-design-tokens.ps1:8>) | Scripts | No hand step; verify current gate and review exception changes. |
| Design rationale | Listed one-offs remain limited to their stated purpose | Not checkable | [design-contract.md](docs/design-contract.md:592>) | Script, partially | Review each exception and its current use. |

**Failures, Major first:** No violation was established with the requested evidence. That is not a finding that none exist: the source review and hand verification remain incomplete. The documented marker and Clear-hint contrast limitations are named exceptions, not newly established failures.

READY: no - complete the individual registry and exception review, verify the current commit and applicable prior check results, and perform the outstanding hand checks before treating every rule as verified.

---
# Run: guides
The verdicts below are based on source inspection only. **Not checkable** means the full rule cannot be established from the evidence inspected; the hand step identifies what remains. The Fluent and design-systems studies explicitly say their proposals are unapplied, so their comparisons are not treated as app violations.

| Source | Rule | Verdict | Evidence file:line | Hand step |
|---|---|---|---|---|
| [design-fluent.md](docs/design-fluent.md:3) | Fluent type, spacing, shape, stroke, elevation, motion and material comparisons are study notes; proposed changes require approval and a lab view. | Pass | [design-fluent.md:205](docs/design-fluent.md:205) | None for this audit; do not treat the study’s “breaks” as adopted requirements. |
| [design-systems.md](docs/design-systems.md:3) | Token tiers, counts, naming and exception rules are a proposed template; no values are chosen or applied. | Pass | [design-systems.md:90](docs/design-systems.md:90) | None for this audit. |
| [intent/README.md](docs/intent/README.md:3) | Intent-library naming and entry-creation rules govern future requests and documentation. | Not checkable | [intent/README.md:3](docs/intent/README.md:3) | Review future cards and new entries when created. |
| [follow-through.md](docs/intent/follow-through.md:4) | Paging projects a gesture; edge pulls spring back without resistance between ordinary neighbors. | Not checkable | [NoteMotion.cs:75](product/AntiNotepad/Editor/Pane/NoteMotion.cs:75) | With Follow-through selected, swipe between neighbors and outward at both ends. |
| [grow-to-fit.md](docs/intent/grow-to-fit.md:4) | Settings groups animate measured height and row appearance; reduced motion settles immediately. | Not checkable | [SettingsGroup.cs:61](product/AntiNotepad/UI/Controls/Settings/SettingsGroup.cs:61) | Expand and collapse changing groups, including with reduced motion. |
| [hover-wash.md](docs/intent/hover-wash.md:4) | Hover and press washes transition smoothly. | Not checkable | [MotionTokens.cs:14](product/AntiNotepad/Motion/MotionTokens.cs:14), [UiToggle.cs:150](product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs:150) | Check entry and exit on representative controls and menus. |
| [instant-show.md](docs/intent/instant-show.md:4) | Preserve show speed against the baseline and its re-run rule. | Not checkable | [instant-show.md:12](docs/intent/instant-show.md:12) | Compare current measurements with [speed-baseline.md](docs/speed-baseline.md), following its re-run rule. |
| [keep-pasted-shape.md](docs/intent/keep-pasted-shape.md:4) | Preserve supported pasted-list structure without rewriting already structured plain text. | Not checkable | [PastePipeline.cs:23](product/AntiNotepad/Editor/Pane/PastePipeline.cs:23) | Paste nested HTML lists and structured plain text into a dev copy. |
| [lab-first.md](docs/intent/lab-first.md:4) | Visible design changes receive lab review and user approval before implementation. | Not checkable | [lab-first.md:6](docs/intent/lab-first.md:6) | Trace each visible change’s lab and approval record. |
| [overlay-in-out.md](docs/intent/overlay-in-out.md:4) | Overlays enter and leave with coordinated fade and slide. | Not checkable | [MotionTokens.cs:16](product/AntiNotepad/Motion/MotionTokens.cs:16) | Open and close search and other applicable overlays. |
| [row-highlight.md](docs/intent/row-highlight.md:4) | Selection tint remains distinct beneath pointer wash. | Not checkable | [RowHighlight.cs:75](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:75) | Hover and press selected rows in lists and dropdowns. |
| [smooth-stop.md](docs/intent/smooth-stop.md:4) | Vertical scrolling glides and stops at the note’s end without carrying into another note. | Not checkable | [Motion.cs:28](product/AntiNotepad/Editor/Motion.cs:28) | Scroll a long note to both ends using the applicable scroll setting. |
| [wrap-under-text.md](docs/intent/wrap-under-text.md:4) | Wrapped bullets, numbered items, checkboxes and indented text continue under their text columns. | Not checkable | [PadView.cs:103](product/AntiNotepad/Editor/PadView.cs:103), [TextView.cs:1128](third_party/AvaloniaEdit/Rendering/TextView.cs:1128) | Wrap examples of all four forms at narrow widths. |
| [GROUND-RULES.md:3](docs/research/control-library/rules/GROUND-RULES.md:3) | Lab-only page, preview, build, replay, pinned-state, screenshot and checklist procedures; proposed axes are not approved product rules. | Not checkable — skipped for shipped-app audit | [GROUND-RULES.md:18](docs/research/control-library/rules/GROUND-RULES.md:18) | Review lab procedures when doing lab work. |
| [GROUND-RULES.md:42](docs/research/control-library/rules/GROUND-RULES.md:42) | Icons and marks are optically centered. | Not checkable | [MenuSkin.cs:205](product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs:205) | Inspect icons at 100% in light and dark themes. |
| [GROUND-RULES.md:48](docs/research/control-library/rules/GROUND-RULES.md:48) | Geometry that must align shares a coordinate space. | Not checkable | [SliderField.cs:50](product/AntiNotepad/UI/Controls/Inputs/SliderField.cs:50) | Check slider ticks, labels and thumb at both ends and intermediate values. |
| [GROUND-RULES.md:50](docs/research/control-library/rules/GROUND-RULES.md:50) | Text fields retain selection and caret behavior, legible placeholder, accent focus line and editable cursor. Later disabled-state rule supersedes the earlier colors-only wording. | Not checkable | [TextField.cs:37](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:37), [GROUND-RULES.md:78](docs/research/control-library/rules/GROUND-RULES.md:78) | Select, edit and paste text; inspect placeholder, cursor, focus and disabled state. |
| [GROUND-RULES.md:51](docs/research/control-library/rules/GROUND-RULES.md:51) | Preserve stock text-control behavior by stripping chrome through resources. | Not checkable | [FieldChrome.cs:15](product/AntiNotepad/UI/Controls/Inputs/FieldChrome.cs:15) | Exercise selection, caret, scrolling and clipboard in actual fields. |
| [GROUND-RULES.md:52](docs/research/control-library/rules/GROUND-RULES.md:52) | Dropdown face matches field treatment and retains stock mouse, keyboard and type-ahead behavior. | Not checkable | [ChoiceField.cs:51](product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs:51) | Compare faces and exercise mouse, keyboard and type-ahead. |
| [GROUND-RULES.md:53](docs/research/control-library/rules/GROUND-RULES.md:53) | Style stock list and dropdown parts; use real selectable rows. | Not checkable | [ListStyles.cs:84](product/AntiNotepad/UI/Controls/Lists/ListStyles.cs:84) | Exercise selection and hover in each shipped list. |
| [GROUND-RULES.md:54](docs/research/control-library/rules/GROUND-RULES.md:54) | Dropdown focus line, row wash and selected check animate; popup and row radii use tokens. | Not checkable | [ListRow.cs:103](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:103) | Open a dropdown, change selection and inspect focus and row transitions. |
| [GROUND-RULES.md:55](docs/research/control-library/rules/GROUND-RULES.md:55) | Popup local sizing, shadow room, no horizontal shift and eased wheel scrolling. Line 56 duplicates this rule; later disabled rule supersedes colors-only. | Not checkable | [ChoiceField.cs:181](product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs:181), [ChoiceScroll.cs:53](product/AntiNotepad/UI/Controls/Lists/ChoiceScroll.cs:53) | Open and scroll dropdowns near screen edges; inspect width and shadow. |
| [GROUND-RULES.md:57](docs/research/control-library/rules/GROUND-RULES.md:57) | Use regular Fluent system icons at intended size and shared check and chevron marks. | Not checkable | [MenuSkin.cs:210](product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs:210) | Inspect shipped icon families and sizing at 100%. |
| [GROUND-RULES.md:58](docs/research/control-library/rules/GROUND-RULES.md:58) | Menus size correctly on first open, align columns and do not reskin ancestors on submenu events. | Not checkable | [MenuSkin.cs:223](product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs:223) | Open each menu cold, then navigate nested submenus. |
| [GROUND-RULES.md:59](docs/research/control-library/rules/GROUND-RULES.md:59) | Shared tooltip uses tokenized delay, shadow room and a muted disabled explanation. | Not checkable | [Tip.cs:44](product/AntiNotepad/UI/Controls/Tooltips/Tip.cs:44), [Tip.cs:91](product/AntiNotepad/UI/Controls/Tooltips/Tip.cs:91) | Check live tips, including disabled controls, and their delay and clipping. |
| [GROUND-RULES.md:61](docs/research/control-library/rules/GROUND-RULES.md:61) | Dialogs manage scrim, focus, Escape and Tab; toasts use segmented pills, timed indicators and timing tokens. | Not checkable | [Dialog.cs:137](product/AntiNotepad/UI/Controls/Dialogs/Dialog.cs:137), [Toast.cs:75](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:75) | Exercise each shipped dialog and toast, including keyboard focus and backdrop clicks. |
| [GROUND-RULES.md:62](docs/research/control-library/rules/GROUND-RULES.md:62) | Color roles retain hue across themes; filled-button text reaches 4.5:1 with fallback. | Not checkable | [ButtonPaint.cs:13](product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs:13) | Measure applicable palette pairs and button contrast; inspect light and dark. |
| [GROUND-RULES.md:63](docs/research/control-library/rules/GROUND-RULES.md:63) | Number entry fits five digits and grows away from its anchor; marks use the shared 1.5 stroke. | Not checkable | [NumberField.cs:41](product/AntiNotepad/UI/Controls/Inputs/NumberField.cs:41), [ListRow.cs:94](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:94) | Enter five and more digits at each anchoring edge; inspect marks. |
| [GROUND-RULES.md:64](docs/research/control-library/rules/GROUND-RULES.md:64) | Icon-only and text buttons share the same button behavior and states. | Not checkable | [UiButton.cs:74](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:74) | Compare hover, press, focus and disabled states in shipped uses. |
| [GROUND-RULES.md:66](docs/research/control-library/rules/GROUND-RULES.md:66) | Settings selection combines tint and wash; column setting permits at most two columns. Disabled colors-only wording is superseded. | Not checkable | [SettingsSidebar.cs:59](product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs:59) | Check selected sidebar rows and both column settings at narrow and wide sizes. |
| [GROUND-RULES.md:67](docs/research/control-library/rules/GROUND-RULES.md:67) | Transitioned washes use color alpha to avoid bright intermediate flashes. | Not checkable | [ListStyles.cs:45](product/AntiNotepad/UI/Controls/Lists/ListStyles.cs:45) | Move pointer quickly across lists, menus, settings and toast segments in both themes. |
| [GROUND-RULES.md:68](docs/research/control-library/rules/GROUND-RULES.md:68) | Hover and press wash remains over selected tint. | Not checkable | [RowHighlight.cs:75](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:75) | Hover and press selected list and dropdown rows. |
| [GROUND-RULES.md:69](docs/research/control-library/rules/GROUND-RULES.md:69) | List rows use independent animated tint and wash layers. | Not checkable | [RowHighlight.cs:75](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:75) | Check fade trails when moving between rows. |
| [GROUND-RULES.md:70](docs/research/control-library/rules/GROUND-RULES.md:70) | Locked controls and layouts have dedicated names used upstream. | Not checkable | [ListRow.cs:1](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:1) | Compare each locked principles file with its product usage. |
| [GROUND-RULES.md:71](docs/research/control-library/rules/GROUND-RULES.md:71) | Washes fade in and out at 83 ms; appearance and movement use 167 ms. | Not checkable | [MotionTokens.cs:14](product/AntiNotepad/Motion/MotionTokens.cs:14), [MenuSkin.cs:50](product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs:50) | Inspect transitions across control families, including menus. |
| [GROUND-RULES.md:72](docs/research/control-library/rules/GROUND-RULES.md:72) | Badge colors have consistent naming and hue, meet text/mark contrast, and counts animate with optical alignment. | Not checkable | [Badge.cs:129](product/AntiNotepad/UI/Controls/Status/Badge.cs:129) | Measure palette contrast and inspect changing counts in both themes. |
| [GROUND-RULES.md:74](docs/research/control-library/rules/GROUND-RULES.md:74) | Tabs use a sliding accent bar, collapse to icons when narrow and transition pages. | Not checkable | [TabBar.cs:124](product/AntiNotepad/UI/Controls/Navigation/TabBar.cs:124) | Resize tabbed views and change pages. |
| [GROUND-RULES.md:75](docs/research/control-library/rules/GROUND-RULES.md:75) | Scrollbars retain stock Fluent appearance without group opacity. | Not checkable | [PadView.cs:83](product/AntiNotepad/Editor/PadView.cs:83) | Inspect and use scrollbars in editor and settings. |
| [GROUND-RULES.md:76](docs/research/control-library/rules/GROUND-RULES.md:76) | Horizontal overflow fades both edges only when more content exists in that direction. | Not checkable | [TabBar.cs:87](product/AntiNotepad/UI/Controls/Navigation/TabBar.cs:87) | Scroll an overflowing tab strip from start through middle to end. |
| [GROUND-RULES.md:77](docs/research/control-library/rules/GROUND-RULES.md:77) | Severity tints the whole toast; optional segments follow the spec; persistent toasts retain close. | Not checkable | [Toast.cs:54](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:54), [Toast.cs:75](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:75) | Show each severity and persistent/action configuration. |
| [GROUND-RULES.md:78](docs/research/control-library/rules/GROUND-RULES.md:78) | Disabled controls fade to 50% and respond to effective enabled state. | Not checkable | [TextField.cs:63](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:63), [TextField.cs:126](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:126) | Disable controls directly and through a parent; inspect fade and interaction. |
| [GROUND-RULES.md:79](docs/research/control-library/rules/GROUND-RULES.md:79) | Clear stock list state backgrounds so only intended tint and wash appear. | Not checkable | [ListStyles.cs:40](product/AntiNotepad/UI/Controls/Lists/ListStyles.cs:40) | Inspect selected, hovered, pressed, focused and disabled rows. |
| [GROUND-RULES.md:80](docs/research/control-library/rules/GROUND-RULES.md:80) | Focus rings fade from current opacity without flashing on exit. | Not checkable | [SliderField.cs:110](product/AntiNotepad/UI/Controls/Inputs/SliderField.cs:110) | Tab to controls, then click elsewhere; repeat with pointer-only focus. |
| [GROUND-RULES.md:81](docs/research/control-library/rules/GROUND-RULES.md:81) | Only one layer draws the hover wash when a face and cover coexist. | Not checkable | [UiButton.cs:202](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:202) | Inspect bar, chip and block hover states for doubled wash. |
| [GROUND-RULES.md:82](docs/research/control-library/rules/GROUND-RULES.md:82) | With reduced motion, progress bar and ring keep normal motion; other movement snaps. | Not checkable | [Anim.cs:38](product/AntiNotepad/Motion/Anim.cs:38), [ProgressRing.cs:120](product/AntiNotepad/UI/Controls/Status/ProgressRing.cs:120) | Enable reduced motion and exercise progress, overlays, settings, tabs and washes. |

**Failures ranked by severity:** No violation was established to the requested file-and-line standard. That is not a pass for the unchecked rules: source inspection did not establish their complete behavior, and no app or tests were run.

READY: no - the listed hand checks, speed-baseline comparison, and approval/history trace remain unverified.

---
# Run: library
The audit is **incomplete**. I did not finish reading all 67 library files or assess every search hit, so this report cannot establish release readiness.

No major problem was established in the portion reviewed.

| File | Problem | Severity | Evidence |
|---|---|---|---|
| [Lists/ListRow.cs](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:101>) | The selection checkmark has an unconditional opacity transition, so it can animate when reduced motion is enabled. | Minor | The transition is created at line 101; selection changes its opacity at [line 135](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:135>). |
| [Lists/RowHighlight.cs](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:71>) | Selection and hover brush transitions are installed without checking reduced motion. | Minor | The transitions are assigned at lines 73–80; [SetState](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:53>) changes those brushes. |

The corrected search found no explicit `new Button`, `new ToggleSwitch`, `new ComboBox`, `new ContextMenu`, or `ToolTip.SetTip` outside the excluded library and self-test folders. That is a textual search result, not a complete assessment of equivalent constructions or every requested search term. The search-results cards use pointer-driven borders and support drag reordering; I have not established that a library control is a suitable replacement.

**Missing:** the per-file rows for the remaining library files and the completed table assessing all requested search hits. No build, tests, or app launch were performed.

READY: no - complete the 67-file review and assess every requested search hit.
