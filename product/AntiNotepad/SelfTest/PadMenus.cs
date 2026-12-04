// Characterization of the pad's context-menu description.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadMenusChecks(out string report)
    {
        var timers = new Timers();
        var pad = TestPad(timers, new PadTestLocation());
        try
        {
            pad.Bind(new Note { Text = "one\ntwo" });
            IReadOnlyList<MenuEntry> entries = [];
            pad.ShowMenu = (_, items) => entries = items;
            void Open() => typeof(PadView).GetMethod("RequestMenu", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(pad, null);
            Open();
            var order = entries.Select(x => x.Header).SequenceEqual(new string?[] { "Undo", "Redo", "Select all", null, "Cut", "Copy", "Paste", "Delete" });
            var disabled = !entries[0].Enabled && !entries[1].Enabled && !entries[4].Enabled && !entries[5].Enabled && !entries[7].Enabled;
            pad.Editor.Select(0, 3);
            Open();
            var selected = entries.Count == 9 && entries[4].Enabled && entries[5].Enabled && entries[7].Enabled
                && entries[8].Header == "Convert to list" && entries[8].Children!.Select(x => x.Header).SequenceEqual(new[] { "Checklist", "Bullet list", "Numbered list" });
            pad.Editor.Document.Insert(0, "x");
            Open();
            var undo = entries[0].Enabled && !entries[1].Enabled;
            pad.Editor.Undo();
            Open();
            var redo = entries[1].Enabled;
            report = $"order={order}; disabled={disabled}; selection and choices={selected}; undo={undo}; redo={redo}";
            return order && disabled && selected && undo && redo;
        }
        finally { pad.Release(); timers.Stop(); }
    }
}
