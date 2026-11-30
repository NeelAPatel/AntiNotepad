// Checks that all tooltip anchors share one themed, keyboard-accessible card.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks tooltip styling, caching, keyboard settings and the single wrapper boundary.</summary>
    private static bool ControlsTooltipChecks(out string report)
    {
        var failures = new List<string>();
        void Expect(bool condition, string name)
        {
            if (!condition) failures.Add(name);
        }

        var anchor = new Border();
        var palette = Palette.All[0];
        Tip.Set(anchor, "Open note", "Ctrl+O", "Choose a note first", palette);
        var first = ToolTip.GetTip(anchor) as Border;
        Expect(first is not null, "tooltip card is attached to stock ToolTip");
        Expect(ToolTip.GetShowDelay(anchor) == TimingTokens.TooltipDelayMs, "shared show delay");
        Expect(ToolTip.GetPlacement(anchor) == PlacementMode.Bottom && ToolTip.GetVerticalOffset(anchor) == TooltipTokens.AnchorGap,
            "below-anchor placement and gap");
        Expect(ToolTip.GetShowOnDisabled(anchor), "disabled anchors keep their tooltip");
        Expect(first is { CornerRadius.TopLeft: Shape.Control, BorderThickness.Left: Shape.Thin }
            && first.Margin == new Thickness(8, 2, 8, 12)
            && first.Padding == TooltipTokens.Padding
            && first.Background is SolidColorBrush surface && surface.Color == palette.Surface,
            "card geometry and palette surface");
        var shortcut = first?.Child is StackPanel { Children.Count: 2 } tooltipLines
            && tooltipLines.Children[0] is Grid main && main.Children.Count > 1
            && main.Children[1] is TextBlock shortcutText ? shortcutText : null;
        var measuredLabel = first?.Child is StackPanel { Children.Count: 2 } measuredLines
            && measuredLines.Children[0] is Grid measuredMain
            && measuredMain.Children[0] is TextBlock labelText ? labelText : null;
        var maxLabelWidth = TooltipTokens.MaxWidth - TooltipTokens.Padding.Left - TooltipTokens.Padding.Right;
        Expect(TooltipTokens.ShortcutGap == 16 && shortcut is { } gapShortcut
            && gapShortcut.Margin.Left == TooltipTokens.ShortcutGap
            && measuredLabel is not null && measuredLabel.MaxWidth >= 0 && measuredLabel.MaxWidth <= maxLabelWidth,
            "shortcut gap and measured width reserve space for the label");
        Expect(first?.Child is StackPanel { Children.Count: 2 }, "shortcut and disabled reason occupy separate lines");

        Tip.Set(anchor, "Open note", "Ctrl+O", "Choose a note first", palette);
        Expect(ReferenceEquals(first, ToolTip.GetTip(anchor)), "unchanged text reuses the card");
        var dark = Palette.Get("ink", true);
        Tip.Set(anchor, "Open note", "Ctrl+O", "Choose a note first", dark);
        Expect(!ReferenceEquals(first, ToolTip.GetTip(anchor)) && ToolTip.GetTip(anchor) is Border { Background: SolidColorBrush darkSurface } && darkSurface.Color == dark.Surface,
            "palette change rebuilds the card");
        Tip.Set(anchor, null, palette: dark);
        Expect(ToolTip.GetTip(anchor) is null, "null clears the dynamic editor tip");
        Tip.Set(anchor, null, palette: dark);

        var sourceRoot = FindControlSourceRoot();
        Expect(sourceRoot is not null, "product source root found");
        if (sourceRoot is not null)
        {
            var product = Path.Combine(sourceRoot, "product", "AntiNotepad");
            var sourceFiles = Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
                .Where(path => !Path.GetRelativePath(product, path).StartsWith("SelfTest", StringComparison.OrdinalIgnoreCase))
                .Select(path => (Path: path, Text: File.ReadAllText(path)))
                .ToArray();
            var directTipSources = sourceFiles
                .Where(source => Regex.IsMatch(source.Text, @"ToolTip\.SetTip\s*\("))
                .Select(source => Path.GetRelativePath(sourceRoot, source.Path).Replace('\\', '/'))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            var wrapperCalls = sourceFiles.Sum(source => Regex.Matches(source.Text, @"\bTip\.Set\s*\(").Count);
            var tipFile = Path.Combine(product, "UI", "Controls", "Tooltips", "Tip.cs");
            var tipSource = File.ReadAllText(tipFile);
            Expect(directTipSources.SequenceEqual(["product/AntiNotepad/UI/Controls/Tooltips/Tip.cs"], StringComparer.Ordinal),
                "ToolTip.SetTip stays inside Tip");
            Expect(wrapperCalls == 8, "all eight tooltip sites use Tip.Set");
            Expect(tipSource.Contains("NavigationMethod.Tab", StringComparison.Ordinal)
                && tipSource.Contains("NavigationMethod.Directional", StringComparison.Ordinal)
                && tipSource.Contains("ToolTip.SetShowOnDisabled(anchor, true)", StringComparison.Ordinal)
                && tipSource.Contains("Key.Escape", StringComparison.Ordinal)
                && tipSource.Contains("ToolTip.SetIsOpen(anchor, false)", StringComparison.Ordinal),
                "keyboard focus, blur and Escape behavior");
            Expect(tipSource.Contains("key.Measure(Size.Infinity)", StringComparison.Ordinal)
                && tipSource.Contains("- shortcutWidth", StringComparison.Ordinal)
                && !File.ReadAllText(Path.Combine(product, "Theme", "TooltipTokens.cs")).Contains("ShortcutColumnWidth", StringComparison.Ordinal),
                "shortcut width is measured instead of reserved by a fixed column token");
        }

        report = failures.Count == 0 ? "shared card, cache, theme, delay and eight call sites pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }

    /// <summary>Reads the main line from a tooltip card for existing UI behavior checks.</summary>
    private static string? TipMainText(Control anchor) => ToolTip.GetTip(anchor) is Border { Child: Grid grid }
        && grid.Children.FirstOrDefault() is TextBlock text ? text.Text : null;
}
