// Checks toggle specs, lab geometry, keyboard behavior, contrast and shared control construction.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks switch, segmented and chip behavior, geometry and palette contrast.</summary>
    private static bool ControlsToggleChecks(out string report)
    {
        if (Application.Current is null)
            AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        var minimumText = double.MaxValue;
        var minimumMark = double.MaxValue;
        void Expect(bool condition, string name)
        {
            if (!condition) failures.Add(name);
        }

        Expect(ToggleTokens.FaceHeight == 32 && ToggleTokens.HitHeight == 32 && ToggleTokens.SegmentHitHeight == 40,
            "toggle and segment face and hit heights match the lab");
        Expect(ToggleTokens.SegmentMinWidth == 32 && ToggleTokens.SegmentInset == 14,
            "segment minimum and label insets match the lab");
        Expect(ToggleTokens.TrackWidth == 40 && ToggleTokens.TrackHeight == 20 && ToggleTokens.TrackBorder == 1
            && ToggleTokens.KnobRest == 12 && ToggleTokens.KnobHover == 14 && ToggleTokens.KnobPressedWidth == 17 && ToggleTokens.KnobInset == 4,
            "switch track, thumb and inset match the lab");
        Expect(ToggleTokens.FocusThickness == 2 && ToggleTokens.FocusOutset == 4 && Marks.Stroke == 1.5,
            "focus ring and shared marks use the lab strokes");
        Expect(Paint.SelectedTint(false) == .24 && Paint.SelectedTint(true) == .30,
            "segments and chips use the shared selected tint");

        var palette = Palette.All[0];
        var changedValue = false;
        var toggle = new UiToggle(palette, new UiToggleSpec
        {
            Value = false,
            Changed = value => changedValue = value,
            Name = "Toggle test",
        });
        toggle.SetValue(true);
        Expect(toggle.Value && changedValue, "switch exposes its value and notifies on change");
        Expect(toggle.Hit.MinHeight == ToggleTokens.HitHeight && toggle.Face is Border { Width: ToggleTokens.TrackWidth, Height: ToggleTokens.TrackHeight },
            "switch exposes its 32 px hit box and 40 by 20 face");
        toggle.ForcePreview("Disabled-on");
        Expect(toggle.Value && !toggle.IsEnabled && Math.Abs(toggle.Opacity - Paint.DisabledIcon) < .001,
            "disabled-on preview retains state and half opacity");

        var changedIndex = -1;
        var selector = new SegmentedControl(palette, new SegmentedSpec
        {
            Options = ["Smooth", "Follow", "Rate"],
            Selected = 0,
            Changed = index => changedIndex = index,
            Name = "Selector test",
        });
        selector.Measure(Size.Infinity);
        var before = selector.Hits.Select(hit => hit.DesiredSize.Width).ToArray();
        selector.Arrange(new Rect(selector.DesiredSize));
        selector.Select(2);
        Expect(selector.IndicatorBounds.Width == selector.Hits[2].Bounds.Width && selector.IndicatorBounds.Height == ToggleTokens.FaceHeight,
            "measured indicator matches its selected face");
        selector.Measure(Size.Infinity);
        var after = selector.Hits.Select(hit => hit.DesiredSize.Width).ToArray();
        Expect(selector.SelectedIndex == 2 && changedIndex == 2, "segment selection is exposed and reported");
        Expect(before.SequenceEqual(after) && before.All(width => width >= ToggleTokens.SegmentMinWidth),
            "reserved semibold labels keep every segment width stable");
        Expect(selector.Hits.All(hit => hit.MinHeight == ToggleTokens.SegmentHitHeight)
            && selector.Face.Height == ToggleTokens.FaceHeight,
            "segment hit height and indicator face match the lab");
        selector.ForcePreview("Pressed");
        Expect(selector.SelectedIndex == 0, "segment preview can set its pressed state");

        var changedChip = -1;
        var chips = new ChipGroup(palette, new ChipSpec
        {
            Options = ["C#", "F#", "Python"],
            Selected = [true, false, false],
            Changed = (index, _) => changedChip = index,
            Name = "Chip test",
        });
        chips.Select(1, true);
        Expect(chips.Selected.SequenceEqual([true, true, false]) && changedChip == 1,
            "chip values are independent and report the changed index");
        Expect(chips.Hits.Count == 3 && chips.Faces.Count == 3 && chips.Hits.All(hit => hit.MinHeight == ToggleTokens.HitHeight),
            "chip group builds one face and 32 px hit target per option");
        chips.ForcePreview("Pressed");
        Expect(chips.Selected.SequenceEqual([false, false, false]), "chip preview supports the pressed state");

        var switchSpec = new UiToggleSpec();
        foreach (var basePalette in Palette.All)
            foreach (var accent in Palette.Accents.Select(value => (string?)value.Hex).Prepend(null))
            {
                var p = basePalette.Customize(accent, "default");
                foreach (var selected in new[] { false, true })
                {
                    foreach (var wash in new[] { 0.0, ToggleTokens.Hover(p.Dark), ToggleTokens.Pressed(p.Dark) })
                    {
                        var baseFill = Contrast.Over(p.Accent, selected ? Paint.SelectedTint(p.Dark) : 0, p.Surface);
                        var surface = Contrast.Over(p.Ink, wash, baseFill);
                        var textRatio = Contrast.Ratio(TogglePaint.OptionInk(p, selected, wash), surface);
                        minimumText = Math.Min(minimumText, textRatio);
                        Expect(textRatio >= Contrast.Text, $"segment/chip text contrast {p.Name}, selected={selected}, wash={wash:F2}: {textRatio:F3}:1");

                        var borderRatio = Contrast.Ratio(TogglePaint.SwitchBorder(p, switchSpec, selected), p.Surface);
                        minimumMark = Math.Min(minimumMark, borderRatio);
                        Expect(borderRatio >= Contrast.Mark, $"switch border contrast {p.Name}, selected={selected}: {borderRatio:F3}:1");
                        var track = TogglePaint.SwitchFill(p, selected, wash == 0 ? 0 : wash == ToggleTokens.Hover(p.Dark) ? 1 : 2);
                        var knobRatio = Contrast.Ratio(TogglePaint.SwitchKnob(p, selected, wash == 0 ? 0 : wash == ToggleTokens.Hover(p.Dark) ? 1 : 2), track);
                        minimumMark = Math.Min(minimumMark, knobRatio);
                        Expect(knobRatio >= Contrast.Mark, $"switch thumb contrast {p.Name}, selected={selected}, wash={wash:F2}: {knobRatio:F3}:1");
                    }

                    foreach (var tintOpacity in new[] { 0.0, .25, .5, .75, 1.0 })
                        foreach (var wash in new[] { 0.0, ToggleTokens.Hover(p.Dark), ToggleTokens.Pressed(p.Dark) })
                            Expect(TogglePaint.HasOptionContrast(p, selected, wash, tintOpacity),
                                $"chip transition text contrast {p.Name}, selected={selected}, tint={tintOpacity:F2}, wash={wash:F2}");
                }

                var focus = Contrast.Over(p.Ink, Paint.FocusBorder, p.Surface);
                var focusRatio = Contrast.Ratio(focus, p.Surface);
                minimumMark = Math.Min(minimumMark, focusRatio);
                Expect(focusRatio >= Contrast.Mark, $"focus ring contrast {p.Name}: {focusRatio:F3}:1");
            }

        var sourceRoot = FindControlSourceRoot();
        Expect(sourceRoot is not null, "product source root found");
        if (sourceRoot is not null)
        {
            var toggles = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls", "Toggles");
            var views = new[] { "UiToggle.cs", "SegmentedControl.cs", "ChipGroup.cs" }
                .Select(name => File.ReadAllText(Path.Combine(toggles, name))).ToArray();
            Expect(views.All(source => source.Contains("UiButton.CreateHost", StringComparison.Ordinal)),
                "selection hit targets use the shared stock button host");
            Expect(views.All(source => !Regex.IsMatch(source, @"new\s+(?:Button|FuncControlTemplate\s*<Button>)\b")),
                "selection controls do not replace stock button templates");
            Expect(views.All(source => !Regex.IsMatch(source, @"Anim\.Run\s*\([^,]+,\s*\d+(?:\.\d+)?")),
                "selection animations use shared duration tokens");
            var segmentSource = views[1];
            Expect(segmentSource.Contains("Key.Left", StringComparison.Ordinal) && segmentSource.Contains("Key.Right", StringComparison.Ordinal)
                && segmentSource.Contains("Key.Home", StringComparison.Ordinal) && segmentSource.Contains("Key.End", StringComparison.Ordinal),
                "single selection supports arrow, Home and End keys");
            Expect(views.All(source => source.Contains("decorative: false", StringComparison.Ordinal)
                && source.Contains("MotionTokens.HoverWash", StringComparison.Ordinal)),
                "hover and focus fades remain short with reduced motion enabled");
        }

        Console.WriteLine($"TOGGLE contrast: {minimumText:F3}:1 text and {minimumMark:F3}:1 marks across palettes and accents");
        report = failures.Count == 0
            ? $"switch, segmented and chip contracts pass; minimum contrast {minimumText:F3}:1 text, {minimumMark:F3}:1 marks"
            : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
