// Builds the reusable rows, controls, and illustrations used by the settings window.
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

namespace AntiNotepad.UI;

/// <summary>
/// The Settings window's building blocks, in AntiNotepad's look on Windows Settings' bones: cards of rows
/// (icon, title, one line of description, control on the right), expanders that open nested rows, and small pictures
/// where a word would be vaguer than an image. Controls update their own look when clicked, so a change never needs
/// the page rebuilt just to show itself.
/// </summary>
internal sealed partial class SettingsWindow
{
    private string _controlTitle = "";
    private Color IconInk => Color.FromArgb(Paint.IconInkAlpha, _p.Ink.R, _p.Ink.G, _p.Ink.B);
    private SolidColorBrush Line => new(_p.Ink, _p.Dark ? .09 : .06);

    // ---------- page structure ----------

    private Control Heading(string text) => new TextBlock
    {
        Text = text,
        FontSize = Typography.Display,
        FontWeight = Typography.Strong,
        Foreground = new SolidColorBrush(_p.Heading),
        Margin = new Thickness(Space.Nudge, 0, 0, Space.M)
    };

    private Control Group(string text) => new TextBlock
    {
        Text = text,
        FontSize = Typography.Body,
        FontWeight = Typography.Strong,
        Foreground = new SolidColorBrush(_p.Ink),
        Margin = new Thickness(Space.Nudge, Space.Xl, 0, Space.S)
    };

    internal static bool SearchMatches(string? tag, string? query) => query is null
        || tag is not null && tag.Replace("sub ", "").Contains(query, StringComparison.OrdinalIgnoreCase);

    // ---------- controls ----------

    /// <summary>Returns the measured face bounds in the selector's coordinate space.</summary>
    internal static Rect SegmentTarget(Point origin, Size size) => new(origin, size);

    internal sealed record SegmentPosition(string Value, Rect Bounds, long Time, object Owner);

    /// <summary>Chooses a recent previous highlight as the starting point for a rebuilt selector.</summary>
    internal static Rect SegmentStart(SegmentPosition? previous, string current, Rect target, long now, bool reduced) =>
        !reduced && previous is not null && previous.Value != current && now >= previous.Time && now - previous.Time <= 1000
            ? previous.Bounds : target;

    /// <summary>Maps stored values to the shared segmented face without changing setting callbacks.</summary>
    private Control Choices(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick)
    {
        var signature = _controlTitle + "|" + string.Join("|", options.Select(option => option.Value));
        _segmentPositions.TryGetValue(signature, out var previous);
        var start = SegmentStart(previous, current, default, Environment.TickCount64, Anim.Reduced);
        var chosen = current;
        SegmentedControl? control = null;
        control = new SegmentedControl(_p, new SegmentedSpec
        {
            Options = options.Select(option => option.Label).ToArray(),
            Selected = Math.Max(0, options.ToList().FindIndex(option => option.Value == current)),
            Name = _controlTitle,
            InitialPosition = start.Width > 0 ? start : null,
            Changed = index =>
            {
                _segmentPositions[signature] = new SegmentPosition(chosen, control!.IndicatorBounds, Environment.TickCount64, control);
                chosen = options[index].Value;
                pick(chosen);
            }
        });
        return control;
    }

    /// <summary>Builds the shared stock choice field for a Settings value.</summary>
    private Control Dropdown(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick, double minWidth = ListTokens.ChoiceMinWidth) =>
        new ChoiceField(_p, new ChoiceSpec
        {
            Options = options.Select(option => new ChoiceOption(option.Value, option.Label)).ToArray(),
            SelectedValue = current,
            FallbackLabel = current,
            Name = _controlTitle,
            MinWidth = minWidth,
            Changed = pick,
        });

    /// <summary>A palette-styled, selectable path field that cannot be edited.</summary>
    private Control ReadOnlyPath(string path) => new TextField(_p, new TextFieldSpec
    {
        Text = path,
        ReadOnly = true,
        Name = "Read-only path"
    });

    // ---------- pictures ----------

    /// <summary>Builds a selectable picture tile with a stable picture inset.</summary>
    private Control Tile(Control picture, string label, bool selected, System.Action click, double width) =>
        new SettingsTile(_p, new SettingsTileSpec(picture, label, selected, click, width));

