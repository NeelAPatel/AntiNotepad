# A40-ui-library-testsweep

Reviewed umbrella tip `3307c640b1a9588d30be44e919082ebbf7ee3563`, offline, on 2026-12-03. Reviewer-only sweep; no fixes applied. `git diff --stat dev...HEAD`: **273 files, 16,764 insertions, 1,901 deletions**. This comparison also includes inherited A39 work; coverage below follows the requested paths rather than attributing every change to A40.

## Selftest

**Build PASS; SELFTEST PASS, exit 0.** Final Debug build: **0 warnings, 0 errors**. Output and all intermediate artifacts were isolated under `build/A40-ui-library-testsweep-check`.

Build environment: `AVALONIA_TELEMETRY_OPTOUT=1`, `DOTNET_CLI_HOME=<check>/dotnet-home`, `NUGET_PACKAGES=C:/Users/Neel/.nuget/packages`. Build command:

```powershell
dotnet build product/AntiNotepad -c Debug -o <check>/out --artifacts-path <check>/artifacts -p:RestoreSources=<check>/empty-feed -p:NuGetAudit=false
```

The empty local package feed prevents network restore. An initial attempt without explicit `NUGET_PACKAGES` failed with five NU1101 errors because the isolated SDK home did not select the existing cache. Retrying with the existing cache succeeded; no dependency or source edits were needed.

Selftest used `dotnet <check>/out/AntiNotepad.dll --selftest` with `ANTINOTEPAD_DATA=<check>/testdata`. It was repeated once to retain an explicit exit-code record after the first process's session identifier was not retained; both runs printed PASS. The final run returned 0.

| Result | Summary |
|---|---|
| Contract enumeration | `CONTRACTS: 100 rows, 98 pass, 1 manual, 1 deferred` |
| FAIL rows | None; no `SELFTEST FAIL` or contract failures |
| Manual-only row | `window-style-bits` (`Contracts.cs:184`): rounded corners and shadow in all three bar styles; not performed |
| Deferred row | `icon-font-glyph-names`: subsequently **passed** after asset initialization: 69 icons exist in declared fonts and Fluent glyph names match |
| Design checks | Deterministic design dump; `DESIGN-TOKENS 253656 values, 0 allowed` |
| Rail geometry | 32 and 40 px: search, sidebar face and preview button all span x=22–192 |
| Informational contrast rows | `CONTRAST REPORT markdown marker text`: Graphite 2.28, Ink 2.51, Midnight 2.38, Paper 1.99, Sage 1.86, Snow 1.96, against reported 3.0 target. These are reports, not failing assertions. Clear-tint empty hint 1.24 is explicitly ALLOW. |

The contract summary's manual count means rows with no automatic check. Many other passing rows also contain hand-test instructions; their displayed pixels, native input, timing and OS integration remain untested here. No gate, ports, browser, server, screen inspection, normal app launch or process termination was used.

## Coverage gaps

Paths in this table are relative to `product/AntiNotepad/`. Entries group a control with its specification/enums and paint helpers so every added Controls module is accounted for. Contract IDs are from `SelfTest/Contracts.cs`. A listed row can provide partial coverage; **NONE** identifies behavior without an exercising check, even when related construction/source assertions exist. Reused check delegates run a whole family check, so several IDs share exactly the same assertions.

