// Lifetime handle for a displayed toast.
namespace AntiNotepad.UI.Controls.Dialogs;

/// <summary>Lets a caller dismiss a toast and inspect its lifetime.</summary>
internal sealed class ToastHandle
{
    private readonly Action _dismiss;
    private readonly Action _dismissImmediately;
    private readonly Func<bool> _isOpen;
    private readonly Func<bool> _isPaused;

    internal ToastHandle(Action dismiss, Action dismissImmediately, Func<bool> isOpen, Func<bool> isPaused)
    {
        _dismiss = dismiss;
        _dismissImmediately = dismissImmediately;
        _isOpen = isOpen;
        _isPaused = isPaused;
    }

    public bool IsOpen => _isOpen();

    /// <summary>Reports whether pointer or keyboard focus has paused the toast timer.</summary>
    internal bool IsPaused => _isPaused();
    public void Dismiss() => _dismiss();

    /// <summary>Removes the toast without its closing fade.</summary>
    internal void DismissImmediately() => _dismissImmediately();
}
