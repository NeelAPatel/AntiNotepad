// Checks retry behavior and defines its regression contract.
using AntiNotepad.Model;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks retry backoff, recovery and warning state without waiting on a timer.</summary>
    private static bool SaveRetryChecks(out string report)
    {
        var retry = new SaveRetry();
        var failures = new List<string>();
        void Check(bool value, string name) { if (!value) failures.Add(name); }
        retry.Failed(100, 400);
        Check(retry.Failing && retry.Deadline == 500 && !retry.Warned, "first delay and warning");
        retry.Warned = true;
        retry.Attempting();
        Check(retry.Deadline is null && retry.Warned, "attempt preserves warning");
        retry.Failed(500, 400);
        Check(retry.Deadline == 1300 && retry.Warned, "backoff and one warning");
        retry.Failed(1300, 400);
        retry.Failed(2900, 400);
        retry.Failed(6100, 400);
        Check(retry.Deadline == 11100, "five second cap");
        retry.Succeeded();
        Check(!retry.Failing && !retry.Warned && retry.Deadline is null, "success resets state");
        retry.Failed(0, 10000);
        retry.Failed(10000, 10000);
        Check(retry.Deadline == 20000, "long chosen delay sets cap");
        Check(SaveRetryWritesCheck(out var writesReport), writesReport);
        report = failures.Count == 0 ? "retry delays, warning, reset and writes" : string.Join("; ", failures);
        return failures.Count == 0;
    }

    /// <summary>Counts real store writes driven by retry deadlines against a blocked dirty body.</summary>
    private static bool SaveRetryWritesCheck(out string report)
    {
        var folder = Path.Combine(Path.GetTempPath(), "AntiNotepad-retry-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new Store(folder);
            store.Load();
            var note = new Note { Text = "before" };
            store.Data.Stack.Add(note);
            if (!store.Save()) { report = "write fixture failed"; return false; }
            var body = Path.Combine(folder, "notes", note.Id + ".md");
            note.Text = "after";
            var retry = new SaveRetry();
            var writes = 0;
            using (new FileStream(body, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                for (long now = 0; now <= 3200; now += 400)
                {
                    if (writes != 0 && retry.Deadline > now) continue;
                    writes++;
                    if (store.Save()) { report = "blocked write succeeded"; return false; }
                    retry.Failed(now, 400);
                }
            }
            var blockedWrites = writes;
            var dirty = note.Dirty;
            writes++;
            var saved = store.Save();
            if (saved) retry.Succeeded();
            for (long now = 4000; now <= 10000; now += 400)
                if (retry.Deadline is { } deadline && now >= deadline) writes++;
            var stopped = writes == blockedWrites + 1;
            report = $"blocked writes={blockedWrites}; dirty={dirty}; saved={saved}; stopped={stopped}";
            return blockedWrites is >= 2 and <= 4 && dirty && saved && stopped && !note.Dirty
                && File.ReadAllText(body) == "after";
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    private static ContractRow SaveRetryContractRow() => new(
                "failed-save-retry",
                "Failed saves back off, warn once and retry until saved; a missing folder fails after startup.",
                "A53-failed-save-retry",
                () => RunExistingCheck(SaveRetryChecks, "save retry: "),
                null);
}
