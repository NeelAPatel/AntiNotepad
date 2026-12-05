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

/// <summary>Builds shared Settings SettingsPictures.</summary>
internal static class SettingsPictures
{
    /// <summary>"a" followed by a bar or a block caret, as it looks in the editor.</summary>
    internal static Control CaretPicture(Palette p, bool block)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(new TextBlock { Text = "a", FontFamily = new FontFamily(Typography.MonoFamily), FontSize = Typography.Large, Foreground = new SolidColorBrush(p.Ink), VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(new Border
        {
            Width = block ? ChromeTokens.Size.CaretBlockWidth : Space.CaretBarWidth,
            Height = ChromeTokens.Size.CaretSampleHeight,
            Margin = new Thickness(Space.CaretSampleMargin, 0, 0, 0),
            CornerRadius = new CornerRadius(Shape.Hairline),
            Background = new SolidColorBrush(p.Caret, block ? Paint.CaretBlock : 1),
            VerticalAlignment = VerticalAlignment.Center,
        });
        return new Border { Height = ChromeTokens.Size.CaretPictureHeight, Background = new SolidColorBrush(p.Canvas), Child = row };
    }

    internal static Control MaterialPicture(Palette p, string material)
    {
        IBrush fill = material switch
        {
            "acrylic" => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(Paint.SampleGradientAlpha, p.Keyword.R, p.Keyword.G, p.Keyword.B), 0), new GradientStop(Color.FromArgb(Paint.SampleGradientAlpha, p.Identifier.R, p.Identifier.G, p.Identifier.B), 1) },
            },
            "mica" => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(Paint.SampleFadeAlpha, p.Ink.R, p.Ink.G, p.Ink.B), 0), new GradientStop(Colors.Transparent, 1) },
            },
            _ => new SolidColorBrush(p.Canvas),
        };
        return new Border { Height = ChromeTokens.Size.MaterialPictureHeight, Background = new SolidColorBrush(p.Canvas), Child = new Border { Background = fill } };
    }

    /// <summary>Backing patterns as they draw on the page.</summary>
    internal sealed class PatternSwatch(string kind, Palette p) : Control
    {
        public override void Render(DrawingContext dc)
        {
            var w = Bounds.Width; var h = Bounds.Height;
            dc.DrawRectangle(new SolidColorBrush(p.Canvas), null, new Rect(0, 0, w, h));
            var pen = new Pen(new SolidColorBrush(p.Paper, kind == "biggrid" ? 1 : Paint.GridPen), Shape.Thin);
            switch (kind)
            {
                case "lined": for (var y = 8.5; y < h; y += 8) dc.DrawLine(pen, new Point(0, y), new Point(w, y)); break;
                case "dotted":
                    var dot = new SolidColorBrush(p.Faint);
                    for (var y = 4.0; y < h; y += 8) for (var x = 4.0; x < w; x += 8) dc.DrawEllipse(dot, null, new Point(x, y), 0.9, 0.9);
                    break;
                case "grid":
                case "biggrid":
                    var step = kind == "grid" ? 8 : 16;
                    for (var y = step + 0.5; y < h; y += step) dc.DrawLine(pen, new Point(0, y), new Point(w, y));
                    for (var x = step + 0.5; x < w; x += step) dc.DrawLine(pen, new Point(x, 0), new Point(x, h));
                    break;
            }
        }
    }

    /// <summary>A little screen with the pad where that Open at choice puts it.</summary>
    internal sealed class ScreenPicture(string where, Palette p) : Control
    {
        public override void Render(DrawingContext dc)
        {
            var w = Bounds.Width; var h = Bounds.Height;
            dc.DrawRectangle(new SolidColorBrush(p.Surface), null, new Rect(0, 0, w, h));
            dc.DrawRectangle(new SolidColorBrush(p.Ink, p.Dark ? Paint.PreviewBar : Paint.Hover(false)), null, new Rect(0, h - 7, w, 7));
            var pad = new SolidColorBrush(p.Accent, Paint.PreviewPad);
            Rect r = where switch
            {
                "center" => new Rect(w / 2 - 13, h / 2 - 13, 26, 20),
                "mouse" => new Rect(w * 0.46, h * 0.38, 26, 20),
                "tray" => new Rect(w - 32, h - 7 - 24, 26, 20),
                "dropdown" => new Rect(w / 2 - 13, 0, 26, 20),
                _ => new Rect(12, 10, 26, 20),
            };
            dc.DrawRectangle(pad, null, r, where == "dropdown" ? 0 : Shape.Control, where == "dropdown" ? 0 : Shape.Control);
            if (where != "mouse") return;
            var arrow = new StreamGeometry();
            using (var c = arrow.Open())
            {
                var o = new Point(r.X - 2, r.Y - 3);
                c.BeginFigure(o, true);
                foreach (var (x, y) in new[] { (0, 10.0), (3, 7), (5.5, 11.5), (7, 10.7), (4.6, 6.4), (8.5, 6.4) }) c.LineTo(new Point(o.X + x, o.Y + y));
                c.EndFigure(true);
            }
            dc.DrawGeometry(new SolidColorBrush(p.Ink), new Pen(new SolidColorBrush(p.Surface), Shape.Thin), arrow);
        }
    }

}
