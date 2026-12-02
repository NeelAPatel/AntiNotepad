// Capability checks for the save-failure prompt: lazy host, actions, Enter, Escape and deactivation.
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AntiNotepad.UI.Controls.Dialogs;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks save-prompt replacement, choice routing, Escape and deactivation.</summary>
    private static bool SaveFailureEnterChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var pad = fixture.Pad;
        var type = typeof(UI.PadWindow);
        var show = type.GetMethod("ShowSaveFailurePrompt", fields)!;
        var closeOnDeactivate = type.GetMethod("CloseSaveFailureDialog", fields)!;
        var keyHandler = type.GetMethod("OnWindowKeyDown", fields)!;
        var hostField = type.GetField("_saveFailureDialogHost", fields)!;
        var handleField = type.GetField("_saveFailureDialog", fields)!;
        var overlayOpen = (bool)type.GetProperty("_overlayOpen", fields)!.GetValue(pad)!;
        var hostWasLazy = hostField.GetValue(pad) is null && handleField.GetValue(pad) is null;
        var firstRetry = 0;
        var firstQuit = 0;
        var latestRetry = 0;
        var latestQuit = 0;

        void Show(string reason, Action retry, Action quit) => show.Invoke(pad, [reason, retry, quit]);
        DialogHandle Handle() => (DialogHandle)handleField.GetValue(pad)!;
        Panel Host() => (Panel)hostField.GetValue(pad)!;
        Grid Overlay() => (Grid)Host().Children.Single();
        (Button Primary, Button Secondary, string PrimaryName, string SecondaryName, string Title, string Body, string? Detail) Content()
        {
            var card = (Border)Overlay().Children[1];
            var content = (StackPanel)card.Child!;
            var title = (TextBlock)content.Children[0];
            var body = (TextBlock)content.Children[1];
            var detail = content.Children.Count == 4 ? ((TextBlock)content.Children[2]).Text : null;
            var buttons = (StackPanel)content.Children[^1];
            var primary = (Button)buttons.Children[^1];
            var secondary = (Button)buttons.Children[0];
            return (primary, secondary,
                Avalonia.Automation.AutomationProperties.GetName(primary) ?? "",
                Avalonia.Automation.AutomationProperties.GetName(secondary) ?? "",
                title.Text ?? "", body.Text ?? "", detail);
        }

        Show("first failure", () => firstRetry++, () => firstQuit++);
        var firstHandle = Handle();
        Show("latest failure", () => latestRetry++, () => latestQuit++);
        var refreshedHandle = Handle();
        var prompt = Content();
        var root = (Panel)((LayoutTransformControl)DataSafetyFixture.Get(pad, "_scaler")!).Child!;
        var refreshed = hostWasLazy && !overlayOpen && Host().Children.Count == 1
            && ReferenceEquals(Host().Parent, root) && ReferenceEquals(root.Children[^1], Host())
            && Host().ZIndex == int.MaxValue && firstHandle != refreshedHandle;
        var exactPrompt = prompt.Title == "Couldn't save your notes"
            && prompt.Body == "Your latest edits aren't on disk yet. Retry tries again. Quit anyway closes AntiNotepad, and those edits may be lost."
            && prompt.Detail == "Details: latest failure" && prompt.PrimaryName == "Retry" && prompt.SecondaryName == "Quit anyway";
        prompt.Primary.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var primaryPassed = !firstHandle.IsOpen && !refreshedHandle.IsOpen && Host().Children.Count == 0
            && firstRetry == 0 && firstQuit == 0 && latestRetry == 1 && latestQuit == 0;

        firstRetry = firstQuit = latestRetry = latestQuit = 0;
        Show("older failure", () => firstRetry++, () => firstQuit++);
        var olderHandle = Handle();
        Show("newer failure", () => latestRetry++, () => latestQuit++);
        var latestHandle = Handle();
        Content().Secondary.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var secondaryPassed = !olderHandle.IsOpen && !latestHandle.IsOpen && firstRetry == 0 && firstQuit == 0
            && latestRetry == 0 && latestQuit == 1;

        firstRetry = firstQuit = latestRetry = latestQuit = 0;
        Show("", () => latestRetry++, () => latestQuit++);
        var noReason = Content();
        var noReasonContent = (StackPanel)((Border)Overlay().Children[1]).Child!;
        var omittedDetail = noReason.Detail is null && noReasonContent.Children.Count == 3;
        Handle().Close(instant: true);

        Show("old Enter failure", () => firstRetry++, () => firstQuit++);
        var oldEnterHandle = Handle();
        Show("Enter failure", () => latestRetry++, () => latestQuit++);
        var enterHandle = Handle();
        var enterPrompt = Content();
        enterPrompt.Primary.Focus();
        var enter = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter, Source = enterPrompt.Primary };
        enterPrompt.Primary.RaiseEvent(enter);
        var enterPassed = !oldEnterHandle.IsOpen && !enterHandle.IsOpen && enter.Handled
            && firstRetry == 0 && firstQuit == 0 && latestRetry == 1 && latestQuit == 0;

        firstRetry = firstQuit = latestRetry = latestQuit = 0;
        Show("Escape failure", () => latestRetry++, () => latestQuit++);
        var escapeHandle = Handle();
        var escapeOverlay = Overlay();
        var noteCount = pad.Data.Stack.Count;
        var padShortcut = new KeyEventArgs { Key = Key.N, KeyModifiers = KeyModifiers.Control };
        keyHandler.Invoke(pad, [pad, padShortcut]);
        var padIgnoredKeys = !padShortcut.Handled && pad.Data.Stack.Count == noteCount && escapeHandle.IsOpen;
        var escape = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape };
        keyHandler.Invoke(pad, [pad, escape]);
        var padPassedEscape = !escape.Handled && escapeHandle.IsOpen;
        escapeOverlay.RaiseEvent(escape);
        var escapePassed = padIgnoredKeys && padPassedEscape;
        escapePassed &= escape.Handled && !escapeHandle.IsOpen && Host().Children.Count == 0
            && latestRetry == 0 && latestQuit == 0;

        Show("deactivation failure", () => latestRetry++, () => latestQuit++);
        var deactivatedHandle = Handle();
        closeOnDeactivate.Invoke(pad, null);
        var deactivated = !deactivatedHandle.IsOpen && handleField.GetValue(pad) is null && Host().Children.Count == 0
            && latestRetry == 0 && latestQuit == 0;

        var focusPassed = HiddenQuitFocusCheck(out var focusReport);
        var overlayFocusPassed = OverlayFocusCheck(out var overlayFocusReport);
        var passed = refreshed && exactPrompt && primaryPassed && secondaryPassed && omittedDetail && enterPassed && escapePassed && deactivated && focusPassed && overlayFocusPassed;
        report = passed ? "lazy host; latest dialog actions, optional detail, default Enter, Escape and deactivation" :
            $"refreshed={refreshed}; content={exactPrompt}; primary={primaryPassed}; secondary={secondaryPassed}; no detail={omittedDetail}; Enter={enterPassed}; Escape={escapePassed}; deactivated={deactivated}; {focusReport}; {overlayFocusReport}";
        return passed;
    }

    /// <summary>Checks that showing a failed-quit prompt keeps focus on Retry after queued focus work runs.</summary>
    private static bool HiddenQuitFocusCheck(out string report)
    {
        using var fixture = new DataSafetyFixture();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pad = fixture.Pad;
        var type = typeof(UI.PadWindow);
        var showResident = type.GetMethods(flags).Single(method => method.Name == "ShowResident" && method.GetParameters().Length == 2);
        var showFailure = type.GetMethod("ShowSaveFailurePrompt", flags)!;
        var hostField = type.GetField("_saveFailureDialogHost", flags)!;
        var handleField = type.GetField("_saveFailureDialog", flags)!;
        var editor = (Editor.PadView)DataSafetyFixture.Get(pad, "_active")!;

        try
        {
            showResident.Invoke(pad, [0L, "selftest"]);
            showFailure.Invoke(pad, ["selftest failure", (Action)(() => { }), (Action)(() => { })]);
            Dispatcher.UIThread.RunJobs();

            var host = (Panel)hostField.GetValue(pad)!;
            var overlay = (Grid)host.Children.Single();
            var card = (Border)overlay.Children[1];
            var content = (StackPanel)card.Child!;
            var buttons = (StackPanel)content.Children[^1];
            var retry = (Button)buttons.Children[^1];
            var focused = TopLevel.GetTopLevel(pad)?.FocusManager?.GetFocusedElement();
            var passed = ReferenceEquals(focused, retry) && !editor.IsKeyboardFocusWithin;
            report = passed ? "hidden-quit focus remains on Retry after dispatcher work" :
                $"hidden-quit focus expected Retry; focused Retry={ReferenceEquals(focused, retry)}; editor focused={editor.IsKeyboardFocusWithin}";
            return passed;
        }
        finally
        {
            if (handleField.GetValue(pad) is DialogHandle handle) handle.Close(instant: true);
            pad.Close();
        }
    }

    /// <summary>Checks that save prompts over search and help restore their prior focus target.</summary>
    private static bool OverlayFocusCheck(out string report)
    {
        using var fixture = new DataSafetyFixture();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pad = fixture.Pad;
        var type = typeof(UI.PadWindow);
        var showResident = type.GetMethods(flags).Single(method => method.Name == "ShowResident" && method.GetParameters().Length == 2);
        var showFailure = type.GetMethod("ShowSaveFailurePrompt", flags)!;
        var hostField = type.GetField("_saveFailureDialogHost", flags)!;
        var handleField = type.GetField("_saveFailureDialog", flags)!;

        Control? Focused() => TopLevel.GetTopLevel(pad)?.FocusManager?.GetFocusedElement() as Control;
        DialogHandle Handle() => (DialogHandle)handleField.GetValue(pad)!;
        Button RetryButton()
        {
            var host = (Panel)hostField.GetValue(pad)!;
            var overlay = (Grid)host.Children.Single();
            var card = (Border)overlay.Children[1];
            var content = (StackPanel)card.Child!;
            var buttons = (StackPanel)content.Children[^1];
            return (Button)buttons.Children[^1];
        }
        void ShowFailure() => showFailure.Invoke(pad, ["selftest failure", (Action)(() => { }), (Action)(() => { })]);

        try
        {
            showResident.Invoke(pad, [0L, "selftest"]);
            Dispatcher.UIThread.RunJobs();

            pad.OpenSearch("focus target");
            Dispatcher.UIThread.RunJobs();
            var search = (UI.SearchOverlay)DataSafetyFixture.Get(pad, "_overlay")!;
            var query = (TextBox)DataSafetyFixture.Get(search, "_query")!;
            var searchWasFocused = ReferenceEquals(Focused(), query);
            ShowFailure();
            Dispatcher.UIThread.RunJobs();
            var searchRetryFocused = ReferenceEquals(Focused(), RetryButton());
            Handle().Close(instant: true);
            var searchFocusReturned = ReferenceEquals(Focused(), query);

            pad.CloseOverlay();
            pad.OpenHelp();
            Dispatcher.UIThread.RunJobs();
            var helpTarget = Focused();
            ShowFailure();
            Dispatcher.UIThread.RunJobs();
            var helpRetryFocused = ReferenceEquals(Focused(), RetryButton());
            Handle().Close(instant: true);
            var helpFocusReturned = helpTarget is not null && ReferenceEquals(Focused(), helpTarget);

            var passed = searchWasFocused && searchRetryFocused && searchFocusReturned && helpRetryFocused && helpFocusReturned;
            report = passed ? "search and help overlays retain Retry focus and restore their prior target" :
                $"overlay focus: search before={searchWasFocused}; search Retry={searchRetryFocused}; search return={searchFocusReturned}; help target={helpTarget?.GetType().Name ?? "none"}; help Retry={helpRetryFocused}; help return={helpFocusReturned}";
            return passed;
        }
        finally
        {
            if (handleField.GetValue(pad) is DialogHandle handle) handle.Close(instant: true);
            pad.Close();
        }
    }
}
