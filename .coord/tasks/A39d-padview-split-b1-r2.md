# A39d-padview-split-b1-r2: fill the characterization gaps left by b1

Round 2 of build round b1 of `A39d-padview-split`. Read the card `.coord/tasks/A39d-padview-split.md`, the b1 brief `.coord/tasks/A39d-padview-split-b1.md` and its report `.coord/reports/A39d-padview-split-b1.md` (section 4 lists the gaps). Checks only; no product code changes.

Tier: High (same as the card)
Role: terra (`docs/agents.md`), because writing selftests needs reasoning across `PadView` and existing selftests. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit.

## Why this round
b1 covered the analysis boundary, menus, plain keys and the load hint. Still unpinned: folding, link edges, the deferred analysis timer, list and timer keys, completion and edge fade. Paste is out of this round (it gets a clipboard seam in b2).

## Add (every check must pass on today's code)
1. `SelfTest/PadFolding.cs`: fold-at-caret folds the innermost foldable range around the caret; no fold when the caret is in no range; after binding another note, no fold from the old note remains.
2. `SelfTest/PadLinks.cs`: link and glyph hit tests: a point on the right or bottom edge of a hit box misses, one pixel inside hits; a URL hit ends at the URL's last character; a plain URL gets the hand cursor only with Ctrl. Add new checks here; do not edit `SelfTest/Editor.cs`.
3. `SelfTest/PadAnalysis.cs` (extend): after the deferral delay the 1,501-line note is analysed (drive the timer or wait on the dispatcher, bounded to about 1 s); a second pending edit that changes the line count makes the next analysis full; binding another note before the timer fires leaves no stale analysis on the new note.
4. `SelfTest/PadKeys.cs` (extend): Tab and Shift+Tab on a list item indent and outdent; the timer key starts and resets a timer line; Enter while the completion popup is open completes instead of inserting a newline.
5. `SelfTest/PadParts.cs` (extend): the completion popup opens with the fence items after typing a fence start and with command items after the command trigger, and closes when the caret moves to its start; edge fade: no mask when fade is off and no backdrop, and the same geometry reuses the mask. Skip any case with no headless route and list it.
Prefer public routes. Where only a private member works, use one reflection helper per file so a later move changes one line.

## Files
- `product/AntiNotepad/SelfTest/PadFolding.cs`
- `product/AntiNotepad/SelfTest/PadLinks.cs`
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs` (registration rows only)

## Done means
Offline checks only (`docs/agents.md`).
- The files exist and every new check passes on today's code; skipped cases listed with the reason.
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder (if the sandbox refuses the delete, say so and move on).
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split-b1-r2 -Base refactor/A39-modularity-audit -Offline` passes. Use that `-Base`; the default `dev` base reports the umbrella's own files as out of scope.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card.

Report: `.coord/reports/A39d-padview-split-b1-r2.md`, short: 1 Summary; 2 Checks added (`file:lines | what it pins`); 3 Gaps you could not cover and why; 4 Checks run.
