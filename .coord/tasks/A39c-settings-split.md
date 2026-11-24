# A39c-settings-split: one file per Settings page behind ISettingsPage, shared controls in UI/Kit/

Item card (`docs/loop.md`). Child of umbrella `A39-modularity-audit`.

Tier: Medium (notes-folder part High) · settings-sections
State: approved
Branch: `refactor/A39c-settings-split` in `.claude/worktrees/refactor/A39c-settings-split` (cut from `refactor/A39-modularity-audit`; merges back with --no-ff; created at Approve)

## Request
User, 2026-11-24, via Master 8: split `UI/SettingsWindow.cs` (1,016 lines) and `UI/SettingsParts.cs` (698) as in the umbrella map: one file per page (Theme, UI, Editor, Feel, Shortcuts, System, About, Storage) behind an `ISettingsPage` and a registry replacing the `Sections` array; `ShortcutBindings`, `NotesFolderWorkflow`, `FocusRestore`; shared controls one file per control in `UI/Kit/`. Behavior must not change. Goal: a page is added or removed by registering one type. Done: Settings looks and behaves identically (user hand test in the dev copy), selftests and gate pass, each new class that holds a decision has a check that fails before and passes after, the `tools/size-exceptions.tsv` lines for both files removed.

## Findings
Source: Codex terra read-only audit, `.coord/reports/A39c-settings-split-audit.md` (it flagged the control-caller and storage-failure inventory as incomplete; commit step 1 closes both).
- **Kind and why:** process (refactor, no behavior change). The two files are one class in two partials, so every private field is shared; a page cannot be added without editing both.
- **Now:** static `Sections` (Theme, UI, Editor, Feel, System, Shortcuts, Storage, About) plus a separate `BuildSection` switch: two places per page (`SettingsWindow.cs:32`, `:362`). Shared state: `_p`, `_searchQuery`, static `Expanded`, `_segmentPositions`, `_controlTitle`, one `_preview` reparented between Editor and Feel, `_settings`/`_host`/`_notes`. Controls are private members only Settings uses; selftests reach `Seg`, `TextButton`, `PaletteChips`, `AccentDots`, `BuildSection` by reflection (`SelfTest/UI.cs:420`).
- **Notes folder:** the heavy logic already lives in `NotesSession`/`NotesLocation` (two saves, verify, pointer, retention). The Settings part (`SettingsWindow.cs:901-1000`) is picker, pending/error/notice state and callbacks. Keep the call order exactly. `IsSameOrNestedPath` has no caller.
- **Where / Risk:** (1) notes folder order of saves and pointer; (2) search and rebuild coupling (tags, expanders, scroll, focus); (3) lifetimes of `Expanded`, segment cache, single preview; (4) reflection strings and `Layers` setter allowances by exact type and method name; (5) gate Scope, design-exception and contract rows keyed to old paths.
- **Tier:** Medium confirmed; notes-folder step High (design review).

## Plan
- **After:** `SettingsWindow` keeps chrome, navigation, search and rebuild (about 400 lines). A `SettingsContext` owns what pages share (palette, search query, expanded set, segment cache, preview, `Set`). Each page is `UI/Settings/Pages/<Name>Page.cs` implementing `ISettingsPage` (Id, Name, Icon, Build); `SettingsPages` is the one registry replacing `Sections` and the `BuildSection` switch. Same order, same look.
- **Decided without you (item chat, 2026-11-24):** no partial classes (map rule 2), so shared state moves into `SettingsContext`. Controls: one file per control family (about 14, not 33). `IsSameOrNestedPath` moves unchanged and is flagged for later. Shortcut and focus decisions get characterization checks first; the moves themselves stay pure.
- **Commits (each builds, selftest output equal):** 1 characterization checks (focus, shortcut conflict/reset/undo, folder order and failure messages, page order). 2 pictures and icons to `UI/Kit/`. 3 stateful controls plus `SettingsContext`. 4 `ISettingsPage`, registry, About first, then one page per commit. 5 `ShortcutBindings`, `FocusRestore`. 6 `NotesFolderWorkflow` (High: design review). 7 drop both size lines, fix exception and contract rows, selftest reflection, `Layers` allowances.
- **Must not change:** page order, looks, search, scroll, focus, animation timing, notes-folder behavior, design snapshot hash.
- **Test plan:** new `SelfTest/Settings.cs`: registry lists the eight pages in order and a dummy page registers and shows; shortcut and focus decisions; notes workflow order with disposable folders. Each fails before and passes after. Hand test in the dev copy: every page, search, Editor/Feel preview, shortcut reset and undo, move a folder on a disposable path.
- **Gates:** gate (Scope, Tokens, Contract, Layers, Format), Codex review, design review for step 6, sorted-moved-lines check per move commit.
- **Expected time:** several hours of Codex runs; Build starts only after A39b is merged into the umbrella.
- **Needs from you:** Approve, then tell me when A39b is merged.

## Files
- `.coord/tasks/A39c-settings-split.md`
- `.coord/reports/A39c-settings-split-audit.md`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/Settings/ISettingsPage.cs`
- `product/AntiNotepad/UI/Settings/SettingsPages.cs`
- `product/AntiNotepad/UI/Settings/SettingsContext.cs`
- `product/AntiNotepad/UI/Settings/ShortcutBindings.cs`
- `product/AntiNotepad/UI/Settings/NotesFolderWorkflow.cs`
- `product/AntiNotepad/UI/Settings/FocusRestore.cs`
- `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs`
- `product/AntiNotepad/UI/Settings/Pages/UiPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/FeelPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/ShortcutsPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/SystemPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/AboutPage.cs`
- `product/AntiNotepad/UI/Settings/Pages/StoragePage.cs`
- `product/AntiNotepad/SelfTest/Settings.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `tools/size-exceptions.tsv`
- `tools/design-exceptions.tsv`
- `docs/design-contract.md`
- `product/AntiNotepad/UI/Kit/SettingsText.cs`
- `product/AntiNotepad/UI/Kit/SettingsCard.cs`
- `product/AntiNotepad/UI/Kit/SettingsRow.cs`
- `product/AntiNotepad/UI/Kit/SettingsExpander.cs`
- `product/AntiNotepad/UI/Kit/SettingsSearch.cs`
- `product/AntiNotepad/UI/Kit/SegmentControl.cs`
- `product/AntiNotepad/UI/Kit/SettingsToggle.cs`
- `product/AntiNotepad/UI/Kit/SettingsDropdown.cs`
- `product/AntiNotepad/UI/Kit/SettingsTextButton.cs`
- `product/AntiNotepad/UI/Kit/ReadOnlyPath.cs`
- `product/AntiNotepad/UI/Kit/SettingsTile.cs`
- `product/AntiNotepad/UI/Kit/PaletteChips.cs`
- `product/AntiNotepad/UI/Kit/AccentDots.cs`
- `product/AntiNotepad/UI/Kit/SettingsPictures.cs`
- `product/AntiNotepad/UI/Kit/SettingsIcons.cs`

## Contracts
None yet; rows only if a bug surfaces.

## Approve
User, 2026-11-24: "Approve but i want to see the exact file layout after"
