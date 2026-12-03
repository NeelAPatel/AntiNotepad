# A40g-status-feedback: Badge, progress, Dialog and Toast on the control library

Tier: Medium · library move, pad-chrome toast
State: accepted
Branch: `refactor/A40g-status-feedback` in `.claude/worktrees/refactor/A40g-status-feedback` (off `refactor/A40-ui-library` ca7f61e8; merges back `--no-ff`)
Overrides: none
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1 (umbrella A40-ui-library)

## Children
None.

## Request
A40 manager, 2026-12-01: move Badge, ProgressBar and ProgressRing, Dialog, Toast (Warning = Alert yellow, tinted pill, Closable) onto the control library (the pad saved label stays as it is: user, 2026-12-01), replacing their old versions, matching lab out101. Progress keeps motion under Reduce motion (user, 2026-11-29).

## Findings
- **Kind and why:** feature (library move). Decisions 18, 21, 24, 25, 32 and L12 to L15 approved; product still hand-builds toast, dialog and label, and has no badge or progress control.
- **Now:** saved label is plain muted text; toast is one inverse `Border` with no close, tint, pause or time bar; save-failure prompt is a pad overlay with no scrim; shortcut-take is an OS window.
- **Where / Risk:** `PadWindow.Layout/.cs/.Keys`, `SettingsWindow`. Riskiest: pad-chrome speed and the toast/Ctrl+Z undo link. No show/hide construction added.
- **Source:** own scout; detail and Lab match table (23 rows): `.coord/reports/A40g-status-feedback-findings.md`.

## Plan
- **After:** `UI/Controls/Status/`: `Badge` (+Attach), `UiProgressBar`, `ProgressRing`, `ProgressTone`; `Theme/`: `BadgeColor`, `BadgePaint`, `Oklch`, `BadgeTokens`, `ProgressPaint`, `DialogTokens`, `ToastTokens`; `UI/Controls/Dialogs/`: `Dialog`, `DialogSpec`, `DialogResult`, `Toast`, `ToastSpec`, `ToastKind`, `ToastHandle`. Callers: the pad saved label stays as it is (user, 2026-12-01); `PadWindow.Toast/HideToast` call the library toast; save-failure prompt uses `Dialog` (lab look, user 2026-12-01). Shortcut-take OS window stays (follow-up). Old `_toast` and prompt card code deleted.
- **Must not change:** show/hide path, save timing and label text, undo behavior, dev/slot/mode chips, search, Settings pages.
- **Lab match:** table in the findings report; Check re-runs it.
- **Test plan:** `SelfTest/Controls.Status.cs`, `Controls.Dialogs.cs` (each <= 400 lines, via `Contracts.cs`): every spec builds; count caps 99+ and hides at 0; badge colors 4.5:1 and 3:1 over 8 palettes x accents; Warning maps to Alert; progress ease, tone fade and spinner run with Reduce motion on; dialog Esc, Tab trap, Enter, scrim no-dismiss, focus return; toast pause, Esc, Closable, persistent keeps X, time bar only with action; no duration literal in `Controls/`; contract rows plus `-Write`; preview page gains the family. Speed: `tools/speed-baseline.ps1` before (at branch cut) and after Build, three sessions, inside A39b tolerance.
- **Hand test:** toasts (copy, timer start, settings reset with Undo and Ctrl+Z, Reduce motion); force a save failure (Retry, Quit anyway, Esc); light and dark.
- **Gates:** build 0 warnings; `--selftest`; `tools/gate.ps1 -Task A40g-status-feedback -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` (Survival reasons under Check); Codex review; contract `-Write`.
- **Codex split (small runs, one writer; Claude runs gate and hash):** 1 tokens, colors, Badge, progress; 2 Dialog and Toast; 3 migrate pad (toast, save prompt), delete old; 4 selftests, contract, preview, report.
- **Needs from you:** Nothing (approved); hand test later.

