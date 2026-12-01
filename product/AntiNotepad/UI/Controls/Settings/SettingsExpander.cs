// Expandable Settings rows with a clipped animated body.
using Avalonia;
using Avalonia.Controls;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Expands a list of nested rows beneath an actionable header.</summary>
internal sealed class SettingsExpander : StackPanel
{
    private readonly SettingsItem _header;
    private readonly Border _body;
    private readonly StackPanel _list = new();
    private Anim.Handle? _run;
    private bool _open;
    public event Action<bool>? Toggled;
    public bool Open { get => _open; set => SetOpen(value, false); }
    internal Border Body => _body;
    public SettingsExpander(Palette p, SettingsItemSpec spec, bool open = false, params Control[] subs)
    {
        _header = new SettingsItem(p, spec with { Kind = SettingsItemKind.Expand });
        foreach (var sub in subs) { _list.Children.Add(SettingsGroup.Hairline(p)); _list.Children.Add(sub); }
        _body = new Border { ClipToBounds = true, Child = _list, IsVisible = false, Height = 0 };
        Children.Add(_header); Children.Add(_body);
        _header.Button!.Click += (_, _) => { Open = !Open; Toggled?.Invoke(Open); };
        Force(open);
    }
    /// <summary>Sets the open state immediately for previews.</summary>
    public void Force(bool state) => SetOpen(state, true);
    private void SetOpen(bool value, bool instant)
    {
        _open = value; _run?.Cancel(); _header.SetOpen(value, instant);
        if (instant || Anim.Reduced) { _body.IsVisible = value; _body.Height = value ? double.NaN : 0; return; }
        if (value)
        {
            _body.IsVisible = true; _list.Measure(new Size(Math.Max(1, Bounds.Width), double.PositiveInfinity));
            var to = _list.DesiredSize.Height; var from = double.IsNaN(_body.Height) ? to : _body.Height;
            _run = Anim.Run(_body, MotionTokens.Win11Fast, t => _body.Height = from + (to - from) * t, () => _body.Height = double.NaN, easing: MotionTokens.Win11Enter);
        }
        else
        {
            var from = _body.Bounds.Height;
            _run = Anim.Run(_body, MotionTokens.Win11Faster, t => _body.Height = from - from * t, () => { _body.IsVisible = false; _body.Height = 0; }, easing: MotionTokens.Win11Exit);
        }
    }
}