| Area | Public behavior | Covering check or NONE |
|---|---|---|
| `UI/Controls/Buttons/UiButton.cs`, `ButtonSpec.cs`, `ButtonStyle.cs`, `ButtonPaint.cs` | Four appearances, face/ink state recipes, text contrast, icon geometry, hover exit, shared factories | `shared-button-recipe`, `hover-exit-fade`, `icon-disabled-fade`, `swap-view-toggle`; `ControlsButtonChecks`, `HoverExitFadeChecks`, `PinRingChecks` |
| Same | Full keyboard activation/focus lifecycle; cancellation of focus/wash/highlight tweens on detach/close; inherited-parent disable feedback | **NONE** for lifecycle and inherited-disable scenarios; state recipes and source presence do not exercise those sequences |
| `UI/Controls/Buttons/RowButton.cs` | Shared row face, focus ring and constructors used by Settings/navigation | `settings-control-sources`, `settings-kit-structure`, `settings-sidebar-navigation` indirectly; **NONE** for direct pointer/keyboard event sequences and parent-disable changes |
| `UI/Controls/GlyphIcon.cs` | Registered glyph rendering, size and filled pin layer | `shared-button-recipe`, `settings-fluent-icons`, `icon-font-glyph-names`, `swap-view-toggle` (geometry/font/state, not displayed pixels) |
| `UI/Controls/Tooltips/Tip.cs` | Shared card, placement, disabled anchor, 450 ms setting, palette replacement, unchanged-card reuse, null clears | `shared-tooltip-card`; `ControlsTooltipChecks` |
| Same / `Editor/PadView.cs` | Dynamic result/timer hover tip uses wrapper; focus/blur/Escape popup behavior and actual delay | `shared-tooltip-card` checks call sites and handler source; **NONE** for real hover/focus/delay/Escape execution on editor and detached native popups |
| `UI/Controls/Toggles/UiToggle.cs`, `UiToggleSpec.cs`, `TogglePaint.cs` | Value callback, preview states, raw/strict paint, disabled opacity, independent slide vs hover | `switch-slide-interruption`, `control-disabled-opacity`, `control-lab-colors`; `ControlsToggleChecks` |
| `UI/Controls/Toggles/SegmentedControl.cs`, `SegmentedSpec.cs` | Stable label widths, indicator destination, selected callback, arrow focus before rebuild | `segment-stable-width`, `segment-slide-destination`, `segment-rebuild-arrow-focus`, `control-lab-colors` |
| Same | Actual Left/Right/Home/End navigation and focus on a displayed tree | `ControlsToggleChecks` checks key branches in source; **NONE** for dispatched key sequences and displayed focus |
| `UI/Controls/Toggles/ChipGroup.cs`, `ChipSpec.cs` | Independent selections/callback, hit targets, preview, strict transition contrast | `control-disabled-opacity`, `control-lab-colors` share `ControlsToggleChecks` including chip assertions |
| Same | Wrapping under narrow widths, keyboard selection sequence, cancellation on teardown | **NONE** |
| `UI/Controls/Inputs/TextField.cs`, `TextFieldSpec.cs` | Face/underline geometry, clear/search construction, shared paint | `field-bottom-focus`, `shared-control-hover`; `ControlsInputChecks` |
| Same | Enter commits, Escape reverts or clears search, clear-button focus, read-only selection, validation and callbacks | **NONE** for direct field interaction checks; Settings search construction/filter checks do not dispatch these commands |
| `UI/Controls/Inputs/NumberField.cs`, `NumberSpec.cs` | Clamp, fractional/grouped edits, NaN rejection, Up stepping, stepper geometry | `numeric-format-round-trip`, `field-bottom-focus`; `ControlsInputChecks` |
| Same | Press-and-hold repeat, pointer capture loss, PageUp/PageDown, invalid edit on blur, timer teardown | **NONE** |
| `UI/Controls/Inputs/SliderField.cs`, `SliderSpec.cs` | Snapping, clamping, tick extent/endpoints, thumb endpoint layout | `slider-tick-extent`, `shared-control-hover`, `field-bottom-focus` share `ControlsInputChecks` |
| Same | Pointer drag/capture/release, keyboard changes, change callback ordering and no-tick interaction | **NONE** |
| `UI/Controls/Inputs/FieldChrome.cs`, `FieldPaint.cs` | Typography/paint helpers, hover and whole-field disabled recipe | `shared-control-hover`, `field-bottom-focus`; `ControlsInputChecks` covers helpers, not all field event transitions |
| `UI/Controls/Lists/ChoiceField.cs`, `ChoiceSpec.cs` | Empty spec placeholder, 32/40 face geometry, popup width and disabled opacity | `choice-selected-row-hover`, `list-menu-hover-timing`, `lists-disabled-opacity`; `ControlsListsChecks` |
| Same | Real popup open/close, committed selection callback, fallback label, native key navigation | **NONE** for dispatched popup/input scenarios |
| `UI/Controls/Lists/ChoiceScroll.cs` | Target accumulation, limits, reduced motion and interrupted popup wheel tween | **NONE**; duration-literal scan is only structural coverage |
| `UI/Controls/Lists/ListRow.cs`, `RowHighlight.cs`, `RowPaint.cs` | Row height, selected tint under wash, check visibility, disabled paint, strict contrast; hover transition source | `choice-selected-row-hover`, `hover-exit-fade`, `list-menu-hover-timing`; `ControlsListsChecks`, `HoverExitFadeChecks` |
| Same | Recycled row selection, keyboard-highlight delivery, delayed hover update after detach | **NONE** for those event/lifecycle sequences |
| `UI/Controls/Lists/ListStyles.cs` | Stock selector templates and popup paint integrate with choice fields | `choice-selected-row-hover` indirectly through construction; **NONE** for actual native popup template application, shadow and scrollbar behavior |
| `UI/Controls/Menus/MenuSpec.cs`, `MenuStyle.cs` | Neutral menu construction, submenu specs, four ordered hero cells and disabled hero | `menu-order`, `lists-disabled-opacity`, `stock-menu-keyboard`; `ControlsMenusChecks`, `ShortcutMapChecks` |
| `UI/Controls/Menus/MenuSkin.cs`, `SkinFlyout.cs` | Stock flyout inheritance, first-open prebuild source, shared hover duration | `stock-menu-keyboard`, `list-menu-hover-timing`, `hover-exit-fade` |
| Same | Real Up/Down/Left/Right/Escape, submenu focus/closing, popup positioning, first displayed frame and dismissal mid-animation | **NONE** for execution; `stock-menu-keyboard` tests inheritance/construction, not key dispatch |
| `UI/Controls/Navigation/TabBar.cs`, `TabSpec.cs` | Disabled skip helper, disabled opacity and underline width helper | `settings-kit-structure` via `ControlsSettingsChecks` |
| Same | `Select`/Changed event, selected underline tween, overflow scroll/fades and compact icon labels at resize | **NONE** for these paths |
| `UI/Controls/Settings/SettingsColumns.cs` | Shortest-column placement, one/two columns, hidden cards and `MaxColumns` changes | **NONE**; used by preview, not instantiated by the Settings family selftest |
| `UI/Controls/Settings/SettingsGroup.cs`, `SettingsPaint.cs` | Separators, palette colors, natural card height and row growth/shrink | `settings-kit-structure`, `settings-row-morph-motion`, `settings-persistent-row-morph` |
| `UI/Controls/Settings/SettingsExpander.cs` | Open state, body height, reduced-motion settle and row morph | `settings-expander-motion`, `settings-row-morph-motion`, `settings-persistent-row-morph` |
| Same | Close/reopen before tween completion and window-close cancellation | **NONE** |
| `UI/Controls/Settings/SettingsItem.cs`, `SettingsItemSpec.cs` | Row kinds/minimum sizes, persistent description/value crossfade, stable row identity | `settings-kit-structure`, `settings-row-morph-motion`, `settings-persistent-row-morph`, `settings-window-library` |
| Same | Narrow-row trailing-control reflow, whole-row click/expand/keyboard focus event behavior | **NONE** for direct reflow and event sequences |
| `UI/Controls/Settings/SettingsSubItem.cs` | Nested row minimum size/inset, nested search results | `settings-kit-structure`, `settings-window-library`, `settings-labels-reset-search` |
| `UI/Controls/Settings/SettingsHeader.cs`, `SettingsSection.cs` | Header close box at both sizes, uppercase section text | `settings-kit-structure`; close callback execution has **NONE** |
| `UI/Controls/Settings/SettingsSidebar.cs` | Bar targets, no-selection state, tint, compact labels, rail edges | `settings-sidebar-navigation`, `settings-kit-structure`, `settings-rail-edges` |
| Same | Actual Up/Down focus, Changed events and host-resize subscription/cancellation lifecycle | **NONE** for dispatched keyboard/resize/teardown sequences |
| `UI/Controls/Settings/SettingsTile.cs`, `SettingsSelectionFade.cs` | Midpoint/end ring and label fades, size stability and rebuild carry-over | `settings-row-morph-motion`, `settings-picture-choice-morph`, `settings-persistent-row-morph` |
| `UI/Controls/Status/Badge.cs`, `BadgeSpec.cs` | Dot/count/label construction, zero hide, 99+ cap, accessible name, reduced-motion count pop and contrast | `badge-count-caps-99` via `ControlsStatusChecks` |
| Same | `Badge.Attach` corner geometry, ordinary count-pop midpoint/interruption, exit/enter teardown | **NONE** |
| `UI/Controls/Status/UiProgressBar.cs`, `ProgressRing.cs`, `ProgressSpec.cs` | Half fill/full arc, tone fade, indeterminate timers and progress animation under Reduce motion | `progress-keeps-motion-reduced` via `ControlsStatusChecks` |
| Same | Timer tick trajectories, detach/reattach restart and in-flight determinate/tone cancellation on close | **NONE** |
| `UI/Controls/Dialogs/Dialog.cs`, `DialogHandle.cs`, `DialogSpec.cs`, `DialogResult.cs` | Card geometry, duplicate Show, Escape/Enter, scrim opt-in, silent close handle and reduced-motion scale | `dialog-esc-dismisses-scrim-does-not`; `ControlsDialogsChecks`; pad save-failure integration also `save-failure-enter-focus` |
| Same | Tab/Shift+Tab trap, return focus, closing/reopening mid-flight, host/window teardown | **NONE** for these sequences |
| `UI/Controls/Dialogs/Toast.cs`, `ToastHandle.cs`, `ToastSpec.cs`, `ToastKind.cs` | Severity contrast/Alert, persistent close button, time-bar presence, replacement/old-handle protection, hover/focus pause and resume | `toast-warning-alert-closable`; `ControlsDialogsChecks`; pad integration `slot-clear-undo-withdrawal`, `search-delete-toast-count` |
| Same | Actual expiration/time-bar progression, elapsed pause/resume duration, dismiss during entry, callback exactly once and host teardown | **NONE** for elapsed-time/lifecycle sequences |
| `UI/Controls/Styles/LibraryStyles.cs` | Shared button presenter chrome suppression | `shared-button-recipe` checks stylesheet source; **NONE** for all stock template state rendering and `padFields` styles |
| `UI/Controls/Text/UiText.cs` | Supplied text/color/size/weight and vertical alignment | **NONE** dedicated; constructed indirectly by window/UI checks |
| `UI/Controls/ControlsPreview.cs` (including `ControlsPreviewState`) | Dev-slot availability, gallery and ForcePreview dispatch | `settings-rail-edges` covers preview-button rail placement with availability override; **NONE** for gallery Show/build, all sample states, owner-close cleanup or real slot gating |
| `UI/SettingsEntry.cs` | Neutral row/card/child data converted into library controls and searchable nested entries | `settings-window-library`, `settings-labels-reset-search` |
| `UI/SettingsWindow.cs` | Every section builds cards, nested search, persistent scroll host, section changes, focus selection and chrome sizes | `settings-window-library`, `settings-focus-restore`, `settings-labels-reset-search`, `settings-chrome-box`, `settings-corner-gap`, `settings-rail-edges` |
| Same | Focus restoration and after-layout morph callback supersession/closed-window safety | **NONE**; sequential focus identity/restoration checks do not cover stale queued callbacks |
| `UI/SettingsWindow.Parts.cs` | Library Choices/Dropdown/Path/Tile adapters, palette/accent pictures, choice state transfer and segment-start helpers | `settings-window-library`, `settings-picture-choice-morph`, `settings-persistent-row-morph`; segment helper checks are also in `SelfTest/Design.cs` outside named contract rows |
| Same | Custom illustration pixels and all adapter callback/value mappings | **NONE** for visual rendering and exhaustive mapping checks |
| `UI/SettingsWindow.Experimental.cs` | Defaults, persistence and immediate control-color/chrome-box application | `experimental-defaults`, `experimental-persist`, `experimental-live` |
| Deleted `UI/SettingsParts.cs` | Old implementation replaced by library adapters | `settings-window-library` rejects retired row types; `settings-control-sources`; dead-member absence is **NONE** |
| `UI/WindowMaterial.cs` | Ordered acrylic→mica→none, mica→none and unknown→none fallback requests | **NONE** dedicated; no assertions reference `WindowMaterial`/`TransparencyLevelHint`; OS backdrop results also untested |
| `UI/Motion/LayoutMorph.cs` | Stable rows, incoming/outgoing height/opacity, text and selection across rebuilds | `settings-row-morph-motion`, `settings-persistent-row-morph`, `settings-picture-choice-morph` |
| Same | Concurrent queued rebuild supersession and close during row-shell/card tweens | **NONE** |
| `UI/Motion/LookFade.cs` | First/unchanged/reduced skip; material/palette/accent/chrome capture, midpoint and normal disposal | `settings-look-crossfade`, `settings-picture-choice-morph` via `SettingsPictureMorphChecks` |
| Same | Bitmap disposal when `Render` throws | **NONE** |
| `UI/Motion/PageTransition.cs` | Rise/duration constants, reduced rise and settled replacement | `settings-page-motion`, `settings-kit-structure`, `settings-window-library` |
| Same | In-flight cancellation after page replacement or window closure | **NONE** |
| `Motion/Anim.cs`, `MotionTokens.cs`, `TimingTokens.cs` | Shared duration values and deterministic injected tween frames exercised across controls | `timing-tokens-single-source`, `shared-control-hover`, `hover-exit-fade`, slide/morph/status contracts; real frame scheduling/cancellation on closed TopLevel has **NONE** |
| `Editor/Motion.cs`, note-switch motion in `Editor/PadView.cs` | No motion implementation changes in `dev...HEAD`; PadView's only changes are Tip namespace/call | Existing `note-switch-settles`, `horizontal-edge-pull-no-jump`; tip migration covered above. No new Editor-motion change to attribute to A40. |
| `Program.cs` | Dispatcher handler registered only after Avalonia setup and forwards UI exceptions to crash log | `dispatcher-after-setup` (`DispatcherAfterSetupChecks`) checks source ordering/hook; **NONE** for injected startup/UI-exception execution |

