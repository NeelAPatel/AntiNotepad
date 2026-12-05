// Owns swipe captures, departure images, and interruptible note transitions for one pane.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using AntiNotepad.Model;
using AntiNotepad.Motion;

namespace AntiNotepad.Editor;

/// <summary>Captures and animates note transitions while delegating the actual document bind.</summary>
internal sealed class NoteMotion
{
    private readonly Grid _pane;
    private readonly Action<Note> _bind;
    private Anim.Handle? _arrive;
    private Grid? _motionContent;
    private Grid MotionContent => _motionContent ?? _pane;
    private Anim.Handle? _departure;
    private Image? _departureImage;
    private RenderTargetBitmap? _departureBitmap;
    private (double X, double Opacity, double Velocity)? _swipeStart;
    private int _bindToken;

    internal NoteMotion(Grid pane, Action<Note> bind)
    {
        _pane = pane;
        _bind = bind;
    }

    /// <summary>Remembers the committed pull for the next bind, without delaying model navigation.</summary>
    internal void PrepareSwipe(double x, double opacity, double velocity)
    {
        StopNoteMotion();
        _swipeStart = (x, opacity, velocity);
    }

    /// <summary>A boundary bump may not bind a note, so never retain its pull for a later command.</summary>
    internal void DiscardSwipe() => _swipeStart = null;

    /// <summary>Binds immediately while the frozen old page departs and the new content arrives.</summary>
    internal void SwitchTo(Note note, int direction)
    {
        // capture -> bind -> transition
        var start = _swipeStart;
        _swipeStart = null;
        StopNoteMotion();
        if (start is not null) EnsureMotionContent();
        RenderTargetBitmap? bitmap = null;
        if (direction != 0 && start is not null && !Anim.Reduced
            && _pane.Bounds.Width > 0 && _pane.Bounds.Height > 0 && TopLevel.GetTopLevel(_pane) is { } top)
        {
            var scale = top.RenderScaling;
            try
            {
                bitmap = new RenderTargetBitmap(PixelSize.FromSize(_pane.Bounds.Size, scale), new Vector(96 * scale, 96 * scale));
                bitmap.Render(MotionContent);
            }
            catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException)
            {
                bitmap?.Dispose();
                bitmap = null;
            }
        }

        // bind
        try { _bind(note); }
        catch { bitmap?.Dispose(); throw; }
        if (direction == 0) { bitmap?.Dispose(); return; }

        // transition
        if (bitmap is null)
        {
            if (start is { } pending && !Anim.Reduced) SpringSwipe(direction, pending, null, null);
            else Arrive(direction);
            return;
        }
        var pull = start!.Value;
        _departureBitmap = bitmap;
        var shift = new TranslateTransform(pull.X, 0);
        var image = new Image
        {
            Source = bitmap,
            Stretch = Stretch.Fill,
            IsHitTestVisible = false,
            RenderTransform = shift,
            Opacity = pull.Opacity
        };
        _departureImage = image;
        _pane.Children.Add(image);
        SpringSwipe(direction, pull, image, shift);
    }

    /// <summary>Moves the departing and arriving pages with the shared release-speed spring.</summary>
    private void SpringSwipe(int direction, (double X, double Opacity, double Velocity) pull, Image? image, TranslateTransform? departure)
    {
        var width = Math.Max(1, _pane.Bounds.Width);
        var leaving = pull.X;
        var leavingVelocity = pull.Velocity * 1000;
        var leavingTarget = -direction * (width + MotionTokens.HorizontalPageGap);
        var arriving = direction * width;
        var arrivingVelocity = pull.Velocity * 1000;
        var shift = new TranslateTransform(arriving, 0);
        MotionContent.RenderTransform = shift;
        MotionContent.Opacity = 1;
        if (image is not null) image.Opacity = pull.Opacity;

        if (TopLevel.GetTopLevel(_pane) is not { } top)
        {
            if (departure is not null) departure.X = leavingTarget;
            shift.X = 0;
            MotionContent.RenderTransform = null;
            ClearDeparture();
            return;
        }

        var handle = new Anim.Handle();
        _departure = _arrive = handle;
        TimeSpan? last = null;
        void Frame(TimeSpan time)
        {
            if (handle.Cancelled) return;
            var dt = last is { } previous ? Math.Clamp((time - previous).TotalSeconds, 0, 0.05) : 1 / 60.0;
            last = time;
            leaving = EdgeBand.SpringStep(leaving, ref leavingVelocity, leavingTarget, dt);
            arriving = EdgeBand.SpringStep(arriving, ref arrivingVelocity, 0, dt);
            if (departure is not null) departure.X = leaving;
            shift.X = arriving;
            if (Math.Abs(leaving - leavingTarget) < 0.3 && Math.Abs(leavingVelocity) < 10
                && Math.Abs(arriving) < 0.3 && Math.Abs(arrivingVelocity) < 10)
            {
                if (departure is not null) departure.X = leavingTarget;
                shift.X = 0;
                MotionContent.RenderTransform = null;
                MotionContent.Opacity = 1;
                _departure = _arrive = null;
                ClearDeparture();
                return;
            }
            top.RequestAnimationFrame(Frame);
        }
        top.RequestAnimationFrame(Frame);
    }

    /// <summary>Adds a stationary overlay surface for the departing page.</summary>
    private void EnsureMotionContent()
    {
        if (_motionContent is not null) return;
        _motionContent = new Grid();
        foreach (var child in _pane.Children.ToArray())
        {
            _pane.Children.Remove(child);
            _motionContent.Children.Add(child);
        }
        _pane.Children.Add(_motionContent);
        _motionContent.Measure(_pane.Bounds.Size);
        _motionContent.Arrange(new Rect(_pane.Bounds.Size));
    }

    /// <summary>Stops visual work before another gesture or bind; the selected note is already bound.</summary>
    internal void StopNoteMotion()
    {
        _swipeStart = null;
        _arrive?.Cancel();
        _arrive = null;
        _departure?.Cancel();
        _departure = null;
        ClearDeparture();
        _pane.RenderTransform = null;
        _pane.Opacity = 1;
        MotionContent.RenderTransform = null;
        MotionContent.Opacity = 1;
    }

    /// <summary>Releases the frozen page as soon as it leaves or is interrupted.</summary>
    private void ClearDeparture()
    {
        if (_departureImage is { } image) { _pane.Children.Remove(image); image.Source = null; }
        _departureImage = null;
        _departureBitmap?.Dispose();
        _departureBitmap = null;
    }

    /// <summary>Slides the new content into place while keeping a departure image stationary in the pane.</summary>
    internal void Arrive(int direction)
    {
        _arrive?.Cancel();
        var shift = new TranslateTransform();
        MotionContent.RenderTransform = shift;
        var x = direction * MotionTokens.NoteArrivalShift;
        var alpha = MotionTokens.NoteArrivalOpacity;
        _arrive = Anim.Run(_pane, MotionTokens.NoteArrive, t =>
        {
            shift.X = x * (1 - t);
            MotionContent.Opacity = alpha + (1 - alpha) * t;
        }, () => { MotionContent.RenderTransform = null; MotionContent.Opacity = 1; });
    }

    /// <summary>Advances the stale-scroll guard after each completed note bind.</summary>
    internal int NextBindToken() => ++_bindToken;

    /// <summary>Reports whether a deferred scroll belongs to the latest bind.</summary>
    internal bool IsCurrentBind(int token) => token == _bindToken;
}
