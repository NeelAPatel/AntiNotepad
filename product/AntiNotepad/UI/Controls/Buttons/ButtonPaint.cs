// Calculates button face colors without creating controls or brushes.
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Buttons;

/// <summary>Returns the fill, content ink and stroke for one button style and state.</summary>
internal static class ButtonPaint
{
    /// <summary>Calculates the palette colors for one appearance and state.</summary>
    public static (Color Fill, Color Ink, Color Stroke) Face(ButtonStyle style, ButtonState state, Palette palette)
    {
        var fill = style switch
        {
            ButtonStyle.Filled => Filled(palette, state),
            ButtonStyle.Tonal => Alpha(palette.Accent, TonalAlpha(palette.Dark, state)),
            _ => Alpha(palette.Ink, InkAlpha(palette.Dark, state)),
        };
        var under = Contrast.Over(fill, fill.A / 255.0, palette.Surface);
        var ink = style == ButtonStyle.Filled
            ? Contrast.OnAccent(palette)
            : Contrast.EnsureOn(palette.Ink, under, Contrast.Text);
        var stroke = style switch
        {
            ButtonStyle.Outlined => palette.Faint,
            ButtonStyle.Filled when state == ButtonState.Selected => Contrast.BestText(under),
            ButtonStyle.Tonal when state == ButtonState.Selected => Contrast.EnsureOn(palette.Accent, under, Contrast.Mark),
            _ => Colors.Transparent,
        };
        return (fill, ink, stroke);
    }

    /// <summary>Composites a face fill over its surface for contrast checks.</summary>
    public static Color SurfaceFill(ButtonStyle style, ButtonState state, Palette palette)
    {
        var fill = Face(style, state, palette).Fill;
        return Contrast.Over(fill, fill.A / 255.0, palette.Surface);
    }

    /// <summary>Mixes the accent away from its selected text color by the locked state amount.</summary>
    private static Color Filled(Palette palette, ButtonState state)
    {
        var amount = state switch
        {
            ButtonState.Hover => ButtonTokens.FilledHover,
            ButtonState.Pressed or ButtonState.Selected => ButtonTokens.FilledPressed,
            _ => ButtonTokens.FilledRest,
        };
        var ink = Contrast.OnAccent(palette);
        var awayFromInk = Contrast.Luminance(ink) > .5 ? Colors.Black : Colors.White;
        return Contrast.Over(awayFromInk, amount, palette.Accent);
    }

    /// <summary>Returns the ink-wash alpha for a plain or outlined state.</summary>
    private static double InkAlpha(bool dark, ButtonState state) => state switch
    {
        ButtonState.Hover => dark ? ButtonTokens.InkHoverDark : ButtonTokens.InkHoverLight,
        ButtonState.Pressed => dark ? ButtonTokens.InkPressedDark : ButtonTokens.InkPressedLight,
        ButtonState.Selected => dark ? ButtonTokens.InkSelectedDark : ButtonTokens.InkSelectedLight,
        _ => ButtonTokens.InkRest,
    };

    /// <summary>Returns the accent-wash alpha for a tonal state.</summary>
    private static double TonalAlpha(bool dark, ButtonState state) => state switch
    {
        ButtonState.Hover => dark ? ButtonTokens.TonalHoverDark : ButtonTokens.TonalHoverLight,
        ButtonState.Pressed => dark ? ButtonTokens.TonalPressedDark : ButtonTokens.TonalPressedLight,
        ButtonState.Selected => ButtonTokens.TonalSelected,
        _ => dark ? ButtonTokens.TonalRestDark : ButtonTokens.TonalRestLight,
    };

    /// <summary>Applies a wash strength to a color without changing its hue.</summary>
    private static Color Alpha(Color color, double amount) => Color.FromArgb(
        (byte)Math.Round(color.A * amount), color.R, color.G, color.B);
}
