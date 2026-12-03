# A40d-toggles-inputs: Toggles, Slider, Number entry and Text input as library controls

Tier: Medium · new library families, Settings controls, lab match
State: accepted
Branch: `refactor/A40d-toggles-inputs` in `.claude/worktrees/refactor/A40d-toggles-inputs` (off `refactor/A40-ui-library` 0efa966; merges back `--no-ff`)
Overrides: user, 2026-11-30: Claude Sonnet and Haiku subagents (no Opus) build round r2 instead of Codex (Codex usage limit); atomic commits per part; Codex review resumes when available. Normal rule: Codex implements.
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463
Parent: A40-ui-library manager chat, local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Children
None.

## Request
User via A40-ui-library, 2026-11-28/30: move Toggles, Slider and Number entry, and Text input from the Control Lab into `UI/Controls/` so a toggle, segmented control, chip, text field, number field or slider is one short spec call; fix the segment bold-width shift (decision 9); lab decisions 1-32 incl. L1-L16 (disabled = whole control .5 fading 160 ms; focus ring Tab-only 83 ms; text and number bottom accent line; Fluent 20 px glyphs; 32 px hit, 40 opt-in; one selected-tint token; Marks.Stroke 1.5; arrow keys in groups). Standing rule (2026-11-29): Lab match table in Plan, Codex report section 10, Check re-runs, Hand test side by side with lab build out101.

## Findings
- **Kind and why:** feature (library move). The lab approved these families (decisions 9, 11-13, 20, 27-32); Settings still uses hand-built `Seg`, `Toggle`, `Kit.Toggles` and stock TextBox styles.
- **Now:** `Seg` (15 callers) shifts width on select (bold swap, `SettingsParts.cs:254`); `Toggle` 17 callers; `Kit.Toggles` 1; text boxes: Settings find, `ReadOnlyPath`, `SearchOverlay` (pad; left alone). No number or slider control exists. Tokens lack `Marks.Stroke` 1.5, selected tint .30/.24, Fluent Search/Dismiss 20 px.
- **Where / Risk:** visible Settings change (contiguous segments, bottom-line fields); `Seg` slide memory across row rebuilds; number and slider have no caller; contrast sweeps.
- **Tier:** Medium confirmed. No pad path, so no pad baseline; Settings open-time line instead.
- **Source:** Codex scout `A40d-toggles-inputs-audit`; detail, lab table and product table: `.coord/reports/A40d-toggles-inputs-findings.md`.

## Plan
- **After:** `UI/Controls/Toggles/`: `UiToggle`, `SegmentedControl` (contiguous, reserved bold width, arrow keys, 83 ms wash, Tab-only 83 ms ring), `ChipGroup` (wrapping multi-select); each a `Spec` plus pure `Paint`. `UI/Controls/Inputs/`: `TextField` (bottom accent line, Fluent Search/Dismiss 20 px, clear wash 83 ms), `NumberField` (min, max, step, Enter/Esc), `SliderField` (150 px track, optional ticks). Disabled = whole control .5, 160 ms fade; text field keeps grey fill and muted text. New `Theme/Marks`, `ToggleTokens`, `FieldTokens`, `Paint.SelectedTint`. `Seg`, `Toggle`, `Kit.Toggles` callers move, then the three are deleted; Settings find and path boxes use `TextField`; `Kit.InputStyles` TextBox styles and the Opacity .5 scrollbar style are removed (stock Fluent bar, decision 23).
- **Must not change:** show/hide path, `SearchOverlay`, palette values, setting behavior and stored values.
- **Scope questions:** answered 2026-11-30: a dev-only preview page shows all six controls for the side-by-side (opened from Settings in dev-slot builds only, never in the installed copy; nothing added to show/hide; deleted in A40h unless A40e-g reuse it). Chips = wrapping multi `ChipGroup`; checkbox and radio not built (no caller).
- **Test plan:** `SelfTest/Controls.Toggles.cs`, `Controls.Inputs.cs` (each <= 400 lines): every Spec builds; segment same width selected or not; no duration literal in `Controls/`; 83 ms the only hover; 4.5:1 text and 3:1 marks over 8 palettes x accents; contract rows, `-Write`. Settings open-time line from the dev log before and after. Preview page builds every Spec in all states. Hand test: dev build and preview page beside lab `out101\ControlLab.exe`.
- **Lab match:** table in the findings report ("Lab constants"); Codex section 10 re-reads every row from `lab\Proposed`; any mismatch is rework.
- **Gates:** build 0 warnings; `--selftest`; `tools/gate.ps1 -Task A40d-toggles-inputs -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`; Codex review; contract `-Write`.

## Files
- `.coord/tasks/A40d-toggles-inputs.md`
- `docs/design-contract.md`
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/Theme/FieldTokens.cs`
- `product/AntiNotepad/Theme/Marks.cs`
- `product/AntiNotepad/Theme/Paint.cs`
- `product/AntiNotepad/Theme/ToggleTokens.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Controls.Inputs.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `tools/size-exceptions.tsv`
- `product/AntiNotepad/UI/Controls/Inputs/FieldChrome.cs`
- `product/AntiNotepad/UI/Controls/Inputs/FieldPaint.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberSpec.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderSpec.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextFieldSpec.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipSpec.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedSpec.cs`
- `product/AntiNotepad/UI/Controls/Toggles/TogglePaint.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggleSpec.cs`
- `product/AntiNotepad/Theme/ControlContrast.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Theme/ChromeTokens.cs`
- `product/AntiNotepad/Model/Settings.cs`
- `product/AntiNotepad/Model/SettingsService.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/SelfTest/Controls.ChromeBox.cs`
- `product/AntiNotepad/SelfTest/Design.cs`

