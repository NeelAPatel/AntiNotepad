# A40l-motion-teardown-r4 lens review

## Findings (proven)
None. Reviewed product diff against `refactor/A40-ui-library` at `2926e806`.

## Behavior changes check
Report's list vs the diff: matches.

- `Motion/Anim.cs:18-34`: completion is latched before invoking `done`; synchronous, detached, natural-end and driven paths all share that latch. Detached finalization also runs cleanup if `step(1)` throws. Cancelled/completed frames return before stepping. No path can invoke `done` twice.
- `Motion/Anim.cs:37-80`: real frames finish when their owner's TopLevel changes; driven frames do so only if initially attached. Window owners resolve to themselves, including after content detachment. Pad summon/reveal/fade callers (`UI/PadWindow.cs:200,344,356`) retain owners, timing and easing. Added frame work is the TopLevel lookup/comparison and completion-state check; no new per-frame allocation, subscription or traversal of descendants. Speed was not measured.
- `UI/SettingsWindow.cs:115`: `_closed` is set before content detaches. LookFade disposal uses its retained host/overlay and is idempotent (`UI/Motion/LookFade.cs:65-91`); preview detach stops sampling/swipe and `Release` uses retained fields (`UI/MotionPreview.cs:144,188`). Host lost-focus and external Closed handlers use activity/reference state, not Content (`UI/PadWindow.Keys.cs:235-240,305-310`). Content reads for snapshot/fade are nullable; recorder work exits before inspecting the page (`UI/SettingsWindow.cs:896`). No dependent post-close Content dereference found.

Caller inventory (all `Anim.Run` sites; paths relative to product):

| Callers | Contract after change |
|---|---|
| `Editor/PadView.cs`; `UI/PadWindow.cs`, `PadWindow.Layout.cs`, `PadWindow.Keys.cs`, `PadBar.cs` | Holds: window motion continues; detached control effects settle and cleanup remains valid. |
| `UI/Motion/PageTransition.cs`, `LayoutMorph.cs`, `LookFade.cs` | Holds: final visuals, shell removal and snapshot release are valid on detached trees. |
| `UI/Controls/Buttons/UiButton.cs`; `Inputs/NumberField.cs`, `SliderField.cs`, `TextField.cs`; `Lists/ChoiceScroll.cs`, `ChoiceField.cs`; `Toggles/UiToggle.cs`, `ChipGroup.cs`, `SegmentedControl.cs`; `Navigation/TabBar.cs` | Holds: final paint/geometry and cancellation semantics remain valid. |
| `UI/Controls/Settings/SettingsExpander.cs`, `SettingsGroup.cs`, `SettingsItem.cs`, `SettingsSelectionFade.cs`, `SettingsSidebar.cs`; `Menus/MenuSkin.cs`, `MenuStyle.cs`; `Status/Badge.cs`, `ProgressRing.cs`, `UiProgressBar.cs`; `Dialogs/Dialog.cs`, `Toast.cs` | Holds: detached state settles; completion cleanup tolerates retained/detached parents. |

Other changed contracts: `LookFade.Capture` has one product caller, `SettingsWindow.CaptureLookFadeIfChanged`; successful behavior is unchanged, failed snapshots are disposed before rethrow. All three `RebuildWithFocus` callers (SyncLook, RebuildWithMorph, sidebar navigation) preserve open-window behavior and skip closed work. Selftest callers retain unattached driver behavior. The optional render seam is explicitly allowed by the brief, defaults off and is restored in `finally`.

## Scope and plan check
In plan as amended by r4. Every hunk maps to teardown, the four contracts or P3 cleanup. Grouped field declarations are a reported budget adjustment; no unrelated change. `LayoutMorph.cs` has zero net diff; SettingsWindow is 1243 lines.

Accept the reported P2 #2 narrowing: SyncLook and AfterSetCaptured can post work for one settings update; the shared once-only LayoutMorph must start against the current page. Generation/page rejection would change that existing behavior. r4 explicitly preserves it and limits the new promise to close; no unsettled design question remains.

All four new rows test behavior: real detached/window-owned frames; real Settings close and next-frame completion; thrown rendering plus bitmap-disposal observation; open/closed posted morph and focus-lookup execution. They do not inspect source text. Existing morph checks also pass. The older Buttons source assertion is the planned P3 expectation update, separate from these rows.

## Unproven risks
- Real keyboard focus and recorder refocus are source-reviewed, not directly exercised by the new callback row.
- Physical show/hide latency and displayed motion were not measured in this offline review.

## Checks run
- Offline isolated `dotnet build`, cached packages/local empty feed, NuGet audit disabled: 0 warnings, 0 errors.
- Scratch `--selftest`, `Start-Process -PassThru`, `WaitForExit(600000)`: exit 0; `CONTRACTS: 104 rows, 102 pass, 1 manual, 1 deferred`; `SELFTEST PASS`. No dispatcher pumping between Show and Close in the new shown-window checks.
- `git diff --check`: pass. Branch unchanged; product and STATUS not edited.
- Read existing gate report: PASS at the same HEAD (supersedes builder report's earlier unrun-gate note); gate not rerun here.
- Scratch cleanup was attempted with a resolved-path workspace check. Automatic approval review rejected recursive removal as "blocked by policy" without a more specific reason; `build/A40l-motion-teardown-review` remains.
VERDICT: accept
