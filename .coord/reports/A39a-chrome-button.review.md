# A39a-chrome-button lens review

## Findings (proven)
1. [major] `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs:11` - The approved Text, Count and Dot variants are missing. The spec only offers `Icon` or arbitrary `Content`; `ChromeButton.Create` branches solely on icon presence (`ChromeButton.cs:16`). Count typography/content and Dot selection/fill geometry still live in `PadBar.cs:218` and `:240`, with actions and names attached outside the spec (`:223`, `:243`). Text actions still construct their labels externally (`PadWindow.Layout.cs:802`, `:806`). This preserves existing visuals but does not deliver the formal variants explicitly approved in the card's Plan at `.coord/tasks/A39a-chrome-button.md:21`. The build report acknowledges the deviation; acknowledgment does not fulfill the Plan. Smallest fix: model and implement the promised Text, Count and Dot variants, route these sites through them, and check their existing content, geometry, names and actions without changing appearance.
2. [minor] `product/AntiNotepad/UI/Kit.cs:91` - The compatibility wrapper applies a filled pin glyph beneath any icon when `filled` is true. Exact path: `Kit.IconButton(Icons.Delete, ..., filled: true)` now sets `ToggledIcon = Icons.KeepOnTopFilled`; `ChromeButton.Create` passes it through (`ChromeButton.cs:17`), and `IconButton` inserts that glyph into a two-child Panel (`:36-41`). At the umbrella base, `Kit.cs:94` required both `filled` and the KeepOnTop icon, so this same input produced only the Delete glyph. No current production caller passes `filled` after Pin's migration, so this is a latent shared-contract regression rather than a demonstrated current-screen defect. Smallest fix: preserve the legacy non-pin no-underlay behavior at the compatibility boundary, keep actual Pin on the explicit toggled-icon path, and add a non-pin regression check.

## Behavior changes check
Report's list vs the diff: matches. The non-pin `filled` difference is disclosed; no additional current-caller behavior change was found.

- `ChromeButton.cs:82-130` has an exactly identical Plain method body to the umbrella base. It retains 167/83 ms wash timing and curves, immediate tunnel press, release behavior, cancellation, caller-background identity guards, disabled wash reset, the `plain` class, Border Content, and the inset focus adorner (1 px margin, 2 px stroke). Handler registration order is unchanged.
- The IconButton body is exactly identical after normalizing only the intentional toggled-icon substitution and the 450 ms tooltip token. Hover/focus glyph highlighting, 160 ms enabled fade, invisible immediate opacity update, disabled opacity/reset, click registration, tooltip and accessible-name behavior remain intact (`ChromeButton.cs:44-77`).
- Pin's table entry (`PadWindow.Bar.cs:28`) supplies the same accent ink when pinned and the same KeepOnTopFilled underlay beneath the outline, at the same Paint.PinnedGlyphAlpha (110), size and alignment. Unpinned creates the outline alone. The old `ReferenceEquals(icon, Icons.KeepOnTop)` check is gone.
- Slots' only SetIcon caller (`PadWindow.Bar.cs:88`) supplies the same Grid/Stack glyph and palette. Cache conditions, centered glyph construction, shortcut tooltip and accessible destination name are unchanged. It has no highlight or filled state whose handlers could retain an obsolete glyph.
- Delete/New (`PadBar.cs:132-133`) retain size, highlight colors and callbacks. Their visibility/enabled predicates and Delete's independently updated accessible name and tooltip are untouched. Pager arrows, count dimensions, numeric typography, search callback, nine stable dot targets, selection/fill visuals, slot callbacks, names and tooltip-delay defaults are preserved.
- The seven overflow entries and five top-row specs retain order, icons, strings, shortcuts and callbacks. Search deliberately retains OpenSearch for the menu and ToggleSearch for the top button. The menu still evaluates current settings when requested. PadMenu's immediate feedback is untouched.

Caller inventory and contract result:

