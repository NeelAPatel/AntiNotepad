# A40g-status-feedback-r2 lens review

## Findings (proven)

None. All three original findings are resolved within this review's scope.

## Behavior changes check

Report's list vs the diff: matches.

- **Hidden-Quit focus:** `UI/PadWindow.cs:360-363` guards the shared `FocusActive` method while the save dialog is open. The immediate show, Opened callback, and queued Input-priority restore all use that method. Other queued work in the pad partials does not restore editor focus. Search query and Help focus posts use default priority, before the dialog's Loaded-priority Retry focus. `SelfTest/UI.SaveFailure.cs:127-162` shows the hidden fixture, opens the prompt, drains dispatcher jobs, and checks actual Retry focus and absence of editor focus. Independently removing only the guard in a temporary compile input makes this exact contract fail; the unmodified build passes it.
- **Overlay return focus:** `UI/PadWindow.Layout.cs:778,791` captures the current focused control after closing any previous prompt, falling back to the editor. Existing Dialog cleanup restores that target before calling the selected action. The Search and Help checks at `SelfTest/UI.SaveFailure.cs:165-226` pass, including Retry focus and return to the prior target. Dialog lifecycle, action routing, save/quit conditions and deactivation closure are otherwise unchanged.
- **Five reformatted files:** compared Badge, UiProgressBar, ProgressRing, BadgePaint and Oklch individually against `git show bd3ceeb0~1:<path>`. Numeric literal sequences, after removing comments, are identical in all five. Manual expression and control-flow comparison found no changed conditions, arithmetic order, duration/token references, easing, reduced-motion flags, palette branches, geometry or timer behavior. Renamed fields/locals preserve their bindings; split assignments preserve order. The progress-bar completion lambda becomes the equivalent `Layout` method group. Its summary now correctly says determinate easing continues under reduced motion. Formatting, private-field names and type/nontrivial-method summaries resolve the original cleanup finding.
- **Toast pause:** `SelfTest/Controls.Dialogs.cs:108-127` raises PointerEntered, PointerExited, GotFocus and LostFocus on the real pill through `RaiseEvent`. These reach the existing product handlers at `UI/Controls/Dialogs/Toast.cs:207-210`; Pause stops the timer before setting IsPaused, and Resume clears it and arms the timer only when pointer/focus conditions permit. Stored Active.Pause/Resume callbacks and both toast ForTesting members are removed. No ForTesting member remains in the Dialogs product family; unrelated pre-existing motion hooks are outside this rework. ToastHandle's constructor has one production call site, updated with its read-only pause accessor. Removal resets pause state and retains existing timer/key-handler cleanup.

## Scope and plan check

In plan. Reviewed only the three requested fixes and their regression surface.

HEAD is `acc83ba2` (review brief), rather than the rework commit stated in the request. Consequently `git diff HEAD~1 HEAD -- product tools` is empty. Reviewed the actual fixes in `git diff bd3ceeb0~1 bd3ceeb0 -- product tools`; the review-brief commit changes no product/tool files.

`PadWindow.cs` changes only FocusActive: one line becomes five, net **+4 lines**, including its summary and expanded braces. Its size allowance rises **683 to 687**, exactly matching that growth. The same tools hunk lowers UI.cs and PadWindow.Layout.cs allowances; it introduces no product behavior. This allowance maintenance is omitted from the implementer's change list but is explicitly covered by this review brief.

## Unproven risks

- Offline checks do not establish live Windows focus behavior, visual fidelity or show/hide latency; those remain the item's hand-test/speed-baseline work outside this focused review.

## Checks run

- Read the card, r2 brief/report, original review, coding rules and lens skill; inspected every rework product/tools hunk and relevant focus, dialog, toast and test callers.
- `git diff --check bd3ceeb0~1 bd3ceeb0`: PASS. Five-file numeric-token comparison: all equal.
- Offline `dotnet build product/AntiNotepad -c Debug --no-restore -o build/A40g-status-feedback-review`: PASS, 0 warnings, 0 errors. Telemetry opt-out enabled.
- Fixed build `--selftest`: exit 0; `CONTRACTS: 96 rows, 94 pass, 1 manual, 1 deferred`; `SELFTEST PASS`.
- Independent mutation probe: copied PadWindow.cs under the review folder, removed only the save-dialog condition, and substituted that compile input through a temporary MSBuild target. The first probe target failed to exclude the original compile input; corrected its item matching, then built successfully with 0 warnings/errors. No product source was edited. Mutant `--selftest`: exit 1; `CONTRACTS: 96 rows, 93 pass, 1 manual, 1 deferred`; `SELFTEST FAIL`; `hidden-quit focus expected Retry; focused Retry=False; editor focused=True`. Search/Help focus checks still passed.
- `pwsh -NoProfile -File tools/check-design-tokens.ps1`: `TOKENS PASS`.
- Both selftest processes exited. Deleted the review output and probe folder after verification. No product source, STATUS, branch or Git metadata changed; only this report was added.

VERDICT: accept
