// Owns the Storage page's notes-folder decisions and state.
namespace AntiNotepad.Model.Notes;

/// <summary>Provides the app operations needed to change the notes folder.</summary>
internal interface INotesFolderPort
{
    string DataFolder { get; }
    string? SaveNotes();
    bool TryMove(string target, out string message);
    string? LocationError { get; }
    bool TryUseOnNextStart(string target, out string message);
}

/// <summary>Tracks folder selection and coordinates safe moves and next-start changes.</summary>
internal sealed class NotesFolderWorkflow
{
    internal string? Pending { get; private set; }
    internal string? Error { get; private set; }
    internal string? Success { get; private set; }
    internal string? Notice { get; private set; }
    internal bool RestartPending { get; private set; }

    /// <summary>Selects a different folder and clears prior messages.</summary>
    internal bool Choose(string? picked, string currentFolder)
    {
        if (string.IsNullOrWhiteSpace(picked)) return false;
        var folder = Path.GetFullPath(picked);
        if (SamePath(folder, currentFolder)) return false;
        Pending = folder;
        Error = null;
        Success = null;
        Notice = null;
        RestartPending = false;
        return true;
    }

    /// <summary>Records a folder picker failure.</summary>
    internal void ChooseFailed(string message) => Error = "Couldn't choose a notes folder · " + message;

    /// <summary>Saves notes before attempting the move.</summary>
    internal void Move(INotesFolderPort port, string target)
    {
        if (port.SaveNotes() is { } saveError)
        {
            Error = "Couldn't save notes · " + saveError;
            return;
        }
        if (!port.TryMove(target, out var message))
        {
            Error = message;
            Notice = null;
            return;
        }
        Pending = null;
        Error = null;
        Success = message;
        Notice = port.LocationError;
    }

    /// <summary>Sets the folder to use after the next start.</summary>
    internal void UseFolder(INotesFolderPort port, string target)
    {
        if (port.TryUseOnNextStart(target, out var message))
        {
            Error = null;
            Success = message;
            Notice = null;
            RestartPending = true;
        }
        else
        {
            Error = message;
            Success = null;
            Notice = null;
            RestartPending = false;
        }
        Pending = null;
    }

    /// <summary>Cancels a pending selection and clears its errors and notice.</summary>
    internal void Cancel()
    {
        Pending = null;
        Error = null;
        Notice = null;
        RestartPending = false;
    }

    private static bool SamePath(string left, string right) => string.Equals(
        Path.GetFullPath(left).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
        Path.GetFullPath(right).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
        StringComparison.OrdinalIgnoreCase);
}
