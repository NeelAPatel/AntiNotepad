# A40g-status-feedback lens review

## Findings (proven)

1. [major] `product/AntiNotepad/UI/PadWindow.Layout.cs:780` — A failed quit from a hidden pad loses dialog focus to the editor. Exact source path: the tray wires Quit directly to `window.Quit` (`Program.cs:241`); when saving fails while hidden, `Quit` calls `ShowResident()` and then `ShowSaveFailurePrompt()` (`PadWindow.cs:278-284`). `ShowResident` queues `FocusActive()` at `DispatcherPriority.Input` (`PadWindow.cs:188-196`). The new prompt does not set `_overlayOpen`; `Dialog.Show` queues Retry focus at `DispatcherPriority.Loaded` (`Dialog.cs:162-177`). Loaded runs before Input (installed Avalonia 12.1.4 `Avalonia.Base.xml`, member `DispatcherPriority.Loaded`: “after layout and render but before input”). Consequently Retry receives focus first, then the queued `FocusActive` passes its `IsVisible && !_overlayOpen` check (`PadWindow.cs:359`) and calls `PadView.FocusText`, which focuses the editor TextArea (`Editor/PadView.cs:628`). The window key guard merely returns (`PadWindow.Keys.cs:22`), and the dialog's Esc/Tab/Enter handler is on the overlay sibling (`Dialog.cs:139-159`), outside the editor's key route. Enter can edit the underlying note; Esc cannot dismiss the prompt; the promised keyboard trap/default Retry fail. The old prompt used `ShowOverlay`, so `_overlayOpen` blocked this deferred editor focus. Smallest fix: make `FocusActive` respect an open save dialog, including its deferred invocation; add an offline regression that drains Loaded and Input jobs after the hidden-quit/show sequence and checks actual focus and routed keys. No data loss is asserted from this path.

2. [minor] `product/AntiNotepad/UI/Controls/Status/Badge.cs:17` — The explicit run-b1b coding cleanup remains unfinished. Badge, UiProgressBar and ProgressRing retain multiple field declarations/statements per line, non-underscored private fields and inline method/control-flow bodies; examples are `Badge.cs:21-27,31-38`, `UiProgressBar.cs:19-22,36-49`, and `ProgressRing.cs:18-24,31-48`. Nontrivial methods lack XML summaries; `Theme/BadgePaint.cs:27-58` and `Theme/Oklch.cs:10-29` have the same problems. This directly violates run-b1b §1 and coding.md's on-touch formatting/summaries requirements. `UiProgressBar.cs:38` also incorrectly says determinate motion is instant under Reduce motion, although `SetValue` explicitly uses `decorative: false`. Earlier incomplete reports admit the cleanup; the final report's deviations do not carry it forward. Smallest fix: finish the requested formatting, names and concise summaries, correct that comment, and accurately report remaining deviations; retain all lab numbers and behavior.

3. [minor] `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs:229` — Test-only control hooks were added to product code despite the lens checklist's requirement to keep test hooks out of product classes. `TimerRunningForTesting` and `SetHoveredForTesting` are called only by `SelfTest/Controls.Dialogs.cs:105-110`; `Active.Pause/Resume` (`Toast.cs:32-33,205-206`) store callbacks specifically to drive the test helper. These are explicitly acknowledged in the final deviations, but the helper bypasses pointer/focus event routing and therefore does not verify that wiring. Smallest fix: drive the pill's actual routed pointer/focus events and inspect timer state from the selftest fixture, removing these test-only members and callback storage from Toast.

## Behavior changes check

Report's list vs the diff: matches the intended visible and timing changes, with the focus regression in finding 1 missing from its claim that Retry is focused and dialog keys work.

- Pad Toast callers retain their signature, duration precedence and Neutral/no-X/no-Esc mapping. `ISettingsHost.Toast`, navigation/search notices, Settings Undo, and note/slot undo callers still reach that wrapper. Ctrl+Z routes in `PadWindow.Keys.cs:38-39,74-75` and edit withdrawal in `PadWindow.Layout.cs:287` remain intact. Replacement and dismissal notifications clear undo state; the library guards stale handles and action closures by pill identity. Remove stops both timers and detaches the top-level Escape handler; pad toasts never install that handler. Palette rebuild invokes immediate close. No additional proven undo or stale-handle failure found.
- Quit and RetryQuit still require Save success before CompleteQuit; only Secondary selects QuitAnyway. Dismissed invokes neither action. Repeated prompts silently close the old handle and replace reason/actions; deactivation silently closes the current prompt. `Dialog.Show` callers are the pad and dev preview, plus selftests; handle/result changes are accommodated. Silent closure clears pending results, so retired callbacks do not invoke old quit actions.
- Badge/Progress APIs are new; their callers are preview and selftests. Progress fill/sweep and ring tone animations use `decorative: false`, the bar uses a brush transition, and indeterminate timers have no Reduce-motion guard. Detach stops their timers.

