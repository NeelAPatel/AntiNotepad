# Testing

AntiNotepad has two kinds of test. The gate (`tools/gate.ps1`) runs both.

| Kind | Where | What it answers |
|---|---|---|
| Self-test | `product/AntiNotepad/SelfTest/`, run with `--selftest` | Does each part still do its job when called directly? |
| Journeys and other headless tests | `product/AntiNotepad.Tests/` | Does the pad still work when someone presses its keys and clicks its buttons? |

A journey opens the real pad on a throwaway folder, with no window on screen. It never touches real notes or the installed app.

## Note-safety journeys

Each one guards a way a note could be lost (`NoteSafetyJourneys.cs`, plus `DeleteUndoJourney.cs`).

| Journey | It fails if |
|---|---|
| Type, then wait | autosave does not write the text |
| Delete, restart, restore from Trash | the note does not come back |
| Delete forever | the chosen note stays, or another one goes |
| Move earlier, then later | either move is not saved |
| Keep in a slot, clear it, undo | the text does not come back |
| Save while another program holds the files | the text is lost, no prompt shows, or Retry does not save |
| Delete, then Undo | the note does not come back |

## Add a journey

1. Make a `PadHarness`. `Seed` writes the starting notes, `Open` shows the pad.
2. Do what a person would do: `Press` a key, `Click` a button by its name, or type with `KeyTextInput`. Do not call the app's actions directly.
3. Wait for a result with `WaitForDisk` or `WaitForAsync`. Never sleep for a fixed time. Do not call `Save` or `Flush` after the pad opens, or the test saves what the app should have.
4. Check what is on disk with `Reload`.
5. Prove it: disconnect the action in the app for a moment and watch the journey fail. Put the action back. A test that cannot fail protects nothing.

An action with no default key gets one in the seeded settings (`ShortcutOverrides`).

Journeys that wait for the pad's own timers must be `async`. `WaitFor` does not let a timer fire; `WaitForAsync` does.

## Still checked by hand

- The global hotkey, the tray icon and the clipboard.
- The Windows folder picker.
- Typing just before Windows restarts or signs you out.
- How things look and feel.
