# Design contract

This is the product design contract. The background studies are [design systems](design-systems.md) and [Fluent](design-fluent.md). Visible changes are lab-first and need user approval.

## Rules

Values are device-independent pixels unless stated otherwise. Use the named roles; the generated registry below is authoritative for individual constants.

- **Spacing and targets:** `Space` steps are Nudge 2, Xs 4, S 8, M 12, L 16, Xl 24 and Xxl 32. Nudge handles optical alignment and small clearances; free layout sizes follow the 4 px grid where practical. Use the 32 px `ChromeTokens.ButtonSize` control target, with stable, non-overlapping hit areas. Preserve the editor text insets (36 left, 30 right) to avoid rewrapping notes, and the named chrome measurements: 40 px docked row, 4 px pill inset, derived corner gap, 8 px Float bar gap, 8 px Float Below window gap, 12 px text fade and a 50 px pager strip. The 24 px pager dot target width is a deliberate compact exception; its height follows `ButtonTokens.Box`.
- **Typography:** the UI ramp is 12 px (Micro, Caption, Small, Label), 14 px (Body, BodyEmphasis, Large), 16 px Input, 18 px DialogTitle and PanelTitle, and 28 px Display. Use regular and strong weights for chrome; bold is for editor content. Editor text follows the user's font settings; the result chip scales with that text.
- **Corners and strokes:** use `Shape.Hairline` 2 px for the smallest corner, `Control` and `Key` 4, `Card` and `Popup` 8, and `Dialog` 12; round elements derive their radius from their size. Use `Shape.Thin` 1 px and `Shape.Thick` 2 px strokes. The 8 px icon hover radius distinguishes the hit area; the prominent search input also uses 8 px. Checkbox pens 1.6 and 1.9 scale with drawn editor geometry.
- **Color:** use palette roles and `Paint` for chrome, not literal colors or opacity. User-selected tint is a setting. The default Amber accent uses `#AF5B00` on Paper and `#FFA554` on Ink. Preserve the lab-tuned top backdrop: stops 40 and 52, blur 10 and tint 0.4.
- **Icons:** use the typed `Icons` registry with Fluent UI System Icons Regular at 20 px, drawn 1:1. The filled pin uses the bundled Fluent Filled font. Choose a glyph whose meaning matches the action.
- **Focus:** keep a visible focus ring, using the 2 px thick stroke. Fields use a 2 px Fluent bottom line on focus; focus adorners must remain visible within their controls.
- **Contrast:** model at least 4.5:1 for text and 3:1 for non-text marks. The selftest sweeps eight palettes with each default and eight accent overrides: primary text on accent; button text, washes and selected rings; field rest and focus on Surface; toast text/action on its composited background; failure detail on Surface; empty-note hint on Surface and Canvas; markdown marker text on Canvas; placeholder text on Surface; toggle off/on on the Settings card composited over Canvas; and pager empty, filled and selected marks on Surface and Canvas. Hint and marker limitations are listed below. Clear tint over the desktop is modeled, not measured live.
- **Labels and tooltips:** use concise, consistent US English and name the action or setting, including the current value where relevant to accessible dropdown names. Icon-only actions need an accessible name and an action-identifying tooltip; include a shortcut when one exists. Describe context that changes an action, such as the pane affected by swap, and explain disabled dependencies where applicable.
- **Motion:** keep durations and delays in `MotionTokens` and `TimingTokens`; `MotionTokens.HoverWash` names the 83 ms hover and press wash in and out. `TimingTokens.TooltipDelayMs` is the shared 450 ms tooltip delay. Preserve fast show/hide; timing is outside the visual-literal ratchet.
- **Size:** keep product C# files to 600 lines; named exceptions and their maximums are in `tools/size-exceptions.tsv`.

## How to extend

- **New token:** add the public constant, then run `pwsh tools/check-design-contract.ps1 -Write`.
- **New one-off:** add a row with a reason to `tools/design-exceptions.tsv`, then run `pwsh tools/check-design-contract.ps1 -Write`.
- **New custom control:** declare it in Custom controls with its tokens and geometry.
- **New screen:** add it to the walk in `product/AntiNotepad/SelfTest/Design.cs`.

The shared selection and field controls follow these lab decisions: selection tint is .30 dark / .24 light; segment faces reserve strong-label width, have a 32 px face and 40 px hit height, and accept arrow keys. Other targets default to 32 px with 40 px opt-in. Focus rings appear for keyboard navigation with an 83 ms fade; text and number fields instead show a 2 px accent bottom line for mouse and keyboard focus. Hover washes use 83 ms in both directions. Disabled controls fade as a whole to .5 over 160 ms; text fields also retain a gray fill and muted text. Geometric marks use rounded 1.5 px strokes; field Search and Dismiss use Fluent Regular drawings at 20 px.

`ButtonTokens.CornerGap` derives half the difference between the docked row and `ButtonTokens.Box`, clamped at zero, and is shared by top, bottom and Settings corner layout.

## Known gaps

- Markdown marker text is below 3:1 on six palettes; the selftest reports it without failing. A user decision is pending.
- The Clear-tint empty-note hint has a named 1.24:1 minimum exception, retained by the user; it is not changed here.
- B-9 dependent-control dimming is planned and requires a lab first.
- Product C# files over 600 lines are named with current maximums in `tools/size-exceptions.tsv`; the check rejects new oversized files and growth past each maximum. Splits are a follow-up refactor.

### File-size exceptions

<!-- design-size-exceptions:start -->
| File | Max lines | Reason |
| --- | ---: | --- |
| `product/AntiNotepad/Editor/PadView.cs` | 1075 | Holds the editor view, its setup, and input handling. |
| `product/AntiNotepad/SelfTest/Editor.cs` | 635 | Groups editor behavior checks and their shared test helpers. |
| `product/AntiNotepad/SelfTest/Store.cs` | 697 | Groups store behavior checks and their shared test helpers. |
| `product/AntiNotepad/SelfTest/UI.cs` | 1471 | Groups UI behavior checks and their shared test helpers. |
| `product/AntiNotepad/UI/PadWindow.Layout.cs` | 820 | Builds and wires the pad window layout and its controls. |
| `product/AntiNotepad/UI/PadWindow.cs` | 687 | Owns pad window behavior and coordinates its partial implementations. |
| `product/AntiNotepad/UI/Settings/SettingsWindow.cs` | 1029 | Owns settings navigation, page construction, and row/look morph wiring; A39c will split it. |
<!-- design-size-exceptions:end -->

## Custom controls

