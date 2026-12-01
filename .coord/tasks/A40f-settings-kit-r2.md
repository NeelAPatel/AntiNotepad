# A40f-settings-kit-r2: animate tile selection and row-count height changes

Rework round of `A40f-settings-kit` (`docs/loop.md`). Read the item card `.coord/tasks/A40f-settings-kit.md`, `AGENTS.md`, `.claude/rules/coding.md`, and the code in `UI/Controls/Settings/`, `UI/SettingsParts.cs` (`Tile`), `UI/SettingsWindow.cs` (`Set`, `AfterSet`, `Show`, the Backing expander near `EditorPage`).

Tier: Medium (same as card)
Role: worker, because it touches the page rebuild path and the library together
Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check`; `--selftest` with a 5 minute limit; delete the folder when done. Never launch AntiNotepad. Register any new Avalonia-setup check through `SelfTest/Contracts.cs` (never call it from `Run.cs`, it hangs `--selftest`).

## Why this round
User hand test, 2026-12-01 (Settings, Editor page, Page card, Backing expander):
- "clicking between larger tile items like Blank --> Dotted needs the appropriate micro animations"
- "A button that adds more visible options such as Dotted pushes everything down as well, but that push down is missing the same micro animations. Expander opens with animations, and options can increase the size of that panel or any group of settings in general. therefore needs an animation"

Cause: choices that show or hide rows call `Set(..., rows: true)`, which rebuilds the whole page. Every new tile starts in its final state (ring, label) and every card jumps to its final height. Applies to every `Tile` (backing, caret, material, open-at screens) and to every height change in a card or expander body (Pattern weight under Backing, Show under chrome, scrolling style rows, Bars, Swipe, Code languages, palette chips).

## Change to the plan
Two behaviors added to the Settings kit, both following the lab motion tokens (no new literals; durations in `TimingTokens`/`MotionTokens`):
1. **Tile selection animates in place.** Make the tile a library control (`UI/Controls/Settings/SettingsTile.cs` plus a spec; replaces `SettingsParts.Tile`). Selected = accent ring and strong label; unselected = thin line ring and muted label. On selection change the ring color and label color fade (hover/selection fade token, 83 ms), they never snap. Keep hit box, label, automation name, picture clipping and widths as today. The ring thickness must not move the picture (use one fixed thickness, color changes), or if thickness must differ, animate it; no layout jump.
2. **Height changes animate.** After a `rows: true` rebuild on the same page, each card (`SettingsGroup`) and each expander body whose natural height changed animates from its old height to the new one (clip, `Win11Enter` open / `Win11Exit` shrink, same speeds as the expander body); controls below move with it because the height is animated, not the position. The new rows fade in with it; removed rows are simply clipped away. Instant under `Anim.Reduced`. No animation on first show of a page, on page change, on search results, or when the window is restyled/rebuilt for palette or chrome size.
   - Suggested shape (change it if you find simpler): before the rebuild capture, keyed by stable position (card index in the page, expander key), the old tile states and old heights; after the new page is attached and measured, play them. A small `UI/Motion/LayoutMorph.cs` (pure, no Model/SettingsWindow) is welcome. Because `Set` already knows it is a rows change, only that path morphs.
   - The tile state carry-over uses the tile's automation name within its group.
   - Keep focus restore (`RebuildWithFocus`) working; the focused tile must keep its ring.

## Must not change
Search behavior, settings values, expander open/close animation, page transition, show/hide path (no construction added there).

## Files
- `product/AntiNotepad/UI/Controls/Settings/SettingsTile.cs` (new, with its spec)
- `product/AntiNotepad/UI/Controls/Settings/SettingsGroup.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsExpander.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs` (new)
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`
- `product/AntiNotepad/Motion/MotionTokens.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Design.cs` (DesignHash last)
- `docs/design-contract.md`, `tools/design-exceptions.tsv`, `tools/size-exceptions.tsv`

## Done means
- Selftests: tile selected state change fades (target colors reached, in progress colors between); tile unselected/selected sizes identical (no layout jump); a rows change grows a card from old height to new (height between during the tween, final equals natural); shrink works; instant under Reduce motion; first show and page change do not morph; no duration literal in `Controls/` or `UI/Motion`. Contract rows added and `tools/check-design-contract.ps1 -Write` run.
- Build 0 warnings, `SELFTEST PASS` (DesignHash updated last), `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r2 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as in the card's Check).
- Report `.coord/reports/A40f-settings-kit-r2.md`: Change list, Behavior changes, Plan deviations, Not verified (hand test items: Blank to Dotted tile fade, Pattern weight row growing the panel and pushing Writing aids down smoothly, shrink back to Blank, Reduce motion snaps).
