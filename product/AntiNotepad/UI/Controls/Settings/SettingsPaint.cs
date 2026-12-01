// Palette roles for Settings cards and rows.
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Calculates the palette colors used by Settings controls.</summary>
internal static class SettingsPaint
{
    public static SolidColorBrush Line(Palette p) => RowPaint.Brush(p.Ink, p.Dark ? SettingsTokens.LineDark : SettingsTokens.LineLight);
    public static SolidColorBrush Card(Palette p) => RowPaint.Brush(p.Surface, Paint.CardSurface(p.Dark));
    public static SolidColorBrush Band(Palette p) => RowPaint.Brush(p.Ink, p.Dark ? Paint.RowWash(true) : SettingsTokens.SubRowLight);
    public static SolidColorBrush Wash(Palette p, bool hover, bool pressed) => RowPaint.Brush(p.Ink, pressed ? RowPaint.PressedAlpha(p) : hover ? RowPaint.HoverAlpha(p) : 0);
    public static SolidColorBrush Ring(Palette p) => RowPaint.Brush(p.Ink, Paint.FocusBorder);
    public static Color Title(Palette p) => Contrast.EnsureOn(p.Ink, p.Surface, Contrast.Text);
    public static Color Muted(Palette p) => Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Text);
    public static Color Chevron(Palette p) => Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Mark);
    public static Color Clear(Color c) => Color.FromArgb(0, c.R, c.G, c.B);
}
