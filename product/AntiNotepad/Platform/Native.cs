using System.Diagnostics;
using System.Runtime.InteropServices;
using AntiNotepad;
using Avalonia.Controls;
using Microsoft.Win32;

namespace AntiNotepad.Platform;

/// <summary>Shows a startup refusal before the desktop framework is initialized.</summary>
internal static class StartupMessage
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(IntPtr owner, string text, string caption, uint type);

    internal static void Show(string message) => MessageBox(IntPtr.Zero, message, AppInfo.Name, 0x10);
}

/// <summary>Creates a disposable junction for filesystem capability checks.</summary>
internal static class TestJunction
{
    internal static void Create(string link, string target)
    {
        var command = new ProcessStartInfo("cmd.exe") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        command.ArgumentList.Add("/c");
        command.ArgumentList.Add("mklink");
        command.ArgumentList.Add("/J");
        command.ArgumentList.Add(link);
        command.ArgumentList.Add(target);
        using var process = Process.Start(command) ?? throw new IOException("Could not start junction creation.");
        process.WaitForExit();
        if (process.ExitCode != 0) throw new IOException("Junction creation failed: " + process.StandardError.ReadToEnd());
    }
}

/// <summary>Small Win32 helpers: clipboard listener, attention cues, run-at-login.</summary>
internal static partial class DesktopPlatform
{
    private static class Native
    {
    private const uint WmClipboardUpdate = 0x031D;
    private const uint DwmwaWindowCornerPreference = 33;
    private const uint DwmwaBorderColor = 34;
    private const uint DwmwcpDonotround = 1;
    private const uint DwmwaColorNone = 0xFFFFFFFE;

    /// <summary>Raises <paramref name="changed"/> on every clipboard update while the window handle lives.</summary>
    internal static IDisposable ListenClipboard(Window window, Action changed)
    {
        var hwnd = window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (hwnd == IntPtr.Zero) return new Disposer(() => { });
        Win32Properties.CustomWndProcHookCallback hook = (IntPtr h, uint msg, IntPtr w, IntPtr l, ref bool handled) =>
        {
            if (msg == WmClipboardUpdate) changed();
            return IntPtr.Zero;
        };
        Win32Properties.AddWndProcHookCallback(window, hook);
        AddClipboardFormatListener(hwnd);
        return new Disposer(() => { RemoveClipboardFormatListener(hwnd); Win32Properties.RemoveWndProcHookCallback(window, hook); });
    }

    internal static Avalonia.PixelPoint CursorPosition() => GetCursorPos(out var p) ? new Avalonia.PixelPoint(p.X, p.Y) : default;

    /// <summary>True when the clipboard owner asked monitors/history to skip this content (password managers do).</summary>
    internal static bool ClipboardIsPrivate()
    {
        try
        {
            if (IsClipboardFormatAvailable(RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing"))) return true;
            if (IsClipboardFormatAvailable(RegisterClipboardFormat("Clipboard Viewer Ignore"))) return true;
            var history = RegisterClipboardFormat("CanIncludeInClipboardHistory");
            if (!IsClipboardFormatAvailable(history) || !OpenClipboard(IntPtr.Zero)) return false;
            try
            {
                var handle = GetClipboardData(history);
                var ptr = handle == IntPtr.Zero ? IntPtr.Zero : GlobalLock(handle);
                if (ptr == IntPtr.Zero) return true;
                try { return Marshal.ReadInt32(ptr) == 0; } finally { GlobalUnlock(handle); }
            }
            finally { CloseClipboard(); }
        }
        catch { return true; }
    }

    /// <summary>Hands this process's unused pages back to Windows (they fault back in on demand).</summary>
    internal static void TrimWorkingSet()
    {
        try { using var self = Process.GetCurrentProcess(); SetProcessWorkingSetSize(self.Handle, -1, -1); } catch { }
    }

    internal static void Chime() { try { MessageBeep(0x40); } catch { } }

    /// <summary>Removes Windows 11's automatic popup rounding and border from a transparent popup host.</summary>
    internal static void ConfigurePopupWindow(TopLevel popup)
    {
        var hwnd = popup.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (hwnd == IntPtr.Zero) return;
        try
        {
            SetDwmWindowAttribute(hwnd, DwmwaWindowCornerPreference, DwmwcpDonotround);
            SetDwmWindowAttribute(hwnd, DwmwaBorderColor, DwmwaColorNone);
        }
        catch
        {
            // DWM attributes are cosmetic; unsupported or unavailable DWM must not affect the menu.
        }
    }

    internal static void Flash(Window window)
    {
        var hwnd = window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (hwnd == IntPtr.Zero) return;
        var info = new FlashInfo { Size = (uint)Marshal.SizeOf<FlashInfo>(), Hwnd = hwnd, Flags = 3 | 0xC, Count = 3 };
        FlashWindowEx(ref info);
    }

    internal static void OpenUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")) return;
        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }

    internal static void OpenFolder(string path)
    {
        var start = new ProcessStartInfo("explorer.exe") { UseShellExecute = true };
        start.ArgumentList.Add(path);
        Process.Start(start);
    }

    internal static void StartScreenSnip()
    {
        try { Process.Start(new ProcessStartInfo("ms-screenclip:") { UseShellExecute = true }); } catch { }
    }

    private sealed class Disposer(Action dispose) : IDisposable
    {
        private Action? _dispose = dispose;
        public void Dispose() { _dispose?.Invoke(); _dispose = null; }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FlashInfo { public uint Size; public IntPtr Hwnd; public uint Flags; public uint Count; public uint Timeout; }
    [StructLayout(LayoutKind.Sequential)] private struct NativePoint { public int X, Y; }
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out NativePoint point);
    [DllImport("user32.dll")] private static extern bool AddClipboardFormatListener(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool MessageBeep(uint type);
    [DllImport("kernel32.dll")] private static extern bool SetProcessWorkingSetSize(IntPtr process, nint min, nint max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern uint RegisterClipboardFormat(string name);
    [DllImport("user32.dll")] private static extern bool IsClipboardFormatAvailable(uint format);
    [DllImport("user32.dll")] private static extern bool OpenClipboard(IntPtr owner);
    [DllImport("user32.dll")] private static extern bool CloseClipboard();
    [DllImport("user32.dll")] private static extern IntPtr GetClipboardData(uint format);
    [DllImport("kernel32.dll")] private static extern IntPtr GlobalLock(IntPtr handle);
    [DllImport("kernel32.dll")] private static extern bool GlobalUnlock(IntPtr handle);
    [DllImport("user32.dll")] private static extern bool FlashWindowEx(ref FlashInfo info);
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, uint attribute, ref uint value, int valueSize);

    private static void SetDwmWindowAttribute(IntPtr hwnd, uint attribute, uint value) =>
        _ = DwmSetWindowAttribute(hwnd, attribute, ref value, sizeof(uint));
    }
}

/// <summary>HKCU Run entry for this product.</summary>
internal static class Startup
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    // Settings always target the canonical installation, even when opened in the dev copy.
    private static string Command => "\"" + Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs", AppInfo.Name, $"{AppInfo.Name}.exe") + "\" --hidden";

    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(AppInfo.RunValueName) is string value && string.Equals(value, Command, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled) key.SetValue(AppInfo.RunValueName, Command);
        else if (key.GetValue(AppInfo.RunValueName) is not null) key.DeleteValue(AppInfo.RunValueName);
    }
}
