# A39d-padview-split-s2 lens review

Reviewed Stage 2 commit `8483cbd3` against its parent, the item card, Stage 2 brief/report, and Stage 1/2 design reviews. The checked-out product tree has no differences from the reviewed commit. No product edits.

## Findings (proven)

1. [minor] product/AntiNotepad/SelfTest/DocumentCache.cs:25 - The cache check does not pin recency refresh on a cache hit. It revisits only `recent`, which is already first, before eviction. In a temporary copy of DocumentCache, returning an existing document before `_recent.Remove`/`AddFirst` left the entire existing check passing. A separate sequence (open A, open B, revisit A, Evict(1, [])) then lost A's original document. Smallest fix: revisit an older clean document before eviction and assert its identity survives while the other clean document is evicted. Production recency refresh is correct; this is a regression-coverage gap.

## Behavior changes check

Report's list vs the diff: matches. Process-wide ownership becomes per-window ownership as explicitly planned; no additional product behavior change found.

- `Editor/DocumentCache.cs:16-62` preserves the removed implementation: ID keys, document construction from `note.Text`, undo limit 400, Attach before TextChanged subscription, blank/first-line rules, move-to-front recency, first `keep` plus on-screen IDs plus dirty retention, and Detach in Forget and Evict. Empty documents and keep=0 follow the same branches. `UI/PadWindow.cs:584` still sets normal retention to six.
- `UI/PadWindow.Navigation.cs:15` initializes one cache before the window constructor runs. `UI/PadWindow.Layout.cs:181-182,257` creates both panes through NewPane with that same instance. `Editor/PadView.cs:223-226` retains unavailable/private/shared selection order; MotionPreview, PadMotion and PadParts construct fresh caches and set Private before binding, so their documents stay in `_private`.
- Complete caller mapping: PadView.Bind uses `_cache`; PadWindow's queued save, synchronous save and hidden trim use Documents.Evict; hidden-trim and key memory logs use Documents.CachedDocuments; abandoned notes, slot replacement and regular deletion use Documents.Forget; slot clear and its Undo closure use Documents.DocumentFor; clipboard append and off-screen OCR append use Documents.DocumentFor; SearchOverlay trash uses `_window.Documents.Forget`. Existing UI checks now use their fixture window's Documents. No former static caller remains.
- Startup creates the sole resident PadWindow at `Program.cs:227`, before hooks are installed at line 243. SearchOverlay retains its constructor's owner. Slot Undo captures that owner; clipboard and OCR await continuations retain the same window, whose get-only Documents property is never replaced or cleared. Hide/show reuses the window; CompleteQuit disposes hooks and closes it before application shutdown. These paths do not acquire a second or missing cache, including deferred work. Existing shutdown/deferred-work guards are unchanged.
- Bind still detaches the old AnalysisScheduler Changed handler before document swap, then attaches the new handler. AvaloniaEdit Changed still precedes TextChanged; cache note attachment and metadata subscription stay in their old order. Forget/Evict still remove cache entries and detach the note without explicitly unsubscribing the document's metadata lambda, exactly as before; no new external subscription was added.
- Colorizers and DividerRenderer call the identical Chips methods previously reached through one-line forwards. Fold/Unfold pass the same true/false values directly to FoldAtCaret; removed usings have no runtime effect.

## Scope and plan check

In plan. Cache extraction, all caller substitutions, boundary/cache contracts, and chip/fold/using cleanup implement the Stage 2 brief. The additional PadParts constructor argument and navigation-partial placement of Documents are disclosed in Plan deviations. SearchOverlay's property-initializer line split is formatting on a touched file and has no behavior effect. No unrelated product feature, style, default, layer dependency, or unlisted substantive deviation found. Must-not-change event order, Bind order, undo limit, eviction and preview isolation hold by comparison with the parent. Analysis scheduling code is unchanged.

The new checks exercise reuse, undo limit, dirty/on-screen/first-entry retention, eviction detachment/replacement, Forget text preservation and cache independence. Removing note attachment or metadata updates breaks attachment/dirty-retention assertions; static shared cache dictionaries break the independence checks. PadBoundaries detects the missing DocumentCache type and restored static PadView methods by reflection. It is a structural check, not proof of shared-pane wiring or event order; those were inspected above. Recency-refresh coverage has the proven minor gap listed above.

## Unproven risks

- No live hand test or A39b speed baseline was run in this read-only offline review; the card records Stage 2 hand-test feedback and the implementer requests the baseline separately.

## Checks run

- Read every Stage 2 hunk and surrounding changed methods; searched constructors, former cache callers, startup/quit, search/trash, toast Undo, clipboard/OCR, Note attachment, and AvaloniaEdit event ordering.
- `git diff 8483cbd3 HEAD -- product/AntiNotepad`: empty; build/selftest therefore cover the reviewed product code.
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad/AntiNotepad.csproj --no-restore -o build/A39d-padview-split-review -p:NuGetAudit=false -v:minimal`: Build succeeded, 0 warnings, 0 errors.
- `dotnet build/A39d-padview-split-review/AntiNotepad.dll --selftest`, with ANTINOTEPAD_DATA inside the temporary review directory: `CONTRACTS: 120 rows, 118 pass, 1 manual, 1 deferred`; `SELFTEST PASS`. Model -> Editor: 0 references. Design hash unchanged: `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`.
- Offline standalone probe used copies of DocumentCache, Note, Modes and the exact new DocumentCacheChecks, with the built AvaloniaEdit assembly. Original: `existing DocumentCacheChecks: True`, `older-note recency refresh: True`. Mutated cache-hit recency: `existing DocumentCacheChecks: True`, `older-note recency refresh: False`. No product source was modified. Cleanup of the verified workspace-local `build/A39d-padview-split-review` directory was attempted, but automatic approval review rejected both the guarded and explicit-literal Remove-Item commands as "blocked by policy". Build, probe and temporary selftest data remain there; cleanup is outstanding.

VERDICT: accept
