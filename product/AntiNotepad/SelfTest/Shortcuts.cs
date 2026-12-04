// Checks shortcut decisions made by the Settings window.
using AntiNotepad.Model;
using AntiNotepad.Model.Shortcuts;
using AntiNotepad.UI;
using AntiNotepad.UI.Settings;
using System.Reflection;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks shortcut decisions and reset snapshots without a Settings window.</summary>
    private static bool ShortcutBindingsChecks(out string report)
    {
        var failures = new List<string>();
        void Check(bool ok, string name) { if (!ok) failures.Add(name); }
        var bindings = new ShortcutBindings();
        var values = new Dictionary<string, string>(StringComparer.Ordinal) { ["one"] = "old", ["two"] = "" };
        Check(ShortcutBindings.Decide("", true, true) == ShortcutApply.Cleared, "empty takes precedence");
        Check(ShortcutBindings.Decide("key", true, true) == ShortcutApply.Refused, "blocked takes precedence");
        Check(ShortcutBindings.Decide("key", false, true) == ShortcutApply.NeedsConfirm, "conflict confirms");
        Check(ShortcutBindings.Decide("key", false, false) == ShortcutApply.Saved, "free key saves");
        bindings.Save(values, "one", "default", "default");
        Check(!values.ContainsKey("one"), "default removes override");
        values["two"] = "old owner key";
        bindings.Save(values, "one", "key", "default", "two", "owner default");
        Check(values["one"] == "key" && values["two"] == "", "owner with default cleared");
        bindings.Save(values, "one", "next", "default", "two", "");
        Check(values["one"] == "next" && !values.ContainsKey("two"), "owner without default removed");
        bindings.Reset(values, "missing");
        Check(bindings.UndoTarget is null && !bindings.Undo(values), "unchanged reset has no undo");
        values["two"] = "";
        bindings.Reset(values, "one");
        Check(bindings.UndoTarget == "one" && !values.ContainsKey("one"), "single reset offers undo");
        bindings.ForgetIfChanged(new Dictionary<string, string>(values, StringComparer.Ordinal));
        Check(bindings.UndoTarget == "one", "unchanged overrides keep undo");
        Check(bindings.Undo(values) && bindings.UndoTarget is null && values.Count == 2
            && values["one"] == "next" && values["two"] == "" && !bindings.Undo(values), "undo restores exact snapshot once");
        bindings.ResetAll(values);
        Check(bindings.UndoTarget == "all" && values.Count == 0, "reset all offers undo");
        Check(bindings.Undo(values) && values.Count == 2 && values["one"] == "next" && values["two"] == "", "undo reset all");
        bindings.Reset(values, "one");
        bindings.Save(values, "two", "saved", "default");
        Check(bindings.UndoTarget is null && !bindings.Undo(values), "save clears undo");
        values["other"] = "before";
        bindings.Reset(values, "two");
        values["other"] = "changed";
        bindings.ForgetIfChanged(values);
        Check(bindings.UndoTarget is null && !bindings.Undo(values), "changed overrides drop undo");
        values.Clear();
        bindings.ResetAll(values);
        Check(bindings.UndoTarget is null && !bindings.Undo(values), "empty reset all has no undo");
        report = failures.Count == 0 ? "pure shortcut decisions and reset snapshots" : string.Join("; ", failures);
        return failures.Count == 0;
    }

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
        Check(window.ShortcutUndoTarget == newNote.Id, "single reset offers undo");
        Check((bool)Invoke("ApplyShortcut", search, "Ctrl+Q")! && window.ShortcutUndoTarget is null, "another save clears undo");
        Invoke("SaveShortcut", newNote.Id, "Ctrl+Q", search.Id);
        Check(settings.Current.ShortcutOverrides[newNote.Id] == "Ctrl+Q" && settings.Current.ShortcutOverrides[search.Id] == "", "confirmed save transfers key");
        report = failures.Count == 0 ? "shortcut save, refusal, reset and transfer" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
