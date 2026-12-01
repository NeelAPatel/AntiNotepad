// Checks that every chrome icon button follows the chrome button box and keeps one gap between neighbors.
using System.Reflection;
using Avalonia.Controls;
using AntiNotepad.Theme;
using AntiNotepad.UI;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Rebuilds a real pad's top row at 40 and at 32 and checks box, equal gaps and the Settings close button.</summary>
    private static void ChromeBoxChecks(PadWindow pad, List<string> failures)
    {
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var icons = (StackPanel)typeof(PadWindow).GetField("_icons", fields)!.GetValue(pad)!;
        var rebuild = typeof(PadWindow).GetMethod("RebuildChrome", fields)!;
        var box = ButtonTokens.Box;
        try
        {
            foreach (var size in new[] { ButtonTokens.LargeTarget, ButtonTokens.Target })
            {
                ButtonTokens.Box = size;
                rebuild.Invoke(pad, null);
                var buttons = icons.Children.OfType<Button>().ToList();
                Expect(buttons.Count == icons.Children.Count && buttons.Count >= 6
                    && buttons.All(b => b.Width == size && b.Height == size), $"top row icon buttons are all {size} px");
                Expect(icons.Spacing == ChromeTokens.IconSpacing, "top row uses one gap between buttons");
                var close = Kit.IconButton(Icons.Close, "Close (Esc)", Palette.All[0], () => { });
                Expect(close.Width == size && close.Height == size, $"default icon button (Settings close) is {size} px");
            }
        }
        finally
        {
            ButtonTokens.Box = box;
            rebuild.Invoke(pad, null);
        }
    }
}
