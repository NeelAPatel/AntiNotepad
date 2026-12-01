# A40f-settings-kit: final evidence

## Mismatches

- Thin row: product also moves StackPanel trailing controls below the text; the lab excludes them (`SettingsItem.cs:87`, `SettingsKit.cs:37`).
- Tab bar: product clamps the underline to 0 px, while the lab clamps it to 8 px; the product overflow fades omit the lab's 1 px bottom margin (`TabBar.cs:62,99`, lab `TabBar.cs:49,77`).
- Colors: the product tab fade directly constructs a color in Navigation, violating the requested palette-helper rule (`TabBar.cs:63`); the lab uses the same construction (`TabBar.cs:50`).

## Goal

Close source and offline evidence for the Settings control library against the approved lab, without changing product behavior.

## Done

Compared every data row in the findings table against both source trees. The findings table has **23** data rows, despite the request describing 24. Source comparison does not establish rendered appearance or animation behavior.

## Files changed

This run: `SelfTest/Contracts.cs`, `SelfTest/Controls.Settings.cs`, `SelfTest/Design.cs`, `docs/design-contract.md`, and this report. The gate also writes `.coord/reports/A40f-settings-kit.gate.md`. Earlier runs' files are documented in reports b1–b5.

## Tests added

Separate contract rows identify expander, sidebar, page, icon and chrome-box promises. The existing icon registry and Settings checks are reused; added checks cover the header box at both sizes, selected sidebar bar position under Reduce motion, the page tokens, shared button construction, and direct Settings/Navigation color construction. Motion frames and actual key focus remain manual checks. `check-design-contract.ps1 -Write` succeeded offline.

## Not verified

Final offline build passed with 0 warnings and 0 errors. The final selftest completed within five minutes: the design hash matched `2dc9b71580dc48728a9821f20f0f6e19633668c999d2e6496072593c9ee2d745`, but SELFTEST FAIL remains solely on `settings-control-sources` for the tab fade. The gate ran before the final hash update and test-only adjustment. Cleanup of `build/A40f-settings-kit-check` was rejected by automatic policy before execution; the folder remains. No interactive app or installed copy was launched. Hand testing of animation frames, actual keyboard focus, search, and visual matching remains. The no-direct-color guard fails on the existing tab fade; this run does not change product behavior to resolve it.

## Gate

Offline gate: FAIL. Build passed with zero warnings; contract, format, seam and loop lint passed. Selftest failed on the new color guard and the then-outdated hash. Tokens failed for SettingsExpander spacing, TabBar radius and color, and SettingsSidebar radius. Scope and size warned; cleanup was skipped by the gate. The full output is in `.coord/reports/A40f-settings-kit.gate.md`. Survival flagged 32 lines; each is accounted for below. These are source-line survival observations, not proof that equivalent behavior survives.

### Survival flagged lines

- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Controls.Buttons.cs: Expect(builders.SequenceEqual(["product/AntiNotepad/UI/Controls/Buttons/UiButton.cs", "product/AntiNotepad/UI/` — Button-builder allowlist changed for the shared row button.
- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Controls.Buttons.cs: "button builders stay in UiButton and the planned PadMenu allowance");` — Button-builder allowlist changed for the shared row button.
- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Controls.Tooltips.cs: Expect(wrapperCalls == 8, "all eight tooltip sites use Tip.Set");` — Tooltip call-site count and its report changed as sidebar and tabs gained tips.
- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Controls.Tooltips.cs: report = failures.Count == 0 ? "shared card, cache, theme, delay and eight call sites pass" : string.Join("; "` — Tooltip call-site count and its report changed as sidebar and tabs gained tips.
- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Design.cs: private const string DesignHash = "3b451f8d74fe023b70b702bc9d4fdcf519dde39ca108870eefea0aa812232dfe";` — Design hash is updated for subsequent design changes.
- `LOST  A40c-button-tip  product/AntiNotepad/SelfTest/Layers.cs: return InNamespace(to.Namespace, "UI") && !InNamespace(to.Namespace, "UI.Controls");` — Layer rule changed to allow the new control namespaces.
- `LOST  A40c-button-tip  product/AntiNotepad/Theme/ButtonTokens.cs: public const double SelectedTintDark = .30, SelectedTintLight = .24;` — Selected tint moved to shared paint tokens.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/Controls/GlyphIcon.cs: internal sealed class GlyphIcon(Icon icon, Color color, double size = Typography.IconBody) : Control` — Icon size changed to the 20 px Fluent mapping.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/Kit.cs: public static Button IconButton(Icon icon, string name, Palette p, Action click, double size = ButtonTokens.Ta` — Shared icon button signature and sizing changed in later library work.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/Kit.cs: UiButton.Create(new ButtonSpec { Icon = icon, Name = name, Click = click, Width = size, Height = size, Radius` — Shared icon button signature and sizing changed in later library work.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/PadMenu.cs: using AntiNotepad.UI.Controls;` — Menu implementation moved to the shared menu library.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/PadMenu.cs: using AntiNotepad.UI.Controls.Tooltips;` — Menu implementation moved to the shared menu library.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/PadMenu.cs: Tip.Set(hit, entry.Header + (string.IsNullOrEmpty(entry.Keys) ? "" : " (" + Display(entry.Keys) + ")"), palett` — Menu implementation moved to the shared menu library.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/PadWindow.Bar.cs: _swapButton = UiButton.Create(new ButtonSpec { Icon = Icons.Grid, Name = "Show slots", Click = () => SwapView(` — Pad button construction changed in later library work.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/PadWindow.Layout.cs: _icons.Children.Add(UiButton.Create(item.Button!, p));` — Pad button construction changed in later library work.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/SettingsParts.cs: Controls.GlyphIcon? chevron = null;` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/SettingsParts.cs: chevron = new Controls.GlyphIcon(Icons.SettingsChevron, _p.Muted, Typography.IconMedium) { RenderTransform = n` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/SettingsParts.cs: var chevron = new Controls.GlyphIcon(Icons.SettingsChevron, _p.Muted, Typography.IconSmall) { VerticalAlignmen` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/SettingsWindow.cs: InnerLeftContent = new Controls.GlyphIcon(Icons.SettingsSearch, _p.Muted, Typography.IconInput) { Margin = new` — Settings rows, sidebar or search icon construction migrated to the shared library.
- `LOST  A40c-button-tip  product/AntiNotepad/UI/SettingsWindow.cs: face.Children.Add(new Controls.GlyphIcon(glyph, on ? IconInk : _p.Muted, Typography.IconLarge) { VerticalAlign` — Settings rows, sidebar or search icon construction migrated to the shared library.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/SelfTest/Design.cs: private const string DesignHash = "c42685e3bec82545117d5100bed3e10d03e1ba204b20368452c415eafb5939cf";` — Design hash is updated for subsequent design changes.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: Child = grid,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: Tag = tag,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: PlacementTarget = button,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: Placement = PlacementMode.BottomEdgeAlignedLeft,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: IsLightDismissEnabled = true,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsParts.cs: VerticalOffset = 4,` — Settings rows and popups moved to shared Settings or list controls; the old builder lines were removed.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsWindow.Experimental.cs: SampleRow(),` — Experimental sample is wrapped in the shared sub-row.
- `LOST  A40d-toggles-inputs  product/AntiNotepad/UI/SettingsWindow.cs: [() => SubRow("Style", () => Choices([("lines", "Lines"), ("free", "Free"), ("rate", "Rate-matched"), ("wheel"` — Settings rows, sidebar or search icon construction migrated to the shared library.
- `LOST  A40e-lists-menus  product/AntiNotepad/SelfTest/Controls.Buttons.cs: Expect(builders.SequenceEqual(["product/AntiNotepad/UI/Controls/Buttons/UiButton.cs", "product/AntiNotepad/UI/` — Button-builder allowlist changed for the shared row button.
- `LOST  A40e-lists-menus  product/AntiNotepad/SelfTest/Controls.Buttons.cs: "button builders stay in UiButton and the shared MenuStyle");` — Button-builder allowlist changed for the shared row button.
- `LOST  A40e-lists-menus  product/AntiNotepad/Theme/MenuTokens.cs: public const double IconGlyphSize = 16;` — Icon size changed to the 20 px Fluent mapping.

## 10. Lab match

Paths in the product column are relative to `product/AntiNotepad/`; lab paths are relative to `.coord/scratch/a40f-lab/`. Decision 32 supersedes the lab disabled style. The card explicitly approves the configurable hit box, with no numbered decision given for that exception.

| Constant | Product (file:line) | Lab (file:line) | Match |
|---|---|---|---|
| Card | UI/Controls/Settings/SettingsGroup.cs:19; SettingsPaint.cs:12 | SettingsKit.cs:25 | match |
| Hairline | UI/Controls/Settings/SettingsGroup.cs:10; SettingsExpander.cs:22 | SettingsKit.cs:21,96 | match |
| Row | UI/Controls/Settings/SettingsItem.cs:30,41,70 | SettingsKit.cs:28,45 | match |
| Thin row | UI/Controls/Settings/SettingsItem.cs:83 | SettingsKit.cs:37 | MISMATCH: StackPanel trailing controls are also moved in product |
| Sub row | UI/Controls/Settings/SettingsSubItem.cs:13; Theme/SettingsTokens.cs:7 | SettingsKit.cs:48 | match |
| Whole-row wash | UI/Controls/Buttons/RowButton.cs:30; UI/Controls/Settings/SettingsItem.cs:41 | SettingsKit.cs:65,74 | match |
| Keyboard ring | UI/Controls/Buttons/RowButton.cs:34,39 | SettingsKit.cs:67,76 | match |
| Disabled | UI/Controls/Settings/SettingsItem.cs:51 | SettingsKit.cs:65,73; ProposedPaint.cs:26 | differs on purpose (decision 32) |
| Chevron | UI/Controls/Settings/SettingsItem.cs:37; Theme/SettingsTokens.cs:7 | SettingsKit.cs:63 | match |
| Chevron turn | UI/Controls/Settings/SettingsItem.cs:60 | SettingsKit.cs:80 | match |
| Expander body | UI/Controls/Settings/SettingsExpander.cs:30 | SettingsKit.cs:103 | match |
| Columns | UI/Controls/Settings/SettingsColumns.cs:12; Theme/SettingsTokens.cs:8 | SettingsKit.cs:116 | match |
| Sidebar row | UI/Controls/Settings/SettingsSidebar.cs:39; Theme/SettingsTokens.cs:8 | SettingsKit.cs:136,143 | match |
| Sidebar selected | UI/Controls/Settings/SettingsSidebar.cs:47,89 | SettingsKit.cs:145,167 | match |
| Sidebar bar | UI/Controls/Settings/SettingsSidebar.cs:56,95; Theme/SettingsTokens.cs:9 | SettingsKit.cs:158,166 | match |
| Sidebar keys | UI/Controls/Settings/SettingsSidebar.cs:53 | SettingsKit.cs:155 | match |
| Sidebar compact | UI/Controls/Settings/SettingsSidebar.cs:62,75; Theme/SettingsTokens.cs:9 | SettingsKit.cs:162 | match |
| Tab | UI/Controls/Navigation/TabBar.cs:39; Theme/SettingsTokens.cs:9 | TabBar.cs:18,28 | match |
| Tab bar | UI/Controls/Navigation/TabBar.cs:54,62,99 | TabBar.cs:41,49,77 | MISMATCH: 0 vs 8 px minimum underline width; fade bottom margin omitted |
| Page transition | UI/Motion/PageTransition.cs:14; Theme/SettingsTokens.cs:10 | TabBar.cs:91 | match |
| Icons | Icons.cs:23,26,33 | Icons.cs:23,26,33 | differs on purpose (decision 16: Filled pin replaces lab regular pin) |
| Hit box | UI/Controls/Settings/SettingsHeader.cs:16; UI/SettingsWindow.cs:502 | SettingsKit.cs:70 | differs on purpose (approved card: ButtonTokens.Box; no numbered decision stated) |
| Colors | UI/Controls/Navigation/TabBar.cs:63; UI/Controls/Settings/SettingsPaint.cs:11 | TabBar.cs:50; ProposedPaint.cs:8 | MISMATCH: direct Color.FromArgb in Navigation violates the requested helper rule |

## Change list
- New library: `UI/Controls/Settings/` (SettingsGroup, SettingsItem, SettingsItemSpec, SettingsSubItem, SettingsExpander, SettingsColumns, SettingsSidebar, SettingsHeader, SettingsSection, SettingsPaint), `UI/Controls/Navigation/` (TabBar, TabSpec), `UI/Controls/Buttons/RowButton.cs` (shared whole-row button), `UI/Motion/PageTransition.cs`, `Theme/SettingsTokens.cs`, `UI/SettingsEntry.cs`.
- Migrated: `SettingsWindow` Row, SubRow, Expander, Card, TextButton, sidebar and page change; `HelpOverlay` header and sections. Deleted: old `SettingsParts` builders, `Kit.Section`, `Kit.PanelHeader`, `Kit.IconButton` leftovers none, `MotionTokens.SettingsPage`.
- Icons: 20 Segoe icons to Fluent Regular (lab codes), pin from the new bundled `FluentSystemIcons-Filled.ttf`; `IconFont.Segoe` removed; `GlyphIcon` default 20 px; menu icon glyph 16 to 20.
- Tests: `Controls.Settings.cs`, `Controls.Settings.Window.cs`, contract rows `settings-kit-structure` and four more, `Icons.cs` Filled coverage, design hash.

## Behavior changes
- Expanders animate (167 ms open, 83 ms close), chevron turns, hairlines between sub rows, whole-row wash and Tab ring; sub-row indent 48 to 52.
- Sidebar: sliding 3 px accent bar, no bold on the selected row, Up/Down keys, icon-only under 640 px window width; one sidebar built per window, not per page.
- Page change rises 6 px in 167 ms (was 10 px); with Reduce motion the fade stays and the rise snaps (was no animation).
- Settings text buttons are `UiButton` (Outlined, Filled for primary).
- Pad and Settings icons are Fluent Regular 20 px; pin filled glyph from the Filled font.
- Disabled Settings rows: whole row .5 with 160 ms fade (decision 32).

## Plan deviations
- Added `RowButton` (not in the plan): one shared whole-row button for items, sidebar rows and tabs, keeping `new Button` in three files.
- Codex run 1 edited `.coord/STATUS.md` and called its check from `Run.cs` (hung `--selftest`); reverted and registered through `Contracts.cs`.
- Three lab mismatches found by the lab-match pass were fixed by Haiku (thin row not for chevron rows, tab bar 8 px minimum and fade margin, fade color through `SettingsPaint.Clear`); token exceptions: one color row in `design-exceptions.tsv`, two radius tokens.
- Settings open-time before/after line not taken yet (needs a live run; planned at the hand test). Pad-speed baseline before: median 29.8 ms, p95 35.1 ms (one session, ad8b20a5); after not yet taken.
- Findings table has 23 rows, not 24.
