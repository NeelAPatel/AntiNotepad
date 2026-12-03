# A40f-settings-kit: findings and lab match table

Own scout by the item chat (sources: 4 product files, 4 lab files; under the Codex-audit floor, so no audit run). Lab = `control-lab\lab\Proposed` at out101: `SettingsKit.cs` (SettingsGroup, SettingsItem, SettingsExpander, SettingsColumns, SettingsSidebar), `TabBar.cs` (TabBar, TabSpec, PageTransition), `Kit\Icons.cs`. Decisions 16, 19, 20, 22, 31, 32 and L12 apply (later wins).

## Now (product)
| Area | What it does today | Where |
|---|---|---|
| Card, Row, SubRow | Instance methods on `SettingsWindow` (need `_p`, `_searchQuery`). `Row` returns a `Border` tagged for search; `Card` stacks rows with a border top line; no hairline controls | `SettingsParts.cs:42-156` |
| Expander | Row + `Kit.Plain` button; open/close only flips `IsVisible` on the sub rows (instant); chevron is an icon glyph rotated 0/180 instantly; no ring, no hairlines between subs; `Card` mutates the face corner radius. This is the "not in lab format" the user saw at the A40c hand test | `SettingsParts.cs:158-196` |
| TextButton | Hand-built face on `Kit.Plain`; primary hover = face opacity .9; outlined border | `SettingsParts.cs:244-262` |
| Section, PanelHeader | `Kit.Section` (caps label) and `Kit.PanelHeader` (title + close); only caller is `HelpOverlay` (3 sites) | `Kit.cs:34-47`, `HelpOverlay.cs:31-60` |
| Sidebar | `BuildRail` rebuilds all 9 `Kit.Plain` rows on every page change; selected = tint fill, bold text; no sliding bar, no Up/Down keys, never icon-only | `SettingsWindow.cs:313-345` |
| Page change | Inline 10 px rise + fade, `MotionTokens.SettingsPage`; skipped entirely under Reduce motion | `SettingsWindow.cs:365-372` |
| Tab bar | None in product (pad has no horizontal tabs). Library piece only; preview page shows it | grep |
| Icons | 20 pad-chrome icons are Segoe Fluent; the rest are already Fluent Regular. No Filled font bundled; `KeepOnTopFilled` is Segoe `E842` | `Icons.cs:26-45` |
| Search | Builds every page with a query, then lifts rows out of `card` Borders by `Tag`; open expanders and nested rows come along | `SettingsWindow.cs:380-405` |
| Sizes | Sub-row indent 48 (lab 52); row min 64 / sub 56 match | `ChromeTokens.cs:106-107` |

## Library after
`UI/Controls/Settings/` (namespace `AntiNotepad.UI.Controls.Settings`, pure: no `Model`, no `SettingsWindow`): `SettingsGroup` (card + hairlines), `SettingsItem` (+ `SettingsItemSpec`, kinds Plain / Navigate / Expand), `SettingsSubItem`, `SettingsExpander`, `SettingsColumns` (built and previewed, not wired: the max-columns setting belongs to the Theme and Settings revamp), `SettingsSidebar`, `SettingsHeader` (ex `Kit.PanelHeader`), `SettingsSection` (ex `Kit.Section`), `SettingsPaint` (pure state to colors). `UI/Controls/Navigation/`: `TabBar`, `TabSpec`. `UI/Motion/PageTransition`. `Theme/SettingsTokens` (lab constants). Settings text button = `UiButton` (Outlined / Filled), no new type. `SettingsWindow` keeps search: it builds neutral `Entry` records (tag + spec), and builds the library controls from them, so search results rebuild from entries instead of lifting Borders.

