# A45-release-e2e-r4: fix the stuck sidebar highlight and the right-click reopen

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Read the item card first: its "For Codex" section still applies unless this file says otherwise.

Tier: High
Role: terra, because the user approved Terra at medium effort for these two fixes

## Why this round
User's hand walk, 2026-12-13: "If i click and drag any of them [Settings tabs], its hover wash (and i think two
washes??) gets left behind until i move my mouse over them." And: "Right click menu in all apps if you right click in
the same place it just clears the old one and relaunches quickly. here you cant. Rightclick --> opened --> rightclick in
same exact spot; nothing happens; right click in a different spot, old one closes thats it". The user chose "Fix both".

## Change to the plan
Find the root cause of each in the code before changing it. The causes named below are guesses from reading, not
reproduced; say in the report what you found.

1. Settings sidebar rows (`UI/Controls/Settings/SettingsSidebar.cs`, `UI/Controls/Buttons/RowButton.cs`): after
   pressing on a row and dragging over others, no row may keep a hover or pressed wash unless the pointer is on it.
   Guess: `RowButton` refreshes the wash only on enter, exit, press and release, so it reads stale state during a drag;
   following the button's `IsPointerOver` and `IsPressed` changes would cover every path. `RowButton` is shared, so
   check its other users keep working.
2. Editor right-click menu (`UI/PadMenu.cs`, `UI/Controls/Menus/SkinFlyout.cs`, `Editor/PadView.cs`): while the menu is
   open, a right-click over the editor, at the same spot or elsewhere, closes it and opens a fresh one at the pointer,
   in one click, as Windows apps do. Guesses: the flyout's transparent shadow margin sits under the pointer
   (`HorizontalOffset` in `SkinFlyout`), and light dismiss swallows the press elsewhere. Left-click outside, Escape and
   submenus behave as before. The menu must not get slower to open.

Do not change motion, styling or the swipe code. Do not build if the sandbox denies the compiler pipe, and do not ask to
leave the sandbox; Claude builds and runs the selftest and gate afterwards.

## Files
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`
- `product/AntiNotepad/UI/PadMenu.cs`
- `product/AntiNotepad/UI/Controls/Menus/SkinFlyout.cs`
- `product/AntiNotepad/Editor/PadView.cs`
- One `product/AntiNotepad/SelfTest/` file, only if a small capability check can cover a fix without a real pointer.

## Done means
Offline checks only.
- Both changes are written; the report names each root cause, how sure you are, what was compiled or run and what was
  not.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Fix the stuck sidebar highlight | No wash stays on a row the pointer left |
| 1 | A | 2 | main | Fix right-click while the menu is open | It reopens at the pointer in one click |

Report: `.coord/reports/A45-release-e2e-r4.md`, in the card's report format.
