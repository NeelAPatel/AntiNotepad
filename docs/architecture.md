# Architecture

What each area of `product/AntiNotepad` is today and where it is going. Short on purpose; the loop and rules live in `docs/loop.md` and `AGENTS.md`. Features and their owners: `docs/feature-register.md`. Speed rule: `docs/speed-baseline.md`.

## Principle
Show and hide speed is the app's top priority. Anything on the show/hide path changes last and only against the baseline.

## Areas today
| Folder | Job | Must not use |
|---|---|---|
| `Model/` | Notes, `Store` (save queue, search), `Settings`, `SettingsService`, modes, timers, welcome text, `Model/Shortcuts/` and `Model/Notes/` workflows | UI, Editor, Platform |
| `Calc/` | Math lines: `Calculator.cs` plus Lexer, Parser, Units, Dates, Values parts | UI, Editor |
| `Editor/` | `PadView` setup and facade; `Pane/` behavior controllers; `Parts/` visible editor parts; colorizers and renderers | Platform, raw Win32 types |
| `UI/` | `PadWindow` (partials: Layout, Bar, Keys, Navigation, TopBlur), `UI/Settings/` (window, pages, parts, and `SettingsPages` registry), menus, help, search overlay, `UI/Controls/` library (Buttons, Toggles, Inputs, Lists, Menus, Settings, Status, Dialogs, Navigation, Tooltips, Text, Styles) | raw Win32 types |
| `Platform/` | Win32 and OS: global hotkey, tray, taskbar, OCR, single instance, session end, notes location | UI |
| `Theme/`, `Motion/` | Design tokens, palettes, animation | none |
| `SelfTest/` | `--selftest` checks by area, including layer rules (`SelfTest/Layers.cs`) | n/a |
The separate `product/AntiNotepad.Tests/` project uses Avalonia.Headless and xUnit to exercise input journeys on the real pad; it is not shipped with the app. The gate runs it alongside `--selftest`.

Entry: `Program.cs` (arguments, single instance, notes session, app start), `NotesSession.cs`, `RuntimeLog.cs`.

## Show and hide path (the hot path)
1. `Platform/GlobalHotkey.cs` gets `WM_HOTKEY` and stamps the time (`WndProc`).
2. `UI/PadWindow.cs` `ToggleResident` decides show or hide.
3. `ShowResident`: place, `Show`, `Activate`, `FocusActive`, refresh the saved label. A dispatcher post confirms focus and writes the `hotkey-to-focus` log line.
4. `HideResident`: close overlays, `SaveImmediately`, `Hide`, restart the trim timer.
5. On a hidden start, `Prewarm` shows the window invisibly once so the first press is as fast as the rest.
6. The document cache in `Editor/PadView.cs` (`DocumentFor`, `Evict`) keeps parsed notes warm across hides.

## Save path
Edit in `PadView`, then `PadWindow` schedules a save with the pure timing rules in `UI/SaveTiming.cs` (`_saveTimer`, `SaveTimerTick`, `SaveImmediately`), then `Store.QueueSave` hands a snapshot to one background writer (`ProcessSaveQueueAsync`), which writes each file atomically (`Atomic`: temp file, then replace, optional `.bak`). Failed writes share `Model/SaveRetry` backoff and a single warning until a write succeeds. `UI/PadWindow.Save.cs` orders completed results and checks visibility when a write finishes; shared batches keep their warning requests. Quit and session end call `Store.Save` and wait.

## Where it is going (umbrella A39-modularity-audit)
No full MVVM migration. The aim is smaller files with one job each, decisions in plain classes the selftests can call, and one registration point per feature so it can be switched off in one place.
- `PadWindow` splits into Chrome (top bar, bottom bar, buttons), editor area, notifications, overlays, with save scheduling and navigation moving out into plain classes.
- `PadView` splits by job, and the static document cache becomes an owned instance.
- Settings becomes one file per page behind a registry.
- Tests gain named checks and per-area files.
Order: guardrails and baseline first, Settings, then the editor and window, save path and cache last. The full target map is `.coord/tasks/A39-modularity-audit-target-map.md` on the umbrella branch.

## Today: add or remove a feature
1. Add a setting property in `Model/Settings.cs` (off by default only if it changes startup).
2. Read it where the feature runs; guard the feature, not the whole file.
3. Add its Settings row in the relevant `UI/Settings/Pages/` page file. For a new page, implement one `ISettingsPage` and register it in `SettingsPages`.
4. Add a `--selftest` check in `SelfTest/` for the on and off cases.
5. Add its row to `docs/feature-register.md`.
Design values go in `Theme/` or `Motion/` tokens (`.claude/rules/coding.md`).

## Size watch
Files over 600 lines are listed in `tools/size-exceptions.tsv` and may only shrink.
