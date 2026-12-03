// Builds bar snapshots and supplies the window actions used by each PadBar.
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.Editor;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.UI;

internal sealed partial class PadWindow
{
    private Button? _swapButton;
    private int _swapViewSlot = -1;
    private bool _swapSplit;
    private long _lastBarDelete = long.MinValue;
    private int _lastSlot;

    /// <summary>Defines the shared commands for the top row and overflow menu.</summary>
    private IEnumerable<(MenuEntry Menu, ButtonSpec? Button)> ChromeButtons()
    {
        var p = _palette;
        yield return (new("New note", _shortcuts.GetLabel("new-note"), Icons.NewNote, NewNote), null);
        yield return (new("Search notes", _shortcuts.GetLabel("search"), Icons.Search, () => OpenSearch()),
            new ButtonSpec { Icon = Icons.Search, Name = ShortcutTooltip("Search notes", _shortcuts.GetLabel("search")), Click = ToggleSearch });
        yield return (new(Settings.Split ? "Close split view" : "Split view", _shortcuts.GetLabel("split"), Icons.Split, ToggleSplit),
            new ButtonSpec { Icon = Icons.Split, Name = ShortcutTooltip("Split view with a slot", _shortcuts.GetLabel("split")), Click = ToggleSplit });
        yield return (new(Settings.Pinned ? "Unpin" : "Keep on top", _shortcuts.GetLabel("keep-on-top"), Icons.KeepOnTop, TogglePin),
            new ButtonSpec { Icon = Icons.KeepOnTop, Name = ShortcutTooltip(Settings.Pinned ? "Unpin" : "Keep on top", _shortcuts.GetLabel("keep-on-top")), Click = TogglePin, Toggled = Settings.Pinned, ToggledIcon = Icons.KeepOnTopFilled, Color = Settings.Pinned ? p.Accent : null });
        yield return (MenuEntry.Separator, null);
        yield return (new("Settings", _shortcuts.GetLabel("settings"), Icons.Settings, OpenSettings),
            new ButtonSpec { Icon = Icons.Settings, Name = ShortcutTooltip("Settings", _shortcuts.GetLabel("settings")), Click = OpenSettings });
        yield return (new($"Hide {AppInfo.Name}", "Escape", null, HideResident),
            new ButtonSpec { Icon = Icons.Hide, Name = "Hide (Esc)", Click = HideResident });
    }

    /// <summary>Builds one immutable bar snapshot from the active pane and current settings.</summary>
    private BarContext BarContextFor(BarPane pane)
    {
        var activeSlot = _active.Note?.Slot ?? 0;
        var otherPaneSlot = !Settings.Split ? 0 : ReferenceEquals(_active, _left) ? Settings.SplitSlot : Data.ViewSlot;
        var isBlank = IsBlankDocument(_active.Editor.Document);
        return new BarContext(
            pane,
            activeSlot > 0 ? BarViewKind.Slot : BarViewKind.Stack,
            activeSlot,
            otherPaneSlot,
            Data.Stack.Count,
            Data.Current,
            isBlank,
            Data.Current == Data.Stack.Count - 1 && isBlank,
            Data.Slots.Select(note => new BarSlotContext(note.IsEmpty, () => note.Title)).ToArray(),
            Settings.ShowDeleteButton,
            Settings.ShowNewNoteButton,
            Settings.SlotDots,
            Settings.Bars switch
            {
                "overlay" => BarStyle.Overlay,
                "float" => BarStyle.Float,
                _ => BarStyle.Docked,
            },
            _palette,
            _shortcuts.GetLabel);
    }

    /// <summary>Connects bar controls to the existing window commands and their guards.</summary>
    private BarActions BarActionsFor(BarPane pane) => new(
        DeleteFromBar,
        NewNote,
        () => Navigate(-1),
        () => Navigate(1),
        () => OpenSearch(),
        slot => SelectBarSlot(pane, slot));

    /// <summary>Builds the persistent top-row button that switches the left pane's view.</summary>
    private void BuildSwapButton()
    {
        var slotted = Data.ViewSlot != 0;
        var destination = (slotted ? "Back to stack" : "Show slotted notes") + (Settings.Split ? " in the left pane" : "");
        _swapButton = UiButton.Create(new ButtonSpec
        {
            Icon = Icons.Slots,
            Name = destination,
            Click = () => SwapView(BarPane.Left),
            Width = ButtonTokens.Box,
            Height = ButtonTokens.Box,
            Toggled = slotted,
            Color = slotted ? _palette.Accent : null,
        }, _palette);
        Tip.Set(_swapButton, ShortcutTooltip(destination, _shortcuts.GetLabel("swap-view")), palette: _palette);
        _swapViewSlot = Data.ViewSlot;
        _swapSplit = Settings.Split;
    }

    /// <summary>Refreshes the swap button's glyph and destination label for the left pane.</summary>
    private void UpdateSwapButton()
    {
        if (_swapButton is null || _swapViewSlot == Data.ViewSlot && _swapSplit == Settings.Split) return;
        var index = _icons.Children.IndexOf(_swapButton);
        BuildSwapButton();
        if (index >= 0) _icons.Children[index] = _swapButton!;
    }

    /// <summary>Selects a slot while preserving the other split pane.</summary>
    private void SelectBarSlot(BarPane pane, int slot)
    {
        if (pane == BarPane.Left && Settings.Split && _active == _right)
        {
            if (slot == Data.ViewSlot) return;
            CycleSplitSlot(0, slot);
        }
        else OpenSlot(slot);
    }

    /// <summary>Deletes from the active pane with a repeat-click guard.</summary>
    private void DeleteFromBar()
    {
        var now = Environment.TickCount64;
        if (!CanDeleteAt(_lastBarDelete, now)) return;
        _lastBarDelete = now;
        DeleteCurrent();
        UpdateChrome();
        FocusActive();
    }

    /// <summary>Checks whether enough time has passed since the previous bar delete.</summary>
    internal static bool CanDeleteAt(long previous, long now) => previous == long.MinValue || now - previous >= ChromeTokens.DeleteDebounceMs;

    /// <summary>Chooses an available slot when switching views.</summary>
    internal static int SwapTarget(int lastSlot, bool[] filled, int occupiedSlot = 0)
    {
        if (lastSlot > 0 && lastSlot != occupiedSlot) return lastSlot;
        for (var i = 0; i < filled.Length; i++)
            if (i + 1 != occupiedSlot && filled[i]) return i + 1;
        return occupiedSlot == 1 ? 2 : 1;
    }

    /// <summary>Switches the requested pane between stack and slot views.</summary>
    private void SwapView(BarPane pane)
    {
        if (pane != BarPane.Left) return;
        if (Data.ViewSlot > 0) { _lastSlot = Data.ViewSlot; ShowStack(); return; }
        var slot = SwapTarget(_lastSlot, Data.Slots.Select(note => !note.IsEmpty).ToArray(), Settings.Split ? Settings.SplitSlot : 0);
        OpenSlot(slot);
    }
}