## Proven findings

Severity: P2 = concrete reliability defect or missing lifecycle protection; P3 = cleanup/documentation defect. These are source proofs, not claimed live reproductions.

| Severity | File:line | Finding | Proof |
|---|---|---|---|
| P2 | `product/AntiNotepad/UI/Motion/LookFade.cs:26` | A throwing snapshot Render bypasses bitmap disposal. | Allocation at 26 precedes `snapshot.Render(content)` at 27; ownership transfers to LookFade only at 28. There is no catch/finally disposing the local snapshot. A Render exception exits before a disposable owner exists; `CaptureLookFadeIfChanged` (`SettingsWindow.cs:239`) does not recover that bitmap. Normal completion disposal tests do not cover this branch. This proves missing deterministic cleanup, not permanent native-memory retention. |
| P2 | `product/AntiNotepad/UI/SettingsWindow.cs:289` | Deferred focus and morph work has no generation/closed-window guard. | `RebuildWithFocus` rebuilds immediately, then posts a Loaded callback capturing the old focus identity/afterLayout, but obtains controls and `_pageHost.Child` later. Two rebuilds queued before Loaded let the older callback target the newer page and apply an older morph to it. Close also does not invalidate these posts (`:118`). The callback at `:896` similarly refocuses a recorder without supersession/close validation. A stale callback is permitted by the code; a displayed focus jump was not reproduced. |
| P2 | `product/AntiNotepad/UI/Motion/PageTransition.cs:18` | Page-arrival tween cannot be cancelled when its page/window closes or is replaced. | `Anim.Run`'s handle is discarded. `Anim.cs:42` only checks `handle.Cancelled` in an already queued frame; it does not recheck attachment/window lifetime and retains the originally resolved TopLevel. Settings close at `SettingsWindow.cs:118` disposes LookFade and releases preview only. Thus no teardown path cancels this tween. Similar unretired row-shell/incoming handles occur at `LayoutMorph.cs:180,260`. Whether the native window delivers another frame after close is untested; no permanent leak is asserted. |
| P2 | `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs:89` | Existing detach cleanup leaves the selected-bar tween active. | The detach handler removes SizeChanged and clears `_host`, but does not cancel `_animation` created at `:126`. `TabBar.cs:126`, `UiToggle.cs:115`, `TextField.cs:79` likewise have tween handles without detach cancellation. Progress controls stop their timers (`ProgressRing.cs:55`, `UiProgressBar.cs:57`) but leave determinate/tone tween handles active. Together with Anim's callback semantics, teardown leaves callbacks eligible; no crash or permanent retention was reproduced. |
| P3 | `product/AntiNotepad/UI/Controls/Styles/LibraryStyles.cs:32` | Retired Kit's `plain` class stylesheet branch is dead, and a source test requires retaining it. | `dev:UI/Kit.cs` assigned `button.Classes.Add("plain")`; current constructors assign `ui-button`. Whole-product search finds no current producer of the `plain` control class. LibraryStyles still builds four selectors for it per Apply; `SelfTest/Controls.Buttons.cs:196` expressly requires both names. The check passes while preserving obsolete selectors. Plain note/list strings are unrelated. |
| P3 | `product/AntiNotepad/UI/SettingsWindow.Parts.cs:27` | Unused legacy Settings paint property survived the SettingsParts retirement. | Private `Line` getter is declared here with no member references in any Settings partial or test; the same getter existed in `dev:UI/SettingsParts.cs`. Current card separators use `SettingsPaint.Line`. This is dead migration residue, not a runtime failure or a surviving Kit type. |
| P3 | `.coord/STATUS.md:35` | Active A39c handoff still directs extracted controls to the removed `UI/Kit/` destination. | The row says “controls to `UI/Kit/`”; the umbrella's current implementation is under `UI/Controls/`, and the retired helper file is deleted. `retired-ui-helper` only scans product C# for the file/type calls, so it cannot detect this stale coordination reference. |

