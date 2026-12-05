// Characterizes fold selection and document switching.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using AvaloniaEdit.Folding;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadFoldingChecks(out string report)
    {
        var timers = new Timers();
        var pad = TestPad(timers, new PadTestLocation());
        try
        {
            pad.Settings.Folding = true;
            pad.Bind(new Note { Text = "# outer\nouter text\n## inner\ninside\nend\n\n\noutside" });
            var folding = (Folding)typeof(PadView).GetField("_folding", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
            var manager = (FoldingManager)typeof(Folding).GetField("_folding", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(folding)!;
            pad.Editor.CaretOffset = pad.Editor.Text!.IndexOf("inside", StringComparison.Ordinal);
            var ranges = manager.AllFoldings.Where(f => f.StartOffset <= pad.Editor.CaretOffset && f.EndOffset >= pad.Editor.CaretOffset).OrderByDescending(f => f.StartOffset).ToArray();
            var inner = ranges.Length >= 2 && pad.FoldAtCaret(true) && ranges[0].IsFolded && !ranges[1].IsFolded;
            pad.Editor.CaretOffset = pad.Editor.Text.IndexOf("outside", StringComparison.Ordinal);
            var none = !pad.FoldAtCaret(true);
            pad.Bind(new Note { Text = "plain" });
            var fresh = !pad.FoldAtCaret(true);
            report = $"innermost={inner}; outside={none}; new note={fresh}";
            return inner && none && fresh;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
