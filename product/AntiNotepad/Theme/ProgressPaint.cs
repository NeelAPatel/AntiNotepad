// Palette colors for progress indicators.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Names the semantic states of a progress indicator.</summary>
internal enum ProgressTone { Active, Paused, Error, Complete }

/// <summary>Calculates progress indicator colors.</summary>
internal static class ProgressPaint
{
    public static Color Tone(Palette p, ProgressTone t) => t == ProgressTone.Active ? BadgePaint.AccentMark(p) : BadgePaint.Mark(p, t switch { ProgressTone.Paused => BadgeColor.Alert, ProgressTone.Error => BadgeColor.Error, _ => BadgeColor.Success });
    public static IBrush Track(Palette p) => new SolidColorBrush(Color.FromArgb((byte)Math.Round(255 * (p.Dark ? .20 : .14) * p.Ink.A / 255.0), p.Ink.R, p.Ink.G, p.Ink.B));
    public static Color Lerp(Color a, Color b, double t) => Color.FromArgb(Channel(a.A, b.A, t), Channel(a.R, b.R, t), Channel(a.G, b.G, t), Channel(a.B, b.B, t));
    private static byte Channel(byte a, byte b, double t) => (byte)Math.Round(a + (b - a) * Math.Clamp(t, 0, 1));
}
