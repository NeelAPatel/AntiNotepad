// Owns disposable note storage and restores shared test state.
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.Tests;

/// <summary>Provides isolated storage for a headless pad journey.</summary>
internal sealed class PadHarness : IDisposable
{
    private readonly bool _reduced = Anim.Reduced;
    private readonly bool _strict = ControlContrast.Strict;
    private readonly double _box = ButtonTokens.Box;
    private readonly Func<string, BodyReadResult>? _load = Note.LoadBody;
    private readonly Action<string>? _invalidate = Note.InvalidateSearchBody;
    internal string Folder { get; } = Path.Combine(Path.GetTempPath(), "AntiNotepad-test-" + Guid.NewGuid().ToString("N"));
    internal RuntimeLog Log { get; } = new();
    internal Store Store { get; }

    internal PadHarness() => Store = new Store(Folder);

    public void Dispose()
    {
        Store.Flush();
        Log.Flush();
        Log.Dispose();
        Anim.Reduced = _reduced;
        ControlContrast.Strict = _strict;
        ButtonTokens.Box = _box;
        Note.LoadBody = _load;
        Note.InvalidateSearchBody = _invalidate;
        if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
    }
}

