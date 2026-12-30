// Checks stock flyout construction, hero cells, timing, and menu contrast.
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Menus;
using AntiNotepad.UI.Controls.Lists;
using Avalonia;
using Avalonia.VisualTree;
using Avalonia.Threading;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks neutral specs, the stock flyout path, action cells, and shared row paint.</summary>
    private static bool ControlsMenusChecks(out string report)
    {
        if (Application.Current is null)
            AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var palette = Palette.Get("paper", false);
        var actions = new[]
        {
            new MenuSpec("Delete", "Delete", Icons.Delete, Enabled: false),
            new MenuSpec("Cut", "Ctrl+X", Icons.Cut),
            new MenuSpec("Copy", "Ctrl+C", Icons.Copy),
            new MenuSpec("Paste", "Ctrl+V", Icons.Paste),
            MenuSpec.Separator,
            new MenuSpec("More", Children: [new("Nested option"), MenuSpec.Separator, new("Disabled", Enabled: false)]),
        };
        var flyout = MenuStyle.CreateFlyout(palette, actions, actionRow: true, coloredIcons: false, configurePopup: null);
        Expect(flyout is MenuFlyout, "menu spec builds a stock MenuFlyout");
        Expect(MenuStyle.HeroLabels.SequenceEqual(["Cut", "Copy", "Paste", "Delete"], StringComparer.Ordinal),
            "lab hero row keeps Delete as its fourth cell");
        var hero = MenuStyle.BuildHeroRow(actions, palette, coloredIcons: false, close: () => { });
        Expect(hero is Grid { MinWidth: MenuTokens.HeroColumnsMinWidth }, "hero row reserves four equal cells and three dividers");
        if (hero is Grid heroGrid)
        {
            var cells = heroGrid.Children.OfType<Button>().ToArray();
            Expect(cells.Length == 4 && heroGrid.Children.Count == 7, "hero row contains four cells and three dividers");
            var delete = cells.FirstOrDefault(button => Avalonia.Automation.AutomationProperties.GetName(button) == "Delete");
            Expect(delete is { IsEnabled: false } && Math.Abs(delete.Opacity - MenuTokens.HeroDisabledOpacity) < .001,
                "disabled hero action fades as a whole to .5");
        }
        Expect(typeof(MenuFlyout).IsAssignableFrom(typeof(SkinFlyout)), "SkinFlyout preserves native menu keyboard behavior");
        Expect(MenuTokens.RowHeight == ListTokens.RowHeight && MotionTokens.HoverWash == 83 && MotionTokens.PillFade == 160,
            "menu rows share the list row and approved fade durations");

        var menuItem = new MenuItem { Header = "Item", Tag = "Ctrl+X", ToggleType = MenuItemToggleType.CheckBox, IsChecked = true };
        menuItem.Items.Add(new MenuItem { Header = "Child" });
        var parent = new StackPanel();
        parent.Children.Add(menuItem);
        var host = new Window { Content = parent, ShowActivated = false, ShowInTaskbar = false };
        MenuSkin.Styles(host, palette);
        var savedReduced = Anim.Reduced;
        var savedDriver = Anim.FrameDriverForTesting;
        try
        {
            Anim.Reduced = false;
            var frames = new List<Action<double>>();
            Anim.FrameDriverForTesting = frame => frames.Add(frame);
            host.Show(); Dispatcher.UIThread.RunJobs(); host.UpdateLayout();
            MenuSkin.Retheme(host, palette); host.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            var root = menuItem.GetVisualDescendants().OfType<Border>().FirstOrDefault(b => b.Name == "PART_LayoutRoot");
            var chevron = menuItem.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().FirstOrDefault(p => p.Name == "PART_ChevronPath");
            var tick = menuItem.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().FirstOrDefault(p => p != chevron && p.StrokeThickness == 1);
            Expect(root is not null && chevron?.StrokeThickness == 1 && tick is not null, "menu tick and submenu chevron stroke");
            Expect(menuItem.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Name == "PART_InputGestureText" && t.Text == "Ctrl+X" && t.Foreground is ISolidColorBrush),
                "menu shortcut text is present");
            var enabledForeground = (menuItem.Foreground as ISolidColorBrush)?.Color;
            var childOpacity = menuItem.GetVisualDescendants().OfType<Control>().ToDictionary(child => child, child => child.Opacity);
            var textColors = menuItem.GetVisualDescendants().OfType<TextBlock>()
                .ToDictionary(text => text, text => (text.Foreground as ISolidColorBrush)?.Color);
            var markColors = menuItem.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>()
                .ToDictionary(path => path, path => (path.Stroke as ISolidColorBrush)?.Color);
            foreach (var byParent in new[] { false, true })
            {
                void Enabled(bool value) { if (byParent) parent.IsEnabled = value; else menuItem.IsEnabled = value; }
                frames.Clear(); Enabled(false); foreach (var frame in frames.ToArray()) frame(.5);
                Expect(menuItem.Opacity > .5 && menuItem.Opacity < 1, $"menu disable middle parent={byParent}");
                foreach (var frame in frames.ToArray()) frame(1);
                Expect(Math.Abs(menuItem.Opacity - .5) < .001 && (menuItem.Foreground as ISolidColorBrush)?.Color == enabledForeground
                    && (root?.Background as ISolidColorBrush)?.Color.A == 0, $"menu disabled paint parent={byParent}");
                Expect(childOpacity.All(pair => Math.Abs(pair.Key.Opacity - pair.Value) < .001), $"menu child opacity parent={byParent}");
                ((IPseudoClasses)menuItem.Classes).Set(":pointerover", true); Dispatcher.UIThread.RunJobs();
                Expect((root?.Background as ISolidColorBrush)?.Color.A == 0, $"disabled menu row has no hover wash parent={byParent}");
                ((IPseudoClasses)menuItem.Classes).Set(":pointerover", false);
                Expect(textColors.All(pair => (pair.Key.Foreground as ISolidColorBrush)?.Color == pair.Value)
                    && markColors.All(pair => (pair.Key.Stroke as ISolidColorBrush)?.Color == pair.Value), $"menu disabled colors parent={byParent}");
                frames.Clear(); Enabled(true); foreach (var frame in frames.ToArray()) frame(.5);
                Expect(menuItem.Opacity > .5 && menuItem.Opacity < 1, $"menu enable middle parent={byParent}");
                foreach (var frame in frames.ToArray()) frame(1);
                Expect(Math.Abs(menuItem.Opacity - 1) < .001, $"menu enabled opacity parent={byParent}");
            }
        }
        finally { host.Close(); Anim.Reduced = savedReduced; Anim.FrameDriverForTesting = savedDriver; }

        var minimumText = double.MaxValue;
        var minimumMark = double.MaxValue;
        foreach (var basePalette in Palette.All)
            foreach (var accent in Palette.Accents.Select(item => (string?)item.Hex).Prepend(null).Append("#7651A8"))
            {
                var current = basePalette.Customize(accent, "default");
                foreach (var hovered in new[] { false, true })
                    foreach (var pressed in new[] { false, true })
                    {
                        var surface = RowPaint.Surface(current, selected: false, hovered: hovered, pressed: pressed);
                        var text = Contrast.Ratio(current.Ink, surface);
                        var mark = Contrast.Ratio(Contrast.EnsureOn(current.Ink, surface, Contrast.Mark), surface);
                        minimumText = Math.Min(minimumText, text);
                        minimumMark = Math.Min(minimumMark, mark);
                        Expect(text >= Contrast.Text, $"menu text {current.Name} {accent} hover={hovered} press={pressed}");
                        Expect(mark >= Contrast.Mark, $"menu mark {current.Name} {accent} hover={hovered} press={pressed}");
                    }
            }

        var sourceRoot = FindControlSourceRoot();
        if (sourceRoot is not null)
        {
            var controls = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls");
            var menuSources = Directory.EnumerateFiles(Path.Combine(controls, "Menus"), "*.cs")
                .Select(File.ReadAllText).ToArray();
            Expect(menuSources.Any(source => source.Contains("ShowAtCore", StringComparison.Ordinal)
                && source.Contains("OverlayLayer.GetOverlayLayer", StringComparison.Ordinal)), "first-open presenter is prebuilt in the overlay");
            Expect(menuSources.Any(source => source.Contains("Anim.Run(item, MotionTokens.PillFade", StringComparison.Ordinal)), "menu disabled duration token");
            Expect(!menuSources.Any(source => Regex.IsMatch(source, @"Anim\.Run\([^,]+,\s*[1-9]\d*")),
                "menu animations use duration tokens");
        }

        Console.WriteLine($"MENU rows: {minimumText:F3}:1 minimum text, {minimumMark:F3}:1 minimum marks");
        report = failures.Count == 0
            ? "neutral menu specs, native flyout construction, first-open prebuild, four hero cells, and palette sweeps pass"
            : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
