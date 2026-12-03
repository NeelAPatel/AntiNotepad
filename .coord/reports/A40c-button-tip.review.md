# A40c-button-tip lens review

Reviewed HEAD `a0833bce671302752c2f681b9e0c524a399802cb` against `refactor/A40-ui-library`, including the card, findings/plan detail, implementer report and gate report. Read-only for product code; offline.

## Findings (proven)

1. [major] `product/AntiNotepad/UI/Kit.cs:97` — The selector rename drops the menu's stock-chrome suppression. `PadMenu.MenuButton` still constructs a stock `Button` without a replacement template (`UI/PadMenu.cs:259-270`) and assigns only class `plain` (`:271`). The suppression selectors now match only `ui-button`, in all four rest/hover/pressed/focus states (`Kit.cs:95-101`). Thus menu buttons no longer receive the transparent presenter background/border overrides; the application's Fluent theme (`Program.cs:210-212`) supplies stock chrome alongside the menu's own rounded feedback. `PadWindow.cs:658` installs these styles. This violates “menu behavior must not change.” Smallest fix: retain suppression for `plain` menu buttons as well as the new class; do not migrate the menu recipe in this item.

2. [major] `product/AntiNotepad/Theme/Palette.cs:45` — Ink's **Caret**, not just its Accent, changes from `#F2B84B` to `#FFA554`. The positional record declares Caret at `:22`; the last color on row 45 is that field, while Accent is separately on row 46. `Editor/Motion.cs:359` draws the editor caret from this value, and `UI/SettingsWindow.cs:279` uses it for the search caret. The card explicitly prohibits other palette-value changes. Neither behavior changes nor plan deviations mentions it. Smallest fix: restore the Caret entry and keep the approved Accent change at row 46.

3. [major] `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs:50` — Filled hover/press mixing reverses the lab's direction on palettes where preferred white text fails contrast. Product chooses the mixing endpoint from the fallback text luminance; lab `Proposed/ProposedPaint.cs:32` chooses white in dark mode and black in light mode. Concrete default Snow example: accent `#2F7CF6` has white contrast 3.9365, so text falls back to `#111111`; product mixes toward white, yielding hover `#488CF7` / pressed `#619BF8`, while the lab yields `#296DD8` / `#245EBB`. A read-only arithmetic probe reproduced these values using the source formulas and the accent read from Palette.cs. Section 10 calls this a match; it is a mismatch under the standing rule. Smallest fix: preserve the lab's mode-based fill mix and make text selection contrast-safe for the resulting fills, with checks against independent expected lab colors.

4. [major] `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:142` — A 167 ms hover remains in the button path. `PadBar.cs:133-134` passes Highlight for Delete/New; pointer entry calls RefreshHighlight (`UiButton.cs:147`), which selects `Win11Fast` when active (`:139-144`). `Motion/MotionTokens.cs:14` defines that as 167 ms. The face wash uses 83 ms, but the glyph's hover color still takes 167 ms. This fails the explicit review requirement and is omitted from section 10 and the deviations. Smallest fix: use the shared 83 ms hover duration in both directions and check the actual highlight path, not only the HoverWash token.

5. [major] `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs:76` — Shortcut spacing is 8 px (`Space.S`, `Theme/Space.cs:8`), while lab `Proposed/Tip.cs:23` and approved `principles/TOOLTIP-PRINCIPLES.md:21` both specify 16 px. Calling `Tip.Set(anchor, text, shortcut)` therefore builds a visibly different card; no current app call passes a separate shortcut yet. The constant is absent from section 10. Smallest fix: use a named 16 px shortcut-gap token and assert that measured margin in the tooltip capability check. Severity follows the card's explicit “mismatch is rework” rule.

## Behavior changes check

Report's list vs diff: **missing** the Ink Caret change, the loss of menu presenter suppression, the surviving 167 ms glyph hover, the alternate Filled mixing direction, and the 8 px shortcut gap. The reported face wash steps, full-face disabled dimming/focusability, pin backwash, shared tooltip delay and amber Accent pair are present.

