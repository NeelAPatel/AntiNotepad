# Testing

AntiNotepad has two kinds of test. The gate (`tools/gate.ps1`) runs both.

| Kind | Where | What it answers |
|---|---|---|
| Self-test | `product/AntiNotepad/SelfTest/`, run with `--selftest` | Does each part still do its job when called directly? |
| Journeys and other headless tests | `product/AntiNotepad.Tests/` | Does the pad still work when someone presses its keys and clicks its buttons? |

A journey opens the real pad on a throwaway folder, with no window on screen. It never touches real notes or the installed app.

## Note-safety journeys

Each one guards a way a note could be lost (`NoteSafetyJourneys.cs`).

| Journey | It fails if |
|---|---|
| Type, then wait | autosave does not write the text |
| Delete, restart, restore from Trash | the note does not come back |
| Delete forever | the chosen note stays, or another one goes |
| Move earlier, then later | either move is not saved |
| Keep in a slot, clear it, undo | the text does not come back |
| Failed move, delete or setting | the change is not saved after the file is released |
| Hidden save failure | opening the pad does not warn while saving still fails, including an in-flight or shared write |
| Out-of-order save completions | an older result cancels a newer retry or warns after a newer success |
| Blocked dirty note | writes do not back off, or continue after recovery |
| Shared and synchronous failed saves | covered note deadlines trigger extra writes, or an edit after a queued snapshot loses its deadline |
| Quiet show after a hidden failure | the pad does not retry and warn when shown without focus |
| Missing notes folder | a setting is not saved after return, or Quit loses typed text instead of offering Retry |
| Quit while another program holds the files | the text is lost, no prompt shows, or Retry does not save |

`DeleteUndoJourney.cs` also clicks Delete, then Undo. It saves by itself before it reloads, so it does not prove that the app saves after Undo.

## Add a journey

1. Make a `PadHarness`. `Seed` writes the starting notes, `Open` shows the pad.
2. Do what a person would do: `Press` a key, `Click` a button by its name, or type with `KeyTextInput`. Do not call the app's actions directly.
3. Wait for a result with `WaitForDisk` or `WaitForAsync`. Never sleep for a fixed time. Do not call `Save` or `Flush` after the pad opens, or the test saves what the app should have.
4. Check what is on disk with `Reload`. It loads a copy, so it cannot get in the way of a save. A note's text is written before the note list, so wait for both.
5. Prove it: disconnect the action in the app for a moment and watch the journey fail. Put the action back. A test that cannot fail protects nothing.

An action with no default key gets one in the seeded settings (`ShortcutOverrides`).

Journeys that wait for the pad's own timers must be `async`. `WaitFor` does not let a timer fire; `WaitForAsync` does.

## Timing

Step a fade by hand where you can (`Anim.FrameDriverForTesting`); otherwise wait for a result. The row and toast hover tests still use real time, so a very busy PC can fail them.

## Still checked by hand

- The global hotkey, the tray icon and the clipboard.
- The Windows folder picker.
- Typing just before Windows restarts or signs you out.
- How things look and feel.

## Release upgrade samples

At each release, add a new frozen sample alongside the earlier release checks. Use made-up notes and the release's saved index and body format, including every setting and representative shortcut overrides. Capture expectations from that sample, verify load, save and reload, and exercise missing bodies and settings. Keep old samples unchanged; record any intended later format change in that sample's `ApplyDeliberateChanges` method with its date and reason. Keep Trash dates recent at runtime so expiry does not depend on the test date.
