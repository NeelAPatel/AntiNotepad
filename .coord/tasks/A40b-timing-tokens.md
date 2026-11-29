# A40b-timing-tokens: one home for UI timing values (first child of A40-ui-library)

Tier: Low · tokens-tooling (constants moved, values unchanged, no pad-path logic change)
State: accepted
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463
Branch: `refactor/A40b-timing-tokens` in `.claude/worktrees/refactor/A40b-timing-tokens` (off `refactor/A40-ui-library`; made at Approve; merges back `--no-ff`, never to dev)
Overrides: none

## Request
User, 2026-11-28: approved the A40a structure plan (`.coord/tasks/A40-ui-library.md`); Master 8 asked to start A40b. Locked lab decisions 17, 18, 20.

## Findings
- **Kind and why:** process/tokens. Timing values are literals or live in a button token, so later controls cannot share them.
- **Now:** `ButtonTokens.TooltipDelayMs = 450` (`Theme/ButtonTokens.cs:23`), used once (`UI/Chrome/Buttons/ChromeButton.cs:125`) and asserted in `SelfTest/Bar.cs:126`. Toast durations are literals: `UI/PadWindow.Layout.cs:770` (7000 with action, 1300 brief, 2400 default) and an initial interval 2600 at `:75` that is replaced before every use. `MotionTokens` already has `Win11Faster` 83. No `TimingTokens` exists. No rule stops `Motion` from referencing `UI`.
- **Where / Risk:** 4 product files plus selftest and two docs. Riskiest: the toast timer line on the show path of a toast; values stay identical, so no baseline needed. Gate: build, `--selftest` (layers, tokens step).
- **Source:** own scout.

## Plan
- **After:** `Motion/TimingTokens.cs` holds `TooltipDelayMs` 450 and `ToastBriefMs` 1300, `ToastDefaultMs` 2400, `ToastActionMs` 7000. `MotionTokens.HoverWash = Win11Faster` names the 83 ms standard (not used yet; A40c applies it). `ButtonTokens.TooltipDelayMs` is removed and its two users point at `TimingTokens`. `PadWindow.Layout.cs` reads the toast tokens (initial interval becomes `ToastDefaultMs`). New layer rule `Motion` must not reference `UI`. `coding.md` gains three lines (stock templates are restyled by resources, never replaced; a control is a `<Name>Spec` record plus a view; small satellite enums may share the Spec file). Contract Motion rule names `TimingTokens` and the 83 ms hover standard.
- **Expected time:** under an hour.
- **Must not change:** every duration and delay value; hover-in stays 167 for now; the Editor layer rule (its exception comes with the first `UI.Controls` type in A40c).
- **Scope questions:** None.
- **Test plan:** selftest asserts the four timing values and `HoverWash == 83`, that `ButtonTokens` has no delay member, and the new layer rule shows 0 refs. UI: None (not visible).
- **Gates:** build 0 warnings; `--selftest`; Tokens step (no new literals); design-contract check `-Write`.
- **Needs from you:** nothing.

## Files
- `product/AntiNotepad/Motion/TimingTokens.cs` (new)
- `product/AntiNotepad/Motion/MotionTokens.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/UI/Chrome/Buttons/ChromeButton.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`, `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs` (CONTRACTS row)
- `.claude/rules/coding.md`, `docs/design-contract.md`

## Contracts
Add one `CONTRACTS` row: timing values single-sourced in `TimingTokens`.

## Approve
User, 2026-11-28 (to the A40 chat): "Build A40b~h in subchats from this chat. You will now be A40's manager". A40b plan approved as written; build in its own sub-chat (Level 1, Parent: the A40 chat).

## For Codex
Role: worker (`docs/agents.md`), a small token move. Branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the Plan's "After"; no drive-by changes. Build into `build/A40b-timing-tokens-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A40b-timing-tokens -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline only.
- Done means: values unchanged, tests pass, build 0 warnings, `SELFTEST PASS`, gate passes.
Report `.coord/reports/A40b-timing-tokens.md` as in the template.

## Check
Item chat, 2026-11-28. Diff matches Plan After; all four values and the 83 ms hover standard unchanged. Build 0 warnings; `--selftest` PASS (Motion->UI 0 refs; CONTRACTS 53 pass incl. new timing-tokens-single-source row, added by this chat as the Contracts section required). Gate PASS vs `refactor/A40-ui-library` with `-LooseScope` (default base `dev` and strict scope fail on inherited A40 files and grouped Files paths, a parser limit, not drift). Lens review: Low tier, none. Hand check: none (not visible). Report `.coord/reports/A40b-timing-tokens.md`.
Verdict: accepted

## Hand test
none (not visible)
