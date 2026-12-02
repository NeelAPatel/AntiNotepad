// Dialog geometry and paint strengths.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Names the approved modal card dimensions and paint.</summary>
internal static class DialogTokens
{
    public const double MinWidth = 280, MaxWidth = 420, OpenScale = .97;
    public const double ScrimLight = .32, ScrimDark = .55;
    public const byte ShadowLight = 70, ShadowDark = 150;
    public static Color Shadow(bool dark) => Color.FromArgb(dark ? ShadowDark : ShadowLight, 0, 0, 0);
    public const double ButtonTopMargin = Space.Xl - Space.S;
}
