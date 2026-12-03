// Describes a switch value, callback, accessible name and hit height.
namespace AntiNotepad.UI.Controls.Toggles;

/// <summary>Supplies the state and callback needed to build one switch.</summary>
internal sealed record UiToggleSpec
{
    public bool Value { get; init; }
    public Action<bool>? Changed { get; init; }
    public string? Name { get; init; }
    public double HitHeight { get; init; } = AntiNotepad.Theme.ToggleTokens.HitHeight;
}
