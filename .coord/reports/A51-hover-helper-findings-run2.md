## 1. Kind and why

**Process/refactor**, with a possible bug to investigate. Today, controls independently translate pointer events into visual state; the request is to centralize that decision while preserving their individual looks and timing. A stuck highlight has **not been reproduced** in this audit.

The backlog already contains `idea: hover-helper` ([pending.md](.coord/pending.md:16)); [A50-ui-guideline-fixes](.coord/tasks/A50-ui-guideline-fixes.md:23) explicitly deferred it. The advisor report covers the same proposal and identifies the two untested button cases.

## 2. Now

In dev, users see hover and press feedback drawn by each control. The code does **not** yet use one shared state decision. Whether a wash remains visible after drag or hide is unverified.

| Control | State inputs and capture loss | Disabled, timing and preview |
|---|---|---|
| UiButton | Enter/exit, press/release and keyboard events; no capture-loss handler ([UiButton.cs](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:168)) | Uses `IsEnabled`, not effective enabled; hover animation uses `HoverWash`; no forced preview in this factory. |
| Toast cells | Enter/exit and press/release call `Wash`, which reads `IsPressed` and `IsPointerOver`; no capture-loss handler ([Toast.cs](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:305)) | No disabled check in `Wash`; 83 ms brush transition. Toast pause events are separate ([Toast.cs](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:201)). |
| RowButton | Observes `IsPointerOver`, `IsPressed`, `IsEffectivelyEnabled`; no manual capture handler ([RowButton.cs](product/AntiNotepad/UI/Controls/Buttons/RowButton.cs:39)) | Already property-based; leave alone unless integration requires it. |
| RowHighlight / ListRow | Enter/exit, press/release and capture loss; attached list-item path also observes selection and effective enabled ([RowHighlight.cs](product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs:41), [ListRow.cs](product/AntiNotepad/UI/Controls/Lists/ListRow.cs:150)) | Separate selection and wash layers; 83 ms transitions; ListRow has forced preview. |
| TextField | Field hover events; clear button has press/release and capture loss ([TextField.cs](product/AntiNotepad/UI/Controls/Inputs/TextField.cs:55)) | Effective enabled; 83 ms animations; forced preview. Focus and read-only suppress field hover. |
| NumberField | Stepper enter/exit, press/release and capture loss; also owns capture and repeat timer ([NumberField.cs](product/AntiNotepad/UI/Controls/Inputs/NumberField.cs:121)) | Effective enabled stops timer; 83 ms wash; forced preview. |
| SliderField | Rail enter/exit, press/move/release and capture loss ([SliderField.cs](product/AntiNotepad/UI/Controls/Inputs/SliderField.cs:53)) | Effective enabled; 83 ms dot animation; forced preview. The advisor’s open capture-loss question is answered: it **does** handle it. |
| ChoiceField | Press/release, capture loss and enter/exit ([ChoiceField.cs](product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs:123)) | Effective enabled; 83 ms wash; `_forced` preserves preview hover. |
| UiToggle, ChipGroup, SegmentedControl | Enter/exit, press/release and capture loss ([UiToggle.cs](product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs:92), [ChipGroup.cs](product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs:142), [SegmentedControl.cs](product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs:157)) | Effective enabled; 83 ms washes; each has forced preview. The advisor is correct that segmented capture-loss handling exists. |

`HoverWash` is 83 ms; disabled fades use 160 ms ([MotionTokens.cs](product/AntiNotepad/Motion/MotionTokens.cs:14)). These are code observations, not a visual or reversal test. Outside `UI/Controls`, the editor hover and pad bar reveal have separate handlers and are excluded ([PadView.cs](product/AntiNotepad/Editor/PadView.cs:145), [PadWindow.Layout.cs](product/AntiNotepad/UI/PadWindow.Layout.cs:211)); the same layout file also has an expanding chip ([line 492](product/AntiNotepad/UI/PadWindow.Layout.cs:492)).

## 3. Reproduction

**Not reproduced; the requested headless cases could not run.** No stuck/not-stuck result can be assigned to UiButton, toast, or the other controls.

The inspected paths are:

1. UiButton enter → `SetState(Hover)`; press → `SetState(Pressed)`; exit → `SetState(Rest)`; release → hover or rest based on `IsPointerOver`. There is no explicit capture-loss handler ([UiButton.cs](product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:168)).
2. Toast enter/exit and press/release → `Wash()` → reads `IsPressed`, then `IsPointerOver`; there is no explicit capture-loss handler ([Toast.cs](product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:305)).

Those paths do not establish what Avalonia actually delivers during hide or capture loss. Two offline builds were attempted, then stopped at the requested limit. Raw relevant output:

```text
Build FAILED.
    0 Warning(s)
    0 Error(s)
```

The diagnostic retry reported:

