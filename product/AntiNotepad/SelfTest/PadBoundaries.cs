// Checks that pad responsibilities have their own homes.
using System.Reflection;
using AntiNotepad.Editor;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadBoundariesChecks(out string report)
    {
        var assembly = typeof(PadView).Assembly;
        string[] names = ["DocumentCache", "LoadHint", "CompletionPopup", "ChevronGutter", "LinkHitTesting", "PadPointer", "PadContextMenu", "PastePipeline", "EdgeFade", "Folding", "PadKeyActions", "AnalysisScheduler", "AnalysisChips", "NoteMotion"];
        var missing = names.Where(n => assembly.GetType("AntiNotepad.Editor." + n) is null).ToArray();
        string[] moved = ["GlyphAt", "RequestMenu", "PasteCoreAsync", "HintText", "UpdateEdgeFade", "UpdateFolds", "OnKeyDown", "OnDocumentChanged", "ChipFor", "SpringSwipe"];
        string[] cacheMethods = ["DocumentFor", "Forget", "Evict"];
        var staticCache = cacheMethods.Where(n => typeof(PadView).GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly) is not null).ToArray();
        var remaining = moved.Where(n => typeof(PadView).GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly) is not null).ToArray();
        report = $"missing={string.Join(',', missing)}; remaining={string.Join(',', remaining)}; static cache={string.Join(',', staticCache)}";
        return missing.Length == 0 && remaining.Length == 0 && staticCache.Length == 0;
    }
}
