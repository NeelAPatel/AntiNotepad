# A40g-status-feedback-b2 report

## 1 Summary

Dialog and Toast library controls, preview examples, tokens, icons and initial capability checks were added. The build and selftest pass, but this run is **not complete**: the requested deterministic scrim, open-scale, toast Escape and hover-pause checks are not yet present, and the contrast sweep checks calculated colors rather than the rendered action ink. The controls have not been hand tested.

## 2 Change list

- Added `Theme/DialogTokens.cs`, `ToastTokens.cs`, toast timing tokens, dialog and toast specs, controls and handle.
- Added the four Fluent severity icons to `Icons.cs`, the preview section, and two contract rows backed by `Controls.Dialogs.cs`.
- Toast replacement also removes a pill already fading out, and a stale handle cannot dismiss its replacement.

## 3 Lab-match table

References are source inspection, not hand-test evidence. Product paths are under `product/AntiNotepad/`.

| Findings row | Lab | Product | Assessment |
|---|---|---|---|
| Dialog card | `.coord/scratch/a40g-lab/Dialog.cs:24` | `UI/Controls/Dialogs/Dialog.cs:20`, `Theme/DialogTokens.cs:7` | Card geometry and shadow ported. |
| Dialog scrim | `.coord/scratch/a40g-lab/Dialog.cs:43` | `UI/Controls/Dialogs/Dialog.cs:74` | Alpha and conditional dismissal ported; click behavior needs a deterministic check. |
| Dialog text and buttons | `.coord/scratch/a40g-lab/Dialog.cs:25` | `UI/Controls/Dialogs/Dialog.cs:22` | Shared buttons and error accent used. |
| Dialog motion | `.coord/scratch/a40g-lab/Dialog.cs:50` | `UI/Controls/Dialogs/Dialog.cs:88`, `:129` | Open and close paths ported; reduced-motion scale needs a deterministic check. |
| Dialog keys | `.coord/scratch/a40g-lab/Dialog.cs:53` | `UI/Controls/Dialogs/Dialog.cs:96` | Escape, Tab and Enter paths ported; results distinguish dismissal. |
| Toast pill | `.coord/scratch/a40g-lab/Toast.cs:39` | `UI/Controls/Dialogs/Toast.cs:49` | Pill geometry and requested product shadow tokens used. |
| Toast tint | `.coord/scratch/a40g-lab/Toast.cs:20` | `UI/Controls/Dialogs/Toast.cs:37`, `:52` | Severity tint and Warning mapping ported. |
| Toast parts | `.coord/scratch/a40g-lab/Toast.cs:26` | `UI/Controls/Dialogs/Toast.cs:72`, `:245` | Dividers, action, close, wash and focus ring ported. |
| Toast time bar | `.coord/scratch/a40g-lab/Toast.cs:54` | `UI/Controls/Dialogs/Toast.cs:103`, `:115` | Conditional bar and ticker ported. |
| Toast timing | `.coord/scratch/a40g-lab/Toast.cs:65` | `UI/Controls/Dialogs/Toast.cs:130`, `:155` | Timing, pause, Escape and live setting ported; pause and Escape need deterministic checks. |
| Disabled, focus, hit box | `.coord/scratch/a40g-lab/Toast.cs:26`, `Dialog.cs:19` | `UI/Controls/Dialogs/Toast.cs:245`, `Dialog.cs:144` | Uses shared button host and dialog buttons; interactive states need hand testing. |

## 4 Out-of-scope files

No PadWindow, SettingsWindow, task card, STATUS or Git metadata edits. The pre-existing untracked `.coord/tasks/A40g-status-feedback-b2.md` was left alone.

## 5 Deviations and remaining work

- Text and action ink use `Contrast.EnsureOn(p.Canvas, tintedBackground, Contrast.Text)` to meet the requested contrast sweep; the lab uses `p.Canvas` directly. Toast shadow uses `ChromeTokens` alphas as expressly requested, while the lab uses 70/150.
- Selftest coverage is incomplete: add pointer scrim tests for both values of `ScrimDismiss`, a frame-driven open-scale test for both motion settings, a top-level Escape test for Toast, deterministic hover/focus timer pause, and checks of actual rendered action ink and exact tint. Confirm Tab trap and focus return in the dev slot.
- Both contract rows currently share one check; failures can therefore appear under both rows. The contracts and design dump have not been written with the manager's `-Write` workflow.
- No app or installed copy was launched. Visual and interactive lab parity is not verified.

## 6 Checks run

- Offline `dotnet build ... --no-restore -o build/A40g-status-feedback-check`: 0 warnings, 0 errors.
- Offline `--selftest`, five-minute limit: `SELFTEST PASS`; contracts 96 rows, 94 pass, 1 manual, 1 deferred; design dump `fac62b50946d8c2a1e4dc078c47d870e35b20ebc6b0b65700f02106ed4938015`. The first run revealed UI layering violations; these were fixed and the passing run was repeated.
- `pwsh tools/check-design-tokens.ps1`: `TOKENS PASS`.
- Inverted the Warning-to-Alert assertion: selftest failed with `warning uses alert`; restored the assertion, rebuilt and reran selftest successfully.
- No `dotnet format` was run.
