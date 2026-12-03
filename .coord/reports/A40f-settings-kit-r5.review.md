# A40f-settings-kit-r5 lens review

## Findings (proven)

1. [major] product/AntiNotepad/UI/SettingsParts.cs:143 - Palette-chip labels can become invisible because the new selection fade uses the window palette's ink against the preview palette's canvas. Proof by exact code path: `PaletteChips` paints the chip with `palette.Canvas` (line 129), but passes `_p.Ink` and `_p.Muted` as its label endpoints (lines 143-144), then assigns that brush to the label (line 147). `SettingsSelectionFade.cs:44` initializes it through `Apply(selected, selected, 1)`; lines 108-109 choose the selected label color unchanged. For a retained LightPalette of `contrast-light` while the active dark palette is `contrast-dark`, the selected light chip therefore has white text on white: `Theme/Palette.cs:55-60` declares the light canvas and dark ink as #FFFFFF (contrast 1:1). Both palette expanders remain available on the Theme page (`SettingsWindow.cs:631-634`); switching Mode retains the other palette setting. Previously the chip label used `palette.Ink`. Smallest fix: derive label endpoints from the chip's own canvas/ink, ensuring readable contrast in both states, while retaining the shared fade. Add a check across active-window and preview-palette combinations, including opposite light/dark and high-contrast palettes. The existing palette morph check explicitly expects the active window's Ink/Muted, so it must change too.

2. [minor] product/AntiNotepad/UI/Motion/LayoutMorph.cs:214 - A disappearing middle row moves to the end of its card before shrinking, so the following persistent row jumps instead of sliding. Proof by exact code path: the UI Window card is Background, Tint, Scale (`SettingsWindow.cs:667-672`). On Acrylic to Solid, the rebuilt card contains new Background and Scale instances. `AddRemovedRows` correctly identifies Tint's following stable key as Scale, but passes `following.Control` from the *old* card to `InsertRowShell`. `FindRowHost` (lines 233-240) compares object identity against the *new* card's children, so it cannot find old Scale and returns -1. Lines 223-227 append Tint after new Scale. The animated order is consequently Background, Scale, outgoing Tint; Scale immediately occupies Tint's former position. Smallest fix: resolve the following row in the current card by its stable key before inserting the outgoing shell. Check the row order and Scale's position before, during, and after removal; the existing check examines Background position, Tint opacity/height, and card height, which do not catch this ordering error.

## Behavior changes check

Report's list vs the diff: missing the palette-label contrast regression and outgoing-row reorder above. Otherwise the cumulative reports describe the added tile/ring fades, stable row keys and text fades, look snapshots, stack/slots toggle, corner gap, pinned border, Float spacing, shared button press/focus changes, and pager morph.

Shared contracts and callers checked:

- `LayoutMorph.Capture/Prepare/Start`: SettingsWindow Set, SyncLook, AfterSetCaptured, RebuildWithMorph, and Card. Capture is suppressed for search and reduced motion; normal page changes do not request a morph. Matching selections use keys within each card, and card matching uses position as disclosed in r3. Removed-row insertion is the broken caller contract above.
- `SettingsSelectionFade`: SettingsTile, palette chips, accent dots, and LayoutMorph. The weak attachment table does not itself root abandoned controls. Tile/normal ring state paths retain their targets; palette-label endpoints are the exception above.
- `LookFade.Capture/Start/Dispose`: SettingsWindow's look-change, restyle, replacement, reduced-motion, and Closed paths. Normal completion removes the Image, clears Source, and disposes RenderTargetBitmap once. Replacement and close cancel the handle and dispose the overlay/snapshot; null roots and reduced motion dispose unused captures. No normal-path snapshot leak was proved.
- `BuildSwapButton/UpdateSwapButton`: RebuildChrome and UpdateChrome. The new single Slots glyph and toggled appearance follow Data.ViewSlot; names are `Show slotted notes` / `Back to stack`, split suffix is retained, and Tip.Set adds the current shortcut label. SwapView/SwapTarget and stored settings defaults are unchanged.
- `PadBar.Update/Rebuild/ConfigureBarStyle`: window bar updates and style rebuilds. Pager replacement first settles/cancels the previous morph; completion detaches the incoming control from its transition wrapper. Reduced motion bypasses the cross-fade. Float uses Box hit heights; Docked/Overlay retain the prior pager target sizes. UiButton's shared press fade and directional-focus ring changes are reported and authorized by r5.
- Derived chrome geometry: CornerGap is defined once in ButtonTokens; BarEdgeInset, IconSpacing, PillBottomInset, and CornerRowHeight derive from it. Pinned trace uses the shared window thickness/radius and clipping. No duplicate corner-gap formula was found.

## Scope and plan check

In plan, including the explicitly approved additions in r2-r5 and continuation briefs, except the behavioral defects above. The broader pad changes are authorized by r4/r5 despite the original card's narrower scope. The reported positional fallback and logical-tree focus discovery serve the rework requirements. No unrelated setting/default change, Model/Editor dependency, native call, or new control construction directly in ShowResident/HideResident was found. The pre-existing fresh-note-on-show route still calls existing navigation/chrome updates.

Focus restoration retains named/indexed discovery and uses Tab navigation when captured focus was keyboard-visible; choice names normalize the selected suffix. Sidebar host-size subscriptions unsubscribe on detach. No added item/history comments were found in the focused motion, Settings-control, and bar files. The earlier sample search-tag finding is fixed in SettingsWindow.Experimental and covered by the current checks.

## Unproven risks

- Anim.Run captures its TopLevel and checks cancellation rather than owner detachment; most row, selection, sidebar, and pager tweens lack detach/close cancellation. Normally they finish within their short duration; retention when a native window stops delivering frames was not measured.
- RebuildWithFocus posts a callback that reads the then-current page without a generation/closed guard; intervening rebuild/page replacement could apply older captured state or focus to a later tree. No concrete UI ordering failure was reproduced.
- LookFade.Capture does not dispose a newly allocated bitmap if snapshot.Render throws; no rendering failure was induced, so this is not claimed as a demonstrated leak.

## Checks run

- Read the item card, r2-r5 briefs and r3b/r4b/r5b continuations, cumulative implementer reports, earlier review, and supplied gate; inspected the requested product diff, focused surrounding implementations, shared callers, and relevant selftest assertions.
- Reviewed HEAD `b1d02ce22c48c84bd0f295f66523f1bf75236c12` against `refactor/A40-ui-library`. `git diff bfecad089e6a514186d41501d6283aa8a57229e2 HEAD -- product` is empty, so the supplied gate covers the reviewed product tip.
- Supplied gate evidence: GATE PASS; build 0 warnings/errors; SELFTEST PASS; 92 contracts (90 pass, 1 manual, 1 deferred). These are supplied results, not a fresh build/selftest in this review.
- Fresh offline checks: `TOKENS PASS`; `PLATFORM-SEAM source guard: 0 violations in 169 files`; `CONTRACT PASS`.
- Findings use the skill's exact-code-path proof option. No product files were edited, no app was launched, and no branch switch, commit, or merge occurred. No temporary build/probe directory was created.

VERDICT: rework
