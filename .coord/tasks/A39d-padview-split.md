# A39d-padview-split: split Editor/PadView.cs into small testable classes

Tier: High (typing, switch-note, document cache) · editor-feature
State: accepted
Branch: `refactor/A39d-padview-split` in `.claude/worktrees/refactor/A39d-padview-split` (child of umbrella A39-modularity-audit; cut from `refactor/A39-modularity-audit`, merges back into it with `--no-ff`; never into dev)

## Request
User, 2026-11-24, via Master 8: split `Editor/PadView.cs` (1,075 lines) as in the umbrella map (Monolith 2): EdgeFade, NoteMotion, AnalysisScheduler, LinkHitTesting (pure functions), PadKeyActions and Folding, PadContextMenu, PastePipeline; the static document cache becomes an owned-instance `DocumentCache` (High, hot path); PadView keeps construction, Bind, look and focus (about 300 lines). Behavior must not change. Goal: each responsibility is a small class that can be tested alone. Done: editor feels identical (user hand test in the dev copy), selftests and gate pass, extracted pure classes get checks that fail before and pass after, A39b speed baseline shows no regression, size-exception line removed. Build waits until the user says A39b-speed-baseline-arch-doc is merged into the umbrella.

## Findings
Source: Codex director audit, `.coord/reports/A39d-padview-split-audit.md` (read-only; READY: yes). Refreshed by own scout 2026-12-04 against umbrella `feb5c2db` (rebased on dev with A40-ui-library): `PadView.cs` still 1,075 lines; only change is the link tooltip now `Tip.Set` from `UI.Controls.Tooltips`. Context menu unchanged: PadView builds `MenuEntry` lists and `ShowMenu` (wired in `PadWindow.Layout.cs:262`) shows them through `PadMenu`, so `PadContextMenu` stays menu-description only. Cache callers moved lines only (`PadWindow.cs:559,580,597,603`; `SelfTest/UI.cs:193-210,1198`). Era 0 already moved NoteAnalysis, MathNotes, ListEditing out: not re-extracted.
- All state is instance state except the cache (`Documents`, `Recent`, `Owners`, PadView.cs:32,211-261). Cache callers: Bind, `PadWindow.Navigation.cs` (slot Undo, clipboard, OCR, Forget), `PadWindow.cs` (Evict on save and hidden trim), `SearchOverlay.cs:412`, selftests.
- Map ranges are stale: cache range holds preview and Bind code; folding includes general margins; menu includes paste constants; the map misses caret decorations, completion routing, timer cleanup, analysis publication and chip queries.
- Hot: typing (Changed, analysis, 1,500-line 140 ms deferral, completion) and switch-note (Bind order, motion). Edge fade also runs on layout and scroll. No locks on the cache; UI thread only.
- Cache: one `DocumentCache` owned by PadWindow, shared by both panes; preview documents stay pane-local. Not per pane, not in NotesSession (Model must not reach Editor).
- Tests: behavior checks already pass before a move; "fail before" is a structural check (types exist, cache not static) plus mutation proofs.
- Conflicts: A39c on `SelfTest/{UI,Layers,Run}.cs`, size list, AGENTS; A39b on docs.
- Tier raised to High (typing, switch-note, document memory and undo).

## Plan
- **Layout (estimates):** `Editor/PadView.cs` ~290; `Editor/DocumentCache.cs` ~90 (Stage 2); `Editor/Pane/` EdgeFade ~130, NoteMotion ~190, AnalysisScheduler ~100, AnalysisChips ~45, LinkHitTesting ~50 (pure), PadPointer ~55, PadKeyActions ~90, Folding ~60, PadContextMenu ~50, PastePipeline ~55; `Editor/Parts/` CompletionPopup ~60 (window setup, row layouts from `Completion.cs`, which keeps triggers and commands), LoadHint ~50 (label, look, text rule, margin from `PadView.cs`), ChevronGutter 132 (moved as is).
- **Rule (user, 2026-12-04):** shared components come from `UI/`; editor-only UI stays in `Editor/` but in its own files, one thing per file (`Parts/` for what you see, `Pane/` for behavior). SOLID, DRY, KISS (user, 2026-12-04): each class one job; PadView depends on small seams it owns, not on its controllers' insides; no copied logic (reuse `ListEditing`, `DocumentCommands`, spring math); no new interfaces or layers unless a test needs the seam.
- **After:** PadView builds controls, Bind, look, focus and delegates to owned controllers in `Editor/Pane/` (EdgeFade, NoteMotion, AnalysisScheduler, LinkHitTesting, PadKeyActions, Folding, PadContextMenu, PastePipeline); `Editor/DocumentCache.cs` an instance owned by PadWindow. Behavior identical; "about 300 lines" is an estimate, not a cap.
- **Stage 1 (pure moves, 8 tidy commits):** helpers first, then menu and paste, fade, folding, keys, analysis, motion, then remove forwarding, size-exception line, docs. Each builds; unchanged moves proved by equal sorted lines.
- **Stage 2 (cache, High):** `DocumentCache` and every caller, a separate Codex run and commit set after Stage 1 passes its hand test.
- **Must not change:** event order (document Changed before model TextChanged), analysis threshold and deferral, Bind order, undo limit 400, eviction rule (first six plus dirty or on-screen), preview isolation.
- **Tests:** new `SelfTest/Pad*.cs` per class (boundaries, ordering, stale paste, fold selection, cache eviction and undo) plus `PadBoundaries.cs`; layer rules for new files. Update existing PadView-target assertions with each move.
- **Gates:** gate; Codex review per stage; design review (High); A39b baseline rerun, no regression.
- **Hand test (dev copy, per stage):** type and undo across notes and split panes, long notes over the threshold, rapid switching, folds, Ctrl-links, list keys, timer chips, paste, Settings preview, hide/show, slot Undo, clipboard, OCR, search trash.
- **Scope questions:** (1) Stage 2 as a later run in this item? (2) `Editor/Pane/` subfolder? (3) structural red/green plus mutation proofs as "fail before"? (4) control-bound adapters with pure tested decisions?
- **Approval so far:** user, 2026-11-24: "Approved but i want to see the exact file layout first and plan it out"; layout shown, re-planned 2026-12-04 after the umbrella rebase; final go pending.
- **Controls (user and umbrella, 2026-12-04):** the completion popup and load hint stay in Editor as editor-owned parts in `Editor/Parts/`; tooltip and menu already come from UI. Rebuilding their insides on `UI/Controls` ListRow and UiText is a later lab-first idea, not A39d.
- **Baseline:** A39b is in the umbrella (`docs/speed-baseline.md`, `tools/speed-baseline.ps1`).

