# A51-hover-helper-r7 report

1. Dropdown preview: the new headless test failed with disabled wash alpha 28 (expected 0), then passed after the ChoiceField fix (1/1).
2. Shared table: a temporary change to PointerState's enter handling made all three table cases fail on missing hover; after restoration, 3/3 passed. `git diff -- product/AntiNotepad/UI/Controls/PointerState.cs` was empty.

| Control | Click and stay | Drag off and release | Parent disable while hovered |
| --- | --- | --- | --- |
| Number up | Pass | Pass | Pass |
| Number down | Pass | Pass | Pass |
| RowHighlight | Pass | Pass | Pass |
| Text field | Hand test | Hand test | Hand test |
| Clear button | Hand test | Hand test | Hand test |
| Slider | Hand test | Hand test | Hand test |
| Dropdown | Hand test | Hand test | Hand test; forced preview separately passes |

The four remaining controls' table cases were not completed in this run. Check these on screen, including how text focus affects its wash, the clear button after it becomes visible, and the slider and dropdown while interacting. Also retain the item's planned hand test and the listed toggle fade gap.

3. Guard: a temporary `PointerEntered` / `+=` split across lines failed with an unlisted `Lists/ChoiceField.cs` site; after restoration it passed (1/1). Exact allowlist equality remains.
4. Toast: added `toast-press-clears`; the self-test checks held and drag-off release paint in light and dark with routed pointer events. Existing headless input tests exercise the actual pointer journey. Self-test output: `CONTRACTS: 131 rows, 129 pass, 1 manual, 1 deferred`; `SELFTEST PASS`.

Product change: suppress forced dropdown hover while effectively disabled. Test and contract code also changed. Build passed; full headless suite: 58 total, 0 failed. `git diff --check` passed. Gate was not run as instructed; the item chat runs it and the planned review.
