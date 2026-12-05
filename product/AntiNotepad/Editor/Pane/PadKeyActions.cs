// Handles editor key commands and timer actions for one pane.
using Avalonia.Input;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;
using AntiNotepad.Model;

namespace AntiNotepad.Editor;

/// <summary>Routes key and timer actions to the existing editor commands.</summary>
internal sealed class PadKeyActions
{
    private readonly PadView _pad;
    private readonly PastePipeline _paste;
    private readonly Timers _timers;
    private readonly NoteAnalysis _analysis;
    private TextEditor Editor => _pad.Editor;
    private int CaretLine => _pad.CaretLine;
    private NoteMode Mode => _pad.Mode;
    private Settings Settings => _pad.Settings;
    private Note? Note => _pad.Note;
    internal PadKeyActions(PadView pad, PastePipeline paste, Timers timers, NoteAnalysis analysis)
    { _pad = pad; _paste = paste; _timers = timers; _analysis = analysis; }
    internal void ToggleCheckboxAtCaret() { if (Mode == NoteMode.Timer) ToggleTimerAtCaret(); else _pad.ToggleCheckbox(CaretLine); }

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
        if (e.Key == Key.Enter && !ctrl && !shift && e.KeyModifiers == KeyModifiers.None && Editor.TextArea.Selection.IsEmpty && !Completion.IsOpen)
        {
            bool continued;
            using (Editor.Document.RunUpdate())
            {
                continued = DocumentCommands.ContinueList(Editor.Document, CaretLine, Mode, _paste.Insert, Settings.ListDefault);
                if (continued) DocumentCommands.Renumber(Editor.Document, CaretLine);
            }
            if (continued) { e.Handled = true; return; }
            if (Mode == NoteMode.Timer) StartTimerOnLine(CaretLine);
        }
        if (e.Key is Key.OemOpenBrackets or Key.OemCloseBrackets && e.KeyModifiers == KeyModifiers.Control)
        {
            var selection = Editor.TextArea.Selection;
            var first = selection.IsEmpty ? CaretLine : Editor.Document.GetLineByOffset(selection.SurroundingSegment.Offset).LineNumber;
            var last = selection.IsEmpty ? CaretLine : Editor.Document.GetLineByOffset(selection.SurroundingSegment.EndOffset - 1).LineNumber;
            e.Handled = DocumentCommands.IndentListLines(Editor.Document, first, last, e.Key == Key.OemCloseBrackets);
            return;
        }
        if (e.Key == Key.Tab && Editor.TextArea.Selection.IsEmpty)
        {
            var line = Editor.Document.GetLineByNumber(CaretLine);
            var action = ListEditing.TabDecision(Editor.Document.GetText(line), Editor.CaretOffset - line.Offset,
                shift, ctrl, e.KeyModifiers.HasFlag(KeyModifiers.Alt));
            if (action == ListEditing.TabAction.Default) return;
            e.Handled = true;
            if (action == ListEditing.TabAction.InsertSpaces) _paste.Insert("  ");
            else if (action is ListEditing.TabAction.Indent or ListEditing.TabAction.Outdent)
                DocumentCommands.IndentListLines(Editor.Document, CaretLine, CaretLine, action == ListEditing.TabAction.Indent);
        }
    }

    private void ToggleTimerAtCaret()
    {
        var text = Editor.Document.GetText(Editor.Document.GetLineByNumber(CaretLine));
        if (Timers.TryParse(text, out var d, out var label) && _analysis.TimerKeys.TryGetValue(CaretLine, out var key))
        {
            if (!ResetDoneTimer(key)) _timers.Toggle(_timers.Ensure(key, d, label, Note?.Id ?? ""));
        }
        Editor.TextArea.TextView.InvalidateLayer(KnownLayer.Selection);
    }

    internal bool ResetDoneTimer(string key)
    {
        if (!_timers.ClearDone(key)) return false;
        var line = _analysis.TimerKeys.FirstOrDefault(pair => pair.Value == key).Key;
        if (line > 1)
        {
            var text = Editor.Document.GetText(Editor.Document.GetLineByNumber(line));
            if (Timers.TryParse(text, out var duration, out var label)) _timers.Ensure(key, duration, label, Note?.Id ?? "");
        }
        return true;
    }

    private void StartTimerOnLine(int lineNumber)
    {
        if (lineNumber <= 1) return;
        var text = Editor.Document.GetText(Editor.Document.GetLineByNumber(lineNumber));
        if (Timers.TryParse(text, out var d, out var label) && _analysis.TimerKeys.TryGetValue(lineNumber, out var key) && !_timers.IsDone(key))
        {
            var entry = _timers.Ensure(key, d, label, Note?.Id ?? "");
            if (entry.EndsAt is null) { _timers.Start(entry); _pad.RaiseToast($"Timer started · {Timers.Format(d)}{(label.Length > 0 ? " · " + label : "")}"); }
        }
    }

}
