// Owns disposable note storage, drives one pad through real input and restores shared test state.
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Provides isolated storage and a pad for a headless journey.</summary>
internal sealed class PadHarness : IDisposable
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);
    private static readonly JsonSerializerOptions Json = new() { Converters = { new JsonStringEnumConverter() } };
    private readonly bool _reduced = Anim.Reduced;
    private readonly bool _strict = ControlContrast.Strict;
    private readonly double _box = ButtonTokens.Box;
    private readonly Func<string, BodyReadResult>? _load = Note.LoadBody;
    private readonly Action<string>? _invalidate = Note.InvalidateSearchBody;
    private PadWindow? _pad;
    private readonly string _copies = Path.Combine(Path.GetTempPath(), "AntiNotepad-test-copies-" + Guid.NewGuid().ToString("N"));
    internal string Folder { get; } = Path.Combine(Path.GetTempPath(), "AntiNotepad-test-" + Guid.NewGuid().ToString("N"));
    internal RuntimeLog Log { get; } = new();
    internal Store Store { get; private set; }
    internal PadWindow Pad => _pad!;
    /// <summary>True once the open pad has finished quitting.</summary>
    internal bool HasQuit { get; private set; }

    internal PadHarness() => Store = new Store(Folder);

    /// <summary>Writes the starting notes to disk before the pad opens; the last stack note is current.</summary>
    internal void Seed(Action<StoreData> arrange)
    {
        Store.Load();
        Store.SettingsService.Current.ReduceMotion = true;
        Anim.Reduced = true;
        Store.Data.Stack.Clear();
        arrange(Store.Data);
        Store.Data.Current = Store.Data.Stack.Count - 1;
        Store.Data.ViewSlot = 0;
        Assert.True(Store.Save());
        Assert.True(Store.Flush());
    }

    /// <summary>Opens the pad without a hotkey, tray icon or clipboard watcher.</summary>
    internal PadWindow Open()
    {
        var notes = new NotesSession(Store, Folder, Folder, null, Log.Write);
        _pad = new PadWindow(Store, Store.SettingsService, Log, false, true, notes);
        Store.SettingsService.Changed += _pad.HandleSettingsChanged;
        HasQuit = false;
        _pad.QuitRequested += () => HasQuit = true;
        _pad.ShowResident();
        return _pad;
    }

    /// <summary>Quits with the Quit keys, then opens a new pad on the same folder as a fresh start would.</summary>
    internal PadWindow Restart()
    {
        Press(PhysicalKey.Q, RawInputModifiers.Control | RawInputModifiers.Shift);
        WaitFor(() => HasQuit);
        Store = new Store(Folder);
        Store.Load();
        return Open();
    }

    internal void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        var pad = Pad;
        pad.KeyPressQwerty(key, modifiers);
        // The Quit keys close the window on the way down.
        if (!HasQuit) pad.KeyReleaseQwerty(key, modifiers);
    }

    /// <summary>Finds the shown button with this accessible name or label, waiting for it to appear.</summary>
    internal Button ButtonNamed(string name)
    {
        bool Matches(Button button) => button.Bounds.Width > 0 && button.IsEffectivelyVisible
            && (AutomationProperties.GetName(button)?.StartsWith(name, StringComparison.Ordinal) == true
                || button.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == name));
        WaitFor(() => Pad.GetVisualDescendants().OfType<Button>().Any(Matches));
        return Pad.GetVisualDescendants().OfType<Button>().First(Matches);
    }

    internal bool Shows(string text) => Pad.GetVisualDescendants().OfType<TextBlock>()
        .Any(t => t.IsEffectivelyVisible && t.Text?.Contains(text, StringComparison.Ordinal) == true);

    internal void Click(string name) => Click(Pad, ButtonNamed(name));

    /// <summary>Clicks a button at its visible center through Avalonia's input system.</summary>
    internal static void Click(PadWindow pad, Button button)
    {
        var at = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), pad)!.Value;
        pad.MouseMove(at);
        var hit = pad.InputHitTest(at) as Visual;
        Assert.True(hit is not null && (ReferenceEquals(hit, button) || button.IsVisualAncestorOf(hit)));
        pad.MouseDown(at, MouseButton.Left);
        pad.MouseUp(at, MouseButton.Left);
    }

    /// <summary>Pumps headless layout until the expected state appears or the deadline expires.</summary>
    internal static void WaitFor(Func<bool> condition)
    {
        var timer = Stopwatch.StartNew();
        while (!condition() && timer.Elapsed < Limit) Pump();
        Assert.True(condition(), "The expected pad state did not appear within five seconds.");
    }

    /// <summary>Like <see cref="WaitFor"/>, but yields so the pad's own timers can fire.</summary>
    internal static async Task WaitForAsync(Func<bool> condition, string expected)
    {
        var timer = Stopwatch.StartNew();
        var met = condition();
        while (!met && timer.Elapsed < Limit)
        {
            Pump();
            await Task.Delay(15, TestContext.Current.CancellationToken);
            met = condition();
        }
        Assert.True(met, "Not within five seconds: " + expected);
    }

    /// <summary>Waits until the files the pad itself wrote match. It only reads, so it never saves for the app.</summary>
    internal async Task WaitForDisk(Func<DiskNotes, bool> condition, string expected)
    {
        try { await WaitForAsync(() => Peek() is { } disk && condition(disk), "on disk, " + expected); }
        catch (Xunit.Sdk.TrueException failure)
        {
            Assert.Fail($"{failure.Message} Last save error: {Store.LastError ?? "none"}");
        }
    }

    /// <summary>
    /// Loads a copy of the folder, as the next start of the app would. A Store opened on the live folder could block
    /// the pad's own file replace, or move aside a body the pad has not listed yet.
    /// </summary>
    internal StoreData Reload()
    {
        var copy = Path.Combine(_copies, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(copy);
        foreach (var path in Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories))
        {
            if (path.EndsWith(".tmp", StringComparison.Ordinal)) continue;
            var target = Path.Combine(copy, Path.GetRelativePath(Folder, path));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllText(target, ReadShared(path));
        }
        // A new Store takes over the note-text hooks, so read every body now and give them back to the open pad.
        var load = Note.LoadBody;
        var invalidate = Note.InvalidateSearchBody;
        try
        {
            var store = new Store(copy);
            store.Load();
            foreach (var note in store.Data.All)
            {
                _ = note.Text;
                Assert.False(note.BodyUnavailable, "A note body could not be read from the copy.");
            }
            return store.Data;
        }
        finally
        {
            Note.LoadBody = load;
            Note.InvalidateSearchBody = invalidate;
        }
    }

    internal string BodyPath(string id) => Path.Combine(Folder, "notes", id + ".md");

    private DiskNotes? Peek()
    {
        try
        {
            var index = JsonSerializer.Deserialize<StoreData>(ReadShared(Path.Combine(Folder, "index.json")), Json)!;
            var text = index.All.Where(n => File.Exists(BodyPath(n.Id))).ToDictionary(n => n.Id, n => ReadShared(BodyPath(n.Id)));
            return new DiskNotes(index, text);
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    // Sharing everything keeps this read from blocking the pad's own file replace.
    private static string ReadShared(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return new StreamReader(stream).ReadToEnd();
    }

    private static void Pump()
    {
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
    }

    public void Dispose()
    {
        _pad?.Quit();
        Store.Flush();
        Log.Flush();
        Log.Dispose();
        Anim.Reduced = _reduced;
        ControlContrast.Strict = _strict;
        ButtonTokens.Box = _box;
        Note.LoadBody = _load;
        Note.InvalidateSearchBody = _invalidate;
        if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
        if (Directory.Exists(_copies)) Directory.Delete(_copies, true);
    }
}

/// <summary>The note index and body texts currently on disk.</summary>
internal sealed record DiskNotes(StoreData Index, IReadOnlyDictionary<string, string> Text)
{
    internal string TextOf(string id) => Text.GetValueOrDefault(id, "");
}
