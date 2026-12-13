// Checks that a previous release's notes and preferences remain readable.
using System.Text.Json;
using AntiNotepad.Model;
using AntiNotepad.Platform;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Loads an inventory in both supported locations and detects independent losses.</summary>
    private static bool UpgradeChecks(out string report)
    {
        var root = Path.Combine(Path.GetTempPath(), $"antinotepad-upgrade-{Guid.NewGuid():N}");
        try
        {
            // The v0.7.2 StoreData, Note and Settings serializers write these fields to index.json;
            // non-empty note bodies are separate UTF-8 files in notes/.
            var deleted = DateTime.Now.AddDays(-1);
            var slots = string.Join(",", Enumerable.Range(2, 8).Select(i => $"{{\"Id\":\"slot-{i}\",\"Created\":\"2026-01-02T03:04:05\",\"Modified\":\"2026-01-03T03:04:05\",\"Caret\":0,\"Scroll\":0,\"Slot\":{i},\"Blank\":true,\"ModeCache\":\"Plain\"}}"));
            const string settings = """
                {"Theme":"dark","LightPalette":"paper","DarkPalette":"ink","Paper":"blank","PaperStrength":1,"Material":"acrylic","Tint":0.7,"FontSize":19,"TextWidth":0,"LineSpacing":1.32,"Bubbles":"column","UiScale":1,"Font":"Cascadia Mono","ShortcutOverrides":{"new-note":"Ctrl+Q"},"FreshNoteAfterMinutes":30,"SaveDelayMs":400,"ListDefault":"bullet","HideOnBlur":false,"DimWhenPinned":true,"Tone":"default","SplitPalette":"same","OpenAt":"remember","ReduceMotion":true,"Scrolling":"rate","LinesPerNotch":3,"ScrollDistance":1,"ScrollBoost":1,"FreeFriction":6,"SwipeLength":220,"SwipeFiresAt":0.35,"Swipe":"follow","Chrome":"fade","FadeAfterMs":1600,"Bars":"docked","ShowDeleteButton":true,"ShowNewNoteButton":true,"SlotDots":"pill","EdgeFade":true,"MenuActionRow":true,"MenuColorIcons":false,"CaretStyle":"bar","CaretBlink":true,"CaretGlide":true,"InlineMath":true,"ShortenLinks":true,"CleanMarkdown":true,"IndentGuides":true,"Folding":true,"DisabledLanguages":[],"Pinned":false,"Taskbar":"never","Width":460,"Height":560,"SplitSlot":1,"Split":false,"SearchGrid":false,"Welcomed":false}
                """;
            var index = $$"""
                {"Version":2,"Stack":[{"Id":"stack-one","Created":"2026-01-02T03:04:05","Modified":"2026-01-03T03:04:05","Caret":4,"Scroll":12,"Slot":0,"TitleCache":"First note","Blank":false,"ModeCache":"Plain"},{"Id":"stack-two","Created":"2026-01-02T03:04:05","Modified":"2026-01-03T03:04:05","Caret":0,"Scroll":0,"Slot":0,"TitleCache":"Second note","Blank":false,"ModeCache":"Plain"}],"Slots":[{"Id":"slot-1","Created":"2026-01-02T03:04:05","Modified":"2026-01-03T03:04:05","Caret":3,"Scroll":7,"Slot":1,"TitleCache":"Slot note","Blank":false,"ModeCache":"Plain"},{{slots}}],"Trash":[{"Id":"trash-one","Created":"2026-01-02T03:04:05","Modified":"2026-01-03T03:04:05","Deleted":{{JsonSerializer.Serialize(deleted)}},"Caret":2,"Scroll":5,"Slot":0,"TitleCache":"Trashed note","Blank":false,"ModeCache":"Plain"}],"Current":1,"ViewSlot":0,"Settings":{{settings}}}
                """;
            bool LoadAndCheck(string home, string documents, bool pointer, bool dropNote, bool changeSetting, bool dropSlot, bool dropTrash)
            {
                var folder = pointer ? Path.Combine(home, "chosen") : Path.Combine(documents, AppInfo.DataFolderName);
                Directory.CreateDirectory(Path.Combine(folder, "notes"));
                File.WriteAllText(Path.Combine(folder, "index.json"), changeSetting ? index.Replace("\"FontSize\":19", "\"FontSize\":20") : index);
                File.WriteAllText(Path.Combine(folder, "notes", "stack-one.md"), "First note");
                if (!dropNote) File.WriteAllText(Path.Combine(folder, "notes", "stack-two.md"), "Second note");
                if (!dropSlot) File.WriteAllText(Path.Combine(folder, "notes", "slot-1.md"), "Slot note");
                if (!dropTrash) File.WriteAllText(Path.Combine(folder, "notes", "trash-one.md"), "Trashed note");
                if (pointer)
                    File.WriteAllText(Path.Combine(home, NotesLocation.PointerFileName), JsonSerializer.Serialize(new { NotesFolder = folder }));
                var resolved = NotesLocation.Resolve(home, documents);
                if (resolved.Error is not null || resolved.NotesFolder != folder) return false;
                var store = new Store(resolved.NotesFolder);
                store.Load();
                var data = store.Data;
                return data.Version == 2 && data.Stack.Count == 2 && data.Current == 1 && data.ViewSlot == 0
                    && data.Slots.Length == 9 && data.Trash.Count == 1
                    && data.Slots.Skip(1).Select((note, i) => note.Id == $"slot-{i + 2}" && note.Slot == i + 2
                        && note.Blank && note.Text == "").All(ok => ok)
                    && data.Slots[0].Id == "slot-1" && data.Slots[0].Text == "Slot note"
                    && data.Slots[0].Created == new DateTime(2026, 1, 2, 3, 4, 5)
                    && data.Slots[0].Modified == new DateTime(2026, 1, 3, 3, 4, 5)
                    && data.Slots[0].Caret == 3 && data.Slots[0].Scroll == 7 && data.Slots[0].Slot == 1
                    && data.Slots[0].TitleCache == "Slot note" && !data.Slots[0].Blank
                    && data.Slots[0].ModeCache == NoteMode.Plain && data.Slots[0].Deleted is null
                    && data.Trash[0].Id == "trash-one" && data.Trash[0].Text == "Trashed note"
                    && data.Trash[0].Created == new DateTime(2026, 1, 2, 3, 4, 5)
                    && data.Trash[0].Modified == new DateTime(2026, 1, 3, 3, 4, 5)
                    && data.Trash[0].Deleted == deleted && data.Trash[0].Caret == 2 && data.Trash[0].Scroll == 5
                    && data.Trash[0].Slot == 0 && data.Trash[0].TitleCache == "Trashed note" && !data.Trash[0].Blank
                    && data.Trash[0].ModeCache == NoteMode.Plain
                    && data.Stack[0].Id == "stack-one" && data.Stack[0].Text == "First note"
                    && data.Stack[0].Caret == 4 && data.Stack[0].Scroll == 12
                    && data.Stack[0].Created == new DateTime(2026, 1, 2, 3, 4, 5)
                    && data.Stack[0].Modified == new DateTime(2026, 1, 3, 3, 4, 5)
                    && data.Stack[0].TitleCache == "First note" && !data.Stack[0].Blank
                    && data.Stack[0].Slot == 0 && data.Stack[0].ModeCache == NoteMode.Plain && data.Stack[0].Deleted is null
                    && data.Stack[1].Id == "stack-two" && data.Stack[1].Text == "Second note"
                    && data.Stack[1].Created == new DateTime(2026, 1, 2, 3, 4, 5)
                    && data.Stack[1].Modified == new DateTime(2026, 1, 3, 3, 4, 5)
                    && data.Stack[1].Caret == 0 && data.Stack[1].Scroll == 0 && data.Stack[1].Slot == 0
                    && data.Stack[1].TitleCache == "Second note" && !data.Stack[1].Blank
                    && data.Stack[1].ModeCache == NoteMode.Plain && data.Stack[1].Deleted is null
                    && data.Settings.Theme == "dark" && data.Settings.FontSize == 19 && data.Settings.ReduceMotion
                    && data.Settings.ShortcutOverrides.Count == 1
                    && data.Settings.ShortcutOverrides.TryGetValue("new-note", out var shortcut) && shortcut == "Ctrl+Q";
            }

            bool Case(string name, bool pointer, bool dropped = false, bool changed = false, bool slot = false, bool trash = false) =>
                LoadAndCheck(Path.Combine(root, name, "home"), Path.Combine(root, name, "documents"), pointer, dropped, changed, slot, trash);
            var defaults = Case("default", false);
            var pointed = Case("pointer", true);
            var droppedFails = !Case("dropped", false, dropped: true);
            var settingFails = !Case("setting", false, changed: true);
            var slotFails = !Case("slot", false, slot: true);
            var trashFails = !Case("trash", false, trash: true);
            report = $"default={defaults}; pointer={pointed}; dropped note detected={droppedFails}; changed setting detected={settingFails}; dropped slot detected={slotFails}; dropped trash detected={trashFails}";
            return defaults && pointed && droppedFails && settingFails && slotFails && trashFails;
        }
        finally { try { Directory.Delete(root, true); } catch { } }
    }
}