Shared methods/callers checked:

| API/change | Callers and contract result |
| --- | --- |
| ChromeButton.Create → UiButton.Create | `Kit.cs:22,26` (IconButton/Plain wrappers), `PadBar.cs:133,134,218,219,221,236`, `PadWindow.Bar.cs:78`, `PadWindow.Layout.cs:313,740,811,813`; signatures and click dispatch retained. Recipe/state differences are audited above and below. |
| Kit wrappers | IconButton consumers: SearchOverlay.cs:80,82,84; SettingsWindow.cs:261; Kit.PanelHeader at Kit.cs:61. Plain consumers: SettingsParts.cs:172,261,334,375,396,418,466,496,522; SettingsWindow.cs:314; Kit.Toggles at Kit.cs:40. Existing caller-supplied content and geometry remain; stock menu suppression is the separate failure above. |
| SetIcon | Only production caller `PadWindow.Bar.cs:89`; still replaces the swap glyph while preserving the outer face. New optional Color support and harmless return for a non-Border do not break this caller. |
| Contrast.OnAccent / ButtonPaint | OnAccent is consumed by ButtonPaint and checks; ButtonPaint is consumed by UiButton and checks. Fill mixing differs as finding 3. Pure selected paint exists, but real selected rendering has the limitation below. |
| Tip.Set | Exactly eight production call sites: PadView.cs:762; UiButton.cs:74; PadMenu.cs:144; PadBar.cs:159,237; PadWindow.Bar.cs:91; PadWindow.Layout.cs:449; SettingsParts.cs:523. Strings/null clearing preserved. The new wrapper intentionally also supplies tips to named text/count buttons. No call supplies shortcut/reason yet. |
| GlyphIcon move | Moved from UI/Kit.cs to UI/Controls/GlyphIcon.cs; rendering/cache/centering logic retained and feature callers qualified/imported. No new Model/Editor dependency. |

## Scope and plan check

Most hunks serve the Plan's After: shared recipe and wrappers, token promotion, tooltip migration, GlyphIcon move to satisfy the controls-layer boundary, layer checks, contract/selftest/snapshot updates. No show/hide implementation hunk changed. Pager geometry is retained.

**Out of bounds / unlisted deviations:** Palette.cs:45 changes another palette role; Kit.cs:97 changes the menu's effective style coverage; ButtonPaint.cs:50 changes the lab mix rule; UiButton.cs:142 and Tip.cs:76 fail the requested match. Report section 5 does disclose the prototype's 4 px icon radius versus the written 8 px rule, and immediate disabled opacity versus the written 160 ms rule. Those are recorded separately below rather than silently called exact prototype matches.

The after-speed baseline and hand comparison remain outstanding (explicitly not performed in the implementation report). Existing gate evidence is a reported pass, not evidence that those manual requirements were completed.

## Unproven risks

- Actual keyboard focus-adornment presentation, popup clipping and disabled hover need the planned dev-copy hand test; source checks establish hooks, not live appearance.
- ButtonSpec.Selected is read only for Dot content; UiButton never requests ButtonState.Selected from ButtonPaint. Filled/Tonal selected colors and strokes are math-tested but not exposed by the current control recipe; later consumers may need a real selected-state contract.
- Disabled fade and wash share one cancellation handle; hover/leave during the 160 ms transition can restart it. Detached/reduced selftests snap and do not exercise that live timing.
- Required after-speed samples are absent, so unchanged show/hide source does not establish the requested performance result.

## Checks run

