// Builds reusable illustrations and controls for Settings.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Settings.Parts;

/// <summary>Builds shared Settings SettingsIcons.</summary>
internal static class SettingsIcons
{
    // ---------- icons ----------

    /// <summary>Draws a registered Fluent icon in the Settings row color.</summary>
    internal static Control Fl(Palette p, Icon icon) => new Controls.GlyphIcon(icon, Color.FromArgb(Paint.IconInkAlpha, p.Ink.R, p.Ink.G, p.Ink.B), Typography.IconXLarge)
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
    };

    /// <summary>An icon the Segoe set doesn't have, drawn in the same 1.4 px line on a 20 px square.</summary>
    private static Control Drawn(Palette p, Action<DrawingContext, Pen, IBrush> draw) => new DrawnIcon(draw, Color.FromArgb(Paint.IconInkAlpha, p.Ink.R, p.Ink.G, p.Ink.B));

    internal static Control ModeIcon(Palette p) => Drawn(p, (dc, pen, ink) =>
    {
        dc.DrawEllipse(null, pen, new Point(10, 10), 7, 7);
        var half = new StreamGeometry();
        using (var c = half.Open()) { c.BeginFigure(new Point(10, 3), true); c.ArcTo(new Point(10, 17), new Size(7, 7), 0, false, SweepDirection.Clockwise); c.EndFigure(true); }
        dc.DrawGeometry(ink, null, half);
    });

    internal static Control ScaleIcon(Palette p) => Drawn(p, (dc, pen, _) =>
    {
        var g = new StreamGeometry();
        using (var c = g.Open())
        {
            c.BeginFigure(new Point(3, 7), false); c.LineTo(new Point(3, 5.5)); c.ArcTo(new Point(5.5, 3), new Size(2.5, 2.5), 0, false, SweepDirection.Clockwise); c.LineTo(new Point(7, 3)); c.EndFigure(false);
            c.BeginFigure(new Point(13, 3), false); c.LineTo(new Point(14.5, 3)); c.ArcTo(new Point(17, 5.5), new Size(2.5, 2.5), 0, false, SweepDirection.Clockwise); c.LineTo(new Point(17, 7)); c.EndFigure(false);
            c.BeginFigure(new Point(17, 13), false); c.LineTo(new Point(17, 14.5)); c.ArcTo(new Point(14.5, 17), new Size(2.5, 2.5), 0, false, SweepDirection.Clockwise); c.LineTo(new Point(13, 17)); c.EndFigure(false);
        }
        dc.DrawGeometry(null, pen, g);
        dc.DrawRectangle(null, pen, new Rect(3, 10, 7, 7), 1.8, 1.8);
    });

    internal static Control ToolbarIcon(Palette p) => Drawn(p, (dc, pen, _) =>
    {
        dc.DrawRectangle(null, pen, new Rect(2.7, 4.7, 14.6, 10.6), 2.2, 2.2);
        dc.DrawLine(pen, new Point(2.7, 11.6), new Point(17.3, 11.6));
    });

    internal static Control IndentIcon(Palette p) => Drawn(p, (dc, pen, _) =>
    {
        var g = new StreamGeometry();
        using (var c = g.Open()) { c.BeginFigure(new Point(5, 5.5), false); c.LineTo(new Point(9.5, 10)); c.LineTo(new Point(5, 14.5)); c.EndFigure(false); }
        dc.DrawGeometry(null, pen, g);
        dc.DrawLine(pen, new Point(14.5, 4.5), new Point(14.5, 15.5));
    });

    /// <summary>A text cursor before letters, like Windows' "Text cursor" icons; the blink one adds a small clock.</summary>
    internal static Control CursorIcon(Palette p, string letters, bool clock) => Drawn(p, (dc, pen, ink) =>
    {
        dc.DrawRectangle(ink, null, new Rect(1.5, 3, 1.8, 14), 0.9, 0.9);
        var text = new FormattedText(letters, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(Typography.UiFamily, FontStyle.Normal, Typography.Strong), Typography.Label, ink);
        dc.DrawText(text, new Point(4.5, 10 - text.Height / 2));
        if (!clock) return;
        var thin = new Pen(ink, Shape.Thin);
        dc.DrawEllipse(new SolidColorBrush(p.Surface), thin, new Point(15, 14.5), 3.7, 3.7);
        dc.DrawLine(thin, new Point(15, 12.6), new Point(15, 14.6));
        dc.DrawLine(thin, new Point(15, 14.6), new Point(16.3, 15.4));
    });

    private sealed class DrawnIcon(Action<DrawingContext, Pen, IBrush> draw, Color ink) : Control
    {
        protected override Size MeasureOverride(Size availableSize) => new(20, 20);

        public override void Render(DrawingContext dc)
        {
            var brush = new SolidColorBrush(ink);
            draw(dc, new Pen(brush, Shape.Thin, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), brush);
        }
    }
}