- Remaining IconButton callers: `SearchOverlay.cs:80,82,84`, `SettingsWindow.cs:261`, `Kit.PanelHeader` (`Kit.cs:130`, used by `HelpOverlay.cs:31`), and `SelfTest/Bar.cs:29`. All use filled=false and retain their contract.
- Remaining Plain callers: `SettingsWindow.cs:314`; `SettingsParts.cs:172,261,334,375,396,418,466,496,522` (expander, segment, toggle, dropdown trigger/option, text action, tile, palette chip, accent dot); `Kit.Toggles` (`Kit.cs:109`, used by `SettingsWindow.cs:539`); toast and save actions (`PadWindow.Layout.cs:742,802,806`); `SelfTest/Bar.cs:143` and `SelfTest/UI.cs:443`. All retain content, auto dimensions, explicit radii, background override and event-order contracts through the identical Plain body.
- Migrated callers: five top-row specs, Slots construction/update, Delete/New, pager arrows/count/dots, and overflow table consumer, as checked above. No other Create/SetIcon callers were found beyond the new Bar selftest.

## Scope and plan check
All nine product/docs changed files are listed on the card and serve Plan steps 1-3 or their checks. No unrelated hunks found. Settings specialized builders, PadMenu rows and search cards were not edited. The table's placement in the existing bar partial is a disclosed organizational deviation with no behavioral effect.

The absent explicit Text/Count/Dot variants are a gap against the approved Plan, not a new design question (finding 1). Enabled state remains caller-owned on the returned Button, as existing sites require; the Plan does not explicitly require an Enabled spec property, so its absence is not a separate finding. The card has no new CONTRACTS row, but the new Bar check exercises toggled construction, disabled opacity and all six token values, alongside existing wash/UI/Design checks.

Every ButtonTokens value equals its prior value: Target = ChromeTokens.ButtonSize = 32; IconRadius = ChromeTokens.TopIconHoverRadius = 8; PlainRadius = Shape.Control = 4; TooltipDelayMs = 450; SaveRetryWidth = 88; SaveQuitWidth = 104. Only these six registry rows were added to design-contract.md. Settings/menu literals mentioned by the broader audit remain outside the approved chrome-only work.

The build report's scope-failure and leftover-build statements are historical: the supplied later gate reports PASS including Scope and Cleanup. Its head is 63d2c2ea434d5600ddcaa7d88c7ebe9c1276c29c; reviewed HEAD is 443158ad0491785cd004d91c22ecd417aa9f2fdf. Their product/docs diff is empty, so that gate covers the reviewed product code.

## Unproven risks
- Real-time rapid enter/exit, disabling while hovered and keyboard focus feel still need the planned user hand test; reduced-motion selftests do not prove those timing interactions.

## Checks run
- Reviewed the complete `git diff refactor/A39-modularity-audit...HEAD -- product docs`, surrounding code, card, audit, implementer report and supplied gate; searched all shared-factory/spec callers.
- Read-only method-body comparison: `PLAIN_BODY_IDENTICAL: True`; `ICON_BODY_IDENTICAL_EXCEPT_TOGGLE_AND_DELAY_TOKEN: True`.
- Verified all six token values against the umbrella base and their current token dependencies; verified the icon identity check is absent.
- `git diff 63d2c2ea434d5600ddcaa7d88c7ebe9c1276c29c HEAD -- product docs`: empty. `git diff --check refactor/A39-modularity-audit...HEAD -- product docs`: exit 0.
- Supplied gate evidence (not rerun): build 0 warnings/errors; `SELFTEST PASS`; seam, tokens, generated contract, format, scope, size and cleanup PASS. Design hash constant unchanged: ac08aea9779b8398a054f60b94cc833a9d28df467850dd5e9d662d7b3f012c22.
- No independent build/selftest or UI launch performed; no review build folder created. Product files and Git state were not edited.

VERDICT: rework
