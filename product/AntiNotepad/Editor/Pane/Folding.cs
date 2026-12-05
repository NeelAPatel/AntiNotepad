// Owns folding state and the editor gutter for the current document.
using AntiNotepad.Model;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Folding;

namespace AntiNotepad.Editor;

/// <summary>Manages folding and its gutter across document changes.</summary>
internal sealed class Folding
{
    private readonly PadView _pad;
    private readonly Action _marginChanged;
    private TextEditor Editor => _pad.Editor;
    private FoldingManager? _folding;
    private ChevronGutter? _gutter;
    internal bool HasGutter => _gutter is not null;
    internal Folding(PadView pad, Action marginChanged) { _pad = pad; _marginChanged = marginChanged; }
    internal void SetHover(bool hover) { if (_gutter is not null) _gutter.ShowAll = hover; }
    internal void Uninstall()
    {
        if (_folding is not null) { FoldingManager.Uninstall(_folding); _folding = null; }
        foreach (var stale in Editor.TextArea.LeftMargins.OfType<ChevronGutter>().ToList()) Editor.TextArea.LeftMargins.Remove(stale);
        _gutter = null;
    }
    internal void Install(bool enabled)
    {
        _folding = enabled ? FoldingManager.Install(Editor.TextArea) : null;
        if (_folding is not null) _gutter = ChevronGutter.Replace(Editor.TextArea, _folding, _pad);
        StyleFoldingMargin();
    }

    internal void UpdateFolds(string[] lines)
    {
        if (_folding is null || _pad.Structure is null) return;
        try { _folding.UpdateFoldings(_pad.Structure.Folds(Editor.Document, lines, _pad.Mode == NoteMode.Code), -1); }
        catch (ArgumentException) { /* a fold boundary moved under an edit; the next pass fixes it */ }
    }

    /// <summary>Fold chevrons in the left gutter, palette-coloured; the gutter replaces part of the text margin.</summary>
    private void StyleFoldingMargin()
    {
        var p = _pad.Palette;
        FoldingElementGenerator.TextBrush = new SolidColorBrush(p.Muted);
        _marginChanged();
    }

    /// <summary>Ctrl+Shift+[ folds the innermost block around the caret; Ctrl+Shift+] unfolds it.</summary>
    internal bool FoldAtCaret(bool fold)
    {
        if (_folding is null) return false;
        var line = Editor.Document.GetLineByOffset(Editor.CaretOffset);
        var target = _folding.AllFoldings.Where(f => f.StartOffset <= line.EndOffset && f.EndOffset >= line.Offset)
            .OrderByDescending(f => f.StartOffset).FirstOrDefault(f => f.IsFolded != fold);
        if (target is null) return false;
        target.IsFolded = fold;
        return true;
    }

}

