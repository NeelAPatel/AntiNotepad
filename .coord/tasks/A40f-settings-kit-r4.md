# A40f-settings-kit-r4: animate only what changes, color cross-fade, stack/slots toggle

Rework round of `A40f-settings-kit` (`docs/loop.md`). Read the card `.coord/tasks/A40f-settings-kit.md`, `AGENTS.md`, `.claude/rules/coding.md`, the r2 and r3 briefs and reports (`.coord/tasks/A40f-settings-kit-r2.md`, `-r3.md`, `.coord/reports/A40f-settings-kit-r2.md`, `-r3.md`). Round 4 is approved by the user (2026-12-01).

Tier: Medium (same as card)
Role: worker, because it crosses the Settings rebuild paths and the pad bar
Branch checked out: never switch, merge or commit; no STATUS or card edits. Offline; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check` and delete it after; `--selftest` 5 minute limit; never launch AntiNotepad; Avalonia checks only via `SelfTest/Contracts.cs`. Another Codex run writes only `tools/playground/a40f-icons-lab.html` at the same time: do not touch that file. Aim to finish in 30 minutes; write the report as soon as `--selftest` is green, then run the gate once.

## Why this round (user hand test of r3, 2026-12-01)
1. "not a fan of how the entire section of Background and optionally Tint both disappear and reload in. the icon and the word background exist in both scenarios, so why does it need to disappear and come back? Same with the acrylic/Mica/Solid options. Should be more of a animate-what-changes/moves instead of everything."
2. "Accent color swap doesnt animate the color transition."
3. Scope add: "Default should be Stack of Notes --> Slotted/Pinned notes should be the additional secondary layer. Change it to a toggle button like Pin window where switching to Slot notes is toggle on. Tool tip should be Show Slotted Notes and Back to Stack."

## Do
### A. Persistent rows, animate only what changes (Settings page rebuilds)
- Hypothesis to prove or refute with a selftest first: `LayoutMorph` keys rows by `Tag`, and the Background row's tag (or its description, "Restart ... to save about 80 MB") changes when Material changes, so the row counts as new and is faded in from opacity 0; and/or the Solid change takes the `AfterSet` restyle path (palette differs) that replays the page transition. Find the real cause(s).
- Required behavior, same-page rebuild from a choice (`Set(..., rows: true)` and the restyle path alike):
  - A row present before and after (same key: use the stable title or key, never the description or hint text) never fades or blinks. Its icon, title, tiles and controls stay put. Only what changed inside it changes: tile ring and label (already done), description or value text (cross-fade 83 ms, no jump), toggle and chip states.
  - A row that appears or disappears (Tint) fades and grows or shrinks its height (the r2 morph), and the controls below slide with it.
  - No page transition (rise and fade) and no opacity-0 seeding on rebuilds that keep the same page; first show, page change and search stay as they are.
  - Applies on every page and every card (Background, Backing, Caret, Open at, palette chips, accent dots, anything that shows or hides rows).
- Instant under `Anim.Reduced`.

### B. Color cross-fade when the look changes
- When a setting recolors the Settings window (accent, light or dark palette, material, chrome size restyle), cross-fade old to new: take a snapshot (`RenderTargetBitmap`) of the window content before the rebuild, show it as a non-hit-testable overlay above the rebuilt content, fade its opacity 1 to 0 with `MotionTokens` (the hover or page fade token, no new literal), then remove it. Instant (no overlay) under `Anim.Reduced`. Never taken on show or hide of the window, and not when the look does not change. Put it in `UI/Motion/` as a pure helper (`LookFade`), no Model or SettingsWindow references.
- Scope: the Settings window only. The pad's own recolor is out of scope.

### C. Stack / slots toggle (pad top bar)
- `UI/PadWindow.Bar.cs` (`BuildSwapButton`, `UpdateSwapButton`): the button becomes a toggle like the Pin button (`Toggled`, accent color when on). Stack of notes is the default (off). On = slotted notes view (`Data.ViewSlot != 0`). The icon no longer swaps between two glyphs: one icon (keep the current `Icons.Grid` glyph for now, exposed as one named property `Icons.Slots`, so the user's later icon pick is a one-line change; keep `Icons.Stack` defined if still used elsewhere).
- Tooltip and accessible name: off = `Show slotted notes`; on = `Back to stack`; keep the existing shortcut label and the ` in the left pane` suffix when split view is on. Exact capitalization as quoted.
- Update every selftest and string that expected `Show slots` or `Show stack`; keep the behavior of the swap itself (`SwapView`, `SwapTarget`) unchanged. Update `docs/` text that names the old tooltips (grep).

## Must not change
Settings values, search, expander and chevron animation, page transition on page change, show/hide path (no new construction at show), r2 and r3 behavior that passes.

## Files
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`, `product/AntiNotepad/UI/Motion/LookFade.cs` (new)
- `product/AntiNotepad/UI/Controls/Settings/*.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`, `UI/SettingsWindow.cs`, `UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`, and `UI/PadWindow*.cs` only where the swap button is referenced
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`, `product/AntiNotepad/Motion/MotionTokens.cs`
- `product/AntiNotepad/SelfTest/*.cs` (Controls.Settings*, Contracts, Icons, Design last)
- `docs/design-contract.md`, `tools/design-exceptions.tsv`, `tools/size-exceptions.tsv`

## Done means
- Selftests through the real window path: (A) Background row keeps opacity 1 and position across Acrylic to Solid and back while Tint fades and the card height morphs, and description text cross-fades; same for Backing and one palette change; (B) a recolor leaves an overlay that fades out and is removed, none under Reduce motion, none on first show; (C) toggle off shows `Show slotted notes`, on shows `Back to stack`, toggled state matches `ViewSlot`, no `Show slots` or `Show stack` left. Contract rows plus `tools/check-design-contract.ps1 -Write`.
- Build 0 warnings; `SELFTEST PASS` (DesignHash last); gate once: `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r4 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as on the card).
- Report `.coord/reports/A40f-settings-kit-r4.md`: Change list, Behavior changes, Plan deviations, root cause of A, Not verified (hand test per item).
