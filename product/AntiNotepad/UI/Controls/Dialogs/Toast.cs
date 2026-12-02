// Palette-aware transient messages with an optional action and timer.
using System.Runtime.CompilerServices;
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

/// <summary>Displays one transient message per host panel.</summary>
internal static class Toast
{
    private static readonly ConditionalWeakTable<Panel, Active> Current = new();

    /// <summary>Tracks the active pill, animation and timer for a host.</summary>
    private sealed class Active
    {
        public Border? Pill;
        public Border? Retiring;
        public DispatcherTimer? Timer;
        public DispatcherTimer? Ticker;
        public Anim.Handle? Run;
        public Action? Detach;
        public Action? OnDismiss;
        public bool IsPaused;
        public int Remaining;
        public int Total;
        public DateTime Started;
    }

    /// <summary>Returns the severity color used for tint and icon.</summary>
    internal static Color KindColor(Palette p, ToastKind kind) => kind switch
    {
        ToastKind.Info => p.Link,
        ToastKind.Success => p.Confirm,
        ToastKind.Warning => BadgePaint.Mark(p, BadgeColor.Alert),
        _ => p.Error
    };

    /// <summary>Returns the inverse pill color before severity tint.</summary>
    internal static Color PillColor(Palette p) => Contrast.Over(p.Ink, Paint.Toast, p.Canvas);

