# A40f-settings-kit-r6 lens review

## Findings (proven)

None. Both r5 findings are fixed; no regression found in the two fixes.

- Palette labels: `product/AntiNotepad/UI/SettingsParts.cs:129` uses the preview palette's opaque Canvas; lines 143-147 now pass that same palette's Ink for both label endpoints and assign the resulting brush. `UI/Controls/Settings/SettingsSelectionFade.cs:108` interpolates those identical endpoints, so selected, unselected, and intermediate frames all retain the same readable ink, independently of the active window palette. The selection ring still uses the window accent and retains its fade.
- Leaving row: `product/AntiNotepad/UI/SettingsWindow.cs:668` builds Background, optional Tint, Scale. `UI/Motion/LayoutMorph.cs:213-215` now resolves the following stable key against the rebuilt card's direct rows. For Acrylic to Solid this returns new Scale, which `FindRowHost` recognizes by identity (lines 234-240). `InsertRowShell` inserts Tint's shell before Scale (lines 230-231), giving Background, separator, outgoing Tint, separator, Scale. The shell starts at Tint's captured height (line 212), shrinks to zero (lines 262-263), and completion removes it and its following separator (lines 271-273). Scale's vertical position consequently follows the shrinking shell rather than jumping ahead of it. Wrapped current rows are also handled by DirectRows and FindRowHost; a removed final row still uses the existing append path. The fix adds no state or deferred callback.

## Behavior changes check

Report's list vs the fixes: matches. Palette labels stay readable and disappearing middle rows shrink in place. Identical label endpoints intentionally remove the label color change while preserving ring animation.

Fresh numerical sweep of every chip's Ink against its Canvas, using the WCAG sRGB calculation in `Theme/Contrast.cs` and the card text minimum of 4.5:1 (`UI/Controls/Settings/SettingsPaint.cs:22`):

| Chip palette | Selected and unselected contrast |
|---|---:|
| Paper | 13.5313:1 |
| Snow | 14.2717:1 |
| Sage | 12.4278:1 |
| Ink | 13.5561:1 |
| Midnight | 13.8974:1 |
| Graphite | 12.8523:1 |
| High contrast light | 21.0000:1 |
| High contrast dark | 21.0000:1 |

All eight pass. Active-window light/dark and accent choices cannot change these label/canvas pairs because neither endpoint nor the chip canvas reads the active window palette.

## Scope and plan check

In the r6 brief's bounds. Reviewed only the two r5 findings and the fixes' immediate paths, including selection interpolation, row hosting, separator cleanup, and changed palette selftest expectations. No unrelated change identified within these fixes; this is not a new review of the cumulative item.

## Unproven risks

- No additional risk identified within these fixes. Live appearance and frame-by-frame row positioning were not exercised in this offline review.

## Checks run

- Read the item card, r6 brief/report, r5 review, and lens-review skill; inspected the focused implementations and relevant selftest assertions.
- Confirmed branch `refactor/A40f-settings-kit`, tip `abdd4985d93535cce88db6455705d96b2e709d91`. Requested `git show HEAD -- product` is empty because HEAD is the r6 documentation commit; inspected the product hunks in its parent `ba4d71b0` and the current files instead.
- Fresh PowerShell numerical contrast sweep parsed all eight palette definitions; asserted eight entries and ratio >= 4.5 for every entry: PASS. Both label endpoints are identical, so the result covers selected/unselected states and interpolation.
- Exact-code-path verification of outgoing Tint insertion, shrinking, and cleanup: fixed as described above. Existing selftest checks Tint height/opacity/removal and Background position, but does not assert Scale position; the row-order conclusion here comes from the source path, not that selftest.
- Changed palette selftest expectations now use targetPalette.Ink for seeded and midpoint label colors. The current selftest is not an exhaustive eight-palette contrast sweep; the fresh numerical check above supplies that review coverage.
- `git diff --check`: PASS. No fresh build or selftest run; no supplied gate result is presented as independently rerun.
- No product files edited, temporary build/probe directory created, app launched, or branch switch, commit, or merge performed. Only this review report was written.

VERDICT: accept
