# A40g-status-feedback: findings and lab match table

Own scout by the item chat (sources: `PadWindow.Layout.cs`, `PadWindow.cs`, `SettingsWindow.cs` shortcut dialog, `ChromeTokens`, `TimingTokens`; lab `Proposed/Badge.cs`, `BadgePaint.cs`, `Progress.cs`, `Dialog.cs`, `Toast.cs` at out101; principles BADGE-PROGRESS and DIALOG-TOAST; audit rows). Lab build wins over principles text unless the user says otherwise.

## Now (product)
| Area | What it does today | Where |
|---|---|---|
| Saved label | Plain muted 12 px `TextBlock` in the meta strip; text swap slides 83 out / 167 in; refresh timer; "Saved just now / 5s / 3m / HH:mm" | `PadWindow.Layout.cs:344-425` |
| Chips | `Chip()` builds slot, mode and DEV chips by hand (`ChromeTokens.Badge*`, fill .15 / .11 alpha); DEV chip morphs width on hover | `PadWindow.Layout.cs:434-503` |
| Toast | One `Border` (`_toast`) in the pad, inverse pill, text plus optional underlined action; fade and rise; timer 1300 / 2400 / 7000; no close button, no severity, no pause on hover, no time bar; Ctrl+Z runs the toast action | `PadWindow.Layout.cs:738-792`, `Keys.cs:38,74` |
| Dialogs | Save-failure card is a pad overlay (radius 12, no scrim, backdrop click closes, Esc ignored, Tab swaps two buttons). Shortcut-take is a separate OS `Window` with `TextButton`s | `PadWindow.Layout.cs:794-860`, `SettingsWindow.cs:945-975` |
| Progress, ring, badge control | Do not exist. No caller anywhere | grep |
| Warning toast | No severity toasts exist today; Warning = Alert yellow only matters for the new control | n/a |

## Callers after
- Saved label: Label badge (decision at Approve). DEV, slot and mode chips stay (their colors are slot/palette roles, not `BadgeColor`); follow-up.
- Toast: `PadWindow.Toast/HideToast` become thin calls to the library `Toast`; `ISettingsHost.Toast` unchanged. Ctrl+Z undo keeps working through a returned handle.
- Dialog: save-failure prompt moves to `Dialog`. The shortcut-take OS window moves to an in-window `Dialog` over the Settings root grid.
- Badge, ProgressBar, ProgressRing: library plus preview page and selftests; no product caller yet.

## Lab match table (Check re-runs each row from the lab file)
| Constant | Lab value (file) | Product after |
|---|---|---|
| Badge Dot | 8 px circle, `Mark` color | same |
| Badge Count | 16 high, min 16, pad `Space.Xs`, radius 8, "99+" cap, digit nudge up .5 and right .5 | same |
| Badge Label | 20 high, pad `Space.S-2`, radius `Shape.Control`, Caption Strong | same |
| Badge Count motion | scale in 167 `Win11Enter`; pop 1 to 1.2 to 1 in 167 (none under Reduce motion); scale away 83 `Win11Exit` | same |
| Badge Attach | top-right, margin -`Space.Xs`, never takes clicks | same |
| BadgeColor, BadgePaint | 10 colors, fixed OKLCH hue/chroma, Solid and Translucent (soft 18% light / 24% dark, signals 26 to 32%), 4.5:1 text, 3:1 marks, dark Error chroma .16 | same, pure math in `Theme/`; selftest sweeps 8 palettes x accents |
| ProgressBar | 4 px, radius 2, track ink alpha .14 light / .20 dark, fill eases 167 `Win11Enter`, tone fade 167, indeterminate 40% segment, 1.6 s cycle, ease in-out | same; **keeps motion under Reduce motion** (user 2026-11-29) |
| ProgressRing | 24 px, stroke 3, round caps, arc eases 167, tone fade 167 (L15), indeterminate .3 arc, 1100 ms per turn | same; keeps motion |
| ProgressTone | Active = `AccentMark`, Paused = Alert, Error = Error, Complete = Success | same |
| Dialog card | min 280, max 420, pad `Space.Xl`, radius `Shape.Dialog` 12, 1 px `Faint` border, shadow blur and offset x2, alpha 70 / 150 | same |
| Dialog scrim | ink .32 light / .55 dark; backdrop click does nothing unless `ScrimDismiss` | same |
| Dialog text and buttons | title `DialogTitle` Strong, body `Body`, detail `Caption` muted; buttons 8 apart, top margin 16, primary last; Danger uses Error color | same |
| Dialog motion | open 167 `Win11Enter`, .97 to 1 scale (none under Reduce motion), close 83 `Win11Exit` | same |
| Dialog keys | Esc cancels, Tab traps, Enter = default, focus on primary with no ring until a key, focus returns, one at a time | same; result is Primary / Secondary / Dismissed so save-failure Esc keeps the pad open |
| Toast pill | radius `Shape.Card` 8, min height 40, shadow `PillShadow*`, text Caption max 300, pad 12 x 8 | same |
| Toast tint | inverse pill; severity blends 16%; icon 20 px; Warning = `BadgePaint.Mark(Alert)`; Info icon `Link` | same |
| Toast parts | 1 px dividers ink .24; action and close cells min 40 wide, 83 ms wash, ring on Tab; Closable default true; persistent always keeps X | same |
| Toast time bar | 3 px accent bar, 8 px inset, only with an action and not persistent, 16 ms ticks, off under Reduce motion | same |
| Toast timing | `TimingTokens` 1300 / 2400 / 7000; fade `OverlayIn`/`OverlayOut`, rise `OverlayRise`; hover or Tab focus pauses; Esc closes; Assertive live setting for Warning and Error | same |
| Disabled, focus, hit box | decision 32 (50% whole control, 160 ms), ring only after Tab (83 ms); inner buttons are `UiButton`, size from chrome setting | same |
| Saved label | Label badge, Gray Translucent (proposed); text swap motion kept; non-interactive | Plan |

## Lab differences (lab build wins)
- Principles say indeterminate progress stops under Reduce motion; decision 32 reverses it. Build keeps motion.
- Lab toast replaces per host with no handle; the pad needs a dismiss handle for Ctrl+Z undo (small addition).

## Risks
- Saved label and toast are pad-chrome: speed baseline before and after; no control built in show/hide; toast pill built on first use.
- Save-failure prompt: backdrop click no longer closes it, Esc now dismisses. Hand test.
- Follow-ups not taken here (unproven, no repro): tween cancel on window close, focus generation guard, LookFade dispose.