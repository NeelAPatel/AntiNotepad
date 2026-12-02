// Configuration for a noninteractive status badge.
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Status;

/// <summary>Names the available badge shapes.</summary>
internal enum BadgeKind { Dot, Count, Label }

/// <summary>Supplies the content and appearance of one badge.</summary>
internal sealed record BadgeSpec
{
    public BadgeKind Kind { get; init; }
    public BadgeColor Color { get; init; }
    public BadgeStyle Style { get; init; } = BadgeStyle.Solid;
    public string? Label { get; init; }
    public string? Name { get; init; }
    public int Count { get; init; }
    public static BadgeSpec Dot(BadgeColor color) => new() { Kind = BadgeKind.Dot, Color = color };
    public static BadgeSpec CountBadge(BadgeColor color, int count) => new() { Kind = BadgeKind.Count, Color = color, Count = count };
    public static BadgeSpec LabelBadge(BadgeColor color, string label) => new() { Kind = BadgeKind.Label, Color = color, Label = label };
}
