# A40-ui-library: umbrella round report

Written by the umbrella manager on 2026-12-03. The umbrella's own code all came from its children. Each child has its own card, report and Codex review on this branch. This report is the roll-up.

## Change list
| Child | Merge | What landed |
|---|---|---|
| A40b-timing-tokens | 18e9b624 | `Motion/TimingTokens.cs`: one source for durations; hover constant; Motion layer rule |
| A40c-button-tip | 37505269 | `UI/Controls/Buttons` (UiButton, spec, style, paint), `UI/Controls/Tooltips/Tip.cs`, `GlyphIcon`; locked Filled colours |
| A40d-toggles-inputs | d7be9cf1 | `UI/Controls/Toggles` (toggle, segmented, chips), `UI/Controls/Inputs` (text, number, slider, field chrome) |
| A40e-lists-menus | 9fa8bed5 | `UI/Controls/Lists` (choice field, rows, highlight, styles), `UI/Controls/Menus` (spec, style, skin flyout) |
| A40f-settings-kit | 470a9fc0 | `UI/Controls/Settings` (group, expander, item, sidebar, tile, header, columns), `UI/Controls/Navigation/TabBar`, `UI/SettingsEntry.cs`, `UI/Motion` (LayoutMorph, LookFade, PageTransition), Fluent icons |
| A40g-status-feedback | d5a50b97 | `UI/Controls/Status` (badge, progress bar and ring), `UI/Controls/Dialogs` (dialog, toast) |
| A40h-retire-kit | 1d0d0465 | `UI/Kit.cs` deleted; `SettingsParts.cs` renamed to `SettingsWindow.Parts.cs`; `UI/WindowMaterial.cs`; AGENTS.md, coding.md, architecture.md |
| A40i-final-lab-check | (no code) | Side-by-side lab check; found A40j and A40k |
| A40j-hover-exit-fade | 6c00ca63 | `Program.cs`: the crash hook moves to after Avalonia setup (all animations were running at 5-9 fps) |
| A40k-settings-rail-align | 36c90c7f | The Settings rail search box and preview button share the sidebar item edges |
| A40l-motion-teardown | 9160bd47 | Tweens cancel when their control or window goes; the Settings close guard; the LookFade bitmap is disposed on a throw; dead Kit leftovers removed |

The diff against dev also carries A39a-chrome-button (478b1a58) and A39b-speed-baseline-arch-doc (c9d3f4c5). This branch was cut from the A39 umbrella tip with Master 8's approval on 2026-11-28.

## Behavior changes
- Every control in pads, menus and Settings now comes from `UI/Controls`. Visible results follow the approved Control Lab. Each child's hand test was a side-by-side with the lab.
- Hover fades out on pointer leave instead of snapping off. Animations run at full frame rate (A40j); the installed copy has had the slow animations since at least 2026-10-23.
- Settings is rebuilt on the library: cards, expanders, sidebar, tiles, row morph, look crossfade and page rise.
- Dialog and toast replace the ad-hoc save-failure and undo surfaces.
- There are 104 selftest contract rows: 102 pass, 1 manual (`window-style-bits`), 1 deferred (`icon-font-glyph-names`, which passes once assets load).

## Plan deviations
- Children A40i to A40l were added after the structure plan: a final lab check and the three fixes it and the test sweep found. Each was approved by the user in its own chat.
- A40l narrowed the stale-focus guard to the closed-window case only. The swatch morph tests prove that an older callback must act on the newest page. The reason is on the A40l card.
- No skin record was added, and palette swaps only, as planned.

## Out-of-scope files
None beyond the children's own Files lists. A39a and A39b came in from the cut point, as noted above.

## Tests
- Gate at 9160bd47: PASS (build, selftest, seam, tokens, contract, format).
- Every product commit builds and passes selftest alone: 23 commits passed on 2026-12-03, and A40l's 3 commits passed at its preflight.
- Codex Sol test sweep: `.coord/reports/A40-ui-library-testsweep.md`. Its P2 and P3 findings were fixed in A40l.
