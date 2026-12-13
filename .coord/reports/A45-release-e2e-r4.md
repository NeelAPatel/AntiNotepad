# A45-release-e2e-r4 report

## Summary
Partial: sidebar wash change written; editor menu reopen remains unresolved.

## Change list
- RowButton now refreshes its wash when pointer-over, pressed, or effective enabled state changes, and paints a pressed wash only while hovered. Used by Settings sidebar, Settings items and TabBar.

## Behavior changes
- Sidebar root cause, source-based and likely: the old event handlers read button properties during pointer events, including tunnel press/release before the button updates its state, and do not observe later property changes. Drag behavior has not been reproduced or verified. The selection tint is a separate intentional layer.
- Menu root cause, partial inference: PadMenu creates a fresh flyout on ContextRequested; the styled popup includes a transparent shadow margin, while Avalonia's documented light-dismiss setting can consume outside clicks. The exact native event path and same-position cause are unverified. The documented pass-through setting applies to all dismissal clicks, so enabling it could change left-click behavior. No menu fix was made.

## Out-of-scope files
None changed.

## Plan deviations
Step 2 remains incomplete: no verified approach yet preserves left-click and submenu behavior while reopening on right-click. No build or gate was run; this partial change needs Claude's build and selftest after the menu fix.

## Contracts
No contract changed and no capability check added; real pointer behavior needs a hand test.

## Lens review
Not run.

## Checks run
Offline source and installed Avalonia API documentation inspection; git diff --check passed before the final small edit. No compilation, selftest, gate or live UI test.

## Hand checks
Drag across and away from sidebar rows, including release and cancellation; check Settings items and TabBar, disabled rows and keyboard focus. Once menu work is completed, check repeated right-click at the same and different editor locations, left-click outside, Escape, submenus and opening speed.
