// Palette color calculations for status controls.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Calculates badge colors against the active palette.</summary>
internal static class BadgePaint
{
    private static readonly Color DarkInk = Color.FromRgb(0x1A, 0x1A, 0x1A);

    /// <summary>Reports whether a badge tone represents a signal state.</summary>
    internal static bool IsSignal(BadgeColor tone)
    {
        return tone is BadgeColor.Error or BadgeColor.Alert or BadgeColor.Success;
    }

    /// <summary>Returns the fixed chroma and hue used for a badge tone.</summary>
    internal static (double C, double H) Role(Palette palette, BadgeColor tone)
    {
        return tone switch
        {
            BadgeColor.Red => (.10, 27),
            BadgeColor.Orange => (.10, 52),
            BadgeColor.Yellow => (.13, 100),
            BadgeColor.Green => (.10, 150),
            BadgeColor.Blue => (.10, 250),
            BadgeColor.Purple => (.11, 305),
            BadgeColor.Error => (.23, 27),
            BadgeColor.Alert => (.19, 95),
            BadgeColor.Success => (.20, 150),
            _ => (0, 0)
        };
    }

    /// <summary>Searches lightness values until a color meets the requested condition.</summary>
    private static Color Search(double chroma, double hue, double start, double end, Func<Color, bool> meetsCondition)
    {
        var step = end >= start ? .01 : -.01;
        var last = Oklch.To(start, chroma, hue);
        for (var lightness = start; step > 0 ? lightness <= end : lightness >= end; lightness += step)
        {
            last = Oklch.To(lightness, chroma, hue);
            if (meetsCondition(last))
            {
                return last;
            }
        }
        return last;
    }

    /// <summary>Finds a strong badge fill and readable text for the selected tone.</summary>
    internal static (Color fill, Color ink) Solid(Palette palette, BadgeColor tone)
    {
        if (tone == BadgeColor.Gray)
        {
            var fill = Contrast.Over(palette.Ink, .72, palette.Surface);
            var ink = Contrast.Ratio(palette.Surface, fill) >= 4.5
                ? palette.Surface
                : Contrast.BestText(fill);
            return (fill, ink);
        }

        var (chroma, hue) = Role(palette, tone);
        if (tone is BadgeColor.Yellow or BadgeColor.Alert)
        {
            return (Oklch.To(palette.Dark ? .84 : .86, chroma, hue), DarkInk);
        }

        if (!palette.Dark)
        {
            var fill = Search(chroma, hue, .56, .30, color => Contrast.Ratio(Colors.White, color) >= 4.5);
            return (fill, Colors.White);
        }

        if (tone == BadgeColor.Error)
        {
            chroma = .16;
        }
        var darkFill = Search(
            chroma,
            hue,
            tone == BadgeColor.Error ? .72 : IsSignal(tone) ? .60 : .78,
            .92,
            color => Contrast.Ratio(DarkInk, color) >= 4.5);
        return (darkFill, DarkInk);
    }

    /// <summary>Finds a translucent badge fill and readable text for the selected tone.</summary>
    internal static (Color fill, Color ink) Translucent(Palette palette, BadgeColor tone)
    {
        if (tone == BadgeColor.Gray)
        {
            return (Contrast.Over(palette.Ink, palette.Dark ? .16 : .12, palette.Surface), palette.Ink);
        }

        var (chroma, hue) = Role(palette, tone);
        var baseColor = Oklch.To(palette.Dark ? .78 : tone == BadgeColor.Alert ? .88 : .56, chroma, hue);
        var opacity = tone == BadgeColor.Alert && !palette.Dark
            ? .62
            : IsSignal(tone)
                ? palette.Dark ? .32 : .26
                : palette.Dark ? .24 : .18;
        var fill = Contrast.Over(baseColor, opacity, palette.Surface);
        var ink = palette.Dark
            ? Search(chroma, hue, .80, .97, color => Contrast.Ratio(color, fill) >= 4.5)
            : Search(chroma, hue, .56, .22, color => Contrast.Ratio(color, fill) >= 4.5);
        return (fill, ink);
    }

    /// <summary>Selects the solid or translucent badge treatment.</summary>
    internal static (Color fill, Color ink) Face(Palette palette, BadgeColor tone, BadgeStyle style)
    {
        return style == BadgeStyle.Solid ? Solid(palette, tone) : Translucent(palette, tone);
    }

    /// <summary>Finds a tone color that reaches the contrast target for marks.</summary>
    internal static Color Mark(Palette palette, BadgeColor tone)
    {
        if (tone == BadgeColor.Gray)
        {
            return Contrast.EnsureOn(palette.Muted, palette.Surface, Contrast.Mark);
        }

        var (chroma, hue) = Role(palette, tone);
        return palette.Dark
            ? Search(chroma, hue, .72, .92, color => Contrast.Ratio(color, palette.Surface) >= 3)
            : Search(chroma, hue, .66, .30, color => Contrast.Ratio(color, palette.Surface) >= 3);
    }

    /// <summary>Finds a palette accent color that reaches the contrast target for marks.</summary>
    internal static Color AccentMark(Palette palette)
    {
        var (_, chroma, hue) = Oklch.From(palette.Accent);
        chroma = Math.Max(chroma, .12);
        return palette.Dark
            ? Search(chroma, hue, .72, .92, color => Contrast.Ratio(color, palette.Surface) >= 3)
            : Search(chroma, hue, .66, .30, color => Contrast.Ratio(color, palette.Surface) >= 3);
    }
}
