// Tracks and closes one displayed dialog.
namespace AntiNotepad.UI.Controls.Dialogs;

/// <summary>Lets a caller close a dialog and inspect whether it remains attached.</summary>
internal sealed class DialogHandle
{
    private readonly Action<bool> _close;
    private readonly Func<bool> _isOpen;

    /// <summary>Connects the caller to one dialog's lifetime.</summary>
    internal DialogHandle(Func<bool> isOpen, Action<bool> close)
    {
        _isOpen = isOpen;
        _close = close;
    }

    public bool IsOpen => _isOpen();

    /// <summary>Closes the dialog without reporting a choice to its caller.</summary>
    public void Close(bool instant = false) => _close(instant);
}
