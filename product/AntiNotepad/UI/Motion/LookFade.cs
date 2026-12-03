// Holds the previous Settings content above a recolored rebuild until the new look is visible.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AntiNotepad.Motion;

namespace AntiNotepad.UI.Motion;

/// <summary>Fades a snapshot of old Settings content over its recolored replacement.</summary>
internal sealed class LookFade : IDisposable
{
    internal static Action<RenderTargetBitmap, Control>? RenderForTesting { get; set; }

    private readonly RenderTargetBitmap _snapshot;
    private Anim.Handle? _animation;
    private Panel? _host;
    private bool _disposed;

    private LookFade(RenderTargetBitmap snapshot) => _snapshot = snapshot;

    internal Image? Overlay { get; private set; }

    /// <summary>Captures arranged content before its palette, material, or chrome size changes.</summary>
    internal static LookFade? Capture(Control? content, double scaling)
    {
        if (Anim.Reduced || content is null || content.Bounds.Width <= 0 || content.Bounds.Height <= 0 || scaling <= 0) return null;
        var snapshot = new RenderTargetBitmap(PixelSize.FromSize(content.Bounds.Size, scaling), new Vector(96 * scaling, 96 * scaling));
        try
        {
            if (RenderForTesting is { } render) render(snapshot, content);
            else snapshot.Render(content);
        }
        catch { snapshot.Dispose(); throw; }
        return new LookFade(snapshot);
    }

    /// <summary>Places the old frame above the new content and fades it away.</summary>
    internal void Start(Panel host, Action? completed = null)
    {
        DisposeOverlay();
        _host = host;
        var overlay = new Image { Source = _snapshot, IsHitTestVisible = false, Stretch = Stretch.Fill };
        if (host is Grid grid)
        {
            Grid.SetRowSpan(overlay, Math.Max(1, grid.RowDefinitions.Count));
            Grid.SetColumnSpan(overlay, Math.Max(1, grid.ColumnDefinitions.Count));
        }
        overlay.ZIndex = int.MaxValue;
        host.Children.Add(overlay);
        Overlay = overlay;
        _animation = Anim.Run(overlay, MotionTokens.Win11Fast, amount => overlay.Opacity = 1 - amount, () =>
        {
            DisposeOverlay();
            DisposeSnapshot();
            completed?.Invoke();
        });
    }

    /// <summary>Removes a prior overlay and releases its snapshot.</summary>
    public void Dispose()
    {
        _animation?.Cancel();
        DisposeOverlay();
        DisposeSnapshot();
    }

    private void DisposeOverlay()
    {
        if (Overlay is { } overlay)
        {
            _host?.Children.Remove(overlay);
            overlay.Source = null;
        }
        Overlay = null;
        _host = null;
    }

    private void DisposeSnapshot()
    {
        if (_disposed) return;
        _disposed = true;
        _snapshot.Dispose();
    }
}
