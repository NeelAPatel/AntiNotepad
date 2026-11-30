// Pure field paint calculations for state washes, readable text and disabled colors.
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Calculates field colors without constructing or changing controls.</summary>
internal static class FieldPaint
{
    public static double Wash(Palette p, double level) => level <= 1 ? ToggleTokens.Hover(p.Dark) * level : ToggleTokens.Hover(p.Dark) + (ToggleTokens.Pressed(p.Dark) - ToggleTokens.Hover(p.Dark)) * (level - 1);
    public static Color DisabledFill(Palette p) => Contrast.Over(p.Ink, FieldTokens.DisabledFill, p.Surface);
    /// <summary>Composites the enabled face in the same order as its state layers.</summary>
    public static Color Surface(Palette p, double hover, double error = 0) =>
        Contrast.Over(p.Error, FieldTokens.ErrorWash * error, Contrast.Over(p.Ink, Wash(p, hover), p.Surface));

    /// <summary>Keeps editable, placeholder and helper text readable over the current face.</summary>
    public static Color TextInk(Palette p, Color preferred, double hover, double error = 0) =>
        Contrast.EnsureOn(preferred, Surface(p, hover, error), Contrast.Text);

    /// <summary>Keeps field outlines and focus lines visible over every enabled face state.</summary>
    public static Color MarkInk(Palette p, Color preferred, double hover, double error = 0) =>
        Contrast.EnsureOn(preferred, Surface(p, hover, error), Contrast.Mark);

    public static double DisabledOpacity(double amount) => 1 - amount * (1 - Paint.DisabledIcon);
    public static Color Mix(Color a, Color b, double t) => Color.FromArgb(L(a.A, b.A, t), L(a.R, b.R, t), L(a.G, b.G, t), L(a.B, b.B, t));
    private static byte L(byte a, byte b, double t) => (byte)Math.Round(a + (b - a) * Math.Clamp(t, 0, 1));
}
