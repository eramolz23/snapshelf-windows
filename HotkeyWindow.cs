using System.Runtime.InteropServices;

namespace SnapShelf;

/// <summary>
/// Hidden message-only window that owns the global hotkeys.
/// Ctrl+Alt+1 = full screen, Ctrl+Alt+2 = area (mirrors the Mac ⌃⌘1/⌃⌘2).
/// </summary>
class HotkeyWindow : NativeWindow, IDisposable
{
    public const int IdFullScreen = 1;
    public const int IdArea = 2;

    const int WmHotkey = 0x0312;
    const uint ModAlt = 0x0001, ModControl = 0x0002, ModNoRepeat = 0x4000;
    const uint Vk1 = 0x31, Vk2 = 0x32;

    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public event Action<int>? HotkeyPressed;

    public HotkeyWindow() => CreateHandle(new CreateParams());

    public bool RegisterAll()
    {
        bool ok = RegisterHotKey(Handle, IdFullScreen, ModControl | ModAlt | ModNoRepeat, Vk1);
        ok &= RegisterHotKey(Handle, IdArea, ModControl | ModAlt | ModNoRepeat, Vk2);
        return ok;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey)
            HotkeyPressed?.Invoke(m.WParam.ToInt32());
        base.WndProc(ref m);
    }

    public void Dispose()
    {
        UnregisterHotKey(Handle, IdFullScreen);
        UnregisterHotKey(Handle, IdArea);
        DestroyHandle();
    }
}