## Contracts
New rows: segment same width selected or not; one hover duration (83 ms); text and number focus is a bottom line; disabled is whole-control .5.

## Approve
User, 2026-11-30: "approve. start building, prioritize codex use ... I expect it to work and look like the lab and schematics we planned." Dev preview page chosen for number field and slider (same day). Branch and worktree already exist (umbrella child), so `tools/approve.ps1` was not run.

Scope change, user, 2026-11-30 (after the review): "i want to say match whatever colors i decided last. I would fold in Experiments tab into A40d's build as well." Round r2 (`.coord/tasks/A40d-toggles-inputs-r2.md`): lab-raw colors by default, an Experimental Settings tab with Control colors (Lab / Stricter contrast) and Chrome button size (32 / 40 px).

## For Codex
Role: director (gpt-6.1-sol; Sol orchestrates, Luna and Terra subagents write), because the work splits into parallel parts with shared tokens first. Branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, the Files, the findings report. Read every lab constant from `.coord/scratch/a40d-lab/proposed` (copy of lab `labProposed`), never memory. Offline only; never launch AntiNotepad. Order: (1) tokens and `Marks`, `Paint.SelectedTint`, Fluent Search/Dismiss 20 px; (2) in parallel `Toggles/`, `Inputs/`, `ControlsPreview`; (3) migrate Settings callers, delete `Seg`, `Toggle`, `Kit.Toggles`, `InputStyles` TextBox and scrollbar styles; (4) selftests, contract rows, docs; (5) section 10 Lab match, re-read row by row. Optical: Codex cannot see the screen, so add selftest layout probes (measured sizes, bounds, positions of each control vs lab constants); the Claude chat does the visual check. Report `.coord/reports/A40d-toggles-inputs.md` in template order plus section 10 "Lab match": `constant | product (file:line) | lab (file:line) | match`.

## Check
Verdict: accepted
- Gate (r1): build, selftest, tokens, contract, format, size pass; Survival FAIL on 3 A40c lines changed on purpose: `SelfTest/Design.cs` DesignHash (changes with any token change), `ButtonTokens.SelectedTintDark/Light` (now aliased to `Paint`, same values), `SettingsWindow` search glyph (replaced by `TextField`). Reasons accepted by the A40 manager, 2026-11-30; `survival.py` not edited.
- Review r1: Codex hit its usage limit; Claude reviewer instead (`.coord/reports/A40d-toggles-inputs.review.md`): VERDICT rework (pressed selected label flips dark; fades ignore reduced motion; stricter-than-lab colors). r2 in progress.
- Round r2 (Claude Sonnet/Haiku build, atomic commits b5358bd5, 29d94570, 42062c05): build 0 warnings, selftest PASS, gate PASS except Survival, which now lists 5 A40c lines changed on purpose: DesignHash, SelectedTint alias, search glyph, plus the top-row icon buttons and swap button (`PadWindow.Layout.cs`, `PadWindow.Bar.cs`) now sized by `ButtonTokens.Box` (Experimental 40 px). Reasons accepted by the A40 manager for the first three; the last two are the same class. Review r2 (Claude Sonnet, `.coord/reports/A40d-toggles-inputs-r2.review.md`): accept, 4 minors. Codex review of A40d still pending when its limit lifts.
- Bounds: within plan except the r2 scope change the user gave (lab colors, Experimental tab); out-of-Files edits justified in the reports.
- Tidy-up: 22 commits folded into 8 (card, library plus Settings, three r2 product commits, two r3 product commits with contract and size fixes folded in, reports and reviews); catch-up onto the umbrella tip done by the rebase.
- Final gate at the tidied tip (tip before this note): build 0 warnings, selftest, seam, tokens, contract, format, size PASS; Survival FAIL with 7 A40c lines changed on purpose, all accepted by the A40 manager: `Design.cs` DesignHash (changes with any token), `ButtonTokens` SelectedTint (aliased to `Paint`, same values), `SettingsWindow` search glyph (now `TextField`), `Kit.IconButton` two lines (size now follows `ButtonTokens.Box`), `PadWindow.Bar.cs` swap button and `PadWindow.Layout.cs` top-row buttons (sized by `Box`). Scope WARN: r2 and r3 files are in their round briefs, not the card Files list.
- Pending: Codex review of A40d (Codex hit its usage limit). Claude Sonnet reviews stand in: r1 rework (fixed), r2 accept (`.coord/reports/A40d-toggles-inputs-r2.review.md`), r3 accept (`.coord/reports/A40d-toggles-inputs-r3.review.md`). A Codex check can run later on the umbrella.
- Deferred: full side-by-side lab check moved to board row "A40-final-lab-check" after A40h (user and A40 manager, 2026-11-30). Settings open-time before/after line not taken (needs a live run).


## Hand test
User, 2026-11-30, first test (dev Blue beside lab out101): "toggle doesnt seem to work, or atleast i cant tell the difference unless you tell me where to look." "this button works, but messes up spacing" (Chrome button size 40: Settings menu icon and spacing do not change; lost equidistant spacing). "Everything else seems right but not completely sure." Misses: r2 size reached only some buttons and never the Settings Close X (cause code, caught by hand test, should have been caught by a selftest of the whole row); the color switch had no visible sample (cause plan, caught by hand test). Fixed in r3 (selftest builds the real top row at 40 and 32; sample strip on the Experimental page).
User, 2026-11-30, retest after r3: "matches the lab to a degree. I'd rather see the controls being used in the real app to determine its legitimacy. Perhaps its better to let a40 finish as much as it can for all the controls --> deploy to app itself --> then check against lab?" Treated as: accept A40d now with the final side-by-side lab check deferred to the end of the A40 umbrella (after the controls are used in the real app); reported to the A40 manager.
