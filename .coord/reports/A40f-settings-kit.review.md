# A40f-settings-kit lens review

## Findings (proven)

1. [major] product/AntiNotepad/UI/SettingsWindow.Experimental.cs:27 - The Control colors sample disappears from search. Previously this card directly included `SampleRow()`, whose tag is `"Control colors sample"` (still at line 51); searching `Control colors`, `sample`, or the full tag included that live sample strip. The replacement is `SubRow(null, SampleRow, wide: true)` without `searchTag`. Exact failure path: `SettingsWindow.cs:413` constructs `"sub " + null`; line 414 calls `SearchMatches` and returns null for those queries, so `SampleRow` is never built or collected. `SearchMatches` (`SettingsParts.cs:48`) removes `"sub "` and performs Contains, so the effective empty tag cannot match any nonempty query. `BuildSearchResults` (`SettingsWindow.cs:535`) can only collect surviving entries. This violates the card's Must not change search behavior and the b3 requirement to retain the same tags. Smallest fix: pass `searchTag: "Control colors sample"` to this SubRow call, and check that searching both `Control colors` and `sample` returns the sample once.

## Behavior changes check

Report's list vs the diff: missing the sample search regression above, and the changed search-expander initial state. `SettingsWindow.cs:462` now forces every matching search expander open regardless of `Expanded`; b3 explicitly specified `open: Expanded.Contains(key)`. Previously the expander header reflected the saved state while matching children were independently made visible in results. Now the header is open, children are inside its body, and a rebuild forces it open again. The initial-open choice is understandable for visible results, but is an unlisted deviation from the search/state contract and should be recorded and covered when fixing search.

The listed expander, sidebar, page transition, text-button, icon, disabled-opacity and indent changes otherwise match the source. The final report's opening Mismatches, Not verified and Gate sections retain superseded failures: current source excludes StackPanel trailing controls from thin layout, uses an 8 px underline minimum plus fade margin, and routes fade color through SettingsPaint.Clear. Its later Plan deviations section acknowledges those fixes; the supplied gate report is PASS.

Shared contracts/callers checked:

- Row/SubRow/Expander/Card: SettingsWindow page builders plus SettingsWindow.Experimental; search materializes recorded entries once. The sample call above is the lost-tag case. Expander child controls are not attached during recording, so I found no two-parent path in normal/search construction.
- TextButton: SettingsWindow page actions, the SettingsParts folder action and the dev preview entry retain callbacks and use UiButton with ButtonTokens.Box.
- Sidebar Selected/Changed: SettingsWindow Show, ShowResults and Build wiring, plus ControlsPreview/selftests. -1 hides the bar without emitting Changed; the next row click emits its real index. Page changes use the persistent sidebar button list for focus restoration. Up/Down move focus rather than selecting a page, as specified.
- Icons.FontFamily: GlyphIcon and the icon selftest handle both bundled font kinds. PadWindow.Bar and Kit pass the registered Filled pin through UiButton; all glyph construction sites use 20 px tokens. Menu glyph size changes to 20 as planned. No remaining Segoe icon family/enum callers were found; Segoe UI text-font uses are unrelated.
- Removed Kit.Section/PanelHeader: all three HelpOverlay calls migrated; removed SettingsParts builders now live in SettingsWindow as entry adapters. No obsolete builder or SettingsPage motion-token references remain.

## Scope and plan check

In plan except the search behavior/state deviations above. Reviewed all 37 changed product files against the approved After/Must not change and b1-b6 briefs. RowButton is a reported deviation explicitly requested by b2. Font resource registration, menu/default glyph size, selftest/contract updates and the UI.Motion layer allowance support the approved library move. No edits to setting values, page wording/order, Model/Editor behavior, or the pad show/hide path were found.

Reduce motion: expander body, chevron and sidebar/tab bars snap; page translation stays zero while its nondecorative fade remains. Disabled Settings items and tabs use Paint.DisabledIcon (.5) with MotionTokens.PillFade (160 ms). New Settings/Navigation/page code contains no hard-coded 32/40 hit sizes or duration literals. Chrome close/text buttons follow ButtonTokens.Box.

## Unproven risks

- RowButton.cs:43-46 reads IsPressed during tunneled pointer events and has no keyboard/IsPressed-change wash handler; verify pressed feedback and release reset on expanders, sidebar and tabs.
- Real keyboard focus restoration, attached animation frames, disabled fades and pad chrome rendering still require the planned dev-copy hand test.
- Planned after-build speed baseline and Settings-open timing remain absent, as disclosed in the implementer report.

## Checks run

- Read item card, b1-b6 briefs, available reports b1-b5 and final report, findings/lab copies, gate report; no separate b6 report exists at the supplied report path.
- Reviewed `git diff refactor/A40-ui-library...HEAD -- product` at HEAD 6fc2db891db973ce0ff13d4520e4290a94320863, surrounding code and shared callers.
- Supplied gate: GATE PASS, build 0 warnings/errors, SELFTEST PASS, 82 contracts (80 pass, 1 manual, 1 deferred), without Umbrella. Its recorded head is eaff9af755f020add35aefade0e0f8af7af8f106; `git diff` from that head to reviewed HEAD shows no product changes. This is supplied evidence, not a fresh product build/selftest.
- Fresh checks: TOKENS PASS; PLATFORM-SEAM source guard: 0 violations in 165 files; CONTRACT PASS.
- Temporary RowButton event probe compiled with 0 warnings/errors against existing check output. Execution failed during Avalonia initialization with native Skia 88.1 versus managed requirement [119.0, 120.0); repeated once, then stopped. No interaction result was obtained and no probe-based finding is claimed.
- Product files were not edited. No branch switch, commit or merge; no installed/dev app launched.
- Cleanup was attempted after verifying the target is inside this worktree. Automatic approval review rejected both recursive removal commands as blocked by policy before execution; no more deletion workarounds were attempted. `build/A40f-settings-kit-review` remains and needs removal by the item chat.

VERDICT: rework
