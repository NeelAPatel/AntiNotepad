# A40-ui-library: configurable UI and motion library (umbrella)

Tier: Medium (umbrella; each code child sets its own) · editor-feature
State: accepted
Branch: `refactor/A40-ui-library` in `.claude/worktrees/refactor/A40-ui-library` (cut 2026-11-28 from the A39 umbrella tip c9d3f4c; children merge back `--no-ff`, never to dev before the user says so)
Overrides: umbrella merges children before dev, as A39 (user, 2026-11-24)
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463

## Children
- A40b-timing-tokens
- A40c-button-tip
- A40d-toggles-inputs
- A40e-lists-menus
- A40f-settings-kit
- A40g-status-feedback
- A40h-retire-kit
- A40i-final-lab-check
- A40j-hover-exit-fade
- A40k-settings-rail-align
- A40l-motion-teardown

Queue, order, landed: `.coord/tasks/A40-ui-library-board.md` (on the umbrella branch).

## Request
User, 2026-11-26/27: "I think we should follow a proper Design Library's style. We have a folder called UI which can have various controls which all have their respective features. And then UI/Motion dictates our standardized motion timings etc. So down the road any new page or setting we add is just MyButton(x,y,z)." Then: "Separate A40-ui-library. Start with a subchat to plan out our directory structure as we did in I think A39a."
Goal: a control is one short spec call from the approved Control Lab (12 control sets, 25 locked decisions in `docs/research/control-library/`), with tokens and timings in one place. A39c and A39d wait on its Settings and menu pieces.

## Findings
Full Findings (what exists today, layer rules, conflicts with the design contract and `coding.md`): `.coord/reports/A40-ui-library-structure.md` on the umbrella branch.

## Plan
Full plan in the same report. Summary:
- **Tree:** `Theme/` (colors, sizes, per-family tokens), `Motion/` (every duration; new `TimingTokens`; shared with Editor), `UI/Motion/` (UI-only helpers), `UI/Controls/<Family>/` (the library: Buttons, Toggles, Inputs, Lists, Menus, Tooltips, Dialogs, Settings, Status, Navigation, Styles). A39a's `Chrome/Buttons` moves into `Controls/Buttons` (`ChromeButton` becomes `UiButton`). A39c's `UI/Kit/` becomes `UI/Controls/`.
- **Themes:** palette swaps only; controls draw only `Palette` roles; no skin record. Pure `<Name>Paint` files let `--selftest` sweep contrast over all palettes.
- **Layers:** `Controls` and `UI/Motion` may not reference feature UI or `Model`; `Motion` and `Theme` may not reference `UI`; Editor gets a narrow exception for `UI.Controls` and `UI.Motion`.
- **Order:** A40b timing tokens (Low), A40c button and tip, A40d toggles and inputs, A40e lists and menus (unblocks A39d), A40f settings kit (unblocks A39c), A40g status and feedback (all Medium), A40h retire Kit (Low).
- **Speed:** no control construction added to show/hide; pad-chrome steps run `tools/speed-baseline.ps1` before and after.
- **Not changed:** the installed copy; no new lab (only the Button re-check in A40c).

