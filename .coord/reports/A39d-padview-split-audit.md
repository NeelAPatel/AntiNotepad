## 1. Kind and why

**Process/refactor, with unchanged behavior.** PadView is 1,075 lines combining document ownership, analysis, rendering policy, input, clipboard work, and animation. These change for different reasons and have distinct lifetimes—the coding standard’s justification for splitting by responsibility. The umbrella additionally requires owned state and independently testable decisions. Evidence: `.claude/rules/coding.md:55–81`; umbrella target map:6–10,46–56; `.coord/tasks/A39d-padview-split.md:8`.

Read all of PadView. Checkout is `dev`, HEAD `bd7ffd97e1a3c129227134c2e18fa444f9d63dea`; its PadView matches the umbrella branch. No files changed, checks executed, or application launched.

## 2. Now: responsibilities, state, callers

Below, paths are relative to `product/AntiNotepad/`; ranges are inclusive. **All state is instance state except the three cache collections and paste string constants.** Static helper methods do not make their Avalonia inputs pure. Evidence: `Editor/PadView.cs:32–87,212–277,407–419,765–823,947–957`.

| Responsibility | Exact current ranges | Reads / writes and outside callers |
|---|---|---|
| Document cache | Field **32**; **211–261** | Reads/writes static `Documents`, `Recent`, `Owners`; attaches documents to notes and updates note metadata. Every caller is listed in §3. |
| Edge fade | Fields **46–49**; **325–435** | Reads `Editor` geometry, `Settings.EdgeFade`, backdrop values; writes mask/key, backdrop values, `Editor.OpacityMask`. Outside: `UI/PadWindow.TopBlur.cs:273–289`. Internal triggers: constructor **144–148**, margins **1043**, Release **444**. |
| Note motion | Fields **54–60**; **460–626** | Reads/writes swipe tuple, arrival/departure handles, content host, image/bitmap; mutates children, transforms and opacity; calls Bind. Outside: `UI/PadWindow.Navigation.cs:39,45`; `UI/NoteSwipe.cs:248,266,273,290`; `UI/MotionPreview.cs:120`. |
| Analysis scheduling and publication | Fields **41,63–67**; timer hookup **162–170**; **630–698** | Reads `Editor`, `_binding`, settings, note, timers, load hint; writes `_analysis`, observed/pending state, timer, `Mode`, `CodeLanguage`, `ModeKeywordLength`, `Structure`; updates fences, folds, hint and highlighting; raises `Edited`/`ModeChanged`. No direct external caller; Bind and document events drive it. |
| Analysis queries/chips | **700–734** | Reads analysis, structure, mode, palette, timers; redraws view. Consumers: `Editor/Renderers.cs:264`; `Editor/Colorizers.cs:54,106,187`; `Editor/Elements.cs:178`. This is presentation/query work, beyond scheduling alone. |
| Pointer/link handling | **736–823** | Instance handlers read `Editor`, result chips, mode/timers; invoke Copy/Toast and timer reset; change cursor, tooltip and handled state. Static helpers consume live `TextView`, glyphs and pointer events. Direct outside callers: `SelfTest/Editor.cs:51–59,103–125`; wiring assertions **147–152**. |
| Caret decorations | Field **62**; **825–830** | Reads caret/settings; writes `_lastCaretLine`; redraws. Wired at **152**. This is separate from link hit testing. |
| Key/checkbox/timer actions | **832–911**; Insert **1002–1006**; text-entry completion **1072** | Reads editor/document/selection, mode, settings, note, analysis timer keys, timers and completion state; edits document, moves view, mutates timers, raises Toast. Outside: `Editor/Elements.cs:72`; `UI/PadWindow.Keys.cs:107–109`. Completion currently receives PadView. |
| Folding | Fields **42,44**; Bind lifecycle **304–313**; **1008–1021**, **1051–1061** | Reads structure, document, mode, palette; writes manager/gutter and folded state. `StyleFoldingMargin` also calls general margin layout. Outside shortcut callers: `UI/PadWindow.Keys.cs:108–109`; gutter constructed through `Editor/ChevronGutter.cs:68`. |
| Context menu | **913–952** | Reads editor undo/selection state, `AppMenu`, `ShowMenu`; creates actions that mutate the current editor/document and invoke paste. Static `ConvertMenu` has no owned state. Outside: configuration at `UI/PadWindow.Layout.cs:260–270`; tests `SelfTest/Lists.cs:213–214`. |
| Paste pipeline | Constants/semaphore **954–957**; **959–1000** | Owns `_pasteLock`; reads clipboard, captures document/selection/caret, checks identity after awaits, mutates selection or invokes fallback paste, raises Toast. Invoked internally by key/menu at **843,926**. |
| Retained view orchestration | Fields/properties/events **34–87**; construction/look **89–209**; private documents/Bind **263–323**; Release/Flush **437–458**; focus **628**; margins **1023–1049**; highlighting **1063–1070**; toast **1074** | Owns controls, appearance, binding guard/token, note and load hints; coordinates extracted lifetimes. Construction: `UI/PadWindow.Layout.cs:255`, `UI/MotionPreview.cs:111`. Look: `UI/PadWindow.Keys.cs:123,322`, `UI/MotionPreview.cs:207`. Bind/Release/focus: `UI/MotionPreview.cs:184,191,200`; flush/focus: `UI/PadWindow.cs:301–302,359,549,568`. |

