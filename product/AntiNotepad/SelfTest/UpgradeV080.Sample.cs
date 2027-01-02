// Frozen made-up v0.8.0 storage sample and shortcut expectations.
using System.Text.Json;
using System.Text.Json.Nodes;
using AntiNotepad.UI;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private const string V080Settings = """
        {"Theme":"dark","LightPalette":"sand","DarkPalette":"slate","Paper":"lined","PaperStrength":2,"Material":"solid","Tint":0.4,"FontSize":19,"TextWidth":72,"LineSpacing":1.5,"Bubbles":"edge","UiScale":1.2,"Font":"Consolas","Hotkey":"Ctrl+Alt+H","NewNoteHotkey":"Ctrl+Alt+J","ShortcutOverrides":{"help":"Ctrl+Shift+H","new-note":"","open-slot":"Alt+1","grid":"Alt+G"},"FreshNoteAfterMinutes":45,"SaveDelayMs":5000,"ListDefault":"check","HideOnBlur":true,"DimWhenPinned":false,"Accent":"blue","Tone":"warm","SplitPalette":"paper","OpenAt":"center","ReduceMotion":true,"ControlColors":"strict","ChromeButtonSize":"40","Scrolling":"free","LinesPerNotch":4,"ScrollDistance":1.5,"ScrollBoost":1.5,"FreeFriction":7,"SwipeLength":240,"SwipeFiresAt":0.4,"Swipe":"other","Chrome":"always","FadeAfterMs":2000,"Bars":"overlay","ShowDeleteButton":false,"ShowNewNoteButton":false,"SlotDots":"dots","EdgeFade":false,"MenuActionRow":false,"MenuColorIcons":true,"CaretStyle":"block","CaretBlink":false,"CaretGlide":false,"InlineMath":false,"ShortenLinks":false,"CleanMarkdown":false,"IndentGuides":false,"Folding":false,"DisabledLanguages":["French"],"Pinned":true,"Taskbar":"always","Width":500,"Height":600,"X":100,"Y":120,"SplitSlot":3,"Split":true,"SearchGrid":true,"Welcomed":true}
        """;

    // These routes are independent of the current shortcut definition table.
    private static readonly (string Id, string Key, ShortcutScope Scope, ShortcutAction Action, bool Family)[] V080Routes =
    [
        ("help", "Ctrl+Shift+H", ShortcutScope.Pad, ShortcutAction.Help, false),
        ("open-slot", "Alt+1", ShortcutScope.Pad, ShortcutAction.OpenSlot, true),
        ("grid", "Alt+G", ShortcutScope.Search, ShortcutAction.Grid, false),
    ];

    /// <summary>Creates the fixed index and bodies, with fresh Trash dates.</summary>
    private static (JsonNode Index, Dictionary<string, string> Bodies) V080Sample()
    {
        var bodies = new Dictionary<string, string>
        {
            ["stack-one"] = "Café notes\r\nSecond line",
            ["stack-two"] = "list\r\n- apples\r\n- pears",
            ["stack-three"] = "math\r\n2 + 3\r\nπ = 3.14",
            ["slot-2"] = "Slot two\r\nRésumé",
            ["slot-5"] = "Slot five\nHello",
            ["trash-one"] = "Old idea\r\n雪",
            ["trash-two"] = "Old list\n- tea",
        };
        JsonObject Note(string id, int slot, bool blank, bool trash = false)
        {
            var note = new JsonObject { ["Id"] = id, ["Created"] = "2026-01-02T03:04:05+02:00", ["Modified"] = "2026-01-03T03:04:05+02:00", ["Caret"] = 0, ["Scroll"] = 0, ["Slot"] = slot, ["Blank"] = blank, ["ModeCache"] = "Plain" };
            if (!blank) note["TitleCache"] = id switch { "stack-one" => "Café notes", "stack-two" => "apples", "stack-three" => "2 + 3", "slot-2" => "Slot two", "slot-5" => "Slot five", "trash-one" => "Old idea", _ => "Old list" };
            if (id == "stack-two") note["ModeCache"] = "List";
            if (id == "stack-three") note["ModeCache"] = "Math";
            if (trash) note["Deleted"] = JsonSerializer.SerializeToNode(DateTimeOffset.Now.AddDays(-1));
            return note;
        }
        var stack = new JsonArray(Note("stack-one", 0, false), Note("stack-two", 0, false), Note("stack-three", 0, false));
        var slots = new JsonArray();
        for (var i = 1; i <= 9; i++) slots.Add(Note($"slot-{i}", i, i != 2 && i != 5));
        var trash = new JsonArray(Note("trash-one", 0, false, true), Note("trash-two", 0, false, true));
        return (new JsonObject { ["Version"] = 2, ["Stack"] = stack, ["Slots"] = slots, ["Trash"] = trash, ["Current"] = 1, ["ViewSlot"] = 5, ["Settings"] = JsonNode.Parse(V080Settings) }, bodies);
    }
}
