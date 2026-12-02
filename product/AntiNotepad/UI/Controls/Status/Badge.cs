// Noninteractive status badges and their attachment layout.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Status;

/// <summary>Displays a noninteractive dot, count or label.</summary>
internal sealed class Badge : Border
{
    private readonly TextBlock? _text;
    private readonly ScaleTransform _scale = new(1, 1);
    private readonly BadgeKind _kind;
    private int _count;
    private Anim.Handle? _run;

    /// <summary>Builds a badge from its color, shape and content specification.</summary>
    internal Badge(Palette p, BadgeSpec spec)
    {
        _kind = spec.Kind;
        var tone = spec.Color;
        var label = spec.Label;
        var count = spec.Count;
        var style = spec.Style;
        var (fill, ink) = _kind == BadgeKind.Dot
            ? (BadgePaint.Mark(p, tone), p.Ink)
            : BadgePaint.Face(p, tone, style);

        Background = new SolidColorBrush(fill);
        RenderTransform = _scale;
        RenderTransformOrigin = RelativePoint.Center;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        IsHitTestVisible = false;

        if (_kind == BadgeKind.Dot)
        {
            AutomationProperties.SetName(this, spec.Name ?? tone.ToString());
            Width = Height = BadgeTokens.DotSize;
            CornerRadius = new CornerRadius(BadgeTokens.DotRadius);
            return;
        }

        _text = new TextBlock
        {
            Text = label ?? "",
            Foreground = new SolidColorBrush(ink),
            FontSize = Typography.Caption,
            FontWeight = Typography.Strong
        };
        _text.HorizontalAlignment = HorizontalAlignment.Center;
        _text.VerticalAlignment = VerticalAlignment.Center;
        _text.RenderTransform = new TranslateTransform(
            _kind == BadgeKind.Count ? BadgeTokens.NudgeRight : 0,
            -BadgeTokens.NudgeUp);
        Child = _text;

        if (_kind == BadgeKind.Count)
        {
            Height = BadgeTokens.CountHeight;
            MinWidth = BadgeTokens.CountHeight;
            Padding = new Thickness(Space.Xs, 0);
            CornerRadius = new CornerRadius(BadgeTokens.CountRadius);
            _count = count;
            _text.Text = Format(count);
            IsVisible = count > 0;
        }
        else
        {
            Height = BadgeTokens.LabelHeight;
            Padding = new Thickness(BadgeTokens.LabelPaddingX, 0);
            CornerRadius = new CornerRadius(Shape.Control);
        }

        AutomationProperties.SetName(
            this,
            spec.Name ?? label ?? (_kind == BadgeKind.Count ? Format(count) : tone.ToString()));
    }

    /// <summary>Formats counts above the display cap with a plus sign.</summary>
    private static string Format(int n)
    {
        return n > 99 ? "99+" : n.ToString();
    }

    /// <summary>Animates a scale change and applies its final state when complete.</summary>
    private void Scale(double from, double to, double ms, Func<double, double> ease, Action? done = null)
    {
        _run?.Cancel();
        _run = Anim.Run(this, ms, t =>
        {
            var k = from + (to - from) * t;
            _scale.ScaleX = k;
            _scale.ScaleY = k;
        }, () =>
        {
            _scale.ScaleX = _scale.ScaleY = to;
            done?.Invoke();
        }, decorative: false, easing: ease);
    }

    /// <summary>Updates a count badge and animates its appearance or departure.</summary>
    internal void SetCount(int n)
    {
        if (_kind != BadgeKind.Count || _text is null)
        {
            return;
        }

        var was = _count > 0;
        _count = n;
        AutomationProperties.SetName(this, Format(n));
        if (n <= 0)
        {
            if (was)
            {
                Scale(_scale.ScaleX, 0, MotionTokens.Win11Faster, MotionTokens.Win11Exit, () =>
                {
                    IsVisible = false;
                });
            }
            return;
        }

        _text.Text = Format(n);
        AutomationProperties.SetName(this, _text.Text);
        if (!was || !IsVisible)
        {
            IsVisible = true;
            Scale(0, 1, MotionTokens.Win11Fast, MotionTokens.Win11Enter);
        }
        else if (!Anim.Reduced)
        {
            _run?.Cancel();
            _run = Anim.Run(this, MotionTokens.Win11Fast, t =>
            {
                var k = 1 + .2 * Math.Sin(Math.PI * t);
                _scale.ScaleX = k;
                _scale.ScaleY = k;
            }, () =>
            {
                _scale.ScaleX = _scale.ScaleY = 1;
            }, decorative: true, easing: MotionTokens.Win11Enter);
        }
    }

    /// <summary>Returns the current count value.</summary>
    internal int Count => _count;

    /// <summary>Pins a badge to the top-right corner of a control.</summary>
    internal static Grid Attach(Control host, Badge badge)
    {
        badge.HorizontalAlignment = HorizontalAlignment.Right;
        badge.VerticalAlignment = VerticalAlignment.Top;
        badge.Margin = new Thickness(0, -Space.Xs, -Space.Xs, 0);
        return new Grid
        {
            Margin = new Thickness(0, Space.Xs, Space.Xs, 0),
            Children = { host, badge }
        };
    }
}
