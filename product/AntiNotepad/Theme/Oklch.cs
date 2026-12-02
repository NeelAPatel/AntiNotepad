// Palette color calculations for status controls.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Converts between sRGB and gamut-mapped OKLCH colors.</summary>
internal static class Oklch
{
    /// <summary>Converts an sRGB channel value to linear light.</summary>
    private static double Lin(double channel)
    {
        channel /= 255;
        return channel <= .04045
            ? channel / 12.92
            : Math.Pow((channel + .055) / 1.055, 2.4);
    }

    /// <summary>Converts linear light to a rounded sRGB channel value.</summary>
    private static byte Gam(double light)
    {
        var channel = light <= .0031308
            ? 12.92 * light
            : 1.055 * Math.Pow(light, 1 / 2.4) - .055;
        return (byte)Math.Round(Math.Clamp(channel, 0, 1) * 255);
    }

    /// <summary>Converts an sRGB color to its lightness, chroma and hue components.</summary>
    internal static (double L, double C, double H) From(Color color)
    {
        var red = Lin(color.R);
        var green = Lin(color.G);
        var blue = Lin(color.B);
        var l = Math.Cbrt(.4122214708 * red + .5363325363 * green + .0514459929 * blue);
        var m = Math.Cbrt(.2119034982 * red + .6806995451 * green + .1073969566 * blue);
        var s = Math.Cbrt(.0883024619 * red + .2817188376 * green + .6299787005 * blue);
        var lightness = .2104542553 * l + .7936177850 * m - .0040720468 * s;
        var a = 1.9779984951 * l - 2.4285922050 * m + .4505937099 * s;
        var b = .0259040371 * l + .7827717662 * m - .8086757660 * s;
        var chroma = Math.Sqrt(a * a + b * b);
        var hue = (Math.Atan2(b, a) * 180 / Math.PI + 360) % 360;
        return (lightness, chroma, hue);
    }

    /// <summary>Converts OKLCH components to linear RGB and reports gamut fit.</summary>
    private static (double r, double g, double b, bool ok) Raw(double lightness, double chroma, double hue)
    {
        var a = chroma * Math.Cos(hue * Math.PI / 180);
        var b = chroma * Math.Sin(hue * Math.PI / 180);
        var l = Math.Pow(lightness + .3963377774 * a + .2158037573 * b, 3);
        var m = Math.Pow(lightness - .1055613458 * a - .0638541728 * b, 3);
        var s = Math.Pow(lightness - .0894841775 * a - 1.2914855480 * b, 3);
        var red = 4.0767416621 * l - 3.3077115913 * m + .2309699292 * s;
        var green = -1.2684380046 * l + 2.6097574011 * m - .3413193965 * s;
        var blue = -.0041960863 * l - .7034186147 * m + 1.7076147010 * s;
        var inGamut = red is >= -.0005 and <= 1.0005
            && green is >= -.0005 and <= 1.0005
            && blue is >= -.0005 and <= 1.0005;
        return (red, green, blue, inGamut);
    }

    /// <summary>Maps an OKLCH color into sRGB by reducing chroma as needed.</summary>
    internal static Color To(double lightness, double chroma, double hue)
    {
        for (var i = 0; i < 60; i++)
        {
            var (red, green, blue, inGamut) = Raw(lightness, chroma, hue);
            if (inGamut)
            {
                return Color.FromRgb(Gam(red), Gam(green), Gam(blue));
            }
            chroma *= .94;
        }

        var (fallbackRed, fallbackGreen, fallbackBlue, _) = Raw(lightness, 0, hue);
        return Color.FromRgb(Gam(fallbackRed), Gam(fallbackGreen), Gam(fallbackBlue));
    }
}
