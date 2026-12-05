# A39-modularity-audit: umbrella for the codebase foundation (modularity, legibility, switchable features)

Tier: Medium (umbrella; each code child sets its own, save work is High) · docs-tools umbrella
State: accepted
Branch: refactor/A39-modularity-audit (umbrella; children branch from it and merge back into it)

## Request
User, 2026-11-24: "Have codex Terra Medium audit our app's modularity. Ideally we would be following the MVVM format and keeping things modular and lean so features can be enabled and disabled easily."
Then: "the app is very complex now with many features. and overall its fragile. I want to fix up its foundation so ai models can start editing it easily and outside contributors can diagnose codebase to update as well."
Goal: a sturdier foundation (map, feature register, plain decision classes, smaller files, feature switches) with no show/hide speed regression. No full MVVM migration.

## Findings
Source: Codex terra read-only audit, `.coord/reports/A39-modularity-audit.md`.
- No view models or bindings anywhere; UI is ~11,800 lines of code-built views. Full MVVM is a rewrite: rejected. Plain presentation classes plus (optionally) a bound Settings window.
- Logic in views: `PadWindow` (save scheduling, navigation), `SettingsWindow` (shortcut conflicts, notes-folder move), `PadView` (cache, analysis, paste).
- Tangles: inline answers switch skips math notes; OCR shares clipboard code; window builds Search/Help directly.
- Layer rules (`SelfTest/Layers.cs`) forbid Model/Editor/Platform to UI; Codex did not run them. Check at step 1.
- Big files: `PadView.cs` 1075, `SettingsWindow.cs` 1016, `PadWindow.Layout.cs` 903, `PadWindow.cs` 683.

## Plan
Umbrella branch `refactor/A39-modularity-audit`. Each child is `A39<letter>-<slug>`, branches from the umbrella, merges back into it with `--no-ff`; the umbrella merges to dev by the director (`/merge-task`). Code children get their own Findings, Plan and Approve. At most 8 children; split the idea if more.
- A39a-architecture-map: docs only: folders, show/hide path, save path, how to add or remove a feature; also a speed baseline script (hotkey-to-focus log lines, `PadWindow.cs:177`) and a baseline capture on dev; recheck the layer rules.
- A39b-feature-register: docs only: each feature, files, setting, what "off" means.
- A39c.. extract decisions, safest first: shortcut conflicts (Settings), then navigation, then save last (High tier, design review, hand test).
- A39d.. split `SettingsWindow`, then `PadView` by job, after the extractions.
- A39e.. feature switches, inline answers first, then OCR; visible Settings changes are lab-first.
Rule override (loop.md "Rule overrides"): umbrella merge variant, children merge into the umbrella branch; named to the user 2026-11-24, logged in `.coord/lessons.md`.
Cap: approve cap stays 3; one child at a time; never `-Cap`.

## Placement rule (user, 2026-12-04, via A39d-padview-split)
"Yes, add Parts. Lets keep that as a theme for [A39-modularity-audit]. Shared components come from UI folder. Specific ui such as things within the editor can stay in its folder but abstracted. More files is fine as long as each file as a specifc thing they're managing/controlling."
- Shared controls live in `UI/Controls`. A feature's own visible pieces sit beside it in `<Feature>/Parts/` (`UI/Settings/Parts`, `Editor/Parts`); its behavior classes in their own folder (`Editor/Pane`).
- One file per thing it manages; more files is fine. Every later A39 child follows this.
- Principles (user, 2026-12-04, via A39d-padview-split: "Establish SOLID, DRY, KISS principles basically"): each class has one job; views depend on small seams; no copied logic; no new interface unless a test or a second caller needs the seam; the simplest shape that works.

## Era 0 overlap
Era 0 already ran an "A39-A44 modularity reorg" (release 0.6.0 r7, 2026-10-28; git `f4b8aeeb`, `5fdd4e16`, `1e892883`; old STATUS in tag `archive/full-history-2026-10-29`). Its items are named "Era 0 ..." here and do not count for current-era labels (user). Its code is in the product today. Era 0 A38-mvvm-audit reached the same verdict as this umbrella: no MVVM, targeted refactors. Read 2026-12-01 from git and dev.

