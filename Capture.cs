using System.Drawing.Imaging;

namespace SnapShelf;

static class Capture
{
    /// <summary>Grab every monitor as one bitmap (virtual-screen coordinates).</summary>
    public static Bitmap VirtualScreen()
    {
        var b = SystemInformation.VirtualScreen;
        var bmp = new Bitmap(b.Width, b.Height, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.CopyFromScreen(b.Left, b.Top, 0, 0, bmp.Size);
        return bmp;
    }

    /// <summary>Save a capture into the SnapShelf folder and return its path.</summary>
    public static string Save(Bitmap bmp)
    {
        Directory.CreateDirectory(TrayApp.CapturesDir);
        // ':' is illegal in Windows filenames, so the time uses dots.
        string name = $"SnapShelf {DateTime.Now:yyyy-MM-dd 'at' HH.mm.ss}.png";
        string path = Path.Combine(TrayApp.CapturesDir, name);
        for (int i = 2; File.Exists(path); i++)
            path = Path.Combine(TrayApp.CapturesDir,
                $"SnapShelf {DateTime.Now:yyyy-MM-dd 'at' HH.mm.ss} {i}.png");
        bmp.Save(path, ImageFormat.Png);
        return path;
    }
}
