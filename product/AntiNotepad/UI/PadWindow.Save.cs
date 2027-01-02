// Schedules saves and handles their results for the resident pad.
using AntiNotepad.Model;
using AntiNotepad.Platform;
using AntiNotepad.Theme;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AntiNotepad.UI;

internal sealed partial class PadWindow
{
    // ---------- persistence ----------

    private void Edited(Note? note = null, bool sleepChrome = true)
    {
        if (note is null) ScheduleDataSave();
        else ScheduleNoteSave(note, note.IsEmpty);
        UpdateChrome();
        if (sleepChrome) SleepChrome(soon: false, typing: true);
    }

    private void ScheduleDataSave()
    {
        _dataSaveDeadline = Environment.TickCount64 + ChromeTokens.SaveDelayDefaultMs;
        ArmSaveTimer();
    }

    /// <summary>Maps the selected save delay to its duration.</summary>
    internal static TimeSpan SaveDelayInterval(Model.Settings settings) => TimeSpan.FromMilliseconds(settings.SaveDelayMs);

    /// <summary>Schedules one note from its most recent edit using a monotonic clock.</summary>
    private void ScheduleNoteSave(Note note, bool blank)
    {
        if (note.ResolveEmptyEdit(blank))
        {
            _saveSchedules.Remove(note);
            ArmSaveTimer();
            return;
        }

        var now = Environment.TickCount64;
        var previous = _saveSchedules.TryGetValue(note, out var state) ? state : (SaveTiming.State?)null;
        var next = SaveTiming.Edit(previous, now, Settings.SaveDelayMs, ChromeTokens.SaveIdleGateMs);
        _saveSchedules[note] = next.State;
        ArmSaveTimer();
    }

    /// <summary>Removes a note's delayed deadline after it leaves the editable store.</summary>
    private void CancelNoteSave(Note note)
    {
        _saveSchedules.Remove(note);
        ArmSaveTimer();
    }

    /// <summary>Saves the current store snapshot now and leaves failed notes scheduled for a retry.</summary>
    internal void SaveImmediately()
    {
        var now = Environment.TickCount64;
        _dataSaveDeadline = null;
        foreach (var note in Data.All.Where(note => note.Dirty).ToArray())
        {
            if (note.ResolveEmptyEdit(note.IsEmpty))
            {
                _saveSchedules.Remove(note);
                continue;
            }

            if (!_saveSchedules.TryGetValue(note, out var state))
                state = SaveTiming.Edit(null, now, Settings.SaveDelayMs, ChromeTokens.SaveIdleGateMs).State;
            _saveSchedules[note] = SaveTiming.RetryAfterAttempt(state, now, resetBurstOnEdit: true);
        }
        ArmSaveTimer();
        var allowUi = CanTouchPadUi;
        QueueSave(showFailureToast: true, flushPanes: allowUi, allowUiAtStart: allowUi);
    }

    /// <summary>Runs due note deadlines together so one Store snapshot can save every dirty note.</summary>
    internal void SaveTimerTick()
    {
        _saveTimer.Stop();
        var now = Environment.TickCount64;
        var save = false;
        if (_saveRetry.Deadline is { } retry && now >= retry)
        {
            _saveRetry.Attempting();
            save = true;
        }
        foreach (var (note, state) in _saveSchedules.ToArray())
        {
            if (!Data.All.Contains(note) || !note.Dirty)
            {
                _saveSchedules.Remove(note);
                continue;
            }

            var next = SaveTiming.Tick(state, now, ChromeTokens.SaveIdleGateMs);
            _saveSchedules[note] = next.State;
            save |= next.SaveNow;
        }

        if (_dataSaveDeadline is { } deadline && now >= deadline)
        {
            _dataSaveDeadline = null;
            save = true;
        }
        ArmSaveTimer();
        // The writer reads the live document; a safety tick never moves the caret or touches IME state.
        if (save) QueueSave(showFailureToast: true, flushPanes: false, allowUiAtStart: CanTouchPadUi);
    }

