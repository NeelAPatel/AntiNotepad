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
            KeyEventArgs Key(Key key)
            {
                var e = new KeyEventArgs { Key = key };
                typeof(PadView).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)!.Invoke(pad, [null, e]);
                return e;
            }
            pad.Bind(new Note { Text = "plain" });
            pad.Editor.CaretOffset = 5;
            var plainEnter = !Key(Avalonia.Input.Key.Enter).Handled;
            var plainTab = !Key(Avalonia.Input.Key.Tab).Handled && pad.Editor.Text == "plain";
            pad.Bind(new Note { Text = "list\n- one" });
            pad.Editor.CaretOffset = pad.Editor.Document.TextLength;
            var listEnter = Key(Avalonia.Input.Key.Enter).Handled && pad.Editor.Text == "list\n- one\n- ";
            report = $"plain Enter={plainEnter}; plain Tab={plainTab}; list Enter={listEnter}";
            return plainEnter && plainTab && listEnter;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}


