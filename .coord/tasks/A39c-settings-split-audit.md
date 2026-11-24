# A39c-settings-split-audit: findings for A39c-settings-split

Role: terra, read-only. Product `product/AntiNotepad`. You run in the umbrella worktree (branch `refactor/A39-modularity-audit`): never switch, merge, commit, or write any file. Never launch or kill AntiNotepad.
Read `AGENTS.md`, `.claude/rules/coding.md`, the item card `.coord/tasks/A39c-settings-split.md`, and `.coord/tasks/A39-modularity-audit-target-map.md` section "Monolith 3". Then read `UI/SettingsWindow.cs`, `UI/SettingsParts.cs`, `UI/ISettingsHost.cs`, `UI/Kit.cs` and every caller/selftest that touches them (grep `SettingsWindow`, `SettingsParts`, `ISettingsHost`, `Sections`).

## Answer these
1. **Now**: list every member of `SettingsWindow` and `SettingsParts` with line range, kind (page builder, shared control, decision logic, window chrome, focus, animation) and the state it reads or writes (fields, statics, caches). Say how `Sections` is defined, how a page is built and rebuilt, how search/nav/scroll position are kept.
2. **Pages**: for each of Theme, UI, Editor, Feel, Shortcuts, System, About, Storage: line range, the controls and settings it uses, what private state of `SettingsWindow` it touches (this decides what `ISettingsPage` must pass in). Name any page that cannot be moved without a shared field.
3. **Decisions**: the code that decides things without Avalonia: shortcut conflict/reset/undo (~638-726), notes folder choose/move/use/path checks (~901-1000), focus restore (~200-240). For each: inputs, outputs, side effects (disk, Store, timers), and whether a pure class can own it. For the notes folder: the exact order of disk and Store operations and every failure path.
4. **Shared controls**: each control in `SettingsParts.cs`, its callers, and whether other files (outside Settings) use it; static state or caches.
5. **Existing checks**: which selftests cover Settings today (file:line) and what they would miss after a split; the `tools/size-exceptions.tsv`, layer rules (`SelfTest/Layers.cs`), `tools/check-design-*.ps1` and gate Scope inputs that a move touches (including any design-contract or token table that names these files).
6. **Risk**: ordered; which gate catches each. Anything that reads file paths or type names by string (reflection, docs, selftest source scans).
7. **Proposed commit sequence**: pure-move steps that each build, smallest first; which new classes need a before/after check and what it asserts. Open scope questions.

## Final message: the report
Short, sections 1-7, each claim with file:line. End with `READY: yes` or `READY: no - <what is missing>`.
