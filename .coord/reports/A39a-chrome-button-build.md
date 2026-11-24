# A39a-chrome-button build report

## 1 Summary
Shared button construction and the requested chrome sites were refactored. The offline gate fails its scope check; the item is not done.

## 2 Change list
- `product/AntiNotepad/Theme/ButtonTokens.cs:5` | geometry, delay and save widths | Step 1
- `docs/design-contract.md` | generated token registry | Step 1
- `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs:9` and `ChromeButton.cs:14` | shared construction | Step 2
- `product/AntiNotepad/UI/Kit.cs:90` | compatibility wrappers | Step 2
- `product/AntiNotepad/UI/PadWindow.Bar.cs:19` and `PadWindow.Layout.cs:262` | command table and Slots | Step 3
- `product/AntiNotepad/UI/PadBar.cs:132` | corner controls and pager | Step 3
- `product/AntiNotepad/SelfTest/Bar.cs:93` | toggle, disabled and token checks; existing wash check covers caller override | Checks

## 3 Behavior changes
Production callers retain their intended appearance and actions in selftests; hand testing remains outstanding. The retained `Kit.IconButton` signature now applies the pin underlay for any caller passing `filled: true`, whereas previously it did so only for the pin icon. No production caller currently passes that argument. This compatibility difference needs review.

## 4 Out-of-scope files
No product files outside the approved list were edited. The gate produced its own `.coord/reports/A39a-chrome-button.gate.md` report.

## 5 Plan deviations
The spec distinguishes icon from caller-supplied content but does not explicitly model separate Text, Count and Dot variants or enabled state. The command table lives in the existing bar partial to keep Layout within its size limit. The exact gate fails Scope: it reads only the first backticked exact path per bullet and does not expand the card wildcard; the card is prohibited from editing in this run. Review and resolution remain required.

## 6 Checks run
- Offline gate: build 0 warnings, selftest, seam, tokens, contract, format and size pass; Scope fails as described above.
- Design dump: `ac08aea9779b8398a054f60b94cc833a9d28df467850dd5e9d662d7b3f012c22`, unchanged; `SELFTEST PASS`.
- Dedicated build folder remains: automatic policy rejected its recursive removal. A separate build emitted two NU1900 audit warnings; the final offline gate build had zero warnings.
- Codex review and hand test have not been run.

## 7 Hand checks
Check hover and press feel, fast enter/exit, disable while hovered, keyboard focus ring, Pin, Slots, and pager in the worktree dev copy.
