# A40i-final-lab-check

Tier: Low · read-only side-by-side check, no product code
Parent: A40-ui-library (umbrella branch `refactor/A40-ui-library`, tip f4134ba8)

## Request
A40 manager, 2026-12-02: guide the user through a full side-by-side of the finished A40 umbrella dev build against the Control Lab build out101, family by family; record every mismatch in the user's words; turn mismatches into small fix children (or "after A40" for design changes) before the umbrella merges to dev. Deferred per-child lab comparisons (A40d user, 2026-11-30) land here.

## Setup
- Umbrella: `tools/dev.ps1` from the umbrella worktree (slot dev copy, own data folder). Control preview page: Settings rail, "Control preview" (dev builds). Experimental tab: Control colors (Lab / Stricter contrast), Chrome button size (32 / 40 px).
- Lab: `control-lab/out101/ControlLab.exe` (side-session notes of the top chat).
- Never the installed copy.

## Known open items (note as "known", not new)
Menu polish (animation, responsiveness, hero cells, disabled rows/icons too light); shortcut-take dialog not on Dialog; DEV/slot/mode chips not on Badge; unproven A40f notes.

## Checklist (look at in both apps, same theme)
States for every family where they apply: rest, hover, press, Tab focus ring (Tab only, not on click), disabled (whole control at 50%, fades), selected, light and dark theme, Reduce motion on/off, chrome size 32 vs 40 px.

1. **Buttons and tooltips (A40c):** Filled / Outline / Text / Icon buttons, amber accent, press scale, tooltip delay, placement and fade.
2. **Toggles, segments, chips, fields, slider (A40d):** toggle knob travel and colors; segment selection (no bold-width shift); chips; text and number fields (bottom accent line on focus, search/dismiss glyphs); slider thumb and track; arrow keys inside groups.
3. **Dropdown, list rows, menus (A40e):** dropdown face height, popup width = face, row 32 px, selected row tint plus hover wash; pad right-click menu.
4. **Settings kit (A40f):** cards, rows, sub-rows (indent 52), expandable sections, sidebar selection bar, tab bar, page transition, Fluent Regular 20 px icons with Filled pin.
5. **Status and feedback (A40g):** badge, progress bar and ring (moves under Reduce motion), dialog (save prompt), toast (Warning = yellow tinted pill, close button), saved label unchanged.
6. **A40h spot check:** Settings and pad look as before Kit removal; nothing missing.

## Results
| # | Family | Result | User's words | Fix |
|---|---|---|---|---|
| 1 | Buttons and tooltips | mismatch | "When i move my mouse away from most elements, the animation doesnt occur to fade out its hovered state back to normal. it kinda hangs in the air then snaps away. ... I think it doesnt happen in the lab." Otherwise: "rest matches". | A40j-hover-exit-fade (likely shared across families; every control has an exit handler, so the cause is in the fade, not a missing handler) |
| 2 | Toggles, segments, chips, fields, slider | match | "Match" | none |
| 3 | Dropdown, list rows, menus | mismatch | "Re: Drop down list menus > Still the same hover issue" Otherwise: "Rest matches". | A40j-hover-exit-fade (same cause as row 1) |
| 4 | Settings kit | mismatch | "settings box not following proper spacing rules and/or not aligned with the elements around it. In this case, not aligned with the width of the selected tab item for consistency" / "Lone button at the bottom not aligned either." / "40 px makes it worse and a lot of items get misaligned especially in the notepad's top/bottom bars. Makes the 40px experiment kind of pointless and 32 px can stay the default." / "But overall everything pretty much matches. Some hover state issues here and there" | A40k-settings-rail-align (search box and Control preview button span the same left/right edges as the sidebar items; screenshots at 32 px: search 24-229, item 41-211, button 32-155); 40 px chrome: open question, drop the option or fix it (waits on the user); hover: A40j-hover-exit-fade |
| 5 | Status and feedback | match | "Match" | none |
| 6 | A40h spot check | match | "Looks complete" | none |

## Outcome
Fixes found (user, 2026-12-02). Three families match (2, 5, 6); three share two fixes:
- **A40j-hover-exit-fade** (Medium): hover state lingers then snaps off instead of fading out like the lab; buttons, dropdown/list/menu rows, Settings. User: higher priority, before A40 concludes.
- **A40k-settings-rail-align** (Low): Settings sidebar search box and Control preview button align to the sidebar item edges. User: higher priority, before A40 concludes.
- **40 px chrome:** user: "leave 40px for now in experimental. its a low priority." No fix child; after A40.
- Known items not raised.
