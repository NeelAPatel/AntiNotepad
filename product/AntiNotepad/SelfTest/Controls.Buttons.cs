// Checks the shared button recipe, palette steps and build boundary.
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks the four appearances, locked state steps and contrast across every palette and accent.</summary>
    private static bool ControlsButtonChecks(out string report)
    {
        var failures = new List<string>();
        void Expect(bool condition, string name)
        {
            if (!condition) failures.Add(name);
        }

        bool Near(double actual, double expected) => Math.Abs(actual - expected) <= 1.0 / 255;
        double Alpha(Color color) => color.A / 255.0;
        Expect(MotionTokens.HoverWash == 83, "hover wash is 83 ms");
        Expect(Enum.GetValues<ButtonStyle>().SequenceEqual([ButtonStyle.Plain, ButtonStyle.Outlined, ButtonStyle.Filled, ButtonStyle.Tonal]),
            "all four button appearances exist");
        Expect(Palette.Get("paper", false).Accent == Color.Parse("#AF5B00"), "Paper amber accent");
        Expect(Palette.Get("ink", true).Accent == Color.Parse("#FFA554"), "Ink amber accent");
        Expect(Palette.Get("paper", false).Caret == Color.Parse("#C2571A")
            && Palette.Get("ink", true).Caret == Color.Parse("#F2B84B"), "Paper and Ink caret colors stay unchanged");

        foreach (var palette in Palette.All)
            foreach (var accent in Palette.Accents.Select(value => (string?)value.Hex).Prepend(null))
            {
                var p = palette.Customize(accent, "default");
                var dark = p.Dark;
                var inkSteps = new[]
                {
                    (ButtonState.Rest, 0.0),
                    (ButtonState.Hover, dark ? .14 : .11),
                    (ButtonState.Pressed, dark ? .28 : .24),
                    (ButtonState.Selected, dark ? .38 : .36),
                };
                foreach (var (state, expected) in inkSteps)
                {
                    Expect(Near(Alpha(ButtonPaint.Face(ButtonStyle.Plain, state, p).Fill), expected), $"plain {state} alpha: {p.Name}, {p.Accent}");
                    Expect(Near(Alpha(ButtonPaint.Face(ButtonStyle.Outlined, state, p).Fill), expected), $"outlined {state} alpha: {p.Name}, {p.Accent}");
                    var surface = ButtonPaint.SurfaceFill(ButtonStyle.Plain, state, p);
                    Expect(Contrast.Ratio(ButtonPaint.Face(ButtonStyle.Plain, state, p).Ink, surface) >= Contrast.Text,
                        $"plain {state} text contrast: {p.Name}, {p.Accent}");
                }

                var filledStates = new[] { ButtonState.Rest, ButtonState.Hover, ButtonState.Pressed, ButtonState.Selected };
                foreach (var state in filledStates)
                {
                    var face = ButtonPaint.Face(ButtonStyle.Filled, state, p);
                    Expect(Contrast.Ratio(face.Ink, ButtonPaint.SurfaceFill(ButtonStyle.Filled, state, p)) >= Contrast.Text,
                        $"filled {state} text contrast: {p.Name}, {p.Accent}");
                }
                var endpoint = p.Dark ? Colors.White : Colors.Black;
                Expect(ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Hover, p).Fill == Contrast.Over(endpoint, .12, p.Accent)
                    && ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Pressed, p).Fill == Contrast.Over(endpoint, .24, p.Accent),
                    $"filled mix direction and steps: {p.Name}, {p.Accent}");
                Expect(Contrast.Ratio(ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Selected, p).Stroke,
                    ButtonPaint.SurfaceFill(ButtonStyle.Filled, ButtonState.Selected, p)) >= Contrast.Mark,
                    $"filled selected ring contrast: {p.Name}, {p.Accent}");

                var tonalSteps = new[]
                {
                    (ButtonState.Rest, dark ? .18 : .14),
                    (ButtonState.Hover, dark ? .34 : .30),
                    (ButtonState.Pressed, dark ? .52 : .48),
                    (ButtonState.Selected, .60),
                };
                foreach (var (state, expected) in tonalSteps)
                {
                    var face = ButtonPaint.Face(ButtonStyle.Tonal, state, p);
                    Expect(Near(Alpha(face.Fill), expected), $"tonal {state} alpha: {p.Name}, {p.Accent}");
                    Expect(Contrast.Ratio(face.Ink, ButtonPaint.SurfaceFill(ButtonStyle.Tonal, state, p)) >= Contrast.Text,
                        $"tonal {state} text contrast: {p.Name}, {p.Accent}");
                    if (state == ButtonState.Selected)
                        Expect(Contrast.Ratio(face.Stroke, ButtonPaint.SurfaceFill(ButtonStyle.Tonal, state, p)) >= Contrast.Mark,
                            $"tonal selected ring contrast: {p.Name}, {p.Accent}");
                }

                Expect(ButtonPaint.Face(ButtonStyle.Outlined, ButtonState.Rest, p).Stroke == p.Faint,
                    $"outlined rest border: {p.Name}, {p.Accent}");
                Expect(ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Rest, p).Ink == Contrast.OnAccent(p),
                    $"filled mode text choice: {p.Name}, {p.Accent}");
            }

        var snow = Palette.Get("snow", false);
        Expect(ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Hover, snow).Fill == Color.Parse("#296DD8")
            && ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Pressed, snow).Fill == Color.Parse("#245EBB"),
            "Snow filled hover and pressed match the independent lab colors");

        var samplePalette = Palette.All[0];
        var styles = Enum.GetValues<ButtonStyle>();
        var buttons = styles.Select(style => UiButton.Create(new ButtonSpec
        {
            Kind = ButtonKind.Text,
            Style = style,
            Label = style.ToString(),
            Name = style.ToString(),
        }, samplePalette)).ToArray();
        Expect(buttons.All(button => button.Content is Border && button.Classes.Contains("ui-button")), "every appearance builds the shared face");
        Expect(buttons.Select(Avalonia.Automation.AutomationProperties.GetName).SequenceEqual(styles.Select(style => style.ToString())),
            "all appearances expose their accessible name");
        var disabledButton = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "Disabled", Name = "Disabled" }, samplePalette);
        disabledButton.IsEnabled = false;
        Expect(!disabledButton.Focusable && disabledButton.Content is Border disabledFace && Near(disabledFace.Opacity, Paint.DisabledIcon),
            "disabled face uses the shared half-opacity and is not focusable");
        var pin = UiButton.Create(new ButtonSpec { Icon = Icons.KeepOnTop, Toggled = true, ToggledIcon = Icons.KeepOnTopFilled }, Palette.All[0]);
        var pinFace = (Border)pin.Content!;
        Expect(pinFace.Background is SolidColorBrush pinFill && Near(Alpha(pinFill.Color), ButtonTokens.TonalRestLight), "pin uses Tonal rest backwash");

        var sourceRoot = FindControlSourceRoot();
        Expect(sourceRoot is not null, "product source root found");
        if (sourceRoot is not null)
        {
            var product = Path.Combine(sourceRoot, "product", "AntiNotepad");
            var kitSource = File.ReadAllText(Path.Combine(product, "UI", "Kit.cs"));
            Expect(Regex.IsMatch(kitSource, @"new\[\]\s*\{\s*""plain""\s*,\s*""ui-button""\s*\}")
                && kitSource.Contains("Class(buttonClass)", StringComparison.Ordinal),
                "stock presenter chrome stays suppressed for menu plain and shared ui-button classes");
            var uiButtonSource = File.ReadAllText(Path.Combine(product, "UI", "Controls", "Buttons", "UiButton.cs"));
            Expect(Regex.IsMatch(uiButtonSource, @"highlightFade\s*=\s*Anim\.Run\(button,\s*MotionTokens\.HoverWash\s*,")
                && !Regex.IsMatch(uiButtonSource, @"MotionTokens\.Win11Fast\b"),
                "glyph highlight path uses the shared 83 ms hover duration without a 167 ms token");
            var builders = Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
                .Where(path => !Path.GetRelativePath(product, path).StartsWith("SelfTest", StringComparison.OrdinalIgnoreCase))
                .SelectMany(path => Regex.Matches(File.ReadAllText(path), @"\bnew\s+Button\s*(?:\(|\{)")
                    .Select(_ => Path.GetRelativePath(sourceRoot, path).Replace('\\', '/')))
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray();
            Expect(builders.SequenceEqual(["product/AntiNotepad/UI/Controls/Buttons/UiButton.cs", "product/AntiNotepad/UI/PadMenu.cs"], StringComparer.Ordinal),
                "button builders stay in UiButton and the planned PadMenu allowance");
        }

        report = failures.Count == 0 ? "four appearances, locked steps, disabled opacity and 72 palette/accent combinations pass" : string.Join("; ", failures.Take(12));
        return failures.Count == 0;
    }

    /// <summary>Finds this worktree from the built application or the current directory.</summary>
    private static string? FindControlSourceRoot()
    {
        static string? Find(string start)
        {
            for (var directory = new DirectoryInfo(Path.GetFullPath(start)); directory is not null; directory = directory.Parent)
                if (File.Exists(Path.Combine(directory.FullName, "product", "AntiNotepad", "AntiNotepad.csproj")))
                    return directory.FullName;
            return null;
        }

        return Find(AppContext.BaseDirectory) ?? Find(Environment.CurrentDirectory);
    }
}
