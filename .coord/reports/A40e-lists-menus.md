# A40e-lists-menus: completion report

## Goal
Move Settings choices and the pad context menu onto the shared list/menu controls, fix hover wash on the selected choice, and match the approved out101 lab design. Work remains on the existing branch; no commit, merge, app launch, or online action is part of this check.

## What changed
The r1 implementation adds the list and menu control families, tokens, Settings and PadMenu integrations, preview entries, and control selftests. This is an initial report draft; verification and the token gate fix are in progress.

## Files
Product (all under `product/AntiNotepad`): `Theme/ListTokens.cs`, `Theme/MenuTokens.cs`, `Theme/ChromeTokens.cs`; `UI/Controls/Lists/` (`ChoiceField`, `ChoiceScroll`, `ChoiceSpec`, `ListRow`, `ListStyles`, `RowHighlight`, `RowPaint`); `UI/Controls/Menus/` (`MenuSkin`, `MenuSpec`, `MenuStyle`, `SkinFlyout`); callers `UI/SettingsParts.cs` (Dropdown) and `UI/PadMenu.cs`; selftests `SelfTest/Controls.Lists.cs`, `Controls.Menus.cs` plus contract, design, layer, UI and button selftest edits; `docs/design-contract.md`. Other files in the branch diff belong to earlier A40 items.

