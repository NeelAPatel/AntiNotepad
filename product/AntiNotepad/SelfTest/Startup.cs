// Checks startup ordering and hover exit motion.
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks that the UI dispatcher is first accessed after platform setup.</summary>
    private static bool DispatcherAfterSetupChecks(out string report)
    {
        var root = FindControlSourceRoot();
        if (root is null) { report = "product source root not found"; return false; }
        var source = File.ReadAllText(Path.Combine(root, "product", "AntiNotepad", "Program.cs"));
        var main = source.IndexOf("public static int Main(", StringComparison.Ordinal);
        var run = source.IndexOf("private static int RunApplication(", StringComparison.Ordinal);
        var builder = source.IndexOf("AppBuilder.Configure<", StringComparison.Ordinal);
        var start = source.IndexOf("StartWithClassicDesktopLifetime(", StringComparison.Ordinal);
        var order = main >= 0 && run > main && builder > run && start > builder;
        var early = order && Regex.IsMatch(source[main..builder], @"\bDispatcher\s*\.");
        var hook = order && Regex.IsMatch(source[builder..start], @"\.AfterSetup\s*\(\s*_\s*=>\s*(?:\{\s*)?Dispatcher\s*\.\s*UIThread\s*\.\s*UnhandledException\s*\+=\s*\([^)]*\)\s*=>\s*\{\s*log\s*\.\s*LogCrash\s*\(\s*e\s*\.\s*Exception\s*\)\s*;\s*\}", RegexOptions.Singleline);
        report = $"early Dispatcher reference={early}; AfterSetup crash hook={hook}; startup order={order}";
        return order && !early && hook;
    }

    /// <summary>Checks button exit frames and list and menu transition durations.</summary>
    private static bool HoverExitFadeChecks(out string report)
    {
        var root = FindControlSourceRoot();
        if (root is null) { report = "product source root not found"; return false; }
        var oldReduced = Anim.Reduced;
        var oldDriver = Anim.FrameDriverForTesting;
        try
        {
            Anim.Reduced = false;
            Action<double>? frame = null;
            Anim.FrameDriverForTesting = callback => frame = callback;
            var button = UiButton.Plain(new TextBlock(), Palette.Get("ink", true));
            var fill = (SolidColorBrush)((Border)button.Content!).Background!;
            var rest = fill.Color.A;
            void Raise(RoutedEvent routedEvent)
            {
                var args = (PointerEventArgs)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                args.RoutedEvent = routedEvent;
                button.RaiseEvent(args);
            }
            Raise(InputElement.PointerEnteredEvent);
            frame?.Invoke(1);
            var hover = fill.Color.A;
            frame = null;
            Raise(InputElement.PointerExitedEvent);
            var exit = frame;
            exit?.Invoke(.5);
            var half = fill.Color.A;
            exit?.Invoke(.9);
            var late = fill.Color.A;
            exit?.Invoke(1);
            var end = fill.Color.A;
            var controls = Path.Combine(root, "product", "AntiNotepad", "UI", "Controls");
            bool HasTransition(string path, string property) => Regex.IsMatch(File.ReadAllText(Path.Combine(controls, path)),
                @"new\s+BrushTransition\s*\{\s*Property\s*=\s*" + Regex.Escape(property)
                + @"\s*,\s*Duration\s*=\s*TimeSpan\.FromMilliseconds\(MotionTokens\.HoverWash\)");
            var list = HasTransition(Path.Combine("Lists", "RowHighlight.cs"), "Border.BackgroundProperty");
            var menu = HasTransition(Path.Combine("Menus", "MenuSkin.cs"), "Border.BackgroundProperty");
            var passed = exit is not null && rest < half && half < hover && rest < late && late < hover && end == rest && list && menu;
            report = $"alpha rest={rest}, hover={hover}, half={half}, late={late}, end={end}; list={list}; menu={menu}";
            return passed;
        }
        finally { Anim.Reduced = oldReduced; Anim.FrameDriverForTesting = oldDriver; }
    }
}
