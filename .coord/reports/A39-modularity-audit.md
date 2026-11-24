## Answer

1. **Windows and views hold substantial application logic.** `PadWindow` owns save scheduling and note-navigation decisions as well as window behavior. `SettingsWindow` owns shortcut conflict handling and the workflow for moving notes. `PadView` combines editor interaction with document caching, analysis coordination, timer actions and paste orchestration. These are candidates for small plain classes or presentation models; layout, focus, animation and AvaloniaEdit event handling can reasonably stay in views.

2. **Features are partly separated but are not generally plug-in-like.** Inline answers already have a setting and a conditional analysis path, but math-note mode remains separate from that switch. OCR shares the clipboard listener and window navigation code with clipboard capture. Search and Help have separate overlays, but the window constructs and routes them directly. Switching off a whole feature would often require changes at several registration, command, UI and behavior sites.

3. **The intended application-layer direction is already guarded.** The layer checks prohibit Model → UI, Editor → UI and Platform → UI references. I found an Editor file importing the UI namespace, but an import alone does not prove a compiled dependency; I did not identify a concrete Model → UI or Platform → UI dependency in this source audit. A separate portability concern is that model timers use Avalonia’s dispatcher timer. Platform classes also depend on Avalonia window types, which is understandable for desktop adapters but ties them to that framework.

4. **The strongest split candidates are `PadView` and `SettingsWindow`, followed by the `PadWindow` partials.** They have distinct reasons to change, not merely high line counts. `SettingsParts` is large but mostly shared UI construction; investigate cohesive groups before splitting it. Large self-test files merit the same job check, though their size does not itself imply a product architecture problem.

5. **First step:** choose one existing feature boundary—inline answers is a good small candidate—and document exactly what its current switch controls. Extract its analysis decision behind a small, explicitly called component, keeping the existing setting, behavior and incremental analysis intact. Test both states and measure hotkey-to-focus and editing responsiveness before and after. This is a limited first step toward switchability, not a plugin framework.

   Avalonia can support MVVM, but converting the whole app would cost substantial work in bindings, state synchronization, commands and testing, especially around two editor panes and save lifecycle. A practical target is **selective MVVM or plain presentation classes** for settings, commands and independently testable decisions, while retaining direct view code for rendering and latency-sensitive interaction. Preserve the resident-window and cached-document paths; no speed improvement or lack of regression can be established from source inspection alone.

## Evidence

Paths below are relative to `product/AntiNotepad`.

### Current structure and view logic

- `Program.cs:108`–`114` composes the application and services; `Program.cs:229`–`247` constructs the window and tray. `UI/PadWindow.cs:20` implements the window and settings-host interface. A source search for `ViewModel`, `DataContext` and `INotifyPropertyChanged` found no matches in product C# or AXAML files. This supports describing the current approach as predominantly code-driven rather than conventional MVVM.
- `UI/PadWindow.cs:415`–`512` schedules data and note saves and manages deadlines; `UI/PadWindow.cs:543`–`576` coordinates saving and document eviction. `UI/SaveTiming.cs:7` already extracts timing decisions, providing a precedent for incremental separation. Saving is data-sensitive, so any further extraction needs its own focused plan and checks.
- `UI/PadWindow.Navigation.cs:59`–`128` contains abandoned-note and navigation/new-note decisions; `:239`–`300` handles deletion, restoration and moves alongside UI coordination.
- `UI/SettingsWindow.cs:638`–`760` handles shortcut validation, ownership, reset and confirmation; `:901`–`959` coordinates folder selection, saving and move/use operations. The actual notes operations already sit behind `NotesSession` calls at `:930` and `:947`.
- `Editor/PadView.cs:212`–`280` owns document cache and binding; `:630`–`700` schedules and runs analysis; `:838`–`914` routes editor keys and timer actions; `:959`–`998` coordinates paste. In contrast, edge fades at `:329`, swipe motion at `:471`, and focus at `:628` are natural view responsibilities.
- Useful separations already exist: `Editor/MathNotes.cs:6`–`25` evaluates math-note content; `Editor/ClipboardCapturePolicy.cs:3`–`33` isolates capture decisions; `UI/PadWindow.Layout.cs:253`–`260` connects a pane to window callbacks.

### Feature coupling and switches

