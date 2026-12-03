// Checks that every chrome icon button follows the chrome button box and keeps one gap between neighbors.
using AntiNotepad.UI.Controls.Buttons;
using System.Reflection;
using Avalonia.Controls;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using Avalonia.VisualTree;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Rebuilds a real pad's top row at 40 and at 32 and checks box, equal gaps and the Settings close button.</summary>
    private static void ChromeBoxChecks(PadWindow pad, List<string> failures)
    {
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var icons = (StackPanel)typeof(PadWindow).GetField("_icons", fields)!.GetValue(pad)!;
        var content = (Grid)typeof(PadWindow).GetField("_content", fields)!.GetValue(pad)!;
        var bars = (List<PadBar>)typeof(PadWindow).GetField("_bars", fields)!.GetValue(pad)!;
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
                var barRoot = bars[0].Root;
                var cornerGap = ButtonTokens.CornerGap;
                Expect(content.RowDefinitions[0].Height.Value == ChromeTokens.CornerRowHeight
                    && ChromeTokens.CornerRowHeight == size + 2 * cornerGap
                    && icons.VerticalAlignment == Avalonia.Layout.VerticalAlignment.Center
                    && icons.Margin.Right == cornerGap
                    && barRoot.HorizontalAlignment == Avalonia.Layout.HorizontalAlignment.Stretch
                    && barRoot.Margin.Left == cornerGap && barRoot.Margin.Bottom == cornerGap,
                    $"pad corner gaps at {size} px: row={content.RowDefinitions[0].Height.Value}, top box={size}, icons right/neighbor={icons.Margin.Right}/{icons.Spacing}, bar left/bottom={barRoot.Margin.Left}/{barRoot.Margin.Bottom}, expected={cornerGap}");
                var close = UiButton.Icon(Icons.Close, "Close (Esc)", Palette.All[0], () => { });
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