## Unproven notes

- No `Kit.` calls or `UI.Kit` namespace references remain in product C#. `retired-ui-helper` passed. This is narrower than proving all obsolete helpers/styles are absent.
- `docs/playground/measure.md:107,197` still names `Kit.IconButton` and `Kit.Plain`. The document is an A4k measurement snapshot, so these are historical source references rather than proven broken current instructions. No literal `UI/Kit` path was found in current `docs/` or AGENTS.md. Prior cards/reports also preserve historical Kit references; they were not treated as active implementation directions.
- `SettingsWindow.Parts.cs:57` stores an Owner in each `SegmentPosition`; no consumer reads Owner. This retains the old segment control while that dictionary entry remains. Whether this is material memory growth is unproven; key-space/lifetime behavior was not stress-tested.
- `NumberField` stops its repeat timer on detach, and status controls stop their indeterminate timers. These protections should not be conflated with cancellation of their separate frame tweens. Toast timer lifetime after host detach, and progress restart on reattach, are coverage gaps; no runtime leak was established.
- `SmoothCaret` has existing frame teardown questions, but `Editor/Motion.cs` is unchanged by this umbrella. No new Editor-motion regression is proven by this diff.
- The source-test name `stock-menu-keyboard` overstates its execution coverage: it proves stock inheritance/construction and leaves actual native navigation to the manual instructions. Tooltip keyboard coverage similarly inspects handler text. The names are not evidence that native input was exercised.
- Live hover fidelity, backdrop fallback, visual focus, show/hide latency and DPI behavior remain unverified under the explicitly offline/no-screen scope. No high-severity data-loss or startup regression was proven by this sweep.

## Files touched

- Created this report only: `.coord/reports/A40-ui-library-testsweep.md`.
- Temporary writes were confined to `build/A40-ui-library-testsweep-check`: output, per-project intermediate artifacts, SDK home, empty offline feed, isolated data and logs. The whole check folder was deleted after recording the results.
- No tracked source, tests, cards, STATUS, board or docs were edited. Initial `git status --short` was empty. Final `git status --short` shows only `?? .coord/reports/A40-ui-library-testsweep.md`; `git diff --exit-code` is clean, and HEAD remains the reviewed tip. No `.git` writes or commits.
