// Calculates the layered row colors without creating controls or brushes.
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Returns the tint, wash, and contrast colors used by selectable rows.</summary>
internal static class RowPaint
{
    public static double HoverAlpha(Palette p) => p.Dark ? ButtonTokens.InkHoverDark : ButtonTokens.InkHoverLight;
    public static double PressedAlpha(Palette p) => p.Dark ? ButtonTokens.InkPressedDark : ButtonTokens.InkPressedLight;
    public static double SelectedAlpha(Palette p) => Paint.SelectedTint(p.Dark);

    /// <summary>Composites selection tint under the independent pointer wash.</summary>
    public static Color Surface(Palette p, bool selected, bool hovered, bool pressed)
    {
        var tint = Contrast.Over(p.Accent, selected ? SelectedAlpha(p) : 0, p.Surface);
        var wash = pressed ? PressedAlpha(p) : hovered ? HoverAlpha(p) : 0;
        return Contrast.Over(p.Ink, wash, tint);
    }

    /// <summary>Returns an alpha-color brush so BrushTransition fades the intended color.</summary>
    public static SolidColorBrush Brush(Color color, double alpha) => new(WithAlpha(color, alpha));

    /// <summary>Applies a state strength to the source color's alpha channel.</summary>
    public static Color WithAlpha(Color color, double alpha) => Color.FromArgb(
        (byte)Math.Round(color.A * Math.Clamp(alpha, 0, 1)), color.R, color.G, color.B);

    public static Color CheckInk(Palette p, bool hovered, bool pressed) =>
        Contrast.EnsureOn(p.Accent, Surface(p, true, hovered, pressed), Contrast.Mark);

    public static Color TextInk(Palette p, bool enabled, bool selected = false, bool hovered = false, bool pressed = false) => enabled
        ? ControlContrast.Text(p.Ink, Surface(p, selected, hovered, pressed))
        : Contrast.Over(p.Ink, ListTokens.DisabledInk, p.Surface);
}
