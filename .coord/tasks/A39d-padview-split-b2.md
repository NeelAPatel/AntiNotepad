# A39d-padview-split-b2: first moves: Parts, links, context menu, paste

Build round 2 of `A39d-padview-split`. Read the card `.coord/tasks/A39d-padview-split.md` (Plan, layout, Rule, "Must not change"), the audit `.coord/reports/A39d-padview-split-audit.md` (sections 2 and 4) and the b1 and b1-r2 reports. Behavior and looks must not change.

Tier: High (same as the card)
Role: terra (`docs/agents.md`), because these are moves with small seams across PadView, Completion and the selftests. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit.

## Goal
Move four editor jobs out of `Editor/PadView.cs` into one-job files, following the card's Rule: shared components come from `UI/`; editor-only UI stays in `Editor/`, one thing per file (`Editor/Parts/` for what you see, `Editor/Pane/` for behavior). Principles: one job per class, PadView talks to each through a small seam, no copied logic, no new interface unless a test or a second caller needs it.

## Moves (in this order; build after each)
1. `Editor/Parts/LoadHint.cs`: the hint `TextBlock`, its font, color (error vs faint), the text and visibility rule (today `PadView.cs` near 129, 203-204, 299, 692-693, 1044) and its margin. The text rule becomes a pure static function (inputs: load hint, error flag, document empty, slot number) so it is testable without a control.
2. `Editor/Parts/CompletionPopup.cs`: window creation, sizes, colors and the two row layouts (`FenceItem`, `Item` content) from `Editor/Completion.cs:93-175`. `Completion.cs` keeps triggers, commands and text transforms.
3. `Editor/Parts/ChevronGutter.cs`: move `Editor/ChevronGutter.cs` as is (same namespace).
4. `Editor/Pane/LinkHitTesting.cs` (static, pure where possible: `GlyphAt`, `PlainUrlAt`, `TryPressUrl`, `TryPressLink`, today 765-823) and `Editor/Pane/PadPointer.cs` (instance pointer handlers `OnViewPressed`, `OnViewMoved`, 736-763, plus their cursor and tooltip work; tooltip stays `Tip.Set` from `UI.Controls.Tooltips`).
5. `Editor/Pane/PadContextMenu.cs`: `RequestMenu` and `ConvertMenu` (914-952). It builds `MenuEntry` lists only; showing stays the `ShowMenu` callback.
6. `Editor/Pane/PastePipeline.cs`: paste lock, constants, `PasteAsync`, `PasteCoreAsync`, `Insert` (954-1006). Add one seam: the clipboard read is passed in (a `Func<Task<ClipboardSnapshot or what PasteEngine takes>>` or the existing snapshot type), so selftests can feed it. Keep the post-await staleness checks and toast decision exactly.
Keep PadView members that outside callers use (`PadView.GlyphAt`, `ConvertMenu`, etc.) only if a caller outside `SelfTest` needs them; otherwise point callers and selftests at the new type. Update the b1 reflection helpers to the new homes.

## Add checks (fail before, pass after)
- `SelfTest/PadParts.cs`: the pure load-hint text rule for each case (load text, error, empty plain, empty slot, non-empty hides).
- `SelfTest/PadPaste.cs` (new): through the clipboard seam: a stale selection or caret after the await leaves text unchanged; two pastes run in order; the fallback runs when the structured result is empty; the preformatted toast rule.
- `SelfTest/PadBoundaries.cs` (new): the six new types exist in their folders; PadView no longer declares `GlyphAt`, `RequestMenu`, `PasteCoreAsync` or the hint text rule. Report this check failing on the pre-move code (run it once before moving) and passing after.

## Files
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/Editor/Completion.cs`
- `product/AntiNotepad/Editor/ChevronGutter.cs`
- `product/AntiNotepad/Editor/Parts/LoadHint.cs`
- `product/AntiNotepad/Editor/Parts/CompletionPopup.cs`
- `product/AntiNotepad/Editor/Parts/ChevronGutter.cs`
- `product/AntiNotepad/Editor/Pane/LinkHitTesting.cs`
- `product/AntiNotepad/Editor/Pane/PadPointer.cs`
- `product/AntiNotepad/Editor/Pane/PadContextMenu.cs`
- `product/AntiNotepad/Editor/Pane/PastePipeline.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/PadPaste.cs`
- `product/AntiNotepad/SelfTest/PadBoundaries.cs`
- `product/AntiNotepad/SelfTest/PadLinks.cs`
- `product/AntiNotepad/SelfTest/PadMenus.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/PadFolding.cs`
- `product/AntiNotepad/SelfTest/Editor.cs`
- `product/AntiNotepad/SelfTest/Lists.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`

## Done means
Offline checks only (`docs/agents.md`).
- The six files hold their jobs; PadView delegates; every existing and b1 check still passes unchanged in meaning; the new checks pass; `PadBoundaries` was red before the moves.
- Layer rules hold (Editor uses `UI.Controls` only, never a UI feature folder); add `LAYERS` rows only if a new file needs one.
- Design snapshot hash unchanged (`tools/check-design-contract.ps1`); no visible change.
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest`, delete the folder (say so if the sandbox refuses).
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split-b2 -Base refactor/A39-modularity-audit -Offline` passes.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Stop and report if a move would change behavior.

Report: `.coord/reports/A39d-padview-split-b2.md`, short: 1 Summary; 2 Change list (`file:lines | what | move number`); 3 Behavior changes ("None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Checks added and the red-before proof; 7 Checks run; 8 Hand checks for the user.
