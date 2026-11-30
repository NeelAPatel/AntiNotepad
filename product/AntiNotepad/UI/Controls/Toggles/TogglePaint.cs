// Calculates switch, segment and chip colors without creating controls or brushes.
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Toggles;

/// <summary>Returns palette colors and opacity values used by selection controls.</summary>
internal static class TogglePaint
{
    /// <summary>Returns the switch track fill for its selected and pointer state.</summary>
    public static Color SwitchFill(Palette p, bool selected, double level)
    {
        if (selected)
        {
            var amount = level <= 1
                ? ToggleTokens.FilledHover * level
                : ToggleTokens.FilledHover + (ToggleTokens.FilledPressed - ToggleTokens.FilledHover) * (level - 1);
            return Contrast.Over(p.Dark ? Colors.White : Colors.Black, amount, p.Accent);
        }

        var wash = level <= 1
            ? ToggleTokens.Hover(p.Dark) * level
            : ToggleTokens.Hover(p.Dark) + (ToggleTokens.Pressed(p.Dark) - ToggleTokens.Hover(p.Dark)) * (level - 1);
        return Contrast.Over(p.Ink, wash, p.Surface);
    }

    /// <summary>Returns the shared accent tint behind selected segments.</summary>
    public static Color SelectedTint(Palette p, SegmentedSpec spec) => Accent(p, Paint.SelectedTint(p.Dark));

    /// <summary>Returns the shared accent tint behind selected chips.</summary>
    public static Color SelectedTint(Palette p, ChipSpec spec) => Accent(p, Paint.SelectedTint(p.Dark));

    /// <summary>Returns the label color after checking it against the selected tint and current wash.</summary>
    public static Color OptionInk(Palette p, bool selected, double washAlpha = 0, double tintOpacity = -1)
    {
        var tint = tintOpacity < 0 ? (selected ? 1 : 0) : tintOpacity;
        var surface = Contrast.Over(p.Accent, Paint.SelectedTint(p.Dark) * tint, p.Surface);
        surface = Contrast.Over(p.Ink, washAlpha, surface);
        return Contrast.EnsureOn(selected ? p.Ink : p.Muted, surface, Contrast.Text);
    }

    /// <summary>Returns the switch border with enough contrast against the control surface.</summary>
    public static Color SwitchBorder(Palette p, UiToggleSpec spec, bool selected) =>
        Contrast.EnsureOn(selected ? p.Accent : p.Muted, p.Surface, Contrast.Mark);

    /// <summary>Returns a thumb color that stays visible against its track.</summary>
    public static Color SwitchKnob(Palette p, bool selected, double level) =>
        Contrast.EnsureOn(selected ? p.Canvas : p.Muted, SwitchFill(p, selected, level), Contrast.Mark);

    /// <summary>Returns whether the resting and selected text colors retain their minimum contrast.</summary>
    public static bool HasOptionContrast(Palette p, bool selected, double washAlpha = 0, double tintOpacity = -1)
    {
        var tint = tintOpacity < 0 ? (selected ? 1 : 0) : tintOpacity;
        var surface = Contrast.Over(p.Accent, Paint.SelectedTint(p.Dark) * tint, p.Surface);
        surface = Contrast.Over(p.Ink, washAlpha, surface);
        return Contrast.Ratio(OptionInk(p, selected, washAlpha, tint), surface) >= Contrast.Text;
    }

    /// <summary>Returns the opacity used for the whole control as it becomes disabled.</summary>
    public static double DisabledOpacity(double amount) => 1 - amount * (1 - Paint.DisabledIcon);

    /// <summary>Blends two colors for a disabled fade or animated fill.</summary>
    public static Color Mix(Color from, Color to, double amount) => Color.FromArgb(
        Channel(from.A, to.A, amount), Channel(from.R, to.R, amount), Channel(from.G, to.G, amount), Channel(from.B, to.B, amount));

    private static Color Accent(Palette p, double amount) => Color.FromArgb(
        (byte)Math.Round(p.Accent.A * amount), p.Accent.R, p.Accent.G, p.Accent.B);

    private static byte Channel(byte from, byte to, double amount) =>
        (byte)Math.Round(from + (to - from) * Math.Clamp(amount, 0, 1));
}
