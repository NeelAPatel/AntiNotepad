// Checks that pad responsibilities have their own homes.
using System.Reflection;
using AntiNotepad.Editor;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadBoundariesChecks(out string report)
    {
        var assembly = typeof(PadView).Assembly;
        string[] names = ["LoadHint", "CompletionPopup", "ChevronGutter", "LinkHitTesting", "PadPointer", "PadContextMenu", "PastePipeline", "EdgeFade", "Folding", "PadKeyActions", "AnalysisScheduler", "AnalysisChips", "NoteMotion"];
        var missing = names.Where(n => assembly.GetType("AntiNotepad.Editor." + n) is null).ToArray();
        string[] moved = ["GlyphAt", "RequestMenu", "PasteCoreAsync", "HintText", "UpdateEdgeFade", "UpdateFolds", "OnKeyDown", "OnDocumentChanged", "ChipFor", "SpringSwipe"];
        var remaining = moved.Where(n => typeof(PadView).GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly) is not null).ToArray();
        report = $"missing={string.Join(',', missing)}; remaining={string.Join(',', remaining)}";
        return missing.Length == 0 && remaining.Length == 0;
    }
}