Drawn controls use the same roles as equivalent controls. Their geometry may scale with content or depict sample artwork. The literal exceptions in `tools/design-exceptions.tsv` record the file, category, count and reason; exceptions do not authorize unrelated new literals. 
| Control | Tokens and geometry |
| --- | --- |
| Checkbox renderer | `Shape.CheckboxSizeScale`, `CheckboxRadiusScale`, `CheckboxAccentPen`, `CheckboxCheckPen`; scales with editor text. |
| Result chip | `Typography.EditorChipScale`, `Shape.Control` and palette roles; tracks editor font size. |
| Caret artwork | `Space.CaretBarWidth`, `Space.CaretSampleMargin`; proportional rounded geometry. |
| Motion preview | `Space.MotionSampleHeight`, `MotionSampleBarWidth`, `MotionSampleBarHeight`; illustrative geometry. |
| Settings swatches and sample artwork | `Shape` and `Paint` roles; round swatches and sample shapes use geometry-specific radii. |
| Pager and pill | `ChromeTokens` pager and pill sizes, radii and strokes; round dots derive their radius from their size. |
| Editor structural marks | `Shape.Thin`, `Paint.MarkerFaint` and `Paint.MarkerStrong`; drawn marks follow content geometry. |
| UiButton | `ButtonTokens`, palette roles and `MotionTokens.HoverWash`; Plain, Outlined, Filled and Tonal share the approved state recipe. |
| Tip | `TooltipTokens`, `TimingTokens.TooltipDelayMs`, `Shape` and `Typography`; stock popup with one card content. |
| ChoiceField | `ListTokens`, `ButtonTokens.Box`, `Paint`, `Marks` and `MotionTokens`; a stock ComboBox under the approved 32/40 px choice face. |
| ListRow and RowHighlight | `ListTokens`, `Paint`, `Marks` and `MotionTokens.HoverWash`; selection tint sits under the independent pointer wash. |
| MenuStyle | `MenuTokens`, `ListTokens`, `Paint`, `Marks` and `MotionTokens`; stock MenuFlyout rows and a prebuilt first-open presenter. |
| SettingsTile | Fixed picture inset with a 1 px rest ring and a 2 px accent ring; selection and label colors fade with `MotionTokens.HoverWash`. |
| SettingsGroup and SettingsExpander | Same-page row-count changes clip and tween measured heights with `MotionTokens.Win11Enter` / `Win11Exit`; new rows fade in and Reduce motion settles immediately. |
| Float bar | `UiButton`, `ButtonTokens.Box`, `ChromeTokens.FloatBarGap` and `MotionTokens`; items and pill padding share one gap, and stack/slot changes morph the centered pill. |
| Pinned border | `ChromeTokens.WindowBorderThickness` and `WindowCornerRadius` match the overlay accent trace to the window frame. |


## Token and icon registry

The following names are generated from public constants in `Theme/*.cs` and registered icons. Run `pwsh tools/check-design-contract.ps1 -Write` after an intentional registry change.

