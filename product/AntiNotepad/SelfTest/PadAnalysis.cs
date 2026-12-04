// Characterization of analysis scheduling at the long-note boundary.
using AntiNotepad.Model;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadAnalysisChecks(out string report)
    {
        var timers = new Timers();
        var pad = TestPad(timers, new PadTestLocation());
        try
        {
            string Lines(int count) => "plain" + string.Concat(Enumerable.Repeat("\nx", count - 1));
            var edited = 0;
            pad.Edited += () => edited++;
            pad.Bind(new Note { Text = Lines(1500) });
            pad.Editor.Document.Replace(0, 5, "math");
            var immediate = pad.Mode == NoteMode.Math && edited == 1;
            pad.Bind(new Note { Text = Lines(1501) });
            pad.Editor.Document.Replace(0, 5, "math");
            var deferred = pad.Mode == NoteMode.Plain && edited == 2;
            pad.Bind(new Note { Text = "list" });
            var reset = pad.Mode == NoteMode.List;
            report = $"1500 immediate={immediate}; 1501 deferred and Edited immediate={deferred}; bind resets={reset}";
            return immediate && deferred && reset;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
