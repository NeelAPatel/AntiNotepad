// Builds the editor opacity mask for scrolling edges and the top backdrop.
using Avalonia;
using Avalonia.Media;
using AvaloniaEdit;
using AntiNotepad.Model;
using AntiNotepad.Theme;

namespace AntiNotepad.Editor;

/// <summary>Owns the editor edge and backdrop opacity mask.</summary>
internal sealed class EdgeFade
{
    private readonly TextEditor Editor;
    private readonly Func<Settings> _settings;
    private Settings Settings => _settings();
    private IBrush? _edgeFadeMask;
    private (double Height, double EdgeBand, byte TopAlpha, byte BottomAlpha, double BackdropOffset, byte BackdropOpacity)? _edgeFadeKey;
    private double _topBackdropOffset;
    private double _topBackdropOpacity;

    internal EdgeFade(TextEditor editor, Func<Settings> settings) { Editor = editor; _settings = settings; }

    /// <summary>
    /// Text fades into the top or bottom edge, but only where there is more to scroll: the first and last lines are never
    /// dimmed, and the fade grows in over the first few pixels of scroll.
    /// </summary>
    internal void UpdateEdgeFade()
    {
        var h = Editor.Bounds.Height;
        if (h <= 0) { ClearEdgeFade(); return; }

        var edgeFade = Settings.EdgeFade && h >= 60;
        var band = edgeFade ? ChromeTokens.TextEdgeFadeBand : 0;
        var topAlpha = byte.MaxValue;
        var bottomAlpha = byte.MaxValue;
        if (edgeFade)
        {
            var view = Editor.TextArea.TextView;
            var offset = Editor.VerticalOffset;
            var more = Math.Max(0, Editor.ExtentHeight - (offset + Editor.ViewportHeight));
            topAlpha = (byte)(255 * (1 - Math.Clamp(view.VerticalOffset / band, 0, 1)));
            bottomAlpha = (byte)(255 * (1 - Math.Clamp(more / band, 0, 1)));
        }
        var hasEdgeFade = edgeFade && (topAlpha < 255 || bottomAlpha < 255);

        var backdropOpacity = (byte)Math.Round(255 * Math.Clamp(_topBackdropOpacity, 0, 1));
        var backdropOffset = backdropOpacity == 0 ? 0 : _topBackdropOffset;
        if (!hasEdgeFade && backdropOpacity == 0) { ClearEdgeFade(); return; }

        var key = (h, hasEdgeFade ? band : 0, topAlpha, bottomAlpha, backdropOffset, backdropOpacity);
        if (_edgeFadeMask is not null && _edgeFadeKey == key)
        {
            if (!ReferenceEquals(Editor.OpacityMask, _edgeFadeMask)) Editor.OpacityMask = _edgeFadeMask;
            return;
        }

        var points = new SortedSet<double> { 0, h };
        if (hasEdgeFade)
        {
            points.Add(band);
            points.Add(h - band);
        }
        if (backdropOpacity > 0)
        {
            points.Add(backdropOffset);
            points.Add(backdropOffset + ChromeTokens.TopBackdrop.DenseStop);
            points.Add(backdropOffset + ChromeTokens.TopBackdrop.MidpointStop);
            points.Add(backdropOffset + ChromeTokens.TopBackdrop.ClearStop);
        }
        var boundaries = points.Where(y => y >= 0 && y <= h).ToArray();
        var samples = new List<double>(boundaries.Length + 12);
        for (var i = 0; i < boundaries.Length; i++)
        {
            var start = boundaries[i];
            samples.Add(start);
            if (i + 1 == boundaries.Length) continue;
            var end = boundaries[i + 1];
            if (EdgeFadeVaries(start, end, band, topAlpha, bottomAlpha, h)
                && backdropOpacity > 0 && Math.Abs(ChromeTokens.TopBackdrop.MaskAlphaAt(start - backdropOffset)
                    - ChromeTokens.TopBackdrop.MaskAlphaAt(end - backdropOffset)) > 0.001)
            {
                var subdivisions = Math.Max(1, (int)Math.Ceiling(end - start));
                for (var step = 1; step < subdivisions; step++) samples.Add(start + (end - start) * step / subdivisions);
            }
        }

        var mask = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        };
        foreach (var y in samples)
        {
            var edgeAlpha = EdgeFadeAlphaAt(y, h, band, topAlpha, bottomAlpha);
            var bandAlpha = backdropOpacity / 255.0 * ChromeTokens.TopBackdrop.MaskAlphaAt(y - backdropOffset);
            var alpha = (byte)Math.Clamp(Math.Round(255 * edgeAlpha * (1 - bandAlpha)), 0, 255);
            mask.GradientStops.Add(new GradientStop(Color.FromArgb(alpha, 0, 0, 0), y / h));
        }
        var immutableMask = mask.ToImmutable();
        _edgeFadeMask = immutableMask;
        _edgeFadeKey = key;
        Editor.OpacityMask = immutableMask;
    }

    internal static bool EdgeFadeVaries(double start, double end, double band, byte topAlpha, byte bottomAlpha, double height) =>
        band > 0 && ((topAlpha < 255 && start < band && end > 0)
            || (bottomAlpha < 255 && start < height && end > height - band));

    internal static double EdgeFadeAlphaAt(double y, double height, double band, byte topAlpha, byte bottomAlpha)
    {
        var alpha = 1.0;
        if (band > 0 && topAlpha < 255 && y < band)
            alpha *= topAlpha / 255.0 + (1 - topAlpha / 255.0) * Math.Clamp(y / band, 0, 1);
        if (band > 0 && bottomAlpha < 255 && y > height - band)
            alpha *= 1 + (bottomAlpha / 255.0 - 1) * Math.Clamp((y - (height - band)) / band, 0, 1);
        return alpha;
    }

    internal void SetTopBackdropMask(double editorOffset, double opacity)
    {
        var nextOpacity = Math.Clamp(opacity, 0, 1);
        if (Math.Abs(_topBackdropOffset - editorOffset) < 0.01 && Math.Abs(_topBackdropOpacity - nextOpacity) < 0.005) return;
        _topBackdropOffset = editorOffset;
        _topBackdropOpacity = nextOpacity;
        UpdateEdgeFade();
    }

    internal void ClearEdgeFade()
    {
        _edgeFadeMask = null;
        _edgeFadeKey = null;
        if (Editor.OpacityMask is not null) Editor.OpacityMask = null;
    }

}