- Read all product diff hunks and surrounding shared-control/caller code; inspected state, event lifetime, null/update handling, layer boundaries and contracts against all nine skill checklist items. No new unbounded external subscriptions or data/save failure path found.
- Independently read all five requested lab records and all five requested Proposed sources; followed token aliases into the live lab Kit files. Section 10 was used as an inventory, not as evidence.
- `git diff --check refactor/A40-ui-library...HEAD -- product`: exit 0, no output.
- Source searches: eight Tip.Set production sites; direct ToolTip.SetTip confined to wrapper; one remaining Win11Fast use in UiButton; menu still has class plain; Ink Caret change confirmed against base.
- Read-only Python arithmetic probe: Snow white contrast 3.9365; fallback #111111; .12 mix product #488CF7 vs lab #296DD8; .24 mix product #619BF8 vs lab #245EBB. This is formula verification, not an app-rendering probe.
- Supplied gate report says Build PASS (0 warnings/errors), SELFTEST PASS, 57 contract rows (55 pass, 1 manual, 1 deferred). Reviewer did not rerun build/selftest; exact code paths and the arithmetic probe establish findings. No temporary build/probe folder was created.
- No product files, branch, index, STATUS or external lab files changed. Only this review report was written.

## Lab match (independent)

Path key: product paths below are relative to `product/AntiNotepad/`. `P/` means the supplied absolute lab source root `C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_fdc34f74-a5e0-4f81-8dcc-558ec877a463/control-lab/lab/Proposed/`; `K/` means its sibling `Kit/`. `R/` means `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/research/control-library/`. All values and aliases were read during this review.

### Section 10 constants, independently checked