**Shared state to make explicit:** `Editor` crosses almost every responsibility; analysis outputs feed folds, colorizers, chips and timer actions; mode feeds highlighting, input, chips and ticking; gutter presence affects margins; Bind/Release coordinate motion, analysis and folding. Preserve facade accessors rather than distribute mutable copies. Evidence: `Editor/PadView.cs:280–322,438–449,678–734,880–909,1041`.

**Map corrections:** cache range includes preview/Bind code that does not belong to it; folding range includes general margins; menu range includes paste constants/semaphore; paste range includes Insert. The map misses private-preview document ownership, caret invalidation, completion routing, timer subscription cleanup, analysis publication and chip presentation. Evidence: `Editor/PadView.cs:263–277,437–449,702–734,825–830,954–957,1002–1049,1072`.

## 3. Hot paths and document cache

**Typing:** tunnel `OnKeyDown`, document `Changed` → invalidation/scheduling → Analyse, caret movement, then text-entry completion. Notes above **1,500 lines** defer analysis **140 ms**; `Edited` still fires immediately. A second pending edit that changes line count forces full analysis. Preserve `Changed` versus model `TextChanged` ordering: save scheduling deliberately inspects the document before model metadata catches up. Evidence: `Editor/PadView.cs:150–152,223,630–698,838–878,1072`; `UI/PadWindow.Layout.cs:290–304`.

**Switch note:** SwitchTo captures the old page, binds immediately, then animates. Bind stops motion/scroll, flushes position, disconnects the old document, resets analysis, swaps folding/document, restores caret, analyses, and restores scroll immediately plus a token-guarded Loaded callback. Evidence: `Editor/PadView.cs:280–322,471–520`.

**Show/hide:** show focuses the existing pane; hide saves, cancels swipe and arms delayed trim. Save completion can evict; hidden trim later releases cold documents. Layout/scroll/backdrop activity also reaches edge fade, so “not hot” in the map does not mean absent from typing/show frames. Evidence: `UI/PadWindow.cs:180–204,261–274,359,545–599`; `Editor/PadView.cs:144–148`; `UI/PadWindow.TopBlur.cs:273–289`.

**Every cache call site found in product source:**

| API | Callers |
|---|---|
| `DocumentFor` | `Editor/PadView.cs:303` Bind; `UI/PadWindow.Navigation.cs:249,251` slot clear/Undo, **381** clipboard append, **453** OCR append; `SelfTest/UI.cs:186,190,195,200,201` slot-Undo checks. |
| `Forget` | `UI/PadWindow.Navigation.cs:67,173,258` departing empty/deleted notes; `UI/SearchOverlay.cs:412` batch trash; `SelfTest/UI.cs:1212` search-trash scenario. |
| `Evict` | `UI/PadWindow.cs:555` successful async save, **576** successful synchronous save, **593** hidden trim. |
| `CachedDocuments` | `UI/PadWindow.cs:599`; `UI/PadWindow.Keys.cs:70` diagnostics. |