    /// <summary>Builds the message pill and a callback for its time bar.</summary>
    internal static Border Pill(Palette p, ToastSpec spec, Action? dismiss, out Action<double> setProgress)
    {
        var bg = PillColor(p);
        if (spec.Kind != ToastKind.Neutral) bg = Contrast.Over(KindColor(p, spec.Kind), ToastTokens.Tint, bg);
        var ink = Contrast.EnsureOn(p.Canvas, bg, Contrast.Text);
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        var message = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = Space.S,
            Margin = new Thickness(Space.M, Space.S),
            VerticalAlignment = VerticalAlignment.Center
        };
        if (spec.Kind != ToastKind.Neutral)
        {
            var icon = new GlyphIcon(KindIcon(spec.Kind), Contrast.EnsureOn(KindColor(p, spec.Kind), bg, Contrast.Mark), ToastTokens.IconSize);
            icon.VerticalAlignment = VerticalAlignment.Center;
            message.Children.Add(icon);
        }
        var text = Text(spec.Text, ink, Typography.Caption);
        text.TextWrapping = TextWrapping.Wrap;
        text.MaxWidth = ToastTokens.TextMaxWidth;
        message.Children.Add(text);
        row.Children.Add(message);
        var closeShown = spec.Closable || spec.Persistent;
        if (spec.Action is not null)
        {
            row.Children.Add(Divider(ink));
            var label = Text(spec.Action, ink, Typography.Caption, Typography.Strong);
            row.Children.Add(Cell(label, spec.Action, p, ink, true, closeShown ? default : ToastTokens.EndRadius, () =>
            {
                spec.OnAction?.Invoke();
                dismiss?.Invoke();
            }));
        }
        if (closeShown)
        {
            row.Children.Add(Divider(ink));
            var icon = new GlyphIcon(Icons.Close, ink, ToastTokens.IconSize);
            row.Children.Add(Cell(icon, "Close", p, ink, false, ToastTokens.EndRadius, () => dismiss?.Invoke()));
        }
        var pill = new Border
        {
            Background = new SolidColorBrush(bg),
            CornerRadius = new CornerRadius(Shape.Card),
            MinHeight = ToastTokens.MinHeight,
            MaxWidth = ToastTokens.MaxWidth,
            BoxShadow = new BoxShadows(new BoxShadow
            {
                Blur = ChromeTokens.PillShadowBlur,
                OffsetY = ChromeTokens.PillShadowOffsetY,
                Color = ToastTokens.Shadow(p.Dark)
            })
        };
        var layer = new Border
        {
            IsHitTestVisible = false,
            Width = 0,
            Height = ToastTokens.TimeBarHeight,
            Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, bg, Contrast.Mark)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(ToastTokens.TimeBarInset, 0, ToastTokens.TimeBarInset, ToastTokens.TimeBarHeight),
            CornerRadius = new CornerRadius(ToastTokens.TimeBarRadius)
        };
        var inner = new Grid();
        var timed = spec.Action is not null && !spec.Persistent && spec.Look != TimerLook.None && !Anim.Reduced;
        if (timed) inner.Children.Add(layer);
        inner.Children.Add(row);
        pill.Child = inner;
        setProgress = fraction =>
        {
            if (!timed) return;
            layer.Width = Math.Max(0, inner.Bounds.Width - ToastTokens.TimeBarInset - ToastTokens.TimeBarInset) * (1 - Math.Clamp(fraction, 0, 1));
        };
        AutomationProperties.SetName(pill, spec.Text);
        AutomationProperties.SetLiveSetting(pill, spec.Kind is ToastKind.Warning or ToastKind.Error ? AutomationLiveSetting.Assertive : AutomationLiveSetting.Polite);
        return pill;
    }

    /// <summary>Shows a toast, replacing any prior toast in the same host.</summary>
    public static ToastHandle Show(Panel host, Palette p, ToastSpec spec, Action? onDismiss = null)
    {
        var state = Current.GetOrCreateValue(host);
        Remove(host, state, true);
        Border? pill = null;
        void Dismiss()
        {
            if (state.Pill == pill) Remove(host, state, false);
        }
        void DismissImmediately()
        {
            if (state.Pill == pill) Remove(host, state, true);
        }
        var onAction = spec.OnAction;
        var guardedSpec = onAction is null ? spec : spec with
        {
            OnAction = () =>
            {
                if (state.Pill == pill) onAction();
            }
        };
        pill = Pill(p, guardedSpec, Dismiss, out var setProgress);
        state.Pill = pill;
        state.OnDismiss = onDismiss;
        pill.HorizontalAlignment = HorizontalAlignment.Center;
        pill.VerticalAlignment = VerticalAlignment.Bottom;
        pill.Margin = new Thickness(Space.M, Space.M, Space.M, ChromeTokens.ToastBottomMargin + ChromeTokens.PillShadowReach);
        var shift = new TranslateTransform();
        pill.RenderTransform = shift;
        pill.Opacity = 0;
        host.IsHitTestVisible = true;
        host.Children.Add(pill);
        state.Run = Anim.Run(pill, MotionTokens.OverlayIn, t =>
        {
            pill.Opacity = t;
            if (!Anim.Reduced) shift.Y = MotionTokens.OverlayRise * (1 - t);
        }, decorative: false, easing: MotionTokens.Win11Enter);
        if (!spec.Persistent)
        {
            state.Remaining = spec.DurationMs ?? (spec.Brief ? TimingTokens.ToastBriefMs : spec.Action is not null ? TimingTokens.ToastActionMs : TimingTokens.ToastDefaultMs);
            state.Total = state.Remaining;
            state.Timer = new DispatcherTimer();
            void Arm()
            {
                state.Timer!.Interval = TimeSpan.FromMilliseconds(Math.Max(TimingTokens.ToastMinimumMs, state.Remaining));
                state.Started = DateTime.UtcNow;
                state.Timer.Start();
            }
            state.Timer.Tick += (_, _) => Dismiss();
            Arm();
            if (spec.Action is not null && spec.Look != TimerLook.None && !Anim.Reduced)
            {
                state.Ticker = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(TimingTokens.ToastTickMs) };
                state.Ticker.Tick += (_, _) =>
                {
                    var left = state.Remaining - (state.Timer?.IsEnabled == true ? (DateTime.UtcNow - state.Started).TotalMilliseconds : 0);
                    setProgress(1 - left / state.Total);
                };
                state.Ticker.Start();
            }
            void Pause()
            {
                if (state.Timer?.IsEnabled != true) return;
                state.Timer.Stop();
                state.Remaining -= (int)(DateTime.UtcNow - state.Started).TotalMilliseconds;
                state.IsPaused = true;
            }
            void Resume()
            {
                if (state.Timer is not null && !state.Timer.IsEnabled && state.Pill == pill && !pill.IsPointerOver && !pill.IsKeyboardFocusWithin)
                {
                    state.IsPaused = false;
                    Arm();
                }
            }
            pill.PointerEntered += (_, _) => Pause();
            pill.PointerExited += (_, _) => Resume();
            pill.GotFocus += (_, _) => Pause();
            pill.LostFocus += (_, _) => Resume();
        }
        if (spec.EscDismisses)
        {
            var top = TopLevel.GetTopLevel(host);
            void OnKey(object? sender, KeyEventArgs e) => HandleEscape(spec, e, state.Pill == pill, Dismiss);
            top?.AddHandler(InputElement.KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
            state.Detach = () => top?.RemoveHandler(InputElement.KeyDownEvent, OnKey);
        }
        return new ToastHandle(Dismiss, DismissImmediately, () => state.Pill == pill, () => state.IsPaused);
    }

    /// <summary>Dismisses the current toast for Escape when its spec allows it.</summary>
    internal static void HandleEscape(ToastSpec spec, KeyEventArgs e, bool isCurrent, Action dismiss)
    {
        if (!spec.EscDismisses || e.Key != Key.Escape || e.Handled || !isCurrent) return;
        e.Handled = true;
        dismiss();
    }

    /// <summary>Removes a toast and stops all of its callbacks.</summary>
    private static void Remove(Panel host, Active state, bool instant)
    {
        if (instant && state.Retiring is { } retiring)
        {
            state.Run?.Cancel();
            host.Children.Remove(retiring);
            state.Retiring = null;
        }
        var pill = state.Pill;
        if (pill is null)
        {
            if (host.Children.Count == 0) host.IsHitTestVisible = false;
            return;
        }
        state.Pill = null;
        state.Timer?.Stop();
        state.Timer = null;
        state.IsPaused = false;
        state.Ticker?.Stop();
        state.Ticker = null;
        state.Run?.Cancel();
        state.Detach?.Invoke();
        state.Detach = null;
        var onDismiss = state.OnDismiss;
        state.OnDismiss = null;
        if (instant)
        {
            host.Children.Remove(pill);
            if (host.Children.Count == 0) host.IsHitTestVisible = false;
            onDismiss?.Invoke();
            return;
        }
        state.Retiring = pill;
        var from = pill.Opacity;
        state.Run = Anim.Run(pill, MotionTokens.OverlayOut, t => pill.Opacity = from * (1 - t),
            () =>
            {
                host.Children.Remove(pill);
                if (state.Retiring == pill) state.Retiring = null;
                if (host.Children.Count == 0) host.IsHitTestVisible = false;
            }, decorative: false, easing: MotionTokens.Win11Exit);
        onDismiss?.Invoke();
    }

    /// <summary>Creates a full-height separator between toast cells.</summary>
    private static Border Divider(Color ink) => new()
    {
        Width = Shape.Thin,
        VerticalAlignment = VerticalAlignment.Stretch,
        Background = new SolidColorBrush(ink, ToastTokens.DividerAlpha)
    };

    /// <summary>Builds an inverse interactive cell with pointer wash and keyboard ring.</summary>
    private static Button Cell(Control content, string name, Palette p, Color ink, bool wide, CornerRadius radius, Action click)
    {
        content.HorizontalAlignment = HorizontalAlignment.Center;
        content.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            MinWidth = ToastTokens.CellMinWidth,
            CornerRadius = radius,
            Padding = new Thickness(wide ? Space.M : 0, 0),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(Shape.Thick),
            BorderBrush = Brushes.Transparent,
            Child = content,
            Transitions = new Avalonia.Animation.Transitions
            {
                new Avalonia.Animation.BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) }
            }
        };
        var button = UiButton.CreateHost(face, minWidth: ToastTokens.CellMinWidth);
        AutomationProperties.SetName(button, name);
        void Wash()
        {
            var amount = button.IsPressed ? (!p.Dark ? ButtonTokens.InkPressedDark : ButtonTokens.InkPressedLight)
                : button.IsPointerOver ? (!p.Dark ? ButtonTokens.InkHoverDark : ButtonTokens.InkHoverLight) : 0;
            face.Background = new SolidColorBrush(ink, amount);
        }
        button.PointerEntered += (_, _) => Wash();
        button.PointerExited += (_, _) => Wash();
        button.AddHandler(InputElement.PointerPressedEvent, (_, _) => Wash(), RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent, (_, _) => Wash(), RoutingStrategies.Tunnel, true);
        button.GotFocus += (_, e) =>
        {
            if (e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional) face.BorderBrush = new SolidColorBrush(ink, Paint.FocusBorder);
        };
        button.LostFocus += (_, _) => face.BorderBrush = Brushes.Transparent;
        button.Click += (_, _) => click();
        return button;
    }

    /// <summary>Maps each severity to its Fluent glyph.</summary>
    private static Icon KindIcon(ToastKind kind) => kind switch
    {
        ToastKind.Info => Icons.Info,
        ToastKind.Success => Icons.Success,
        ToastKind.Warning => Icons.Warning,
        _ => Icons.ErrorCircle
    };
    /// <summary>Creates palette-aware text for the control.</summary>
    private static TextBlock Text(string text, Color color, double size, FontWeight weight = default) => new()
    {
        Text = text,
        Foreground = new SolidColorBrush(color),
        FontSize = size,
        FontWeight = weight == default ? Typography.Regular : weight,
        VerticalAlignment = VerticalAlignment.Center
    };

}
