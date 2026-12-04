using AntiNotepad.UI.Settings;
// Checks shortcut decisions made by the Settings window.
using System.Reflection;
using AntiNotepad.Model;
using AntiNotepad.UI;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks shortcut saving, refusal and reset undo invalidation.</summary>
    private static bool SettingsShortcutChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        var settings = fixture.Store.SettingsService;
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new SettingsWindow(settings, fixture.Pad, true, notes);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        object? Invoke(string name, params object?[] args) => typeof(SettingsWindow).GetMethod(name, flags)!.Invoke(window, args);
        var newNote = ShortcutMap.Definitions.First(d => d.Id == "new-note");
        var search = ShortcutMap.Definitions.First(d => d.Id == "search");
        var failures = new List<string>();
        void Check(bool ok, string name) { if (!ok) failures.Add(name); }
        Check(!(bool)Invoke("ApplyShortcut", newNote, "Ctrl+C")! && !settings.Current.ShortcutOverrides.ContainsKey(newNote.Id), "blocked key refused");
        Check((bool)Invoke("ApplyShortcut", newNote, "Ctrl+Q")! && settings.Current.ShortcutOverrides[newNote.Id] == "Ctrl+Q", "override saved");
        Check((bool)Invoke("ApplyShortcut", newNote, newNote.DefaultKey)! && !settings.Current.ShortcutOverrides.ContainsKey(newNote.Id), "default removes override");
        Check((bool)Invoke("ApplyShortcut", newNote, "")! && settings.Current.ShortcutOverrides[newNote.Id] == "", "empty clears binding");
        Invoke("ResetShortcut", newNote.Id);
        Check(DataSafetyFixture.Get(window, "_shortcutUndoTarget") as string == newNote.Id, "single reset offers undo");
        Check((bool)Invoke("ApplyShortcut", search, "Ctrl+Q")! && DataSafetyFixture.Get(window, "_shortcutUndoTarget") is null, "another save clears undo");
        Invoke("SaveShortcut", newNote.Id, "Ctrl+Q", search.Id);
        Check(settings.Current.ShortcutOverrides[newNote.Id] == "Ctrl+Q" && settings.Current.ShortcutOverrides[search.Id] == "", "confirmed save transfers key");
        report = failures.Count == 0 ? "shortcut save, refusal, reset and transfer" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
