# A39c-settings-split: one file per Settings page behind ISettingsPage, Settings-only parts beside it; base controls stay in UI/Controls

Item card (`docs/loop.md`). Child of umbrella `A39-modularity-audit`.

Tier: Medium (notes-folder part High) · settings-sections
State: accepted
Branch: `refactor/A39c-settings-split` in `.claude/worktrees/refactor/A39c-settings-split` (cut from `refactor/A39-modularity-audit`; merges back with --no-ff; created at Approve)

## Request
User, 2026-11-24, via Master 8: split `UI/SettingsWindow.cs` (1,016 lines) and `UI/SettingsParts.cs` (698) as in the umbrella map: one file per page (Theme, UI, Editor, Feel, Shortcuts, System, About, Storage) behind an `ISettingsPage` and a registry replacing the `Sections` array; `ShortcutBindings`, `NotesFolderWorkflow`, `FocusRestore`; shared controls one file per control in `UI/Kit/`. Behavior must not change. Goal: a page is added or removed by registering one type. Done: Settings looks and behaves identically (user hand test in the dev copy), selftests and gate pass, each new class that holds a decision has a check that fails before and passes after, the `tools/size-exceptions.tsv` lines for both files removed.
Re-plan (2026-12-04): umbrella rebased onto dev `ed42b3b0` with A40-ui-library merged (Kit retired, base controls in `UI/Controls/`). First approval (2026-11-24, "Approve but i want to see the exact file layout after") covered the old plan only.

## Findings
Source: own scout 2026-12-04 on umbrella tip `feb5c2db`; first Codex audit `.coord/reports/A39c-settings-split-audit.md` still holds for shortcut, focus and notes-folder logic.
- **Kind and why:** process (refactor, no behavior change). Settings is still one partial class over three files, so every field is shared and a page needs edits in two places.
- **Now:** `SettingsWindow.cs` 1,243 lines (size line 8), `SettingsWindow.Parts.cs` 359, `SettingsWindow.Experimental.cs` 53, `SettingsEntry.cs` 25. Nine pages: static `Sections` (`SettingsWindow.cs:38`) plus a `BuildSection` switch (`:427`). New since the first plan: Experimental page, `LayoutMorph`/`LookFade` rebuild motion, `SettingsEntry` records collected before controls are built.
- **Base controls already moved by A40:** `UI/Controls/Settings/` holds sidebar, item, sub-item, group, expander, tile, header, columns; `UI/Controls/Toggles` segmented and toggle; `Lists/ChoiceField`; `Inputs/TextField`. What is left in `Parts.cs`: thin wrappers (`Choices`, `Dropdown`, `ReadOnlyPath`, `Tile`, `Heading`, `Group`), segment-position helpers, theme pickers (`PaletteChips`, `AccentDots`), drawn pictures and icons.
- **Where / Risk:** (1) notes-folder call order (`:1128-1216`; heavy logic in `NotesSession`); (2) rebuild coupling: search, morph, look fade, focus, scroll; (3) lifetimes of static `_section` and `Expanded`, segment cache, single preview; (4) `Layers` setter allowance names `SettingsWindow` methods `ThemePage`..`ExperimentalPage` (`SelfTest/Layers.cs:182`); UI and Design selftests reflect `RebuildWithFocus` and others; (5) `design-exceptions.tsv` rows keyed to `Parts.cs` and `SettingsWindow.cs`.
- **Neighbors:** A43-theme-settings-revamp rebuilds palettes and accents after this item; the Theme page moves as is.
- **Tier:** Medium; notes-folder step High (design review).

