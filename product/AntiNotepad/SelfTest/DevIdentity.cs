// Capability checks for a dev copy's identity: its tray icon color and its tray text.
using System.Buffers.Binary;
using System.IO.Compression;
using Avalonia.Media;
using Avalonia.Platform;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Every frame of every slot icon shows its badge color, so the tray and the in-app badge always agree.</summary>
    private static bool DevSlotIconColorChecks(out string report)
    {
        var failures = new List<string>();
        try
        {
            var assets = new StandardAssetLoader();
            foreach (var slot in AppInfo.DevSlots)
            {
                var file = $"antinotepad-dev-{slot.Name.ToLowerInvariant()}.ico";
                using var stream = assets.Open(new Uri($"avares://AntiNotepad/{file}"));
                using var buffer = new MemoryStream();
                stream.CopyTo(buffer);
                foreach (var (size, pixels) in ReadIconFrames(buffer.ToArray()))
                {
                    var page = DominantPageColor(pixels);
                    if (page is not { } color || !Near(color, slot.Color))
                        failures.Add($"{file} {size}px page {page?.ToString() ?? "none"} != {slot.Color}");
                }
            }
        }
        catch (Exception ex) { failures.Add(ex.Message); }

        report = failures.Count == 0 ? "every frame of the six slot icons matches its badge color" : string.Join("; ", failures);
        return failures.Count == 0;

        static bool Near(Color a, Color b) => Math.Abs(a.R - b.R) <= 4 && Math.Abs(a.G - b.G) <= 4 && Math.Abs(a.B - b.B) <= 4;
    }

    /// <summary>Tray text names the copy: dev for the main checkout's slot, branch and build time for a worktree, prod unchanged.</summary>
    private static bool DevTrayTextChecks(out string report)
    {
        var failures = new List<string>();
        void Check(bool passed, string detail) { if (!passed) failures.Add(detail); }
        var time = new DateTimeOffset(2026, 12, 4, 15, 4, 0, TimeSpan.Zero);

        Check(AppInfo.FormatTrayText("Blue", "fix/A44-dev-copy-identity", time, "Ctrl+Alt+Shift+1") == "AntiNotepad - dev - Ctrl+Alt+Shift+1",
            "Blue is always dev");
        Check(AppInfo.FormatTrayText("Red", "refactor/A40f-settings-kit", time, "Ctrl+Alt+Shift+2") == "AntiNotepad - A40f-settings-kit-3:04 - Ctrl+Alt+Shift+2",
            "worktree slug and build time");
        Check(AppInfo.FormatTrayText("Green", "Loop12-sample-slug", null, null) == "AntiNotepad - Loop12-sample-slug", "no prefix, no stamp, no status");
        Check(AppInfo.FormatTrayText("Purple", "(detached HEAD)", time, null) == "AntiNotepad - detached-3:04", "detached head");
        Check(AppInfo.FormatTrayText(null, "fix/A44-dev-copy-identity", time, "Ctrl+Alt+Shift+S") == $"{AppInfo.DisplayName} · Ctrl+Alt+Shift+S"
            && AppInfo.FormatTrayText(null, null, null, null) == AppInfo.DisplayName, "no slot keeps the existing text");
        Check(AppInfo.FormatTrayText("chartreuse", "fix/x", time, null) == AppInfo.DisplayName, "an unknown slot keeps the existing text");

        var longBranch = "feat/A99-" + new string('x', 200);
        var clipped = AppInfo.FormatTrayText("Orange", longBranch, time, "Ctrl+Alt+Shift+5");
        Check(clipped.Length == AppInfo.TrayTextMaxLength && clipped.StartsWith("AntiNotepad - A99-xxx", StringComparison.Ordinal),
            "long text clips at the end and keeps the identity");
        var nearLimit = AppInfo.FormatTrayText("Silver", "feat/A99-" + new string('y', 80), time, "Ctrl+Alt+Shift+6");
        Check(nearLimit.Length <= AppInfo.TrayTextMaxLength && nearLimit.Contains("A99-yyy", StringComparison.Ordinal), "within the Windows tooltip limit");

        report = failures.Count == 0 ? "dev, worktree, detached, no-slot and clipped tray text" : string.Join("; ", failures);
        return failures.Count == 0;
    }

    /// <summary>The most common bright, opaque, colored pixel: the icon's page.</summary>
    private static Color? DominantPageColor(IReadOnlyList<Color> pixels)
    {
        var counts = new Dictionary<uint, int>();
        foreach (var pixel in pixels)
        {
            var max = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B));
            var min = Math.Min(pixel.R, Math.Min(pixel.G, pixel.B));
            if (pixel.A < 250 || (max + min) / 2 < 77) continue;
            var key = pixel.ToUInt32();
            counts[key] = counts.GetValueOrDefault(key) + 1;
        }
        return counts.Count == 0 ? null : Color.FromUInt32(counts.MaxBy(pair => pair.Value).Key);
    }

    /// <summary>Reads each PNG frame of an .ico file as RGBA pixels.</summary>
    private static IEnumerable<(int Size, List<Color> Pixels)> ReadIconFrames(byte[] ico)
    {
        var count = BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(4));
        for (var i = 0; i < count; i++)
        {
            var entry = ico.AsSpan(6 + (16 * i));
            var length = (int)BinaryPrimitives.ReadUInt32LittleEndian(entry[8..]);
            var offset = (int)BinaryPrimitives.ReadUInt32LittleEndian(entry[12..]);
            yield return ReadPng(ico.AsSpan(offset, length).ToArray());
        }
    }

    /// <summary>Minimal PNG reader for the 8-bit RGBA, non-interlaced frames that tools/make-dev-icon.ps1 writes.</summary>
    private static (int Size, List<Color> Pixels) ReadPng(byte[] png)
    {
        // chunks -> inflate -> unfilter scanlines -> pixels

        // chunks
        int width = 0, height = 0;
        using var compressed = new MemoryStream();
        for (var position = 8; position < png.Length;)
        {
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(position));
            var type = System.Text.Encoding.ASCII.GetString(png, position + 4, 4);
            var data = png.AsSpan(position + 8, length);
            if (type == "IHDR")
            {
                width = (int)BinaryPrimitives.ReadUInt32BigEndian(data);
                height = (int)BinaryPrimitives.ReadUInt32BigEndian(data[4..]);
                if (data[8] != 8 || data[9] != 6 || data[12] != 0) throw new InvalidDataException("icon frame is not 8-bit RGBA PNG");
            }
            else if (type == "IDAT") compressed.Write(data);
            position += 12 + length;
        }

        // inflate
        compressed.Position = 0;
        using var inflated = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionMode.Decompress)) zlib.CopyTo(inflated);
        var raw = inflated.ToArray();

        // unfilter scanlines
        const int bytesPerPixel = 4;
        var stride = width * bytesPerPixel;
        var current = new byte[stride];
        var previous = new byte[stride];
        var pixels = new List<Color>(width * height);
        for (var y = 0; y < height; y++)
        {
            var row = y * (stride + 1);
            var filter = raw[row];
            for (var x = 0; x < stride; x++)
            {
                int left = x >= bytesPerPixel ? current[x - bytesPerPixel] : 0, up = previous[x], upLeft = x >= bytesPerPixel ? previous[x - bytesPerPixel] : 0;
                var predictor = filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => up,
                    3 => (left + up) / 2,
                    4 => Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException($"unknown PNG filter {filter}")
                };
                current[x] = (byte)(raw[row + 1 + x] + predictor);
            }

            // pixels
            for (var x = 0; x < stride; x += bytesPerPixel)
                pixels.Add(Color.FromArgb(current[x + 3], current[x], current[x + 1], current[x + 2]));
            (previous, current) = (current, previous);
        }
        return (width, pixels);

        static int Paeth(int a, int b, int c)
        {
            var p = a + b - c;
            int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
            return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
        }
    }
}
