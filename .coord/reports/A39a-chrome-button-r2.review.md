# A39a-chrome-button-r2 lens review

## Findings (proven)
None. Both round 1 findings are fixed.

- `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs:8` explicitly models Text, Count and Dot. `ChromeButton.cs:16-65` constructs their content and geometry. The pager count (`PadBar.cs:218`), all nine dots (`PadBar.cs:229-238`), toast action (`PadWindow.Layout.cs:739-759`) and both save-prompt actions (`PadWindow.Layout.cs:810-813`) use those variants.
- `product/AntiNotepad/UI/Kit.cs:91` requires both `filled` and KeepOnTop identity before setting Toggled. `ChromeButton.cs:19` passes an underlay only when toggled; its icon builder inserts one only when that underlay is non-null. Thus Delete with `filled: true` keeps a single glyph, as at the umbrella base. The real Pin remains on the explicit toggled-icon spec (`PadWindow.Bar.cs:28`). `SelfTest/Bar.cs:114-126` includes the non-pin regression check.

## Behavior changes check
Report's list vs the diff: matches. The reported compatibility correction restores umbrella-base behavior; no additional behavior change found for existing callers.

- Count retains the same label, muted color, 12-point strong font, centered alignment, tabular-number feature, width formula, height, radius, accessible name and OpenSearch callback. It still has no explicit tooltip.
- The nine dots retain their independent captured slot targets, selected test (either pane), contrast-adjusted colors, selected/filled/empty geometry and border rules. Names remain `Slot {i}`; tooltip text and default tooltip delay remain caller-owned and unchanged.
- Toast retains auto width, 32 height, radius 4, strong underlined label, canvas ink, label margin and canvas-colored wash/focus palette. The generation and callback-identity guards, action invocation and conditional HideToast order are unchanged. No explicit name or tooltip was added.
- Retry retains accent strong text and width 88; Quit anyway retains muted regular text and width 104. Both retain height 32, radius 4, face padding, accessible names, callbacks and absence of explicit tooltips. Existing overlay reuse and failure handling are untouched.
- Plain's entire method body is identical to the umbrella base: Border Content, `plain` class, focus adorner, caller background override, animation cancellation, immediate press, release, disable reset and handler order all remain intact. IconButton's body is identical after substituting the explicit underlay and tooltip-delay token. It preserves highlight/focus transitions, disabled opacity and reset, click registration, names and 450 ms tooltip delay.
- Top-row and overflow entries retain their order, icons, labels, shortcuts and actions, including ToggleSearch for the top button and OpenSearch for the menu. Slots retains its cache guards, glyph replacement, destination name and shortcut tooltip. Delete/New retain sizes, highlight colors, callbacks and existing enabled/visible predicates.

Shared-factory caller inventory and contract result:

- `Kit.IconButton`: SearchOverlay's three tools, SettingsWindow close, Kit.PanelHeader (used by HelpOverlay), and Bar selftests. Their compatibility behavior holds, including the restored non-pin filled case.
- `Kit.Plain`: SettingsWindow navigation; SettingsParts expander, segments, toggle, dropdown trigger/options, text action, tile, palette chips and accent dots; Kit.Toggles (used by SettingsWindow); Bar and UI selftests. The Content adapter forwards their content, dimensions and radii to the unchanged Plain body.
- `ChromeButton.Create`: the Kit adapters; PadBar Delete/New, arrows/count/dots; the five top-row table specs; Slots construction; toast/save actions; Bar selftests. `SetIcon` has one production caller, UpdateSwapButton, which retains the old glyph-only replacement behavior and has no highlight/underlay state to invalidate.

## Scope and plan check
In plan. All nine product/docs files serve the card's token extraction, shared control, site migration or checks. Round 2 completes the already-approved variants. No unrelated hunks or unlisted functional deviations found; Settings specialized builders, PadMenu rows and search cards were not edited. Placing the shared ChromeButtons table in the existing bar partial satisfies its intended role without changing behavior.

All 19 ButtonTokens entries equal the umbrella-base values or expressions:

| Tokens | Preserved values |
| --- | --- |
| CountBaseWidth, CountDigitWidth, CountHeight, CountRadius, CountFontSize | 32, 14, 32, 8, 12 |
| DotTargetWidth, DotTargetHeight, DotHoverRadius | 24, 32, 8 |
| DotWidth, DotSelectedWidth, DotHeight, DotRadius, DotBorderThickness | 8, 16, 8, 4, 1 |
| Target, IconRadius, PlainRadius, TooltipDelayMs | 32, 8, 4, 450 |
| SaveRetryWidth, SaveQuitWidth | 88, 104 |

ChromeTokens and Shape are unchanged from the umbrella base; the new aliases point to the same expressions used at the old sites. The documentation adds only the corresponding token registry rows. The design hash constant remains `ac08aea9779b8398a054f60b94cc833a9d28df467850dd5e9d662d7b3f012c22`.

The card's Contracts section remains empty, but the alternative small-selftest requirement is met: ChromeButtonChecks covers the variants, click callbacks, names, geometry, typography, selected/filled/empty marks and non-pin filled regression, plus existing toggled/disabled/token checks. Existing wash/UI/Design checks remain enabled. No new shared mutable state, timers, deferred work, resource ownership or Model/Editor dependency was introduced.

## Unproven risks
- Live hover/press timing, rapid enter/exit, disable while hovered and keyboard focus feel still require the planned user hand test; static equivalence and offline selftests do not verify screen behavior.

## Checks run
- Read the card, round brief/report, round 1 review and round 2 gate; reviewed the complete umbrella-base product/docs diff, surrounding control code and factory/spec callers against all nine lens checklist items.
- Independent read-only source comparison: `PLAIN_BODY_IDENTICAL: True`; `ICON_BODY_IDENTICAL_AFTER_EXPECTED_SUBSTITUTIONS: True`; `CHROME_TOKENS_UNCHANGED: True`; `SHAPE_UNCHANGED: True`.
- Independently checked all 19 token values against the umbrella-base call sites and unchanged token dependencies.
- Reviewed HEAD is `d670d4d8ed2f83960045a47d0dad583e5799100d`, exactly the supplied gate's head. Supplied gate evidence (not rerun): build 0 warnings/errors, SELFTEST PASS, seam/tokens/contract/format/scope/size/cleanup PASS; offline NuGet audit disabled as reported.
- `git diff --check refactor/A39-modularity-audit...HEAD -- product docs`: exit 0. Initial working tree was clean.
- No independent build/selftest or UI launch performed; no review build folder created. Product files and Git state were not edited. Only this review report was written.

VERDICT: accept
