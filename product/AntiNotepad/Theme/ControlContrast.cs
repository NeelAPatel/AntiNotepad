// One switch for library control colors: lab raw colors by default, stricter contrast when Strict is on.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Chooses between the lab's raw control colors and colors adjusted to 4.5:1 text and 3:1 marks.</summary>
internal static class ControlContrast
{
    /// <summary>True keeps the stricter contrast paths; false (default) uses the lab colors as designed.</summary>
    public static bool Strict { get; set; }

    /// <summary>Returns text color: raw, or moved to 4.5:1 on the surface when Strict.</summary>
    public static Color Text(Color fg, Color bg) => Strict ? Contrast.EnsureOn(fg, bg, Contrast.Text) : fg;

    /// <summary>Returns a mark or outline color: raw, or moved to 3:1 on the surface when Strict.</summary>
    public static Color Mark(Color fg, Color bg) => Strict ? Contrast.EnsureOn(fg, bg, Contrast.Mark) : fg;

    /// <summary>Returns placeholder color: 3:1 as the lab does, or 4.5:1 when Strict.</summary>
    public static Color Placeholder(Color faint, Color bg) => Contrast.EnsureOn(faint, bg, Strict ? Contrast.Text : Contrast.Mark);
}