    /// <summary>Arms the shared dispatcher timer for the nearest note or store-data deadline.</summary>
    private void ArmSaveTimer()
    {
        _saveTimer.Stop();
        var now = Environment.TickCount64;
        var deadline = _dataSaveDeadline;
        if (_saveRetry.Deadline is { } retry && (deadline is null || retry < deadline)) deadline = retry;
        foreach (var state in _saveSchedules.Values)
        {
            var next = SaveTiming.NextDeadline(state, now, ChromeTokens.SaveIdleGateMs);
            if (deadline is null || next < deadline) deadline = next;
        }
        if (deadline is not { } due) return;
        _saveTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(1, due - now));
        _saveTimer.Start();
    }

    private bool CanTouchPadUi => IsVisible && WindowState != WindowState.Minimized;

    /// <summary>Saves pending edits as soon as the window is minimized and refreshes labels when restored.</summary>
    internal void HandleWindowStateChanged(WindowState state)
    {
        if (state == WindowState.Minimized)
        {
            SaveImmediately();
            _savedLabelTimer.Stop();
        }
        else if (IsVisible)
        {
            RefreshSaved();
            if (_saveRetry.Failing)
                Dispatcher.UIThread.Post(() => { if (CanTouchPadUi && _saveRetry.Failing) QueueSave(flushPanes: false); });
        }
    }

    /// <summary>Refreshes the active save label and logs the elapsed time after a durable body write.</summary>
    private void OnNoteSaved(Note note)
    {
        if (note.SavedAt is not { } savedAt) return;
        var actualMs = Math.Max(0, (savedAt - note.Modified).TotalMilliseconds);
        _log.Write($"save delay={Settings.SaveDelayMs}ms actual={actualMs:F1}ms");
        if (!note.Dirty) _saveSchedules.Remove(note);
        if (CanTouchPadUi && ReferenceEquals(_active?.Note, note))
        {
            SetSavedText(SavedText(note, DateTime.Now), 0);
            UpdateSavedLabelTimer();
        }
        ArmSaveTimer();
    }

    private sealed class SaveObservation(long generation, bool warn, (Note Note, SaveTiming.State State, long Revision)[] schedules)
    {
        internal long Generation = generation;
        internal bool Warn = warn;
        internal (Note Note, SaveTiming.State State, long Revision)[] Schedules = schedules;
    }

    internal bool Save() => Save(showFailureToast: true);

    private async void QueueSave(bool showFailureToast = true, bool flushPanes = true, bool? allowUiAtStart = null)
    {
        if (SessionEnd.IsEnding || _quitting) return;
        var allowUi = allowUiAtStart ?? CanTouchPadUi;
        if (flushPanes) { _left.Flush(); _right.Flush(); }
        try
        {
            var schedules = CaptureSchedules();
            var generation = ++_saveGeneration;
            var task = _store.QueueSave();
            // The same task identifies the same batch, whose snapshot the latest call replaced.
            if (_observedSaves.TryGetValue(task, out var shared))
            {
                shared.Generation = generation;
                shared.Schedules = schedules;
                shared.Warn |= showFailureToast;
                return;
            }
            var observation = new SaveObservation(generation, showFailureToast, schedules);
            _observedSaves.Add(task, observation);
            var saved = await task;
            _observedSaves.Remove(task);
            if (SessionEnd.IsEnding || _quitting || observation.Generation < _appliedSaveGeneration) return;
            _appliedSaveGeneration = observation.Generation;
            if (!saved) SaveFailed(observation.Schedules, observation.Warn);
            else if (saved && allowUi && CanTouchPadUi) Documents.Evict(KeepDocuments, [_left.Note, _right.Note]);
            if (saved) { _saveRetry.Succeeded(); ArmSaveTimer(); }
        }
        catch (Exception ex)
        {
            if (!SessionEnd.IsEnding && !_quitting && showFailureToast && allowUi && CanTouchPadUi) Toast("Couldn't save · " + ex.Message);
        }
    }

    private bool Save(bool showFailureToast)
    {
        // Closing/deactivation can call Save again after the session-end flush. Never show UI
        // or repeat disk work on that path, even if the single shutdown save failed.
        if (SessionEnd.IsEnding) return true;
        _left.Flush(); _right.Flush();
        _dataSaveDeadline = null;
        var schedules = CaptureSchedules();
        var generation = ++_saveGeneration;
        var saved = _store.Save();
        _appliedSaveGeneration = generation;
        if (!saved)
        {
            SaveFailed(schedules, showFailureToast);
            return false;
        }
        _saveRetry.Succeeded();
        ArmSaveTimer();
        // Keep editor documents (and undo) for the few notes you swipe between; older ones go back to disk.
        Documents.Evict(KeepDocuments, [_left.Note, _right.Note]);
        return true;
    }

    /// <summary>Captures note deadlines and edit revisions covered by a save snapshot.</summary>
    private (Note Note, SaveTiming.State State, long Revision)[] CaptureSchedules() =>
        _saveSchedules.Select(pair => (pair.Key, pair.Value, pair.Key.SearchRevision)).ToArray();
    /// <summary>Backs off a failed snapshot while preserving schedules for subsequent edits.</summary>
    private void SaveFailed((Note Note, SaveTiming.State State, long Revision)[] schedules, bool warn)
    {
        foreach (var (note, state, revision) in schedules)
            if (note.SearchRevision == revision && _saveSchedules.TryGetValue(note, out var current) && current == state)
                _saveSchedules.Remove(note);
        _saveRetry.Failed(Environment.TickCount64, Settings.SaveDelayMs);
        ArmSaveTimer();
        if (warn && CanTouchPadUi && !_saveRetry.Warned)
        {
            Toast("Couldn't save · " + _store.LastError);
            _saveRetry.Warned = true;
        }
    }

}
