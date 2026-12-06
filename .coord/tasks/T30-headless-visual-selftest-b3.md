# T30-headless-visual-selftest-b3: finish the rail checks and proofs

Role: terra, continuing b2 (same files, rules, work folder). Read `.coord/tasks/T30-headless-visual-selftest-b2.md` and `.coord/reports/T30-headless-visual-selftest-b2.md` first.
Goal and rules unchanged. Work here only, offline, build into `build/T30-headless-visual-selftest-check`.

## What b2 found and what changes
- A shown, non-activated Settings window makes synthetic hover work (face alpha 0 to 28) and the exit fade ticks: `[34:28, 62:18, 92:8, 125:0]`. That is a working fade; my "rest by 100 ms" deadline was too tight for a pump of about 30 ms per step. The product is fine.
- New fade rule: after exit, pump for up to 300 ms; require the first sample still above rest, at least one sample strictly between hover and rest, values non-increasing, and rest reached by 300 ms. Print the samples. Slow gaps over 60 ms are printed as `SLOW FRAME`, never a failure. The same shape for enter if cheap.
- Do not stop at the first doubtful check: do all of step 1 (edges and equal row gaps, hit area, fade, pixels), drop only a check you show unreliable on unchanged product (two runs, numbers in the report), then do the three proofs.
- The b2 experimental run once reported `SELFTEST FAIL` with an uncaptured detail. Run the final selftest three times and paste each result line; if any fails, capture the failing row name and text.

## Do
1. `SelfTest/Visual.Rail.cs` and contract rows (`SelfTest/Contracts.cs`, item `T30-headless-visual-selftest`, note "none: checks only") with the shown Settings window: edges and equal row gaps (reuse the existing edge numbers); hit area (`InputHitTest` 1 px inside a row face hits that row's button; 1 px outside the rail edge does not); fade as above; pixels at rest, hover and selected within 2/255, expected value composed over a backdrop pixel read from the same render outside the face. Failure texts name the likely fix. Time the new rows alone; under 2 s.
2. Proofs on a scratch copy only, never committed, each red then green with the failing line pasted: (a) A40k bug: search box and preview button margin without `SidebarInset`; (b) `Transitions` removed from the sidebar face (fade check must fail); (c) sidebar tint made hit-testable, only if a check can see it, else say so.

## Done means (offline only)
Build 0 warnings; `--selftest` `SELFTEST PASS` three times; both design checks pass; proofs pasted.

## Report
`.coord/reports/T30-headless-visual-selftest-b3.md`: 1 Summary, 2 Change list, 3 Checks run, 4 Proofs, 5 Deviations.
