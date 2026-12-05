# A39-modularity-audit: target map (before and after)

Draft for user approval, 2026-11-24. Nothing here is built. Sources: method lists of the four monoliths (read 2026-11-24), `.coord/reports/A39-modularity-audit.md` for the Navigation and Keys partials (not re-read), `docs/decisions.md`, `.claude/rules/coding.md`.

## Principles
1. A view or window only builds controls, wires events and animates. A decision (what to save, which key wins, is a path nested) lives in a plain class with no Avalonia types, so a self-test can call it.
2. A class owns its state. No partial class shares fields across files, no static cache holds hidden state.
3. One feature, one registration point (settings page, overlay, capture handler), so switching it off touches one place.
4. A guardrail enforces each rule (layer check, size ratchet, analyzer), so a future AI edit is stopped by a check and not a doc.
5. Hot path first: `PadWindow.ShowResident` / `HideResident`, the document cache and the hotkey path change last and only against a measured baseline.

## Placement rule (user, 2026-12-04, via A39d-padview-split)
"Yes, add Parts. Lets keep that as a theme for [A39-modularity-audit]. Shared components come from UI folder. Specific ui such as things within the editor can stay in its folder but abstracted. More files is fine as long as each file as a specifc thing they're managing/controlling."
- Shared controls live in `UI/Controls`. A feature's own visible pieces sit beside it in `<Feature>/Parts/` (`UI/Settings/Parts`, `Editor/Parts`); its behavior classes in their own folder (`Editor/Pane`).
- One file per thing it manages; more files is fine. Every later A39 child follows this.
- Principles (user, 2026-12-04, via A39d-padview-split: "Establish SOLID, DRY, KISS principles basically"): each class has one job; views depend on small seams; no copied logic; no new interface unless a test or a second caller needs the seam; the simplest shape that works.

## Monolith 1: `UI/PadWindow*.cs` (one class, four partials, about 2,415 lines)
Region names (user, 2026-11-24; D1 is retired and not used): **Chrome**, **TopBar**, **LeftGroup**, **RightGroup**, **WindowControls** (beside RightGroup, not in it), **BottomBar**, **PagerBar**, **EditorArea**, **Notification**. Other D1 names stay as they are for now.
```
[LeftGroup] ______________ [RightGroup][WindowControls]     TopBar
                 EditorArea
[DeleteNote]    [PagerBar]    [NewNote]                    BottomBar
Notification (toast, save-failure prompt)
```
UI slices (folders mirror the names):
| Region | New type and path | Holds | Hot path? | Tier |
|---|---|---|---|---|
| Root window | `UI/PadWindow/PadWindow.cs` (about 400 lines) | show, hide, quit, session end, blur-hide, focus | **Yes** | High |
| Root window | `UI/PadWindow/WindowPlacement.cs`, `WindowAppearance.cs` | bounds, screens, palette, taskbar proxy | no | Medium |
| Chrome | `UI/Chrome/ChromeHost.cs` | layers, slide, sleep, fade (from `Layout.cs` 558-740) | no | Medium |
| TopBar | `UI/Chrome/TopBar/TopBar.cs`, `LeftGroup.cs`, `RightGroup.cs`, `WindowControls.cs` | SavedText; Dev badge, Slots, Search, Split, Pin, Settings; Minimize | no | Medium |
| BottomBar | `UI/Chrome/BottomBar/BottomBar.cs` (today's `PadBar`), `PagerBar.cs` | DeleteNote, NewNote; left arrow, page counter, right arrow | no | Medium |
| Buttons | `UI/Chrome/Buttons/ChromeButton.cs`, `ButtonSpec.cs`, `ChromeButtons.cs` | one base button and one table feeding the top bar and the overflow menu | no | Medium |
| Labels | `UI/Chrome/SavedText.cs`, `DevBadge.cs` | saved-label clock, branch badge | no | Low |
| Motion | `UI/Chrome/Motion/BarReveal.cs` | slide and sleep animation | no | Medium |
| EditorArea | `UI/EditorArea/EditorArea.cs`, `PaneHost.cs`, `SplitLayout.cs` | pane hosts, split divider (the editor stays in `Editor/`) | switch note | Medium |
| Notification | `UI/Notification/` : `NotificationHost.cs`, `Toast.cs`, `SaveFailurePrompt.cs` | one paradigm, later reused by Settings | no | Medium |
| Overlays | `UI/Overlays/OverlayHost.cs` with a registry | Search, Help | no | Medium |
Non-UI slices:
| Responsibility | New type and path | Tier |
|---|---|---|
| Save scheduling, timers, retry (`PadWindow.cs` 407-590) | `Model/Saving/SaveCoordinator.cs`; `SaveTiming` moves beside it | **High** |
| Navigation, new note, delete, restore, move (`Navigation.cs`) | `UI/Notes/NoteNavigator.cs` | Medium |
| Clipboard capture and OCR | `UI/Capture/ClipboardCaptureController.cs` | Medium |
| Key routing | `UI/Input/PadKeyRouter.cs` | Medium |

### Base button
One `ChromeButton` with states normal, hover, pressed, focused, disabled and toggled, and variants icon, text, count and dot. Built from a `ButtonSpec` (id, icon, tooltip, shortcut id, action, state). Every size, radius, wash alpha, duration, easing and the tooltip delay comes from `Theme/ButtonTokens`, with no literals. Replaces `Kit.IconButton` and `Kit.Plain` and the `Icons.KeepOnTop` special case. First slice; hand test of hover and press timing.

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
