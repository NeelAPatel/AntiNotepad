// Transitions between pages in a shared host.
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Motion;

/// <summary>Replaces a page immediately and fades its arrival into place.</summary>
internal static class PageTransition
{
    public static void Show(Border host, Control next)
    {
        host.Child = next;
        var shift = new TranslateTransform(0, Anim.Reduced ? 0 : SettingsTokens.PageRise);
        next.RenderTransform = shift;
        next.Opacity = 0;
        Anim.Run(next, MotionTokens.Win11Fast, t => { next.Opacity = t; shift.Y = Anim.Reduced ? 0 : SettingsTokens.PageRise * (1 - t); },
            () => { next.Opacity = 1; shift.Y = 0; }, decorative: false, easing: MotionTokens.Win11Enter);
    }
}
