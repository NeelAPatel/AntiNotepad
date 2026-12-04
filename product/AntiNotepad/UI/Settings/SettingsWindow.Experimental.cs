// The Experimental Settings page: switches for look changes still being judged, applied live.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;

namespace AntiNotepad.UI.Settings;

internal sealed partial class SettingsWindow
{
    /// <summary>Copies the experimental settings into the runtime switches that controls and chrome read when they are built.</summary>
    internal static void ApplyExperimental(Model.Settings settings)
    {
        ControlContrast.Strict = settings.ControlColors == "strict";
        ButtonTokens.Box = settings.ChromeButtonSize == "40" ? ButtonTokens.LargeTarget : ButtonTokens.Target;
    }

}
