# A40d-toggles-inputs-r2: review fixes, lab colors by default, Experimental tab

Rework round of `A40d-toggles-inputs` (`docs/loop.md`). Read the item card `.coord/tasks/A40d-toggles-inputs.md` first (Plan, Files, Contracts, "For Codex" still apply unless this file says otherwise), then `.coord/reports/A40d-toggles-inputs.review.md` and `.coord/reports/A40d-toggles-inputs.md`.

Tier: Medium (unchanged; adds a Settings page and two settings)
Role: director (Sol orchestrates, Luna/Terra subagents write): five parts, shared color helper first. Offline only; never launch AntiNotepad; lab constants from `.coord/scratch/a40d-lab/proposed`.

## Why this round
Claude review verdict rework (`.coord/reports/A40d-toggles-inputs.review.md`) and the user's answers, 2026-11-30: "i want to say match whatever colors i decided last. I would fold in Experiments tab into A40d's build as well." The last color decisions are the lab-exact and A40c-locked ones (today's `Palette` roles unchanged; lab raw colors for field border, slider track, muted labels, knob). The user's standing rule (experimental-tab running list): ported changes the user will scrutinize get a live "Prod vs Lab" toggle in an Experimental tab.

## Change to the plan
1. **Bug 1 (major):** `OptionInk` in `TogglePaint.cs` must not change the selected label while pressed or hovered: judge contrast against the resting tint surface, ignore the transient wash (lab never changes the selected label). No hover or press color shift for labels, knob-off or other marks vs the lab.
2. **Bug 2 (major):** remove `decorative: false` from hover, focus and stepper fades (`UiToggle`, `SegmentedControl`, `ChipGroup`, `TextField`, `NumberField`, `SliderField`) so reduced motion snaps them (decision 8); fix `SelfTest/Controls.Toggles.cs:149-151` to assert the decision.
3. **Colors default = lab raw:** field border and slider track (Faint), placeholder (lab's own `EnsureOn(Faint, Surface, Mark 3)`), Muted labels, readonly text, tick labels, switch knob and accent marks use the lab's values exactly (`lab TextField.cs:27,39,70`, `NumberBox.cs:27`, `Slider.cs:22`, `SegmentedControl.cs:42`, `SelectionFace.cs:60-63`). The stricter paths (4.5:1 text, 3:1 marks) stay in the code behind one switch `ControlContrast.Strict` (new `Theme/ControlContrast.cs`, a static set from the setting, like `Anim.Reduced`), default off. Selftest sweeps both modes: Strict meets 4.5:1 and 3:1 on all 8 palettes x accents; default mode equals the lab raw colors (assert equality with the lab values for a sample of palettes) and records the lab's own contrast numbers instead of asserting 3:1.
4. **Experimental tab** (new Settings page `experimental`, last in the list, plain label "Experimental"): two settings, stored and persisted via `Settings.cs` and `SettingsService.cs` like other settings, change flags so it applies live:
   - **Control colors:** `Lab` (default) or `Stricter contrast` (`ControlContrast.Strict`).
   - **Chrome button size:** `32 px` (default) or `40 px` (the box only; the icon stays 20 px; `ButtonTokens.Target` 32 and `LargeTarget` 40 already exist). Pad chrome rebuild on change; nothing added to ShowResident/HideResident; run no pad baseline but state in the report how the size is applied.
   Rows use the library controls (`UiToggle` or `SegmentedControl`). The page puts a one-line note under each row saying what it changes. Add contract rows for both settings (default, persists, live apply).
5. **Minor:** pin the dev preview TextField width like the lab (`lab TextField.cs:29-30`); add the `settings-open` log and `PadWindow.Keys.cs` change to the report's Plan deviations.

## Files
- `product/AntiNotepad/Theme/ControlContrast.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Model/Settings.cs`
- `product/AntiNotepad/Model/SettingsService.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/Controls/Toggles/*.cs`
- `product/AntiNotepad/UI/Controls/Inputs/*.cs`
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Controls.Inputs.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `docs/design-contract.md`
- `tools/size-exceptions.tsv`

## Done means
Offline checks only.
- Pressed selected labels keep their color on every palette; hover and focus fades snap under Reduce motion (selftest asserts both).
- Default colors equal the lab raw values; Strict mode passes 4.5:1 text and 3:1 marks on all palettes x accents.
- Experimental tab builds, both settings persist, load with defaults when absent, and apply live (selftest).
- Report section 10 Lab match re-read, and a new section 11 listing which colors Strict changes versus lab (counts per class), so the user can judge the toggle.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A40d-toggles-inputs-r2 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` passes (Survival lines for DesignHash, SelectedTint alias and the search glyph are expected and agreed).

Report: `.coord/reports/A40d-toggles-inputs-r2.md`, in the card's report format.
