// Windowless characterization of pad-owned visual parts.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using Avalonia;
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
        new(Palette.All[0], new Settings(), timers, location, new DocumentCache()) { Private = true };

    private static bool PadPartsChecks(out string report)
    {
        var timers = new Timers();
        var location = new PadTestLocation();
        var pad = TestPad(timers, location);
        try
        {
            var hint = ((LoadHint)typeof(PadView).GetField("_hint", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!).View;
            pad.Bind(new Note { Text = "" });
            var pure = LoadHint.HintText("loading", false, false, 0) == "loading"
                && LoadHint.HintText("error", true, false, 0) == "error"
                && LoadHint.HintText(null, false, true, 0)!.StartsWith("Start typing.")
                && LoadHint.HintText(null, false, true, 2)!.StartsWith("Slot 2 is empty.")
                && LoadHint.HintText(null, false, false, 0) is null;
            var plain = hint.IsVisible && hint.Text!.StartsWith("Start typing.");
            pad.Bind(new Note { Text = "", Slot = 2 });
            var slot = hint.IsVisible && hint.Text!.StartsWith("Slot 2 is empty.");
            pad.Editor.Document.Text = "hello";
            var hidden = !hint.IsVisible;
            location.NotesLocationError = "missing";
            pad.Bind(new Note { Text = "" });
            var error = hint.IsVisible && hint.Text!.StartsWith("Error: Notes folder not found")
                && hint.Foreground is SolidColorBrush brush && brush.Color == pad.Palette.Error;
            pad.Settings.EdgeFade = false;
            pad.Editor.Measure(new Size(400, 200));
            pad.Editor.Arrange(new Rect(0, 0, 400, 200));
            pad.SetTopBackdropMask(0, 0);
            var noMask = pad.Editor.OpacityMask is null;
            pad.SetTopBackdropMask(0, 0.5);
            var mask = pad.Editor.OpacityMask;
            var fade = (EdgeFade)typeof(PadView).GetField("_edgeFade", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
            fade.UpdateEdgeFade();
            var fadePure = EdgeFade.EdgeFadeAlphaAt(0, 100, 20, 0, 128) == 0
                && EdgeFade.EdgeFadeAlphaAt(50, 100, 20, 0, 128) == 1
                && Math.Abs(EdgeFade.EdgeFadeAlphaAt(100, 100, 20, 0, 128) - 128 / 255.0) < 0.000001
                && !EdgeFade.EdgeFadeVaries(0, 100, 20, 255, 255, 100);
            var reuse = mask is not null && ReferenceEquals(mask, pad.Editor.OpacityMask);
            report = $"fade pure={fadePure}; no mask={noMask}; mask reused={reuse}; plain={plain}; slot={slot}; hidden={hidden}; load error={error}";
            return fadePure && pure && plain && slot && hidden && error && noMask && reuse;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
