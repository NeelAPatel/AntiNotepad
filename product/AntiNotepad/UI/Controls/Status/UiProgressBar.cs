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

/// <summary>Shows determinate or moving progress in a bar.</summary>
internal sealed class UiProgressBar : Border
{
    private readonly Palette _palette;
    private readonly Border _fill;
    private readonly TranslateTransform _slide = new();
    private double _value;
    private bool _indeterminate;
    private Anim.Handle? _run;
    private DispatcherTimer? _timer;
    private double _phase;

    /// <summary>Builds the bar and its palette-aware fill.</summary>
    internal UiProgressBar(Palette palette, ProgressSpec? spec = null)
    {
        _palette = palette;
        var p = palette;
        Width = spec?.Width ?? BadgeTokens.BarWidth;
        Height = BadgeTokens.ProgressThickness;
        CornerRadius = new CornerRadius(BadgeTokens.ProgressRadius);
        Background = ProgressPaint.Track(p);
        ClipToBounds = true;
        AutomationProperties.SetName(this, spec?.Name ?? "Progress");
        _fill = new Border
        {
            CornerRadius = new CornerRadius(BadgeTokens.ProgressRadius),
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = new SolidColorBrush(ProgressPaint.Tone(p, ProgressTone.Active)),
            RenderTransform = _slide,
            Transitions = new Transitions
            {
                new BrushTransition
                {
                    Property = Border.BackgroundProperty,
                    Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Fast)
                }
            }
        };
        Child = _fill;
        SizeChanged += (_, _) =>
        {
            Layout();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            _timer?.Stop();
        };
    }

    /// <summary>Returns the current determinate progress value.</summary>
    internal double Value => _value;

    /// <summary>Returns the current width of the progress fill.</summary>
    internal double FillWidth => _fill.Width;

    /// <summary>Returns the progress timer interval in milliseconds.</summary>
    internal double TimerIntervalMs => _timer?.Interval.TotalMilliseconds ?? 0;

    /// <summary>Reports whether the indeterminate animation timer is running.</summary>
    internal bool TimerRunning => _timer?.IsEnabled == true;

    /// <summary>Sizes the fill for the current value and available width.</summary>
    private void Layout()
    {
        var width = Bounds.Width;
        _fill.Width = _indeterminate
            ? width * BadgeTokens.IndeterminateFraction
            : Math.Max(0, width * _value);
    }

    /// <summary>Applies the selected status tone to the progress fill.</summary>
    internal void SetTone(ProgressTone tone)
    {
        _fill.Background = new SolidColorBrush(ProgressPaint.Tone(_palette, tone));
    }

    /// <summary>Eases determinate progress to its new value, including with reduced motion enabled.</summary>
    internal void SetValue(double value)
    {
        value = Math.Clamp(value, 0, 1);
        SetIndeterminate(false);
        var from = _value;
        _value = value;
        _run?.Cancel();
        _run = Anim.Run(this, MotionTokens.Win11Fast, t =>
        {
            _fill.Width = Math.Max(0, Bounds.Width * (from + (value - from) * t));
        }, Layout, decorative: false, easing: MotionTokens.Win11Enter);
    }

    /// <summary>Starts or stops the moving segment used for indeterminate progress.</summary>
    internal void SetIndeterminate(bool on)
    {
        if (_indeterminate == on)
        {
            return;
        }

        _indeterminate = on;
        _timer?.Stop();
        _slide.X = 0;
        Layout();
        if (!on)
        {
            return;
        }

        _phase = 0;
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(TimingTokens.ProgressTickMs)
        };
        _timer.Tick += (_, _) =>
        {
            _phase = (_phase + (double)TimingTokens.ProgressTickMs / TimingTokens.ProgressCycleMs) % 1;
            var eased = _phase < .5
                ? 2 * _phase * _phase
                : 1 - Math.Pow(-2 * _phase + 2, 2) / 2;
            _slide.X = -Bounds.Width * BadgeTokens.IndeterminateFraction
                + eased * Bounds.Width * (1 + BadgeTokens.IndeterminateFraction);
        };
        _timer.Start();
    }
}
