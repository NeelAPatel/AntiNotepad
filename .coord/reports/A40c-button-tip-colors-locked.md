# A40c colors: LOCKED spec (user, 2026-11-30)

Supersedes the "Open" list in `a40c-colors-decision.md`. The user said "25% is right, lock in all these colors". Source pages in `build/a40c-colors/` (git-ignored; checkpoint `_checkpoints/2026-11-30-locked/`): `index.html` (Filled), `syntax.html`, `stage.html`, `today.html`, `bench.html`.

## 1. App colors
Today's product colors stay (Palette.cs roles, heading rainbow in Colorizers.cs). Nothing else in the palette changes except what is listed below.

## 2. Filled button (option F), text is `#111111` in dark and in light-with-pastel
- **Dark palettes:** states are rest, hover = rest mixed 24% toward white, pressed = rest mixed 12% toward black. Rest = the accent, lightened toward white only as far as needed so all three states reach 4.5 against `#111111`. Pink starts 6% toward white (less hot).
- **Light palettes:** same state rules as dark (hover lighter, pressed darker), text `#111111` (not white). Rest = the accent lifted to a pastel by **25%** (OKLCH lightness toward .86, chroma toward at most .09), then lightened further only if a state falls under 4.5.
- The raw accent used elsewhere (focus ring, caret, link, switch) stays unchanged.
- All 22 cases (high contrast excluded) pass 4.5; lowest 4.51.

Locked fills (rest / hover / pressed):

Light
| Accent | Today | Rest | Hover | Pressed |
|---|---|---|---|---|
| Paper default | #AF5B00 | #C67C40 | #D49B6E | #AE6D38 |
| Snow default | #2F7CF6 | #5193FD | #7BADFD | #4781DF |
| Sage default | #4E8A5B | #649F70 | #89B692 | #588C63 |
| Amber | #D9822B | #E2934A | #E9AD75 | #C78141 |
| Red | #E5484D | #EF6867 | #F38C8B | #D25C5B |
| Pink | #D6409F | #E163AE | #E888C1 | #C65799 |
| Violet | #8E4EC6 | #A977D8 | #BE98E1 | #9569BE |
| Indigo | #3E63DD | #6688EB | #8BA5F0 | #5A78CF |
| Blue | #0090FF | #4BA2FD | #76B8FD | #428FDF |
| Teal | #12A594 | #3DB5A4 | #6CC7BA | #369F90 |
| Green | #46A758 | #61B66E | #87C891 | #55A061 |

Dark
| Accent | Today | Rest | Hover | Pressed |
|---|---|---|---|---|
| Ink default | #FFA554 | #FFA554 | #FFBB7D | #E0914A |
| Midnight default | #82AAFF | #82AAFF | #A0BEFF | #7296E0 |
| Graphite default | #9DA5B4 | #9DA5B4 | #B5BBC6 | #8A919E |
| Amber | #D9822B | #D9822B | #E2A05E | #BF7226 |
| Red | #E5484D | #E96165 | #EE878A | #CD5559 |
| Pink | #D6409F | #DC5FAF | #E485C2 | #C2549A |
| Violet | #8E4EC6 | #A978D3 | #BE98DE | #956ABA |
| Indigo | #3E63DD | #6B88E5 | #8FA5EB | #5E78CA |
| Blue | #0090FF | #0090FF | #3DABFF | #007FE0 |
| Teal | #12A594 | #12A594 | #4BBBAE | #109182 |
| Green | #46A758 | #46A758 | #72BC80 | #3E934D |

(Palette-default rows use the palette's own accent; Paper/Ink defaults shown are the lab accents `#AF5B00` / `#FFA554`, the product accents are `#D9822B` / `#F2B84B`. Snow, Sage, Midnight and Graphite become paper tones, so their rows apply to the accent dots, not to separate palettes.)

## 3. Code blocks (fenced) and `code` notes
- Dark: pure **One Dark Pro**: text `#ABB2BF`, comment `#7F848E`, keyword `#C678DD`, function `#61AFEF`, string `#98C379`, number/constant/attribute `#D19A66`, type `#E5C07B`, operator/regex/escape `#56B6C2`, variable/property/tag `#E06C75`.
- Light: **One Light, darkened** by OKLCH lightness only until each token reaches 4.5 on the light panel (comment 3.0). Exact One Light fails (13 of 16 tokens too pale).
- Panel (only for fenced blocks, never behind Code-mode notes): settings toggle **Current** (body ink at 9% dark / 6% light over the canvas) or **New** (dark: black at 21% over the canvas, see-through, about `#161514` on Ink; light: same as Current). Default New.

## 4. Other locked items
- Badges: slot ink as text on a see-through wash of the same slot color; no Sticker/Soft.
- Comments in notes: dark about 3.4 contrast (more muted), light about 4.15.
- Settings model: Mode (System / Light / Dark), Palette set, Paper tone (From palette + Warm, Cool, Green, Rose, Grey, Snow, Sage in light; Midnight, Graphite in dark), Main accent.
- High contrast light and dark are removed.

## 5. Still to watch (not decisions)
- Light-mode Today weak spots (Faint 2.4, Done, h3, Amber accent as text) from `today.html`.
- Exact fidelity needs the dev copy over a wallpaper (product palette override).