- `Model/Settings.cs:73`, `Model/SettingsService.cs:66` and `UI/SettingsWindow.cs:530` define, propagate and expose the inline-answer setting. `Editor/PadView.cs:678`–`683` supplies it to `Editor/NoteAnalysis.cs:78`–`79`; the analysis checks it for plain notes at `:135`, while math-note evaluation has its own path at `:156`–`159`. Therefore “Answers off” is not evidence that the entire calculator feature is disabled.
- `Editor/NoteAnalysis.cs:123`–`165` coordinates structural analysis, inline math, math-note evaluation and timers in one update. `Editor/Colorizers.cs:179`–`187` reads math results through `PadView`; `Editor/PadView.cs:708`–`715` also uses them for chips. A complete math-feature switch would need an agreed scope across these paths.
- `UI/PadWindow.cs:107` connects completion to OCR, and `:155` registers a clipboard listener. `UI/PadWindow.Navigation.cs:364`–`384` routes clipboard image/OCR and text capture, while `:406`–`431` starts OCR and reads the image. `UI/PadWindow.Keys.cs:105` adds another OCR entry point.
- `UI/PadWindow.Keys.cs:198`–`219` constructs and routes Search and Help overlays; `:310` opens Help. `UI/PadWindow.Layout.cs:161` also recognizes their types for overlay layout. These are separate classes, but the window still knows each feature.
- `Editor/PadView.cs:122` registers a math colorizer; `:848`–`876` routes list behavior from editor keys; `:914`–`950` builds context-menu actions. Individual feature removal would need to account for these registrations and entry points.

### Dependency direction and performance

- `SelfTest/Layers.cs:42`–`51` declares prohibited application-namespace directions, including Editor → UI, Model → UI and Platform → UI. This audit read the rules; it did **not** run the self-test or prove a passing build.
- `Editor/PadView.cs:25` has `using AntiNotepad.UI`; no specific referenced UI type was established from that import. `Model/Timers.cs:3` and `:29` show the model’s Avalonia dispatcher dependency. `Platform/GlobalHotkey.cs:3`, `Platform/Native.cs:4` and `Platform/TaskbarPresence.cs:6` use Avalonia controls; those framework dependencies are distinct from a dependency on the application’s UI namespace.
- `Program.cs:229`–`247` creates the resident window and tray. `UI/PadWindow.cs:177`–`193` contains the show/focus path and hotkey-to-focus logging; `Editor/PadView.cs:212`–`215` explains the document cache’s undo-history purpose. These are relevant boundaries to preserve and measure during any refactor.

### File size and jobs

Counts below are physical lines from the current source, including blank lines. The project standard treats **over 600 lines as a reason to check jobs, not an automatic split**: `.claude/rules/coding.md`, “Files: one job each.”

| File | Lines | Observed jobs or assessment |
|---|---:|---|
| `Editor/PadView.cs` | 1,075 | Cache/binding, analysis, input and paste, rendering and motion; distinct split candidates noted above. |
| `UI/SettingsWindow.cs` | 1,016 | Page construction, settings mutations, shortcut conflict handling and storage workflow. |
| `UI/PadWindow.Layout.cs` | 903 | Layout and chrome, saved labels, toast and save-failure prompt; inspect state sharing before splitting. |
| `UI/SettingsParts.cs` | 698 | Shared settings controls; large, but size alone does not establish a needed split. |
| `UI/PadWindow.cs` | 683 | Window lifecycle, show/hide, saving, resource trimming and appearance. Its partial files organize source but share the same class and state. |
| `SelfTest/UI.cs` | 1,485 | Large test file; check for independent test areas before planning a move. |
| `SelfTest/Store.cs` | 697 | Large test file; assess its test groupings separately from product code. |
| `SelfTest/Editor.cs` | 635 | Large test file; assess its test groupings separately from product code. |

## Open questions

- Does “enable or disable” mean a user-facing runtime setting, a build-time product variant, or an internal way to remove a feature? The smallest appropriate boundary depends on that choice.
- Should disabling answers affect only plain-note inline results, as the existing setting indicates, or also math notes, coloring and chips?
- Which performance baseline and representative notes should the follow-up use for hotkey-to-focus, first show, editing and memory? The source contains timing instrumentation, but this audit did not run the application.
- This was a read-only, offline source audit. No files were written, and no build, self-test or application launch was performed. The report is provided here for the item chat to record.

