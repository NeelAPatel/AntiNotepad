// Windowless characterization of pad-owned visual parts.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using Avalonia.Controls;
using Avalonia.Media;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private sealed class PadTestLocation : INotesLocation
    {
        public string DataFolder => "test folder";
        public string? NotesLocationError { get; set; }
    }

    private static PadView TestPad(Timers timers, PadTestLocation location) =>
        new(Palette.All[0], new Settings(), timers, location) { Private = true };

    private static bool PadPartsChecks(out string report)
    {
        var timers = new Timers();
        var location = new PadTestLocation();
        var pad = TestPad(timers, location);
        try
        {
            var hint = (TextBlock)typeof(PadView).GetField("_hint", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
            pad.Bind(new Note { Text = "" });
            var plain = hint.IsVisible && hint.Text!.StartsWith("Start typing.");
            pad.Bind(new Note { Text = "", Slot = 2 });
            var slot = hint.IsVisible && hint.Text!.StartsWith("Slot 2 is empty.");
            pad.Editor.Document.Text = "hello";
            var hidden = !hint.IsVisible;
            location.NotesLocationError = "missing";
            pad.Bind(new Note { Text = "" });
            var error = hint.IsVisible && hint.Text!.StartsWith("Error: Notes folder not found")
                && hint.Foreground is SolidColorBrush brush && brush.Color == pad.Palette.Error;
            report = $"plain={plain}; slot={slot}; hidden={hidden}; load error={error}";
            return plain && slot && hidden && error;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
