// Checks field geometry, range handling and shared disabled paint.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Input;
using System.Globalization;
using AntiNotepad.Theme;
using AntiNotepad.Motion;
using Avalonia.Controls;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Settings;
using Avalonia.Media;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Advances press fades deterministically, including interrupted releases.</summary>
    private static bool PressFrameChecks(out string report)
    {
        if (Application.Current is null)
            AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var reduced = Anim.Reduced;
        var driver = Anim.FrameDriverForTesting;
        var failures = new List<string>();
        try
        {
            Anim.Reduced = false;
            var frames = new List<Action<double>>();
            Anim.FrameDriverForTesting = callback => frames.Add(callback);
            var palette = Palette.Get("paper", false);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            void Check(object control, string methodName, object[] down, object[] up, Func<double>[] values, string name)
            {
                var method = control.GetType().GetMethod(methodName, flags)!;
                void Drive(double t) { foreach (var frame in frames.ToArray()) frame(t); }
                var rest = values.Select(read => read()).ToArray();
                frames.Clear(); method.Invoke(control, down);
                var press = frames.ToArray();
                Drive(.5);
                var middle = values.Select(read => read()).ToArray();
                frames.Clear(); method.Invoke(control, up);
                foreach (var old in press) old(1);
                var interrupted = values.Select(read => read()).ToArray();
                Drive(.5);
                var back = values.Select(read => read()).ToArray();
                Drive(1);
                var end = values.Select(read => read()).ToArray();
                frames.Clear(); method.Invoke(control, down); Drive(1);
                var pressed = values.Select(read => read()).ToArray();
                var changed = 0;
                for (var i = 0; i < values.Length; i++)
                {
                    var span = pressed[i] - rest[i];
                    if (Math.Abs(span) < .00001) continue;
                    changed++;
                    if ((middle[i] - rest[i]) / span <= 0 || (middle[i] - rest[i]) / span >= 1
                        || Math.Abs(interrupted[i] - middle[i]) > 1.0 / 255 || Math.Abs(end[i] - rest[i]) > .00001
                        || Math.Abs(back[i] - rest[i]) >= Math.Abs(middle[i] - rest[i]))
                        failures.Add($"{name} channel {i} press/release");
                }
                if (changed == 0) failures.Add($"{name} no channel changed");
                if (press.Length == 0) failures.Add($"{name} did not schedule a frame");
            }
            double Field(object obj, string name) => (double)obj.GetType().GetField(name, flags)!.GetValue(obj)!;
            var segments = new SegmentedControl(palette, new SegmentedSpec { Options = ["One", "Two"], Selected = 0 });
            var chips = new ChipGroup(palette, new ChipSpec { Options = ["One", "Two"], Selected = [true, false] });
            Func<double> Level(object obj) => () => ((List<double>)obj.GetType().GetField("_washLevels", flags)!.GetValue(obj)!)[0];
            Check(segments, "SetWash", [0, ToggleTokens.Pressed(palette.Dark), false], [0, 0.0, false], [Level(segments)], "segment");
            Check(chips, "SetWash", [0, ToggleTokens.Pressed(palette.Dark), false], [0, 0.0, false], [Level(chips)], "chip");
            var toggle = new UiToggle(palette, new UiToggleSpec());
            Check(toggle, "SetLevel", [2.0, false], [0.0, false], [() => Field(toggle, "_washLevel"), () => Field(toggle, "_knobWidth")], "toggle");
            var text = new TextField(palette, new TextFieldSpec(Text: "test", ClearButton: true));
            Check(text, "SetClear", [2.0, false], [0.0, false], [() => Field(text, "_clearLevel")], "clear");
            var slider = new SliderField(palette, new SliderSpec());
            Check(slider, "Dot", [FieldTokens.DotPressed, false], [FieldTokens.DotRest, false], [() => Field(slider, "_size")], "slider dot");
            void Reset(Control hit, Action press, Func<double> read, double rest, string name)
            {
                foreach (var lost in new[] { false, true })
                {
                    frames.Clear(); press(); foreach (var frame in frames.ToArray()) frame(1);
                    var pressed = read();
                    frames.Clear();
                    var args = lost
                        ? (RoutedEventArgs)RuntimeHelpers.GetUninitializedObject(typeof(PointerCaptureLostEventArgs))
                        : (RoutedEventArgs)RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                    args.RoutedEvent = lost ? InputElement.PointerCaptureLostEvent : InputElement.PointerExitedEvent;
                    hit.RaiseEvent(args);
                    foreach (var frame in frames.ToArray()) frame(1);
                    if (Math.Abs(pressed - rest) < .00001 || Math.Abs(read() - rest) > .005)
                        failures.Add($"{name} {(lost ? "capture loss" : "exit")} reset");
                }
            }
            void Invoke(object obj, string method, params object[] args) => obj.GetType().GetMethod(method, flags)!.Invoke(obj, args);
            Reset(segments.Hits[0], () => Invoke(segments, "SetWash", 0, ToggleTokens.Pressed(palette.Dark), false), Level(segments), 0, "segment");
            Reset(chips.Hits[0], () => Invoke(chips, "SetWash", 0, ToggleTokens.Pressed(palette.Dark), false), Level(chips), 0, "chip");
            Reset(toggle.Hit, () => Invoke(toggle, "SetLevel", 2.0, false), () => Field(toggle, "_washLevel"), 0, "toggle");
            Reset(text.Clear, () => Invoke(text, "SetClear", 2.0, false), () => Field(text, "_clearLevel"), 0, "clear");
            Reset(slider.Rail, () => Invoke(slider, "Dot", FieldTokens.DotPressed, false), () => Field(slider, "_size"), FieldTokens.DotRest, "slider");
            var choice = new ChoiceField(palette, new ChoiceSpec());
            var choiceWash = (Border)typeof(ChoiceField).GetField("_wash", flags)!.GetValue(choice)!;
            Reset(choice, () => Invoke(choice, "Press", true), () => ((ISolidColorBrush)choiceWash.Background!).Color.A / 255.0, 0, "dropdown");
            var number = new NumberField(palette, new NumberSpec(Min: 0, Max: 10, Step: 1, Value: 3));
            var stack = new StackPanel();
            stack.Children.Add(number); stack.Children.Add(slider);
            var host = new Window { Content = stack, ShowInTaskbar = false, ShowActivated = false };
            try
            {
                host.Show(); Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                using var pointer = new Avalonia.Input.Pointer(17, PointerType.Mouse, true);
                var position = number.Up.TranslatePoint(new Point(2, 2), host)!.Value;
                var press = new PointerPressedEventArgs(number.Up, pointer, host, position, 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None)
                { RoutedEvent = InputElement.PointerPressedEvent };
                frames.Clear(); number.Up.RaiseEvent(press);
                if (number.Value != 4) failures.Add("stepper value did not change on press");
                var stepFrames = frames.ToArray();
                foreach (var frame in stepFrames) frame(.5);
                var middle = Field(number, "_upLevel");
                foreach (var frame in stepFrames) frame(1);
                var pressed = Field(number, "_upLevel");
                if (stepFrames.Length == 0 || middle <= 0 || middle >= pressed || Math.Abs(pressed - 2) > .001)
                    failures.Add("stepper press frames");
                frames.Clear();
                var lost = (PointerCaptureLostEventArgs)RuntimeHelpers.GetUninitializedObject(typeof(PointerCaptureLostEventArgs));
                lost.RoutedEvent = InputElement.PointerCaptureLostEvent;
                number.Up.RaiseEvent(lost);
                foreach (var frame in frames.ToArray()) frame(1);
                if (Field(number, "_upLevel") >= 2) failures.Add("stepper capture loss reset");
                void Drive(double t) { foreach (var frame in frames.ToArray()) frame(t); }
                frames.Clear(); number.Up.RaiseEvent(press); Drive(.5);
                var held = Field(number, "_upLevel");
                frames.Clear();
                number.Up.RaiseEvent(new PointerReleasedEventArgs(number.Up, pointer, host, position, 0,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left)
                { RoutedEvent = InputElement.PointerReleasedEvent });
                if (Math.Abs(Field(number, "_upLevel") - held) > .001) failures.Add("stepper release jumped");
                Drive(1);
                if (Field(number, "_upLevel") >= held) failures.Add("stepper interrupted release");
                frames.Clear(); number.Up.RaiseEvent(press); Drive(1);
                frames.Clear();
                var exit = (PointerEventArgs)RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                exit.RoutedEvent = InputElement.PointerExitedEvent;
                number.Up.RaiseEvent(exit); Drive(1);
                if (Field(number, "_upLevel") > .001) failures.Add("stepper drag-away reset");
                pointer.Capture(null);
                slider.Value = 0;
                var sliderPoint = slider.Rail.TranslatePoint(new Point(slider.Rail.Bounds.Width - FieldTokens.TrackInset, 2), host)!.Value;
                var sliderPress = new PointerPressedEventArgs(slider.Rail, pointer, host, sliderPoint, 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None)
                { RoutedEvent = InputElement.PointerPressedEvent };
                frames.Clear(); slider.Rail.RaiseEvent(sliderPress);
                if (slider.Value < 99) failures.Add("slider value did not follow pointer on press");
                pointer.Capture(null);
            }
            finally { host.Close(); }
            // Real pointer events, so a removed press or release handler fails here.
            var inputSegments = new SegmentedControl(palette, new SegmentedSpec { Options = ["One", "Two"], Selected = 0 });
            var inputChips = new ChipGroup(palette, new ChipSpec { Options = ["One", "Two"], Selected = [true, false] });
            var inputToggle = new UiToggle(palette, new UiToggleSpec());
            var inputText = new TextField(palette, new TextFieldSpec(Text: "test", ClearButton: true));
            var inputSlider = new SliderField(palette, new SliderSpec());
            var inputChoice = new ChoiceField(palette, new ChoiceSpec());
            var inputWash = (Border)typeof(ChoiceField).GetField("_wash", flags)!.GetValue(inputChoice)!;
            var panel = new StackPanel();
            foreach (var control in new Control[] { inputSegments, inputChips, inputToggle, inputText, inputSlider, inputChoice }) panel.Children.Add(control);
            var inputHost = new Window { Content = panel, ShowInTaskbar = false, ShowActivated = false };
            try
            {
                inputHost.Show(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); inputHost.UpdateLayout();
                void Drive(double t) { foreach (var frame in frames.ToArray()) frame(t); }
                void Input(Control hit, Func<double> read, string name)
                {
                    using var mouse = new Avalonia.Input.Pointer(18, PointerType.Mouse, true);
                    var at = hit.TranslatePoint(new Point(2, 2), inputHost)!.Value;
                    void Down() => hit.RaiseEvent(new PointerPressedEventArgs(hit, mouse, inputHost, at, 0,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None)
                    { RoutedEvent = InputElement.PointerPressedEvent });
                    var rest = read();
                    frames.Clear(); Down(); Drive(.5);
                    var middle = read();
                    frames.Clear();
                    hit.RaiseEvent(new PointerReleasedEventArgs(hit, mouse, inputHost, at, 0,
                        new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left)
                    { RoutedEvent = InputElement.PointerReleasedEvent });
                    var released = read();
                    var scheduled = frames.Count;
                    Drive(1);
                    var back = read();
                    frames.Clear(); Down(); Drive(1);
                    var pressed = read();
                    var span = pressed - rest;
                    if (Math.Abs(span) < .00001 || (middle - rest) / span <= 0 || (middle - rest) / span >= 1) failures.Add($"{name} pointer press");
                    // Headless input leaves no hover, so a release must animate from the shown value back to rest.
                    if (scheduled == 0 || Math.Abs(released - middle) > 1.0 / 255 || Math.Abs(back - rest) > .005) failures.Add($"{name} pointer release");
                    mouse.Capture(null);
                }
                Input(inputSegments.Hits[1], () => ((List<double>)inputSegments.GetType().GetField("_washLevels", flags)!.GetValue(inputSegments)!)[1], "segment");
                Input(inputChips.Hits[1], () => ((List<double>)inputChips.GetType().GetField("_washLevels", flags)!.GetValue(inputChips)!)[1], "chip");
                Input(inputToggle.Hit, () => Field(inputToggle, "_washLevel"), "toggle");
                Input(inputText.Clear, () => Field(inputText, "_clearLevel"), "clear");
                Input(inputSlider.Rail, () => Field(inputSlider, "_size"), "slider");
                Input(inputChoice, () => ((ISolidColorBrush)inputWash.Background!).Color.A / 255.0, "dropdown");
            }
            finally { inputHost.Close(); }
            var sourceRoot = FindControlSourceRoot();
            if (sourceRoot is not null)
            {
                var controls = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls");
                foreach (var file in new[] { "Toggles/SegmentedControl.cs", "Toggles/ChipGroup.cs", "Toggles/UiToggle.cs", "Inputs/NumberField.cs", "Inputs/TextField.cs", "Inputs/SliderField.cs" })
                    if (!File.ReadAllText(Path.Combine(controls, file)).Contains("MotionTokens.HoverWash", StringComparison.Ordinal))
                        failures.Add($"{file} press duration");
            }
            report = failures.Count == 0 ? "driven press and interrupted release pass" : string.Join("; ", failures);
            return failures.Count == 0;
        }
        finally { Anim.Reduced = reduced; Anim.FrameDriverForTesting = driver; }
    }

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
        var choiceMark = new ChoiceField(p, new ChoiceSpec()).Chevron;
        var settingsMark = new SettingsItem(p, new SettingsItemSpec { Title = "Item", Kind = SettingsItemKind.Navigate });
        Expect(choiceMark.StrokeThickness == 1, "dropdown chevron stroke");
        foreach (var (control, name) in new (Control, string)[] { (number.Up, "up stepper"), (number.Down, "down stepper"), (settingsMark, "Settings row") })
        {
            var marks = control.GetLogicalDescendants().OfType<Avalonia.Controls.Shapes.Path>().ToArray();
            Expect(marks.Length > 0 && marks.All(mark => mark.StrokeThickness == 1), $"{name} chevron stroke");
        }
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