**Lifetime/rules:** process-wide, keyed by note ID; recency changes on `DocumentFor`, including background clipboard/OCR access. Creation sets undo limit **400**, attaches the live-text getter and subscribes metadata updates. Eviction retains the first six recent entries plus dirty or on-screen notes; protected entries still count toward the first-six positions. Hidden trim uses keep=0 after default **45 seconds**, configurable by environment. Eviction/Forget discard cached undo; rebinding a retained document preserves it. Forget detaches even dirty notes, whose text is retained by `Note.Detach`. Evidence: `Editor/PadView.cs:215–259`; `Model/Note.cs:149–153`; `UI/PadWindow.cs:580–599`.

Preview documents differ: pane-local, keyed by Note reference, no cache attachment/subscription or explicit 400 limit; Release clears them. Preserve those semantics. Evidence: `Editor/PadView.cs:263–277,301–303,449`.

**Threading:** cache collections have no synchronization or dispatcher assertion. Current production access is through UI handlers/timers and their async continuations. Store captures live text before background writing; do not move document access onto its writer. Evidence: `UI/PadWindow.cs:103–105,545–555`; `UI/PadWindow.Navigation.cs:364–384,429–456`; `Model/Store.cs:246–249,346,397–423`.

**Owned-instance recommendation:** one `DocumentCache` owned by PadWindow, shared with both panes; navigation/save/trim use that field. Search deletion reaches it through a narrow window operation or injected Forget callback. Tests receive their fixture’s cache. Keep preview storage separate. Do **not** create one production cache per pane or put it in NotesSession: duplicate document ownership breaks sharing, and Model→Editor is forbidden. Evidence: `UI/PadWindow.cs:41–42`; `UI/PadWindow.Layout.cs:255`; `SelfTest/Layers.cs:46,148`.

## 4. Seams and proposed checks

These are proposed contracts, not executed results. Controllers may require Avalonia; their decision functions should not require a control.

| Class | Minimal inputs; independently testable seam | Proposed selftest file/check |
|---|---|---|
| EdgeFade | Editor adapter plus numeric geometry/settings/backdrop snapshot; pure alpha and stop generation from **329–419**. | `SelfTest/PadEdgeFade.cs`: endpoints, disabled fade with active backdrop, overlapping ramps, clipping and unchanged-key reuse. |
| NoteMotion | Host/content, Bind callback, frame/capture adapters; owns handles/bitmap. Pure transition geometry from **524–559**; reuse existing spring math. | `SelfTest/PadNoteMotion.cs`: direction/velocity, no-frame/reduced motion, interruption and disposal. |
| AnalysisScheduler | NoteAnalysis, timer adapter, current document/config and publish/Edited callbacks; owns pending range/count/full flag. Pure scheduling transition from **630–674**. | `SelfTest/PadAnalysis.cs`: 1500/1501 boundary, merged ranges, second line-count change, threshold crossing, reset cancelling stale work. |
| LinkHitTesting | No constructor state; numeric bounds/offsets, text and input flags. Keep `TextView` coordinate conversion and event mutation in an adapter. | `SelfTest/PadLinks.cs`: exclusive right/bottom bounds, URL end offsets, Ctrl-left eligibility and handled rejection. |
| PadKeyActions | Editor adapter, current mode/settings/timer-key access, Timers, paste/Toast callbacks; reuse ListEditing/DocumentCommands. | `SelfTest/PadKeys.cs`: Enter/completion/modifier precedence, Tab decisions, timer reset/start. |
| Folding | Editor area, structure/mode/palette inputs and margin-change callback; owns manager/gutter. Pure innermost eligible interval selection. | `SelfTest/PadFolding.cs`: nested selection, already-folded state, no target; integration checks document swap order. |
| PadContextMenu | Current editor command state, edit/paste/convert actions, app-menu provider and presenter. Pure menu description/selection bounds. | `SelfTest/PadMenus.cs`: command enablement/order, three conversion choices, end-exclusive selection. |
| PastePipeline | Clipboard reader, editor target adapter, fallback and Toast callbacks; owns semaphore. Pure target-validity and outcome/toast decisions. | `SelfTest/PadPaste.cs`: stale document/selection/caret rejection, serialization, fallback and preformatted toast suppression. |
| DocumentCache | Parameterless instance; Note arguments per operation. Pure eviction eligibility; TextDocument checks need no control. | `SelfTest/DocumentCache.cs`: shared identity/undo, 400 limit, recency, dirty/on-screen protection, detach/reload, independent owners and preview isolation. |

