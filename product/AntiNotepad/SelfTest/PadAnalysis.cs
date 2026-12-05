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
            var scheduler = typeof(PadView).GetField("_analysisScheduler", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(pad)!;
            var schedulerType = scheduler.GetType();
            bool PendingFull() => (bool)schedulerType.GetField("_pendingFullAnalysis", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scheduler)!;
            void FireTimer()
            {
                var timer = (DispatcherTimer)schedulerType.GetField("_analyse", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scheduler)!;
                typeof(DispatcherTimer).GetMethod("FireTick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(timer, null);
            }
            var immediateDecision = AnalysisScheduler.Decide(1500, 0, false);
            var deferredDecision = AnalysisScheduler.Decide(1501, 0, false);
            var fullDecision = AnalysisScheduler.Decide(1501, 1, true);
            var decision = !immediateDecision.Deferred && !immediateDecision.Full
                && deferredDecision.Deferred && !deferredDecision.Full
                && fullDecision.Deferred && fullDecision.Full;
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
            var stopped = !((DispatcherTimer)schedulerType.GetField("_analyse", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scheduler)!).IsEnabled;
            var reset = stopped && pad.Mode == NoteMode.List && pad.Editor.Text == "list";
            report = $"decision={decision}; 1500 immediate={immediate}; 1501 deferred={deferred}; timer fired={fired}; full pending={full}; bind resets={reset}";
            return decision && immediate && deferred && fired && full && reset;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
