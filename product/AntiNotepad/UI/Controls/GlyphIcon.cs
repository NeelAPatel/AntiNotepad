// Draws a registered icon with its declared font and palette color.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;
using AntiNotepad;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls;

/// <summary>Draws an icon outline and optional highlight at the control's device-pixel center.</summary>
internal sealed class GlyphIcon(Icon icon, Color color, double size = Typography.IconLarge) : Control
{
    private readonly string _glyph = icon.Character;
    private readonly Typeface _face = new(Icons.FontFamily(icon.Font));
    private readonly IBrush _brush = new ImmutableSolidColorBrush(color);
    private Geometry? _geometry;
    private Rect _inkBounds;
    private double _textScale = double.NaN;
    private double _highlightOpacity;
    public Color? Highlight { get; set; }
    public double HighlightOpacity
    {
        get => _highlightOpacity;
        set { _highlightOpacity = value; InvalidateVisual(); }
    }

    /// <summary>Caches the icon outline for the current scale so repeated draws can reuse it.</summary>
    private Geometry Geometry(double scale)
    {
        if (_geometry is not null && _textScale.Equals(scale)) return _geometry;
        var text = new FormattedText(_glyph, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            _face, size, new ImmutableSolidColorBrush(color));
        _geometry = text.BuildGeometry(default)!;
        _inkBounds = _geometry.Bounds;
        _textScale = scale;
        return _geometry;
    }

    /// <summary>Reserves the icon bounds and their optical clearance.</summary>
    protected override Size MeasureOverride(Size availableSize) => new(size + ChromeTokens.GlyphIconBoxExtra, size + ChromeTokens.GlyphIconBoxExtra);

    public override void Render(DrawingContext context)
    {
        var scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        var geometry = Geometry(scale);
        var localCenter = new Point(Bounds.Width / 2, Bounds.Height / 2);
        var inkCenter = DevicePixelCenter(localCenter);
        var origin = inkCenter - _inkBounds.Center;

        Draw(context, geometry, origin);
        if (Highlight is { } highlight && HighlightOpacity > 0)
        {
            using (context.PushOpacity(HighlightOpacity))
            using (context.PushTransform(Matrix.CreateTranslation(origin.X, origin.Y)))
                context.DrawGeometry(new ImmutableSolidColorBrush(highlight), null, geometry);
        }
    }

    private Point DevicePixelCenter(Point localCenter)
    {
        if (TopLevel.GetTopLevel(this) is not { } top) return localCenter;

        // Snap the translated ink center, including the actual client origin. Rounding a local origin is wrong when
        // this 22 px icon box is inset 5 DIP into a 32 px button at 125% scaling.
        if (this.TranslatePoint(localCenter, top) is not { } rootCenter) return localCenter;
        var screenOrigin = top.PointToScreen(default);
        var screenCenter = new PixelPoint(
            (int)Math.Round(screenOrigin.X + rootCenter.X * top.RenderScaling, MidpointRounding.AwayFromZero),
            (int)Math.Round(screenOrigin.Y + rootCenter.Y * top.RenderScaling, MidpointRounding.AwayFromZero));
        var snappedRootCenter = top.PointToClient(screenCenter);
        return top.TranslatePoint(snappedRootCenter, this) ?? localCenter;
    }

    private void Draw(DrawingContext context, Geometry geometry, Point origin)
    {
        using (context.PushTransform(Matrix.CreateTranslation(origin.X, origin.Y)))
            context.DrawGeometry(_brush, null, geometry);
    }
}
