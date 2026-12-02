# A40h-retire-kit: retire Kit.cs and SettingsParts.cs

Tier: Low (proposed) · mechanical move and delete, no visible change
State: approved
Branch: `refactor/A40h-retire-kit` in `.claude/worktrees/refactor/A40h-retire-kit` (off `refactor/A40-ui-library`; merges back `--no-ff`)
Overrides: none
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Request
A40 manager: delete old Kit and SettingsParts once nothing references them; move the still-used scrollbar/input styles to `Styles/LibraryStyles`; regenerate contract and docs; no `UI/Kit` left in docs or layer rules.

## Findings
- **Kit.cs (80 lines) is not dead.** Live: `Kit.Text` (~25 sites: HotkeyRecorder, MotionPreview, PadWindow.Layout, SearchOverlay, SettingsWindow), `Kit.IconButton` (SearchOverlay x3, SettingsWindow, selftests), `Kit.Plain` (SettingsParts x2, selftests), `Kit.Material` (PadWindow, SettingsWindow), `Kit.InputStyles` (PadWindow, SettingsWindow), `Kit.Ago` (SearchOverlay).
- **No scrollbar style remains.** The Opacity .5 style is already gone; `InputStyles` holds only the TextBox focus fix (pad only) and the transparent plain/ui-button template fills. No `Styles/LibraryStyles` exists yet.
- **SettingsParts.cs is not a Kit class.** It is 361 lines of `partial class SettingsWindow` (page Heading/Group, Choices, Dropdown, Tile, palette chips, drawn pictures). All live. Deleting it is not possible; it is A39c's split to do (A39c is paused until A40 lands).
- **No legacy stubs** found by grep (`legacy`/`Legacy`: only the `legacyFields` flag).
- **Other references:** `docs/architecture.md:14` (`Kit`); `tools/design-exceptions.tsv` lines 15-17 and the same rows in `docs/design-contract.md:584-586` (SettingsParts); `tools/check-design-tokens.ps1:18` (`Kit.Text` pattern); selftests `Bar.cs`, `Controls.Buttons.cs` (also reads `Kit.cs` source, line 195), `Controls.ChromeBox.cs`, `Controls.Settings.Window.cs` (137, 141), `UI.cs`. No `size-exceptions.tsv` lines for either file. Playground HTML comments mention Kit: historical, left alone.
- **Pad-chrome files touched:** `PadWindow.cs`, `PadWindow.Layout.cs` (call sites only: Text, Material, InputStyles). No construction added to show/hide.

## Plan
- **After:** `UiText.Create` (UI/Controls/Text), `UiButton.Icon(...)` and `UiButton.Plain(...)` factories (callers pass a spec, no wrapper), `WindowMaterial.Levels` (UI), `Ago` private in SearchOverlay, `Styles/LibraryStyles.Apply` (UI/Controls/Styles) holding the old InputStyles body, tidied. `Kit.cs` deleted.
- **SettingsParts.cs:** `git mv` to `SettingsWindow.Parts.cs` (name matches its content; A39c splits it later). Exception rows and contract rows renamed with it.
- **Docs:** `architecture.md`, contract regenerated (`-Write`), `coding.md` additions the structure report assigns to A40h (stock templates, spec convention, satellite enums) if not yet there.
- **Must not change:** anything visible, show/hide path, Settings pages.
- **Optional follow-ups:** both left on the board: shortcut-take dialog (not tiny, input handling); DEV/slot/mode chips onto Badge (pad chrome, needs baseline).
- **Commits (each builds + selftest; Codex cannot commit, Claude commits after each run):** 1 UiText, button factories, all callers and selftests (run b1); 2 Material, Ago, LibraryStyles, delete Kit.cs and its source pins (run b2); 3 SettingsParts rename, exceptions, contract `-Write`, docs including the AGENTS.md layout line (run b3).
- **Codex split:** three runs b1 to b3 (round cards `A40h-retire-kit-b1.md` to `-b3.md`), role terra. Claude runs gate and DesignHash.
- **Speed:** pad-chrome files touched at call sites only; baseline before and after with `tools/speed-baseline.ps1`, three sessions.
- **Test plan:** grep proves zero `Kit.`/`UI.Kit` references; build 0 warnings; `--selftest`; gate `-Task A40h-retire-kit -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` (Survival reasons under Check).
- **Hand test:** open pad and Settings, hover buttons, focus a pad text field, open search, switch material; looks and acts as before.

## Approve
Approved by the user, 2026-12-02, with: give Codex more of the work (Claude usage is low). Codex also does selftest edits, docs and contract regeneration; Claude commits, runs the gate and DesignHash, and the ready check.

## Files
- `.coord/tasks/A40h-retire-kit.md`