## Plan
- **After:** `SettingsWindow` keeps window, sidebar, search, rebuild, morph and focus wiring (about 450 lines). `SettingsContext` owns shared state and the entry builders. Each page implements `ISettingsPage` (Id, Name, Icon, Build); `SettingsPages` is the one registry. Base controls stay in `UI/Controls/`; nothing new goes there.
- **Layout after:**
```
UI/SettingsWindow.cs            window, sidebar, search, rebuild, morph, focus wiring
UI/SettingsEntry.cs             unchanged
UI/Settings/ISettingsPage.cs    SettingsPages.cs    SettingsContext.cs
UI/Settings/ShortcutBindings.cs FocusRestore.cs     NotesFolderWorkflow.cs
UI/Settings/Pages/              Theme Ui Editor Feel System Shortcuts Storage About Experimental (Page.cs each)
UI/Settings/Parts/ThemePickers.cs     PaletteChips, AccentDots
UI/Settings/Parts/SettingsPictures.cs CaretPicture, MaterialPicture, PatternSwatch, ScreenPicture
UI/Settings/Parts/SettingsIcons.cs    Fl, Drawn, DrawnIcon, Mode/Scale/Toolbar/Indent/Cursor icons
removed: UI/SettingsWindow.Parts.cs, UI/SettingsWindow.Experimental.cs, size line 8
```
- **Decided without you (item chat, 2026-12-04):** groups stay inside page files; registry order is today's sidebar order; `IsSameOrNestedPath` moves unchanged; own scout instead of a second Codex audit.
- **Commits (each builds, selftest output equal):** 1 characterization checks (focus, shortcut conflict/reset/undo, folder order, registry order). 2 Parts files. 3 `SettingsContext`. 4 `ISettingsPage` and registry, About first, then one page per commit. 5 `ShortcutBindings`, `FocusRestore`. 6 `NotesFolderWorkflow` (design review). 7 size line, design-exception rows, `Layers` allowance, reflection names.
- **Must not change:** page order, looks, search, morph and fade, scroll, focus, timing, notes-folder behavior, design snapshot hash.
- **Test plan:** new `SelfTest/Settings.cs`: nine pages in order, a dummy page registers and shows, shortcut and focus decisions, notes order with disposable folders; each fails before, passes after. Hand test in the dev copy: every page, search, Editor/Feel preview, shortcut reset and undo, Experimental toggle, folder move on a disposable path.
- **Gates:** gate (Scope, Tokens, Contract, Layers, Format), Codex review, design review for commit 6.
- **Needs from you:** Approve, and Codex model and effort at Build.

## Files
- `.coord/tasks/A39c-settings-split.md`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Parts.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/Settings/ISettingsPage.cs`
- `product/AntiNotepad/UI/Settings/SettingsPages.cs`
- `product/AntiNotepad/UI/Settings/SettingsContext.cs`
- `product/AntiNotepad/Model/Shortcuts/ShortcutBindings.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.cs`
- `product/AntiNotepad/UI/Settings/SettingsEntry.cs`
- `product/AntiNotepad/UI/SettingsEntry.cs`
- `product/AntiNotepad/UI/Settings/FocusRestore.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.Shortcuts.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.Notes.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.Search.cs`
- `product/AntiNotepad/Model/Notes/NotesFolderWorkflow.cs`
- `product/AntiNotepad/UI/Settings/NotesFolderPort.cs`
- `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs`
- `product/AntiNotepad/UI/Settings/Pages/UiPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/FeelPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/SystemPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/ShortcutsPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/StoragePage.cs`
- `product/AntiNotepad/UI/Settings/Pages/AboutPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/ExperimentalPage.cs`
- `product/AntiNotepad/UI/Settings/Parts/ThemePickers.cs`
- `product/AntiNotepad/UI/Settings/Parts/SettingsPictures.cs`
- `product/AntiNotepad/UI/Settings/Parts/SettingsIcons.cs`
- `product/AntiNotepad/SelfTest/Settings.Pages.cs`
- `product/AntiNotepad/SelfTest/Shortcuts.cs`
- `product/AntiNotepad/SelfTest/Notes.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `tools/size-exceptions.tsv`
- `tools/design-exceptions.tsv`
- `docs/design-contract.md`
- `docs/speed-baseline.md`
- `.coord/reports/A39c-settings-split-b3d.md`
- `.coord/tasks/A39c-settings-split-b3d.md`
- `.coord/reports/A39c-settings-split-b4.md`
- `.coord/tasks/A39c-settings-split-b4.md`
- `.coord/reports/A39c-settings-split-b5.md`
- `.coord/tasks/A39c-settings-split-b5.md`
- `.coord/reports/A39c-settings-split-b6.md`
- `.coord/tasks/A39c-settings-split-b6.md`
- `.coord/reports/A39c-settings-split-b3c.md`
- `.coord/tasks/A39c-settings-split-b3c.md`
- `.coord/reports/A39c-settings-split-b3b.md`
- `.coord/tasks/A39c-settings-split-b3b.md`
- `.coord/reports/A39c-settings-split-b3a.md`
- `.coord/tasks/A39c-settings-split-b3a.md`
- `product/AntiNotepad/UI/Shortcuts.cs`
- `product/AntiNotepad/UI/PadMenu.cs`
- `product/AntiNotepad/UI/MotionPreview.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs`
- `product/AntiNotepad/UI/Settings/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Motion.Teardown.cs`
- `docs/architecture.md`
- `docs/feature-register.md`
- `.coord/reports/A39c-settings-split-b1.md`
- `.coord/reports/A39c-settings-split-b2.md`
- `.coord/tasks/A39c-settings-split-b1.md`
- `.coord/tasks/A39c-settings-split-b2.md`