## Lab match table (Check re-runs each row from the lab file)
| Constant | Lab value (file) | Product after |
|---|---|---|
| Card | radius `Shape.Card` 8, 1 px line (ink .09 dark / .06 light), surface at `Paint.CardSurface`, clip (`SettingsKit.cs` Make) | same |
| Hairline | 1 px, same line color, between items and between sub rows | same |
| Row | min `SettingsPrimaryRowMinHeight` 64, padding L / M, icon slot 20 + L gap, title Large strong, description Small, spacing Nudge | same |
| Thin row | under 330 px the control drops under the text, left aligned, margin S | same, `SettingsTokens.NarrowRow` |
| Sub row | min 56, padding left 52 (icon slot) else L, S vertical, ink wash `RowWash` (.03 dark, .02 light), Body text | same; indent 48 becomes 52 |
| Whole-row wash | ink hover (`Paint.Hover`), press (`Paint.Pressed`), 83 ms BrushTransition both ways | same, `MotionTokens` |
| Keyboard ring | 2 px inset, `Shape.Control` radius, ink at `Paint.FocusBorder`, fades 83 ms, only when focus arrived by Tab or arrows | same |
| Disabled | lab code: colors only (decision 26). Decision 32 (later wins): whole row .5, fades 160 ms (`MotionTokens.PillFade`), no hover | decision 32 |
| Chevron | 16 px shared mark (`Marks`), right when Navigate, down when Expand; muted ink at `Contrast.Mark` | same; the Segoe-era glyph chevron is dropped |
| Chevron turn | 180 deg, 167 ms (`Win11Fast`), `Win11Enter`; instant if Reduce motion (L12) | same |
| Expander body | height open 167 ms `Win11Enter`, close 83 ms `Win11Exit`; clipped; instant if Reduce motion | same |
| Columns | min 380, gap 12, 1 to `MaxColumns` (2), card goes to shorter column, not animated | same, unwired |
| Sidebar row | height 36, gap 2, radius `Shape.Control` (4), icon 20 with M margins, Body text | same (today 36 high with `Shape.Popup`, Large text, bold selected) |
| Sidebar selected | accent tint layer at `Paint.SelectedTint` (.30 / .24) under ink wash; hover and press on top, 83 ms; text weight does not change | same |
| Sidebar bar | 3 x 16 px, radius 1.5, accent at `Contrast.Mark`, slides to the row in 167 ms `Win11Enter`; jumps if Reduce motion (L12) | same |
| Sidebar keys | Up and Down move focus (Directional) | same |
| Sidebar compact | under 640 px window width: labels hide, icons center, tooltip carries name | same; window min width is 640, so it triggers only when the user narrows below; kept per decision 19 |
| Tab | height 36, bar 3 px, side padding 12, radius 4, icon 20, spacing S | same |
| Tab bar | sliding 3 px accent bar width = tab width - 12, 1 px baseline, 167 ms; Left and Right skip disabled; icon-only when too narrow; text-only tabs scroll with two 28 px fades (decision 23) | same |
| Page transition | rise 6 px + fade 167 ms `Win11Enter`; old page replaced at once; Reduce motion: rise snaps, fade stays (L12 lab code) | same; replaces today's 10 px / skip-on-reduce |
| Icons | Fluent Regular, 20 px, 1:1 (decision 16); filled pin = Fluent Filled `pin_20_filled` | 20 Segoe icons remapped; Filled font bundled |
| Hit box | lab 32 default | chrome buttons and close follow `ButtonTokens.Box`, never a literal 32 |
| Colors | palette roles only, light and dark; `ControlContrast.Strict` default off | same as A40d |

## Lab-vs-principles items for these families (audit file; each resolved by a later decision)
- Disabled colors-only vs .5 opacity: decision 32 (user, 2026-11-29): .5, 160 ms.
- Reduced motion on expander, chevron, bar: L12 approved: instant.
- Row press instant vs fades 83 ms: lab build wins (decision 20, "every wash fades 83").
- Tab underline = tab width - 12; tab overflow scrolls: docs say so; lab build wins.
- Selected tint is one token: A40d `Paint.SelectedTint` already exists; reuse.

## Risks
- Search rebuild from entries (touches `Row`, `SubRow`, `Expander`, `BuildSearchResults`, 14 dropdown and ~60 row call sites keep their shape).
- Icon remap changes pad chrome glyphs (visible on the pad's top bar, bottom bar and menus); no construction added to show and hide.
- Filled font is a new bundled file (~3 MB like Regular); needs a download (Claude chat, not Codex) and a `docs/dependencies.md` line.
- Sidebar persists across pages now instead of being rebuilt; focus identity (`IdentifyFocus`) must keep working.
