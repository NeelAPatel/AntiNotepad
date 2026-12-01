// Palette roles for Settings cards and rows.
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Calculates the palette colors used by Settings controls.</summary>
internal static class SettingsPaint
{
    /// <summary>Paints the card hairline from the palette's ink role.</summary>
    public static SolidColorBrush Line(Palette p) => RowPaint.Brush(p.Ink, p.Dark ? SettingsTokens.LineDark : SettingsTokens.LineLight);
    /// <summary>Paints a card surface over the current palette.</summary>
    public static SolidColorBrush Card(Palette p) => RowPaint.Brush(p.Surface, Paint.CardSurface(p.Dark));
    /// <summary>Paints a subdued band for nested Settings rows.</summary>
    public static SolidColorBrush Band(Palette p) => RowPaint.Brush(p.Ink, p.Dark ? Paint.RowWash(true) : SettingsTokens.SubRowLight);
    /// <summary>Paints a row's rest, hover or pressed wash.</summary>
    public static SolidColorBrush Wash(Palette p, bool hover, bool pressed) => RowPaint.Brush(p.Ink, pressed ? RowPaint.PressedAlpha(p) : hover ? RowPaint.HoverAlpha(p) : 0);
    /// <summary>Paints the shared Settings focus ring.</summary>
    public static SolidColorBrush Ring(Palette p) => RowPaint.Brush(p.Ink, Paint.FocusBorder);
    /// <summary>Returns accessible primary text for the card surface.</summary>
    public static Color Title(Palette p) => Contrast.EnsureOn(p.Ink, p.Surface, Contrast.Text);
    /// <summary>Returns accessible secondary text for the card surface.</summary>
    public static Color Muted(Palette p) => Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Text);
    /// <summary>Returns accessible mark color for the card surface.</summary>
    public static Color Chevron(Palette p) => Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Mark);
    /// <summary>Preserves a color's RGB values while clearing its alpha.</summary>
    public static Color Clear(Color c) => Color.FromArgb(0, c.R, c.G, c.B);
    /// <summary>Interpolates the full color, including alpha, for smooth tile fades.</summary>
    public static Color Mix(Color from, Color to, double amount) => Color.FromArgb(
        (byte)Math.Round(from.A + (to.A - from.A) * amount),
        (byte)Math.Round(from.R + (to.R - from.R) * amount),
        (byte)Math.Round(from.G + (to.G - from.G) * amount),
        (byte)Math.Round(from.B + (to.B - from.B) * amount));
}
