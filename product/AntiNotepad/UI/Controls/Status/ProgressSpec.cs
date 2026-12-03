// Configuration shared by progress indicators.
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Status;

/// <summary>Supplies the initial size and accessible name of a progress indicator.</summary>
internal sealed record ProgressSpec
{
    public double Width { get; init; } = BadgeTokens.BarWidth;
    public string Name { get; init; } = "Progress";
}
