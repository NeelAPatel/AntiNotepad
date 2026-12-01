// Shared Fluent-weight geometric marks for fields and selection faces.
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Draws the common 16 px marks with rounded Fluent Regular strokes.</summary>
internal static class Marks
{
    public const double Stroke = 1.5, Size = 16;
    public const string TickData = "M3 8.5 L6.2 11.5 L13 4.5", ChevronDownData = "M4 6 L8 10 L12 6",
        ChevronRightData = "M6 4 L10 8 L6 12", ChevronUpData = "M4 10 L8 6 L12 10", DashData = "M3.5 8 L12.5 8";

    /// <summary>Creates a centered mark that does not intercept input.</summary>
    public static Avalonia.Controls.Shapes.Path Make(string data, IBrush stroke) => new()
    {
        Data = Geometry.Parse(data),
        Width = Size,
        Height = Size,
        Stroke = stroke,
        StrokeThickness = Stroke,
        StrokeLineCap = PenLineCap.Round,
        StrokeJoin = PenLineJoin.Round,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        IsHitTestVisible = false
    };
}
