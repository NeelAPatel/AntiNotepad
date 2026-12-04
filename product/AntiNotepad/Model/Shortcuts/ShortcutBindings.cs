// Decides shortcut edits and keeps the latest reset available for undo.
namespace AntiNotepad.Model.Shortcuts;

internal enum ShortcutApply { Cleared, Refused, NeedsConfirm, Saved }

/// <summary>Owns shortcut edit decisions and reset undo state for one Settings window.</summary>
internal sealed class ShortcutBindings
{
    private Dictionary<string, string>? _undoOverrides, _resetOverrides;
    internal string? UndoTarget { get; private set; }

    /// <summary>Chooses the action for a recorded shortcut in its current context.</summary>
    internal static ShortcutApply Decide(string text, bool blocked, bool hasConflict) =>
        text.Length == 0 ? ShortcutApply.Cleared : blocked ? ShortcutApply.Refused :
        hasConflict ? ShortcutApply.NeedsConfirm : ShortcutApply.Saved;

    /// <summary>Saves a binding and optionally clears its previous owner.</summary>
    internal void Save(IDictionary<string, string> overrides, string id, string text, string defaultKey,
        string? clearId = null, string? clearDefaultKey = null)
    {
        ClearUndo();
        if (clearId is not null)
        {
            if (string.IsNullOrEmpty(clearDefaultKey)) overrides.Remove(clearId);
            else overrides[clearId] = "";
        }
        if (text == defaultKey) overrides.Remove(id);
        else overrides[id] = text;
    }

    /// <summary>Resets one binding and records its previous overrides when changed.</summary>
    internal void Reset(IDictionary<string, string> overrides, string id)
    {
        UndoTarget = overrides.ContainsKey(id) ? id : null;
        _undoOverrides = UndoTarget is null ? null : new(overrides, StringComparer.Ordinal);
        overrides.Remove(id);
        _resetOverrides = UndoTarget is null ? null : new(overrides, StringComparer.Ordinal);
    }

    /// <summary>Resets all bindings and records the previous overrides when changed.</summary>
    internal void ResetAll(IDictionary<string, string> overrides)
    {
        var previous = new Dictionary<string, string>(overrides, StringComparer.Ordinal);
        UndoTarget = previous.Count > 0 ? "all" : null;
        _undoOverrides = previous.Count > 0 ? previous : null;
        overrides.Clear();
        _resetOverrides = UndoTarget is null ? null : new(overrides, StringComparer.Ordinal);
    }

    /// <summary>Restores the last reset snapshot, if one is available.</summary>
    internal bool Undo(IDictionary<string, string> overrides)
    {
        var previous = _undoOverrides;
        ClearUndo();
        if (previous is null) return false;
        overrides.Clear();
        foreach (var (key, value) in previous) overrides[key] = value;
        return true;
    }

    /// <summary>Discards undo when the overrides no longer match the reset result.</summary>
    internal void ForgetIfChanged(IReadOnlyDictionary<string, string> current)
    {
        if (_resetOverrides is not null && (current.Count != _resetOverrides.Count
            || _resetOverrides.Any(pair => !current.TryGetValue(pair.Key, out var value) || value != pair.Value)))
            ClearUndo();
    }

    private void ClearUndo()
    {
        UndoTarget = null;
        _undoOverrides = null;
        _resetOverrides = null;
    }
}
