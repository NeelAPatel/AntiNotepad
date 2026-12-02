// Window transparency preferences for application windows.
using Avalonia.Controls;

namespace AntiNotepad.UI;

/// <summary>Maps material settings to preferred window transparency levels.</summary>
internal static class WindowMaterial
{
    /// <summary>The window material as a transparency request, best first.</summary>
    public static WindowTransparencyLevel[] Levels(string material) => material switch
    {
        "acrylic" => [WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        "mica" => [WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        _ => [WindowTransparencyLevel.None]
    };

}