## Scope and plan check

All substantive product hunks serve Plan After or the round briefs: new status/dialog controls, paints/tokens, toast/save-prompt migrations, icon registration explicitly required by b2, preview, contracts/checks and the design hash. `UI.SaveFailure.cs` is the same prompt check moved out of UI.cs; wildcard control paths and that test-file split explain the gate's scope warnings. The extra whitespace change in `PadWindow.cs:155` has no behavioral effect. No unrelated product feature change found.

Must-not-change review: saved-label construction/text/timing, dev/slot/mode chips, search and Settings pages remain unchanged. No pill, toast timer or toast key handler is constructed before the first toast. Startup substitutes an empty Panel for the old Border and removes the eager toast timer; the save-dialog host is lazy. No control or timer was added to show/hide. Existing show-time focus behavior is coupled to the new modal, producing finding 1. The planned before/after three-session speed measurements are absent from the supplied reports; source inspection does not establish latency.

Lab comparison (source, not visual verification):

| Family | Rechecked against `.coord/scratch/a40g-lab/` |
|---|---|
| Badge / BadgePaint / Oklch | Dot 8; count 16/radius 8/99+; label 20/padding 6; .5 nudges; Attach offset 4; count enter/pop/exit; ten hue/chroma roles, lightness search, translucent alphas and dark Error .16 match. Product adds accessible names/count updates. |
| Progress | Bar 4/radius 2/default width 220; track .14/.20; 40% segment/1600 ms; ring 24/stroke 3/.3 sweep/1100 ms; 16 ms ticks; 167 ms easing/tone changes match. Continuing motion under Reduce motion follows the approved override. |
| Dialog | 280–420 width, 24 padding, radius 12, scrim .32/.55, doubled shadow geometry with 70/150 alpha, 8 button gap/16 top margin, .97 scale and 167/83 ms motion match. Result distinction and silent handles serve the approved save migration; integration focus is defective as above. |
| Toast | 40 minimum height/cells, radius 8, 300 text cap/460 pill cap, 12×8 message margin, .16 tint, 20 icon, .24 dividers, 3 bar/8 inset, lifetime tokens, 16 ms ticks and 200 ms resume floor match. Shared shadow alphas, composed-color contrast and reduced-motion bar omission are disclosed/requested differences. |
| Callers | Saved label unchanged and shortcut-take OS dialog excluded, as Approve requires; pad no-X/no-Esc and lazy hosts follow b3a/b3b. |

Unlisted final deviation: unfinished b1b code cleanup (finding 2). Test-only hooks are listed but conflict with the review checklist (finding 3).

## Unproven risks

- When a save dialog opens over an existing search/help overlay, its fixed editor return-focus target may leave keyboard focus behind that surviving overlay; no live routing probe was run.
- Deactivation during the 83 ms choice-close fade silently cancels the pending Retry/Quit choice; whether users encounter this interaction needs a dev-copy check.
- Required three-session speed-baseline evidence and live light/dark keyboard/focus checks remain outstanding.

## Checks run

- Read item card, findings/lab table, all six round briefs, reports b1/b1b/b2/b3a/b3b/final, gate, coding rules and lens checklist; inspected all 33 changed product files and relevant callers/state/cleanup paths.
- Reviewed `git diff refactor/A40-ui-library...HEAD -- product` at HEAD `4b3f5a7bc3565267fd937be5cbcb08a3ef33d311`; starting worktree was clean. `git diff --check`: PASS.
- Compared lab Badge, BadgePaint/Oklch, Progress, Dialog and Toast sources with product constants and implementations. Read installed Avalonia dispatcher documentation to resolve the Loaded-before-Input ordering in finding 1.
- Supplied gate at `347daf3f` records Build PASS (0 warnings/errors), SELFTEST PASS (96 contracts: 94 pass, 1 manual, 1 deferred), Seam/Tokens/Contract/Format/Size PASS. This is prior gate evidence, not a fresh execution. Latest commit adds the review brief. Survival remains the supplied historical-line failure and is not treated as a newly proven regression.
- No build, selftest or runtime probe executed in this review; findings use exact source paths permitted by the proof rule. No process started, no temporary review folder created, and no product file, STATUS, branch or Git metadata changed.

VERDICT: rework