| Constant / behavior | Product (file:line), actual | Lab (file:line), actual | Match |
| --- | --- | --- | --- |
| Plain/Outlined hover | Theme/ButtonTokens.cs:27, .14/.11; Buttons/ButtonPaint.cs:57 under UI/Controls | P/ProposedPaint.cs:8, .14/.11 | Match |
| Plain/Outlined pressed | Theme/ButtonTokens.cs:28, .28/.24 | P/ProposedPaint.cs:9, .28/.24 | Match |
| Plain/Outlined selected | Theme/ButtonTokens.cs:29, .38/.36 | P/ProposedPaint.cs:10, .38/.36 | Match (pure paint; control limitation above) |
| Filled hover/pressed amounts | Theme/ButtonTokens.cs:30, .12/.24 | P/ProposedPaint.cs:12, .12/.24 | Match amounts |
| Filled mix colors/direction | UI/Controls/Buttons/ButtonPaint.cs:49-51, opposite fallback text luminance | P/ProposedPaint.cs:32, dark→white/light→black | **Mismatch**, e.g. default Snow, finding 3 |
| Tonal rest | Theme/ButtonTokens.cs:31, .18/.14 | P/ProposedPaint.cs:13, .18/.14 | Match |
| Tonal hover | Theme/ButtonTokens.cs:32, .34/.30 | P/ProposedPaint.cs:14, .34/.30 | Match |
| Tonal pressed | Theme/ButtonTokens.cs:33, .52/.48 | P/ProposedPaint.cs:15, .52/.48 | Match |
| Tonal selected | Theme/ButtonTokens.cs:34, .60/.60 | P/ProposedPaint.cs:16, .60/.60 | Match (pure paint) |
| Wash duration | UI/Controls/Buttons/UiButton.cs:104-106; Motion/MotionTokens.cs:14-15, 83 ms | P/ActionButton.States.cs:33; K/MotionTokens.cs:14, 83; R/rules/LOCKED-DECISIONS.md:29 | Match face wash; glyph hover is a separate **mismatch** below |
| Press timing | UI/Controls/Buttons/UiButton.cs:111-124, immediate press and keyboard release; pointer release fades | P/ActionButton.States.cs:40-43, same | Match |
| Disabled duration | UI/Controls/Buttons/UiButton.cs:104; Motion/MotionTokens.cs:23, 160 ms | R/principles/BUTTON-PRINCIPLES.md:42, 160; P/ActionButton.cs:87, immediate | Match written rule; **prototype mismatch** (disclosed) |
| Standard face height | UI/Controls/Buttons/ButtonSpec.cs:29-30; Theme/ChromeTokens.cs:19, 32 | P/ActionButton.cs:48,59; K/ChromeTokens.cs:19, 32 | Match standard face (lab also has outer min 40 at P/ActionButton.cs:65; product preserves 32 hit target) |
| Icon radius | Theme/ButtonTokens.cs:21; Theme/ChromeTokens.cs:44, 8 | R/principles/BUTTON-PRINCIPLES.md:27, 8; P/ActionButton.cs:59 and P/SpecialButton.cs:35 use K/Shape.cs:8, 4 | Match written rule; **prototype mismatch** (disclosed) |
| Text/plain radius | Theme/ButtonTokens.cs:22; UI/Kit.cs:25-26, 4 | P/ActionButton.cs:59; K/Shape.cs:8, 4 | Match wrapper; direct text ButtonSpec defaults to 8 at ButtonSpec.cs:31 unless caller sets Radius |
| Focus ring width/inset/opacity/color | UI/Controls/Buttons/UiButton.cs:56-62; Theme/Shape.cs:11; Theme/Paint.cs:27: 2/1/.9/Ink | P/ActionButton.cs:61; K/Shape.cs:11; K/Paint.cs:27, same | Match generic action geometry; special pin focus differs below |
| Disabled face opacity | UI/Controls/Buttons/UiButton.cs:87; Theme/Paint.cs:26, .5 | P/ActionButton.cs:87; K/Paint.cs:26, .5 | Match; disabled non-focusability at UiButton.cs:129 vs P/ActionButton.States.cs:46 also matches |
| Toggled pin backwash and glyph | UI/Controls/Buttons/UiButton.cs:24,184-193; Theme/Paint.cs:49, Tonal + alpha 110 | P/SpecialButton.cs:73-84; K/Paint.cs:49, Tonal + 110 | Match; actual caller supplies Accent at UI/PadWindow.Bar.cs:29, and keeps overlay order |
| Tooltip radius | UI/Controls/Tooltips/Tip.cs:93; Theme/Shape.cs:8, 4 | P/Tip.cs:32; K/Shape.cs:8, 4 | Match |
| Tooltip padding | Theme/TooltipTokens.cs:17, 10/6/10/7 | P/Tip.cs:18, same | Match |
| Tooltip max width | Theme/TooltipTokens.cs:9; UI/Controls/Tooltips/Tip.cs:70-71, 320 with label width 300 or 260 | P/Tip.cs:17,21, same | Match formulas; neither implementation bounds an arbitrarily long shortcut column |
| Tooltip card margins | UI/Controls/Tooltips/Tip.cs:90-91; Theme/TooltipTokens.cs:10-11; Theme/Shape.cs:23, 8/2/8/12 | P/Tip.cs:17,32; K/Shape.cs:23, same | Match |
| Tooltip gap | Theme/TooltipTokens.cs:12; UI/Controls/Tooltips/Tip.cs:46, 4 | P/Tip.cs:47, 4 | Match |
| Tooltip delay | Motion/TimingTokens.cs:7; UI/Controls/Tooltips/Tip.cs:44, 450 | P/Tip.cs:46; K/TimingTokens.cs:7, 450 | Match hover delay; keyboard opens directly on focus on both sides |
| Amber accents | Theme/Palette.cs:34,46, #AF5B00/#FFA554 | K/Palette.cs:34,46; R/rules/LOCKED-DECISIONS.md:27, same | Match accents; extra Caret change violates plan |
| On-accent text | Theme/Contrast.cs:41-45, dark #1A1A1A / light white, 4.5 threshold, BestText fallback | P/ProposedPaint.cs:30; K/Contrast.cs:9,11,38, same | Match text choice on resting Accent |

### Additional constants and behavior omitted from section 10

Every named constant in ButtonTokens and TooltipTokens is included above or below; additional numeric/paint inputs used in the three requested control/paint files are covered here too. Formula bookkeeping (0/1 interpolation endpoints, channel rounding and transparent resets) is grouped separately from visible dimensions.

