// Checks field geometry, range handling and shared disabled paint.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Input;
using System.Globalization;
using AntiNotepad.Theme;
using AntiNotepad.Motion;
using Avalonia.Controls;
using AntiNotepad.UI.Controls.Inputs;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks the input recipes and their measured lab geometry.</summary>
    private static bool ControlsInputChecks(out string report)
    {
        if (Application.Current is null)
            AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var p = Palette.Get("paper", false);
        var text = new TextField(p, new TextFieldSpec(Text: "test", Search: true, ClearButton: true));
        var number = new NumberField(p, new NumberSpec(Min: -5, Max: 10, Step: .5, Value: 3));
        var slider = new SliderField(p, new SliderSpec(Min: -5, Max: 10, Step: .5, Value: 3, Ticks: true));
        text.Measure(Size.Infinity); number.Measure(Size.Infinity); slider.Measure(Size.Infinity);
        Expect(text.Face.DesiredSize.Height == FieldTokens.FaceHeight && text.Underline.Height == FieldTokens.FocusLine, "text face and underline");
        Expect(number.Face.DesiredSize.Height == FieldTokens.FaceHeight && number.Up.Width == FieldTokens.StepperSize, "number face and stepper");
        Expect(slider.DesiredSize.Height >= FieldTokens.TickTop + FieldTokens.TickHeight, "slider reserves tick extent");
        Expect(slider.Rail.DesiredSize.Width == FieldTokens.RailWidth && slider.Thumb.Width == FieldTokens.ThumbSize, "slider rail and thumb");
        text.Arrange(new Rect(text.DesiredSize));
        number.Arrange(new Rect(number.DesiredSize));
        slider.Arrange(new Rect(slider.DesiredSize));
        Expect(number.Box.Bounds.Width >= FieldTokens.NumberMinWidth, "number editor minimum width");
        Expect(number.Up.Bounds.Width == FieldTokens.StepperSize && number.Down.Bounds.Width == FieldTokens.StepperSize, "number stepper hit widths");
        Expect(Math.Abs(number.Down.Bounds.X - number.Up.Bounds.Right) < .01, "number steppers adjacent");
        // Detached trees have no layout manager to revisit an invalidated descendant.
        void ArrangeRail()
        {
            slider.Rail.InvalidateMeasure();
            slider.Rail.InvalidateArrange();
            slider.Rail.Measure(new Size(FieldTokens.RailWidth, FieldTokens.RailHeight));
            slider.Rail.Arrange(new Rect(0, 0, FieldTokens.RailWidth, FieldTokens.RailHeight));
        }
        slider.Value = -5;
        ArrangeRail();
        Expect(Math.Abs(slider.Thumb.Bounds.X + slider.Thumb.Bounds.Width / 2 - FieldTokens.TrackInset) < .01, $"slider minimum thumb center: thumb={slider.Thumb.Bounds}, margin={slider.Thumb.Margin}, rail={slider.Rail.Bounds}");
        slider.Value = 10;
        ArrangeRail();
        Expect(Math.Abs(slider.Thumb.Bounds.X + slider.Thumb.Bounds.Width / 2 - (FieldTokens.RailWidth - FieldTokens.TrackInset)) < .01, $"slider maximum thumb center: thumb={slider.Thumb.Bounds}, margin={slider.Thumb.Margin}, rail={slider.Rail.Bounds}");
        Expect(slider.Ticks.Count == FieldTokens.TickCount && Math.Abs(Canvas.GetLeft(slider.Ticks[0]) - FieldTokens.TrackInset) < .01 && Math.Abs(Canvas.GetLeft(slider.Ticks[^1]) - (FieldTokens.RailWidth - FieldTokens.TrackInset)) < .01, "slider tick endpoints");
        Expect(MotionTokens.HoverWash == 83 && MotionTokens.PillFade == 160, "hover and disabled motion");
        var sourceRoot = FindControlSourceRoot();
        if (sourceRoot is not null)
        {
            var controls = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls");
            var durations = Directory.EnumerateFiles(controls, "*.cs", SearchOption.AllDirectories)
                .Where(path => Regex.IsMatch(File.ReadAllText(path), @"Anim\.Run\([^,]+,\s*[1-9]\d*"))
                .ToArray();
            Expect(durations.Length == 0, "control animations use motion tokens");
        }

        number.Value = 3.5;
        Expect(double.TryParse(number.Box.Text, out var displayed) && displayed == 3.5, "fractional number is preserved");
        number.Value = 100; Expect(number.Value == 10, "number clamps maximum");
        slider.Value = 2.7; Expect(slider.Value == 2.5, "slider snaps step");
        slider.Value = -100; Expect(slider.Value == -5, "slider clamps minimum");
        Expect(FieldPaint.DisabledOpacity(1) == Paint.DisabledIcon, "whole control disabled opacity");
        var savedCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var formatted = new NumberField(p, new NumberSpec(Min: 0, Max: 2000, Value: 1000, Format: "N2"));
            formatted.Box.Text = "1,500.00";
            formatted.Box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            Expect(formatted.Value == 1500, "grouped numeric edit commits");
            formatted.Box.Text = "NaN";
            formatted.Box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            Expect(formatted.Value == 1500 && formatted.Box.Text == "1,500.00", "nonfinite numeric edit restores committed value");
            number.Value = 3.5;
            number.Box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Up });
            Expect(number.Value == 4 && number.Box.Text == "4", "fractional stepping uses displayed value");
        }
        finally { CultureInfo.CurrentCulture = savedCulture; }

        try
        {
            foreach (var strict in new[] { true, false })
            {
                ControlContrast.Strict = strict;
                foreach (var palette in Palette.All)
                    foreach (var accent in Palette.Accents.Select(a => (string?)a.Hex).Prepend(null))
                    {
                        var theme = palette.Customize(accent, "default");
                        Expect(Contrast.Ratio(theme.Ink, theme.Surface) >= Contrast.Text, $"field text {theme.Id}");
                        if (!strict)
                        {
                            Expect(FieldPaint.TextInk(theme, theme.Muted, 0) == theme.Muted && FieldPaint.MarkInk(theme, theme.Faint, 0) == theme.Faint, $"lab raw field colors {theme.Id}");
                            continue;
                        }
                        foreach (var level in new[] { 0.0, 1.0, 2.0 })
                            foreach (var error in new[] { 0.0, 1.0 })
                            {
                                foreach (var preferred in new[] { theme.Ink, theme.Muted, theme.Faint })
                                    Expect(Contrast.Ratio(FieldPaint.TextInk(theme, preferred, level, error), FieldPaint.Surface(theme, level, error)) >= Contrast.Text, $"strict field text states {theme.Id}");
                                Expect(Contrast.Ratio(FieldPaint.MarkInk(theme, theme.Faint, level, error), FieldPaint.Surface(theme, level, error)) >= Contrast.Mark, $"strict field border states {theme.Id}");
                            }
                        Expect(Contrast.Ratio(ControlContrast.Placeholder(theme.Faint, theme.Surface), theme.Surface) >= Contrast.Text, $"strict placeholder {theme.Id}");
                        Expect(Contrast.Ratio(ControlContrast.Mark(theme.Accent, theme.Surface), theme.Surface) >= Contrast.Mark, $"strict accent mark {theme.Id}");
                    }
            }
            // Default mode: the lab's own placeholder rule (3:1) and raw Faint, Muted values.
            ControlContrast.Strict = false;
            foreach (var theme in Palette.All)
                Expect(ControlContrast.Placeholder(theme.Faint, theme.Surface) == Contrast.EnsureOn(theme.Faint, theme.Surface, Contrast.Mark)
                    && ControlContrast.Mark(theme.Accent, theme.Surface) == theme.Accent, $"lab placeholder and accent {theme.Id}");
        }
        finally { ControlContrast.Strict = false; }
        report = failures.Count == 0 ? "input recipes, geometry and ranges pass" : string.Join(", ", failures);
        return failures.Count == 0;
    }
}

