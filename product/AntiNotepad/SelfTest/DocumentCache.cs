// Checks window-owned document reuse, eviction, and detachment.
using System.Reflection;
using AntiNotepad.Editor;
using AntiNotepad.Model;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool DocumentCacheChecks(out string report)
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add(name); }
        var live = typeof(Note).GetField("_live", BindingFlags.Instance | BindingFlags.NonPublic);
        Check(live is not null, "Note._live missing");
        bool Attached(Note note) => live?.GetValue(note) is not null;

        var cache = new DocumentCache();
        var old = new Note();
        var screen = new Note();
        var dirty = new Note();
        var recent = new Note();
        var oldDoc = cache.DocumentFor(old);
        var screenDoc = cache.DocumentFor(screen);
        var dirtyDoc = cache.DocumentFor(dirty);
        var recentDoc = cache.DocumentFor(recent);
        Check(ReferenceEquals(recentDoc, cache.DocumentFor(recent)), "same document");
        Check(recentDoc.UndoStack.SizeLimit == 400, "undo limit");
        dirtyDoc.Text = "unsaved";
        Check(cache.Evict(1, [screen]) == 1, "eviction count");
        Check(!Attached(old) && Attached(screen) && Attached(dirty) && Attached(recent), "eviction retention and detach");
        Check(ReferenceEquals(screenDoc, cache.DocumentFor(screen)) && ReferenceEquals(dirtyDoc, cache.DocumentFor(dirty))
            && ReferenceEquals(recentDoc, cache.DocumentFor(recent)), "retained documents");
        Check(!ReferenceEquals(oldDoc, cache.DocumentFor(old)), "evicted document replaced");
        cache.Forget(dirty);
        Check(!Attached(dirty) && dirty.Text == "unsaved", "forget detaches and preserves dirty text");
        var other = new DocumentCache();
        var sameId = new Note { Id = recent.Id };
        Check(!ReferenceEquals(recentDoc, other.DocumentFor(sameId)) && other.CachedDocuments == 1, "independent caches");
        other.Forget(sameId);
        Check(cache.CachedDocuments == 3 && ReferenceEquals(recentDoc, cache.DocumentFor(recent)), "forget remains local");
        var lru = new DocumentCache();
        var first = new Note();
        var second = new Note();
        var firstDoc = lru.DocumentFor(first);
        lru.DocumentFor(second);
        lru.DocumentFor(first);
        Check(lru.Evict(1, []) == 1 && ReferenceEquals(firstDoc, lru.DocumentFor(first)) && !Attached(second), "revisit refreshes recency");
        report = failures.Count == 0 ? "reuse, undo limit, eviction, recency, detach, independent caches" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
