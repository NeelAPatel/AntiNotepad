// Describes a flyout item without referring to editor or settings models.
using AntiNotepad;

namespace AntiNotepad.UI.Controls.Menus;

/// <summary>Supplies neutral menu text, icon, action, enabled state, and children.</summary>
internal sealed record MenuSpec(
    string? Header,
    string? Keys = null,
    Icon? Icon = null,
    Action? Click = null,
    bool Enabled = true,
    IReadOnlyList<MenuSpec>? Children = null)
{
    public static readonly MenuSpec Separator = new((string?)null);
}
