// Pixel readback support for visual capability checks.
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Reads a rendered pixel through Avalonia's framebuffer copy.</summary>
    private static Color VisualPixel(Control control, int x, int y)
    {
        return VisualPixels(control, (x, y))[0];
    }

    /// <summary>Reads multiple pixels from the same rendered frame.</summary>
    private static Color[] VisualPixels(Control control, params (int X, int Y)[] points)
    {
        var size = new PixelSize((int)Math.Ceiling(control.Bounds.Width), (int)Math.Ceiling(control.Bounds.Height));
        using var bitmap = new RenderTargetBitmap(size);
        bitmap.Render(control);
        using var copy = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using var framebuffer = copy.Lock();
        bitmap.CopyPixels(framebuffer);
        return points.Select(point =>
        {
            var offset = point.Y * framebuffer.RowBytes + point.X * 4;
            return Color.FromArgb(Marshal.ReadByte(framebuffer.Address, offset + 3), Marshal.ReadByte(framebuffer.Address, offset + 2), Marshal.ReadByte(framebuffer.Address, offset + 1), Marshal.ReadByte(framebuffer.Address, offset));
        }).ToArray();
    }

    /// <summary>Proves the rendering and readback path against a known opaque color.</summary>
    private static bool VisualReadbackChecks(out string report)
    {
        var border = new Border { Background = new SolidColorBrush(Color.FromRgb(31, 127, 223)) };
        border.Measure(new Size(20, 20));
        border.Arrange(new Rect(0, 0, 20, 20));
        var pixel = VisualPixel(border, 10, 10);
        report = $"pixel={pixel}; check RenderTargetBitmap framebuffer copy";
        Console.WriteLine("VISUAL READBACK " + report);
        return pixel == Color.FromRgb(31, 127, 223);
    }
}