## Tests
Build 0 warnings, selftest PASS, gate: only Survival FAIL, tokens PASS (carried from the item chat's runs; not rerun in this read-only check).

## Gate results
Last recorded gate: FAIL. Build, selftest, platform seam, contract, format, and size passed; Tokens failed on three un-tokenized values; Survival reported seven lost lines from A40c-button-tip. Full gate will be rerun after the token fix. Scope emitted a loose-scope warning for 12 files; LoopLint and Cleanup were skipped.

## Deviations
Allowed by the card: disabled follows decision 32 (whole control .5 over 160 ms); face height follows `ButtonTokens.Box` (32/40) instead of the lab's fixed 32; the hero row keeps a fourth Delete cell (`MenuStyle.cs:19`, min width `MenuTokens.HeroColumnsMinWidth`).
Differences from the lab that are not on that list (see section 10): (1) the choice face has no grey 7% fill when disabled (`ListTokens.DisabledFill` is defined but unused); (2) a disabled list row is dimmed twice, ink at .38 and the whole row at .5 (`ListRow.cs:52,147`, `RowPaint.cs:34`), where the lab's live row used the ink only; (3) hero cells get a hover tooltip (`MenuStyle.cs:169`), not in the lab; (4) check ink is computed over tint plus hover or press wash (`RowPaint.cs:29-30`), the lab over the tint only (contrast-only difference).

## 10. Lab match
Each row corresponds to one row in the findings report's lab match table. Checked read-only against the lab source copy at out101.

| constant | product (file:line) | lab (file:line) | match |
|---|---|---|---|
| Face height | `ChoiceField.cs:101,111` (`ButtonTokens.Box`); min width `:102,112` (180 via `ListTokens.cs:7`) | `ChoiceField.cs:25-26` (32, MinWidth 180) | yes (allowed: follows `ButtonTokens.Box` 32/40) |
| Face radius, border | `ChoiceField.cs:104-107` (`Shape.Control`, `Shape.Thin`, `palette.Faint`) | `ChoiceField.cs:25` | yes |
| Text inset, chevron | `ChoiceField.cs:69` (inset 10), `:70-83` (16 px, `Marks.Stroke`), `:86` (32 column); `ListTokens.cs:8-10` | `ChoiceField.cs:21-23` | yes |
| Hover, press | `ChoiceField.cs:226-239`, `:123-133` (`MotionTokens.HoverWash` = 83; press immediate) | `ChoiceField.cs:39,42,28` | yes |
| Focus | `ChoiceField.cs:91-98,161,242-252` (2 px line, 83 ms; `:focus-visible` via `Combo.Classes` hook `:120`) | `ChoiceField.cs:24,40-41` (`IsKeyboardFocusWithin`) | yes (allowed: Tab-only per decision 32; lab showed it for any focus) |
| Chevron turn | `ChoiceField.cs:216-223`, `:121-122` (180 deg, `Win11Fast` 167) | `ChoiceField.cs:38,27` | yes |
| Disabled | `ChoiceField.cs:255-265` (whole control .5 over `PillFade` 160; no grey fill, no muted label) | `ChoiceField.cs:43-45` (lab code: 7% fill, muted text); decision 32 adds .5 / 160 | no: face has no grey 7% fill (`ListTokens.DisabledFill` `ListTokens.cs:22` unused); findings table said grey fill + .5 |
| Popup card | `ChoiceField.cs:174-193`; `ListStyles.cs:77-92,116-121`; `ListTokens.cs:12-13` | `ChoiceField.cs:30-35`; `ListStyles.cs:35-41`; `PopupCard.cs:10` | yes (radius `Shape.Popup`, padding 4, 1 px `PopupBorder`, blur 16 / Y 4, offset 4, width max(face, combo)) |
| Popup motion | `ChoiceField.cs:196-213`, `:121` (167, 4 px rise, `Anim.Reduced` instant, close instant) | `ChoiceField.cs:36-37` | yes (no `ShortFade` switch; that is a lab-only toggle) |
| Popup height | `ChoiceField.cs:53`; `ListTokens.cs:14` (8*32+8) | `ChoiceField.cs:18` | yes |
| Row | `ListStyles.cs:27-35`; `ListRow.cs:54-60`; `ListTokens.cs:17-21` (32, radius 4, gap 10, check 24) | `ListStyles.cs:28,50-53`; `ListRow.cs:10` | yes |
| Row washes | `RowHighlight.cs:34-39,53-63,73-80`; `RowPaint.cs:10-12`; `ListStyles.cs:37-57` | `ListStyles.cs:54-69` (tint layer under wash layer, 83 ms) | yes; selected row gets hover wash: `SetState` sets the wash from hover regardless of `selected` (`RowHighlight.cs:59-61`), stock selected fills cleared (`ListStyles.cs:51-57`) |
| Selected check | `ListRow.cs:92-111` (`Marks.TickData`, 16 px, stroke 1.5, `Win11Fast` opacity transition) | `ListStyles.cs:48-49` | yes (check ink also accounts for hover/press wash, `RowPaint.cs:29-30`; lab used tint only) |
| Keyboard focus row | `ListStyles.cs:59-62` (`:focus-visible`, 2 px, ink at `Paint.FocusBorder`); preview `ListRow.cs:113-119` | `ListStyles.cs:32` | yes |
| Disabled row | `RowPaint.cs:32-34`; `RowHighlight.cs:60` (no wash); `ListRow.cs:52,140-148,152` (whole row also .5 over 160) | `ListStyles.cs:59` (`DisabledInk`, no wash); preview `ListRow.cs:21` (.5) | no: product applies ink .38 and row opacity .5 (double dim); the lab live row used ink only |
| Menu card, rows | `MenuSkin.cs:123-137` (card), `:28,35-41` (rows 32, radius 4, side padding 10), `MenuSkin.cs:193-195` and `MenuStyle.cs:187-200` (icon slot 20, gap 10); `MenuTokens.cs:7-9` | `MenuSkin.cs:23,27,73-78,97` | yes |
| Menu row wash | `MenuSkin.cs:43-52` and `:173-186` (hover and `:selected` share hover step, `:pressed` pressed, 83 ms) | `MenuSkin.cs:28-29,94-95` | yes |
| Menu separator | `MenuSkin.cs:80-85` (height 1, `Faint` at `PopupBorder`, margin 10 / 4) | `MenuSkin.cs:38` | yes |
| Menu disabled row | `MenuSkin.cs:58-64` (ink .62, no wash); hero `MenuStyle.cs:156-168` (.5 over 160) | `MenuSkin.cs:33-34`; hero `:57-59` | yes |
| Submenu | `MenuSkin.cs:240-241` (+2, -5), `:205-218` chevron (margin 8 / -4) | `MenuSkin.cs:110,101` | yes |
| Hero row | `MenuStyle.cs:86-118` (columns, 9 px dividers, inset 12), `:121-176` (64 x 56, 20 px glyph, `Small` label, gap 4); `MenuSkin.cs:87-119` | `MenuSkin.cs:52-71,40-49` | yes (allowed: fourth Delete cell, min width 4*64+27); extra: hero tooltip `MenuStyle.cs:169` is not in the lab |
| Menu open | `SkinFlyout.cs:42-64` (overlay prebuild), `:66-74`; `MenuSkin.cs:250-261` (167, rise 4); `PadMenu.cs:22-24` | `MenuSkin.cs:81-85,117-130` | yes; first-open prebuild present |
| Colors | `RowPaint.cs:23-27` alpha brush; BrushTransition on alpha at `ListStyles.cs:45-46`, `RowHighlight.cs:75,79`, `MenuSkin.cs:50,111,184`; values `ButtonTokens.cs:33-34`, `Paint.cs:11-12` | `ProposedPaint.cs:19,22-23,34-35` | yes; Opacity only on check, popup rise and whole-control disabled (as in the lab), never on wash or tint brushes |

Extra checks: no duration number literals under `UI/Controls/`, `PadMenu.cs`, `ListTokens.cs` or `MenuTokens.cs`; all durations come from `MotionTokens` (`HoverWash`, `Win11Fast`, `PillFade`). No `KeyDown` handler or `Key.` test in `UI/Controls/Lists` or `Menus`; the only `Handled = true` is the wheel handler (`ChoiceScroll.cs:43`), so Up, Down, Left, Right and Esc stay stock `ComboBox` and `MenuFlyout` behavior.
