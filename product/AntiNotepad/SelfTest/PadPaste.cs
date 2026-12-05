// Windowless checks of paste serialization and stale clipboard reads.
using AntiNotepad.Editor;
using Avalonia.Threading;
using AvaloniaEdit;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadPasteChecks(out string report)
    {
        static ClipSnapshot Snapshot(string plain, string html) => new(plain, html, [], false, []);

        // Pumps the UI job queue while waiting, so continuations that need the UI thread can run here.
        static void Wait(Task task)
        {
            var until = DateTime.UtcNow.AddSeconds(5);
            while (!task.IsCompleted && DateTime.UtcNow < until) Dispatcher.UIThread.RunJobs();
            task.GetAwaiter().GetResult();
        }

        var editor = new TextEditor { Text = "abc" };
        var pending = new TaskCompletionSource<ClipSnapshot?>();
        var fallback = 0;
        var toasts = new List<string>();
        var pipeline = new PastePipeline(editor, () => pending.Task, () => fallback++, toasts.Add);
        editor.Select(0, 1);
        var staleSelectionTask = pipeline.PasteAsync();
        editor.Select(1, 1);
        pending.SetResult(Snapshot("A", "<ul><li>A</li></ul>"));
        Wait(staleSelectionTask);
        var staleSelection = editor.Text == "abc" && fallback == 0;
        pending = new TaskCompletionSource<ClipSnapshot?>();
        editor.Select(0, 0);
        var staleCaretTask = pipeline.PasteAsync();
        editor.CaretOffset = 2;
        pending.SetResult(Snapshot("A", "<ul><li>A</li></ul>"));
        Wait(staleCaretTask);
        var staleCaret = editor.Text == "abc" && fallback == 0;

        var firstRead = new TaskCompletionSource<ClipSnapshot?>();
        var reads = 0;
        var order = new List<int>();
        var serial = new PastePipeline(editor, () =>
        {
            reads++; order.Add(reads);
            return reads == 1 ? firstRead.Task : Task.FromResult<ClipSnapshot?>(null);
        }, () => order.Add(10 + reads), _ => { });
        var first = serial.PasteAsync();
        var second = serial.PasteAsync();
        var waiting = reads == 1;
        firstRead.SetResult(null);
        Wait(Task.WhenAll(first, second));
        var serialized = waiting && order.SequenceEqual(new[] { 1, 11, 2, 12 });

        fallback = 0; toasts.Clear();
        var structuredFallback = new PastePipeline(editor, () => Task.FromResult<ClipSnapshot?>(Snapshot("different", "<ul><li>A</li></ul>")), () => fallback++, toasts.Add);
        Wait(structuredFallback.PasteAsync());
        var fallbackToast = fallback == 1 && toasts.SequenceEqual(new[] { "Paste Formatting Fallback" });
        toasts.Clear();
        var pre = new PastePipeline(editor, () => Task.FromResult<ClipSnapshot?>(Snapshot("A", "<pre>A</pre>")), () => fallback++, toasts.Add);
        Wait(pre.PasteAsync());
        var preformatted = fallback == 2 && toasts.Count == 0;
        report = $"stale selection={staleSelection}; stale caret={staleCaret}; serialized={serialized}; fallback toast={fallbackToast}; preformatted={preformatted}";
        return staleSelection && staleCaret && serialized && fallbackToast && preformatted;
    }
}
