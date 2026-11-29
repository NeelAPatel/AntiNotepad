// Shared tooltip card geometry and typography.
using Avalonia;

namespace AntiNotepad.Theme;

/// <summary>Names the dimensions used by every custom tooltip card.</summary>
internal static class TooltipTokens
{
    public const double MaxWidth = 320;
    public const double ShadowRoom = 8;
    public const double PopupTopRoom = 2;
    public const double AnchorGap = 4;
    public const double ShortcutColumnWidth = 40;
    public const double ShortcutGap = 16;
    public const double PopupChromeRadius = 0;
    public const byte ShadowRgb = 0;
    public const double ShadowBlur = Shape.DropdownShadowBlur / 2;
    public static readonly Thickness Padding = new(10, 6, 10, 7);
}
