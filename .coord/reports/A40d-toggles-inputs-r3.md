# A40d-toggles-inputs-r3 report (Claude Sonnet build; report by the item chat)

## 1 Summary
Hand-test fixes after r2. Two atomic commits, each built (0 warnings) and `--selftest` PASS.

## 2 Change list
| Part | What |
|---|---|
| r3a | `Kit.IconButton` size defaults to `ButtonTokens.Box` at creation; Settings Close X and `Kit.PanelHeader` close follow the 40 px setting; Settings window restyles when the size changes (`_builtBox`); new `SelfTest/Controls.ChromeBox.cs` builds the real pad top row at 40 and 32 and checks equal size and spacing |
| r3b | Experimental page: live sample strip (TextField, SegmentedControl, two UiToggles, SliderField, inert) under Control colors; rows say where to look; `ApplyExperimental(S)` also runs at the start of `AfterSet`; selftest flips the setting and asserts a field border changes lab to strict and back |

## 3 Behavior changes
Settings Close X and panel-header close follow 40 px. Experimental page shows the sample strip. The ordering suspicion (Settings rebuild before the pad applies Strict) was checked and is not real: `SettingsService.Update` runs `Changed` synchronously before the rows rebuild.

## 4 Out-of-scope files
`UI/Kit.cs`, `Theme/ChromeTokens.cs` (two sample widths), `SelfTest/UI.cs` (one line), new `SelfTest/Controls.ChromeBox.cs`.

## 5 Plan deviations
Could not reproduce "only Hide grew" in the top row: code gives every top-row button the same box and one `Spacing`, and a selftest confirms it. The user's screenshot may show a hover box or a stale copy; recheck after relaunch. Sample slider uses value 20 so thumb margins stay on tokens.

## 6 Contracts
No new rows (selftest checks added).

## 7 Review
Small diffs, build and selftest verified per part; covered by the final gate.

## 8 Checks run
Per part build 0 warnings, `--selftest` PASS with isolated `ANTINOTEPAD_DATA`. Gate: see card.

## 9 Hand checks
Settings > Experimental: flip Control colors and watch the sample strip and the find box border. Flip Chrome button size to 40: top row buttons all 40 with equal gaps, Settings close X also 40.

## 10 Lab match
Unchanged from r2 (`.coord/reports/A40d-toggles-inputs-r2.md`).
