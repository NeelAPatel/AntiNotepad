// Owns cached note documents and their undo history.
using AvaloniaEdit.Document;
using AntiNotepad.Model;

namespace AntiNotepad.Editor;

/// <summary>Keeps recently used documents for one window.</summary>
internal sealed class DocumentCache
{
    private readonly Dictionary<string, TextDocument> _documents = [];

    /// <summary>Most recently used first; only these notes keep an editor document (and undo history) in memory.</summary>
    private readonly LinkedList<string> _recent = new();
    private readonly Dictionary<string, Note> _owners = [];

    public TextDocument DocumentFor(Note note)
    {
        if (!_documents.TryGetValue(note.Id, out var doc))
        {
            doc = new TextDocument(note.Text);
            doc.UndoStack.SizeLimit = 400;
            // The note reads the live document instead of copying it on every keystroke.
            note.Attach(() => doc.Text);
            doc.TextChanged += (_, _) => note.Touched(IsBlank(doc), Modes.Detect(FirstLine(doc)).Mode);
            _documents[note.Id] = doc;
            _owners[note.Id] = note;
        }
        _recent.Remove(note.Id);
        _recent.AddFirst(note.Id);
        return doc;
    }

    private bool IsBlank(TextDocument doc) => doc.TextLength == 0 || doc.TextLength < 256 && string.IsNullOrWhiteSpace(doc.Text);

    private string FirstLine(TextDocument doc) => doc.GetText(doc.GetLineByNumber(1));

    public void Forget(Note note)
    {
        _documents.Remove(note.Id); _owners.Remove(note.Id); _recent.Remove(note.Id);
        note.Detach();
    }

    /// <summary>
    /// Drops editor documents beyond the <paramref name="keep"/> most recent, except notes on screen.
    /// Call after a save, so released notes leave nothing in memory (their text reloads from disk on demand).
    /// </summary>
    public int Evict(int keep, IReadOnlyCollection<Note?> onScreen)
    {
        var released = 0;
        var index = 0;
        foreach (var id in _recent.ToList())
        {
            index++;
            if (index <= keep || onScreen.Any(n => n?.Id == id) || !_owners.TryGetValue(id, out var note) || note.Dirty) continue;
            _documents.Remove(id); _owners.Remove(id); _recent.Remove(id);
            note.Detach();
            released++;
        }
        return released;
    }

    public int CachedDocuments => _documents.Count;
}
