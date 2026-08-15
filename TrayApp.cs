using System.Diagnostics;
using System.Drawing.Imaging;
using Microsoft.Win32;

namespace SnapShelf;

/// <summary>
/// The whole app lives in the tray: icon + menu, global hotkeys, capture
/// orchestration, thumbnail stack, and the 60-day capture cleanup.
/// </summary>
class TrayApp : ApplicationContext
{
    public static readonly string CapturesDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "SnapShelf");
    const int CleanupAgeDays = 60;
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunValue = "SnapShelf";

    readonly NotifyIcon _tray;
    readonly HotkeyWindow _hotkeys = new();
    readonly List<ThumbnailForm> _thumbnails = new();
    readonly System.Windows.Forms.Timer _cleanupTimer;
    bool _capturing;

    public TrayApp()
    {
        Directory.CreateDirectory(CapturesDir);

        var menu = new ContextMenuStrip();
        menu.Items.Add("Capture Area\tCtrl+Alt+2", null, (_, _) => CaptureArea());
        menu.Items.Add("Capture Full Screen\tCtrl+Alt+1", null, (_, _) => CaptureFull());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Open Captures Folder", null, (_, _) =>
            Process.Start(new ProcessStartInfo(CapturesDir) { UseShellExecute = true }));
        var loginItem = new ToolStripMenuItem("Start at Login") { CheckOnClick = true, Checked = IsStartAtLogin() };
        loginItem.CheckedChanged += (_, _) => SetStartAtLogin(loginItem.Checked);
        menu.Items.Add(loginItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Quit SnapShelf", null, (_, _) => ExitThread());

        _tray = new NotifyIcon
        {
            Icon = MakeIcon(),
            Text = "SnapShelf — Ctrl+Alt+2 area, Ctrl+Alt+1 full screen",
            ContextMenuStrip = menu,
            Visible = true,
        };

        _hotkeys.HotkeyPressed += id =>
        {
            if (id == HotkeyWindow.IdFullScreen) CaptureFull();
            else if (id == HotkeyWindow.IdArea) CaptureArea();
        };
        if (!_hotkeys.RegisterAll())
            _tray.ShowBalloonTip(4000, "SnapShelf",
                "A hotkey is taken by another app — use the tray menu to capture.", ToolTipIcon.Warning);

        CleanupOldCaptures();
        _cleanupTimer = new System.Windows.Forms.Timer { Interval = 24 * 60 * 60 * 1000 };
        _cleanupTimer.Tick += (_, _) => CleanupOldCaptures();
        _cleanupTimer.Start();
    }

    void CaptureFull()
    {
        if (_capturing) return;
        using var shot = Capture.VirtualScreen();
        Pin(Capture.Save(shot));
    }

    void CaptureArea()
    {
        if (_capturing) return;
        _capturing = true;
        try
        {
            var bounds = SystemInformation.VirtualScreen;
            using var frozen = Capture.VirtualScreen();
            using var overlay = new OverlayForm(frozen, bounds);
            if (overlay.ShowDialog() != DialogResult.OK || overlay.Selection is not Rectangle sel) return;
            using var cropped = frozen.Clone(sel, frozen.PixelFormat);
            Pin(Capture.Save(cropped));
        }
        finally { _capturing = false; }
    }

    void Pin(string path)
    {
        using (var img = Image.FromFile(path))
            Clipboard.SetImage(img); // auto-copy, like the Mac version

        var thumb = new ThumbnailForm(path, _tray);
        thumb.FormClosed += (_, _) => { _thumbnails.Remove(thumb); Restack(); };
        _thumbnails.Add(thumb);
        Restack();
        thumb.Show();
    }

    void Restack()
    {
        var wa = Screen.PrimaryScreen!.WorkingArea;
        int y = wa.Bottom - 16;
        foreach (var t in _thumbnails)
        {
            y -= t.Height;
            t.Location = new Point(wa.Left + 16, y);
            y -= 8;
        }
    }

    static void CleanupOldCaptures()
    {
        try
        {
            var cutoff = DateTime.Now.AddDays(-CleanupAgeDays);
            foreach (var f in Directory.EnumerateFiles(CapturesDir, "*.png"))
                if (File.GetLastWriteTime(f) < cutoff)
                    File.Delete(f);
        }
        catch { /* cleanup is best-effort */ }
    }

    static bool IsStartAtLogin()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(RunValue) != null;
    }

    static void SetStartAtLogin(bool on)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (on) key.SetValue(RunValue, $"\"{Application.ExecutablePath}\"");
        else key.DeleteValue(RunValue, throwOnMissingValue: false);
    }

    // Drawn at runtime so the repo needs no .ico asset.
    static Icon MakeIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var body = new SolidBrush(Color.FromArgb(36, 36, 40));
            g.FillRectangle(body, 3, 7, 26, 19);
            using var lens = new SolidBrush(Color.FromArgb(120, 190, 255));
            g.FillEllipse(lens, 10, 10, 12, 12);
            g.FillRectangle(body, 11, 4, 10, 4);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }

    protected override void ExitThreadCore()
    {
        foreach (var t in _thumbnails.ToArray()) t.Close();
        _hotkeys.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        base.ExitThreadCore();
    }
}
