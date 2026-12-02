// Checks the shared button recipe, palette steps and build boundary.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks the four appearances, locked Filled colors and shared button behavior.</summary>
    private static bool ControlsButtonChecks(out string report)
    {
        var failures = new List<string>();
        var lockedMinimum = double.MaxValue;
        void Expect(bool condition, string name)
        {
            if (!condition) failures.Add(name);
        }

        bool Near(double actual, double expected) => Math.Abs(actual - expected) <= 1.0 / 255;
        bool NearColor(Color actual, Color expected) => Math.Abs(actual.R - expected.R) <= 1
            && Math.Abs(actual.G - expected.G) <= 1 && Math.Abs(actual.B - expected.B) <= 1;
        double Alpha(Color color) => color.A / 255.0;
        Expect(MotionTokens.HoverWash == 83, "hover wash is 83 ms");
        Expect(Enum.GetValues<ButtonStyle>().SequenceEqual([ButtonStyle.Plain, ButtonStyle.Outlined, ButtonStyle.Filled, ButtonStyle.Tonal]),
            "all four button appearances exist");
        Expect(ButtonTokens.IconRadius == 4 && ButtonTokens.IconSize == 20 && ButtonTokens.Target == 32 && ButtonTokens.LargeTarget == 40,
            "icon radius, icon size and default/large targets match the lab");
        Expect(ButtonTokens.SelectedTintDark == .30 && ButtonTokens.SelectedTintLight == .24,
            "one selected tint is shared by button styles");
        Expect(Palette.Get("paper", false).Accent == Color.Parse("#AF5B00"), "Paper amber accent");
        Expect(Palette.Get("ink", true).Accent == Color.Parse("#FFA554"), "Ink amber accent");
        Expect(Palette.Get("paper", false).Caret == Color.Parse("#C2571A")
            && Palette.Get("ink", true).Caret == Color.Parse("#F2B84B"), "Paper and Ink caret colors stay unchanged");

        var lockedRows = new (string Name, bool Dark, string Accent, string RestHex, string HoverHex, string PressedHex)[]
        {
            ("Paper default", false, "#AF5B00", "#C67C40", "#D49B6E", "#AE6D38"),
            ("Snow default", false, "#2F7CF6", "#5193FD", "#7BADFD", "#4781DF"),
            ("Sage default", false, "#4E8A5B", "#649F70", "#89B692", "#588C63"),
            ("Amber", false, "#D9822B", "#E2934A", "#E9AD75", "#C78141"),
            ("Red", false, "#E5484D", "#EF6867", "#F38C8B", "#D25C5B"),
            ("Pink", false, "#D6409F", "#E163AE", "#E888C1", "#C65799"),
            ("Violet", false, "#8E4EC6", "#A977D8", "#BE98E1", "#9569BE"),
            ("Indigo", false, "#3E63DD", "#6688EB", "#8BA5F0", "#5A78CF"),
            ("Blue", false, "#0090FF", "#4BA2FD", "#76B8FD", "#428FDF"),
            ("Teal", false, "#12A594", "#3DB5A4", "#6CC7BA", "#369F90"),
            ("Green", false, "#46A758", "#61B66E", "#87C891", "#55A061"),
            ("Ink default", true, "#FFA554", "#FFA554", "#FFBB7D", "#E0914A"),
            ("Midnight default", true, "#82AAFF", "#82AAFF", "#A0BEFF", "#7296E0"),
            ("Graphite default", true, "#9DA5B4", "#9DA5B4", "#B5BBC6", "#8A919E"),
            ("Amber", true, "#D9822B", "#D9822B", "#E2A05E", "#BF7226"),
            ("Red", true, "#E5484D", "#E96165", "#EE878A", "#CD5559"),
            ("Pink", true, "#D6409F", "#DC5FAF", "#E485C2", "#C2549A"),
            ("Violet", true, "#8E4EC6", "#A978D3", "#BE98DE", "#956ABA"),
            ("Indigo", true, "#3E63DD", "#6B88E5", "#8FA5EB", "#5E78CA"),
            ("Blue", true, "#0090FF", "#0090FF", "#3DABFF", "#007FE0"),
            ("Teal", true, "#12A594", "#12A594", "#4BBBAE", "#109182"),
            ("Green", true, "#46A758", "#46A758", "#72BC80", "#3E934D"),
        };
        Expect(lockedRows.Count(row => !row.Dark) == 11 && lockedRows.Count(row => row.Dark) == 11,
            "all 22 locked rows cover both modes");
        foreach (var row in lockedRows)
        {
            var result = FilledFill.Calculate(Color.Parse(row.Accent), row.Dark);
            var expected = new[] { Color.Parse(row.RestHex), Color.Parse(row.HoverHex), Color.Parse(row.PressedHex) };
            var actual = new[] { result.RestFill, result.HoverFill, result.PressedFill };
            for (var index = 0; index < actual.Length; index++)
            {
                Expect(NearColor(actual[index], expected[index]), $"filled {row.Name} state {index} differs: {actual[index]}");
                var ratio = Contrast.Ratio(ButtonTokens.FilledText, actual[index]);
                lockedMinimum = Math.Min(lockedMinimum, ratio);
                Expect(ratio >= Contrast.Text, $"filled {row.Name} state {index} contrast: {ratio:F4}:1");
            }
        }
        Expect(lockedMinimum >= 4.5 && lockedMinimum < 4.55, $"locked fills retain the 4.5:1 floor and ~4.51 minimum: {lockedMinimum:F4}:1");

        foreach (var palette in Palette.All)
            foreach (var accent in Palette.Accents.Select(value => (string?)value.Hex).Prepend(null))
            {
                var p = palette.Customize(accent, "default");
                var dark = p.Dark;
                var highContrast = p.Id is "contrast-light" or "contrast-dark";
                var selectedTint = dark ? ButtonTokens.SelectedTintDark : ButtonTokens.SelectedTintLight;
                var inkSteps = new[]
                {
                    (ButtonState.Rest, 0.0),
                    (ButtonState.Hover, dark ? .14 : .11),
                    (ButtonState.Pressed, dark ? .28 : .24),
                    (ButtonState.Selected, selectedTint),
                };
                foreach (var (state, expected) in inkSteps)
                {
                    Expect(Near(Alpha(ButtonPaint.Face(ButtonStyle.Plain, state, p).Fill), expected), $"plain {state} alpha: {p.Name}, {p.Accent}");
                    Expect(Near(Alpha(ButtonPaint.Face(ButtonStyle.Outlined, state, p).Fill), expected), $"outlined {state} alpha: {p.Name}, {p.Accent}");
                    var surface = ButtonPaint.SurfaceFill(ButtonStyle.Plain, state, p);
                    Expect(Contrast.Ratio(ButtonPaint.Face(ButtonStyle.Plain, state, p).Ink, surface) >= Contrast.Text,
                        $"plain {state} text contrast: {p.Name}, {p.Accent}");
                }

                if (!highContrast)
                {
                    var filledStates = new[] { ButtonState.Rest, ButtonState.Hover, ButtonState.Pressed, ButtonState.Selected, ButtonState.Disabled };
                    foreach (var state in filledStates)
                    {
                        var face = ButtonPaint.Face(ButtonStyle.Filled, state, p);
                        var ratio = Contrast.Ratio(face.Ink, ButtonPaint.SurfaceFill(ButtonStyle.Filled, state, p));
                        Expect(face.Ink == ButtonTokens.FilledText, $"filled {state} text changes: {p.Name}, {p.Accent}");
                        Expect(ratio >= Contrast.Text, $"filled {state} text contrast: {p.Name}, {p.Accent}: {ratio:F4}:1");
                    }
                    Expect(Contrast.Ratio(ButtonPaint.Face(ButtonStyle.Filled, ButtonState.Selected, p).Stroke,
                        ButtonPaint.SurfaceFill(ButtonStyle.Filled, ButtonState.Selected, p)) >= Contrast.Mark,
                        $"filled selected ring contrast: {p.Name}, {p.Accent}");
                }

                var tonalSteps = new[]
                {
                    (ButtonState.Rest, dark ? .18 : .14),
                    (ButtonState.Hover, dark ? .34 : .30),
                    (ButtonState.Pressed, dark ? .52 : .48),
                    (ButtonState.Selected, selectedTint),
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
            }

        foreach (var dark in new[] { false, true })
        {
            var custom = Palette.Get(dark ? "ink" : "paper", dark).Customize("#7651A8", "default");
            var fill = FilledFill.Calculate(custom.Accent, dark);
            foreach (var color in new[] { fill.RestFill, fill.HoverFill, fill.PressedFill })
                Expect(Contrast.Ratio(ButtonTokens.FilledText, color) >= Contrast.Text,
                    $"custom {(dark ? "dark" : "light")} accent reaches 4.5:1: {color}");
            foreach (var state in Enum.GetValues<ButtonState>())
            {
                var face = ButtonPaint.Face(ButtonStyle.Filled, state, custom);
                Expect(face.Ink == ButtonTokens.FilledText
                    && Contrast.Ratio(face.Ink, ButtonPaint.SurfaceFill(ButtonStyle.Filled, state, custom)) >= Contrast.Text,
                    $"custom {(dark ? "dark" : "light")} Filled text stays fixed and readable in {state}");
            }
        }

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
        var iconButton = UiButton.Icon(Icons.Delete, "Delete", samplePalette, () => { });
        var iconFace = (Border)iconButton.Content!;
        var glyph = (GlyphIcon)iconFace.Child!;
        glyph.Measure(Size.Infinity);
        var largeIconButton = UiButton.Icon(Icons.Delete, "Large delete", samplePalette, () => { }, size: ButtonTokens.LargeTarget);
        Expect(iconButton.Width == ButtonTokens.Target && iconButton.Height == ButtonTokens.Target
            && iconFace.CornerRadius.TopLeft == ButtonTokens.IconRadius
            && glyph.DesiredSize.Width == ButtonTokens.IconSize + ChromeTokens.GlyphIconBoxExtra
            && largeIconButton.Width == ButtonTokens.LargeTarget && largeIconButton.Height == ButtonTokens.LargeTarget,
            "icon-only buttons use 20 px glyphs in 32 px default and 40 px opt-in targets");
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
            var styleSource = File.ReadAllText(Path.Combine(product, "UI", "Controls", "Styles", "LibraryStyles.cs"));
            Expect(Regex.IsMatch(styleSource, @"new\[\]\s*\{\s*""plain""\s*,\s*""ui-button""\s*\}")
                && styleSource.Contains("Class(buttonClass)", StringComparison.Ordinal),
                "stock presenter chrome stays suppressed for menu plain and shared ui-button classes");
            var uiButtonSource = File.ReadAllText(Path.Combine(product, "UI", "Controls", "Buttons", "UiButton.cs"));
            Expect(uiButtonSource.Contains("public static Button Icon(", StringComparison.Ordinal)
                && uiButtonSource.Contains("public static Button Plain(", StringComparison.Ordinal),
                "icon and plain factories belong to the shared button control");
            Expect(Regex.IsMatch(uiButtonSource, @"highlightFade\s*=\s*Anim\.Run\(button,\s*MotionTokens\.HoverWash\s*,")
                && Regex.IsMatch(uiButtonSource, @"focusFade\s*=\s*Anim\.Run\(button,\s*MotionTokens\.HoverWash\s*,")
                && uiButtonSource.Contains("e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional", StringComparison.Ordinal)
                && uiButtonSource.Contains("SetState(ButtonState.Pressed);", StringComparison.Ordinal)
                && !uiButtonSource.Contains("SetState(ButtonState.Pressed, true)", StringComparison.Ordinal)
                && uiButtonSource.Contains("MotionTokens.PillFade", StringComparison.Ordinal)
                && !Regex.IsMatch(uiButtonSource, @"MotionTokens\.Win11Fast\b"),
                "focus ring follows keyboard focus, hover and press use 83 ms, disabled fades use 160 ms");
            var builders = Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
                .Where(path => !Path.GetRelativePath(product, path).StartsWith("SelfTest", StringComparison.OrdinalIgnoreCase))
                .SelectMany(path => Regex.Matches(File.ReadAllText(path), @"\bnew\s+Button\s*(?:\(|\{)")
                    .Select(_ => Path.GetRelativePath(sourceRoot, path).Replace('\\', '/')))
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray();
            Expect(builders.SequenceEqual(["product/AntiNotepad/UI/Controls/Buttons/RowButton.cs", "product/AntiNotepad/UI/Controls/Buttons/UiButton.cs", "product/AntiNotepad/UI/Controls/Menus/MenuStyle.cs"], StringComparer.Ordinal),
                "button builders stay in RowButton, UiButton and the shared MenuStyle");
        }

        Console.WriteLine($"BUTTON filled states: {lockedMinimum:F4}:1 minimum across 22 locked rows");
        report = failures.Count == 0 ? "four appearances, 22 locked Filled rows, custom accents and lab geometry pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }

    /// <summary>Checks that the retired shared helper and its references stay absent.</summary>
    private static bool RetiredKitChecks(out string report)
    {
        var root = FindControlSourceRoot();
        if (root is null)
        {
            report = "product source root not found";
            return false;
        }

        var product = Path.Combine(root, "product", "AntiNotepad");
        var retiredFile = Path.Combine(product, "UI", "Ki" + "t.cs");
        var reference = new Regex(@"\b" + "Ki" + @"t\s*\.");
        var references = Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
            .Where(path => reference.IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(product, path))
            .ToArray();
        var passed = !File.Exists(retiredFile) && references.Length == 0;
        report = passed ? "retired helper and references absent" : $"retired file exists: {File.Exists(retiredFile)}; references: {string.Join(", ", references)}";
        return passed;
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
