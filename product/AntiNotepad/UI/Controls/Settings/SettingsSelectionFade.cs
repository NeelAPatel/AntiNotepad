// Shares selected-ring and label fades across Settings picture choices.
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Motion;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Animates the selection colors shared by picture tiles and small palette choices.</summary>
internal sealed class SettingsSelectionFade
{
    private static readonly ConditionalWeakTable<Control, SettingsSelectionFade> Attached = new();
    private readonly Control _owner;
    private readonly Color _selectedRing;
    private readonly Color _restRing;
    private readonly Color? _selectedLabel;
    private readonly Color? _restLabel;
    private readonly Action<bool>? _targetChanged;
    private Anim.Handle? _animation;
    private bool _selected;

    public string Key { get; }
    public bool Selected => _selected;
    public SolidColorBrush SelectedRingBrush { get; }
    public SolidColorBrush RestRingBrush { get; }
    public SolidColorBrush? LabelBrush { get; }

    internal Color SelectionRingColor => SelectedRingBrush.Color;
    internal Color RestRingColor => RestRingBrush.Color;
    internal Color? LabelColor => LabelBrush?.Color;

    public SettingsSelectionFade(Control owner, string key, bool selected, Color selectedRing, Color restRing,
        Color? selectedLabel = null, Color? restLabel = null, Action<bool>? targetChanged = null)
    {
        _owner = owner;
        Key = key;
        _selected = selected;
        _selectedRing = selectedRing;
        _restRing = restRing;
        _selectedLabel = selectedLabel;
        _restLabel = restLabel;
        _targetChanged = targetChanged;
        SelectedRingBrush = new SolidColorBrush(SettingsPaint.Clear(selectedRing));
        RestRingBrush = new SolidColorBrush(SettingsPaint.Clear(restRing));
        if (selectedLabel is not null && restLabel is not null) LabelBrush = new SolidColorBrush(restLabel.Value);
        Apply(selected, selected, 1);
        _targetChanged?.Invoke(selected);
    }

    /// <summary>Registers a choice so a page morph can carry it across a rebuild.</summary>
    public static void Attach(Control control, SettingsSelectionFade fade)
    {
        Attached.Remove(control);
        Attached.Add(control, fade);
    }

    /// <summary>Finds selection state attached to a choice control.</summary>
    public static SettingsSelectionFade? For(Control control) => Attached.TryGetValue(control, out var fade) ? fade : null;

    /// <summary>Changes the selected choice and fades its ring and optional label.</summary>
    public void SetSelected(bool selected, bool animate)
    {
        if (_selected == selected) return;
        var previous = _selected;
        _selected = selected;
        _targetChanged?.Invoke(selected);
        _animation?.Cancel();
        if (!animate || Anim.Reduced)
        {
            Apply(previous, selected, 1);
            return;
        }
        _animation = Anim.Run(_owner, MotionTokens.HoverWash,
            amount => Apply(previous, selected, amount),
            easing: selected ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Seeds a rebuilt choice with its previous colors before the new page is shown.</summary>
    public void PrepareFrom(bool previous)
    {
        if (previous != _selected) Apply(previous, _selected, 0);
    }

    /// <summary>Fades from a prior choice after its replacement page is attached.</summary>
    public void AnimateFrom(bool previous)
    {
        if (previous == _selected) return;
        var target = _selected;
        _animation?.Cancel();
        Apply(previous, target, 0);
        _animation = Anim.Run(_owner, MotionTokens.HoverWash,
            amount => Apply(previous, target, amount),
            easing: target ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Stops a fade before a containing card is rebuilt.</summary>
    public void Cancel() => _animation?.Cancel();

    /// <summary>Applies a deterministic sample of the selected-ring and label tween.</summary>
    internal void ApplyProgress(bool fromSelected, bool toSelected, double amount) => Apply(fromSelected, toSelected, amount);

    private void Apply(bool fromSelected, bool toSelected, double amount)
    {
        SelectedRingBrush.Color = SettingsPaint.Mix(fromSelected ? _selectedRing : SettingsPaint.Clear(_selectedRing),
            toSelected ? _selectedRing : SettingsPaint.Clear(_selectedRing), amount);
        RestRingBrush.Color = SettingsPaint.Mix(fromSelected ? SettingsPaint.Clear(_restRing) : _restRing,
            toSelected ? SettingsPaint.Clear(_restRing) : _restRing, amount);
        if (LabelBrush is not null && _selectedLabel is { } selectedLabel && _restLabel is { } restLabel)
            LabelBrush.Color = SettingsPaint.Mix(fromSelected ? selectedLabel : restLabel, toSelected ? selectedLabel : restLabel, amount);
    }
}
