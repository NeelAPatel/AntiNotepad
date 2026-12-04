// Builds the UI Settings page.
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the UI page.</summary>
internal sealed class UiPage : ISettingsPage
{
    public string Id => "ui";
    public string Name => "UI";
    public Icon Icon => Icons.UiTab;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Window"));
        Control Materials()
        {
            var materials = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.Xs };
            foreach (var (id, name) in new[] { ("acrylic", "Acrylic"), ("mica", "Mica"), ("solid", "Solid") })
                materials.Children.Add(context.Tile(SettingsPictures.MaterialPicture(context.P, id), name, context.S.Material == id, () => context.Set(() => context.S.Material = id, rows: true), 80));
            return materials;
        }
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.Background), "Background", MaterialHint(context), Materials),
            context.S.Material == "solid" ? null : context.Row(() => SettingsIcons.Fl(context.P, Icons.Tint), "Tint", "How much of the desktop shows through",
                () => context.Dropdown([("0.55", "Clear"), ("0.7", "Light"), ("0.82", "Medium"), ("0.92", "Dense")], Closest(context.S.Tint, 0.55, 0.7, 0.82, 0.92), v => context.Set(() => context.S.Tint = Num(v)))),
            context.Row(() => SettingsIcons.ScaleIcon(context.P), "Scale", "Toolbar, panels and text together",
                () => context.Dropdown([("0.9", "90%"), ("1", "100%"), ("1.15", "115%"), ("1.3", "130%"), ("1.5", "150%")], Closest(context.S.UiScale, 0.9, 1, 1.15, 1.3, 1.5), v => context.Set(() => context.S.UiScale = Num(v))))));

        page.Children.Add(context.Group("Controls"));
        page.Children.Add(context.Card([
            .. context.Expander("toolbar", () => SettingsIcons.ToolbarIcon(context.P), "Toolbar and pager", null, context.S.Chrome == "fade" ? "Fade while typing" : "Always visible",
                () => context.SubRow("Show", () => context.Choices([("fade", "Fade while typing"), ("always", "Always visible")], context.S.Chrome, v => context.Set(() => context.S.Chrome = v, rows: true))),
                context.S.Chrome != "fade" ? null : () => context.SubRow("Fade after",
                    () => context.Dropdown([("800", "0.8 seconds"), ("1600", "1.6 seconds"), ("3000", "3 seconds"), ("6000", "6 seconds")], Closest(context.S.FadeAfterMs, 800, 1600, 3000, 6000), v => context.Set(() => context.S.FadeAfterMs = int.Parse(v))))),
            context.Row(null, "Bar style", context.S.Bars switch
                {
                    "overlay" => "Both bars slide in over the note when the pointer reaches the top or bottom edge",
                    "float" => "The top bar slides in at the top; the pager floats just below the window from the bottom edge",
                    _ => "A top bar above the note and the pager below it",
                },
                () => context.Choices([("docked", "Docked"), ("overlay", "Overlay"), ("float", "Float below")], context.S.Bars, v => context.Set(() => context.S.Bars = v, rows: true))),
            context.Row(null, "Show Delete button", "Show the Delete button on the bottom bar", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.ShowDeleteButton, Changed = v => context.Set(() => context.S.ShowDeleteButton = v), Name = "Show Delete button" })),
            context.Row(null, "Show New note button", "Show the New note button on the bottom bar", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.ShowNewNoteButton, Changed = v => context.Set(() => context.S.ShowNewNoteButton = v), Name = "Show New note button" })),
            context.Row(null, "Slot dots", "Choose the appearance of the slot pager", () => context.Choices([("pill", "Pill"), ("quiet", "Quiet")], context.S.SlotDots, v => context.Set(() => context.S.SlotDots = v))),
            context.Row(null, "Edge fade", "Text fades into the top and bottom edges where there is more to scroll", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.EdgeFade, Changed = v => context.Set(() => context.S.EdgeFade = v), Name = "Edge fade" })),
            context.Row(null, "Menu action row", "Cut, copy, paste and delete as buttons across the top", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.MenuActionRow, Changed = v => context.Set(() => context.S.MenuActionRow = v), Name = "Menu action row" })),
            context.Row(null, "Colored menu icons", "Tint a few menu icons with your accent", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.MenuColorIcons, Changed = v => context.Set(() => context.S.MenuColorIcons = v), Name = "Colored menu icons" })),
            context.Row(null, "Dim when pinned", "A pinned pad fades back while you work elsewhere", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.DimWhenPinned, Changed = v => context.Set(() => context.S.DimWhenPinned = v), Name = "Dim when pinned" })),
        ]));
    }

    // Solid switches to software rendering (about 80 MB less memory), which needs a restart either way.
    private static string MaterialHint(SettingsContext context)
    {
        var wantSoftware = context.S.Material == "solid";
        if (wantSoftware != context.SoftwareRendering) return wantSoftware ? $"Restart {AppInfo.Name} to save about 80 MB" : $"Restart {AppInfo.Name} to get the glass back";
        return "Acrylic and Mica use the GPU (~125 MB)\nSolid uses about 80 MB less";
    }

    private static double Num(string v) => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture);

    private static string Closest(double value, params double[] options) =>
        options.MinBy(o => Math.Abs(o - value)).ToString(System.Globalization.CultureInfo.InvariantCulture);
}
