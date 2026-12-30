// Paints list selection and pointer feedback as independent layers.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Keeps selection tint beneath the pointer and pressed washes.</summary>
internal sealed class RowHighlight : Grid
{
    private readonly Palette _palette;
    private readonly Border _tint;
    private readonly Border _wash;
    private readonly Type? _selectorItemType;
    private bool _selected, _hovered, _pressed, _enabled = true, _wired, _wiredToItem;

    public Border Tint => _tint;
    public Border Wash => _wash;
    public event Action<bool, bool, bool, bool>? StateChanged;

    /// <summary>Places the visual content above independent tint and wash borders.</summary>
    public RowHighlight(Palette palette, Control content, Type? selectorItemType = null, CornerRadius? radius = null)
    {
        _palette = palette;
        _selectorItemType = selectorItemType;
        var corners = radius ?? new CornerRadius(Math.Max(Shape.Hairline, Shape.Popup - ListTokens.RowInset));
        _tint = Layer(corners, palette.Accent);
        _wash = Layer(corners, palette.Ink);
        _tint.Background = RowPaint.Brush(palette.Accent, 0);
        Children.Add(_tint);
        Children.Add(_wash);
        Children.Add(content);
        AttachedToVisualTree += AttachSelector;
        PointerEntered += (_, _) => SetState(_selected, true, _pressed, _enabled);
        PointerExited += (_, _) => SetState(_selected, false, false, _enabled);
        AddHandler(InputElement.PointerPressedEvent, (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                SetState(_selected, _hovered, true, _enabled);
        }, RoutingStrategies.Tunnel, true);
        AddHandler(InputElement.PointerReleasedEvent, (_, _) => SetState(_selected, IsPointerOver, false, _enabled), RoutingStrategies.Tunnel, true);
        AddHandler(InputElement.PointerCaptureLostEvent, (_, _) => SetState(_selected, IsPointerOver, false, _enabled), RoutingStrategies.Tunnel, true);
    }

    /// <summary>Updates each paint layer from the selector or preview state.</summary>
    public void SetState(bool selected, bool hovered, bool pressed, bool enabled = true)
    {
        _selected = selected;
        _hovered = hovered;
        _pressed = pressed;
        _enabled = enabled;
        _tint.Background = RowPaint.Brush(_palette.Accent, selected ? RowPaint.SelectedAlpha(_palette) : 0);
        var amount = !enabled ? 0 : pressed ? RowPaint.PressedAlpha(_palette) : hovered ? RowPaint.HoverAlpha(_palette) : 0;
        _wash.Background = RowPaint.Brush(_palette.Ink, amount);
        StateChanged?.Invoke(selected, hovered, pressed, enabled);
    }

    /// <summary>Connects the layers to the hosting selector row when used in a stock list.</summary>
    private void AttachSelector(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (!_wired)
        {
            _wired = true;
            Dispatcher.UIThread.Post(() =>
            {
                _tint.Transitions = new Transitions
                {
                    new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
                };
                _wash.Transitions = new Transitions
                {
                    new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
                };
            }, DispatcherPriority.Background);
        }
        if (_wiredToItem || _selectorItemType is null) return;
        var item = this.GetVisualAncestors().FirstOrDefault(_selectorItemType.IsInstanceOfType) as ListBoxItem;
        if (item is null) return;
        _wiredToItem = true;
        void Sync() => SetState(item.IsSelected, item.IsPointerOver, false, item.IsEffectivelyEnabled);
        Sync();
        item.PropertyChanged += (_, change) =>
        {
            if (change.Property == InputElement.IsPointerOverProperty
                || change.Property == ListBoxItem.IsSelectedProperty
                || change.Property == InputElement.IsEffectivelyEnabledProperty)
                Sync();
        };
        item.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetState(item.IsSelected, item.IsPointerOver, true, item.IsEffectivelyEnabled), RoutingStrategies.Tunnel, true);
        item.AddHandler(InputElement.PointerReleasedEvent, (_, _) => SetState(item.IsSelected, item.IsPointerOver, false, item.IsEffectivelyEnabled), RoutingStrategies.Tunnel, true);
        item.AddHandler(InputElement.PointerCaptureLostEvent, (_, _) => SetState(item.IsSelected, item.IsPointerOver, false, item.IsEffectivelyEnabled), RoutingStrategies.Tunnel, true);
    }

    /// <summary>Creates a border whose brush alpha, rather than brush opacity, carries the state.</summary>
    private static Border Layer(CornerRadius radius, Color color) => new()
    {
        CornerRadius = radius,
        Background = RowPaint.Brush(color, 0),
        IsHitTestVisible = false,
    };
}
