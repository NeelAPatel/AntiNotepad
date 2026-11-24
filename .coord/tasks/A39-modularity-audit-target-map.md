# A39-modularity-audit: target map (before and after)

Draft for user approval, 2026-11-24. Nothing here is built. Sources: method lists of the four monoliths (read 2026-11-24), `.coord/reports/A39-modularity-audit.md` for the Navigation and Keys partials (not re-read), `docs/decisions.md`, `.claude/rules/coding.md`.

## Principles
1. A view or window only builds controls, wires events and animates. A decision (what to save, which key wins, is a path nested) lives in a plain class with no Avalonia types, so a self-test can call it.
2. A class owns its state. No partial class shares fields across files, no static cache holds hidden state.
3. One feature, one registration point (settings page, overlay, capture handler), so switching it off touches one place.
4. A guardrail enforces each rule (layer check, size ratchet, analyzer), so a future AI edit is stopped by a check and not a doc.
5. Hot path first: `PadWindow.ShowResident` / `HideResident`, the document cache and the hotkey path change last and only against a measured baseline.

## Monolith 1: `UI/PadWindow*.cs` (one class, four partials, about 2,415 lines)
| Responsibility now (where) | New type and path | Takes this state | Hot path? | Tier |
|---|---|---|---|---|
| Show, hide, quit, session end, blur-hide (`PadWindow.cs` 163-340, 387-405) | stays `UI/PadWindow.cs` (about 400 lines) | window lifecycle only | **Yes** | High |
| Save scheduling, timers, queue, failure retry (`PadWindow.cs` 407-590) | `Model/Saving/SaveCoordinator.cs`; `UI/SaveTiming.cs` moves beside it | per-note timing states, save timer, generation counters | edits | **High** |
| Chrome: bars, slide, sleep, pager (`Layout.cs` 558-740) | `UI/Chrome/BarsController.cs` | bar reveal and sleep state | no | Medium |
| Toast and save-failure prompt (`Layout.cs` 741-900) | `UI/Chrome/ToastPresenter.cs`, `SaveFailurePrompt.cs` | toast timer, prompt focus state | no | Medium |
| Saved label clock (`Layout.cs` 359-440) | `UI/Chrome/SavedLabel.cs` | label text, refresh timer | no | Low |
| Dev badge (`Layout.cs` 452-545) | `UI/Chrome/DevBadge.cs` | none | no | Low |
| Navigation, new note, delete, restore, move (`Navigation.cs` 59-300) | `UI/Notes/NoteNavigator.cs` (decisions) | pending-note rules | switch note | Medium |
| Clipboard capture and OCR routing (`Navigation.cs` 364-431, `Keys.cs` 105) | `UI/Capture/ClipboardCaptureController.cs` (uses `ClipboardCapturePolicy`) | listener, OCR run state | no | Medium |
| Search and Help overlays (`Keys.cs` 198-219, `Layout.cs` 160) | `UI/Overlays/OverlayHost.cs` with a registry | open overlay, layout | no | Medium |
| Key routing (`Keys.cs`) | `UI/Input/PadKeyRouter.cs`, a command table | none | key path | Medium |
| Taskbar proxy (`PadWindow.cs` 362-386) | `Platform/TaskbarPresence` adapter | proxy window | no | Medium |
| Pane layout (`Layout.cs` 91-310) | `UI/PadWindow.Layout.cs` shrinks to `BuildLayout` | pane hosts | no | Low |

## Monolith 2: `Editor/PadView.cs` (1,075 lines)
| Responsibility now (where) | New type and path | Takes this state | Hot path? | Tier |
|---|---|---|---|---|
| Static document cache `DocumentFor`, `Forget`, `Evict` (212-280) | `Editor/DocumentCache.cs`, an **owned instance**, no static | cached documents, undo history | **Yes** | **High** |
| Edge fade (329-436) | `Editor/EdgeFade.cs` | fade masks | no | Low |
| Swipe and note motion (461-627) | `Editor/NoteMotion.cs` (next to `Motion.cs`) | swipe start, spring handles | switch note | Medium |
| Analysis scheduling (630-735) | `Editor/AnalysisScheduler.cs` | pending timer, last analysis | typing | Medium |
| Pointer, links, glyph and URL hit tests (736-831) | `Editor/LinkHitTesting.cs` (pure functions) | none | no | Low |
| Key actions, checkbox, timers, folds (832-915, 1008-1062) | `Editor/PadKeyActions.cs`, `Editor/Folding.cs` | fold state | typing | Medium |
| Context menu (914-958) | `Editor/PadContextMenu.cs` | none | no | Low |
| Paste (959-1007) | `Editor/PastePipeline.cs` | none | no | Medium |
| Construction, `Bind`, look, focus | stays `Editor/PadView.cs` (about 300 lines) | the editor control | **Yes** | High |

## Monolith 3: `UI/SettingsWindow.cs` (1,016) and `UI/SettingsParts.cs` (698)
| Responsibility now (where) | New type and path | Tier |
|---|---|---|
| Pages: Theme, UI, Editor, Feel, Shortcuts, System, About, Storage (414-900) | `UI/Settings/Pages/<Name>Page.cs`, one per page, behind an `ISettingsPage` and a registry that replaces the `Sections` array | Low |
| Shortcut conflicts and reset/undo (638-726) | `UI/Settings/ShortcutBindings.cs`, pure | Medium |
| Notes folder choose, move, use, path checks (901-1000) | `UI/Settings/NotesFolderWorkflow.cs` | **High** (notes folder) |
| Focus restore across rebuilds (200-240) | `UI/Settings/FocusRestore.cs` | Low |
| Shared controls (`SettingsParts.cs`) | `UI/Kit/`, one file per control | Low |

## Monolith 4: tests (`SelfTest/UI.cs` 1,485 lines, `Store.cs`, `Editor.cs`, `Layers.cs`)
| Today | Target | Needs a rule change? |
|---|---|---|
| A hand-written `Check(bool, string)` run from one `Run()` inside the app EXE; 223 calls | named tests in a registry, `--selftest <filter>`, one result line per test with timing, a machine-readable report | No (still `--selftest`) |
| Large files by area | one file per feature area, each at most 400 lines | No |
| No unit tests for pure decisions | each extracted class gets tests that fail before and pass after | No |
| Optional: a separate test project for pure classes | An MSTest project | **Yes**: decision 10 and "first-party only" |

## Guardrails and CI/CD (tooling, for Loop Hub 5)
| Today | Target |
|---|---|
| `gate.yml` runs only by hand | gate on every push and pull request to `dev` and `main`, plus the weekly full check |
| `.editorconfig` only; no `Directory.Build.props`; no analyzers | `Directory.Build.props`: warnings as errors for product code, built-in .NET analyzers |
| Layer rules forbid Model, Editor, Platform to UI | add: Model must not use Avalonia (`Model/Timers.cs` does today); one registration point per feature |
| `tools/size-exceptions.tsv` lists 8 oversize files | each split deletes its line; the list may only shrink |
| Docs describe the loop | `docs/architecture.md` (this map, final form) and a "how to diagnose a bug" section in `CONTRIBUTING.md` |

## Rules this reopens (user's call)
- `.claude/rules/coding.md`: "applies on touch, no whole-codebase pass" and splits as Low-tier `pure-move`.
- Decision 10 only if the separate test project is chosen.

## Order
1. Guardrails and CI (Loop Hub 5), speed baseline, architecture doc.
2. Settings (off the hot path).
3. `PadView`, then `PadWindow` chrome, navigation, capture, overlays.
4. Save extraction and the document cache last (High, hot path).