## Files
Exact paths (the gate reads this list). Stage 2 only: the `UI/` files and `DocumentCache`.
- `.coord/tasks/A39d-padview-split.md`
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/Editor/DocumentCache.cs`
- `product/AntiNotepad/Editor/Completion.cs`
- `product/AntiNotepad/Editor/ChevronGutter.cs`
- `product/AntiNotepad/Editor/Elements.cs`
- `product/AntiNotepad/Editor/Colorizers.cs`
- `product/AntiNotepad/Editor/Renderers.cs`
- `product/AntiNotepad/Editor/Pane/EdgeFade.cs`
- `product/AntiNotepad/Editor/Pane/NoteMotion.cs`
- `product/AntiNotepad/Editor/Pane/AnalysisScheduler.cs`
- `product/AntiNotepad/Editor/Pane/AnalysisChips.cs`
- `product/AntiNotepad/Editor/Pane/LinkHitTesting.cs`
- `product/AntiNotepad/Editor/Pane/PadPointer.cs`
- `product/AntiNotepad/Editor/Pane/PadKeyActions.cs`
- `product/AntiNotepad/Editor/Pane/Folding.cs`
- `product/AntiNotepad/Editor/Pane/PadContextMenu.cs`
- `product/AntiNotepad/Editor/Pane/PastePipeline.cs`
- `product/AntiNotepad/Editor/Parts/CompletionPopup.cs`
- `product/AntiNotepad/Editor/Parts/LoadHint.cs`
- `product/AntiNotepad/Editor/Parts/ChevronGutter.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/PadWindow.Navigation.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/UI/PadWindow.TopBlur.cs`
- `product/AntiNotepad/UI/SearchOverlay.cs`
- `product/AntiNotepad/UI/MotionPreview.cs`
- `product/AntiNotepad/SelfTest/Run.cs`
- `product/AntiNotepad/SelfTest/Editor.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Lists.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadMenus.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/PadFolding.cs`
- `product/AntiNotepad/SelfTest/PadLinks.cs`
- `product/AntiNotepad/SelfTest/PadPaste.cs`
- `product/AntiNotepad/SelfTest/PadBoundaries.cs`
- `product/AntiNotepad/SelfTest/PadMotion.cs`
- `product/AntiNotepad/SelfTest/DocumentCache.cs`
- `tools/size-exceptions.tsv`
- `tools/design-exceptions.tsv`
- `docs/design-contract.md`
- `docs/architecture.md`
- `AGENTS.md`

## Contracts
None yet.

## Approve
User, 2026-12-04: "approve. start work" (layout with `Editor/Pane/` and `Editor/Parts/`; SOLID, DRY, KISS; cache as Stage 2).

## Check
- Gate: PASS, `tools/gate.ps1 -Task A39d-padview-split -Base refactor/A39-modularity-audit` (offline, umbrella base).
- Codex review Stage 1 (s1, Sol): VERDICT accept, two minor findings fixed in r2.
- Codex review Stage 2 (s2, Sol): VERDICT accept, one minor coverage gap fixed with red/green proof.
- Design review: accept-with-followup (Stage 1, Claude design-reviewer; cleanups landed in Stage 2).
- Design review: accept (Stage 2, Claude design-reviewer).
- Verdict: accepted.

## Hand test
- Stage 1, user, 2026-12-05: "All pass" (Red dev copy at 61c86bbe). Speed baseline run deferred to after Stage 2, covering both stages.
- Stage 2, user, 2026-12-05: "Everything else works" (Red dev copy at 1efcb2b1). One unrelated defect: the toast Undo hover region covers only the label, not the whole segment; the toast is A40g code that A39d does not touch, logged as `bug: toast-action-hit-area` in pending.

## Speed
A39b rerun after both stages, 2026-12-05, Red dev copy at 5ea5e789, `open-at=remember`, three fresh launches, 20 presses each with the first dropped:

| run | runs | min ms | median ms | p95 ms | max ms | sync median ms | not focused |
|---|---|---|---|---|---|---|---|
| 1 | 19 | 23.8 | 28.7 | 32.5 | 32.5 | 11.2 | 0 |
| 2 | 19 | 22.9 | 27.1 | 34.4 | 34.4 | 10.9 | 0 |
| 3 | 19 | 21.9 | 28.4 | 35.1 | 35.1 | 11.1 | 0 |

Median of medians 28.4 ms (baseline 28.5), worst p95 35.1 ms (baseline 39.7): no regression.

## Ready
All done-checks met: both stages hand-tested, gate PASS, Codex and design reviews accept, speed holds, size-exception line removed. Branch is level with `refactor/A39-modularity-audit` (no rebase needed).