Sources for these seams: `Editor/PadView.cs:329–419,524–559,630–674,765–823,838–911,914–1000,1052–1060`. Existing foundations: `SelfTest/Editor.cs:466–635`; `SelfTest/Lists.cs:213–214,303–324`; `SelfTest/Paste.cs:8–54`; `SelfTest/UI.cs:1410–1473`.

**“Fail before/pass after” needs precision:** behavior-preservation tests should already pass before extraction. Add a structural check in `SelfTest/PadBoundaries.cs` that fails when the proposed types/seams are absent or cache state remains static, then passes after extraction; use behavior tests and targeted mutations to prove the decisions. Do not invent a pre-existing behavior bug to obtain red. Current tests already inspect exact PadView call targets and private motion fields, so update those assertions alongside each move. Evidence: `SelfTest/Editor.cs:147–152`; `SelfTest/UI.cs:1445–1446`.

## 5. Safe commit order

Build remains blocked until the user confirms **A39b-speed-baseline-arch-doc merged into the umbrella**. Evidence: `.coord/tasks/A39d-padview-split.md:8`.

Recommended buildable commits:

1. Move existing stateless helpers—fade arithmetic, conversion-menu factory, link helpers—with temporary facade forwarding.
2. Extract context-menu and paste ownership, preserving semaphore scope and post-await guards.
3. Extract EdgeFade ownership.
4. Extract Folding, including uninstall-before-swap ordering.
5. Extract PadKeyActions; preserve existing command implementations.
6. Extract analysis scheduling/publication.
7. Extract NoteMotion and its cleanup.
8. Remove transitional forwarding, finish checks/docs and remove the size exception when eligible.
9. **Separate later step: owned DocumentCache and all callers.**

Only unchanged moves qualify as pure moves; prove those with equal sorted moved lines and normalized selftest output. Ownership changes and new policy seams need explicit review. Evidence: `.claude/rules/coding.md:67–71`.

**Yes, split the cache into its own later A39d step.** It combines undo retention, memory release, live note bodies, save completion and async capture consumers. Separating it makes failures attributable and follows the umbrella’s cache-last rule. Step names need director/user agreement; the phase rules also require lettered steps for a product change above roughly 400 lines. Evidence: umbrella map:10,48; `.claude/skills/next-task/phases.md:34–35`.

## 6. Risk, gates, layers and conflicts

| Risk | Gate that catches it |
|---|---|
| Event ordering, stale analysis/paste, lost undo, cleanup | `tools/gate.ps1` with the checks above; fresh `lens-review` for coupling and lifetime errors. |
| Controllers retaining the whole PadView or duplicating state | High-tier `design-reviewer`; boundary checks. |
| Changed geometry, folding, links, swipe interruption | Existing integration selftests plus user hand test in the dev copy. |
| Show/focus regression | A39b baseline rerun; its proposed allowance is median/p95 within 10% or 3 ms, whichever is larger. It does not measure typing, switching or first-frame rendering. |

Gate requirements: `.claude/skills/next-task/phases.md:40–49`. Baseline limits: umbrella `A39b-speed-baseline-arch-doc.md:13,20–21`. No lab is needed for unchanged visuals; any design change returns to lab approval.

