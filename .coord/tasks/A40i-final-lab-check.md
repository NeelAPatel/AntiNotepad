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
| 1 | Buttons and tooltips | pending | | |
| 2 | Toggles, segments, chips, fields, slider | pending | | |
| 3 | Dropdown, list rows, menus | pending | | |
| 4 | Settings kit | pending | | |
| 5 | Status and feedback | pending | | |
| 6 | A40h spot check | pending | | |

## Outcome
pending
