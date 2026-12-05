// Handles editor key commands and timer actions for one pane.
using Avalonia.Input;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;
using AntiNotepad.Model;

namespace AntiNotepad.Editor;

/// <summary>Routes key and timer actions to the existing editor commands.</summary>
internal sealed class PadKeyActions
{
    private readonly TextEditor _editor;
    private readonly Func<NoteMode> _mode;
    private readonly Func<Settings> _settings;
    private readonly Func<Note?> _note;
    private readonly Action<int> _toggleCheckbox;
    private readonly Action<string> _toast;
    private readonly PastePipeline _paste;
    private readonly Timers _timers;
    private readonly NoteAnalysis _analysis;
    private int CaretLine => _editor.TextArea.Caret.Line;
    private NoteMode Mode => _mode();
    private Settings Settings => _settings();
    private Note? Note => _note();
    internal PadKeyActions(TextEditor editor, Func<NoteMode> mode, Func<Settings> settings, Func<Note?> note,
        Action<int> toggleCheckbox, Action<string> toast, PastePipeline paste, Timers timers, NoteAnalysis analysis)
    {
        _editor = editor; _mode = mode; _settings = settings; _note = note;
        _toggleCheckbox = toggleCheckbox; _toast = toast; _paste = paste; _timers = timers; _analysis = analysis;
    }
    internal void ToggleCheckboxAtCaret() { if (Mode == NoteMode.Timer) ToggleTimerAtCaret(); else _toggleCheckbox(CaretLine); }

    internal void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.V && e.KeyModifiers == KeyModifiers.Control)
        {
            e.Handled = true;
            _ = _paste.PasteAsync();
            return;
        }
        var ctrl = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        if (e.Key == Key.Enter && !ctrl && !shift && e.KeyModifiers == KeyModifiers.None && _editor.TextArea.Selection.IsEmpty && !Completion.IsOpen)
        {
            bool continued;
            using (_editor.Document.RunUpdate())
            {
                continued = DocumentCommands.ContinueList(_editor.Document, CaretLine, Mode, _paste.Insert, Settings.ListDefault);
                if (continued) DocumentCommands.Renumber(_editor.Document, CaretLine);
            }
            if (continued) { e.Handled = true; return; }
            if (Mode == NoteMode.Timer) StartTimerOnLine(CaretLine);
        }
        if (e.Key is Key.OemOpenBrackets or Key.OemCloseBrackets && e.KeyModifiers == KeyModifiers.Control)
        {
            var selection = _editor.TextArea.Selection;
            var first = selection.IsEmpty ? CaretLine : _editor.Document.GetLineByOffset(selection.SurroundingSegment.Offset).LineNumber;
            var last = selection.IsEmpty ? CaretLine : _editor.Document.GetLineByOffset(selection.SurroundingSegment.EndOffset - 1).LineNumber;
            e.Handled = DocumentCommands.IndentListLines(_editor.Document, first, last, e.Key == Key.OemCloseBrackets);
            return;
        }
        if (e.Key == Key.Tab && _editor.TextArea.Selection.IsEmpty)
        {
            var line = _editor.Document.GetLineByNumber(CaretLine);
            var action = ListEditing.TabDecision(_editor.Document.GetText(line), _editor.CaretOffset - line.Offset,
                shift, ctrl, e.KeyModifiers.HasFlag(KeyModifiers.Alt));
            if (action == ListEditing.TabAction.Default) return;
            e.Handled = true;
            if (action == ListEditing.TabAction.InsertSpaces) _paste.Insert("  ");
            else if (action is ListEditing.TabAction.Indent or ListEditing.TabAction.Outdent)
                DocumentCommands.IndentListLines(_editor.Document, CaretLine, CaretLine, action == ListEditing.TabAction.Indent);
        }
    }

    private void ToggleTimerAtCaret()
    {
        var text = _editor.Document.GetText(_editor.Document.GetLineByNumber(CaretLine));
        if (Timers.TryParse(text, out var d, out var label) && _analysis.TimerKeys.TryGetValue(CaretLine, out var key))
        {
            if (!ResetDoneTimer(key)) _timers.Toggle(_timers.Ensure(key, d, label, Note?.Id ?? ""));
        }
        _editor.TextArea.TextView.InvalidateLayer(KnownLayer.Selection);
    }

    internal bool ResetDoneTimer(string key)
    {
        if (!_timers.ClearDone(key)) return false;
        var line = _analysis.TimerKeys.FirstOrDefault(pair => pair.Value == key).Key;
        if (line > 1)
        {
            var text = _editor.Document.GetText(_editor.Document.GetLineByNumber(line));
            if (Timers.TryParse(text, out var duration, out var label)) _timers.Ensure(key, duration, label, Note?.Id ?? "");
        }
        return true;
    }

    private void StartTimerOnLine(int lineNumber)
    {
        if (lineNumber <= 1) return;
        var text = _editor.Document.GetText(_editor.Document.GetLineByNumber(lineNumber));
        if (Timers.TryParse(text, out var d, out var label) && _analysis.TimerKeys.TryGetValue(lineNumber, out var key) && !_timers.IsDone(key))
        {
            var entry = _timers.Ensure(key, d, label, Note?.Id ?? "");
            if (entry.EndsAt is null) { _timers.Start(entry); _toast($"Timer started · {Timers.Format(d)}{(label.Length > 0 ? " · " + label : "")}"); }
        }
    }

}
