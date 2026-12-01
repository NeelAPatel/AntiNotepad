# A40d-toggles-inputs-r3: hand-test fixes (40 px spacing, visible color switch)

Rework round of `A40d-toggles-inputs`. Tier Medium, unchanged. Builders: Claude Sonnet subagents, atomic commits per part (user override on the card).

## Why this round
User hand test, 2026-11-30, dev copy beside lab, after r2:
- "toggle doesnt seem to work, or atleast i cant tell the difference unless you tell me where to look." (Control colors)
- Chrome button size 40: "messes up spacing, as shown in picture"; "settings menu's icon and spacing doesnt change"; "lost the equidistant spacing". Picture: in the pad top row only the Hide button grows to 40 px while search, split, pin and settings stay 32 px; the Settings window's close X also stays 32 px.
- "Everything else seems right but not completely sure."

## Change to the plan
- r3a: every icon-button box in chrome follows `ButtonTokens.Box` (pad top row, bottom bar buttons that are icon buttons, Settings window header buttons such as Close, other `UiButton`/`Kit.IconButton` icon buttons with the default size), with the gaps between neighbors equal and unchanged in value (same spacing token between all buttons, no mixed 32/40 in one row). Pager arrows, count button, slot dots stay out only if they cannot follow; state exactly which.
- r3b: Experimental page: under "Control colors" add a small live sample strip (a TextField with placeholder text, a SegmentedControl with a selected and an unselected option, a UiToggle, a SliderField) so the difference is visible on the page, and make each row's description say where to look ("Look at: field borders, slider track, muted labels"). Confirm a change repaints the sample and the open Settings page immediately.

## Files
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/Theme/ChromeTokens.cs`
- `product/AntiNotepad/SelfTest/Controls.ChromeBox.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `docs/design-contract.md`
