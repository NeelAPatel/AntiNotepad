# A40f-settings-kit-r3

## Change list

- Extended `LayoutMorph` to reseed and animate the current page's cards by stable card position when a restyle replaces the prepared card instances before the post-layout callback.
- Included logical controls when finding focus targets, so accent buttons remain eligible for focus restoration alongside visual-tree controls.
- Kept accent dots on the shared selection fade helper and updated the design snapshot hash after the final UI changes.
- Regenerated the design contract tables.

## Behavior changes

- Caret, background material, Open at, palette-chip, and accent-dot selections retain their previous state through the Settings rebuild and fade to the new selection. Palette-chip picture colors stay fixed while the ring and label fade.
- Background card height shrinks when Solid hides Tint and grows when Acrylic restores it.
- Accent-dot focus restoration now searches the logical and visual control trees.

## Plan deviations

- Added a positional fallback in `LayoutMorph.Start`: palette restyles can replace a card after its state is seeded but before the post-layout callback runs. The callback now reseeds the replacement card using the captured card position.
- Expanded focus-target discovery to the logical tree because accent choices are present there even when omitted from the visual-descendant list.
- Moved the palette-chip radius into `SettingsTokens` after the gate found a design-token violation, and updated the size allowance for `SettingsWindow` and the one-line shrink in `SelfTest/UI.cs`.
- The known control-source and reflection-parameter failures did not reproduce in the fresh selftest run, so no changes were made for them.

## Per-site check

| Site | Run 1 / fresh baseline failed? | Cause | Fix |
| --- | --- | --- | --- |
| Caret | No / no | None observed; the same-page row rebuild carried the selected tile state. | No site-specific fix; retained the shared `SettingsTile` fade. |
| Background | No / no | None observed; both height directions and the selection fade passed the fresh baseline. | No site-specific fix; retained the shared restyle capture. |
| Open at | No / no | None observed; the same-page row rebuild carried selection and focus. | No site-specific fix; retained the shared `SettingsTile` fade. |
| Palette chips | No / yes | Fresh baseline prepared one set of cards, then the post-layout callback saw replacement cards and skipped their selection animations. | Rebind captured state to current cards by position, then animate their rings and labels without changing chip pictures. |
| Accent dots | Yes / yes | The post-layout callback skipped replacement cards; focus discovery also missed the accent button when it appeared only in the logical tree. | Rebind and fade the current card's accent state; include logical controls in focus-target discovery. |

The fresh selftest also passed `settings-control-sources`, `settings-labels-reset-search`, and `bar-reveal-cancel`; their reported failures did not reproduce.

## Not verified

- Windows hand test in the dev copy: change Caret between Bar and Block; check the ring and label fade and restored focus.
- Windows hand test in the dev copy: switch Acrylic/Mica/Solid; check both selection fades and the Tint card shrinking and growing.
- Windows hand test in the dev copy: change Open at among the five screen choices; check selection fade and restored focus.
- Windows hand test in the dev copy: choose light and dark palette chips; check ring and label fade while the chip pictures remain unchanged.
- Windows hand test in the dev copy: choose an accent dot; check the ring fade and restored focus.
- Reduced-motion behavior and the real-time animation pacing were verified by offline selftests only; no app was launched.

## Gate

The requested gate was run once with the specified arguments. It reported `GATE: FAIL`:

- **Pass:** Build (0 warnings), selftest, seam, format, and loop-lint.
- **Warn:** offline NuGet audit disabled; scope listed 23 changed files outside the rework file lists; size reported `SettingsWindow.cs` growing from 1033 to 1201 lines.
- **Survival:** expected inherited losses from A40c button/tooltip/icon builder lines, A40d Settings popup/child/tag builder lines, and A40e menu glyph sizing. The Survival output listed 35 added lines absent from the recorded ancestor patches, matching the card's intentional-replacement reasons.
- **Also found:** a palette-chip radius token violation and stale size allowances. After the gate, the radius moved to `SettingsTokens.PaletteChipRadius`; `tools/check-design-tokens.ps1` passed. The size allowances were corrected and `tools/check-design-contract.ps1 -Write` regenerated the tables; the follow-up contract check passed. A final offline build completed with 0 warnings and selftest returned `SELFTEST PASS`.

The gate was not rerun, in keeping with the single-run instruction.

The gate kept `build/A40f-settings-kit-check` because of its failure. I verified that directory resolves inside this worktree, but the environment policy rejected the requested recursive `Remove-Item`; the build folder remains.