```text
HoverAuditProbe.cs(22,27): error CS0173: Type of conditional expression cannot be determined because there is no implicit conversion between 'Avalonia.Controls.Button' and 'Avalonia.Controls.Border'
Build FAILED.
    0 Warning(s)
    1 Error(s)
```

The existing throwaway probe also says it does not measure the painted wash ([HoverAuditProbe.cs](product/AntiNotepad.Tests/HoverAuditProbe.cs:30)). A corrected probe must measure the face after animations settle, cover each buildable control, and report each drag-release and hide/detach case. Headless stub drawing cannot prove actual appearance, OS-level capture behavior, or light/dark visual quality; those need the user’s dev-copy hand check.

## 4. Where

Likely changes are the nine event-wiring files in the table, a new helper under `UI/Controls`, the headless tests and a source-wiring guard. `ListRow` and `ControlsPreview` may need adjustment for preview integration. Callers include pad-bar buttons ([PadBar.cs](product/AntiNotepad/UI/PadBar.cs:141)), Settings controls ([SettingsWindow.Parts.cs](product/AntiNotepad/UI/Settings/SettingsWindow.Parts.cs:69)) and the control lab ([ControlsPreview.cs](product/AntiNotepad/UI/Controls/ControlsPreview.cs:42)).

Two candidate shapes:

- **Recommended:** attach an observer to an input element and publish `Rest/Hover/Pressed/Disabled` to a callback. For buttons observe `IsPressed`; for other elements track press/release/lost capture, reset on detach, and observe `IsPointerOver` and `IsEffectivelyEnabled`. Each caller retains its paint, animation and selection state.
- A pure `Resolve(enabled, over, pressed)` function is smaller, but leaves event subscriptions and press latches duplicated at every call site; it does not meet the shared-tracking request by itself.

Keep selection as a separate layer, preview overrides explicitly separate from live state, and the existing animation cancellation/current-value interpolation for reversal. Keep keyboard press and focus logic, number repeat/capture ownership, and slider movement/capture ownership intact. The helper must not cancel or take over those operations. `NumberField`’s repeat timer and animation handles, `SliderField`’s `_dragging`, and per-control wash/selection state are the main reachable shared state.

## 5. Risk

The largest risk is clearing or changing press state at the wrong time while capture, keyboard input, repeat or slider drag is active, producing a visual regression or interrupted interaction. The **fresh `lens-review`** gate is intended to catch behavioral coupling, latches, timers and cleanup; headless input journeys and the **hand test** must demonstrate the behavior. The standard gate also checks compilation, contracts and design invariants ([phases.md](.claude/skills/next-task/phases.md)). The design hash is locked in [Design.cs](product/AntiNotepad/SelfTest/Design.cs:22).

## 6. Tier

**Confirm Medium** for a shared control-state refactor. If the approved implementation changes timer behavior rather than preserving the existing number-field timer, reassess against the High-tier timer rule in [loop.md](docs/loop.md).

## 7. Recommendation

Start with the ratchet check and working baseline probes, then move only interaction-state decisions into the observer. **After:** each migrated control derives its visual state consistently, retains its existing rendering and timing, and clears a press on release, capture loss or detach; the design hash remains unchanged.

Put the guard in the source-aware self-test or an equivalent gate; existing source checks show the precedent ([Controls.Settings.Window.cs](product/AntiNotepad/SelfTest/Controls.Settings.Window.cs:129)). Start its shrinking allowlist with `UiButton.cs`, `Toast.cs`, `RowHighlight.cs`, `TextField.cs`, `NumberField.cs`, `SliderField.cs`, `ChoiceField.cs`, `UiToggle.cs`, `ChipGroup.cs`, and `SegmentedControl.cs`. Scope the permanent `Toast.cs` exception to the pause/resume handlers, not the whole file. Test the guard by adding forbidden wiring to a non-allowlisted location and confirming failure.

For **each migrated control**, test press → drag away → release and press → hide/detach, effective parent disable, and its actual painted state; deliberately break its state update to demonstrate that its test fails. Add targeted tests for selected-plus-hover, preview overrides, keyboard press/focus, repeat stop and slider drag; test reversal from an intermediate value. Extract disposable pad/store setup and cleanup, input-center click/hit testing, and dispatcher waiting from [DeleteUndoJourney.cs](product/AntiNotepad.Tests/DeleteUndoJourney.cs:23) into a shared test fixture, preserving restoration of static state.

Hand test in both themes: drag off and release several buttons, hide while pressed, selected-plus-hover, keyboard focus and press, disabled parent, number hold, slider drag, and rapid hover reversal. Check theme/accent changes do not replay state fades. Looks and animation remain **not checked** until then.

Open scope question: should the expanding pad chip outside `UI/Controls` remain excluded alongside bar reveal? Recommend keeping this as one item unless the final implementation exceeds the project’s size threshold; no additional child is needed for Findings.

READY: no - the requested headless probes did not compile, so drag-release and hide/detach results and any claimed stuck-highlight reproduction are missing.