## Files
Umbrella roll-up: every path its children (and the A39a/A39b cut point) changed, generated from `git diff --name-only dev...HEAD` on 2026-12-03. Each child's own card holds its scoped list.
- `.coord/tasks/A40-ui-library.md`
- `.claude/rules/coding.md`
- `.coord/lessons.md`
- `.coord/reports/A39-modularity-audit.md`
- `.coord/reports/A39a-chrome-button-build.md`
- `.coord/reports/A39a-chrome-button-r2.md`
- `.coord/reports/A39a-chrome-button-r2.review.md`
- `.coord/reports/A39a-chrome-button.md`
- `.coord/reports/A39a-chrome-button.review.md`
- `.coord/reports/A40b-timing-tokens.md`
- `.coord/reports/A40c-button-tip-colors-locked.md`
- `.coord/reports/A40c-button-tip-findings.md`
- `.coord/reports/A40c-button-tip-finish.md`
- `.coord/reports/A40c-button-tip-r2.md`
- `.coord/reports/A40c-button-tip-r2.review.md`
- `.coord/reports/A40c-button-tip-r3.md`
- `.coord/reports/A40c-button-tip-r4.md`
- `.coord/reports/A40c-button-tip-r4.review.md`
- `.coord/reports/A40c-button-tip.md`
- `.coord/reports/A40c-button-tip.review.md`
- `.coord/reports/A40d-toggles-inputs-findings.md`
- `.coord/reports/A40d-toggles-inputs-lab.md`
- `.coord/reports/A40d-toggles-inputs-lens.md`
- `.coord/reports/A40d-toggles-inputs-r2.md`
- `.coord/reports/A40d-toggles-inputs-r2.review.md`
- `.coord/reports/A40d-toggles-inputs-r3.md`
- `.coord/reports/A40d-toggles-inputs-r3.review.md`
- `.coord/reports/A40d-toggles-inputs.md`
- `.coord/reports/A40d-toggles-inputs.review.md`
- `.coord/reports/A40e-lists-menus-findings.md`
- `.coord/reports/A40e-lists-menus-r2.review.md`
- `.coord/reports/A40e-lists-menus.md`
- `.coord/reports/A40f-settings-kit-b1.md`
- `.coord/reports/A40f-settings-kit-b2.md`
- `.coord/reports/A40f-settings-kit-b3.md`
- `.coord/reports/A40f-settings-kit-b4.md`
- `.coord/reports/A40f-settings-kit-b5.md`
- `.coord/reports/A40f-settings-kit-findings.md`
- `.coord/reports/A40f-settings-kit-icons-page.md`
- `.coord/reports/A40f-settings-kit-r2.md`
- `.coord/reports/A40f-settings-kit-r3.md`
- `.coord/reports/A40f-settings-kit-r4.md`
- `.coord/reports/A40f-settings-kit-r5.md`
- `.coord/reports/A40f-settings-kit-r5.review.md`
- `.coord/reports/A40f-settings-kit-r6.md`
- `.coord/reports/A40f-settings-kit-r6.review.md`
- `.coord/reports/A40f-settings-kit.md`
- `.coord/reports/A40f-settings-kit.review.md`
- `.coord/reports/A40g-status-feedback-b1.md`
- `.coord/reports/A40g-status-feedback-b1b.md`
- `.coord/reports/A40g-status-feedback-b2.md`
- `.coord/reports/A40g-status-feedback-b3a.md`
- `.coord/reports/A40g-status-feedback-b3b.md`
- `.coord/reports/A40g-status-feedback-findings.md`
- `.coord/reports/A40g-status-feedback-r2.md`
- `.coord/reports/A40g-status-feedback-r2.review.md`
- `.coord/reports/A40g-status-feedback.md`
- `.coord/reports/A40g-status-feedback.review.md`
- `.coord/reports/A40h-retire-kit-b1.md`
- `.coord/reports/A40h-retire-kit-b2.md`
- `.coord/reports/A40h-retire-kit-b3.md`
- `.coord/reports/A40j-hover-exit-fade.md`
- `.coord/reports/A40j-hover-exit-fade.review.md`
- `.coord/reports/A40k-settings-rail-align-b1.md`
- `.coord/reports/A40l-motion-teardown-r4.review.md`
- `.coord/reports/A40l-motion-teardown.md`
- `.coord/tasks/A39-modularity-audit-target-map.md`
- `.coord/tasks/A39-modularity-audit.md`
- `.coord/tasks/A39a-chrome-button-r2-review.md`
- `.coord/tasks/A39a-chrome-button-r2.md`
- `.coord/tasks/A39a-chrome-button-review.md`
- `.coord/tasks/A39a-chrome-button.md`
- `.coord/tasks/A39b-speed-baseline-arch-doc.md`
- `.coord/tasks/A40b-timing-tokens.md`
- `.coord/tasks/A40c-button-tip-r2-review.md`
- `.coord/tasks/A40c-button-tip-r2.md`
- `.coord/tasks/A40c-button-tip-r3.md`
- `.coord/tasks/A40c-button-tip-r4-review.md`
- `.coord/tasks/A40c-button-tip-r4.md`
- `.coord/tasks/A40c-button-tip-review.md`
- `.coord/tasks/A40c-button-tip.md`
- `.coord/tasks/A40d-toggles-inputs-audit.md`
- `.coord/tasks/A40d-toggles-inputs-r2.md`
- `.coord/tasks/A40d-toggles-inputs-r3.md`
- `.coord/tasks/A40d-toggles-inputs-review.md`
- `.coord/tasks/A40d-toggles-inputs.md`
- `.coord/tasks/A40e-lists-menus-r2.md`
- `.coord/tasks/A40e-lists-menus.md`
- `.coord/tasks/A40f-settings-kit-b1.md`
- `.coord/tasks/A40f-settings-kit-b2.md`
- `.coord/tasks/A40f-settings-kit-b3.md`
- `.coord/tasks/A40f-settings-kit-b4.md`
- `.coord/tasks/A40f-settings-kit-b5.md`
- `.coord/tasks/A40f-settings-kit-b6.md`
- `.coord/tasks/A40f-settings-kit-icons-page.md`
- `.coord/tasks/A40f-settings-kit-r2.md`
- `.coord/tasks/A40f-settings-kit-r3.md`
- `.coord/tasks/A40f-settings-kit-r3b.md`
- `.coord/tasks/A40f-settings-kit-r4.md`
- `.coord/tasks/A40f-settings-kit-r4b.md`
- `.coord/tasks/A40f-settings-kit-r5-review.md`
- `.coord/tasks/A40f-settings-kit-r5.md`
- `.coord/tasks/A40f-settings-kit-r5b.md`
- `.coord/tasks/A40f-settings-kit-r6-review.md`
- `.coord/tasks/A40f-settings-kit-r6.md`
- `.coord/tasks/A40f-settings-kit-review.md`
- `.coord/tasks/A40f-settings-kit.md`
- `.coord/tasks/A40g-status-feedback-b1.md`
- `.coord/tasks/A40g-status-feedback-b1b.md`
- `.coord/tasks/A40g-status-feedback-b2.md`
- `.coord/tasks/A40g-status-feedback-b3a.md`
- `.coord/tasks/A40g-status-feedback-b3b.md`
- `.coord/tasks/A40g-status-feedback-b4.md`
- `.coord/tasks/A40g-status-feedback-r2-review.md`
- `.coord/tasks/A40g-status-feedback-r2.md`
- `.coord/tasks/A40g-status-feedback-review.md`
- `.coord/tasks/A40g-status-feedback.md`
- `.coord/tasks/A40h-retire-kit-b1.md`
- `.coord/tasks/A40h-retire-kit-b2.md`
- `.coord/tasks/A40h-retire-kit-b3.md`
- `.coord/tasks/A40h-retire-kit.md`
- `.coord/tasks/A40i-final-lab-check.md`
- `.coord/tasks/A40j-hover-exit-fade-b1.md`
- `.coord/tasks/A40j-hover-exit-fade-review.md`
- `.coord/tasks/A40j-hover-exit-fade.md`
- `.coord/tasks/A40k-settings-rail-align-b1.md`
- `.coord/tasks/A40k-settings-rail-align.md`
- `.coord/tasks/A40l-motion-teardown-brief.md`
- `.coord/tasks/A40l-motion-teardown-r2.md`
- `.coord/tasks/A40l-motion-teardown-r3.md`
- `.coord/tasks/A40l-motion-teardown-r4-review.md`
- `.coord/tasks/A40l-motion-teardown-r4.md`
- `.coord/tasks/A40l-motion-teardown.md`
- `AGENTS.md`
- `docs/architecture.md`
- `docs/dependencies.md`
- `docs/design-contract.md`
- `docs/feature-register.md`
- `docs/speed-baseline.md`
- `product/AntiNotepad/AntiNotepad.csproj`
- `product/AntiNotepad/Assets/Fonts/FluentSystemIcons-Filled.ttf`
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/Model/Settings.cs`
- `product/AntiNotepad/Model/SettingsService.cs`
- `product/AntiNotepad/Motion/Anim.cs`
- `product/AntiNotepad/Motion/MotionTokens.cs`
- `product/AntiNotepad/Motion/TimingTokens.cs`
- `product/AntiNotepad/Program.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.ChromeBox.cs`
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs`
- `product/AntiNotepad/SelfTest/Controls.Inputs.cs`
- `product/AntiNotepad/SelfTest/Controls.Lists.cs`
- `product/AntiNotepad/SelfTest/Controls.Menus.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.cs`
- `product/AntiNotepad/SelfTest/Controls.Status.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Controls.Tooltips.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Icons.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/Motion.Teardown.cs`
- `product/AntiNotepad/SelfTest/Startup.cs`
- `product/AntiNotepad/SelfTest/UI.SaveFailure.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/Theme/BadgeColor.cs`
- `product/AntiNotepad/Theme/BadgePaint.cs`
- `product/AntiNotepad/Theme/BadgeTokens.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Theme/ChromeTokens.cs`
- `product/AntiNotepad/Theme/Contrast.cs`
- `product/AntiNotepad/Theme/ControlContrast.cs`
- `product/AntiNotepad/Theme/DialogTokens.cs`
- `product/AntiNotepad/Theme/FieldTokens.cs`
- `product/AntiNotepad/Theme/FilledFill.cs`
- `product/AntiNotepad/Theme/ListTokens.cs`
- `product/AntiNotepad/Theme/Marks.cs`
- `product/AntiNotepad/Theme/MenuTokens.cs`
- `product/AntiNotepad/Theme/Oklch.cs`
- `product/AntiNotepad/Theme/Paint.cs`
- `product/AntiNotepad/Theme/Palette.cs`
- `product/AntiNotepad/Theme/ProgressPaint.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`
- `product/AntiNotepad/Theme/ToastTokens.cs`
- `product/AntiNotepad/Theme/ToggleTokens.cs`
- `product/AntiNotepad/Theme/TooltipTokens.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonSpec.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonStyle.cs`
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Dialog.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogHandle.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogResult.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogSpec.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastHandle.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastKind.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastSpec.cs`
- `product/AntiNotepad/UI/Controls/GlyphIcon.cs`
- `product/AntiNotepad/UI/Controls/Inputs/FieldChrome.cs`
- `product/AntiNotepad/UI/Controls/Inputs/FieldPaint.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberSpec.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderSpec.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextFieldSpec.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceScroll.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceSpec.cs`
- `product/AntiNotepad/UI/Controls/Lists/ListRow.cs`
- `product/AntiNotepad/UI/Controls/Lists/ListStyles.cs`
- `product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs`
- `product/AntiNotepad/UI/Controls/Lists/RowPaint.cs`
- `product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs`
- `product/AntiNotepad/UI/Controls/Menus/MenuSpec.cs`
- `product/AntiNotepad/UI/Controls/Menus/MenuStyle.cs`
- `product/AntiNotepad/UI/Controls/Menus/SkinFlyout.cs`
- `product/AntiNotepad/UI/Controls/Navigation/TabBar.cs`
- `product/AntiNotepad/UI/Controls/Navigation/TabSpec.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsColumns.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsExpander.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsGroup.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsHeader.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsItem.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsItemSpec.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsPaint.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSection.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSelectionFade.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSubItem.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsTile.cs`
- `product/AntiNotepad/UI/Controls/Status/Badge.cs`
- `product/AntiNotepad/UI/Controls/Status/BadgeSpec.cs`
- `product/AntiNotepad/UI/Controls/Status/ProgressRing.cs`
- `product/AntiNotepad/UI/Controls/Status/ProgressSpec.cs`
- `product/AntiNotepad/UI/Controls/Status/UiProgressBar.cs`
- `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs`
- `product/AntiNotepad/UI/Controls/Text/UiText.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipSpec.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedSpec.cs`
- `product/AntiNotepad/UI/Controls/Toggles/TogglePaint.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggleSpec.cs`
- `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs`
- `product/AntiNotepad/UI/HelpOverlay.cs`
- `product/AntiNotepad/UI/HotkeyRecorder.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`
- `product/AntiNotepad/UI/Motion/LookFade.cs`
- `product/AntiNotepad/UI/Motion/PageTransition.cs`
- `product/AntiNotepad/UI/MotionPreview.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/PadMenu.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/SearchOverlay.cs`
- `product/AntiNotepad/UI/SettingsEntry.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/SettingsWindow.Parts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/WindowMaterial.cs`
- `tools/check-design-contract.ps1`
- `tools/check-design-tokens.ps1`
- `tools/design-exceptions.tsv`
- `tools/playground/a40f-icons-lab.html`
- `tools/size-exceptions.tsv`
- `tools/speed-baseline.ps1`

## Contracts
Umbrella has none of its own; children added 104 rows in total (102 pass, 1 manual, 1 deferred).

## Approve
Approved by the user, 2026-11-28: the A40a structure plan (tree, palette-only themes, `Motion/` + `UI/Motion`, `TimingTokens`, children A40b to A40h in order). Structure and order only; each child runs its own Findings, Plan and Approve. Master 8 (2026-11-28): children branch from the A39 umbrella tip after A39b is in (done); A39c paused until A40f lands.

## Check
- Gate: PASS at 9160bd47 (build, selftest, seam, tokens, contract, format); Scope WARN only (card was not on the branch then; now committed). 104 contract rows: 102 pass, 1 manual (window-style-bits), 1 deferred (icon-font-glyph-names, passes after assets load).
- Per-commit: every product commit builds and passes selftest alone (23 on 2026-12-03; A40l's 3 at its preflight).
- Codex test sweep (Sol): 4 P2 + 3 P3 found; fixed in A40l-motion-teardown and verified by the review below.
- Codex review: accept (`.coord/reports/A40-ui-library.review.md`). Structure, layers (all zero cross-refs), palette-only themes, show/hide untouched, A40l fixes in effect.
- Bounds check (codex-use-check): `WARN: no successful Codex build run found.` Expected: the umbrella's code was built by its children's Codex runs, each in its own task name.
- Difference: A40i-A40l added after the structure plan: **justified** (each approved by the user in its own chat).
- Difference: A39a and A39b in the diff: **justified** (cut point approved by Master 8, 2026-11-28).
- Difference: A40l stale-focus guard is closed-window only: **justified** (swatch morph needs the newest page; on the A40l card).
- Difference: number-field repeat delays (400/70 ms) live in `Theme/FieldTokens.cs`, not `Motion/TimingTokens.cs` (review minor): **justified** as a follow-up; values unchanged, one-line move.
- Noticed: move FieldTokens.RepeatDelay/RepeatInterval to TimingTokens; add explicit UI.Motion layer rules to Layers.cs; menu polish, shortcut-take dialog onto Dialog, DEV/slot chips onto Badge (board notes); retake A39b speed baseline after dev merge.
- Verdict: accepted.

## Hand test
- 2026-12-03, umbrella tip 0bf0e358, A40 dev copy side by side with Control Lab out101 (hover fade, Settings pages/expanders/close mid-animation, rail alignment, Control preview, Experimental chrome size and control colors). User: "Pass".
- Full family-by-family side-by-side was A40i-final-lab-check (2026-12-02); its fixes A40j and A40k each passed their own hand test.
- Commit review: child merges kept as landed (each child tidied before its merge); umbrella-only commits are card/board/report updates. No fold needed.

## Standing rules for every A40 child (user, 2026-11-29)
Build is cross-checked against the agreed schematics (lab principles, matrices, locked decisions, lab source constants) and the lab app for an optical match: Plan has a Lab match table, Check re-runs it, Hand test is a side-by-side with the lab build. Briefs for A40d to A40h carry this.
