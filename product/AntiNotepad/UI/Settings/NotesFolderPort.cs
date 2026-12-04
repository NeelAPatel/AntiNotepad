// Connects the folder workflow to the current notes session and settings host.
using AntiNotepad.Model.Notes;

namespace AntiNotepad.UI.Settings;

/// <summary>Supplies app operations to the notes-folder workflow.</summary>
internal sealed class NotesFolderPort(ISettingsHost host, NotesSession notes) : INotesFolderPort
{
    public string DataFolder => notes.DataFolder;
    public string? LocationError => notes.NotesLocationError;
    public string? SaveNotes()
    {
        host.Save();
        return notes.Store.LastError;
    }
    public bool TryMove(string target, out string message)
    {
        if (!notes.MoveNotes(target, out message, out var result)) return false;
        message = result!.OldCopy!.Message(result.FileCount);
        return true;
    }
    public bool TryUseOnNextStart(string target, out string message) => notes.UseFolderOnNextStart(target, out message);
}
