// Creates a palette-aware modal card and its in-window overlay.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI.Controls.Dialogs;

/// <summary>Displays one modal dialog at a time within a host panel.</summary>
internal static class Dialog
{
    /// <summary>Builds the card independently for previews and overlays.</summary>
    public static Border Card(Palette p, DialogSpec spec, out Button primary, out Button? secondary)
    {
        var title = Text(spec.Title, p.Ink, Typography.DialogTitle, Typography.Strong);
        title.TextWrapping = TextWrapping.Wrap;
        AutomationProperties.SetName(title, spec.Title);
        var body = Text(spec.Body, p.Ink, Typography.Body);
        body.TextWrapping = TextWrapping.Wrap;
        var stack = new StackPanel { Spacing = Space.S, Children = { title, body } };
        if (!string.IsNullOrEmpty(spec.Detail))
        {
            var detail = Text(spec.Detail, Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Text), Typography.Caption);
            detail.TextWrapping = TextWrapping.Wrap;
            stack.Children.Add(detail);
        }
        primary = MakeButton(spec.Primary, true, spec.Danger ? p with { Accent = p.Error } : p);
        secondary = spec.Secondary is null ? null : MakeButton(spec.Secondary, false, p);
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = Space.S,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, DialogTokens.ButtonTopMargin, 0, 0)
        };
        if (secondary is not null) buttons.Children.Add(secondary);
        buttons.Children.Add(primary);
        stack.Children.Add(buttons);
        var card = new Border
        {
            MinWidth = DialogTokens.MinWidth,
            MaxWidth = DialogTokens.MaxWidth,
            Padding = new Thickness(Space.Xl),
            CornerRadius = new CornerRadius(Shape.Dialog),
            BorderThickness = new Thickness(Shape.Thin),
            Background = new SolidColorBrush(p.Surface),
            BorderBrush = new SolidColorBrush(p.Faint, Paint.PopupBorder),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                Blur = Shape.DropdownShadowBlur * 2,
                OffsetY = Shape.PopupShadowOffsetY * 2,
                Color = DialogTokens.Shadow(p.Dark)
            }),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = stack
        };
        AutomationProperties.SetName(card, spec.Title);
        return card;
    }

    /// <summary>Shows the card, traps keyboard navigation and returns a silent close handle.</summary>
    public static DialogHandle Show(Panel host, Palette p, DialogSpec spec, Action<DialogResult>? onClose, Control? returnFocus)
    {
        if (host.Children.FirstOrDefault(c => c.Tag is DialogState)?.Tag is DialogState current) return current.Handle;
        var card = Card(p, spec, out var primary, out var secondary);
        var scrim = new Border { Background = new SolidColorBrush(p.Ink, p.Dark ? DialogTokens.ScrimDark : DialogTokens.ScrimLight) };
        var overlay = new Grid { Opacity = 0, Children = { scrim, card } };
        AutomationProperties.SetName(overlay, spec.Title);
        var scale = new ScaleTransform(1, 1);
        card.RenderTransform = scale;
        card.RenderTransformOrigin = RelativePoint.Center;
        Anim.Handle? run = null;
        var closing = false;
        var closed = false;
        DialogResult? resultOnClose = null;
        void Finish()
        {
            if (closed) return;
            closed = true;
            run?.Cancel();
            host.Children.Remove(overlay);
            if (host.Children.Count == 0) host.IsHitTestVisible = false;
            returnFocus?.Focus();
            if (resultOnClose is { } result) onClose?.Invoke(result);
        }
        void Close(DialogResult result)
        {
            if (closing || closed) return;
            closing = true;
            resultOnClose = result;
            run?.Cancel();
            var from = overlay.Opacity;
            run = Anim.Run(overlay, MotionTokens.Win11Faster, t => overlay.Opacity = from * (1 - t), () =>
            {
                Finish();
            }, decorative: false, easing: MotionTokens.Win11Exit);
        }
        void CloseFromHandle(bool instant)
        {
            if (closed) return;
            resultOnClose = null;
            if (closing)
            {
                if (instant)
                {
                    run?.Cancel();
                    Finish();
                }
                return;
            }
            closing = true;
            run?.Cancel();
            if (instant)
            {
                Finish();
                return;
            }
            var from = overlay.Opacity;
            run = Anim.Run(overlay, MotionTokens.Win11Faster, t => overlay.Opacity = from * (1 - t), Finish,
                decorative: false, easing: MotionTokens.Win11Exit);
        }
        var handle = new DialogHandle(() => !closed && host.Children.Contains(overlay), CloseFromHandle);
        overlay.Tag = new DialogState(handle);
        primary.Click += (_, _) => Close(DialogResult.Primary);
        if (secondary is not null) secondary.Click += (_, _) => Close(DialogResult.Secondary);
        scrim.PointerPressed += (_, e) =>
        {
            e.Handled = true;
            if (spec.ScrimDismiss) Close(DialogResult.Dismissed);
        };
        overlay.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            var order = secondary is null ? new Control[] { primary } : new Control[] { secondary, primary };
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close(DialogResult.Dismissed);
            }
            else if (e.Key == Key.Tab)
            {
                e.Handled = true;
                var index = Array.IndexOf(order, TopLevel.GetTopLevel(overlay)?.FocusManager?.GetFocusedElement());
                index = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? (index <= 0 ? order.Length - 1 : index - 1) : (index + 1) % order.Length;
                order[index].Focus(NavigationMethod.Tab);
            }
            else if (e.Key == Key.Enter && TopLevel.GetTopLevel(overlay)?.FocusManager?.GetFocusedElement() is not Button)
            {
                e.Handled = true;
                Close(DialogResult.Primary);
            }
        }, RoutingStrategies.Tunnel);
        host.IsHitTestVisible = true;
        host.Children.Add(overlay);
        Dispatcher.UIThread.Post(() =>
        {
            if (closing || !host.Children.Contains(overlay)) return;
            primary.Focus(NavigationMethod.Pointer);
            run?.Cancel();
            run = Anim.Run(overlay, MotionTokens.Win11Fast, t =>
            {
                overlay.Opacity = t;
                if (!Anim.Reduced)
                {
                    var value = DialogTokens.OpenScale + (1 - DialogTokens.OpenScale) * t;
                    scale.ScaleX = value;
                    scale.ScaleY = value;
                }
            }, decorative: false, easing: MotionTokens.Win11Enter);
        }, DispatcherPriority.Loaded);
        return handle;
    }

    /// <summary>Creates a dialog action using the shared button appearance.</summary>
    private static Button MakeButton(string label, bool primary, Palette p) => UiButton.Create(new ButtonSpec
    {
        Kind = ButtonKind.Text,
        Style = primary ? ButtonStyle.Filled : ButtonStyle.Outlined,
        Label = label,
        Name = label,
        Width = double.NaN,
        LabelMargin = new Thickness(Space.M, 0)
    }, p);
    /// <summary>Creates palette-aware text for the control.</summary>
    private static TextBlock Text(string text, Color color, double size, FontWeight weight = default) => new()
    {
        Text = text,
        Foreground = new SolidColorBrush(color),
        FontSize = size,
        FontWeight = weight == default ? Typography.Regular : weight,
        VerticalAlignment = VerticalAlignment.Center
    };

    /// <summary>Keeps duplicate Show calls attached to their existing dialog.</summary>
    private sealed class DialogState(DialogHandle handle)
    {
        public DialogHandle Handle { get; } = handle;
    }

}
