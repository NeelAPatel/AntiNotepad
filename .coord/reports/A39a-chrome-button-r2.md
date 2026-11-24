# A39a-chrome-button-r2 build report

## 1 Summary
Implemented Text, Count and Dot specifications and restored the legacy filled-icon boundary.

## 2 Change list
- `UI/Chrome/Buttons/ButtonSpec.cs:8`, `ChromeButton.cs:16` | model and construct variants, preserving shared button behavior | Plan step 2
- `Theme/ButtonTokens.cs:7`, `docs/design-contract.md` | register existing pager geometry and typography as button tokens | Plan step 1
- `UI/PadBar.cs:218`, `UI/PadWindow.Layout.cs:739` | route pager and text actions through variants | Plan step 3
- `UI/Kit.cs:91` | restrict legacy filled underlay to KeepOnTop | regression fix
- `SelfTest/Bar.cs:93` | check variants, actions, geometry and non-pin filled case | tests

## 3 Behavior changes
The compatibility wrapper again ignores `filled: true` for non-pin icons. No visible change intended for current callers.

## 4 Out-of-scope files
None.

## 5 Plan deviations
The requested cleanup of `build/A39a-chrome-button-check` was rejected by the execution policy; it remains. `build/A39a-chrome-button-review` was absent.

## 6 Checks run
Offline build: 0 warnings, 0 errors. Selftest: PASS; design dump SHA-256 `ac08aea9779b8398a054f60b94cc833a9d28df467850dd5e9d662d7b3f012c22`. Offline gate: PASS, including format, scope and token contract. `git diff --check`: pass.

## 7 Hand checks for the user
Check hover, press, rapid enter/exit, disable while hovered, keyboard focus, Pin and Slots; exercise pager count and all dot states, toast action and save-failure actions. No app was launched for this work.
