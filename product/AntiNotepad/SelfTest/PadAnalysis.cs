// Characterization of analysis scheduling at the long-note boundary.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using Avalonia.Threading;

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
            bool PendingFull() => (bool)typeof(PadView).GetField("_pendingFullAnalysis", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
            void FireTimer()
            {
                var timer = (DispatcherTimer)typeof(PadView).GetField("_analyse", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
                typeof(DispatcherTimer).GetMethod("FireTick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(timer, null);
            }
            var edited = 0;
            pad.Edited += () => edited++;
            pad.Bind(new Note { Text = Lines(1500) });
            pad.Editor.Document.Replace(0, 5, "math");
            var immediate = pad.Mode == NoteMode.Math && edited == 1;
            pad.Bind(new Note { Text = Lines(1501) });
            pad.Editor.Document.Replace(0, 5, "math");
            var deferred = pad.Mode == NoteMode.Plain && edited == 2;
            FireTimer();
            var fired = pad.Mode == NoteMode.Math;
            pad.Bind(new Note { Text = Lines(1501) });
            pad.Editor.Document.Replace(0, 5, "math");
            pad.Editor.Document.Insert(pad.Editor.Document.TextLength, "\nx");
            var fullPending = PendingFull();
            FireTimer();
            var full = fullPending && !PendingFull() && pad.Mode == NoteMode.Math && pad.Structure is not null;
            pad.Bind(new Note { Text = Lines(1501) });
            pad.Editor.Document.Replace(0, 5, "math");
            pad.Bind(new Note { Text = "list" });
            Thread.Sleep(200);
            Dispatcher.UIThread.RunJobs();
            var stopped = !((DispatcherTimer)typeof(PadView).GetField("_analyse", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!).IsEnabled;
            var reset = stopped && pad.Mode == NoteMode.List && pad.Editor.Text == "list";
            report = $"1500 immediate={immediate}; 1501 deferred={deferred}; timer fired={fired}; full pending={full}; bind resets={reset}";
            return immediate && deferred && fired && full && reset;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
