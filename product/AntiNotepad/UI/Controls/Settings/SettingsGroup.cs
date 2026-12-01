// Creates a clipped Settings card and its separators.
using Avalonia;
using Avalonia.Controls;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Wraps Settings rows in a clipped card that can morph its height.</summary>
internal sealed class SettingsGroup : Border
{
    private Anim.Handle? _morph;

    /// <summary>Builds the separator shared by card rows and expander bodies.</summary>
    public static Border Hairline(Palette p) => new() { Height = Shape.Thin, Background = SettingsPaint.Line(p), IsHitTestVisible = false };

    /// <summary>Builds a card whose content and separators share one clipped surface.</summary>
    public static SettingsGroup Make(Palette p, params Control[] items)
    {
        var stack = new StackPanel();
        foreach (var item in items)
        {
            if (stack.Children.Count > 0) stack.Children.Add(Hairline(p));
            stack.Children.Add(item);
        }
        return new SettingsGroup { Background = SettingsPaint.Card(p), BorderBrush = SettingsPaint.Line(p), BorderThickness = new Thickness(Shape.Thin), CornerRadius = new CornerRadius(Shape.Card), ClipToBounds = true, Child = stack };
    }

    /// <summary>Measures the natural card height while letting expanded bodies measure their full content.</summary>
    internal double MeasureNaturalHeight(out Dictionary<string, double> bodyHeights)
    {
        var priorHeight = Height;
        var bodies = (Child as StackPanel)?.Children.OfType<SettingsExpander>()
            .Where(expander => expander.Body.IsVisible).ToArray() ?? [];
        var priorBodyHeights = bodies.Select(expander => expander.Body.Height).ToArray();
        foreach (var expander in bodies)
        {
            expander.Body.Height = double.NaN;
            expander.Body.InvalidateMeasure();
            expander.InvalidateMeasure();
        }
        Height = double.NaN;
        InvalidateMeasure();
        (Child as StackPanel)?.InvalidateMeasure();
        Measure(new Size(Math.Max(1, Bounds.Width), double.PositiveInfinity));
        var natural = DesiredSize.Height;
        bodyHeights = bodies.Where(expander => expander.Key is not null)
            .ToDictionary(expander => expander.Key!, expander => expander.MeasureNaturalBodyHeight(), StringComparer.Ordinal);
        Height = priorHeight;
        for (var i = 0; i < bodies.Length; i++) bodies[i].Body.Height = priorBodyHeights[i];
        InvalidateMeasure();
        return natural;
    }

    /// <summary>Starts a clipped height tween and returns the card to natural sizing when it ends.</summary>
    internal void AnimateHeight(double from, double to)
    {
        _morph?.Cancel();
        Height = from;
        if (Math.Abs(from - to) < 0.01) { Height = double.NaN; return; }
        var growing = to > from;
        _morph = Anim.Run(this, growing ? MotionTokens.Win11Fast : MotionTokens.Win11Faster,
            amount => Height = InterpolateHeight(from, to, amount),
            () => Height = double.NaN,
            easing: growing ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Stops an outgoing card tween without changing its current measured height.</summary>
    internal void CancelMorph() => _morph?.Cancel();

    /// <summary>Interpolates the requested height for both the live tween and capability checks.</summary>
    internal static double InterpolateHeight(double from, double to, double amount) => from + (to - from) * amount;
}
