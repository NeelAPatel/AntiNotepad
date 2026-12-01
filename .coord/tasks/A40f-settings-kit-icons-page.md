# A40f-settings-kit-icons-page: before / after icon proposal page

Read-only research plus one new static HTML file. Do NOT touch product code, STATUS, the card, or any file except `tools/playground/a40f-icons-lab.html` (and a throwaway script under `.coord/scratch/a40f-icons/` if needed). Never launch AntiNotepad. Offline; no downloads or installs.

Role: terra. Aim to finish in 25 minutes; write the report `.coord/reports/A40f-settings-kit-icons-page.md` (one short paragraph: what the page shows, how it was generated, anything not found).

## Why
The A40f item moved 20 pad-chrome icons from Segoe Fluent Icons to Fluent System Icons Regular 20 px (decision 16). The user wants to see each as before -> after | reason and, for icons that look divisive or hard to read, extra alternatives to pick from. User (2026-12-01): "give me additional icons that best represent the idea of the item as well such as Slot/Pinned notes --> main proposal + additional icons to potentially choose from. same for others if optically they seem divisive or not intuitive to understand."

## Data
- Before (Segoe Fluent Icons codepoints) and after (Fluent Regular codepoints, glyph names) for all 20: `git diff 222ffdcd HEAD -- product/AntiNotepad/Icons.cs` (rows Delete, NewNote, Back, Forward, Search, Split, KeepOnTop, KeepOnTopFilled, Settings, Hide, List, Grid, Stack, Close, Undo, Redo, SelectAll, Cut, Copy, Paste), with each icon's meaning text.
- Fonts: `product/AntiNotepad/Assets/Fonts/FluentSystemIcons-Regular.ttf` and `-Filled.ttf`. There is no name list; read glyph names and codepoints by parsing the TTF yourself (cmap and post table) with a small script (fontTools is not installed; do not install anything), to find alternatives by name (`ic_fluent_<name>_20_regular`).
- Segoe Fluent Icons renders from the system font in the browser: `font-family: "Segoe Fluent Icons"`.

## Page requirements (`tools/playground/a40f-icons-lab.html`, one self-contained file, no network fetches)
- The fonts load via `@font-face` from `/product/AntiNotepad/Assets/Fonts/FluentSystemIcons-Regular.ttf` and `-Filled.ttf` (the user serves the repo root over localhost, so root-relative URLs work).
- One row per icon: **before** glyph (Segoe) -> **after** glyph (Fluent, marked "main proposal"), its name and where it appears, a one-line reason (consistency with the Fluent family, 20 px grid, and so on), then a strip of **alternatives** (3 to 5 for icons that are divisive or not obvious; none needed for plain ones like Copy). Each glyph labeled with its Fluent glyph name and hex codepoint so the user can name a pick.
- Must have alternatives, at minimum: **Slotted / pinned notes** (the toggle that shows the permanent slots 1 to 9 next to the default stack of notes; currently Grid `ic_fluent_grid_20_regular`; offer things that read as numbered or pinned notes: grid variants, square multiple, notebook, library, tag or bookmark, pin-adjacent, number symbol, tab, board), **Stack of notes** (currently `stack`; offer layer or copy-like stacks), **Split**, **Hide**, **Keep on top** (regular and filled pin, plus alternatives), **List**, **Select all**, **Delete**, **New note**, **Close**.
- Show each glyph at 20 px inside a 32 px hit box on both a dark and a light swatch, side by side, and the pin once in its on state in an accent color (#F5A25B is fine as a stand-in).
- Plain, readable layout (the user reads many pages: short, scannable, a table-like grid), a short header explaining main proposal vs alternatives, and a legend at the top listing which icons changed.