| Constant / behavior | Product (file:line), actual | Lab (file:line), actual | Match |
| --- | --- | --- | --- |
| CountBaseWidth | Theme/ButtonTokens.cs:7 → Theme/ChromeTokens.cs:50, 32 | K/ButtonTokens.cs:7 → K/ChromeTokens.cs:50, 32 | Match |
| CountDigitWidth | Theme/ButtonTokens.cs:8 → Theme/ChromeTokens.cs:51, 14 | K/ButtonTokens.cs:8 → K/ChromeTokens.cs:51, 14 | Match |
| CountHeight | Theme/ButtonTokens.cs:9 → Theme/ChromeTokens.cs:65, 32 | K/ButtonTokens.cs:9 → K/ChromeTokens.cs:65, 32 | Match |
| CountRadius | Theme/ButtonTokens.cs:10 → Theme/ChromeTokens.cs:46, 8 | K/ButtonTokens.cs:10 → K/ChromeTokens.cs:46, 8 | Match |
| CountFontSize | Theme/ButtonTokens.cs:11 → Theme/ChromeTokens.cs:49, 12 | K/ButtonTokens.cs:11 → K/ChromeTokens.cs:49, 12 | Match |
| DotTargetWidth | Theme/ButtonTokens.cs:12 → Theme/ChromeTokens.cs:63, 24 | K/ButtonTokens.cs:12 → K/ChromeTokens.cs:63, 24 | Match |
| DotTargetHeight | Theme/ButtonTokens.cs:13 → Theme/ChromeTokens.cs:64, 32 | K/ButtonTokens.cs:13 → K/ChromeTokens.cs:64, 32 | Match |
| DotHoverRadius | Theme/ButtonTokens.cs:14 → Theme/ChromeTokens.cs:47, 8 | K/ButtonTokens.cs:14 → K/ChromeTokens.cs:47, 8 | Match |
| DotWidth | Theme/ButtonTokens.cs:15 → Theme/ChromeTokens.cs:60, 8 | K/ButtonTokens.cs:15 → K/ChromeTokens.cs:60, 8 | Match |
| DotSelectedWidth | Theme/ButtonTokens.cs:16 → Theme/ChromeTokens.cs:59, 16 | K/ButtonTokens.cs:16 → K/ChromeTokens.cs:59, 16 | Match |
| DotHeight | Theme/ButtonTokens.cs:17 → Theme/ChromeTokens.cs:61, 8 | K/ButtonTokens.cs:17 → K/ChromeTokens.cs:61, 8 | Match |
| DotRadius | Theme/ButtonTokens.cs:18 → Theme/ChromeTokens.cs:62, 4 | K/ButtonTokens.cs:18 → K/ChromeTokens.cs:62, 4 | Match |
| DotBorderThickness | Theme/ButtonTokens.cs:19 → Theme/ChromeTokens.cs:68, 1 (0 when filled/selected) | K/ButtonTokens.cs:19 → K/ChromeTokens.cs:68; K/ChromeButton.cs:63, same | Match |
| Target | Theme/ButtonTokens.cs:20 → Theme/ChromeTokens.cs:19, 32 | K/ButtonTokens.cs:20 → K/ChromeTokens.cs:19, 32 | Match retained target; Proposed action outer min 40 noted above |
| SaveRetryWidth | Theme/ButtonTokens.cs:23, 88 | K/ButtonTokens.cs:24, 88 | Match |
| SaveQuitWidth | Theme/ButtonTokens.cs:24, 104 | K/ButtonTokens.cs:25, 104 | Match |
| InkRest / FilledRest | Theme/ButtonTokens.cs:26,30, both 0 | P/ProposedPaint.cs:7,11, both 0 | Match |
| Icon glyph size | UI/Controls/Buttons/UiButton.cs:161,178,184 → Theme/ChromeTokens.cs:20, 16 | P/SpecialButton.cs:80 → K/ChromeTokens.cs:20, 16; P/ActionButton.cs:51 uses literal 20 | Match pin/preserved chrome; **prototype mismatch** against generic ActionButton's 20 (written standard at R/principles/BUTTON-PRINCIPLES.md:20 is 16) |
| Text font size/default weight | UI/Controls/Buttons/UiButton.cs:201-202; ButtonSpec.cs:22 → Theme/Typography.cs:15,20, 14/Regular | P/ActionButton.cs:52; K/ChromeButton.cs:40; K/Typography.cs:15,20, 14/Regular | Match standard text |
| Count ink/weight/tabular digit feature | UI/Controls/Buttons/UiButton.cs:212-218, Muted/Strong/tnum=1 | K/ChromeButton.cs:48-52, same | Match |
| Count width formula minimum digit count | UI/Controls/Buttons/UiButton.cs:26, max(length,1) | K/ChromeButton.cs:28, max(length,1) | Match |
| Dot fill/stroke roles | UI/Controls/Buttons/UiButton.cs:227-229, selected Color / filled FilledColor / empty transparent; stroke Color or EmptyColor | K/ChromeButton.cs:61-63, same | Match |
| Outlined stroke | UI/Controls/Buttons/ButtonPaint.cs:25; UiButton.cs:38, Faint / 1 px; other rest styles 0 px | P/ActionButton.cs:83-84; R/principles/BUTTON-PRINCIPLES.md:35, same | Match |
| Selected strokes | UI/Controls/Buttons/ButtonPaint.cs:26-27, best text / contrast-adjusted Accent; UiButton.cs:38 still 0 px for Filled/Tonal | P/ActionButton.cs:62,85-86, 1 px independent selectedBorder in best text / Accent | **Mismatch in rendering capability**: returned paint strokes are never drawn for Filled/Tonal and selected state is not driven (risk above); tonal stroke also gains a contrast adjustment |
| Non-filled Ink contrast floor | UI/Controls/Buttons/ButtonPaint.cs:19-22 → Theme/Contrast.cs:9, 4.5 with EnsureOn | P/ActionButton.cs:49, unchanged p.Ink; R/principles/BUTTON-PRINCIPLES.md:60 requires 4.5 text / 3 glyphs | Match written contrast goal; **prototype algorithm differs** (product adjusts text Ink) |
| Filled endpoint luminance cutoff | UI/Controls/Buttons/ButtonPaint.cs:50, .5 | P/ProposedPaint.cs:32, no luminance cutoff; mode determines endpoint | **Mismatch**, finding 3 |
| Color alpha scaling / rounding | UI/Controls/Buttons/ButtonPaint.cs:19,37,73-74, A/255 and round(A*amount) | P/ProposedPaint.cs:19, round(255*clamp(amount,0,1)*A/255) | Match for the fixed [0,1] token values |
| Brush/full-face opacity defaults | UI/Controls/Buttons/UiButton.cs:87,141, 1 enabled / 0 highlight off / 1 on; UiButton.cs:239-243 interpolates all channels | P/ActionButton.cs:87; P/ActionButton.States.cs:30-34; K/ChromeButton.cs:100-101, same endpoints | Match endpoints; implementation tween representation differs |
| Face/button padding and base border | UI/Controls/Buttons/UiButton.cs:40,47-49, zero; transparent base | P/ActionButton.cs:64, zero/transparent | Match outer reset; lab text wash has Space.M=12 side padding at P/ActionButton.cs:60; product text LabelMargin is caller supplied |
| Hover-highlight duration | UI/Controls/Buttons/UiButton.cs:142, 167 in / 83 out | P/ActionButton.States.cs:33; P/SpecialButton.cs:67; R/rules/LOCKED-DECISIONS.md:29, 83 hover | **Mismatch**, finding 4 (legacy K/ChromeButton path still has 167, not the approved Proposed hover standard) |
| Hover easing | UI/Controls/Buttons/UiButton.cs:106,144; Motion/MotionTokens.cs:17-18, enter (0,0,0,1), exit (1,0,1,1) | P/ActionButton.States.cs:34; K/MotionTokens.cs:16-17, same | Match normal enter/leave; product selects easing by target state rather than direction of level |
| Pin focus geometry | UI/Controls/Buttons/UiButton.cs:58-60, inset 1 / radius 8 / width 2 | P/SpecialButton.cs:35,39,43, outer ring with 2 px gap, radius 4+2+2=8 / width 2 | **Prototype mismatch** in placement; written generic focus rule R/principles/BUTTON-PRINCIPLES.md:28 specifies inset 1 |
| Tooltip shortcut reserved width | Theme/TooltipTokens.cs:13; UI/Controls/Tooltips/Tip.cs:71, 40 | P/Tip.cs:21, 40 | Match |
| Tooltip shortcut gap | UI/Controls/Tooltips/Tip.cs:76 → Theme/Space.cs:8, 8 | P/Tip.cs:23; R/principles/TOOLTIP-PRINCIPLES.md:21, 16 | **Mismatch**, finding 5 |
| Tooltip reason-line spacing | UI/Controls/Tooltips/Tip.cs:85 → Theme/Space.cs:8, 2 | P/Tip.cs:26, 2 | Match |
| Tooltip font size | UI/Controls/Tooltips/Tip.cs:114 → Theme/Typography.cs:20, 12 | P/Tip.cs:21,23,25 → K/Typography.cs:20, 12 | Match |
| Tooltip text/metadata colors and threshold | UI/Controls/Tooltips/Tip.cs:70,75,84,115, Ink/Muted on Surface, EnsureOn 4.5 | P/Tip.cs:21,23,25; K/Contrast.cs:9, same | Match |
| Tooltip fill/border | UI/Controls/Tooltips/Tip.cs:94-96; Theme/Shape.cs:11; Theme/Paint.cs:20, Surface / Faint at .5 / 1 px | P/Tip.cs:32-33; K/Paint.cs:20, same | Match |
| Tooltip ShadowBlur | Theme/TooltipTokens.cs:16 → Theme/Shape.cs:23, 16/2=8 | P/Tip.cs:34 → K/Shape.cs:23, 8 | Match |
| Tooltip shadow Y / dark-light alpha / RGB | UI/Controls/Tooltips/Tip.cs:100-102; Theme/Shape.cs:23-24; TooltipTokens.cs:15: 4 / 110,40 / black(0,0,0) | P/Tip.cs:34; K/Shape.cs:23-24, same | Match |
| Tooltip PopupChromeRadius and chrome reset | Theme/TooltipTokens.cs:14; UI/Controls/Tooltips/Tip.cs:125-132, radius/border/padding 0, transparent | P/Tip.cs:39-42, same | Match |
| Tooltip popup max width / multiplier | UI/Controls/Tooltips/Tip.cs:132, 320+2*8=336 | P/Tip.cs:42, same | Match |
| Tooltip placement/focus/Esc | UI/Controls/Tooltips/Tip.cs:45,50-59, Bottom; Tab/Directional open, blur/Esc close | P/Tip.cs:47-51, same | Match source hooks; actual UI untested |
| Tooltip ShowOnDisabled | UI/Controls/Tooltips/Tip.cs:47, true | R/principles/TOOLTIP-PRINCIPLES.md:22 requires true; P/Tip.cs:45-51 does not set it | Match written requirement; wrapper adds explicit setting absent in prototype |
| Disabled wash/focus behavior | UI/Controls/Buttons/UiButton.cs:128-130 → ButtonPaint.cs:60,69: Plain/Outlined clear; Tonal uses rest tint; Filled rest accent; Focusable false | P/ActionButton.States.cs:46 resets level; P/ActionButton.cs:87-88, same disabled rest face and hidden ring | Match disabled rest-state recipe, with duration difference recorded above |

No claim of live visual equivalence is made. The exact prototype divergences and approved written-rule matches are explicitly distinguished; findings 3–5 are additional mismatches not disclosed in the implementation table.

VERDICT: rework
