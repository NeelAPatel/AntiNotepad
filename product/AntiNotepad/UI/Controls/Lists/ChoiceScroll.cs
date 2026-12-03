// Animates the wheel offset in the stock choice popup.
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Moves a choice popup's scroll target with the Control Lab wheel motion.</summary>
internal static class ChoiceScroll
{
    private sealed class State { public double Target; public Anim.Handle? Run; }
    private static readonly ConditionalWeakTable<ScrollViewer, State> States = new();
    private static readonly ConditionalWeakTable<Control, object> Wired = new();

    /// <summary>Wires the field and its detached ComboBox popup to smooth wheel scrolling.</summary>
    public static void Attach(Control host)
    {
        Wire(host);
        if (host is not ComboBox combo) return;
        combo.DropDownOpened += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            var popupChild = combo.GetVisualDescendants().OfType<Popup>().FirstOrDefault()?.Child;
            if (popupChild is not null) Wire(popupChild);
        }, Avalonia.Threading.DispatcherPriority.Loaded);
    }

    /// <summary>Uses the Control Lab target and easing while preserving native ScrollViewer behavior.</summary>
    private static void Wire(Control control)
    {
        if (Wired.TryGetValue(control, out _)) return;
        Wired.Add(control, new object());
        control.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
        {
            var scroll = (e.Source as Visual)?.FindAncestorOfType<ScrollViewer>(true);
            if (scroll is null) return;
            var maximum = Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height);
            if (maximum <= 0) return;
            e.Handled = true;
            var state = States.GetValue(scroll, static _ => new State());
            if (state.Run is null) state.Target = scroll.Offset.Y;
            state.Target = Math.Clamp(state.Target - e.Delta.Y * ListTokens.WheelStep, 0, maximum);
            if (Anim.Reduced)
            {
                scroll.Offset = new Vector(scroll.Offset.X, state.Target);
                return;
            }
            state.Run?.Cancel();
            var from = scroll.Offset.Y;
            var to = state.Target;
            state.Run = Anim.Run(scroll, MotionTokens.Win11Fast, t =>
                scroll.Offset = new Vector(scroll.Offset.X, from + (to - from) * t),
                () => { scroll.Offset = new Vector(scroll.Offset.X, to); state.Run = null; },
                easing: MotionTokens.Win11Enter);
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
    }
}
