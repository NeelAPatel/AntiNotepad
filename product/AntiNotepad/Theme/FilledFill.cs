// Calculates accessible Filled button colors from an accent and palette mode.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Builds one rest, hover and pressed fill set without depending on UI controls.</summary>
internal static class FilledFill
{
    private static readonly Color Pink = Color.Parse("#D6409F");

    /// <summary>Returns the locked Filled states for one accent and mode.</summary>
    public static (Color RestFill, Color HoverFill, Color PressedFill) Calculate(Color accent, bool dark)
    {
        var start = dark && accent == Pink
            ? Mix(accent, Colors.White, ButtonTokens.FilledPinkStart)
            : dark ? accent : LightPastel(accent);
        var rest = Tune(start);
        return (rest, Mix(rest, Colors.White, ButtonTokens.FilledHover), Mix(rest, Colors.Black, ButtonTokens.FilledPressed));
    }

    /// <summary>Moves a light accent toward the approved pastel target in OKLCH.</summary>
    private static Color LightPastel(Color accent)
    {
        var color = ToOklch(accent);
        var chroma = Math.Min(color.C, ButtonTokens.FilledPastelChroma);
        return FromOklch(color with
        {
            L = color.L + Math.Max(0, ButtonTokens.FilledPastelLightness - color.L) * ButtonTokens.FilledPastelLift,
            C = color.C + (chroma - color.C) * ButtonTokens.FilledPastelLift,
        });
    }

    /// <summary>Lightens the rest color by the smallest locked step that keeps every state readable.</summary>
    private static Color Tune(Color start)
    {
        for (var step = 0; step <= 200; step++)
        {
            var rest = Mix(start, Colors.White, step * ButtonTokens.FilledTuneStep);
            var hover = Mix(rest, Colors.White, ButtonTokens.FilledHover);
            var pressed = Mix(rest, Colors.Black, ButtonTokens.FilledPressed);
            if (Contrast.Ratio(rest, ButtonTokens.FilledText) >= Contrast.Text
                && Contrast.Ratio(hover, ButtonTokens.FilledText) >= Contrast.Text
                && Contrast.Ratio(pressed, ButtonTokens.FilledText) >= Contrast.Text)
                return rest;
        }
        return Colors.White;
    }

    /// <summary>Mixes two sRGB colors and rounds channels like the locked color study.</summary>
    private static Color Mix(Color from, Color to, double amount) => Color.FromRgb(
        Channel(from.R, to.R, amount), Channel(from.G, to.G, amount), Channel(from.B, to.B, amount));

    /// <summary>Interpolates and rounds one byte channel using the reference's half-up rule.</summary>
    private static byte Channel(byte from, byte to, double amount) =>
        (byte)Math.Clamp(Math.Floor(from * (1 - amount) + to * amount + .5), 0, 255);

    /// <summary>Converts an sRGB color to OKLCH for the light-mode pastel lift.</summary>
    private static Oklch ToOklch(Color color)
    {
        var red = Linear(color.R / 255.0);
        var green = Linear(color.G / 255.0);
        var blue = Linear(color.B / 255.0);
        var l = Math.Cbrt(.4122214708 * red + .5363325363 * green + .0514459929 * blue);
        var m = Math.Cbrt(.2119034982 * red + .6806995451 * green + .1073969566 * blue);
        var s = Math.Cbrt(.0883024619 * red + .2817188376 * green + .6299787005 * blue);
        var lightness = .2104542553 * l + .793617785 * m - .0040720468 * s;
        var a = 1.9779984951 * l - 2.428592205 * m + .4505937099 * s;
        var b = .0259040371 * l + .7827717662 * m - .808675766 * s;
        return new Oklch(lightness, Math.Sqrt(a * a + b * b), Math.Atan2(b, a));
    }

    /// <summary>Converts an OKLCH color to sRGB while reducing chroma only when the target is out of gamut.</summary>
    private static Color FromOklch(Oklch color)
    {
        var chroma = color.C;
        for (var step = 0; step < 60; step++)
        {
            var rgb = FromOklchLinear(color with { C = chroma });
            if (InGamut(rgb)) return ToColor(rgb);
            chroma *= .97;
        }
        return ToColor(FromOklchLinear(color with { C = 0 }));
    }

    /// <summary>Converts OKLCH to unclamped linear RGB for gamut checking.</summary>
    private static (double R, double G, double B) FromOklchLinear(Oklch color)
    {
        var a = color.C * Math.Cos(color.H);
        var b = color.C * Math.Sin(color.H);
        var l = Math.Pow(color.L + .3963377774 * a + .2158037573 * b, 3);
        var m = Math.Pow(color.L - .1055613458 * a - .0638541728 * b, 3);
        var s = Math.Pow(color.L - .0894841775 * a - 1.291485548 * b, 3);
        return (
            4.0767416621 * l - 3.3077115913 * m + .2309699292 * s,
            -1.2684380046 * l + 2.6097574011 * m - .3413193965 * s,
            -.0041960863 * l - .7034186147 * m + 1.707614701 * s);
    }

    /// <summary>Checks whether the linear RGB result is within the study's gamut tolerance.</summary>
    private static bool InGamut((double R, double G, double B) color) =>
        color.R is >= -.0005 and <= 1.0005
        && color.G is >= -.0005 and <= 1.0005
        && color.B is >= -.0005 and <= 1.0005;

    /// <summary>Clamps an in-gamut linear RGB result and rounds it to sRGB bytes.</summary>
    private static Color ToColor((double R, double G, double B) color) => Color.FromRgb(
        SrgbByte(color.R), SrgbByte(color.G), SrgbByte(color.B));

    /// <summary>Converts a normalized linear channel to one rounded sRGB byte.</summary>
    private static byte SrgbByte(double value)
    {
        var linear = Math.Clamp(value, 0, 1);
        var channel = linear <= .0031308 ? 12.92 * linear : 1.055 * Math.Pow(linear, 1 / 2.4) - .055;
        return (byte)Math.Clamp(Math.Floor(channel * 255 + .5), 0, 255);
    }

    /// <summary>Converts a normalized sRGB channel to linear light.</summary>
    private static double Linear(double value) => value <= .04045 ? value / 12.92 : Math.Pow((value + .055) / 1.055, 2.4);

    /// <summary>Stores perceptual lightness, chroma and hue during conversion.</summary>
    private readonly record struct Oklch(double L, double C, double H);
}
