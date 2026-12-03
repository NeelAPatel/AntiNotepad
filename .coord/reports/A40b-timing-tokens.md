# A40b-timing-tokens

## 1 Summary

Moved the tooltip delay and three toast durations into `Motion/TimingTokens.cs` without changing the visible timings. Added the `MotionTokens.HoverWash` alias for the existing 83 ms value, the Motion-to-UI layer check, selftest assertions, and the approved coding/design guidance. Build and selftest passed. The exact gate command failed its Scope step because the task branch is based on the A40 umbrella branch and the Files list groups paths in a way the gate parser does not recognize. A parent-base loose-scope run passed with Scope warning.

## 2 Change list

| File:lines | What | Plan line |
| --- | --- | --- |
| `product/AntiNotepad/Motion/TimingTokens.cs:1-11` | Added tooltip 450 ms and toast 1300/2400/7000 ms tokens. | Centralize timing values. |
| `product/AntiNotepad/Motion/MotionTokens.cs:15` | Named the existing 83 ms value `HoverWash`. | Name the hover standard. |
| `product/AntiNotepad/Theme/ButtonTokens.cs:1-23` | Removed the tooltip delay member and updated the file summary. | Remove button timing token. |
| `product/AntiNotepad/UI/Chrome/Buttons/ChromeButton.cs:125` | Read the tooltip delay from `TimingTokens`. | Move tooltip consumer. |
| `product/AntiNotepad/UI/PadWindow.Layout.cs:75,770` | Use named default/action/brief toast durations. | Move toast durations; name the initial interval. |
| `product/AntiNotepad/SelfTest/Bar.cs:126-128` | Assert all four timing values, absence of the old member, and `HoverWash == 83`. | Selftest timing tokens. |
| `product/AntiNotepad/SelfTest/Layers.cs:48` | Added the `Motion` must not reference `UI` rule. | Enforce layer boundary. |
| `.claude/rules/coding.md:54-56` | Added the three approved control conventions. | Coding guidance. |
| `docs/design-contract.md:17,88` | Named `TimingTokens` and the 83 ms hover standard; regenerated the token registry, removing the old button delay row. | Design contract. |

## 3 Behavior changes

Tooltip and toast durations remain 450, 1300, 2400, and 7000 ms. `PadWindow`'s initial toast timer interval is now the named 2400 ms default instead of the unused 2600 ms initializer; `Toast` resets the interval before each use. No pad-path logic changed.

## 4 Out-of-scope files

No implementation file outside the written Files list was changed. The gate treated `product/AntiNotepad/SelfTest/Layers.cs` and `docs/design-contract.md` as out of scope because each is grouped with another path inside a single backticked bullet, which its parser reads as one combined path.

## 5 Plan deviations

- The Contracts section requests a new `CONTRACTS` row in `SelfTest/Contracts.cs`, but that file is missing from the approved Files list. It was not changed; the promise is documented and its values are checked by `BarChecks`.
- The requested gate command (`-Task A40b-timing-tokens -Offline`, default base `dev`) failed Scope on 11 inherited A40/A39 files. Against the branch's approved parent, `refactor/A40-ui-library`, strict Scope still flagged the two grouped paths above. With `-Base refactor/A40-ui-library -LooseScope -Offline`, the gate completed with `GATE: PASS` and `Scope: WARN`.
- The manual check folder `build/A40b-timing-tokens-check` remains with 68 copied dependency files. The two recursive-delete attempts were rejected by execution policy as `blocked by policy`; `dotnet clean` removed the app build outputs but left those dependency copies.

## 6 Contracts

Timing values are single-sourced in `TimingTokens`; the `BarChecks` assertions passed. The requested `SelfTest/Contracts.cs` row remains pending because it is outside the approved Files list.

## 7 Lens review

Worker self-review: checked the diff and changed call sites. No independent lens reviewer was run for this worker task.

## 8 Checks run

- `dotnet build product/AntiNotepad -c Debug -o build/A40b-timing-tokens-check -p:NuGetAudit=false`: passed, 0 warnings and 0 errors.
- `build/A40b-timing-tokens-check/AntiNotepad.exe --selftest`: passed, `SELFTEST PASS`; `LAYERS Motion->UI 0 refs`.
- `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`: passed.
- `pwsh -NoProfile -File tools/gate.ps1 -Task A40b-timing-tokens -Offline`: failed Scope; all build, selftest, seam, tokens, contract, format, loop-lint, and size checks passed.
- `pwsh -NoProfile -File tools/gate.ps1 -Task A40b-timing-tokens -Base refactor/A40-ui-library -LooseScope -Offline`: `GATE: PASS`, with Scope warning; remaining checks passed.
- `git diff --check`: passed.

## 9 Hand checks for the user

None (not visible).
