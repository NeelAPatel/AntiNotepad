// Toast geometry and paint strengths.
using Avalonia;
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Names the approved transient message dimensions and paint.</summary>
internal static class ToastTokens
{
    public const double TextMaxWidth = ChromeTokens.Size.ToastTextMaxWidth;
    public const double MinHeight = 40, CellMinWidth = 40, IconSize = 20;
    public static Color Shadow(bool dark) => Color.FromArgb(dark ? ChromeTokens.PillShadowDarkAlpha : ChromeTokens.PillShadowLightAlpha, 0, 0, 0);
    public static CornerRadius EndRadius => new(0, Shape.Card, Shape.Card, 0);
    public const double MaxWidth = ChromeTokens.Size.ToastMaxWidth + 2 * CellMinWidth;
    public const double TimeBarRadius = TimeBarHeight / 2;
    public const double DividerAlpha = .24, Tint = .16, TimeBarHeight = 3, TimeBarInset = Space.S;
}
