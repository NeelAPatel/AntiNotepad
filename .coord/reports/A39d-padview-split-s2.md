# A39d-padview-split-s2 report

## 1 Summary

Moved the document cache to one instance owned by each PadWindow and shared by its panes; private previews retain their own documents. Applied Stage 1 design review findings 2–4.

## 2 Change list

| File:lines | What | Move |
|---|---|---|
| product/AntiNotepad/Editor/DocumentCache.cs:1-62 | Cache, attachment, recency, eviction and detachment | 1 |
| product/AntiNotepad/Editor/PadView.cs:30,74,226 | Cache input and Bind; removed static cache | 2, 3 |
| product/AntiNotepad/UI/MotionPreview.cs:112; SelfTest/PadMotion.cs:25; SelfTest/PadParts.cs:21 | Fresh cache for private pad construction | 2 |
| product/AntiNotepad/UI/PadWindow.Navigation.cs:15; PadWindow.Layout.cs:257 | Window-owned cache shared by panes | 3 |
| product/AntiNotepad/UI/PadWindow.cs:559-603; PadWindow.Navigation.cs:67-453; PadWindow.Keys.cs:71; SearchOverlay.cs:414 | Window cache for eviction, logging, navigation and search | 3 |
| product/AntiNotepad/SelfTest/UI.cs:193-210,1198 | Existing UI checks use their window cache | 3 |
| product/AntiNotepad/Editor/Colorizers.cs:54-187; Renderers.cs:354; PadView.cs:1-331; UI/PadWindow.Keys.cs:109-110 | Direct chips and folding calls; remove forwards and unused usings | 4 |
| product/AntiNotepad/SelfTest/DocumentCache.cs:1-43; PadBoundaries.cs:9-19; Contracts.cs:393-394 | Cache and boundary checks, registered as contracts | Checks |

## 3 Behavior changes

None intended. The documented shift from process-wide to per-window ownership is implemented; cache behavior within a window and private preview isolation are preserved.

## 4 Out-of-scope files

No product files outside the card's Files list. The gate writes its generated `.coord/reports/A39d-padview-split.gate.md` report; this requested report is `.coord/reports/A39d-padview-split-s2.md`.

## 5 Plan deviations

The private-pad factory in SelfTest/PadParts.cs also required a fresh constructor argument. The first gate found PadWindow.cs one line over its existing 687-line design limit; the layout partial also had no room; the cache property was placed in the navigation partial and the gate rerun. One intermediate move-2 build found the additional PadParts constructor and passed after correction. No card, STATUS, branch or commit was changed.

## 6 Checks added and red-before proof

DocumentCacheChecks verifies same-document reuse, undo limit 400, eviction of an old clean note while retaining the most recent, on-screen and dirty notes, detachment and dirty text on Forget, and independent cache instances. PadBoundaries checks the new type and absence of static cache methods on PadView. Before moves, selftest failed exactly: `contract pad-boundaries: pad boundaries: missing=DocumentCache; remaining=; static cache=DocumentFor,Forget,Evict`. After moves selftest passes.

## 7 Checks run

Offline build after each move, final build with AVALONIA_TELEMETRY_OPTOUT=1: passed, zero warnings/errors. Full selftest with temporary ANTINOTEPAD_DATA: passed; 120 contracts, 118 pass, one manual, one deferred; Model -> Editor zero references; design hash `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. Offline gate passed all checks including Format; NuGet audit was disabled for the offline run. No visual-tree control was subclassed; existing selftest synchronization context was retained.

## 8 Hand checks for the user

In the dev copy: type and undo across notes and both split panes; switch rapidly and test long notes; test folds, Ctrl-links, list keys, timer chips and paste; check Settings motion preview isolation; hide/show and return to notes; test slot clear Undo, clipboard and OCR insertion, and search trash. Retake the A39b speed baseline for both stages as planned.
