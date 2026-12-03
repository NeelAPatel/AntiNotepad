# A40-ui-library: structure plan (A40a), moved out of the card

Findings and Plan as approved by the user on 2026-11-28 (palette-only themes, `Motion/` + `UI/Motion`, `TimingTokens`). The card keeps a summary.

## Findings
Tier for A40a: Medium (docs-only planning for a Medium umbrella; no product code). Evidence read 2026-11-27: this card, `LEDGER.md`, `LOCKED-DECISIONS.md` (1-25), `arch-research.md`, `control-inventory.md`, the A39 target map, `Kit.cs`, `SettingsParts.cs`, `Theme/` and `Motion/` files, A39a's `ButtonSpec.cs`, `Layers.cs` rules, `docs/design-contract.md`, `.claude/rules/coding.md`. Counts are this chat's own greps; no Codex run was needed because the A39 control inventory already existed.

**Where things are now**
- Controls are hand-built in two helper files: `UI/Kit.cs` (282 lines: `IconButton`, `Plain`, `Toggles`, `PanelHeader`, `Section`, `InputStyles`) and `UI/SettingsParts.cs` (698: `Card`, `Row`, `SubRow`, `Expander`, `Seg`, `Toggle`, `Dropdown`, `TextButton`), plus `PadMenu.MenuButton` and `HotkeyRecorder.MakeButton`. `Kit.IconButton` has 15 call sites, `Kit.Plain` 17, `Kit.Toggles` 1; `ToolTip.SetTip` 8 sites; `new Button` 19.
- Product code has no stock Slider, ComboBox, NumericUpDown, ToggleSwitch, ProgressBar, ListBox, Flyout or MenuFlyout. So slider/number, ChoiceField, menus, badges and progress are **new controls**, not restyles.
- Tokens: `Theme/` (Palette, Paint, Shape, Space, Typography, Contrast, `ChromeTokens` 149 lines holding chrome and Settings sizes, `DevSlotTokens`; A39a adds `ButtonTokens`). Time values: `Motion/MotionTokens` (Win11 83/167/250 ms plus tuned physics `Edge*`, `Horizontal*`), `Motion/Anim`, `Motion/EdgeBand`. `ButtonTokens.TooltipDelayMs` = 450 is the only delay token.
- A39a (`UI/Chrome/Buttons/ChromeButton.cs` 181 lines, `ButtonSpec.cs` 34) is merged into the A39 umbrella branch only, not dev. It already is "a control plus a Spec record", the shape A40 wants everywhere.
- The Fluent Regular icon font is **already bundled** (`Assets/Fonts/FluentSystemIcons-Regular.ttf`); only the Filled font (pin) is new, and 21 Segoe icons in `Icons.cs` need remapping.
- Layer rules (`SelfTest/Layers.cs`): Theme, Model, Platform and **Editor** must not reference UI. The `Motion` namespace is used by Editor (`Editor/Motion.cs`, `PadView.cs`) and UI. So a library under `UI/` cannot be used from `Editor/` (A39d's `PadContextMenu`).
- A39's target map names `UI/Kit/` (A39c) and `UI/Chrome/Buttons`; both overlap this library, and A40 supersedes `UI/Kit/`.

**Conflicts with existing docs (become questions below)**
- `docs/design-contract.md`: field focus is a 2 px ring, but lab decision 13 chose the Fluent bottom line. Its icon rule (14/16/20 px steps, "specified font") conflicts with decision 16 (20 px 1:1, Fluent Regular only).
- `coding.md` lacks the lab rule "never replace a stock control's template" and any spec-record convention; "one main type per file" collides with small Spec enums.
- Lab names that equal Avalonia types: `Button`, `ToggleSwitch`, `ProgressBar`.

## Plan
**Goal:** a control is one short spec call, values come from `Theme/` and `Motion/`, built from the 25 locked lab decisions. **Smallest change:** a folder and naming structure plus an ordered list of code children; no framework, no AXAML, no new dependency (the Filled icon font is the same MIT family as the bundled Regular; confirm in `docs/dependencies.md` at that child).

### 1. Folder tree (namespace mirrors folder; one main type per file, named after it)
```
Theme/                          sizes, colors, shapes; no controls, no time values
  Palette, Paint, Shape, Space, Typography, Contrast      existing, unchanged
  ChromeTokens.cs               chrome-only sizes (pill, pager, bars); Settings sizes move out
  ButtonTokens.cs (A39a)        button sizes/radii; decision-1 wash alphas added
  <Family>Tokens.cs             only when a family has ~6+ values: ToggleTokens, FieldTokens, ListTokens,
                                MenuTokens, TooltipTokens, DialogTokens, ToastTokens, SettingsTokens,
                                BadgeTokens, TabTokens
  BadgeColor.cs, BadgePaint.cs  fixed-hue OKLCH colors (pure math); ProgressTone.cs
Motion/                         every TIME value and curve; shared by Editor and UI
  MotionTokens.cs               existing; hover/press wash 83 in and out added
  TimingTokens.cs (new)         TooltipDelayMs 450, toast durations 1300/2400/7000 (decisions 17, 18)
  Anim.cs, EdgeBand.cs          existing, unchanged
UI/
  Motion/                       UI-only animation helpers that read Motion/ values
    HoverWash.cs                layered tint-under-wash highlight (decisions 14, 20)
    Appear.cs, PageTransition.cs   167 ms fade + 6 px rise; micro-animation helper (decision 8)
  Controls/                     THE LIBRARY. One folder per family: control, its Spec, paint helper
    Buttons/    UiButton.cs (ex ChromeButton), ButtonSpec.cs (A39a), ButtonStyle.cs (Plain/Outlined/Filled/Tonal), ButtonPaint.cs
    Toggles/    UiToggle.cs, SegmentedControl.cs, ChipGroup.cs, SelectionSignal.cs (ring / tint / both)
    Inputs/     TextField.cs, NumberField.cs, SliderField.cs
    Lists/      ChoiceField.cs (ComboBox restyle), ListRow.cs, RowHighlight.cs
    Menus/      MenuStyle.cs (stock MenuFlyout restyle), MenuSpec.cs
    Tooltips/   Tip.cs (wrapper on stock ToolTip)
    Dialogs/    Dialog.cs, DialogSpec.cs, Toast.cs, ToastSpec.cs (Closable, Action), ToastKind.cs
    Settings/   SettingsPage, SettingsColumns, SettingsGroup, SettingsItem, SettingsExpander, SettingsSubItem, SettingsSidebar
    Status/     Badge.cs (+ Badge.Attach), UiProgressBar.cs, ProgressRing.cs
    Navigation/ TabBar.cs, TabSpec.cs
    Styles/     LibraryStyles.cs (replaces Kit.InputStyles; scrollbar stays stock)
  Chrome/                       A39 chrome slices (TopBar, BottomBar, ChromeButtons table) CALL the library
  Settings/Pages/               A39c pages, written with the Settings pieces
```
Every lab-locked name has a place: Button steps and micro-animation -> `Buttons/ButtonStyle` + `ButtonTokens` + `UI/Motion`; ToggleSwitch, segments, chips -> `Toggles/`; slider (150 px track, 32 px hit rail) and number field -> `Inputs/`; one TextField on the stock template -> `Inputs/TextField`; ComboBox, ListBox, ListRow -> `Lists/`; stock MenuFlyout -> `Menus/`; `Tip` and `TimingTokens.TooltipDelayMs` -> `Tooltips/` and `Motion/`; dialogs and `ToastSpec` -> `Dialogs/`; the seven Settings pieces -> `Settings/`; `Badge`, `Badge.Attach`, `BadgeColor`, `BadgePaint`, `ProgressBar`, `ProgressRing`, `ProgressTone` -> `Status/` and `Theme/`; `TabBar`, `TabSpec`, `PageTransition` -> `Navigation/` and `UI/Motion/`; scrollbar -> stock (drop the Opacity .5 style in `LibraryStyles`).

**Themes (user, 2026-11-28):** only palette swaps (text, editor and chrome colors); the current eight palettes are kept and no skins, density modes or alternative layouts are planned. So: no `UiTheme` record, no theme-derived tokens. Sizes, radii and timings stay plain constants; **every color a control draws is a `Palette` role or a `Paint`/`BadgePaint` result**, never a literal, so a new palette needs no control edit.

**One control folder, only as many files as earn it:** `<Name>.cs` (view: builds visuals, wires input), `<Name>Spec.cs` (what the caller says), and a pure `<Name>Paint.cs` only where state-to-color logic exists (Button, Toggle, Badge, Toast, ListRow): `(state, style, palette)` gives fill, ink, stroke, so `--selftest` sweeps it over all palettes and accents for contrast without opening a window. Small families (Tip, ProgressRing, Divider) stay one or two files. Controls restyled from stock add a `<Name>Style.cs` of resources instead of a view. Not built: gallery window, `Ui` facade, scaffolder, view-swapping factories (nothing needs them while themes are palette swaps).

**Naming rule:** lab name where it exists, `Ui` prefix only where Avalonia has the same type (`UiButton`, `UiToggle`, `UiProgressBar`). A spec is a `<Name>Spec` record with `init` properties and token defaults; one static factory per variant; no feature code inside `Controls/`.

### 2. What moves or becomes a thin caller
| Today | After | Step |
|---|---|---|
| `UI/Chrome/Buttons/ChromeButton`, `ButtonSpec` (A39a) | `git mv` to `UI/Controls/Buttons/`; `ChromeButton` becomes `UiButton` | A40c |
| `Kit.IconButton`, `Kit.Plain` | thin callers of `UiButton`, deleted when callers are gone | A40c to A40h |
| `Kit.Toggles`, `SettingsParts.Seg`, `Toggle` | callers of `Toggles/`, then deleted | A40d |
| `SettingsParts.Dropdown`, `PadMenu.MenuButton` | callers of `Lists/`, `Menus/` | A40e |
| `SettingsParts.Card/Row/SubRow/Expander/TextButton`, `Kit.Section/PanelHeader` | `Settings/` pieces and `UiButton` | A40f |
| `Kit.InputStyles` (incl. whole-bar Opacity .5 scrollbar style) | `Styles/LibraryStyles` | A40d, A40h |
| `ButtonTokens.TooltipDelayMs` | `TimingTokens.TooltipDelayMs` | A40b |
| `UI/Kit/` in A39c's plan | replaced by `UI/Controls/` (note to Master 8) | now |
| `Kit.cs`, `SettingsParts.cs` | emptied and deleted; their `size-exceptions.tsv` lines dropped | A40h |

### 3. A39a fold-in
`UI/Chrome/Buttons/*` moves with `git mv` into `UI/Controls/Buttons/` (namespace `AntiNotepad.UI.Controls.Buttons`). A39's `ChromeButtons.cs` (the table feeding top bar and overflow menu) stays in `UI/Chrome/` because it is feature wiring, not a control. A39a's states and variants (icon, text, count, dot, toggled) are kept and extended with the lab's four styles and steps. A40c depends on A39a being in the branch A40 children start from.

### 4. Token ownership
| Kind | Owner | Rule |
|---|---|---|
| Color roles, hues, contrast | `Theme/Palette`, `Paint`, `BadgePaint` | one hue per role in light and dark; no literal colors in controls |
| Space, shape, type | `Theme/Space`, `Shape`, `Typography` | scale steps only |
| Per-control sizes, wash alphas | `Theme/<Family>Tokens` (plain constants) | spec defaults point here; palettes never change them |
| Durations, curves, delays | `Motion/MotionTokens`, `TimingTokens` | `UI/Motion` helpers only read them; no duration literal in `Controls/` |
| Animation helpers | `UI/Motion/` | may use Avalonia; Editor cannot |

### 5. Order of the code children (one writer at a time; each branches off the A40 umbrella, merges back `--no-ff`)
| Step | Content | Tier | Unblocks |
|---|---|---|---|
| A40b-timing-tokens | `TimingTokens`, 83 ms hover constants, move tooltip delay, layer rules | Low | all |
| A40c-button-tip | fold A39a, four styles and steps, micro-animation helper, accent hue per role and the Button re-check, `Tip` replaces 8 `SetTip` sites | Medium | rest |
| A40d-toggles-inputs | ToggleSwitch, segments (fix bold-width shift), chips, TextField, NumberField, SliderField | Medium | A40f |
| A40e-lists-menus | ChoiceField, ListRow, RowHighlight, MenuStyle | Medium | A39d |
| A40f-settings-kit | seven Settings pieces, TabBar, PageTransition, icon remap to Fluent Regular 20 px plus Filled pin | Medium | A39c |
| A40g-status-feedback | Badge, progress, Dialog, Toast (Warning = Alert yellow, tinted pill, Closable) | Medium | |
| A40h-retire-kit | delete `Kit.cs`, `SettingsParts.cs`, scrollbar style, regenerate contract, docs | Low | |
Each child runs its own Findings, Plan and Approve and sets its own tier. No new lab: visible design is approved; the only re-check is Button in A40c.

### 6. Selftests and design contract
- **Layer rules added:** `Controls` and `UI.Motion` may not reference UI feature types (`PadWindow`, `SettingsWindow`, `Shortcuts`) or `Model`; `Motion` and `Theme` may not reference `UI`. The existing "Editor must not reference UI" rule gets one narrow exception, `UI.Controls` and `UI.Motion`, so Editor (A39d context menu, tooltips) can use the library.
- **New capability checks** (`SelfTest/Controls.<Family>.cs`, each at most 400 lines): every Spec builds its control; `ToolTip.SetTip` only in `Tip`; `new Button(` only in `Controls/Buttons`; no duration literal in `Controls/`; new color roles pass 4.5:1 text and 3:1 marks on the 8 palettes x accents (extends `Contrast.cs`); Warning maps to Alert; a segment has the same width selected or not; 83 ms is the only hover duration.
- **Existing checks edited with their step:** `SelfTest/UI.cs`, `Bar.cs`, `Design.cs`, `Icons.cs`, `Contrast.cs` wherever they name Kit, SettingsParts or ChromeButton; `Design.cs` screen walk gains the library screens per step.
- **Contract:** one "Custom controls" row per drawn family (slider track, badge, progress ring, toast time bar, segment slider); rewrite the Icons, Focus and Motion rules to match decisions 13, 16, 20; run `pwsh tools/check-design-contract.ps1 -Write` every step.

### 7. Speed baseline per step (A39b's `tools/speed-baseline.ps1` and `docs/speed-baseline.md`, once merged)
- Library rule: no control construction added to `ShowResident` or `HideResident`; new controls build lazily (Settings, dialogs, toasts, menus on first use).
- Pad-chrome steps (A40c button, tip, icons; A40g toast): baseline before at branch cut and after Build; median and p95 inside A39b's tolerance, three sessions; a miss blocks Check.
- Settings-only steps (A40d, A40e, A40f): one baseline at A40f plus a Settings open-time line from the dev log before and after.
- A40b and A40h touch no pad path: no baseline.

### 8. Questions (one at a time)
1. Answered by the user, 2026-11-28 ("MotionDuration + UI/Motion"): `Motion/` keeps every duration and delay (shared with Editor); `UI/Motion` holds UI-only helpers. Read as the recommended option; the delay file keeps the lab's name `TimingTokens` (user, 2026-11-28).
2. Editor use of the library: planned as a narrow layer-rule exception (section 6); confirm in A40b Findings when the rule is edited.
3. Contract wording (focus, icons, motion) and `coding.md` additions (stock templates, spec convention, satellite enums): done in A40b and A40h.
4. Answered by Master 8, 2026-11-28: A40 children branch from the A39 umbrella tip (`refactor/A39-modularity-audit`) after A39b is merged into it (A39a already is); A39c's `UI/Kit/` becomes `UI/Controls/`; A39c stays paused until A40f lands.


## Lab inputs (copied from the card)
## What we know (lab results, all approved, nothing applied to product)
- Lab record, untracked in the main checkout: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\docs\research\control-library\`. Start with `LEDGER.md`, then `rules\LOCKED-DECISIONS.md` (decisions 1-25), `GROUND-RULES.md`, `LAB-CLOSING-DEBRIEF.md`; 12 `principles\*-PRINCIPLES.md` (Button, Toggles, Slider-Number, Text-Input, Dropdown-List, Menu-Flyout, Tooltip, Dialog-Toast, Expander-Settings, Badge-Progress, Nav-Tabs, Scrollbar); `matrices\STATE-MATRIX-*.md` (17 plus index); `lab-source\notes\`. Also `docs\research\arch-research.md`, `feature-folders.md`, `control-inventory.md`.
- Lab app source (its own local repo, closed): `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\control-lab\`.
- Names the lab locked: Button steps and micro-animation rule; ToggleSwitch, segments, chips; slider (150 px track, 32 px hit rail) and number field; one TextField (stock TextBox template); stock ComboBox/ListBox restyled, ListRow recipe, menus via stock MenuFlyout; `Tip` wrapper on stock ToolTip with `TimingTokens.TooltipDelayMs` 450; dialogs and `ToastSpec`; Settings pieces `SettingsPage`, `SettingsColumns`, `SettingsGroup`, `SettingsItem`, `SettingsExpander`, `SettingsSubItem`, `SettingsSidebar`; `Badge`, `Badge.Attach`, `BadgeColor`, `BadgePaint`, `ProgressBar`, `ProgressRing`, `ProgressTone`; `TabBar`/`TabSpec`, `PageTransition`; scrollbar stays stock Fluent.
- Product impacts the lab found (not applied): one icon set (Fluent UI System Icons Regular font, 20 px; 21 Segoe icons to remap; filled pin needs the Filled font); one tooltip wrapper (8 `ToolTip.SetTip` sites; `TimingTokens.TooltipDelayMs` replaces `ButtonTokens.TooltipDelayMs`); one hue per role in light and dark (accent #AF5B00 / #FFA554; accent button text light in light mode, dark in dark mode), so the locked Button tab needs a re-check; hover and press wash 83 ms in and out, 167 ms for things that appear or move; remove the whole-bar Opacity .5 scrollbar style (`UI/Kit.cs` about line 172); Warning toasts follow Alert yellow.
- Not global rules: reduced motion, keyboard-operable, concentric corners. Unreviewed: pager, recorder, list row, tree, rating, pickers. Open: high contrast, RTL.
- Product today: `UI/Kit.cs`, `UI/SettingsParts.cs`, `Theme/ButtonTokens.cs`, `Motion/MotionTokens.cs`, A39a's `UI/Chrome/Buttons/ChromeButton.cs` and `ButtonSpec.cs` (merged into the A39 umbrella, not dev). A39 map: `.claude/worktrees/refactor/A39-modularity-audit/.coord/tasks/A39-modularity-audit-target-map.md`; recommendation report `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_980342ca-8f99-435b-85f1-919c7df01155\arch-research.md`.

