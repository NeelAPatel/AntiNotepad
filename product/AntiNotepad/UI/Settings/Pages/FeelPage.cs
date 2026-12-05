// Builds the Feel Settings page.
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the Feel page.</summary>
internal sealed class FeelPage : ISettingsPage
{
    public string Id => "feel";
    public string Name => "Feel";
    public Icon Icon => Icons.FeelTab;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        Func<SettingsEntry?>[] scrollRows = [
            () => context.SubRow("Style", () => context.Choices([("lines", "Lines"), ("free", "Free"), ("rate", "Rate-matched"), ("wheel", "Wheel-driven")], context.S.Scrolling, v => context.Set(() => context.S.Scrolling = v, rows: true))),
            .. TuningRows(context)];
        if (withPreview) page.Children.Add(context.PreparePreview(feel: true));
        page.Children.Add(context.Group("Scrolling"));
        page.Children.Add(context.Card([
            .. context.Expander("scrolling", () => SettingsIcons.Fl(context.P, Icons.VerticalScroll), "Vertical scroll style", ScrollHint(context.S.Scrolling), ScrollName(context.S.Scrolling),
                scrollRows),
        ]));

        page.Children.Add(context.Group("Switching between notes"));
        page.Children.Add(context.Card([
            .. context.Expander("switching", () => SettingsIcons.Fl(context.P, Icons.HorizontalScroll), "Horizontal scroll style",
                "Swipe sideways to change notes. The page follows your swipe and springs back at the first and last note.",
                "Follow-through",
                () => context.SubRow("Style", () => context.Choices([("follow", "Follow-through")], context.S.HorizontalScrollStyle,
                    v => context.Set(() => context.S.Swipe = v, rows: true)))),
        ]));

        page.Children.Add(context.Group("Motion"));
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.ReduceMotion), "Reduce motion", "No glides, coasts, slides or horizontal overscroll", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.ReduceMotion, Changed = v => context.Set(() => context.S.ReduceMotion = v), Name = "Reduce motion" }))));
    }

    /// <summary>Presets for the chosen scroll style, shown under it.</summary>
    private static Func<SettingsEntry?>[] TuningRows(SettingsContext context) => context.S.Scrolling switch
    {
        "lines" => [() => context.SubRow("Lines per notch", () => context.Choices([("2", "2"), ("3", "3"), ("4", "4"), ("6", "6")], Closest(context.S.LinesPerNotch, 2, 3, 4, 6), v => context.Set(() => context.S.LinesPerNotch = int.Parse(v))))],
        "free" =>
        [
            () => context.SubRow("Push per notch", () => context.Choices([("0.65", "Gentle"), ("1", "Normal"), ("1.5", "Strong")], Closest(context.S.ScrollDistance, 0.65, 1, 1.5), v => context.Set(() => context.S.ScrollDistance = Num(v)))),
            () => context.SubRow("Coast", () => context.Choices([("10", "Short"), ("6", "Normal"), ("3.5", "Long")], Closest(context.S.FreeFriction, 10, 6, 3.5), v => context.Set(() => context.S.FreeFriction = Num(v)))),
        ],
        _ =>
        [
            () => context.SubRow("Distance per click", () => context.Choices([("0.65", "Short"), ("1", "Normal"), ("1.5", "Long")], Closest(context.S.ScrollDistance, 0.65, 1, 1.5), v => context.Set(() => context.S.ScrollDistance = Num(v)))),
            () => context.SubRow("Speed boost", () => context.Choices([("0", "None"), ("0.5", "A little"), ("1", "Normal"), ("1.6", "A lot")], Closest(context.S.ScrollBoost, 0, 0.5, 1, 1.6), v => context.Set(() => context.S.ScrollBoost = Num(v)))),
        ],
    };

    private static string ScrollName(string mode) => mode switch { "free" => "Free", "rate" => "Rate-matched", "wheel" => "Wheel-driven", _ => "Lines" };

    private static string ScrollHint(string mode) => mode switch
    {
        "free" => "Each notch adds speed that coasts",
        "rate" => "Slow clicks glide a little; spin faster to go further",
        "wheel" => "Moves with the wheel, stops when it stops",
        _ => "Each notch glides a few lines",
    };

    private static double Num(string v) => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture);

    private static string Closest(double value, params double[] options) =>
        options.MinBy(o => Math.Abs(o - value)).ToString(System.Globalization.CultureInfo.InvariantCulture);
}
