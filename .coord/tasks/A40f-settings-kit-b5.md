# A40f-settings-kit-b5: icon remap to Fluent Regular 20 px, Filled pin

Run 5 of 6 for card `.coord/tasks/A40f-settings-kit.md` (read it, findings report, `AGENTS.md`, `.claude/rules/coding.md`). Decision 16: one icon set, Fluent UI System Icons Regular, 20 px, no Segoe. The lab registry is the source: `.coord/scratch/a40f-lab/Icons.cs` (the 20 pad-chrome icons `Delete` to `Paste` are Fluent there; copy those codes and glyph names exactly; do not guess).

Role: terra, because it is one registry plus the font-ownership selftest. Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Never launch AntiNotepad; offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check`; `--selftest` with a 5 minute limit; delete the folder (if the delete is refused, say so; do not leave log files in `build/`).

## Build
1. `Icons.cs`: the 20 Segoe icons (`Delete`, `NewNote`, `Back`, `Forward`, `Search`, `Split`, `KeepOnTop`, `KeepOnTopFilled`, `Settings`, `Hide`, `List`, `Grid`, `Stack`, `Close`, `Undo`, `Redo`, `SelectAll`, `Cut`, `Copy`, `Paste`) become Fluent Regular with the lab's codes and glyph names. `KeepOnTopFilled` becomes the Filled font: add `IconFont.FluentFilled`, a `FluentFilledFamily` (`{AppInfo.ResourceUri}Assets/Fonts#FluentSystemIcons-Filled`; the file is already bundled and registered in the csproj), code `0xF60B`, glyph name `ic_fluent_pin_20_filled`. Remove `IconFont.Segoe`, `SegoeFamily` and the `Segoe(...)` helper; update `FontFamily(IconFont)`.
2. Everything that draws an icon already goes through `GlyphIcon` at the 20 px size from `Typography.IconBody`/`IconLarge` etc.; check every place that sizes a Segoe icon differently (grep `Typography.Icon`, `GlyphIcon(`) and keep them at 20 px 1:1 (the lab rule). Visible pad chrome sizes (`ButtonTokens.Box`, icon 20 px) must not change.
3. `SelfTest/Icons.cs`: the glyph-name check must cover the Filled font too (it reads the font's glyph names; load the Filled font the same way as Regular) and assert no icon uses a non-bundled font; add a check that `Icons.All` has no Segoe left and `KeepOnTopFilled` resolves in the Filled font. Fix any other selftest naming `IconFont.Segoe`.
4. Update `docs/design-contract.md` icon rule to decision 16 (one set, 20 px 1:1, Fluent Regular, pin filled from the Filled font) and its Focus rule only if it still says a 2 px ring for fields (decision 13: Fluent bottom line); run `pwsh tools/check-design-contract.ps1 -Write` only if the script works offline, else report that.
5. Do not touch `SettingsWindow*.cs`, `UI/Controls/Settings`, `Kit.cs`.

## Done means
Build 0 warnings; `--selftest` ends `SELFTEST PASS` except the design-dump hash line (report its new value); prove the new icon check fails when a code is wrong; report `.coord/reports/A40f-settings-kit-b5.md` with a table `icon | old Segoe code | new Fluent code | glyph name` for the 20 icons.
