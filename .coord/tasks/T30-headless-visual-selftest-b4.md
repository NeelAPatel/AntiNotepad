# T30-headless-visual-selftest-b4: hit area, selected pixel, same-render backdrop, tint proof

Role: terra, small follow-up to b3 (same files, rules, work folder). Read `.coord/reports/T30-headless-visual-selftest-b3.md` first. Offline only; reuse `build/T30-headless-visual-selftest-check` and `build/T30-scratch-proof` (do not delete).

## Do
1. **Hit area.** b3's probe returned null. Fix the probe, not the product: after the window is shown and pumped, take a point in the row button's own coordinates, convert with `TranslatePoint(point, window)`, and call `window.InputHitTest(pointInWindowCoords)` (it takes coordinates relative to the TopLevel; the result must be a visual inside that row's button). Check 1 px inside a row face hits that row's button, 1 px outside the rail's right edge does not hit any sidebar button. First print the raw result types for both points on unchanged product, then assert. If it still returns null after the window is shown and `Dispatcher.UIThread.RunJobs()`, try `window.GetVisualAt(point)` and say which works.
2. **Selected pixel.** b3 read `#e4ceb89e` vs expected `#e4ccb498` (differences up to 6). Rounding of premultiplied alpha explains a few steps; use tolerance 8/255 per channel, state why in a comment, and keep a check that selected differs visibly from rest (at least 6/255 in one channel).
3. **Same render.** Read backdrop and face from one bitmap (one render, two pixels), not two renders.
4. **Fix-naming.** The existing `settings-rail-edges` contract is not mine to change; the new rail row's failure texts must name the likely fix for hit area and pixels too.
5. **Tint proof**, scratch copy only: with the hit check working, make the sidebar tint border hit-testable (`IsHitTestVisible = true`) and show red then green. If it does not change any hit result, say so and say what mutation does (for example a transparent overlay border on top of the row, hit-testable); prove that one instead.

## Done means
Build 0 warnings; `--selftest` `SELFTEST PASS` three times (paste the three lines and new-row seconds); both design scripts pass; proofs pasted.

## Report
`.coord/reports/T30-headless-visual-selftest-b4.md`: 1 Summary, 2 Change list, 3 Checks run, 4 Proofs, 5 Deviations.
