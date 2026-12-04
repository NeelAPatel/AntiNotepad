// Builds the System Settings page.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Model;
using AntiNotepad.Platform;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the System page.</summary>
internal sealed class SystemPage : ISettingsPage
{
    public string Id => "system";
    public string Name => "System";
    public Icon Icon => Icons.System;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Shortcuts"));
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.Keyboard), $"Show or hide {AppInfo.Name}", null, () => HotkeyControl(context, () => context.Host.HotkeyStatus, text => context.Host.RegisterHotkey(text) && Store(context, () => context.S.Hotkey = text), allowEmpty: false)),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.NewNoteHotkey), "Open on a new note", null, () => HotkeyControl(context, () => context.Host.NewNoteHotkeyStatus, text =>
            {
                var value = string.IsNullOrWhiteSpace(text) ? null : text;
                return context.Host.RegisterNewNoteHotkey(value) && Store(context, () => context.S.NewNoteHotkey = value);
            }, allowEmpty: true))));

        page.Children.Add(context.Group("Opening"));
        Control OpenAtTiles()
        {
            var tiles = new WrapPanel { ItemSpacing = Space.S, LineSpacing = Space.S, HorizontalAlignment = HorizontalAlignment.Left };
            foreach (var (id, name) in new[] { ("remember", "Where I left it"), ("center", "Center"), ("mouse", "Mouse"), ("tray", "Above the tray"), ("dropdown", "Drop down") })
                tiles.Children.Add(context.Tile(new SettingsPictures.ScreenPicture(id, context.P) { Height = ChromeTokens.Size.ScreenPictureHeight }, name, context.S.OpenAt == id, () => context.Set(() => context.S.OpenAt = id, rows: true), 104));
            return tiles;
        }
        page.Children.Add(context.Card([
            .. context.Expander("open-at", () => SettingsIcons.Fl(context.P, Icons.OpenAt), "Open at", null, OpenAtName(context.S.OpenAt), () => context.SubRow(null, OpenAtTiles, wide: true, stableKey: "Open at choices")),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.TaskbarIcon), "Taskbar icon", "The tray icon stays available while the pad is hidden",
                () => context.Choices([("visible", "While visible"), ("always", "Always"), ("never", "Never")], context.S.Taskbar, v => context.Set(() => context.S.Taskbar = v))),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.FreshNote), "Fresh note after", "Away this long, the hotkey opens a new page",
                () => context.Dropdown([("0", "Never"), ("5", "5 minutes"), ("15", "15 minutes"), ("30", "30 minutes"), ("120", "2 hours")], context.S.FreshNoteAfterMinutes.ToString(), v => context.Set(() => context.S.FreshNoteAfterMinutes = int.Parse(v)))),
        ]));

        page.Children.Add(context.Group("Window"));
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.KeepOnTopSetting), "Keep on top", null, () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.Pinned, Changed = v => context.Set(() => context.S.Pinned = v), Name = "Keep on top" })),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.HideWhenClickAway), "Hide when I click away", "Not while kept on top", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.HideOnBlur, Changed = v => context.Set(() => context.S.HideOnBlur = v), Name = "Hide when I click away" })),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.StartWithWindows), "Start with Windows", null, () =>
            {
                bool startup = false; try { startup = Startup.IsEnabled; } catch { }
                return new UiToggle(context.P, new UiToggleSpec { Value = startup, Changed = v => { try { Startup.SetEnabled(v); } catch (Exception ex) { context.Host.Toast(ex.Message); } }, Name = "Start with Windows" });
            })));

        page.Children.Add(context.Group("Saving"));
        page.Children.Add(context.Card(context.Row(null, "Save after I stop typing",
            "Your note is also saved when you hide, switch notes, or quit.",
            () => context.Dropdown(
                Model.Settings.SaveDelayChoicesMs.Select(ms => (ms.ToString(), (ms / 1000.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " s")).ToArray(),
                context.S.SaveDelayMs.ToString(), v => context.Set(() => context.S.SaveDelayMs = int.Parse(v))))));
    }

    private static string OpenAtName(string id) => id switch
    {
        "center" => "Center",
        "mouse" => "Mouse",
        "tray" => "Above the tray",
        "dropdown" => "Drop down from the top",
        _ => "Where I left it",
    };

    private static bool Store(SettingsContext context, System.Action change) { context.SettingsService.Update(_ => change()); return true; }

    /// <summary>Builds a key-press recorder with the Settings button style.</summary>
    private static Control HotkeyControl(SettingsContext context, Func<string> current, Func<string, bool> apply, bool allowEmpty) =>
        new HotkeyRecorder(context.P, current, apply, allowEmpty, context.TextButton).View;

}
