// Capability checks for the Settings control family.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Controls.Navigation;
using AntiNotepad.UI.Motion;
using Avalonia.Media;
namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks Settings geometry, behavior, and palette contrast.</summary>
    private static bool ControlsSettingsChecks(out string report)
    {
        if (Application.Current is null) AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var p = Palette.Get("paper", false);
        var saved = ButtonTokens.Box;
        try
        {
            foreach (var box in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
            {
                ButtonTokens.Box = box;
                foreach (var kind in Enum.GetValues<SettingsItemKind>())
                {
                    var item = new SettingsItem(p, new SettingsItemSpec { Title = "Title", Kind = kind });
                    item.Measure(new Size(400, double.PositiveInfinity));
                    Expect(item.DesiredSize.Height >= 64, $"{kind} row minimum at {box}");
                }
                var sub = new SettingsSubItem(p, "Nested", new TextBlock());
                sub.Measure(new Size(400, double.PositiveInfinity));
                Expect(sub.DesiredSize.Height >= 56 && sub.Padding.Left == 52, $"sub-row geometry at {box}");
                var header = SettingsHeader.Make(p, "Title", () => { });
                Expect(header is Grid grid && grid.Children.OfType<Button>().Any(button => button.Width == box && button.Height == box), $"header close box at {box}");
            }
        }
        finally { ButtonTokens.Box = saved; }
        var card = SettingsGroup.Make(p, new Border(), new Border(), new Border());
        Expect(card.Child is StackPanel { Children.Count: 5 } stack && stack.Children[1] is Border { Height: 1 } && stack.Children[3] is Border { Height: 1 }, "card separators");
        var disabled = new SettingsItem(p, new SettingsItemSpec { Disabled = true, Kind = SettingsItemKind.Navigate });
        Expect(disabled.Opacity == Paint.DisabledIcon && !disabled.IsEnabled, "disabled opacity");
        var focus = new SettingsItem(p, new SettingsItemSpec { Kind = SettingsItemKind.Navigate });
        focus.SetFocus(NavigationMethod.Pointer); Expect(focus.Ring.Opacity == 0, "pointer focus ring hidden");
        focus.SetFocus(NavigationMethod.Tab); Expect(focus.Ring.Opacity == 1, "tab focus ring visible");
        focus.SetFocus(NavigationMethod.Directional); Expect(focus.Ring.Opacity == 1, "directional focus ring visible");
        var reduced = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            var expander = new SettingsExpander(p, new SettingsItemSpec { Title = "Expand" }, false, new SettingsSubItem(p, "Sub", new TextBlock()));
            Expect(!expander.Body.IsVisible, "closed body hidden");
            expander.Open = true; Expect(expander.Body.IsVisible && double.IsNaN(expander.Body.Height), "reduced open instant");
            expander.Open = false; Expect(!expander.Body.IsVisible && expander.Body.Height == 0, "reduced close instant");
            expander.Force(true); Expect(expander.Body.IsVisible, "force open");
        }
        finally { Anim.Reduced = reduced; }
        var sidebar = new SettingsSidebar(p, ["One", "Two", "Three"], [Icons.List, Icons.List, Icons.List]);
        Anim.Reduced = true;
        sidebar.Selected = 2;
        Expect(sidebar.Bar.RenderTransform is TranslateTransform { Y: 86 }, "sidebar selected bar position");
        Anim.Reduced = reduced;
        Expect(SettingsTokens.PageRise == 6 && MotionTokens.Win11Fast == 167, "page rise and duration");
        Expect(SettingsSidebar.BarY(0) == 10 && SettingsSidebar.BarY(2) == 86, "sidebar bar targets");
        Expect(sidebar.Tints[2].Background is ISolidColorBrush tint && tint.Color.A == (byte)Math.Round(Paint.SelectedTint(p.Dark) * 255), "sidebar selected tint");
        sidebar.Selected = -1; Expect(!sidebar.Bar.IsVisible, "sidebar no selection");
        sidebar.Compact = true; Expect(sidebar.Labels.All(label => !label.IsVisible), "sidebar compact labels");
        var tabs = new TabBar(p, [new("One"), new("Disabled", Enabled: false), new("Three")]);
        Expect(tabs.Next(0, 1) == 2 && tabs.Next(2, -1) == 0, "tabs skip disabled");
        Expect(tabs.Buttons[1].Opacity == Paint.DisabledIcon, "disabled tab opacity");
        Expect(TabBar.BarWidth(100) == 88, "tab bar width");
        var transitionHost = new Border(); var page = new Border();
        var wasReduced = Anim.Reduced;
        try { Anim.Reduced = true; PageTransition.Show(transitionHost, page); Expect(page.RenderTransform is TranslateTransform { Y: 0 } && page.Opacity == 1, "reduced page settles without rise"); }
        finally { Anim.Reduced = wasReduced; }
        Expect(SettingsSection.Make(p, "Title") is TextBlock { Text: "TITLE" }, "section builds");
        foreach (var palette in Palette.All)
            foreach (var accent in Palette.Accents.Select(a => (string?)a.Hex).Prepend(null).Append("#7651A8"))
            {
                var q = palette.Customize(accent, "default");
                Expect(Contrast.Ratio(SettingsPaint.Title(q), q.Surface) >= Contrast.Text, $"title contrast {q.Name} {accent}");
                Expect(Contrast.Ratio(SettingsPaint.Chevron(q), q.Surface) >= Contrast.Mark, $"chevron contrast {q.Name} {accent}");
                Expect(SettingsPaint.Line(q).Color.A > 0, $"line visible {q.Name} {accent}");
            }
        var root = FindControlSourceRoot();
        if (root is not null)
        {
            var path = Path.Combine(root, "product", "AntiNotepad", "UI", "Controls", "Settings");
            Expect(!Directory.EnumerateFiles(path, "*.cs").Any(file => Regex.IsMatch(File.ReadAllText(file), @"(?:FromMilliseconds|Anim\.Run\([^,]+,)\s*\(?\s*[1-9]\d*")), "duration tokens");


        }
        report = failures.Count == 0 ? "geometry, behavior and palettes pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }

    /// <summary>Checks that control construction and Settings colors use shared helpers.</summary>
    private static bool ControlsSourceChecks(out string report)
    {
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var root = FindControlSourceRoot();
        if (root is null) { report = "source root missing"; return false; }
        var path = Path.Combine(root, "product", "AntiNotepad", "UI", "Controls", "Settings");
        var controls = Path.GetDirectoryName(path)!;
        var allowedButtons = new[] { "Buttons/UiButton.cs", "Buttons/RowButton.cs", "Menus/MenuStyle.cs" };
        var files = Directory.EnumerateFiles(controls, "*.cs", SearchOption.AllDirectories).ToArray();
        var buttonViolations = files.Where(file => !allowedButtons.Contains(Path.GetRelativePath(controls, file).Replace('\\', '/'))
            && Regex.IsMatch(File.ReadAllText(file), @"\bnew\s+Button\s*(?:\(|\{)"))
            .Select(file => Path.GetRelativePath(controls, file)).ToArray();
        Expect(buttonViolations.Length == 0, "direct buttons: " + string.Join(", ", buttonViolations));
        var colorViolations = new[] { path, Path.Combine(controls, "Navigation") }
            .SelectMany(dir => Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
            .Where(file => !file.EndsWith("SettingsPaint.cs", StringComparison.Ordinal) && Regex.IsMatch(File.ReadAllText(file), @"\b(?:Color\.FromRgb|Color\.FromArgb|Colors\.)"))
            .Select(file => Path.GetRelativePath(controls, file)).ToArray();
        Expect(colorViolations.Length == 0, "direct colors: " + string.Join(", ", colorViolations));
        report = failures.Count == 0 ? "shared button and color helpers" : string.Join("; ", failures);
        return failures.Count == 0;
    }

}
