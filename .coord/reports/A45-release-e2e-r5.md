# A45-release-e2e-r5 report

## Summary
Written: the editor flyout watches for a right press over its editor and requests a fresh flyout. Confidence is limited: the native popup and light-dismiss event paths have not been exercised, so the one-click behavior and preservation of other menu behavior still need a hand test.

## Change list
- PadMenu attaches temporary tunnel handlers to the editor's window and the main flyout's popup root when the flyout opens. A right press whose screen position is inside the editor hides the old flyout and posts a new one. Handlers are removed on close.
- Popup events originating in a separate submenu root are left to Avalonia. The stock light-dismiss pass-through setting is unchanged.

## Behavior changes
- Intended: a right press over the editor, including the main popup where it overlaps the editor, closes the editor menu and opens a new one at the pointer. The new flyout uses the entries captured when the original menu was opened.
- Left presses, Escape, app bar menus and Settings menus are not intercepted. Right presses on the main menu where it overlaps the editor now trigger reopening. Actual routing, focus, submenu interaction and pointer placement are unverified.

## Out-of-scope files
None changed by this round.

## Plan deviations
None in implementation scope. The proposed event routes and timing could not be verified against a running UI in this offline run; the fix is not a demonstrated hand-test pass.

## Contracts
No contract changed and no capability check added. Native pointer routing requires a hand test.

## Lens review
Not run.

## Checks run
Inspected editor menu code and installed Avalonia 12.1.4 API documentation for popup dismissal, top-level lookup and coordinate conversion. No build, selftest, gate or live UI test; Claude will run the build and checks. `git diff --check` passed.

## Hand checks
Right-click repeatedly at the original point, at other editor points including on the main menu, and near editor/window edges. With a submenu open, exercise its items and right-click outside it. Check left-click dismissal, Escape, menu item activation, keyboard menu use and opening speed. Check both display scaling and an editor near the screen edge.