    private Control PaletteChips(bool dark, string current, Action<string> pick)
    {
        var grid = new WrapPanel { ItemSpacing = Space.S, LineSpacing = Space.S, HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var palette in Palette.For(dark))
        {
            var dots = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.Xs, HorizontalAlignment = HorizontalAlignment.Center };
            foreach (var c in new[] { palette.Keyword, palette.Identifier, palette.Result })
                dots.Children.Add(new Border { Width = ChromeTokens.Size.PaletteDotSize, Height = ChromeTokens.Size.PaletteDotSize, CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.PaletteDotSize)), Background = new SolidColorBrush(c) });
            var face = new StackPanel { Spacing = Space.S, Margin = new Thickness(Space.S, Space.S) };
            var label = new TextBlock { Text = palette.Name, FontSize = Typography.Small, HorizontalAlignment = HorizontalAlignment.Center };
            face.Children.Add(label);
            face.Children.Add(dots);
            var selected = palette.Id == current;
            var chipFace = new Border
            {
                Background = new SolidColorBrush(palette.Canvas),
                CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)),
                Child = face,
                BackgroundSizing = BackgroundSizing.InnerBorderEdge,
            };
            var chip = new Grid { Children = { chipFace } };
            var restRing = new Border { CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            var selectedRing = new Border { CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            chip.Children.Add(restRing);
            chip.Children.Add(selectedRing);
            var id = palette.Id;
            var button = Controls.Buttons.UiButton.Plain(chip, _p, width: ChromeTokens.Size.PaletteChipWidth, radius: Shape.Round(SettingsTokens.PaletteChipRadius));
            button.Cursor = new Cursor(StandardCursorType.Hand);
            var ringOff = RowPaint.Brush(_p.Faint, Paint.CardBorderOff).Color;
            var fade = new SettingsSelectionFade(button, $"palette:{(dark ? "dark" : "light")}:{id}", selected,
                _p.Accent, ringOff, palette.Ink, palette.Ink);
            restRing.BorderBrush = fade.RestRingBrush;
            selectedRing.BorderBrush = fade.SelectedRingBrush;
            label.Foreground = fade.LabelBrush;
            SettingsSelectionFade.Attach(button, fade);
            button.Click += (_, _) => pick(id);
            Avalonia.Automation.AutomationProperties.SetName(button, palette.Name + (selected ? ", selected" : ""));
            grid.Children.Add(button);
        }
        return grid;
    }

    private Control AccentDots()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        void Add(string? hex, Color color, string name)
        {
            var selected = S.Accent == hex;
            var dot = new Border
            {
                Width = ChromeTokens.Size.AccentDotSize,
                Height = ChromeTokens.Size.AccentDotSize,
                CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)),
                Background = new SolidColorBrush(color),
                Cursor = new Cursor(StandardCursorType.Hand),
            };
            dot.HorizontalAlignment = HorizontalAlignment.Center;
            dot.VerticalAlignment = VerticalAlignment.Center;
            var ring = new Grid { Width = ChromeTokens.Size.AccentDotSize, Height = ChromeTokens.Size.AccentDotSize, Children = { dot } };
            var restRing = new Border { CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            var selectedRing = new Border { CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            ring.Children.Add(restRing);
            ring.Children.Add(selectedRing);
            var button = Controls.Buttons.UiButton.Plain(ring, _p, ChromeTokens.ButtonSize, ChromeTokens.ButtonSize, Shape.Round(ChromeTokens.ButtonSize));
            var ringOn = RowPaint.Brush(_p.Ink, Paint.CardBorderOn).Color;
            var ringOff = RowPaint.Brush(_p.Faint, Paint.CardBorderOff).Color;
            var fade = new SettingsSelectionFade(button, "accent:" + (hex ?? "default"), selected, ringOn, ringOff);
            restRing.BorderBrush = fade.RestRingBrush;
            selectedRing.BorderBrush = fade.SelectedRingBrush;
            SettingsSelectionFade.Attach(button, fade);
            button.Cursor = new Cursor(StandardCursorType.Hand);
            Controls.Tooltips.Tip.Set(button, name, palette: _p);
            Avalonia.Automation.AutomationProperties.SetName(button, "Accent " + name + (selected ? ", selected" : ""));
            button.Click += (_, _) => Set(() => S.Accent = hex);
            row.Children.Add(button);
        }
        var basePalette = Palette.Get(_p.Dark ? S.DarkPalette : S.LightPalette, _p.Dark);
        Add(null, basePalette.Accent, "Palette default");
        foreach (var (hex, name) in Palette.Accents) Add(hex, Color.Parse(hex), name);
        return row;
    }

    /// <summary>"a" followed by a bar or a block caret, as it looks in the editor.</summary>
    private Control CaretPicture(bool block)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(new TextBlock { Text = "a", FontFamily = new FontFamily(Typography.MonoFamily), FontSize = Typography.Large, Foreground = new SolidColorBrush(_p.Ink), VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(new Border
        {
            Width = block ? ChromeTokens.Size.CaretBlockWidth : Space.CaretBarWidth,
            Height = ChromeTokens.Size.CaretSampleHeight,
            Margin = new Thickness(Space.CaretSampleMargin, 0, 0, 0),
            CornerRadius = new CornerRadius(Shape.Hairline),
            Background = new SolidColorBrush(_p.Caret, block ? Paint.CaretBlock : 1),
            VerticalAlignment = VerticalAlignment.Center,
        });
        return new Border { Height = ChromeTokens.Size.CaretPictureHeight, Background = new SolidColorBrush(_p.Canvas), Child = row };
    }

    private Control MaterialPicture(string material)
    {
        IBrush fill = material switch
        {
            "acrylic" => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(Paint.SampleGradientAlpha, _p.Keyword.R, _p.Keyword.G, _p.Keyword.B), 0), new GradientStop(Color.FromArgb(Paint.SampleGradientAlpha, _p.Identifier.R, _p.Identifier.G, _p.Identifier.B), 1) },
            },
            "mica" => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(Paint.SampleFadeAlpha, _p.Ink.R, _p.Ink.G, _p.Ink.B), 0), new GradientStop(Colors.Transparent, 1) },
            },
            _ => new SolidColorBrush(_p.Canvas),
        };
        return new Border { Height = ChromeTokens.Size.MaterialPictureHeight, Background = new SolidColorBrush(_p.Canvas), Child = new Border { Background = fill } };
    }

    // ---------- icons ----------

    /// <summary>Draws a registered Fluent icon in the Settings row color.</summary>
    private Control Fl(Icon icon) => new Controls.GlyphIcon(icon, IconInk, Typography.IconXLarge)
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
    };

    /// <summary>An icon the Segoe set doesn't have, drawn in the same 1.4 px line on a 20 px square.</summary>
    private Control Drawn(Action<DrawingContext, Pen, IBrush> draw) => new DrawnIcon(draw, IconInk);

    private Control ModeIcon() => Drawn((dc, pen, ink) =>
    {
        dc.DrawEllipse(null, pen, new Point(10, 10), 7, 7);
        var half = new StreamGeometry();
        using (var c = half.Open()) { c.BeginFigure(new Point(10, 3), true); c.ArcTo(new Point(10, 17), new Size(7, 7), 0, false, SweepDirection.Clockwise); c.EndFigure(true); }
        dc.DrawGeometry(ink, null, half);
    });

    private Control ScaleIcon() => Drawn((dc, pen, _) =>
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

    private Control ToolbarIcon() => Drawn((dc, pen, _) =>
    {
        dc.DrawRectangle(null, pen, new Rect(2.7, 4.7, 14.6, 10.6), 2.2, 2.2);
        dc.DrawLine(pen, new Point(2.7, 11.6), new Point(17.3, 11.6));
    });

    private Control IndentIcon() => Drawn((dc, pen, _) =>
    {
        var g = new StreamGeometry();
        using (var c = g.Open()) { c.BeginFigure(new Point(5, 5.5), false); c.LineTo(new Point(9.5, 10)); c.LineTo(new Point(5, 14.5)); c.EndFigure(false); }
        dc.DrawGeometry(null, pen, g);
        dc.DrawLine(pen, new Point(14.5, 4.5), new Point(14.5, 15.5));
    });

    /// <summary>A text cursor before letters, like Windows' "Text cursor" icons; the blink one adds a small clock.</summary>
    private Control CursorIcon(string letters, bool clock) => Drawn((dc, pen, ink) =>
    {
        dc.DrawRectangle(ink, null, new Rect(1.5, 3, 1.8, 14), 0.9, 0.9);
        var text = new FormattedText(letters, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(Typography.UiFamily, FontStyle.Normal, Typography.Strong), Typography.Label, ink);
        dc.DrawText(text, new Point(4.5, 10 - text.Height / 2));
        if (!clock) return;
        var thin = new Pen(ink, Shape.Thin);
        dc.DrawEllipse(new SolidColorBrush(_p.Surface), thin, new Point(15, 14.5), 3.7, 3.7);
        dc.DrawLine(thin, new Point(15, 12.6), new Point(15, 14.6));
        dc.DrawLine(thin, new Point(15, 14.6), new Point(16.3, 15.4));
    });

    /// <summary>Backing patterns as they draw on the page.</summary>
    private sealed class PatternSwatch(string kind, Palette p) : Control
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
    private sealed class ScreenPicture(string where, Palette p) : Control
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
