// Tracks a run of failed saves and its next automatic attempt.
namespace AntiNotepad.Model;

/// <summary>Backs off failed writes and remembers whether their warning has been shown.</summary>
internal sealed class SaveRetry
{
    private int _waitMs;
    internal long? Deadline { get; private set; }
    internal bool Warned { get; set; }
    internal bool Failing { get; private set; }

    internal void Failed(long now, int delayMs)
    {
        var cap = Math.Max(5000, delayMs);
        _waitMs = Failing ? (int)Math.Min(cap, (long)_waitMs * 2) : delayMs;
        Failing = true;
        Deadline = now + _waitMs;
    }

    internal void Attempting() => Deadline = null;

    internal void Succeeded()
    {
        Failing = false;
        Warned = false;
        Deadline = null;
        _waitMs = 0;
    }
}