**Already delivered (Era 0, in the code today):**
- Era 0 A39-motion-out-of-ui: Editor no longer depends on UI (`Anim` to `Motion/`, `ChromeTokens` to `Theme/`); IL-based `LAYERS` selftest (`SelfTest/Layers.cs`), later grown by A41-A44 rows.
- Era 0 A40-settings-change-event: `Model/SettingsService.cs` (278 lines) with one `Changed` event; `UI/ISettingsHost.cs`.
- Era 0 A41-padwindow-split, cut to two small items: Era 0 A41a-hotkeys (`Platform/HotkeyRegistrar.cs`, 136 lines) and Era 0 A41b-clipboard-policy (`Editor/ClipboardCapturePolicy.cs`, 35). Save scheduler, navigation core, taskbar, blur and OCR were skipped on purpose; `PadWindow*.cs` is still 2,857 lines.
- Era 0 A42-padview-commands, stopped at its gate: Era 0 A42a-math-notes (`Editor/MathNotes.cs`, `ListEditing.cs`) and Era 0 A42b-note-analysis-file (`Editor/NoteAnalysis.cs`, 272). A42c and A42d not started; `PadView.cs` is still 1,075 lines.
- Era 0 A43-app-context: `RuntimeLog.cs`, `NotesSession.cs`, `Platform/NotesLocation.cs`, `INotesLocation`, `Program.` tokens outside Program.cs 0.
- Era 0 A44-platform-seam: `Platform/DesktopPlatform.cs`, P/Invoke externs nested in private `Win32` holders, `tools/check-platform-seam.ps1`, `PLATFORM` and `LAYERS` rules (about 100 rows).

**Current goals against it:**
| Goal | Status | Why |
|---|---|---|
| Layer rules (Model/Editor/Platform not UI) | done in Era 0 | Only "Model must not use Avalonia" is new (`Model/Timers.cs`). |
| Platform seam | done in Era 0 | Nothing to redo. |
| Architecture map, feature register, speed baseline | valid, delivered by A39b-speed-baseline-arch-doc | Era 0 had none; none overlaps. |
| ChromeButton and Chrome buttons | valid, delivered by A39a-chrome-button | New, no Era 0 overlap. |
| Save and navigation extraction (PadWindow) | valid, unchanged | Era 0 skipped both. Save timing alone was done later by A21b-save-scheduler-extract (current era); timers, queue and retry stay in `PadWindow`. |
| PadWindow region split | valid, unchanged | Only hotkeys and clipboard policy left it. |
| A39c-settings-split | valid, shrunk a little | Change event and `ISettingsHost` exist; shortcut and notes-folder logic still sit in `SettingsWindow`. `NotesSession` already holds the heavy folder logic, as the A39c card says. |
| A39d-padview-split | valid, shrunk | `NoteAnalysis`, `MathNotes`, `ListEditing` are already out; do not re-extract them. Still to do: `DocumentCache`, EdgeFade, NoteMotion, scheduler, links, keys, folding, menu, paste. |
| Feature switches | valid, unchanged | No Era 0 work. |

## Children
- `A39a-chrome-button`: one ChromeButton with states, variants and tokens (in umbrella 2026-11-24)
- `A39b-speed-baseline-arch-doc`: speed baseline, architecture doc, feature register (reached dev with the A40-ui-library merge)
- `A39c-settings-split`: Settings one file per page behind ISettingsPage (in umbrella 2026-12-04)
- `A39d-padview-split`: PadView split into Editor/Pane and Editor/Parts, owned DocumentCache (in umbrella 2026-12-05)
- Not started, left as later ideas (user, 2026-12-05, "land now rest later"): PadWindow split by region; save and navigation extraction; feature switches; test restructure.

