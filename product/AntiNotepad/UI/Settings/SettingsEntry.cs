// Holds searchable Settings entries before their library controls are built.
using Avalonia.Controls;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Settings;

/// <summary>Identifies a primary Settings row or a nested row.</summary>
internal enum SettingsEntryKind { Row, Sub }

/// <summary>Neutral Settings content collected before its library controls are built.</summary>
internal sealed record SettingsEntry(
    string Tag,
    SettingsEntryKind Kind,
    SettingsItemSpec? Item = null,
    string? SubTitle = null,
    Control? SubControl = null,
    bool Wide = false,
    string? ExpanderKey = null,
    IReadOnlyList<SettingsEntry>? Children = null,
    string? Key = null)
{
    /// <summary>Stores the entries represented by a Settings card.</summary>
    internal sealed record CardTag(IReadOnlyList<SettingsEntry> Entries);
}

