# A40c-button-tip-r3

## 1 Summary

Implemented one mode-preferred or best-worst white/near-black Filled text color across all states. The required 4.5:1 is mathematically unattainable for 34 of the 72 palette/accent combinations under the specified colors and unchanged fills. The selftest and gate therefore fail; this round is not complete.

## 2 Change list

| File | Change | Plan |
| --- | --- | --- |
| `product/AntiNotepad/Theme/Contrast.cs` | Selects preferred ink only if it passes every supplied fill, otherwise chooses the white or #111111 ink with the best worst ratio. The one-fill caller remains supported. | Stable Filled ink. |
| `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs` | Selects ink using rest, hover and pressed fills for every state. Fill mixing remains unchanged. | One color per palette/accent. |
| `product/AntiNotepad/SelfTest/Controls.Buttons.cs` | Checks equality and 4.5:1 on all four states across 72 combinations; prints minimum and all failures. | Required sweep. |

## 3 Behavior changes

Filled ink no longer changes across states. The best available fixed ink still fails the required contrast for the combinations below. Ratios are the best worst-state ratios, using the requested white and #111111 candidates. Each entry in a palette group applies individually to every listed palette.

| Palettes | Accent | Best worst ratio |
| --- | --- | --- |
| Paper, Snow, Sage, High contrast light | #D9822B | 3.9624:1 |
| Paper, Snow, Sage, High contrast light | #E5484D | 3.9137:1 |
| Paper, Snow, Sage, High contrast light | #D6409F | 4.1231:1 |
| Paper, Snow, Sage, High contrast light | #0090FF | 3.5666:1 |
| Paper, Snow, Sage, High contrast light | #12A594 | 3.7641:1 |
| Paper, Snow, Sage, High contrast light | #46A758 | 3.8379:1 |
| Snow | default #2F7CF6 | 3.9365:1 |
| Sage | default #4E8A5B | 4.1093:1 |
| Ink, Midnight, Graphite, High contrast dark | #8E4EC6 | 3.6465:1 |
| Ink, Midnight, Graphite, High contrast dark | #3E63DD | 3.6270:1 |

A change to the fill range, ink treatment, or contrast requirement is needed to satisfy all constraints.

## 4 Out-of-scope files

None. The generated contract write produced no tracked change; no size maximum was changed.

## 5 Plan deviations

The requested passing contrast selftest and gate cannot be achieved while retaining the specified fills and candidate colors. The test remains failing to expose the issue.

## 6 Contracts

`tools/check-design-contract.ps1 -Write` completed. The shared button contract fails the new contrast assertion; the contract table script passes.

## 7 Lens review

No independent lens review was run on this worker pass. This addresses the stable-color concern in `.coord/reports/A40c-button-tip-r2.review.md`, but exposes the incompatible contrast requirement.

## 8 Checks run

- Debug build: PASS, zero warnings and errors.
- `--selftest`: FAIL, minimum 3.5666:1; all failures are identified above. Design hash unchanged.
- `tools/check-design-contract.ps1 -Write`: PASS.
- Requested offline gate: FAIL at Selftest; Build, Survival, Seam, Tokens, Contract, Format, Scope and Size pass; LoopLint skipped, Cleanup skipped after failure. Full result in `.coord/reports/A40c-button-tip-r3.gate.md`.
- `git diff --check`: PASS.

## 9 Hand checks for the user

Not run; offline-only brief. Item hand checks remain outstanding.

## 10 Lab match

| Constant | Product | Lab | Match |
| --- | --- | --- | --- |
| Filled 0/12/24% and white dark-mode / black light-mode endpoint | `Theme/ButtonTokens.cs:30`, `UI/Controls/Buttons/ButtonPaint.cs:42-51` | `Proposed/ProposedPaint.cs:11-12,32-34` | Match; Snow hover #296DD8 and pressed #245EBB selftest checks remain. |
| Filled ink preference | `Theme/Contrast.cs:41-49` | `Proposed/ProposedPaint.cs:30-31` | Intentional round-specific change: evaluates all state fills together; lab evaluates a single fill. |

Lab path: `C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_fdc34f74-a5e0-4f81-8dcc-558ec877a463/control-lab/lab/`.
