// Palette-aware progress indicator.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Status;

/// <summary>Shows determinate or spinning progress in a ring.</summary>
internal sealed class ProgressRing : Panel
{
    private readonly Palette _palette;
    private readonly Avalonia.Controls.Shapes.Path _arc;
    private readonly Avalonia.Controls.Shapes.Path _track;
    private readonly RotateTransform _spin = new();
    private double _value;
    private bool _indeterminate;
    private Anim.Handle? _run;
    private DispatcherTimer? _timer;
    private Anim.Handle? _toneRun;

    /// <summary>Builds the ring track and its progress arc.</summary>
    internal ProgressRing(Palette palette, ProgressSpec? spec = null)
    {
        _palette = palette;
        var p = palette;
        Width = Height = BadgeTokens.RingSize;
        var radius = (BadgeTokens.RingSize - BadgeTokens.RingStroke) / 2;
        _track = new Avalonia.Controls.Shapes.Path
        {
            Data = new EllipseGeometry(new Rect(
                BadgeTokens.RingStroke / 2,
                BadgeTokens.RingStroke / 2,
                2 * radius,
                2 * radius)),
            Stroke = ProgressPaint.Track(p),
            StrokeThickness = BadgeTokens.RingStroke
        };
        _arc = new Avalonia.Controls.Shapes.Path
        {
            Stroke = new SolidColorBrush(ProgressPaint.Tone(p, ProgressTone.Active)),
            StrokeThickness = BadgeTokens.RingStroke,
            StrokeLineCap = PenLineCap.Round,
            RenderTransform = _spin,
            RenderTransformOrigin = RelativePoint.Center
        };
        Children.Add(_track);
        Children.Add(_arc);
        AutomationProperties.SetName(this, spec?.Name ?? "Progress");
        DetachedFromVisualTree += (_, _) =>
        {
            _timer?.Stop();
        };
    }

    /// <summary>Reports whether the arc currently has geometry.</summary>
    internal bool HasArc => _arc.Data is not null;

    /// <summary>Reports whether the indeterminate animation timer is running.</summary>
    internal bool TimerRunning => _timer?.IsEnabled == true;

    /// <summary>Returns the current arc color.</summary>
    internal Color ArcColor => ((SolidColorBrush)_arc.Stroke!).Color;

    /// <summary>Builds arc geometry for a determinate value.</summary>
    private void Draw(double value)
    {
        var radius = (BadgeTokens.RingSize - BadgeTokens.RingStroke) / 2;
        var center = BadgeTokens.RingSize / 2;
        var angle = Math.Clamp(value, 0, .9999) * 2 * Math.PI;
        if (value <= .0001)
        {
            _arc.Data = null;
            return;
        }

        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(new Point(center, center - radius), false);
            context.ArcTo(
                new Point(center + radius * Math.Sin(angle), center - radius * Math.Cos(angle)),
                new Size(radius, radius),
                0,
                angle > Math.PI,
                SweepDirection.Clockwise);
            context.EndFigure(false);
        }
        _arc.Data = geometry;
    }

    /// <summary>Fades the arc to the selected status tone.</summary>
    internal void SetTone(ProgressTone tone)
    {
        var to = ProgressPaint.Tone(_palette, tone);
        var from = (_arc.Stroke as SolidColorBrush)?.Color ?? to;
        _toneRun?.Cancel();
        _toneRun = Anim.Run(this, MotionTokens.Win11Fast, k =>
        {
            _arc.Stroke = new SolidColorBrush(ProgressPaint.Lerp(from, to, k));
        }, () =>
        {
            _arc.Stroke = new SolidColorBrush(to);
        }, decorative: false, easing: MotionTokens.Win11Enter);
    }

    /// <summary>Eases the arc to its new determinate value.</summary>
    internal void SetValue(double value)
    {
        value = Math.Clamp(value, 0, 1);
        SetIndeterminate(false);
        var from = _value;
        _value = value;
        _run?.Cancel();
        _run = Anim.Run(this, MotionTokens.Win11Fast, t => Draw(from + (value - from) * t), () =>
        {
            Draw(value);
        }, decorative: false, easing: MotionTokens.Win11Enter);
    }

    /// <summary>Starts or stops the rotating arc used for indeterminate progress.</summary>
    internal void SetIndeterminate(bool on)
    {
        if (_indeterminate == on)
        {
            return;
        }

        _indeterminate = on;
        _timer?.Stop();
        _spin.Angle = 0;
        if (!on)
        {
            return;
        }

        Draw(BadgeTokens.RingSweep);
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(TimingTokens.ProgressTickMs)
        };
        _timer.Tick += (_, _) =>
        {
            _spin.Angle = (_spin.Angle + 360.0 * TimingTokens.ProgressTickMs / TimingTokens.RingSpinMs) % 360;
        };
        _timer.Start();
    }
}
