// Sidebar navigation for Settings pages.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>A Settings rail with keyboard navigation and a sliding selection mark.</summary>
internal sealed class SettingsSidebar : Grid
{
    private readonly Palette _palette;
    private readonly List<Button> _buttons = new();
    private readonly List<Border> _tints = new();
    private readonly List<TextBlock> _labels = new();
    private readonly List<Panel> _icons = new();
    private readonly List<Grid> _rows = new();
    private readonly string[] _names;
    private readonly Border _bar;
    private readonly TranslateTransform _slide = new();
    private Anim.Handle? _animation;
    private int _selected;
    private bool _compact;
    private TopLevel? _host;
    public event Action<int>? Changed;

    public SettingsSidebar(Palette p, string[] titles, Icon[] icons, int selected = 0)
    {
        if (titles.Length != icons.Length) throw new ArgumentException("Titles and icons must match.");
        _palette = p; _names = titles; _selected = Math.Clamp(selected, -1, titles.Length - 1);
        var list = new StackPanel { Spacing = 0, Margin = new Thickness(SettingsTokens.SidebarInset, 0) };
        for (var i = 0; i < titles.Length; i++)
        {
            var index = i;
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            var icon = new Panel
            {
                Width = SettingsTokens.RowIconSlot,
                Height = SettingsTokens.RowIconSlot,
                Margin = new Thickness(Space.M, 0, Space.M, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Children = { new GlyphIcon(icons[i], Contrast.EnsureOn(p.Ink, p.Canvas, Contrast.Mark), SettingsTokens.RowIconSlot) }
            };
            var label = SettingsItem.Text(titles[i], p.Ink, Typography.Body);
            Grid.SetColumn(label, 1); row.Children.Add(icon); row.Children.Add(label);
            var face = new Border
            {
                Height = SettingsTokens.SidebarRow,
                CornerRadius = new CornerRadius(Shape.Control),
                Background = SettingsPaint.Wash(p, false, false),
                Child = row,
                Transitions = new Transitions { new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
            };
            var tint = new Border
            {
                CornerRadius = new CornerRadius(Shape.Control),
                IsHitTestVisible = false,
                Transitions = new Transitions { new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
            };
            var ring = RowButton.Ring(p);
            var gap = i < titles.Length - 1 ? SettingsTokens.SidebarGap : 0;
            face.Margin = new Thickness(0, 0, 0, gap);
            tint.Margin = new Thickness(0, 0, 0, gap);
            ring.Margin = new Thickness(Shape.Thick, Shape.Thick, Shape.Thick, Shape.Thick + gap);
            var button = RowButton.Create(p, face, ring, titles[i], tint);
            ((Grid)button.Content!).Background = Brushes.Transparent;
            button.Click += (_, _) => Select(index, true);
            button.KeyDown += (_, e) => { if (e.Key is Key.Up or Key.Down) { var target = Math.Clamp(index + (e.Key == Key.Down ? 1 : -1), 0, _buttons.Count - 1); _buttons[target].Focus(NavigationMethod.Directional); e.Handled = true; } };
            _rows.Add(row); _icons.Add(icon); _labels.Add(label); _tints.Add(tint); _buttons.Add(button); list.Children.Add(button);
        }
        _bar = new Border
        {
            Width = SettingsTokens.BarWidth,
            Height = SettingsTokens.BarHeight,
            CornerRadius = new CornerRadius(SettingsTokens.BarRadius),
            Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Canvas, Contrast.Mark)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            RenderTransform = _slide,
            IsHitTestVisible = false
        };
        Children.Add(list); Children.Add(_bar); _slide.Y = BarY(Math.Max(0, _selected)); Refresh();
        AttachedToVisualTree += (_, _) =>
        {
            _host = TopLevel.GetTopLevel(this);
            if (_host is not null) { _host.SizeChanged += HostSizeChanged; Compact = _host.Bounds.Width < SettingsTokens.CompactBelow; }
        };
        DetachedFromVisualTree += (_, _) => { if (_host is not null) _host.SizeChanged -= HostSizeChanged; _host = null; };
    }
    private void HostSizeChanged(object? sender, SizeChangedEventArgs e) => Compact = e.NewSize.Width < SettingsTokens.CompactBelow;
    internal IReadOnlyList<Button> Buttons => _buttons;
    internal IReadOnlyList<Border> Tints => _tints;
    internal IReadOnlyList<TextBlock> Labels => _labels;
    internal Border Bar => _bar;
    internal static double BarY(int index) => index * (SettingsTokens.SidebarRow + SettingsTokens.SidebarGap) + (SettingsTokens.SidebarRow - SettingsTokens.BarHeight) / 2;
    public int Selected { get => _selected; set => Select(value, false); }
    public bool Compact
    {
        get => _compact;
        set
        {
            if (_compact == value) return; _compact = value;
            for (var i = 0; i < _labels.Count; i++)
            {
                _labels[i].IsVisible = !value; _icons[i].Margin = value ? new Thickness(0) : new Thickness(Space.M, 0, Space.M, 0);
                _rows[i].HorizontalAlignment = value ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
                Tip.Set(_buttons[i], value ? _names[i] : null, palette: _palette);
            }
        }
    }
    private void Refresh()
    {
        _bar.IsVisible = _selected >= 0;
        for (var i = 0; i < _tints.Count; i++) _tints[i].Background = RowPaint.Brush(_palette.Accent, i == _selected ? Paint.SelectedTint(_palette.Dark) : 0);
    }
    private void Select(int index, bool raise)
    {
        if (index < -1 || index >= _buttons.Count) throw new ArgumentOutOfRangeException(nameof(index));
        if (index == _selected) return;
        _selected = index; Refresh(); _animation?.Cancel();
        if (index >= 0)
        {
            var from = _slide.Y; var to = BarY(index);
            if (Anim.Reduced) _slide.Y = to;
            else _animation = Anim.Run(this, MotionTokens.Win11Fast, t => _slide.Y = from + (to - from) * t, () => _slide.Y = to, decorative: true, easing: MotionTokens.Win11Enter);
        }
        if (raise) Changed?.Invoke(index);
    }
}
