# A45-release-e2e-r5: right-click reopens the editor menu

Card: .coord/tasks/A45-release-e2e.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\A45-release-e2e

Read the item card first, then `.coord/reports/A45-release-e2e-r4.md`.

Tier: High
Role: terra, because the user approved Terra for this fix

## Why this round
User's hand walk, 2026-12-13: "Right click menu in all apps if you right click in the same place it just clears the old
one and relaunches quickly. here you cant. Rightclick --> opened --> rightclick in same exact spot; nothing happens;
right click in a different spot, old one closes thats it". Run r4 left this unfixed. The user chose "Yes, up to r5".

## Change to the plan
While the editor menu is open, a right-click over the editor, at the same spot or elsewhere, closes it and opens a fresh
one at the pointer, in one click. Left-click outside, Escape, submenus, menu items and opening speed behave as before.
Other menus (app bar and Settings) are not changed.

Idea to try, unverified: watch for the right button while the menu is open and close then reopen at the pointer. Two
cases differ: elsewhere, the press reaches the main window (the light dismiss overlay); at the same spot, the pointer is
probably on the popup's own transparent shadow margin (`HorizontalOffset` in `SkinFlyout`), so the press reaches the
popup window. Handling right-button events only, on those two roots, leaves left-click dismissal alone. Check this
against Avalonia 12's `FlyoutBase`, `Popup` and light dismiss behavior and use a better supported option if one exists.
If it cannot be done without changing left-click or submenu behavior, change nothing and say why. Detach any handler
when the menu closes.

Do not change motion, styling or the swipe code. Do not build if the sandbox denies the compiler pipe, and do not ask to
leave the sandbox; Claude builds and runs the selftest and gate afterwards.

## Files
- `product/AntiNotepad/UI/PadMenu.cs`
- `product/AntiNotepad/UI/Controls/Menus/SkinFlyout.cs`
- `product/AntiNotepad/Editor/PadView.cs`

## Done means
Offline checks only.
- The change is written, or the report says why not; the report says how sure you are and what was not run.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Fix right-click while the menu is open | It reopens at the pointer in one click |

Report: `.coord/reports/A45-release-e2e-r5.md`, in the card's report format.
