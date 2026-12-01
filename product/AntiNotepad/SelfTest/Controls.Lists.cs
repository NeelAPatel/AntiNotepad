// Checks choice-field layout, selection layers, and list contrast.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks choice specs, selected-row hover, popup sizing, and palette contrast.</summary>
    private static bool ControlsListsChecks(out string report)
    {
        if (Application.Current is null)
            AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }

        var selected = "";
        var options = new[]
        {
            new ChoiceOption("one", "One"),
            new ChoiceOption("two", "Two"),
            new ChoiceOption("three", "Three"),
        };
        var choice = new ChoiceField(Palette.Get("paper", false), new ChoiceSpec
        {
            Options = options,
            SelectedValue = "two",
            Name = "Test choice",
            Changed = value => selected = value,
        });
        Expect(choice.Combo.SelectedItem is ChoiceOption { Value: "two" }, "ChoiceSpec selects its matching value");
        choice.Combo.SelectedIndex = 2;
        Expect(selected == "three", "choice reports its selected value");
        Expect(choice.Combo.MaxDropDownHeight == ListTokens.PopupMaxHeight, "choice popup height uses eight rows");

        var savedBox = ButtonTokens.Box;
        try
        {
            foreach (var height in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
            {
                ButtonTokens.Box = height;
                var field = new ChoiceField(Palette.Get("paper", false), new ChoiceSpec { Options = options, SelectedValue = "one" });
                field.Measure(new Size(320, height));
                field.Arrange(new Rect(0, 0, 240, height));
                Expect(field.Face.Bounds.Height == height, $"choice face follows ButtonTokens.Box={height}");
                Expect(field.Bounds.Width == 240 && field.Combo.Bounds.Width == field.Face.Bounds.Width,
                    $"choice face and ComboBox widths match at {height}");
                Expect(field.MinWidth == ListTokens.ChoiceMinWidth, $"choice minimum width at {height}");
                Expect(ChoiceField.PopupWidth(field.Face.Bounds.Width, field.Combo.Bounds.Width) == field.Face.Bounds.Width,
                    $"popup width follows the face at {height}");
                field.IsEnabled = false;
                Expect(Math.Abs(field.Opacity - Paint.DisabledIcon) < .001, $"disabled choice fades whole control at {height}");
            }
        }
        finally { ButtonTokens.Box = savedBox; }

        var paletteForRow = Palette.Get("paper", false);
        var row = new ListRow(paletteForRow, new ListRowSpec { Label = "Selected", Selected = true, Hovered = true });
        row.Measure(Size.Infinity);
        Expect(row.DesiredSize.Height == ListTokens.RowHeight, "list row height is 32 px");
        Expect(ReferenceEquals(row.Highlight.Children[0], row.Highlight.Tint)
            && ReferenceEquals(row.Highlight.Children[1], row.Highlight.Wash), "selection tint is under the hover wash");
        var tint = (row.Highlight.Tint.Background as SolidColorBrush)?.Color;
        var wash = (row.Highlight.Wash.Background as SolidColorBrush)?.Color;
        Expect(tint is { A: > 0 } && wash is { A: > 0 }, "selected row retains tint and hover wash together");
        Expect(row.Check.Opacity == 1 && row.Highlight.Tint.Opacity == 1 && row.Highlight.Wash.Opacity == 1,
            "selected check and alpha-color layers stay visible without Opacity brushes");
        var disabledRow = new ListRow(paletteForRow, new ListRowSpec { Label = "Disabled", Enabled = false });
        Expect(disabledRow.Opacity == 1 && !disabledRow.IsEnabled,
            "disabled list row dims by color only (lab), not by whole-row opacity");
        var empty = new ChoiceField(paletteForRow, new ChoiceSpec());
        Expect(empty.Combo.SelectedIndex == -1, "empty ChoiceSpec builds as a placeholder");

        var minimumText = double.MaxValue;
        var minimumMark = double.MaxValue;
        var strict = ControlContrast.Strict;
        try
        {
            ControlContrast.Strict = true;
            foreach (var basePalette in Palette.All)
                foreach (var accent in Palette.Accents.Select(item => (string?)item.Hex).Prepend(null).Append("#7651A8"))
                {
                    var palette = basePalette.Customize(accent, "default");
                    foreach (var selectedState in new[] { false, true })
                        foreach (var hovered in new[] { false, true })
                            foreach (var pressed in new[] { false, true })
                            {
                                var surface = RowPaint.Surface(palette, selectedState, hovered, pressed);
                                var ink = RowPaint.TextInk(palette, true, selectedState, hovered, pressed);
                                var textRatio = Contrast.Ratio(ink, surface);
                                minimumText = Math.Min(minimumText, textRatio);
                                Expect(textRatio >= Contrast.Text, $"list text {palette.Name} {accent} selected={selectedState} hover={hovered} press={pressed}");
                                if (!selectedState) continue;
                                var mark = RowPaint.CheckInk(palette, hovered, pressed);
                                var markRatio = Contrast.Ratio(mark, surface);
                                minimumMark = Math.Min(minimumMark, markRatio);
                                Expect(markRatio >= Contrast.Mark, $"list check {palette.Name} {accent} hover={hovered} press={pressed}");
                            }
                }
        }
        finally { ControlContrast.Strict = strict; }

        var sourceRoot = FindControlSourceRoot();
        if (sourceRoot is not null)
        {
            var controls = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls");
            var durationLiterals = Directory.EnumerateFiles(controls, "*.cs", SearchOption.AllDirectories)
                .Where(path => Regex.IsMatch(File.ReadAllText(path), @"Anim\.Run\([^,]+,\s*[1-9]\d*"))
                .ToArray();
            Expect(durationLiterals.Length == 0, "list and menu animations use duration tokens");
        }

        Console.WriteLine($"LIST rows: {minimumText:F3}:1 minimum text, {minimumMark:F3}:1 minimum marks");
        report = failures.Count == 0
            ? "choice specs, 32/40 px face geometry, selected-row hover, popup width, and palette sweeps pass"
            : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
