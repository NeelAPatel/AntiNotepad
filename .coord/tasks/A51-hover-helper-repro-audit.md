# A51-hover-helper-audit: findings for A51-hover-helper, stuck-highlight probe only

Card: .coord/tasks/A51-hover-helper.md

Work folder: C:\Users\Neel\AppData\Local\Temp\A51-hover-helper-repro-1cef8d10bc7d48748433a287921d3233
Role: terra (gpt-6.1-terra medium), workspace-write. Never launch or kill AntiNotepad, switch, merge or commit.
Repro mode: write only inside this throwaway worktree. Do not write in the main checkout. No network.
Read `AGENTS.md` in the work folder. The card is `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\tasks\A51-hover-helper.md`.

## The question
The app's controls draw a highlight on hover and press. The planned item moves the "which state is it in" decision into one
shared helper. Before that we need one fact: **can a highlight stay painted today after the press is interrupted?** If not,
the item is a cleanup, not a bug fix. The user's example: press a button, drag off it, let go; nothing should stay lit.

## Already answered, do not redo
Two earlier runs mapped every control, compared helper shapes and placed the wiring check. Their last report is
`F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\reports\A51-hover-helper-findings-run2.md`. Only the probe is missing.

## Where the last two runs stopped
- Packages are now restored in the work folder. Use `--no-restore`.
- `product/AntiNotepad.Tests/HoverAuditProbe.cs` (yours, throwaway) has one error: line 22, CS0173, `Button` vs `Border` in a
  ternary. Declare the variable as `Control`. Rewrite the file as much as you like.
- A plain build printed `Build FAILED` with 0 errors; adding `-m:1` showed the real error. Use `-m:1`.

## Facts that shape the probe (check them in the code)
- `UI/Controls/Buttons/UiButton.cs` (about 60-200): the painted face is the `Border` in `button.Content`; its `Background`
  brush is changed by `SetState`, which is driven by pointer events only. No capture-lost handler. `IsPointerOver` and
  `IsPressed` being false therefore does NOT show the paint cleared: read the face color.
- `UI/Controls/Dialogs/Toast.cs` (`Cell`, about 278-320): `Wash()` repaints the face on enter, exit, press, release; no
  capture-lost handler. The face has an 83 ms `BrushTransition`: set `face.Transitions = null` in the probe.
- Set `AntiNotepad.Motion.Anim.Reduced = true` (and restore it after) so `UiButton` paints at once (`Motion/Anim.cs` line 38).
- `product/AntiNotepad.Tests/TestApp.cs` and `DeleteUndoJourney.cs` show the headless setup, pumping and clicking.
- `UI/Controls/Buttons/RowButton.cs` follows properties already: use it as the comparison control.
- A real capture loss: keep the `IPointer` from a `PointerPressed` handler (`handledEventsToo: true`), then call
  `pointer.Capture(otherControl)` while the button is held. Do not fake the event if the real one works.
- Test console output may be hidden: write results to `.repro-temp/probe.txt` and paste that file.

## Cases, for the shared button, the toast action button and the row button
1. Press, drag away, release.
2. Press, hide the window, show it, pointer away (no release before hiding).
3. Press, another control takes pointer capture, pointer away, release.
4. Press, then the button is removed from the window and added back.
For each case record the face color at rest, hovered, pressed and after, plus `IsPointerOver` and `IsPressed`.
The measurement is valid only if hovered and pressed differ from rest; if they do not, say so. "Stuck" means the
color after differs from rest while the pointer is away. Add other controls only if the three are done and it is cheap.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Fix the probe so it builds and reads painted color | Builds; hovered and pressed colors differ from rest for each control, or the report says why not |
| 1 | A | 2 | terra:medium | Run cases 1 to 4 on the three controls | A table of stuck or not stuck per control and case, with the raw probe file, and what headless cannot show |

## Build and stop rules
Set `AVALONIA_TELEMETRY_OPTOUT=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `ANTINOTEPAD_DATA` and `TEMP`/`TMP` to folders inside
the work folder. Build with `-m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false`; run with
`dotnet run --project product/AntiNotepad.Tests/AntiNotepad.Tests.csproj --no-restore -- --filter-class "*HoverAuditProbe*"`.
A compile error in your own probe is not a failure: read it, fix it, rebuild. Stop only after 8 builds, or 3 probe runs that
give no usable data, or a blocked sandbox (then say "could not run" and paste the error).

## Final message: the report
Your final message is the report; never write it under `.coord`. Short: the result table, the raw probe lines, what headless
cannot show, and one line "bug" or "cleanup" with the reason. End with `READY: yes` or `READY: no - <what is missing>`.
