# A40c-button-tip-r4: locked Filled colors and the lab's final answers

Rework round of `A40c-button-tip` (`docs/loop.md`). Read the item card `.coord/tasks/A40c-button-tip.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: worker, because paint, tokens, motion and tooltips change together.

## Why this round
Round 3 proved that lab fills cannot reach 4.5:1 for many accents. User, 2026-11-30, in the color study chat: option F, colors LOCKED ("25% is right, lock in all these colors"). Spec: `.coord/reports/A40c-button-tip-colors-locked.md` (section 2 and its hex table are the expected values). Reference math (git-ignored): `build/a40c-colors-ref/` (`core.js` OKLCH `toOk`/`okHex`, `mix`, ratio; `app.js` `lightPastel`, `tuneF`, `fillsF`). Do not read it from memory; port it.

## Change to the plan
Supersedes round 3 (its uncommitted edits in `Theme/Contrast.cs`, `ButtonPaint.cs`, `SelfTest/Controls.Buttons.cs` are replaced; drop `OnAccent` multi-fill picking if nothing else uses it).
1. **Filled fills, one pure function** (new `Theme/FilledFill.cs`, no UI references): from an accent and mode return rest, hover, pressed. Dark: hover = rest 24% toward white, pressed = rest 12% toward black, rest = accent lightened toward white only as far as needed so all three states reach 4.5 against `#111111` (Pink starts 6% toward white). Light: same state rules, rest = accent lifted 25% (OKLCH L toward .86, chroma toward at most .09), then lightened further only if a state is under 4.5. Text is `#111111` in both modes (token in `ButtonTokens`). Works for any accent, including custom ones.
2. Palette values stay (Paper `#AF5B00`, Ink `#FFA554` stay as approved). The raw accent elsewhere (focus ring, caret, link, switch) is unchanged. High contrast palettes are being removed in a later item; do not touch them, but exclude them from the sweep.
3. Lab final answers (out101, `control-lab`): icon-only radius 4 and icon 20 px; hit box 32 default, 40 opt-in; focus ring 83 ms fade, Tab only; one selected-tint token (.30 dark, .24 light); tooltip shows on keyboard focus and on disabled controls (ShowOnDisabled); shortcut gap measured, 16; disabled = whole control 50% opacity fading 160 ms (already built). Re-read each constant from the lab files for the Lab match table.
4. Hover wash timing stays 83 ms; Filled press stays instant.

## Files
- `product/AntiNotepad/Theme/FilledFill.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Theme/Contrast.cs`
- `product/AntiNotepad/Theme/TooltipTokens.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonStyle.cs`
- `product/AntiNotepad/UI/Controls/GlyphIcon.cs`
- `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.Tooltips.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `docs/design-contract.md`
- `tools/size-exceptions.tsv`

## Done means
Offline checks only (`docs/agents.md`).
- Selftest: all 22 locked rows (11 light, 11 dark) match the hex table in the spec within 1 per channel, every state at least 4.5:1 against `#111111`, lowest about 4.51; a custom accent also passes; no text-color change between states; no 167 ms hover left.
- Lab match table (section 10 of the report) re-read from the lab files for every constant in item 3.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip-r4 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` passes. Contract: `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`; never raise a size max.

Report: `.coord/reports/A40c-button-tip-r4.md`, in the card's report format.
