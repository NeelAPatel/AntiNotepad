# A45-release-e2e-r5-review lens review

## Findings (proven)
None.

## Pending rows
None proven.

## Behavior changes check
Matches the r4 and r5 reports: RowButton observes effective enabled, hover and pressed properties, and suppresses a pressed wash off the row; PadMenu intercepts right presses within the editor and reuses the captured entries. The reports disclose the changed main-menu right-click behavior and the unverified routing. RowButton.Create's three callers are SettingsSidebar, SettingsItem and TabBar; their click, focus and selection wiring is unchanged, and a disabled row's wash is cleared on effective-enabled change. Actual pointer behavior remains unverified.

## Scope and plan check
The two reviewed diffs serve the r4 and r5 briefs; no unrelated hunks found. The r5 brief requires a fresh menu while preserving other input and submenu behavior: the captured entries are remapped into a new flyout, but their state is not rebuilt. Whether that produces a user-visible stale entry in an attainable interaction remains unproven. No new pointer capability check or CONTRACTS row was added; the reports identify hand testing as necessary. The user reported right-click passed; the card says the sidebar retest is not yet reported.

## Unproven risks
- A separately generated ContextRequested after the handled press could open another flyout; the available source does not establish Avalonia's native event sequence.
- A submenu has a separate popup root, so its right presses do not reach the main popup handler; dismissal and reopen behavior with submenus open needs a hand check.
- Reopening reuses MenuEntry values and closures; selection, undo availability, or captured conversion line numbers may become stale if editor state changes while the menu remains open (PadContextMenu.cs:14-33, PadMenu.cs:48).
- The deferred reopen and SkinFlyout's additional deferred show may race with later input or detachment; no live event timing was tested.
- Handler removal depends on Closed firing; normal Closed removes both registered handlers, but native dismissal and lifetime paths were not exercised.

## Checks run
- Read the card, r4/r5 briefs and reports, stop rules, gate report, both diffs, and the relevant menu and RowButton callers. No live UI, port or screen checks; no build or selftest run in this review.
- Existing r5 gate reports build and selftest PASS at 6443608b; the two reviewed files have no changes between that commit and current HEAD 98a9d283. This does not independently verify the gate or live behavior.
- PadMenu's Closed handler removes the same Pressed delegate from the window and popup roots; submenu roots are deliberately excluded by the root check. The button property handler is owned by the button itself, not a longer-lived publisher.

VERDICT: accept
