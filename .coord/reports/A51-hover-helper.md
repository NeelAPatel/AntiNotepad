# A51-hover-helper build report

**Stopped, incomplete:** the third-major-fix stop condition applies. Step 4 is incomplete; not ready for hand test or merge.

- Summary: the existing shared pointer helper and migrations remain in the tree. Restored initial selector-row paint and added a headless regression. The selected-row test failed before the fix (expected alpha not 0, actual 0) and passed after it.
- Behavior changes: toast action feedback was changed by the earlier run; its light/dark drag-away and pad journey had passed according to the brief. A newly reproduced regression affects the shared UiButton: with the pointer away, holding Space paints rest rather than pressed. `SharedButtonShowsKeyboardPressAwayFromPointer` fails with expected `#3d2b2a27`, actual `#002b2a27`. The observer reports rest on `Button.IsPressed` changes when `_over` is false, overriding UiButton's existing keyboard paint. This is separate from RowButton, whose earlier code also required pointer-over. No fix was attempted under the stop rule.
- Files: changed RowHighlight and HoverControlTests in this continuation. The existing item card, lab, tests and control changes were already present. No out-of-scope file intentionally changed.
- Deviations: the required per-control tests and mutation checks, toast contract and self-test, final guard audit and current gate remain incomplete. The inherited report noted that the shared harness does not extract all click and wait helpers.
- Contracts: `toast-press-clears` is not added. The brief reports an earlier passing gate; this continuation did not rerun it. A new failing test prevents claiming a passing gate.
- Lens review: **rework**. Besides the keyboard regression, the reviewer found that forced dropdown hover survives parent disable (`ChoiceField.cs:123`) and that the guard misses subscriptions split across lines (`HoverWiringGuard.cs:28`). Required coverage and the toast contract remain incomplete. Review was read-only; no review build or self-test was run.
- Checks run: test project build passed with 0 warnings after an initial test compilation error was corrected. `AttachedSelectedRowPaintsImmediately`: fail then pass, 1 test each. `SharedButtonShowsKeyboardPressAwayFromPointer`: fail, 1 test. No current self-test or gate run after these edits.
- UI checklist 10–23: 10 not checked on screen; 11 not checked; 12 pointer behavior not fully checked; 13 not checked; 14 not checked; 15 fail for forced dropdown hover on parent disable by code path; 16 not checked; 17 not checked; 18 not checked; 19 not checked; 20 not checked; 21 not checked; 22 not checked; 23 not checked. The selected-row test covers initial selected tint only; it does not establish appearance. Keyboard pressed shade fails as described above.
- Hand checks: not run. The planned light/dark drag-off, number hold, slider drag, focus, selection and animation checks remain outstanding.

## Whole item (written by the item chat after r7)
### Change list
- `UI/Controls/PointerState.cs` (new): one helper decides rest, hover, pressed, disabled.
- Shared button, row button, toast, toggle, segmented, chips, text field and clear, number, slider, dropdown and row highlight use it.
- Tests: `HoverControlTests*.cs`, `HoverJourney.cs`, `HoverWiringGuard.cs` (allow list, also split lines), shared pad setup in `PadHarness.cs`.
- Self-test row `toast-press-clears`.
### Behavior changes
- Toast action shows the pressed shade while held and clears after a drag off.
- A switch disabled while hovered or held clears its highlight.
- A dropdown's forced preview hover clears when its parent is disabled (preview only).
- A selected row painted on attach keeps its tint.
### Plan deviations (agreed with the user, 2026-12-31)
- Built in slices, up to r7.
- Text field and clear, slider and dropdown have no shared-table pointer case: hand test.
- Number, rows, text field and clear, slider, dropdown: no removal, mid-fade or separate fail proofs.
- Toggle mid-fade reversal test misses a jumping fade (listed gap).

