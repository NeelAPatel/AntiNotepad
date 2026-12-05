// Menu descriptions for the editor context menu.
using AvaloniaEdit;
using AntiNotepad.Theme;

namespace AntiNotepad.Editor;

/// <summary>Builds context-menu entries without showing them.</summary>
internal static class PadContextMenu
{
    /// <summary>Builds the editing and app menu descriptions.</summary>
    internal static IReadOnlyList<MenuEntry> Build(TextEditor editor, Func<IEnumerable<MenuEntry>>? appMenu, Action paste)
    {
        var area = editor.TextArea;
        var hasSelection = !area.Selection.IsEmpty;
        var items = new List<MenuEntry>
        {
            new("Undo", "Ctrl+Z", Icons.Undo, () => editor.Undo(), editor.CanUndo),
            new("Redo", "Ctrl+Y", Icons.Redo, () => editor.Redo(), editor.CanRedo),
            new("Select all", "Ctrl+A", Icons.SelectAll, () => editor.SelectAll()),
            MenuEntry.Separator,
            new("Cut", "Ctrl+X", Icons.Cut, () => editor.Cut(), hasSelection),
            new("Copy", "Ctrl+C", Icons.Copy, () => editor.Copy(), hasSelection),
            new("Paste", "Ctrl+V", Icons.Paste, paste),
            new("Delete", "Delete", Icons.Delete, () => area.Selection.ReplaceSelectionWithText(string.Empty), hasSelection),
        };
        if (hasSelection)
        {
            var start = editor.SelectionStart;
            var end = start + editor.SelectionLength;
            var first = editor.Document.GetLineByOffset(start).LineNumber;
            var last = editor.Document.GetLineByOffset(end - 1).LineNumber;
            void Convert(ListEditing.ListKind kind) => DocumentCommands.ConvertToList(editor.Document, first, last, kind);
            items.Add(ConvertMenu(true, Convert)!);
        }
        if (appMenu?.Invoke() is { } extra)
        {
            items.Add(MenuEntry.Separator);
            items.AddRange(extra);
        }
        return items;
    }

    /// <summary>Creates the selection conversion submenu.</summary>
    internal static MenuEntry? ConvertMenu(bool hasSelection, Action<ListEditing.ListKind> convert) => !hasSelection ? null : new("Convert to list", Children:
    [
        new("Checklist", Click: () => convert(ListEditing.ListKind.Checklist)),
        new("Bullet list", Click: () => convert(ListEditing.ListKind.Bullet)),
        new("Numbered list", Click: () => convert(ListEditing.ListKind.Numbered)),
    ]);

}
