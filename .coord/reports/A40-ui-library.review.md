# A40-ui-library lens review

Reviewed `7080e232` against `dev...HEAD -- product`, offline, on 2026-12-03. Umbrella review: structure, cross-child seams, show/hide construction, and A40l fixes. Inherited A39a/A39b were checked for plan bounds only. Product files were not edited.

## Findings (proven)
1. [minor] `product/AntiNotepad/Theme/FieldTokens.cs:14` - New number-field repeat delays bypass the approved timing owner. `RepeatDelay = 400` and `RepeatInterval = 70` are defined in Theme; `UI/Controls/Inputs/NumberField.cs:50,55,130` feeds them directly into `TimeSpan.FromMilliseconds` for its repeat timer. The approved structure report sections 1 and 4 put every duration/delay in Motion and explicitly exclude time values from Theme. Thus a maintainer changing library timing in Motion will miss these two settings. The child report lists repeat timing among FieldTokens but does not identify this ownership deviation. Smallest fix: move these two constants to `Motion/TimingTokens.cs` and update the three references, preserving 400/70 ms. Existing save-related ChromeTokens timings predate this umbrella and are not attributed as new findings.

## Behavior changes check
Report's list vs the diff: matches the umbrella-level behavior changes, read together with the child reports and approved rework rounds.

- Controls, menus, Settings, dialog/toast, icon migration, Experimental settings, and later chrome/layout changes correspond to approved child work. A40d's lab/strict colors and 32/40 px settings were separately approved; they are not an unauthorized theme system. Saved-label behavior and the shortcut-take dialog remain outside the status-control migration by explicit child decisions.
- A40j moves the UI dispatcher crash subscription to AppBuilder.AfterSetup; it does not alter hover constants or easing. This source path matches the reported startup correction. Frame-rate improvement is prior hand-test evidence, not a measurement made by this review.
- A40l's open-window callbacks intentionally continue to find the current page. `SettingsWindow.cs:281-295` guards rebuild and posted work with `_closed`; the recorder callback at `:895-902` has the same close guard. This matches the documented, accepted closed-window-only deviation, rather than the original generation-guard proposal.

## Scope and plan check
In plan except the minor timing ownership deviation above.

- Tree: library families are under UI/Controls; reusable page/layout/look helpers are under UI/Motion; shared animation/timing remains under Motion. Kit.cs and SettingsParts.cs are absent. SettingsWindow.Parts.cs retains live feature-building helpers under the explicitly approved A40h rename/defer decision; it is not a surviving Kit facade. No `Kit.` call or `UI.Kit` namespace remains in product C#.
- Layers: current selftest reports `Motion->UI`, `Motion->Model`, `UI.Controls->UI feature`, `UI.Controls->Model`, `UI.Controls->Editor`, `Theme->UI`, and `Theme->Editor` all at zero references. Direct inspection of UI/Motion's three files finds only Avalonia, Motion, Theme, and library Settings-control dependencies; no Model or feature UI dependency. Editor's Tip call uses the narrow library exception.
- Themes: no skin/theme-layout record was introduced. Palette roles, pure paint helpers, and shared tokens drive the library. The two amber palette changes are the explicit A40c approval. The Experimental contrast/size switches are the approved A40d extension.
- Show/hide: ShowResident and HideResident gain no control construction. The changed FocusActive predicate only avoids stealing focus from the new save dialog. Existing window reveal/drop animations remain window-owned; Anim's new owner-detachment check does not interpret hiding that window as detachment. Menu/dialog/Settings construction remains on their own invocation/rebuild paths.
- Cross-child seams: PadMenu translates Editor entries into neutral MenuSpec records; Settings owns its settings callbacks while the controls accept neutral specs/delegates; tooltip creation is centralized in Tip. No additional proven duplicate-helper or incompatible-spec failure was found in these seams. The existing menu polish follow-up on the board is not relisted as a new finding.
- A39a/A39b are the approved cut-point work. The shared chrome-button/table integration serves A39a's scope; A39b adds no product behavior. Later A40 approvals supersede A39a's original appearance preservation where necessary.
- A40i-A40l, the retained dev gallery, Experimental settings, Settings morph/chrome rework, and the live Settings partial were traced to child approvals/checks and reports; they are not unrelated umbrella additions.

### A40l fix verification

- Bitmap failure: LookFade.Capture wraps rendering in try/catch, disposes the snapshot, and rethrows (`UI/Motion/LookFade.cs:29-35`). The render-throw contract passes.
- Deferred work after close: Settings sets `_closed`, clears Content, disposes its look snapshot, and releases preview on Closed (`UI/SettingsWindow.cs:115`). Both posted callback paths check `_closed`. The closed-callback contract passes; the persistent-row, picture-choice, and look-crossfade checks also pass with current-page morph semantics retained.
- Page/layout/control tween teardown: Anim.Run captures the TopLevel and, on a frame after owner detachment, finishes at 1 and calls completion once (`Motion/Anim.cs:29-33,46-50,65-69`). Explicit cancellation still suppresses later steps/completion. This applies centrally to the formerly discarded page/layout handles and control tweens. Settings close detaches its content, so its controls reach this branch. Both detach/close contracts pass on the real headless frame path.
- Retired selectors and paint helper: LibraryStyles contains only the ui-button selector; Controls.Buttons now rejects the retired plain selector; the private Line getter is absent from SettingsWindow.Parts. The retired-helper checks pass.
- Known coordination residual: `.coord/STATUS.md:35` still directs A39c controls to UI/Kit/. This is the prior sweep's P3, not a new finding, and is not fixed in this branch. A40l's card records referral to the parent; the owning director still needs to correct the active handoff. The product fixes above are in effect, but an assertion that all seven sweep entries disappeared would be inaccurate.

## Unproven risks
- Native focus, visual fidelity, DPI behavior, and show/hide latency were not exercised in this offline review; earlier child hand-test/baseline records remain the evidence for those claims.
- UI/Motion currently respects its dependency boundary, but Layers.cs has no explicit UI.Motion-to-feature/Model rules to protect future additions.

## Checks run
- Isolated offline Debug build into `build/A40-ui-library-review`, with intermediates also isolated, existing NuGet cache, empty local restore feed, NuGetAudit=false, and Avalonia telemetry opt-out: **Build succeeded; 0 warnings; 0 errors; exit 0**.
- Isolated `dotnet <review>/out/AntiNotepad.dll --selftest`, ANTINOTEPAD_DATA under the review folder, bounded to 600 seconds: **CONTRACTS: 104 rows, 102 pass, 1 manual, 1 deferred; SELFTEST PASS; exit 0**. No failing contract rows. The initially deferred icon-font check subsequently passed after assets initialized (69 icons).
- Reviewed the four A40l lifecycle contract implementations and their registration alongside the existing Settings morph checks. The complete selftest passed with those checks present.
- Product reference/timing/retired-helper searches and targeted source/diff inspection as described above. `git diff --check dev...HEAD -- product` exits 2 for seven blank-at-EOF notices; no behavioral finding is inferred from those whitespace notices.
- Supplied gate report reviewed: PASS at 9160bd47, with loose-scope warning and no changed-product format/size coverage in that gate invocation. It is supplemental evidence; this review independently built and ran selftest on 7080e232. tools/gate.ps1 was not run.
- Cleanup could not complete: automatic approval review rejected both the containment-checked cleanup and the explicit absolute-path removal of `build/A40-ui-library-review`, returning only "blocked by policy." The folder remains with build artifacts and logs. No product edits, branch changes, commits, merges, installed-copy interaction, or live app launch.

VERDICT: accept
