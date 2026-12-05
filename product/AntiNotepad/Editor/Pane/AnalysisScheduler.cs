// Debounces long-note analysis while publishing every edit on the original document event.
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AntiNotepad.Model;

namespace AntiNotepad.Editor;

/// <summary>Schedules note analysis around document edits and publishes each completed result.</summary>
internal sealed class AnalysisScheduler
{
    internal readonly record struct Decision(bool Deferred, bool Full);

    private const int LongNoteLineCount = 1500;
    private readonly TextEditor _editor;
    private readonly NoteAnalysis _analysis;
    private readonly Timers _timers;
    private readonly Func<Note?> _note;
    private readonly Func<bool> _isBinding;
    private readonly Func<bool> _inlineMath;
    private readonly Func<(NoteMode Mode, string? Language)> _readPublished;
    private readonly Action<NoteMode, string?> _publish;
    private readonly Action _edited;
    private readonly DispatcherTimer _analyse = new() { Interval = TimeSpan.FromMilliseconds(140) };
    private int _observedLineCount;
    private int? _pendingFirstChanged;
    private int _pendingLastChanged;
    private int _pendingChangeCount;
    private bool _pendingFullAnalysis;

    internal AnalysisScheduler(
        TextEditor editor,
        NoteAnalysis analysis,
        Timers timers,
        Func<Note?> note,
        Func<bool> isBinding,
        Func<bool> inlineMath,
        Func<(NoteMode Mode, string? Language)> readPublished,
        Action<NoteMode, string?> publish,
        Action edited)
    {
        _editor = editor;
        _analysis = analysis;
        _timers = timers;
        _note = note;
        _isBinding = isBinding;
        _inlineMath = inlineMath;
        _readPublished = readPublished;
        _publish = publish;
        _edited = edited;
        _analyse.Tick += OnAnalysisTimer;
    }

    /// <summary>Chooses immediate or deferred analysis and whether changed line maps need a full pass.</summary>
    internal static Decision Decide(int lineCount, int pendingChanges, bool lineCountChanged)
    {
        if (lineCount > LongNoteLineCount) return new(true, pendingChanges > 0 && lineCountChanged);
        return new(false, pendingChanges > 0 || lineCountChanged);
    }

    /// <summary>Subscribes after the editor document swap and records its initial line count.</summary>
    internal void Attach(TextDocument document)
    {
        document.Changed += OnDocumentChanged;
        _observedLineCount = document.LineCount;
    }

    /// <summary>Stops receiving changes from the document before the editor swaps it out.</summary>
    internal void Detach(TextDocument document) => document.Changed -= OnDocumentChanged;

    /// <summary>Clears pending work when binding or releasing a note.</summary>
    internal void Reset()
    {
        _analyse.Stop();
        _analysis.Reset();
        ClearPendingAnalysis();
    }

    /// <summary>Runs the initial full analysis after a note has been bound.</summary>
    internal void Analyse() => Analyse(0, _editor.Document.LineCount - 1, forceFull: true);

    /// <summary>Invalidates changed results, then analyzes now or after the long-note typing pause.</summary>
    private void OnDocumentChanged(object? sender, DocumentChangeEventArgs e)
    {
        if (_isBinding()) return;
        var doc = _editor.Document;
        var (first, last) = NoteAnalysis.ChangedLineRange(doc, e);
        _analysis.Invalidate(doc, first, last);
        var lineCountChanged = doc.LineCount != _observedLineCount;
        _observedLineCount = doc.LineCount;
        var decision = Decide(doc.LineCount, _pendingChangeCount, lineCountChanged);

        // Long notes wait for typing to pause; a later line-count change invalidates the pending line map.
        if (decision.Deferred)
        {
            if (_pendingFirstChanged is null)
            {
                _pendingFirstChanged = first;
                _pendingLastChanged = last;
            }
            else
            {
                _pendingFirstChanged = Math.Min(_pendingFirstChanged.Value, first);
                _pendingLastChanged = Math.Max(_pendingLastChanged, last);
            }
            _pendingChangeCount++;
            if (decision.Full) _pendingFullAnalysis = true;
            _analyse.Stop(); _analyse.Start();
        }
        else
        {
            var hadPending = _pendingFirstChanged is not null;
            _analyse.Stop();
            ClearPendingAnalysis();
            Analyse(hadPending ? 0 : first, hadPending ? doc.LineCount - 1 : last, hadPending || decision.Full);
        }
        _edited();
    }

    private void OnAnalysisTimer(object? sender, EventArgs e)
    {
        _analyse.Stop();
        var first = _pendingFirstChanged ?? 0;
        var last = _pendingFirstChanged is null ? _editor.Document.LineCount - 1 : _pendingLastChanged;
        var forceFull = _pendingFullAnalysis;
        ClearPendingAnalysis();
        Analyse(first, last, forceFull);
    }

    private void ClearPendingAnalysis()
    {
        _pendingFirstChanged = null;
        _pendingLastChanged = 0;
        _pendingChangeCount = 0;
        _pendingFullAnalysis = false;
    }

    private void Analyse(int firstChanged, int lastChanged, bool forceFull = false)
    {
        var doc = _editor.Document;
        var previous = _readPublished();
        _analysis.Update(doc, firstChanged, lastChanged, _inlineMath(), _note()?.Id, _timers, forceFull);
        _publish(previous.Mode, previous.Language);
    }
}
