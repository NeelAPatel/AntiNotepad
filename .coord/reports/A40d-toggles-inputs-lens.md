# A40d-toggles-inputs lens review

## Findings (proven)
None remaining in the source reviewed after rework.

## Behavior changes check
Report's list matches the implemented selection, field, numeric, slider, disabled and dev-preview behavior. Contrast repairs are documented as differences from raw lab colors. Existing setting callbacks and stored values remain unchanged. The pad retains its legacy TextBox styles; the shared scrollbar opacity override is removed as approved.

## Scope and plan check
In plan. The reported additional changes to ButtonTokens (single tint aliases), UiButton (stock-template host), Design selftests (new tokens/snapshot), and PadWindow.Keys (dev-only Settings open timing) directly support the approved work. No unrelated product changes found. Live before/after Settings timing and visual acceptance remain with the owning chat, as reported.

## Unproven risks
- The offline review does not prove optical parity with out101 or frame timing on screen. Perform the planned side-by-side hand test, including rapid toggles and segment choices that rebuild rows.
- Confirm composed disabled rendering in the actual Fluent template, including clear/stepper cells, during the planned disabled-state hand check.

## Checks run
- Read the brief, implementation report, skill checklist, tracked diff, new control sources and callers. No product files edited by this reviewer.
- `git diff --check`: passed (line-ending warning only).
- Exact source-path rechecks verified the fixes identified during review: switch slide and hover handles are separate; segments cache their destination and handle unmeasured previews; arrow focus moves before callbacks that rebuild Settings; initially selected chips receive strong labels; chip tint has one cancellable animation; slider rows reserve tick extent; numeric formats accept grouped input and reject nonfinite commits; repeat stops on detach/disable, including synchronous callbacks.
- Independently reproduced the prior contrast failures with the source formulas: Ink selected pressed label 3.4048:1, Ink hovered placeholder 3.0867:1, Paper/custom-Amber invalid-number focus line 2.5727:1. Rechecked fixes: TogglePaint.OptionInk now composes selection plus wash; TextField.RefreshInk composes hover/error; NumberField.Validate updates the focus line against its current error face. Palette/accent/state sweeps cover these roles.
- Parent reported a clean build with zero warnings/errors. This reviewer ran no competing build or application process. Full selftest and gate results belong in the implementation report.

- Final delta recheck: the new control contracts now run after all existing contract rows; their lazy memoized delegates do not initialize Avalonia until invoked. The existing background-save check therefore remains before the new synchronization-context initialization. DesignHash and the negative FocusMargin registry update change verification data, not product geometry. UI reflection checks now target Choices and its MinHeight contract. Preview access requires the runtime dev flag passed from PadWindow, a dev assembly and an active slot; Program establishes that slot only with custom data. The only preview-opening caller retains all three gates. No new behavioral finding in these deltas.

VERDICT: accept