## Plan change r2b (user, 2026-12-04)
User: "So i dont want to mix settings logic in UI... UI should be about the actual look and feel". So decisions move out of `UI/`:
- `Model/Shortcuts/ShortcutBindings.cs` (clash, reset, undo) and `Model/Notes/NotesFolderWorkflow.cs` (choose, move, use folder: steps, checks, messages); no Avalonia (Layers rule). Picker and confirm dialog stay in the pages.
- `UI/Settings/` holds the window too: `SettingsWindow.cs` and `SettingsEntry.cs` move in; `FocusRestore.cs` stays UI (focus is feel).
- Out of scope, later item: `ShortcutMap` (in `UI/Shortcuts.cs`) to `Model/`.
Files added: `product/AntiNotepad/Model/Shortcuts/ShortcutBindings.cs`, `product/AntiNotepad/Model/Notes/NotesFolderWorkflow.cs`, `product/AntiNotepad/UI/Settings/SettingsWindow.cs`, `product/AntiNotepad/UI/Settings/SettingsEntry.cs`, `product/AntiNotepad/UI/SettingsEntry.cs`. Files dropped: `product/AntiNotepad/UI/Settings/ShortcutBindings.cs`, `product/AntiNotepad/UI/Settings/NotesFolderWorkflow.cs`.

## Target tree (user asked, 2026-12-04; supersedes the layout blocks above)
```
Model/Shortcuts/ShortcutBindings.cs      new, no Avalonia
Model/Notes/NotesFolderWorkflow.cs       new, no Avalonia
UI/Settings/SettingsWindow.cs            moved from UI/, slimmed
UI/Settings/SettingsEntry.cs             moved from UI/, unchanged
UI/Settings/ISettingsPage.cs  SettingsPages.cs  SettingsContext.cs  FocusRestore.cs
UI/Settings/Pages/{Theme,Ui,Editor,Feel,System,Shortcuts,Storage,About,Experimental}Page.cs
UI/Settings/Parts/ThemePickers.cs  SettingsPictures.cs  SettingsIcons.cs
SelfTest/Settings.Pages.cs  SelfTest/Shortcuts.cs  (new); SelfTest/Notes.cs (extended)
deleted: UI/SettingsWindow.cs  UI/SettingsWindow.Parts.cs  UI/SettingsWindow.Experimental.cs  UI/SettingsEntry.cs
later items: NotesSession.cs to Model/Notes/; logic half of UI/Shortcuts.cs to Model/Shortcuts/
```
Files added: `product/AntiNotepad/SelfTest/Settings.Pages.cs`, `product/AntiNotepad/SelfTest/Shortcuts.cs`, `product/AntiNotepad/SelfTest/Notes.cs`. Dropped: `product/AntiNotepad/SelfTest/Settings.cs`.

Tree approved: user, 2026-12-04: "Tree OK".
Build note (item chat, 2026-12-04): `SettingsContext` starts as a thin front over the window (state stays on the window, entangled with search, morph and focus); ownership moves later only if the window stays over the size limit after 3b.

## Contracts
None yet; rows only if a bug surfaces.

## Approve
User, 2026-12-04: "approving A39c's revised plan." (r2). Earlier, 2026-11-24, old plan: "Approve but i want to see the exact file layout after".

## Plan change r2c (2026-12-04, item chat)
Window was 753 lines after b5. To reach 600 without moving window state into `SettingsContext` (the b3a entanglement), b6 moves the shortcut and notes adapters (and search if needed) into partial files `SettingsWindow.Shortcuts.cs`, `.Notes.cs`, `.Search.cs`, the same way `SettingsWindow.Parts.cs` already splits. They hold UI wiring only; decisions stay in `Model/`. b6 also takes the b5 design-review nits, header/using order, and the doc paths.

## Check
- Verdict: accepted.

2026-12-04: build b1-b6 committed; offline gate PASS (no Size warning); design hash unchanged. Claude design review of the notes-folder step: ACCEPT WITH NITS, nits fixed in b6. Codex review skipped on the user's word ("Skip Codex review", 2026-12-04). Open nit: the pure Cancel check no longer asserts Cancel keeps a success message (b6 rewrote it).

## Hand test
2026-12-04: user, Green dev copy, all eight checks: "All passed". Accepted.
