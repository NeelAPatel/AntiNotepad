// Verifies the frozen v0.8.0 sample survives loading and saving.
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AntiNotepad.Model;
using AntiNotepad.UI;
using Avalonia.Input;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks the old sample and proves independent losses are detected.</summary>
    private static bool UpgradeV080Checks(out string report)
    {
        var root = Path.Combine(Path.GetTempPath(), $"antinotepad-v080-{Guid.NewGuid():N}");
        try
        {
            var (sample, bodies) = V080Sample();
            var expected = sample.DeepClone();
            ApplyDeliberateChanges(expected);
            string? Check(string name, string? plant = null)
            {
                var folder = Path.Combine(root, name);
                Directory.CreateDirectory(Path.Combine(folder, "notes"));
                var input = sample.DeepClone();
                if (plant == "changed") input["Settings"]!["Tint"] = 0.6;
                if (plant == "removed") ((JsonObject)input["Settings"]!).Remove("Tint");
                File.WriteAllText(Path.Combine(folder, "index.json"), input.ToJsonString());
                foreach (var (id, body) in bodies)
                    if (plant != "body" || id != "stack-one") File.WriteAllText(Path.Combine(folder, "notes", id + ".md"), body);
                var store = new Store(folder);
                store.Load();
                string? CompareStore(Store current)
                {
                    if (current.LastError is not null) return "Store.LastError: " + current.LastError;
                    var options = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, Converters = { new JsonStringEnumConverter() } };
                    var error = CompareV080(expected, JsonSerializer.SerializeToNode(current.Data, options), "");
                    if (error is not null) return error;
                    foreach (var note in current.Data.All.Where(note => !note.Blank))
                        if (!bodies.TryGetValue(note.Id, out var text) || note.Text != text || note.BodyUnavailable) return $"notes.{note.Id}: body differs or missing";
                    var map = new ShortcutMap(current.Data.Settings);
                    var newNote = ShortcutMap.Definitions.FirstOrDefault(d => d.Action == ShortcutAction.NewNote);
                    if (newNote?.Id != "new-note" || map.GetLabel(newNote.Id) != "" || map.TryGet(Key.N, KeyModifiers.Control, out var newNoteRoute) && (newNoteRoute.Pad == ShortcutAction.NewNote || newNoteRoute.Search == ShortcutAction.NewNote)) return "ShortcutOverrides.new-note: not cleared";
                    foreach (var (id, key, scope, action, family) in V080Routes)
                    {
                        var definition = ShortcutMap.Definitions.FirstOrDefault(d => d.Id == id);
                        if (definition is null || ShortcutMap.BlockedReason(key, current.Data.Settings, definition) is not null || !ShortcutMap.TryParse(key, out var gesture)) return $"ShortcutOverrides.{id}: invalid";
                        var count = family ? 9 : 1;
                        for (var i = 0; i < count; i++)
                        {
                            var actualKey = family ? (Key)((int)Key.D1 + i) : gesture.Key;
                            if (!map.TryGet(actualKey, gesture.Modifiers, out var route) || (scope == ShortcutScope.Pad ? route.Pad : route.Search) != action) return $"ShortcutOverrides.{id}: route differs";
                        }
                    }
                    return null;
                }
                var error = CompareStore(store);
                if (error is not null) return error;
                foreach (var note in store.Data.All.Where(note => !note.Blank)) { _ = note.Text; note.Dirty = true; }
                if (!store.Save()) return "Save: " + store.LastError;
                error = CompareV080(expected, JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "index.json"))), "");
                if (error is not null) return error;
                foreach (var (id, body) in bodies)
                    if (!File.Exists(Path.Combine(folder, "notes", id + ".md")) || File.ReadAllText(Path.Combine(folder, "notes", id + ".md")) != body) return $"notes.{id}: body differs or missing";
                var reloaded = new Store(folder);
                reloaded.Load();
                return CompareStore(reloaded);
            }
            var failure = Check("normal");
            if (failure is null)
                foreach (var (plant, path) in new[] { ("body", "notes.stack-one"), ("changed", "Settings.Tint"), ("removed", "Settings.Tint") })
                {
                    var detected = Check(plant, plant);
                    if (detected is null || !detected.Contains(path, StringComparison.Ordinal)) { failure = $"{plant} plant: {detected ?? "not detected"}"; break; }
                }
            report = failure ?? "PASS";
            Console.WriteLine(failure is null ? "upgrade-v080 PASS" : "upgrade-v080 FAIL " + failure);
            return failure is null;
        }
        catch (Exception ex) { report = ex.Message; Console.WriteLine("upgrade-v080 FAIL " + report); return false; }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    /// <summary>Records intended format changes to expectations, with date and reason; never edit the sample.</summary>
    private static void ApplyDeliberateChanges(JsonNode expected) { }

    /// <summary>Compares all sample fields, allowing only new settings fields.</summary>
    private static string? CompareV080(JsonNode? expected, JsonNode? actual, string path)
    {
        if (expected is JsonObject obj)
        {
            if (actual is not JsonObject other) return $"{path}: missing or wrong type";
            foreach (var (name, value) in obj)
            {
                var child = path.Length == 0 ? name : path + "." + name;
                if (!other.ContainsKey(name)) return $"{child}: missing";
                var error = CompareV080(value, other[name], child);
                if (error is not null) return error;
            }
            if (path != "Settings" && obj.Count != other.Count) return $"{path}: count differs";
            return null;
        }
        if (expected is JsonArray array)
        {
            if (actual is not JsonArray other || array.Count != other.Count) return $"{path}: count differs";
            for (var i = 0; i < array.Count; i++) { var error = CompareV080(array[i], other[i], $"{path}[{i}]"); if (error is not null) return error; }
            return null;
        }
        if (path.EndsWith(".Created", StringComparison.Ordinal) || path.EndsWith(".Modified", StringComparison.Ordinal) || path.EndsWith(".Deleted", StringComparison.Ordinal))
            return DateTimeOffset.TryParse(expected?.ToString(), out var a) && DateTimeOffset.TryParse(actual?.ToString(), out var b) && a == b ? null : $"{path}: differs";
        return JsonNode.DeepEquals(expected, actual) ? null : $"{path}: differs";
    }
}
