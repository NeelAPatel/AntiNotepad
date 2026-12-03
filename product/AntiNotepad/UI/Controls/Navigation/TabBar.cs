// Horizontal navigation with a sliding selected-tab mark.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.UI.Controls.Navigation;

/// <summary>Displays tabs with keyboard navigation, compact labels and overflow fades.</summary>
internal sealed class TabBar : Grid
{
    private readonly Palette _palette;
    private readonly IReadOnlyList<TabSpec> _specs;
    private readonly List<Button> _buttons = new();
    private readonly List<TextBlock> _labels = new();
    private readonly StackPanel _row = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
    private readonly Border _bar;
    private readonly ScrollViewer _scroller;
    private readonly TranslateTransform _slide = new();
    private Anim.Handle? _animation;
    private int _selected;
    private bool _compact, _placed;
    private double _fullWidth;
    public event Action<int>? Changed;
    public int Selected => _selected;

    public TabBar(Palette p, IReadOnlyList<TabSpec> tabs, int selected = 0)
    {
        if (tabs.Count == 0 || selected < 0 || selected >= tabs.Count || !tabs[selected].Enabled) throw new ArgumentOutOfRangeException(nameof(selected));
        _palette = p; _specs = tabs; _selected = selected;
        Height = SettingsTokens.TabHeight + SettingsTokens.TabBar + Shape.Thin;
        for (var i = 0; i < tabs.Count; i++)
        {
            var index = i; var tab = tabs[i];
            var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(SettingsTokens.TabPad, 0) };
            if (tab.Icon is not null) content.Children.Add(new GlyphIcon(tab.Icon, Contrast.EnsureOn(p.Ink, p.Canvas, Contrast.Mark), SettingsTokens.RowIconSlot));
            var label = SettingsItem.Text(tab.Title, p.Ink, Typography.Body); _labels.Add(label); content.Children.Add(label);
            if (tab.Trailing is not null) content.Children.Add(tab.Trailing());
            var face = new Border
            {
                Height = SettingsTokens.TabHeight,
                CornerRadius = new CornerRadius(Shape.Control),
                Background = SettingsPaint.Wash(p, false, false),
                Child = content,
                Transitions = new Transitions { new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
            };
            var button = RowButton.Create(p, face, RowButton.Ring(p), tab.Title);
            button.Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.PillFade) } };
            button.PropertyChanged += (_, e) => { if (e.Property == IsEffectivelyEnabledProperty) button.Opacity = button.IsEffectivelyEnabled ? 1 : Paint.DisabledIcon; };
            button.IsEnabled = tab.Enabled; button.Opacity = tab.Enabled ? 1 : Paint.DisabledIcon;
            button.Click += (_, _) => Select(index, true);
            button.KeyDown += (_, e) => { if (e.Key is Key.Left or Key.Right) { var target = Next(index, e.Key == Key.Right ? 1 : -1); if (target >= 0) _buttons[target].Focus(NavigationMethod.Directional); e.Handled = true; } };
            _buttons.Add(button); _row.Children.Add(button);
        }
        var line = new Border { Height = Shape.Thin, VerticalAlignment = VerticalAlignment.Bottom, Background = SettingsPaint.Line(p), IsHitTestVisible = false };
        _bar = new Border
        {
            Height = SettingsTokens.TabBar,
            CornerRadius = new CornerRadius(SettingsTokens.TabBarRadius),
            Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Canvas, Contrast.Mark)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, Shape.Thin),
            RenderTransform = _slide,
            IsHitTestVisible = false
        };
        var strip = new Grid { Children = { _row, _bar } };
        _scroller = new ScrollViewer { Content = strip, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
        Border Fade(bool left) => new()
        {
            Width = SettingsTokens.TabFade,
            Margin = new Thickness(0, 0, 0, Shape.Thin),
            HorizontalAlignment = left ? HorizontalAlignment.Left : HorizontalAlignment.Right,
            IsHitTestVisible = false,
            Opacity = 0,
            Background = new LinearGradientBrush { StartPoint = new RelativePoint(left ? 0 : 1, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(left ? 1 : 0, 0, RelativeUnit.Relative), GradientStops = { new GradientStop(p.Surface, 0), new GradientStop(SettingsPaint.Clear(p.Surface), 1) } },
            Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
        };
        var left = Fade(true); var right = Fade(false);
        void Fades() { var max = _scroller.Extent.Width - _scroller.Viewport.Width; left.Opacity = _scroller.Offset.X > 1 ? 1 : 0; right.Opacity = max > 1 && _scroller.Offset.X < max - 1 ? 1 : 0; }
        _scroller.ScrollChanged += (_, _) => Fades();
        _scroller.PointerWheelChanged += (_, e) =>
        {
            var max = _scroller.Extent.Width - _scroller.Viewport.Width;
            if (max <= 0) return;
            var delta = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
            _scroller.Offset = new Vector(Math.Clamp(_scroller.Offset.X - delta * SettingsTokens.TabWheel, 0, max), 0);
            e.Handled = true;
        };
        Children.Add(line); Children.Add(_scroller); Children.Add(left); Children.Add(right);
        LayoutUpdated += (_, _) => { if (!_placed && _buttons.All(x => x.Bounds.Width > 0)) { _placed = true; _fullWidth = _buttons.Sum(x => x.Bounds.Width); Place(false); } };
        SizeChanged += (_, e) => { if (_placed && _specs.Any(s => s.Icon is not null)) Compact = e.NewSize.Width < _fullWidth; };
    }
    internal IReadOnlyList<Button> Buttons => _buttons;
    internal Border Bar => _bar;
    internal int Next(int index, int direction)
    {
        do index += direction; while (index >= 0 && index < _specs.Count && !_specs[index].Enabled);
        return index >= 0 && index < _specs.Count ? index : -1;
    }
    public bool Compact
    {
        get => _compact;
        set
        {
            if (_compact == value) return; _compact = value;
            for (var i = 0; i < _labels.Count; i++) { _labels[i].IsVisible = !value || _specs[i].Icon is null; Tip.Set(_buttons[i], value && _specs[i].Icon is not null ? _specs[i].Title : null, palette: _palette); }
            Avalonia.Threading.Dispatcher.UIThread.Post(() => Place(false), Avalonia.Threading.DispatcherPriority.Loaded);
        }
    }
    internal static double BarWidth(double tabWidth) => Math.Max(8, tabWidth - SettingsTokens.TabPad);
    private void Place(bool animate)
    {
        var button = _buttons[_selected]; var x = button.Bounds.X + SettingsTokens.TabPad / 2; var width = BarWidth(button.Bounds.Width);
        _animation?.Cancel();
        if (!animate || Anim.Reduced) { _slide.X = x; _bar.Width = width; return; }
        var fromX = _slide.X; var fromWidth = _bar.Width;
        _animation = Anim.Run(this, MotionTokens.Win11Fast, t => { _slide.X = fromX + (x - fromX) * t; _bar.Width = fromWidth + (width - fromWidth) * t; },
            () => { _slide.X = x; _bar.Width = width; }, decorative: true, easing: MotionTokens.Win11Enter);
    }
    public void Select(int index, bool raise = false)
    {
        if (index < 0 || index >= _specs.Count || !_specs[index].Enabled || index == _selected) return;
        _selected = index; Place(true); _buttons[index].BringIntoView(); if (raise) Changed?.Invoke(index);
    }
}