**Layer constraints:** extracted Editor classes must not reference UI, Program, NotesSession, raw interop/Windows APIs, or call Process.Start. Use `INotesLocation`, Editor.MenuEntry and Platform wrappers. Existing NoteAnalysis/ListEditing/DocumentCommands restrictions remain; do not inject controllers back into those classes. New pure classes need explicit additional rules—current rules do not automatically guarantee their purity. Evidence: `SelfTest/Layers.cs:44–46,73–125,144–164,351–358`; `Editor/MenuEntry.cs:1–4`.

Subnamespaces remain covered by namespace matching. Folder/namespace changes require explicit imports, layer review and AGENTS layout update. Evidence: `SelfTest/Layers.Scan.cs:8–9`; `.claude/rules/coding.md:74–81`.

Remove **`tools/size-exceptions.tsv:2`**:

`product/AntiNotepad/Editor/PadView.cs	1075	Holds the editor view, its setup, and input handling.`

**Likely conflicts:**

- **A39c-settings-split:** `SelfTest/UI.cs`, `SelfTest/Layers.cs`, `SelfTest/Run.cs`, size exceptions, AGENTS/layout documentation; preview lifecycle is the integration boundary. Preserve its PadView-facing API where possible. Evidence: umbrella `A39c-settings-split.md:10`; `UI/SettingsWindow.cs:103`; `UI/MotionPreview.cs:111,191,200,207`.
- **A39b-speed-baseline-arch-doc:** `docs/architecture.md`, `docs/feature-register.md`, `AGENTS.md`; update ownership entries after extraction and leave its measurement method intact. Evidence: umbrella `A39b-speed-baseline-arch-doc.md:30–37`.

## 7. Tier and recommendation

**Use High for the full request**, confirming the card’s High qualification: it changes typing/switching, dispatcher timers, document memory and undo ownership. Smaller stateless moves may be Low individually; the complete item needs gate, fresh Codex review, design review and hand test. Evidence: `.coord/tasks/A39d-padview-split.md:3,8`; `docs/loop.md:30–36`; phase gates:43–49.

**After:** PadView constructs controls, binds notes, applies appearance, exposes rendering queries and delegates to owned controllers. Preserve one authoritative analysis state, shared production documents, isolated preview documents and existing user behavior. Treat “about 300 lines” as an estimate, not an acceptance cap. Evidence: umbrella map:6–10,48–56; coding standard:64.

**Proposed files:** retain `Editor/PadView.cs`; add the nine named classes from §4. Prefer an `Editor/Pane/` helper folder with matching namespace to satisfy the three-files rule; keep DocumentCache at `Editor/DocumentCache.cs`. Add the §4 selftests and update `SelfTest/{Run,Editor,UI,Lists,Layers}.cs`, size exceptions, AGENTS and architecture/register documentation. Cache step additionally touches `UI/PadWindow{,.Layout,.Navigation,.Keys}.cs` and `UI/SearchOverlay.cs`. Evidence for callers: §2–3; folder rule: `.claude/rules/coding.md:70,75–81`.

**Hand test:** type/undo across notes and split panes; edit long notes across the analysis threshold; switch rapidly during motion; exercise folding, Ctrl-links, list keys, timer chips, structured/fallback paste and switching during clipboard awaits; close/reopen Settings preview; hide/show before and after trim; verify slot-clear Undo, clipboard capture, OCR and search-trash restore. These cover the state transitions identified above.

**Scope questions for Plan:**

- Approve a separate later High-tier cache step?
- Approve helper subfolder paths instead of the map’s flat Editor paths?
- Accept structural red/green checks plus behavior equivalence as the refactor’s “fail before/pass after” evidence?
- Accept control-dependent adapters with independently tested pure decisions, rather than requiring animation/layout controllers themselves to be Avalonia-free?

Findings are complete; implementation remains subject to those plan decisions and the explicit A39b merge prerequisite.

READY: yes