# A39d-padview-split-b2-r2: keep the design snapshot unchanged and finish b2's checks

Rework round of `A39d-padview-split-b2`. Read `.coord/tasks/A39d-padview-split-b2.md` and `.coord/reports/A39d-padview-split-b2.md`; they still apply unless this file says otherwise.

Tier: High (same as the card)
Role: small fix in known places (house rule "tiny fixes"); the branch is checked out: never switch, merge or commit.

## Why this round
Gate on the b2 tree: Selftest FAIL on DESIGN only. A design dump before and after b2 differs on exactly 32 lines, and only by the control type in the path: `PadView[2]/TextBlock` became `PadView[2]/LoadHint`; every value (font, color, margin, padding) is identical. Cause: `Editor/Parts/LoadHint.cs` subclasses `TextBlock`. Also: Scope lists `SelfTest/PadAnalysis.cs` and `SelfTest/PadFolding.cs` (b2 updated their reflection helpers; allowed below), and Format found 44 whitespace problems (the item chat runs `dotnet format` after this round).

## Change to the plan
None. `LoadHint` owns a `TextBlock` instead of being one (composition): it exposes the control (for example `public TextBlock View { get; }`) and PadView adds `hint.View` to its children, so the visual tree and the design hash stay as before. Keep the pure text rule and all behavior as is. Update `SelfTest/PadParts.cs` and any other selftest that reaches the hint.
Leave `SelfTest/PadBoundaries.cs` as is: folders are checked at review from the file list, not at run time.

## Files
- `product/AntiNotepad/Editor/Parts/LoadHint.cs`
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/PadBoundaries.cs`
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/PadFolding.cs`

## Done means
- Build 0 warnings, `SELFTEST PASS` (DESIGN hash `614587bf...` unchanged), no other behavior change.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card.

Report: `.coord/reports/A39d-padview-split-b2-r2.md`: what changed (`file:lines`), checks run.
