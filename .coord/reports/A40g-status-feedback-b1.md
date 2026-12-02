# A40g-status-feedback-b1

## 1 Summary
Incomplete. Stopped after repeated MSB3026 file-lock retries while a selftest held the check output DLL. Do not treat this as review-ready.

## 2 Change list
Ported initial badge and progress paint, tokens, controls, preview and contract checks. The last edits have not completed a build or selftest.

## 3 Lab-match table

| Constant | Product file:line | Lab file:line | Match |
|---|---|---|---|
| Badge Dot, Count, Label, motion, Attach | UI/Controls/Status/Badge.cs | .coord/scratch/a40g-lab/Badge.cs | Ported; line-by-line verification pending |
| Badge color and paint | Theme/BadgePaint.cs, Oklch.cs | .coord/scratch/a40g-lab/BadgePaint.cs | Ported; contrast sweep not completed |
| Progress bar and ring, motion and tone | UI/Controls/Status/UiProgressBar.cs, ProgressRing.cs | .coord/scratch/a40g-lab/Progress.cs | Ported; verification pending |
| Progress tone | Theme/ProgressPaint.cs | .coord/scratch/a40g-lab/Progress.cs | Ported; verification pending |

## 4 Out-of-scope files
No intended out-of-scope source changes. Existing untracked .coord/tasks/A40g-status-feedback-b1.md was left alone. Build and restore generated output in obj and build.

## 5 Deviations
Preview does not yet show both light and dark palettes. Coding-standard formatting and summaries need work. Timer reattachment, count accessibility updates, and all animation behavior need review. Required failure injection and full lab-match line references remain undone. The design hash is unknown. No status/card edits, branch operations, commits, or installed-app interactions were made.

## 6 Checks run
Offline restore succeeded. An intermediate build passed with 0 warnings before the last test changes. Selftest did not complete and was interrupted after the follow-up build repeatedly failed to copy the DLL held by that selftest. The follow-up build failed with MSB3026/MSB3027/MSB3021. dotnet format failed because named-pipe access was denied. Cleanup of build/A40g-status-feedback-check was rejected by command policy; the folder remains. No mutation test was run.