## Files
- `.coord/reports/A40g-status-feedback-b1.md`
- `.coord/reports/A40g-status-feedback-b1b.md`
- `.coord/reports/A40g-status-feedback-b2.md`
- `.coord/reports/A40g-status-feedback-b3a.md`
- `.coord/reports/A40g-status-feedback-b3b.md`
- `.coord/reports/A40g-status-feedback-findings.md`
- `.coord/reports/A40g-status-feedback-r2.md`
- `.coord/reports/A40g-status-feedback-r2.review.md`
- `.coord/reports/A40g-status-feedback.md`
- `.coord/reports/A40g-status-feedback.review.md`
- `.coord/tasks/A40g-status-feedback-b1.md`
- `.coord/tasks/A40g-status-feedback-b1b.md`
- `.coord/tasks/A40g-status-feedback-b2.md`
- `.coord/tasks/A40g-status-feedback-b3a.md`
- `.coord/tasks/A40g-status-feedback-b3b.md`
- `.coord/tasks/A40g-status-feedback-b4.md`
- `.coord/tasks/A40g-status-feedback-r2-review.md`
- `.coord/tasks/A40g-status-feedback-r2.md`
- `.coord/tasks/A40g-status-feedback-review.md`
- `.coord/tasks/A40g-status-feedback.md`
- `docs/design-contract.md`
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/Motion/TimingTokens.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs`
- `product/AntiNotepad/SelfTest/Controls.Status.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/UI.SaveFailure.cs`
- `product/AntiNotepad/Theme/BadgeColor.cs`
- `product/AntiNotepad/Theme/BadgePaint.cs`
- `product/AntiNotepad/Theme/BadgeTokens.cs`
- `product/AntiNotepad/Theme/ChromeTokens.cs`
- `product/AntiNotepad/Theme/DialogTokens.cs`
- `product/AntiNotepad/Theme/Oklch.cs`
- `product/AntiNotepad/Theme/ProgressPaint.cs`
- `product/AntiNotepad/Theme/ToastTokens.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Dialog.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogHandle.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogResult.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/DialogSpec.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastHandle.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastKind.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/ToastSpec.cs`
- `product/AntiNotepad/UI/Controls/Status/Badge.cs`
- `product/AntiNotepad/UI/Controls/Status/BadgeSpec.cs`
- `product/AntiNotepad/UI/Controls/Status/ProgressRing.cs`
- `product/AntiNotepad/UI/Controls/Status/ProgressSpec.cs`
- `product/AntiNotepad/UI/Controls/Status/UiProgressBar.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Keys.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `tools/size-exceptions.tsv`

## Contracts
New rows: badge count caps at 99+; Warning toast uses Alert; progress keeps motion under Reduce motion; dialog Esc dismisses and scrim does not; Closable toast shows X, persistent always does; no duration literal in `Controls/`.

## Approve
User, 2026-12-01: toast and save prompt take the new lab look; saved label stays as it is; shortcut-take dialog left out. "Leave it, Approve". Branch and worktree already exist, so `tools/approve.ps1` was not run.

## For Codex
(Filled per run after Approve; terra for runs 1-2 and 4, worker for 3.)

## Check
Verdict: accepted
- **Verdict detail:** accepted by Sol review round 2 (round 1: rework, 3 findings, all fixed in r2; mutation-proved).
- **Gate:** build 0 warnings; selftest 96 rows (94 pass, 1 manual, 1 deferred); seam, tokens, contract, format, size pass. Survival FAIL: lists lines earlier A40 children replaced (T24-survival-exceptions); scope warning expected (LooseScope).
- **Bounds:** request, plan and done match. Saved label and shortcut-take dialog untouched; toast and save prompt on the lab look.
- **Misses:** b1 selftest hang (check rows must sit last in Contracts.cs); Codex pastes dense lab style and cannot run `dotnet format`.
- **Speed (user OK 2026-12-02):** 3 sessions median 28.9, 29.5, 29.9 ms; p95 36.8, 52.9 (one outlier), 39.3. Machine runs slower today (A40f 28.3). Same-time A/B on Blue/Red: umbrella base 29.2 (p95 41.9) vs this branch 30.5 (p95 36.2), +1.3 ms, inside the 3 ms tolerance. Not focused: 0.
## Hand test
Toasts (copy, timer start, settings reset with Undo and Ctrl+Z, Reduce motion); force a save failure (Retry, Quit anyway, Esc, click outside does nothing); light and dark. Saved label and shortcut dialog unchanged.
User, 2026-12-02: "it passed ... i see the new copy, its good!" (first looked at the Red base copy by mistake, then the Blue build of this item).