// Builds the Shortcuts Settings page.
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

/// <summary>Builds the Shortcuts page.</summary>
internal sealed class ShortcutsPage : ISettingsPage
{
    public string Id => "shortcuts";
    public string Name => "Shortcuts";
    public Icon Icon => Icons.Keyboard;
    /// <summary>Builds the page for viewing and changing in-window shortcuts.</summary>
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Shortcut map"));
        page.Children.Add(context.Card(context.Row(() => SettingsIcons.Fl(context.P, Icons.Keyboard), "Reset all shortcuts", "Restore every action to its default key.",
            () => ShortcutResetControl(context, "Reset all", context.ResetAllShortcuts, "all"))));
        foreach (var section in new[] { "Notes", "Search", "Window", "Slots", "Writing" })
        {
            var definitions = ShortcutMap.Definitions.Where(definition => definition.Section == section).ToArray();
            page.Children.Add(context.Group(section));
            var rows = definitions.Select(definition => context.Row(() => SettingsIcons.Fl(context.P, Icons.Keyboard), definition.Name,
                definition.DefaultKey.Length == 0 ? $"No default shortcut. {definition.Help}" : definition.Help,
                () => ShortcutControl(context, definition))).ToArray();
            page.Children.Add(context.Card(rows));
        }
    }

    /// <summary>Builds the recorder and reset control for one shortcut action.</summary>
    private static Control ShortcutControl(SettingsContext context, ShortcutDefinition definition)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
        var recorder = new HotkeyRecorder(context.P,
            () => context.Shortcuts.GetRecordedValue(definition.Id),
            text => context.ApplyShortcut(definition, text),
            allowEmpty: true,
            context.TextButton,
            ShortcutMap.RecorderGestureText,
            text => ShortcutMap.BlockedReason(text, context.S, definition));
        AutomationProperties.SetName(recorder.View, definition.Id);
        row.Children.Add(recorder.View);
        row.Children.Add(ShortcutResetControl(context, "Reset", () => context.ResetShortcut(definition.Id), definition.Id));
        return row;
    }

    /// <summary>Places the pending Undo beside the reset that created it.</summary>
    private static Control ShortcutResetControl(SettingsContext context, string label, Action reset, string target)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
        row.Children.Add(context.TextButton(label, reset));
        if (context.ShortcutUndoTarget == target) row.Children.Add(context.TextButton("Undo", context.UndoShortcutReset));
        return row;
    }

}

