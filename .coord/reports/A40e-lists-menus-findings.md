# A40e-lists-menus: findings and lab match table

Own scout by the item chat (Codex out of usage until 21:52 on 2026-11-30; the sources are about 6 product files and 5 lab files, so no audit run). Lab = `control-lab\lab\Proposed` at out101 (`ChoiceField.cs`, `ListStyles.cs`, `ListRow.cs`, `MenuSkin.cs`, `PopupCard.cs`, `ProposedPaint.cs`). Decisions 14, 15, 20, 31, 32 apply.

## Now (product)
| Area | What it does today | Where |
|---|---|---|
| Dropdown | Hand-built: bordered box 48 px high (`SettingsDropdownHeight`), `Kit.Plain` button, bare `Popup` with a `StackPanel` of `Kit.Plain` rows, selected row = tint Border over the button | `SettingsParts.cs:231-275`; 14 callers in `SettingsWindow.cs` (lines 452-813) |
| Selected-row hover bug | Row tint is a Border set on the button's face, so it paints over the button's own hover wash; the selected row never shows hover | `SettingsParts.cs:251-254`; `UiButton` hover is on the face under it |
| Menus | `PadMenu`: custom `Popup`, `StackPanel`, row = `PadMenu.MenuButton` (a `Button` with a Border and its own `AddHover`, instant wash, no fade); disabled = .42 opacity; 4-cell action row (Delete, Cut, Copy, Paste, 52 px, setting `MenuActionRow`); submenus and Left/Right/Esc hand-wired; no Up/Down or type-ahead | `PadMenu.cs:1-312`; one caller `PadWindow.Layout.cs:262` |
| Stock lists | None in product (`ComboBox`, `ListBox`, `MenuFlyout`, `ContextMenu` have 0 hits). AvaloniaEdit `Completion.cs` list untouched (out of scope) | grep |
| Tokens | `Paint.SelectedTint` .30/.24 and `Marks` exist (A40d); menu sizes in `ChromeTokens.Size` (row 32, action row 52, icon col 28) | `Theme/` |

## Library after
`UI/Controls/Lists/`: `ChoiceSpec`, `ChoiceField` (stock ComboBox under a non-interactive face, as lab), `ListRow` (row content: text, optional icon, trailing check), `RowHighlight` (tint layer under wash layer, color alpha with 83 ms BrushTransition, never `Opacity`), `RowPaint` (pure state to colors). `UI/Controls/Menus/`: `MenuSpec` (library-neutral item records; `PadMenu` maps `MenuEntry` to them so Controls never reference Editor or Model), `MenuStyle` (stock MenuFlyout restyle, `SkinFlyout` first-open prebuild, hero row). Tokens: `Theme/ListTokens`, `Theme/MenuTokens`. Times from `MotionTokens` and `TimingTokens`.

## Lab match table (Check re-runs each row from the lab file)
| Constant | Lab value (file) | Product after |
|---|---|---|
| Face height | 32, MinWidth 180 (`ChoiceField.cs`) | follows `ButtonTokens.Box` (32 or 40); today 48 is dropped |
| Face radius, border | `Shape.Control`, 1 px `Faint` (`ChoiceField.cs`) | same |
| Text inset, chevron | label 10 px left; chevron 16 px mark, stroke `Marks.Stroke` 1.5, in a 32 px column | same |
| Hover, press | ink wash 83 ms in and out; press immediate (`ChoiceField.cs`) | same, `MotionTokens` |
| Focus | bottom line 2 px accent, 83 ms fade, keyboard focus (`ChoiceField.cs`) | same; ring/line only when focus arrived by Tab, per decision 32 |
| Chevron turn | 180 deg in 167 ms on open (`ChoiceField.cs`) | same |
| Disabled | lab code: grey 7% fill, muted text, chevron dim. Decision 32 (later wins): whole control .5, 160 ms | decision 32 (grey fill + .5, 160 ms fade) |
| Popup card | radius `Shape.Popup` 8, padding 4, border 1 `Faint` at `Paint.PopupBorder`, surface, shadow blur 16 / offset 4, 4 px below the face (`PopupCard.Offset`), width = face width | same |
| Popup motion | open 167 ms with 4 px rise, close instant, reduced motion = instant | same |
| Popup height | max `8*32+8` | same |
| Row | height 32, radius `Popup - 4` = 4, gap 10 left, check column 24 | same (`ListTokens`) |
| Row washes | tint (accent) layer under ink wash layer; hover/press from `ProposedPaint`; tint .30 dark / .24 light; 83 ms; **hover wash also on the selected row** | `RowHighlight`, `Paint.SelectedTint`, `Paint.Hover/Press` |
| Selected check | 16 px tick, stroke 1.5, fades 167 ms with selection | same |
| Keyboard focus row | 2 px ink border at `Paint.FocusBorder` on `:focus-visible` | same |
| Disabled row | ink `DisabledInk`, no wash | same |
| Menu card, rows | card as popup; rows 32, radius 4, padding 10 sides; icon slots 20 px, gap 10; check column then icon column | `MenuTokens` |
| Menu row wash | hover and keyboard highlight share hover step; press `Pressed`; 83 ms | `RowHighlight` |
| Menu separator | 1 px `Faint` at `PopupBorder`, margin 10 / 4 | same |
| Menu disabled row | muted ink at .62, no wash (colors only, lab code) | same; hero cells whole .5, 160 ms (decision 32) |
| Submenu | 2 px right, -5 px up | same |
| Hero row | 64 x 56 cells, 20 px glyph, label `Small`, 4 px gap, 9 px divider columns, 1 px divider inset 12 | same; product keeps Delete as a fourth cell (see Plan) |
| Menu open | 167 ms, 4 px rise, first open prebuilt in the overlay so the popup is not clipped | same |
| Colors | light and dark through palette roles only; `ControlContrast.Strict` default off | same as A40d |

## Risks
- First-open popup sizing (lab needed `SkinFlyout`); transparent popup window config (`DesktopPlatform.ConfigurePopupWindow`) must keep working with the stock flyout.
- Right-click menu is not on the show/hide path; Settings is built lazily. No control construction added to `ShowResident` or `HideResident`.
- Settings dropdown height changes 48 to 32 or 40; row spacing in Settings changes slightly (visible).
