// Describes a wrapping multi-selection chip group and its callbacks.
namespace AntiNotepad.UI.Controls.Toggles;

/// <summary>Supplies chip labels, selected values, callback and accessible name.</summary>
internal sealed record ChipSpec
{
    public IReadOnlyList<string> Options { get; init; } = [];
    public IReadOnlyList<bool> Selected { get; init; } = [];
    public Action<int, bool>? Changed { get; init; }
    public string? Name { get; init; }
}
