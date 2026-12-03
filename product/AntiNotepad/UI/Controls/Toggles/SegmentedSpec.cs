// Describes option labels, selection and optional prior indicator geometry.
using Avalonia;

namespace AntiNotepad.UI.Controls.Toggles;

/// <summary>Supplies the options, selected index, callback and transition seed for a selector.</summary>
internal sealed record SegmentedSpec
{
    public IReadOnlyList<string> Options { get; init; } = [];
    public int Selected { get; init; }
    public Action<int>? Changed { get; init; }
    public string? Name { get; init; }
    public Rect? InitialPosition { get; init; }
}