## Files
- `.coord/tasks/A39-modularity-audit.md`
- `.coord/reports/A39-modularity-audit.md`
- Files changed by the children (each owned by its child card):
  - `product/AntiNotepad/Editor/ChevronGutter.cs`
  - `product/AntiNotepad/UI/SettingsEntry.cs`
  - `.coord/reports/A39c-settings-split-b1.md`
  - `.coord/reports/A39c-settings-split-b2.md`
  - `.coord/reports/A39c-settings-split-b3a.md`
  - `.coord/reports/A39c-settings-split-b3b.md`
  - `.coord/reports/A39c-settings-split-b3c.md`
  - `.coord/reports/A39c-settings-split-b3d.md`
  - `.coord/reports/A39c-settings-split-b4.md`
  - `.coord/reports/A39c-settings-split-b5.md`
  - `.coord/reports/A39c-settings-split-b6.md`
  - `.coord/reports/A39d-padview-split-audit.md`
  - `.coord/reports/A39d-padview-split-b1-r2.md`
  - `.coord/reports/A39d-padview-split-b1.md`
  - `.coord/reports/A39d-padview-split-b2-r2.md`
  - `.coord/reports/A39d-padview-split-b2.md`
  - `.coord/reports/A39d-padview-split-b3.md`
  - `.coord/reports/A39d-padview-split-b4.md`
  - `.coord/reports/A39d-padview-split-r2.md`
  - `.coord/reports/A39d-padview-split-r2.review.md`
  - `.coord/reports/A39d-padview-split-s1.design.md`
  - `.coord/reports/A39d-padview-split-s1.review.md`
  - `.coord/reports/A39d-padview-split-s2.design.md`
  - `.coord/reports/A39d-padview-split-s2.md`
  - `.coord/reports/A39d-padview-split-s2.review.md`
  - `.coord/tasks/A39c-settings-split-audit.md`
  - `.coord/tasks/A39c-settings-split-b1.md`
  - `.coord/tasks/A39c-settings-split-b2.md`
  - `.coord/tasks/A39c-settings-split-b3a.md`
  - `.coord/tasks/A39c-settings-split-b3b.md`
  - `.coord/tasks/A39c-settings-split-b3c.md`
  - `.coord/tasks/A39c-settings-split-b3d.md`
  - `.coord/tasks/A39c-settings-split-b4.md`
  - `.coord/tasks/A39c-settings-split-b5.md`
  - `.coord/tasks/A39c-settings-split-b6.md`
  - `.coord/tasks/A39c-settings-split.md`
  - `.coord/tasks/A39d-padview-split-audit.md`
  - `.coord/tasks/A39d-padview-split-b1-r2.md`
  - `.coord/tasks/A39d-padview-split-b1.md`
  - `.coord/tasks/A39d-padview-split-b2-r2.md`
  - `.coord/tasks/A39d-padview-split-b2.md`
  - `.coord/tasks/A39d-padview-split-b3.md`
  - `.coord/tasks/A39d-padview-split-b4.md`
  - `.coord/tasks/A39d-padview-split-r2.md`
  - `.coord/tasks/A39d-padview-split-s1-review.md`
  - `.coord/tasks/A39d-padview-split-s2-review.md`
  - `.coord/tasks/A39d-padview-split-s2.md`
  - `.coord/tasks/A39d-padview-split.md`
  - `.coord/reports/A39c-settings-split-audit.md`
  - `AGENTS.md`
  - `docs/architecture.md`
  - `docs/design-contract.md`
  - `docs/feature-register.md`
  - `docs/speed-baseline.md`
  - `product/AntiNotepad/Editor/Colorizers.cs`
  - `product/AntiNotepad/Editor/Completion.cs`
  - `product/AntiNotepad/Editor/DocumentCache.cs`
  - `product/AntiNotepad/Editor/Elements.cs`
  - `product/AntiNotepad/Editor/PadView.cs`
  - `product/AntiNotepad/Editor/Pane/AnalysisChips.cs`
  - `product/AntiNotepad/Editor/Pane/AnalysisScheduler.cs`
  - `product/AntiNotepad/Editor/Pane/EdgeFade.cs`
  - `product/AntiNotepad/Editor/Pane/Folding.cs`
  - `product/AntiNotepad/Editor/Pane/LinkHitTesting.cs`
  - `product/AntiNotepad/Editor/Pane/NoteMotion.cs`
  - `product/AntiNotepad/Editor/Pane/PadContextMenu.cs`
  - `product/AntiNotepad/Editor/Pane/PadKeyActions.cs`
  - `product/AntiNotepad/Editor/Pane/PadPointer.cs`
  - `product/AntiNotepad/Editor/Pane/PastePipeline.cs`
  - `product/AntiNotepad/Editor/Parts/ChevronGutter.cs`
  - `product/AntiNotepad/Editor/Parts/CompletionPopup.cs`
  - `product/AntiNotepad/Editor/Parts/LoadHint.cs`
  - `product/AntiNotepad/Editor/Renderers.cs`
  - `product/AntiNotepad/Model/Notes/NotesFolderWorkflow.cs`
  - `product/AntiNotepad/Model/Shortcuts/ShortcutBindings.cs`
  - `product/AntiNotepad/SelfTest/Contracts.cs`
  - `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs`
  - `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
  - `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
  - `product/AntiNotepad/SelfTest/Design.cs`
  - `product/AntiNotepad/SelfTest/DocumentCache.cs`
  - `product/AntiNotepad/SelfTest/Editor.cs`
  - `product/AntiNotepad/SelfTest/Layers.cs`
  - `product/AntiNotepad/SelfTest/Lists.cs`
  - `product/AntiNotepad/SelfTest/Motion.Teardown.cs`
  - `product/AntiNotepad/SelfTest/Notes.cs`
  - `product/AntiNotepad/SelfTest/PadAnalysis.cs`
  - `product/AntiNotepad/SelfTest/PadBoundaries.cs`
  - `product/AntiNotepad/SelfTest/PadFolding.cs`
  - `product/AntiNotepad/SelfTest/PadKeys.cs`
  - `product/AntiNotepad/SelfTest/PadLinks.cs`
  - `product/AntiNotepad/SelfTest/PadMenus.cs`
  - `product/AntiNotepad/SelfTest/PadMotion.cs`
  - `product/AntiNotepad/SelfTest/PadParts.cs`
  - `product/AntiNotepad/SelfTest/PadPaste.cs`
  - `product/AntiNotepad/SelfTest/Settings.Pages.cs`
  - `product/AntiNotepad/SelfTest/Shortcuts.cs`
  - `product/AntiNotepad/SelfTest/UI.cs`
  - `product/AntiNotepad/UI/MotionPreview.cs`
  - `product/AntiNotepad/UI/PadMenu.cs`
  - `product/AntiNotepad/UI/PadWindow.Keys.cs`
  - `product/AntiNotepad/UI/PadWindow.Layout.cs`
  - `product/AntiNotepad/UI/PadWindow.Navigation.cs`
  - `product/AntiNotepad/UI/PadWindow.cs`
  - `product/AntiNotepad/UI/SearchOverlay.cs`
  - `product/AntiNotepad/UI/Settings/FocusRestore.cs`
  - `product/AntiNotepad/UI/Settings/ISettingsPage.cs`
  - `product/AntiNotepad/UI/Settings/NotesFolderPort.cs`
  - `product/AntiNotepad/UI/Settings/Pages/AboutPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/EditorPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/ExperimentalPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/FeelPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/ShortcutsPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/StoragePage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/SystemPage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/ThemePage.cs`
  - `product/AntiNotepad/UI/Settings/Pages/UiPage.cs`
  - `product/AntiNotepad/UI/Settings/Parts/SettingsIcons.cs`
  - `product/AntiNotepad/UI/Settings/Parts/SettingsPictures.cs`
  - `product/AntiNotepad/UI/Settings/Parts/ThemePickers.cs`
  - `product/AntiNotepad/UI/Settings/SettingsContext.cs`
  - `product/AntiNotepad/UI/Settings/SettingsEntry.cs`
  - `product/AntiNotepad/UI/Settings/SettingsPages.cs`
  - `product/AntiNotepad/UI/Settings/SettingsWindow.Experimental.cs`
  - `product/AntiNotepad/UI/Settings/SettingsWindow.Notes.cs`
  - `product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs`
  - `product/AntiNotepad/UI/Settings/SettingsWindow.Shortcuts.cs`
  - `product/AntiNotepad/UI/Settings/SettingsWindow.cs`
  - `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
  - `product/AntiNotepad/UI/SettingsWindow.Parts.cs`
  - `product/AntiNotepad/UI/SettingsWindow.cs`
  - `product/AntiNotepad/UI/Shortcuts.cs`
  - `tools/design-exceptions.tsv`
  - `tools/size-exceptions.tsv`

## Contracts
None at umbrella level; children add rows for fixed bugs.

## Approve
User, 2026-11-24: "okay make a worktree for this task ... Use advisor to ensure this is the right plan, we'll follow your steps 1-5. ... that worktree will be responsible for spawning branches and merging back into its worktree before merging all of it back to dev."

## Check
- Children: A39a Codex review accept (r2); A39b Low tier, gate and hand test; A39c Codex review waived by the user ("Yes, merge without it", 2026-12-04), design review accept with nits fixed; A39d Codex reviews accept (s1, s2), design reviews accept (both stages).
- No separate umbrella-level Codex review ran; `.coord/reports/A39-modularity-audit.review.md` points at the child reviews.
- Umbrella caught up with dev (catch-up -RebaseMerges, 2026-12-05); gate at the tip recorded in `.coord/reports/A39-modularity-audit.gate.md`.
- Speed: A39d rerun holds (28.4 ms median, 35.1 ms p95; A39c baseline 28.5 ms).
- Verdict: accepted.

## Hand test
Per child, each passed by the user in its own dev copy: A39a "Passed" (2026-11-24), A39c "All passed" (2026-12-04), A39d Stage 1 and Stage 2 passed (2026-12-05). No combined hand test of the umbrella build.
