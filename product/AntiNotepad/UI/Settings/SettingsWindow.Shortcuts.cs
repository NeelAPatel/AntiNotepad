// Connects shortcut actions to the Settings window.
using AntiNotepad.Model;
using AntiNotepad.Model.Shortcuts;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;

namespace AntiNotepad.UI.Settings;

internal sealed partial class SettingsWindow
{
    /// <summary>Validates a recorded key and resolves any same-scope ownership conflict.</summary>
    internal bool ApplyShortcut(ShortcutDefinition definition, string text)
    {
        var blocked = ShortcutMap.BlockedReason(text, S, definition) is not null;
        var other = _shortcuts.FindConflict(definition.Id, text);
        switch (ShortcutBindings.Decide(text, blocked, other is not null))
        {
            case ShortcutApply.Refused: return false;
            case ShortcutApply.NeedsConfirm:
                ConfirmShortcutTake(definition, text, other!);
                return true;
            default:
                SaveShortcut(definition.Id, text);
                return true;
        }
    }

    /// <summary>Saves one shortcut change and optionally clears the previous owner.</summary>
    private void SaveShortcut(string id, string text, string? clearId = null)
    {
        var definition = ShortcutMap.Definitions.First(item => item.Id == id);
        var cleared = clearId is null ? null : ShortcutMap.Definitions.First(item => item.Id == clearId);
        _settings.Update(settings => _bindings.Save(settings.ShortcutOverrides, id, text, definition.DefaultKey, clearId, cleared?.DefaultKey));
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
        Dispatcher.UIThread.Post(() =>
        {
            if (_closed) return;
            if (_pageHost.Child is not Control page) return;
            var host = page.GetLogicalDescendants().OfType<ContentControl>()
                .FirstOrDefault(control => AutomationProperties.GetName(control) == id && control.Tag is HotkeyRecorder);
            (host?.Tag as HotkeyRecorder)?.FocusChange();
        }, DispatcherPriority.Loaded);
    }

    /// <summary>Removes a saved override so one action returns to its default.</summary>
    internal void ResetShortcut(string id)
    {
        _settings.Update(settings => _bindings.Reset(settings.ShortcutOverrides, id));
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    /// <summary>Removes every saved override so all actions return to their defaults.</summary>
    internal void ResetAllShortcuts()
    {
        _settings.Update(settings => _bindings.ResetAll(settings.ShortcutOverrides));
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    /// <summary>Restores the overrides saved by the most recent reset.</summary>
    internal void UndoShortcutReset()
    {
        if (_bindings.UndoTarget is null) return;
        _settings.Update(settings => _bindings.Undo(settings.ShortcutOverrides));
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    /// <summary>Asks before moving a key from its current action to another action.</summary>
    private async void ConfirmShortcutTake(ShortcutDefinition definition, string text, ShortcutDefinition owner)
    {
        var dialog = new Window
        {
            Title = "Shortcut already in use",
            Width = ChromeTokens.Size.ShortcutDialogWidth,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = new SolidColorBrush(_p.Canvas),
            Content = new StackPanel
            {
                Margin = new Thickness(Space.Xl),
                Spacing = Space.L,
                Children =
                {
                    new TextBlock
                    {
                        Text = $"{text} is assigned to {owner.Name}. Give it to {definition.Name}? The other action will have no shortcut.",
                        TextWrapping = TextWrapping.Wrap,
                        Foreground = new SolidColorBrush(_p.Ink),
                    },
                },
            },
        };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = Space.S };
        actions.Children.Add(TextButton("Cancel", () => dialog.Close(false)));
        actions.Children.Add(TextButton("Take shortcut", () => dialog.Close(true), primary: true));
        ((StackPanel)dialog.Content!).Children.Add(actions);
        if (await dialog.ShowDialog<bool>(this)) SaveShortcut(definition.Id, text, owner.Id);
    }

}