<!-- design-tokens:start -->
| Name | Value (source expression) | Source |
| --- | --- | --- |
| `BadgeTokens.BarWidth` | `220` | `BadgeTokens.cs` |
| `BadgeTokens.CountHeight` | `16` | `BadgeTokens.cs` |
| `BadgeTokens.CountRadius` | `8` | `BadgeTokens.cs` |
| `BadgeTokens.DotRadius` | `4` | `BadgeTokens.cs` |
| `BadgeTokens.DotSize` | `8` | `BadgeTokens.cs` |
| `BadgeTokens.IndeterminateFraction` | `.4` | `BadgeTokens.cs` |
| `BadgeTokens.LabelHeight` | `20` | `BadgeTokens.cs` |
| `BadgeTokens.LabelPaddingX` | `6` | `BadgeTokens.cs` |
| `BadgeTokens.NudgeRight` | `.5` | `BadgeTokens.cs` |
| `BadgeTokens.NudgeUp` | `.5` | `BadgeTokens.cs` |
| `BadgeTokens.ProgressRadius` | `2` | `BadgeTokens.cs` |
| `BadgeTokens.ProgressThickness` | `4` | `BadgeTokens.cs` |
| `BadgeTokens.RingSize` | `24` | `BadgeTokens.cs` |
| `BadgeTokens.RingStroke` | `3` | `BadgeTokens.cs` |
| `BadgeTokens.RingSweep` | `.3` | `BadgeTokens.cs` |
| `ButtonTokens.CountBaseWidth` | `ChromeTokens.PagerCountBaseWidth` | `ButtonTokens.cs` |
| `ButtonTokens.CountDigitWidth` | `ChromeTokens.PagerCountDigitWidth` | `ButtonTokens.cs` |
| `ButtonTokens.CountFontSize` | `ChromeTokens.PagerCountFontSize` | `ButtonTokens.cs` |
| `ButtonTokens.CountHeight` | `ChromeTokens.PagerCountButtonHeight` | `ButtonTokens.cs` |
| `ButtonTokens.CountRadius` | `ChromeTokens.PagerCountHoverRadius` | `ButtonTokens.cs` |
| `ButtonTokens.DotBorderThickness` | `ChromeTokens.PagerDotBorderThickness` | `ButtonTokens.cs` |
| `ButtonTokens.DotHeight` | `ChromeTokens.PagerDotHeight` | `ButtonTokens.cs` |
| `ButtonTokens.DotHoverRadius` | `ChromeTokens.PagerDotHoverRadius` | `ButtonTokens.cs` |
| `ButtonTokens.DotRadius` | `ChromeTokens.PagerDotRadius` | `ButtonTokens.cs` |
| `ButtonTokens.DotSelectedWidth` | `ChromeTokens.PagerDotSelectedWidth` | `ButtonTokens.cs` |
| `ButtonTokens.DotTargetHeight` | `ChromeTokens.PagerDotButtonHeight` | `ButtonTokens.cs` |
| `ButtonTokens.DotTargetWidth` | `ChromeTokens.PagerDotTargetWidth` | `ButtonTokens.cs` |
| `ButtonTokens.DotWidth` | `ChromeTokens.PagerDotWidth` | `ButtonTokens.cs` |
| `ButtonTokens.FilledHover` | `.24` | `ButtonTokens.cs` |
| `ButtonTokens.FilledPastelChroma` | `.09` | `ButtonTokens.cs` |
| `ButtonTokens.FilledPastelLift` | `.25` | `ButtonTokens.cs` |
| `ButtonTokens.FilledPastelLightness` | `.86` | `ButtonTokens.cs` |
| `ButtonTokens.FilledPinkStart` | `.06` | `ButtonTokens.cs` |
| `ButtonTokens.FilledPressed` | `.12` | `ButtonTokens.cs` |
| `ButtonTokens.FilledTuneStep` | `.005` | `ButtonTokens.cs` |
| `ButtonTokens.IconRadius` | `Shape.Control` | `ButtonTokens.cs` |
| `ButtonTokens.IconSize` | `20` | `ButtonTokens.cs` |
| `ButtonTokens.InkHoverDark` | `.14` | `ButtonTokens.cs` |
| `ButtonTokens.InkHoverLight` | `.11` | `ButtonTokens.cs` |
| `ButtonTokens.InkPressedDark` | `.28` | `ButtonTokens.cs` |
| `ButtonTokens.InkPressedLight` | `.24` | `ButtonTokens.cs` |
| `ButtonTokens.InkRest` | `0` | `ButtonTokens.cs` |
| `ButtonTokens.LargeTarget` | `40` | `ButtonTokens.cs` |
| `ButtonTokens.PlainRadius` | `Shape.Control` | `ButtonTokens.cs` |
| `ButtonTokens.SaveQuitWidth` | `104` | `ButtonTokens.cs` |
| `ButtonTokens.SaveRetryWidth` | `88` | `ButtonTokens.cs` |
| `ButtonTokens.SelectedTintDark` | `Paint.SelectedTintDark` | `ButtonTokens.cs` |
| `ButtonTokens.SelectedTintLight` | `Paint.SelectedTintLight` | `ButtonTokens.cs` |
| `ButtonTokens.Target` | `ChromeTokens.ButtonSize` | `ButtonTokens.cs` |
| `ButtonTokens.TonalHoverDark` | `.34` | `ButtonTokens.cs` |
| `ButtonTokens.TonalHoverLight` | `.30` | `ButtonTokens.cs` |
| `ButtonTokens.TonalPressedDark` | `.52` | `ButtonTokens.cs` |
| `ButtonTokens.TonalPressedLight` | `.48` | `ButtonTokens.cs` |
| `ButtonTokens.TonalRestDark` | `.18` | `ButtonTokens.cs` |
| `ButtonTokens.TonalRestLight` | `.14` | `ButtonTokens.cs` |
| `ChromeTokens.AccentDotSize` | `20` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeBottomPadding` | `2` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeCornerRadius` | `Shape.Key` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeDarkFillAlpha` | `.15` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeFontSize` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeHeight` | `20` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeHorizontalPadding` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeLightFillAlpha` | `.11` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeRightInset` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeSpacing` | `Space.Xs` | `ChromeTokens.cs` |
| `ChromeTokens.BadgeTopPadding` | `1` | `ChromeTokens.cs` |
| `ChromeTokens.BlurRadius` | `10` | `ChromeTokens.cs` |
| `ChromeTokens.ButtonSize` | `32` | `ChromeTokens.cs` |
| `ChromeTokens.CaretBlockWidth` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.CaretPictureHeight` | `32` | `ChromeTokens.cs` |
| `ChromeTokens.CaretSampleHeight` | `16` | `ChromeTokens.cs` |
| `ChromeTokens.ClearMaskAlpha` | `0` | `ChromeTokens.cs` |
| `ChromeTokens.ClearStop` | `52` | `ChromeTokens.cs` |
| `ChromeTokens.CompletionWindowMinWidth` | `300` | `ChromeTokens.cs` |
| `ChromeTokens.CompletionWindowWidth` | `340` | `ChromeTokens.cs` |
| `ChromeTokens.DeleteDebounceMs` | `500` | `ChromeTokens.cs` |
| `ChromeTokens.DenseMaskAlpha` | `1` | `ChromeTokens.cs` |
| `ChromeTokens.DenseStop` | `40` | `ChromeTokens.cs` |
| `ChromeTokens.DevBadgeLightTextInkMix` | `.62` | `ChromeTokens.cs` |
| `ChromeTokens.DividerAlpha` | `.5` | `ChromeTokens.cs` |
| `ChromeTokens.DividerPagerClearance` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.DividerTopMargin` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.DividerWidth` | `Shape.Thin` | `ChromeTokens.cs` |
| `ChromeTokens.DockedRowHeight` | `40` | `ChromeTokens.cs` |
| `ChromeTokens.FirstItemInset` | `Space.M` | `ChromeTokens.cs` |
| `ChromeTokens.FloatBarGap` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.FloatGap` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.FloatPagerRevealZone` | `FloatGap` | `ChromeTokens.cs` |
| `ChromeTokens.GlyphIconBoxExtra` | `Space.Nudge` | `ChromeTokens.cs` |
| `ChromeTokens.HelpOverlayBottomMargin` | `DockedRowHeight` | `ChromeTokens.cs` |
| `ChromeTokens.HiddenTaskbarHelperSize` | `1` | `ChromeTokens.cs` |
| `ChromeTokens.IconGlyphSize` | `16` | `ChromeTokens.cs` |
| `ChromeTokens.MaterialPictureHeight` | `48` | `ChromeTokens.cs` |
| `ChromeTokens.MetaSpacing` | `Space.S` | `ChromeTokens.cs` |
| `ChromeTokens.Midpoint` | `0.5` | `ChromeTokens.cs` |
| `ChromeTokens.MidpointMaskAlpha` | `0.5` | `ChromeTokens.cs` |
| `ChromeTokens.MotionPreviewPadHeight` | `220` | `ChromeTokens.cs` |
| `ChromeTokens.OverlayPagerRevealZone` | `20` | `ChromeTokens.cs` |
| `ChromeTokens.PadWindowMinHeight` | `260` | `ChromeTokens.cs` |
| `ChromeTokens.PadWindowMinWidth` | `320` | `ChromeTokens.cs` |
| `ChromeTokens.PagerArrowHoverRadius` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PagerCountBaseWidth` | `32` | `ChromeTokens.cs` |
| `ChromeTokens.PagerCountButtonHeight` | `ButtonSize` | `ChromeTokens.cs` |
| `ChromeTokens.PagerCountDigitWidth` | `14` | `ChromeTokens.cs` |
| `ChromeTokens.PagerCountFontSize` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.PagerCountHoverRadius` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotBorderThickness` | `Shape.Thin` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotButtonHeight` | `ButtonSize` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotHeight` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotHoverRadius` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotRadius` | `PagerDotHeight / 2` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotSelectedWidth` | `16` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotTargetWidth` | `24` | `ChromeTokens.cs` |
| `ChromeTokens.PagerDotWidth` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PagerRowSpacing` | `Space.Xs` | `ChromeTokens.cs` |
| `ChromeTokens.PagerSeparatorAlpha` | `0.5` | `ChromeTokens.cs` |
| `ChromeTokens.PagerSeparatorHeight` | `Space.L` | `ChromeTokens.cs` |
| `ChromeTokens.PagerSeparatorWidth` | `Shape.Thin` | `ChromeTokens.cs` |
| `ChromeTokens.PaletteChipWidth` | `144` | `ChromeTokens.cs` |
| `ChromeTokens.PaletteDotSize` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.PatternPictureHeight` | `40` | `ChromeTokens.cs` |
| `ChromeTokens.PillBorderAlpha` | `.3` | `ChromeTokens.cs` |
| `ChromeTokens.PillBorderThickness` | `Shape.Thin` | `ChromeTokens.cs` |
| `ChromeTokens.PillCornerRadius` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.PillInset` | `Space.Xs` | `ChromeTokens.cs` |
| `ChromeTokens.PillShadowBlur` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.PillShadowDarkAlpha` | `90` | `ChromeTokens.cs` |
| `ChromeTokens.PillShadowLightAlpha` | `28` | `ChromeTokens.cs` |
| `ChromeTokens.PillShadowOffsetY` | `2` | `ChromeTokens.cs` |
| `ChromeTokens.PillShadowReach` | `PillShadowBlur + PillShadowOffsetY` | `ChromeTokens.cs` |
| `ChromeTokens.RevealHandleHeight` | `2` | `ChromeTokens.cs` |
| `ChromeTokens.RevealHandleInset` | `3` | `ChromeTokens.cs` |
| `ChromeTokens.RevealHandleWidth` | `24` | `ChromeTokens.cs` |
| `ChromeTokens.RunningTimerFontSize` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.SaveDelayDefaultMs` | `400` | `ChromeTokens.cs` |
| `ChromeTokens.SaveDelayFiveSecondsMs` | `5_000` | `ChromeTokens.cs` |
| `ChromeTokens.SaveDelayTenSecondsMs` | `10_000` | `ChromeTokens.cs` |
| `ChromeTokens.SaveDelayThirtySecondsMs` | `30_000` | `ChromeTokens.cs` |
| `ChromeTokens.SavedLabelFontSize` | `12` | `ChromeTokens.cs` |
| `ChromeTokens.SavedLabelMinuteMs` | `60_000` | `ChromeTokens.cs` |
| `ChromeTokens.SavedLabelRefreshMs` | `SaveIdleGateMs` | `ChromeTokens.cs` |
| `ChromeTokens.SavedLabelTimestampMs` | `300_000` | `ChromeTokens.cs` |
| `ChromeTokens.SaveIdleGateMs` | `1_000` | `ChromeTokens.cs` |
| `ChromeTokens.ScreenPictureHeight` | `64` | `ChromeTokens.cs` |
| `ChromeTokens.SearchResultCardHeight` | `152` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsIconBoxSize` | `20` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsPageMaxWidth` | `780` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsPrimaryRowMinHeight` | `64` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsSampleFieldWidth` | `160` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsSampleSliderWidth` | `180` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsSearchFieldHeight` | `32` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsSecondaryRowMinHeight` | `56` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsSubrowIndent` | `SettingsTokens.SubIndent` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsTextBoxMaxHeight` | `68` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsTextBoxMinHeight` | `40` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsWindowHeight` | `720` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsWindowMinHeight` | `460` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsWindowMinWidth` | `640` | `ChromeTokens.cs` |
| `ChromeTokens.SettingsWindowWidth` | `900` | `ChromeTokens.cs` |
| `ChromeTokens.ShortcutDialogWidth` | `420` | `ChromeTokens.cs` |
| `ChromeTokens.TextEdgeFadeBand` | `Space.M` | `ChromeTokens.cs` |
| `ChromeTokens.TintAlpha` | `0.4` | `ChromeTokens.cs` |
| `ChromeTokens.ToastMaxWidth` | `380` | `ChromeTokens.cs` |
| `ChromeTokens.ToastPagerClearance` | `Space.Nudge` | `ChromeTokens.cs` |
| `ChromeTokens.ToastTextMaxWidth` | `300` | `ChromeTokens.cs` |
| `ChromeTokens.ToggleTrackHeight` | `20` | `ChromeTokens.cs` |
| `ChromeTokens.ToggleTrackWidth` | `40` | `ChromeTokens.cs` |
| `ChromeTokens.TopIconHoverRadius` | `8` | `ChromeTokens.cs` |
| `ChromeTokens.TopRevealZone` | `DockedRowHeight / 2` | `ChromeTokens.cs` |
| `ChromeTokens.TopScrollableWhitespace` | `DockedRowHeight` | `ChromeTokens.cs` |
| `ChromeTokens.WindowBorderThickness` | `Shape.Thin` | `ChromeTokens.cs` |
| `ChromeTokens.WindowCornerRadius` | `Shape.Card` | `ChromeTokens.cs` |
| `Contrast.Mark` | `3` | `Contrast.cs` |
| `Contrast.Text` | `4.5` | `Contrast.cs` |
| `DialogTokens.ButtonTopMargin` | `Space.Xl - Space.S` | `DialogTokens.cs` |
| `DialogTokens.MaxWidth` | `420` | `DialogTokens.cs` |
| `DialogTokens.MinWidth` | `280` | `DialogTokens.cs` |
| `DialogTokens.OpenScale` | `.97` | `DialogTokens.cs` |
| `DialogTokens.ScrimDark` | `.55` | `DialogTokens.cs` |
| `DialogTokens.ScrimLight` | `.32` | `DialogTokens.cs` |
| `DialogTokens.ShadowDark` | `150` | `DialogTokens.cs` |
| `DialogTokens.ShadowLight` | `70` | `DialogTokens.cs` |
| `FieldTokens.Border` | `1` | `FieldTokens.cs` |
| `FieldTokens.BoxHeight` | `30` | `FieldTokens.cs` |
| `FieldTokens.DisabledFill` | `.07` | `FieldTokens.cs` |
| `FieldTokens.DotHover` | `14` | `FieldTokens.cs` |
| `FieldTokens.DotPressed` | `10` | `FieldTokens.cs` |
| `FieldTokens.DotRest` | `12` | `FieldTokens.cs` |
| `FieldTokens.ErrorWash` | `.12` | `FieldTokens.cs` |
| `FieldTokens.FaceHeight` | `32` | `FieldTokens.cs` |
| `FieldTokens.FocusLine` | `2` | `FieldTokens.cs` |
| `FieldTokens.HintGap` | `2` | `FieldTokens.cs` |
| `FieldTokens.IconCell` | `32` | `FieldTokens.cs` |
| `FieldTokens.IconSize` | `20` | `FieldTokens.cs` |
| `FieldTokens.NumberMinWidth` | `56` | `FieldTokens.cs` |
| `FieldTokens.RailHeight` | `32` | `FieldTokens.cs` |
| `FieldTokens.RailWidth` | `180` | `FieldTokens.cs` |
| `FieldTokens.RepeatDelay` | `400` | `FieldTokens.cs` |
| `FieldTokens.RepeatInterval` | `70` | `FieldTokens.cs` |
| `FieldTokens.RingBorder` | `2` | `FieldTokens.cs` |
| `FieldTokens.RingSize` | `26` | `FieldTokens.cs` |
| `FieldTokens.Selection` | `.45` | `FieldTokens.cs` |
| `FieldTokens.StepperSize` | `32` | `FieldTokens.cs` |
| `FieldTokens.TextInset` | `10` | `FieldTokens.cs` |
| `FieldTokens.TextMinWidth` | `40` | `FieldTokens.cs` |
| `FieldTokens.ThumbBorder` | `1` | `FieldTokens.cs` |
| `FieldTokens.ThumbSize` | `18` | `FieldTokens.cs` |
| `FieldTokens.TickCount` | `5` | `FieldTokens.cs` |
| `FieldTokens.TickHeight` | `40` | `FieldTokens.cs` |
| `FieldTokens.TickLabelTop` | `8` | `FieldTokens.cs` |
| `FieldTokens.TickLength` | `5` | `FieldTokens.cs` |
| `FieldTokens.TickTop` | `24` | `FieldTokens.cs` |
| `FieldTokens.TrackHeight` | `4` | `FieldTokens.cs` |
| `FieldTokens.TrackInset` | `15` | `FieldTokens.cs` |
| `Icons.About` | `Fluent 0xF4A3` | `Icons.cs` |
| `Icons.Accent` | `Fluent 0xF2F5` | `Icons.cs` |
| `Icons.Answers` | `Fluent 0xF20A` | `Icons.cs` |
| `Icons.AppData` | `Fluent 0xE542` | `Icons.cs` |
| `Icons.Back` | `Fluent 0xF15B` | `Icons.cs` |
| `Icons.Background` | `Fluent 0xF592` | `Icons.cs` |
| `Icons.Backing` | `Fluent 0xF462` | `Icons.cs` |
| `Icons.CaretGlide` | `Fluent 0xE0CD` | `Icons.cs` |
| `Icons.CleanMarkdown` | `Fluent 0xE7DB` | `Icons.cs` |
| `Icons.Close` | `Fluent 0xF369` | `Icons.cs` |
| `Icons.CodeLanguages` | `Fluent 0xF2EF` | `Icons.cs` |
| `Icons.Copy` | `Fluent 0xF32B` | `Icons.cs` |
| `Icons.Cut` | `Fluent 0xF33A` | `Icons.cs` |
| `Icons.DarkMode` | `Fluent 0xF87D` | `Icons.cs` |
| `Icons.Delete` | `Fluent 0xF34C` | `Icons.cs` |
| `Icons.EditorTab` | `Fluent 0xF386` | `Icons.cs` |
| `Icons.ErrorCircle` | `Fluent 0xF3F1` | `Icons.cs` |
| `Icons.FeelTab` | `Fluent 0xEC8D` | `Icons.cs` |
| `Icons.FieldDismiss` | `Fluent 0xF369` | `Icons.cs` |
| `Icons.FieldSearch` | `Fluent 0xF68F` | `Icons.cs` |
| `Icons.Folding` | `Fluent 0xE32F` | `Icons.cs` |
| `Icons.Font` | `Fluent 0xF7E4` | `Icons.cs` |
| `Icons.FontSize` | `Fluent 0xF7E6` | `Icons.cs` |
| `Icons.Forward` | `Fluent 0xF181` | `Icons.cs` |
| `Icons.FreshNote` | `Fluent 0xF2DD` | `Icons.cs` |
| `Icons.Grid` | `Fluent 0xF462` | `Icons.cs` |
| `Icons.Hide` | `Fluent 0xEBD0` | `Icons.cs` |
| `Icons.HideWhenClickAway` | `Fluent 0xEBD0` | `Icons.cs` |
| `Icons.HorizontalScroll` | `Fluent 0xF18D` | `Icons.cs` |
| `Icons.Info` | `Fluent 0xF4A3` | `Icons.cs` |
| `Icons.KeepOnTop` | `Fluent 0xF601` | `Icons.cs` |
| `Icons.KeepOnTopFilled` | `FluentFilled 0xF60B` | `Icons.cs` |
| `Icons.KeepOnTopSetting` | `Fluent 0xF601` | `Icons.cs` |
| `Icons.Keyboard` | `Fluent 0xF4B8` | `Icons.cs` |
| `Icons.LightMode` | `Fluent 0xF8A1` | `Icons.cs` |
| `Icons.LineSpacing` | `Fluent 0xF7F6` | `Icons.cs` |
| `Icons.List` | `Fluent 0xF4ED` | `Icons.cs` |
| `Icons.NewNote` | `Fluent 0xF109` | `Icons.cs` |
| `Icons.NewNoteHotkey` | `Fluent 0xF8BD` | `Icons.cs` |
| `Icons.NotesFolder` | `Fluent 0xF418` | `Icons.cs` |
| `Icons.OpenAt` | `Fluent 0xEE77` | `Icons.cs` |
| `Icons.OpenTrash` | `Fluent 0xEF12` | `Icons.cs` |
| `Icons.PaperTone` | `Fluent 0xF2F9` | `Icons.cs` |
| `Icons.Paste` | `Fluent 0xF2D5` | `Icons.cs` |
| `Icons.RecoveredNotes` | `Fluent 0xF47E` | `Icons.cs` |
| `Icons.Redo` | `Fluent 0xF16E` | `Icons.cs` |
| `Icons.ReduceMotion` | `Fluent 0xF103` | `Icons.cs` |
| `Icons.RestoreDefaults` | `Fluent 0xF19F` | `Icons.cs` |
| `Icons.Search` | `Fluent 0xF68F` | `Icons.cs` |
| `Icons.SelectAll` | `Fluent 0xEA86` | `Icons.cs` |
| `Icons.Settings` | `Fluent 0xF6A9` | `Icons.cs` |
| `Icons.SettingsChevron` | `Fluent 0xF2A2` | `Icons.cs` |
| `Icons.SettingsSearch` | `Fluent 0xEA7C` | `Icons.cs` |
| `Icons.ShortLinks` | `Fluent 0xF4E4` | `Icons.cs` |
| `Icons.SidePane` | `Fluent 0xE8BD` | `Icons.cs` |
| `Icons.Slots` | `Fluent 0xE870` | `Icons.cs` |
| `Icons.Split` | `Fluent 0xEB60` | `Icons.cs` |
| `Icons.Stack` | `Fluent 0xF792` | `Icons.cs` |
| `Icons.StartWithWindows` | `Fluent 0xF60E` | `Icons.cs` |
| `Icons.StorageTab` | `Fluent 0xE466` | `Icons.cs` |
| `Icons.Success` | `Fluent 0xF298` | `Icons.cs` |
| `Icons.System` | `Fluent 0xF359` | `Icons.cs` |
| `Icons.TaskbarIcon` | `Fluent 0xF359` | `Icons.cs` |
| `Icons.ThemeTab` | `Fluent 0xF2F5` | `Icons.cs` |
| `Icons.Tint` | `Fluent 0xF595` | `Icons.cs` |
| `Icons.UiTab` | `Fluent 0xF592` | `Icons.cs` |
| `Icons.Undo` | `Fluent 0xF199` | `Icons.cs` |
| `Icons.VerticalScroll` | `Fluent 0xE077` | `Icons.cs` |
| `Icons.Warning` | `Fluent 0xF869` | `Icons.cs` |
| `ListTokens.CheckColumn` | `24` | `ListTokens.cs` |
| `ListTokens.ChoiceChevronColumn` | `32` | `ListTokens.cs` |
| `ListTokens.ChoiceChevronSize` | `16` | `ListTokens.cs` |
| `ListTokens.ChoiceFocusLine` | `2` | `ListTokens.cs` |
| `ListTokens.ChoiceMinWidth` | `180` | `ListTokens.cs` |
| `ListTokens.ChoiceTextInset` | `10` | `ListTokens.cs` |
| `ListTokens.DisabledFill` | `.07` | `ListTokens.cs` |
| `ListTokens.DisabledInk` | `.38` | `ListTokens.cs` |
| `ListTokens.DisabledSecondary` | `.30` | `ListTokens.cs` |
| `ListTokens.PopupMaxHeight` | `8 * RowHeight + 8` | `ListTokens.cs` |
| `ListTokens.PopupOffset` | `4` | `ListTokens.cs` |
| `ListTokens.PopupPadding` | `4` | `ListTokens.cs` |
| `ListTokens.PopupRise` | `4` | `ListTokens.cs` |
| `ListTokens.RowGap` | `10` | `ListTokens.cs` |
| `ListTokens.RowHeight` | `32` | `ListTokens.cs` |
| `ListTokens.RowIconColumn` | `32` | `ListTokens.cs` |
| `ListTokens.RowInset` | `4` | `ListTokens.cs` |
| `ListTokens.WheelStep` | `48` | `ListTokens.cs` |
| `Marks.ChevronDownData` | `"M4 6 L8 10 L12 6"` | `Marks.cs` |
| `Marks.ChevronRightData` | `"M6 4 L10 8 L6 12"` | `Marks.cs` |
| `Marks.ChevronUpData` | `"M4 10 L8 6 L12 10"` | `Marks.cs` |
| `Marks.DashData` | `"M3.5 8 L12.5 8"` | `Marks.cs` |
| `Marks.Size` | `16` | `Marks.cs` |
| `Marks.Stroke` | `1.5` | `Marks.cs` |
| `Marks.TickData` | `"M3 8.5 L6.2 11.5 L13 4.5"` | `Marks.cs` |
| `MenuTokens.DisabledInkAlpha` | `.62` | `MenuTokens.cs` |
| `MenuTokens.Gap` | `10` | `MenuTokens.cs` |
| `MenuTokens.HeroColumnsMinWidth` | `4 * HeroWidth + 3 * HeroDividerColumn` | `MenuTokens.cs` |
| `MenuTokens.HeroDisabledOpacity` | `Paint.DisabledIcon` | `MenuTokens.cs` |
| `MenuTokens.HeroDividerColumn` | `9` | `MenuTokens.cs` |
| `MenuTokens.HeroDividerInset` | `12` | `MenuTokens.cs` |
| `MenuTokens.HeroHeight` | `56` | `MenuTokens.cs` |
| `MenuTokens.HeroIconSize` | `20` | `MenuTokens.cs` |
| `MenuTokens.HeroLabelGap` | `4` | `MenuTokens.cs` |
| `MenuTokens.HeroWidth` | `64` | `MenuTokens.cs` |
| `MenuTokens.IconGlyphSize` | `20` | `MenuTokens.cs` |
| `MenuTokens.IconSize` | `20` | `MenuTokens.cs` |
| `MenuTokens.RowHeight` | `32` | `MenuTokens.cs` |
| `MenuTokens.SeparatorMargin` | `4` | `MenuTokens.cs` |
| `MenuTokens.ShortcutInset` | `24` | `MenuTokens.cs` |
| `MenuTokens.SubmenuChevronInset` | `8` | `MenuTokens.cs` |
| `MenuTokens.SubmenuChevronOverlap` | `-4` | `MenuTokens.cs` |
| `MenuTokens.SubmenuHorizontalOffset` | `2` | `MenuTokens.cs` |
| `MenuTokens.SubmenuVerticalOffset` | `-5` | `MenuTokens.cs` |
| `Paint.AccentPen` | `.9` | `Paint.cs` |
| `Paint.CardBorderOff` | `.3` | `Paint.cs` |
| `Paint.CardBorderOn` | `.9` | `Paint.cs` |
| `Paint.CaretBlock` | `.5` | `Paint.cs` |
| `Paint.Dimmed` | `.5` | `Paint.cs` |
| `Paint.DisabledIcon` | `.5` | `Paint.cs` |
| `Paint.ErrorHint` | `.8` | `Paint.cs` |
| `Paint.FieldBorder` | `.5` | `Paint.cs` |
| `Paint.FocusBorder` | `.9` | `Paint.cs` |
| `Paint.GlassPreview` | `.5` | `Paint.cs` |
| `Paint.GlassScrim` | `.5` | `Paint.cs` |
| `Paint.GridPen` | `.9` | `Paint.cs` |
| `Paint.HoverFace` | `.9` | `Paint.cs` |
| `Paint.IconInkAlpha` | `220` | `Paint.cs` |
| `Paint.KeyPen` | `.5` | `Paint.cs` |
| `Paint.MarkerFaint` | `.3` | `Paint.cs` |
| `Paint.MarkerStrong` | `.8` | `Paint.cs` |
| `Paint.MenuCaption` | `.8` | `Paint.cs` |
| `Paint.MenuSeparator` | `.3` | `Paint.cs` |
| `Paint.PinnedGlyphAlpha` | `110` | `Paint.cs` |
| `Paint.PopupBorder` | `.5` | `Paint.cs` |
| `Paint.PreviewBar` | `.09` | `Paint.cs` |
| `Paint.PreviewPad` | `.8` | `Paint.cs` |
| `Paint.RestBorder` | `.55` | `Paint.cs` |
| `Paint.ResultBorder` | `.3` | `Paint.cs` |
| `Paint.ResultCurrent` | `.9` | `Paint.cs` |
| `Paint.ResultSurface` | `.5` | `Paint.cs` |
| `Paint.SampleFadeAlpha` | `40` | `Paint.cs` |
| `Paint.SampleGradientAlpha` | `90` | `Paint.cs` |
| `Paint.SelectedTintDark` | `.30` | `Paint.cs` |
| `Paint.SelectedTintLight` | `.24` | `Paint.cs` |
| `Paint.Toast` | `.9` | `Paint.cs` |
| `SettingsTokens.BarHeight` | `16` | `SettingsTokens.cs` |
| `SettingsTokens.BarRadius` | `1.5` | `SettingsTokens.cs` |
| `SettingsTokens.BarWidth` | `3` | `SettingsTokens.cs` |
| `SettingsTokens.ChevronSize` | `16` | `SettingsTokens.cs` |
| `SettingsTokens.ColumnGap` | `12` | `SettingsTokens.cs` |
| `SettingsTokens.ColumnMin` | `380` | `SettingsTokens.cs` |
| `SettingsTokens.CompactBelow` | `640` | `SettingsTokens.cs` |
| `SettingsTokens.LineDark` | `.09` | `SettingsTokens.cs` |
| `SettingsTokens.LineLight` | `.06` | `SettingsTokens.cs` |
| `SettingsTokens.NarrowRow` | `330` | `SettingsTokens.cs` |
| `SettingsTokens.PageRise` | `6` | `SettingsTokens.cs` |
| `SettingsTokens.PaletteChipRadius` | `18` | `SettingsTokens.cs` |
| `SettingsTokens.RowIconSlot` | `20` | `SettingsTokens.cs` |
| `SettingsTokens.SidebarGap` | `2` | `SettingsTokens.cs` |
| `SettingsTokens.SidebarInset` | `Space.S + Space.Nudge` | `SettingsTokens.cs` |
| `SettingsTokens.SidebarRow` | `36` | `SettingsTokens.cs` |
| `SettingsTokens.SubIndent` | `52` | `SettingsTokens.cs` |
| `SettingsTokens.SubRowLight` | `.02` | `SettingsTokens.cs` |
| `SettingsTokens.TabBar` | `3` | `SettingsTokens.cs` |
| `SettingsTokens.TabBarRadius` | `1.5` | `SettingsTokens.cs` |
| `SettingsTokens.TabFade` | `28` | `SettingsTokens.cs` |
| `SettingsTokens.TabHeight` | `36` | `SettingsTokens.cs` |
| `SettingsTokens.TabPad` | `12` | `SettingsTokens.cs` |
| `SettingsTokens.TabWheel` | `60` | `SettingsTokens.cs` |
| `Shape.Card` | `8` | `Shape.cs` |
| `Shape.CheckboxAccentPen` | `1.6` | `Shape.cs` |
| `Shape.CheckboxCheckPen` | `1.9` | `Shape.cs` |
| `Shape.CheckboxRadiusScale` | `0.28` | `Shape.cs` |
| `Shape.CheckboxSizeScale` | `0.86` | `Shape.cs` |
| `Shape.Control` | `4` | `Shape.cs` |
| `Shape.Dialog` | `12` | `Shape.cs` |
| `Shape.DropdownShadowBlur` | `16` | `Shape.cs` |
| `Shape.Hairline` | `2` | `Shape.cs` |
| `Shape.Key` | `4` | `Shape.cs` |
| `Shape.MenuShadowBlur` | `16` | `Shape.cs` |
| `Shape.Popup` | `8` | `Shape.cs` |
| `Shape.PopupShadowDarkAlpha` | `110` | `Shape.cs` |
| `Shape.PopupShadowLightAlpha` | `40` | `Shape.cs` |
| `Shape.PopupShadowOffsetY` | `4` | `Shape.cs` |
| `Shape.Thick` | `2` | `Shape.cs` |
| `Shape.Thin` | `1` | `Shape.cs` |
| `Space.CaretBarWidth` | `2` | `Space.cs` |
| `Space.CaretSampleMargin` | `1` | `Space.cs` |
| `Space.CompletionCommandColumnWidth` | `86` | `Space.cs` |
| `Space.CompletionModeColumnWidth` | `70` | `Space.cs` |
| `Space.EditorHintLeftInset` | `EditorTextInsetLeft + EditorHintOffset` | `Space.cs` |
| `Space.EditorHintOffset` | `1` | `Space.cs` |
| `Space.EditorHintTopInset` | `Xs + EditorHintTopOffset` | `Space.cs` |
| `Space.EditorHintTopOffset` | `3` | `Space.cs` |
| `Space.EditorTextInsetLeft` | `36` | `Space.cs` |
| `Space.EditorTextInsetRight` | `30` | `Space.cs` |
| `Space.HelpKeyColumnWidth` | `150` | `Space.cs` |
| `Space.L` | `16` | `Space.cs` |
| `Space.M` | `12` | `Space.cs` |
| `Space.MotionSampleBarHeight` | `3` | `Space.cs` |
| `Space.MotionSampleBarWidth` | `14` | `Space.cs` |
| `Space.MotionSampleHeight` | `46` | `Space.cs` |
| `Space.Nudge` | `2` | `Space.cs` |
| `Space.S` | `8` | `Space.cs` |
| `Space.ToggleKnobInset` | `3` | `Space.cs` |
| `Space.Xl` | `24` | `Space.cs` |
| `Space.Xs` | `4` | `Space.cs` |
| `Space.Xxl` | `32` | `Space.cs` |
| `ToastTokens.CellMinWidth` | `40` | `ToastTokens.cs` |
| `ToastTokens.DividerAlpha` | `.24` | `ToastTokens.cs` |
| `ToastTokens.IconSize` | `20` | `ToastTokens.cs` |
| `ToastTokens.MaxWidth` | `ChromeTokens.Size.ToastMaxWidth + 2 * CellMinWidth` | `ToastTokens.cs` |
| `ToastTokens.MinHeight` | `40` | `ToastTokens.cs` |
| `ToastTokens.TextMaxWidth` | `ChromeTokens.Size.ToastTextMaxWidth` | `ToastTokens.cs` |
| `ToastTokens.TimeBarHeight` | `3` | `ToastTokens.cs` |
| `ToastTokens.TimeBarInset` | `Space.S` | `ToastTokens.cs` |
| `ToastTokens.TimeBarRadius` | `TimeBarHeight / 2` | `ToastTokens.cs` |
| `ToastTokens.Tint` | `.16` | `ToastTokens.cs` |
| `ToggleTokens.FaceHeight` | `32` | `ToggleTokens.cs` |
| `ToggleTokens.FilledHover` | `.12` | `ToggleTokens.cs` |
| `ToggleTokens.FilledPressed` | `.24` | `ToggleTokens.cs` |
| `ToggleTokens.FocusMargin` | `-FocusOutset` | `ToggleTokens.cs` |
| `ToggleTokens.FocusOutset` | `4` | `ToggleTokens.cs` |
| `ToggleTokens.FocusThickness` | `2` | `ToggleTokens.cs` |
| `ToggleTokens.HitHeight` | `32` | `ToggleTokens.cs` |
| `ToggleTokens.KnobHover` | `14` | `ToggleTokens.cs` |
| `ToggleTokens.KnobInset` | `4` | `ToggleTokens.cs` |
| `ToggleTokens.KnobPressedWidth` | `17` | `ToggleTokens.cs` |
| `ToggleTokens.KnobRest` | `12` | `ToggleTokens.cs` |
| `ToggleTokens.KnobTravel` | `TrackWidth - 2 * KnobInset` | `ToggleTokens.cs` |
| `ToggleTokens.SegmentHitHeight` | `40` | `ToggleTokens.cs` |
| `ToggleTokens.SegmentInset` | `14` | `ToggleTokens.cs` |
| `ToggleTokens.SegmentMinWidth` | `32` | `ToggleTokens.cs` |
| `ToggleTokens.TrackBorder` | `1` | `ToggleTokens.cs` |
| `ToggleTokens.TrackHeight` | `20` | `ToggleTokens.cs` |
| `ToggleTokens.TrackWidth` | `40` | `ToggleTokens.cs` |
| `TooltipTokens.AnchorGap` | `4` | `TooltipTokens.cs` |
| `TooltipTokens.MaxWidth` | `320` | `TooltipTokens.cs` |
| `TooltipTokens.PopupChromeRadius` | `0` | `TooltipTokens.cs` |
| `TooltipTokens.PopupTopRoom` | `2` | `TooltipTokens.cs` |
| `TooltipTokens.ShadowBlur` | `Shape.DropdownShadowBlur / 2` | `TooltipTokens.cs` |
| `TooltipTokens.ShadowRgb` | `0` | `TooltipTokens.cs` |
| `TooltipTokens.ShadowRoom` | `8` | `TooltipTokens.cs` |
| `TooltipTokens.ShortcutGap` | `16` | `TooltipTokens.cs` |
| `Typography.Body` | `14` | `Typography.cs` |
| `Typography.BodyEmphasis` | `14` | `Typography.cs` |
| `Typography.Bold` | `FontWeight.Bold` | `Typography.cs` |
| `Typography.CapsLetterSpacing` | `0.8` | `Typography.cs` |
| `Typography.Caption` | `12` | `Typography.cs` |
| `Typography.DialogTitle` | `18` | `Typography.cs` |
| `Typography.Display` | `28` | `Typography.cs` |
| `Typography.EditorChipScale` | `0.93` | `Typography.cs` |
| `Typography.EditorFallback` | `", Cascadia Mono, Consolas, monospace"` | `Typography.cs` |
| `Typography.IconBody` | `14` | `Typography.cs` |
| `Typography.IconInput` | `16` | `Typography.cs` |
| `Typography.IconLarge` | `20` | `Typography.cs` |
| `Typography.IconMedium` | `16` | `Typography.cs` |
| `Typography.IconSmall` | `14` | `Typography.cs` |
| `Typography.IconXLarge` | `20` | `Typography.cs` |
| `Typography.Input` | `16` | `Typography.cs` |
| `Typography.Label` | `12` | `Typography.cs` |
| `Typography.Large` | `14` | `Typography.cs` |
| `Typography.Micro` | `12` | `Typography.cs` |
| `Typography.MonoFamily` | `"Cascadia Mono, Consolas"` | `Typography.cs` |
| `Typography.PanelTitle` | `18` | `Typography.cs` |
| `Typography.Regular` | `FontWeight.Normal` | `Typography.cs` |
| `Typography.Small` | `12` | `Typography.cs` |
| `Typography.Strong` | `FontWeight.SemiBold` | `Typography.cs` |
| `Typography.UiFamily` | `"Segoe UI Variable Text, Segoe UI"` | `Typography.cs` |
<!-- design-tokens:end -->

## Named exceptions

<!-- design-exceptions:start -->
| File | Category | Count | Reason |
| --- | --- | --- | --- |
| `product/AntiNotepad/Editor/Motion.cs` | `radius` | 2 | Caret artwork uses a small radius proportional to block or bar geometry. |
| `product/AntiNotepad/Editor/PadView.cs` | `color` | 1 | Black RGB is the alpha mask for the editor edge gradient. |
| `product/AntiNotepad/Editor/Renderers.cs` | `radius` | 4 | Drawn pause glyph uses small rounded bars; badge uses the shape token. |
| `product/AntiNotepad/Editor/Renderers.cs` | `stroke` | 1 | Drawn editor artwork uses a proportional 1.6 px pen. |
| `product/AntiNotepad/UI/Controls/Settings/SettingsPaint.cs` | `color` | 2 | Clear preserves RGB at alpha 0, and Mix interpolates palette colors for tile fades. |
| `product/AntiNotepad/UI/NoteSwipe.cs` | `spacing` | 1 | Minimum denominator guards swipe calculation; not a layout token. |
| `product/AntiNotepad/UI/PadBar.cs` | `color` | 1 | Black RGB is the shadow color; alpha uses the shadow tokens. |
| `product/AntiNotepad/UI/PadMenu.cs` | `color` | 1 | Black RGB is the shadow color; alpha uses the shadow tokens. |
| `product/AntiNotepad/UI/PadMenu.cs` | `spacing` | 1 | Conditional spacing uses Space.Nudge; numbers are array indices. |
| `product/AntiNotepad/UI/PadWindow.Layout.cs` | `font-size` | 2 | Scanner matches button widths after tokenized text, not font sizes. |
| `product/AntiNotepad/UI/PadWindow.Navigation.cs` | `spacing` | 1 | Window width is calculated from screen bounds and scale. |
| `product/AntiNotepad/UI/PadWindow.cs` | `opacity` | 1 | Content reveal animation interpolates its starting opacity. |
| `product/AntiNotepad/UI/PadWindow.cs` | `spacing` | 1 | Split window width is derived from the current width. |
| `product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs` | `color` | 1 | Black RGB is the popup shadow color; alpha uses the shadow tokens. |
| `product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs` | `font-size` | 1 | Scanner matches thickness after tokenized icon size, not a font size. |
| `product/AntiNotepad/UI/Settings/Parts/SettingsIcons.cs` | `radius` | 7 | Round swatch and drawn sample artwork use geometry-specific radii. |
| `product/AntiNotepad/UI/Settings/Parts/SettingsPictures.cs` | `radius` | 2 | Round swatch and drawn sample artwork use geometry-specific radii. |
| `product/AntiNotepad/UI/Settings/SettingsWindow.cs` | `font-size` | 1 | Scanner matches thickness after tokenized icon size, not a font size. |
| `*` | `timer` | 12 | Timing and motion durations are outside the visual token ratchet. |
| `*` | `tween` | 0 | Timing and motion durations are outside the visual token ratchet. |
<!-- design-exceptions:end -->

### Design rationale

(a literal kept at the control, each with a reason)

| # | Exception | Reason |
| --- | --- | --- |
| 1 | `BadgeTopPadding` 1, `BadgeBottomPadding` 2 | Optical centering of 12 px text in a 20 px badge; not a gap |
| 2 | `PagerCountDigitWidth` 14 | Width of a digit in the count text, a font measurement, not a spacing |
| 3 | `TopBackdrop` stops 40 / 52, blur 10, tint .4, mask alphas | Lab-tuned and locked in `decisions.md`; part of one gradient |
| 4 | Checkbox renderer: size x .86, radius x .28, pens 1.6 / 1.9 | Drawn in proportion to the editor font size |
| 5 | `DrawChip` font x .93 and widths | Tracks the editor font size, not the UI scale |
| 6 | Nudge 2 (box extra, toast clearance, Seg gap, line gaps) | Hairline gaps between 0 and 4; Fluent keeps 2 for icon alignment |
| 7 | Toast and dialog action pad 8 x 2 | Compact text buttons sit in a bar of 32 high; full 12 x 4 would crowd the toast |
| 8 | Search query radius Md 8 | Prominent 16 px input; matches the overlay card it sits on |
| 9 | Accent dot selected ring colored Ink, not Accent | The dot is itself the accent color; the ring has to differ |
| 10 | Editor `Bold` weight (markdown headings, `**bold**`) | The user's content, not chrome; Fluent's no-Bold rule is for UI |
| 11 | Material picture (no radius), pager `PillHeight` 42 and strip 50 | Sample art; derived from button 32 + inset + border, kept so the lock holds |
| 12 | Drawn sample and glyph alphas as bytes (220, 110, 90, 40) | Painted into bitmaps and glyph color, not UI washes |
| 13 | Icon button hover radius Md 8 on a 32 square | Locked hover radii (8, and 9 to 8 under R); bigger than Control 4 on purpose |
| 14 | `Space.EditorTextInsetLeft` 36, `EditorTextInsetRight` 30 | Moves the user's text position; 30 to 32 would rewrap existing lines |
| 15 | `Space.EditorHintOffset` 1, `EditorHintTopOffset` 3 | Derives hint placement from editor text inset and top alignment |
| 16 | `Space.ToggleKnobInset` 3 | Centers the knob in the 40 x 20 track |
| 17 | `Space.CaretBarWidth` 2, `CaretSampleMargin` 1 | Draws and centers a real caret in the style sample |
| 18 | `Space.CompletionModeColumnWidth` 70, `CompletionCommandColumnWidth` 86 | Fits the completion keywords without wrapping |
| 19 | `Space.HelpKeyColumnWidth` 150 | Fits shortcut names without wrapping |
| 20 | `Space.MotionSampleHeight` 46, `MotionSampleBarWidth` 14, `MotionSampleBarHeight` 3 | Preserves motion preview sample proportions |
| 21 | `Typography.CapsLetterSpacing` .8 | Extra tracking separates all-caps section labels |
| 22 | `ChromeTokens.GlyphIconBoxExtra` 2 | Adds optical clearance around the 16 px glyph |
| 23 | `ChromeTokens.Size` window, panel, popup, row and sample dimensions | Named layout sizes preserve surface geometry on the 4 px grid |
| 24 | `Paint.DisabledIcon` .5 | Keeps disabled glyphs subdued |
| 25 | `Typography.UiFamily`, `MonoFamily`, `EditorFallback` | Font fallback lists select installed UI and editor fonts |

The machine-checked literal exceptions and their reasons are in [design-exceptions.tsv](../tools/design-exceptions.tsv). File-size exceptions and maximums are in [size-exceptions.tsv](../tools/size-exceptions.tsv). The Clear-tint hint exception is described above.
