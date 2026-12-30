# UI checklist

Read this before building or reviewing any change the user can see. It holds the user's current answer for each rule. If an older note, lab file or research page disagrees, this page wins. Exact values live in the token files and [design contract](design-contract.md); named looks live in the [intent library](intent/README.md).

**How to use it.** Builder: in the report, list each check that applies as `pass`, `fail` or `not checked`, with the evidence (selftest name, `file:line`, or a picture). Reviewer: test those claims against the diff. Never mark a look or feel as passed from reading code alone; write `not checked` and name the hand check.

**Match first.** Before drawing anything, find the closest control in `product/AntiNotepad/UI/Controls` and reuse it. A new look needs an approved lab.

## Layout
1. Edges and columns line up: icons, labels and trailing controls each share one line across rows.
2. Nothing moves when a value, weight or state changes. Reserve the widest label; never show selection by making text bold.
3. Nested corners: inner radius = outer radius minus the padding between them, never under 2.
4. Icons are centered by eye in their button, drawn at 20 px, never scaled inside a template. Checks and chevrons use the shared `Marks`, line thickness 1, to match Fluent Regular icons at 12, 16 and 20 px (only the 24 px set uses 1.5; measured from Microsoft's icon files, 2026-12-30). The app still draws 1.5 until an approved item changes it.
5. Corners: buttons, fields and rows 4; tiles, chips, cards and popups 8; dialogs 12.
6. The whole cell is clickable, not only the text: at least 32 px, 40 where there is room and the user asked for it.
7. Rows in a list have no dead gap between them. Put the space inside the row. *(added 2026-12-30)*
8. Try a very long name, and a number that gains a digit. Nothing overlaps, shifts or loses its button. *(added 2026-12-30)*
9. Content that scrolls out of sight sideways fades at both edges, each only while more lies that way.

## States
10. Check rest, hover, pressed, keyboard focus, selected, disabled, and selected plus hover, in light and dark.
11. Hover never hides the color underneath. Selected tint is one layer, the hover wash is a second layer on top.
12. Hover and pressed follow the control's properties (`IsPointerOver`, `IsPressed`), not only pointer events, so nothing sticks after a drag or when the window hides.
13. Only one layer draws the hover wash.
14. Selected: segmented controls use a sliding tint; tiles, chips and swatches use a ring; tabs and the sidebar use a sliding 3 px bar. A switched-on icon button gets an accent tint and a colored glyph. Tint strength is .30 dark, .24 light.
15. Disabled: the whole control at 50% opacity, fading over 160 ms, with no hover. Text fields also get a flat grey fill and muted text. Use `IsEffectivelyEnabled`, because a parent can disable the control.
16. Focus: Tab and arrow keys show the ring in Settings, menus and dialogs; a click never does. Typing in the editor never draws a ring, and Tab or Shift+Tab there never moves focus out of the note. Text fields, number boxes and dropdowns show a 2 px accent line at the bottom instead of a ring.
17. Color is never the only signal. Text contrast is at least 4.5:1, marks 3:1.
18. Filled buttons: text is always `#111111`; hover is 24% lighter, pressed is 12% darker (`FilledFill`).

## Motion
19. Hover and press both fade in and out over 83 ms, on every control (press decided 2026-12-30). Dropdowns, chips, segmented controls and some others still press instantly until an approved item changes them. Things that appear or move take 167 ms and leave in 83 ms or at once. Use the tokens, never a new number.
20. Reverse any animation halfway: it continues from where it is and never jumps to an end first. This includes focus rings and rapid repeat clicks. *(added 2026-12-30)*
21. Animate edges that touch from one calculation per frame, never two animations with different lengths.
22. Put strength in the color's alpha, never in a brush's `Opacity`; that flashes a bright wrong frame.
23. Changing the theme or accent makes one change of look. It does not set off every hover and state fade. *(added 2026-12-30)*
24. Closing, hiding or leaving a page ends its animations and timers. Nothing is left on screen or fires later.
25. Reduce motion: slides, expands and bars snap; short show and hide fades stay; progress bars and rings keep moving.
26. Showing and hiding the pad stays fast ([speed baseline](speed-baseline.md)). Never make the user wait for an animation.

## Menus, dialogs and toasts
27. A popup is the right size the first time it opens, has equal padding on all sides, and never clips its shadow.
28. Moving the pointer diagonally into a submenu does not close it. *(added 2026-12-30)*
29. Dialog: Esc cancels, Tab stays inside, focus returns to what opened it, and a click outside does nothing.
30. Toast: the action and the X are optional, but a toast that stays until closed always has an X. Warnings use the Alert yellow.

## Stock controls
31. Restyle the stock control. Never replace its template if that loses behavior such as text selection, arrow keys or scrolling.
32. Scrollbars are the stock ones, unchanged.

## Adding a check
Add one only when the user asks, or when the same miss reached the user twice. Change the existing line rather than adding a second one on the same subject.
