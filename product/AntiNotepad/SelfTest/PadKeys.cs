// Windowless checks for pad key routing.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using Avalonia.Input;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadKeysChecks(out string report)
    {
        var timers = new Timers();
        var pad = TestPad(timers, new PadTestLocation());
        try
        {
            KeyEventArgs Key(Key key, KeyModifiers modifiers = KeyModifiers.None)
            {
                var e = new KeyEventArgs { Key = key, KeyModifiers = modifiers };
                var keys = (PadKeyActions)typeof(PadView).GetField("_keys", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
                keys.OnKeyDown(null, e);
                return e;
            }
            pad.Bind(new Note { Text = "plain" });
            pad.Editor.CaretOffset = 5;
            var plainEnter = !Key(Avalonia.Input.Key.Enter).Handled;
            var plainTab = !Key(Avalonia.Input.Key.Tab).Handled && pad.Editor.Text == "plain";
            pad.Bind(new Note { Text = "list\n- one" });
            pad.Editor.CaretOffset = pad.Editor.Document.TextLength;
            var listEnter = Key(Avalonia.Input.Key.Enter).Handled && pad.Editor.Text == "list\n- one\n- ";
            pad.Bind(new Note { Text = "list\n- one" });
            pad.Editor.CaretOffset = pad.Editor.Document.TextLength;
            pad.Editor.CaretOffset = "list\n- ".Length;
            var indent = Key(Avalonia.Input.Key.Tab).Handled && pad.Editor.Text == "list\n  - one";
            var outdent = Key(Avalonia.Input.Key.Tab, KeyModifiers.Shift).Handled && pad.Editor.Text == "list\n- one";
            pad.Bind(new Note { Text = "timer\n1m tea" });
            pad.Editor.CaretOffset = pad.Editor.Document.TextLength;
            pad.ToggleCheckboxAtCaret();
            var started = timers.AnyRunning;
            pad.ToggleCheckboxAtCaret();
            var paused = !timers.AnyRunning;
            report = $"indent={indent}; outdent={outdent}; timer start={started}; timer pause={paused}; plain Enter={plainEnter}; plain Tab={plainTab}; list Enter={listEnter}";
            return plainEnter && plainTab && listEnter && indent && outdent && started && paused;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}


