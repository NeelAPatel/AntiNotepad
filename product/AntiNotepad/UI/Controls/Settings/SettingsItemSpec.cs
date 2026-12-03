// Describes a row in a Settings card.
using Avalonia.Controls;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Chooses whether the whole row performs an action.</summary>
internal enum SettingsItemKind { Plain, Navigate, Expand }

/// <summary>Supplies Settings row content and behavior.</summary>
internal sealed record SettingsItemSpec
{
    public Icon? Icon { get; init; }
    public Control? IconControl { get; init; }
    public string Title { get; init; } = "";
    public string? Description { get; init; }
    public Control? Trailing { get; init; }
    public string? Value { get; init; }
    public SettingsItemKind Kind { get; init; }
    public bool Disabled { get; init; }
    public bool IconSlot { get; init; } = true;
    public string? Name { get; init; }
    public string? Key { get; init; }
}
