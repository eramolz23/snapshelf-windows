namespace SnapShelf;

/// <summary>
/// A pinned capture thumbnail: stays on top until dismissed. Drag the image
/// into any app to drop the PNG; buttons copy / OCR / share-link / dismiss.
/// </summary>
class ThumbnailForm : Form
{
    const int ThumbWidth = 240;
    const int MaxThumbHeight = 180;

    readonly string _path;
    readonly NotifyIcon _tray;
    Point _mouseDown;

    public ThumbnailForm(string path, NotifyIcon tray)
    {
        _path = path;
        _tray = tray;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = Color.FromArgb(30, 30, 34);
        Padding = new Padding(3);

        using var img = Image.FromFile(path);
        double scale = Math.Min((double)ThumbWidth / img.Width, (double)MaxThumbHeight / img.Height);
        var pic = new PictureBox
        {
            Image = new Bitmap(img, (int)(img.Width * scale), (int)(img.Height * scale)),
            SizeMode = PictureBoxSizeMode.AutoSize,
            Dock = DockStyle.Top,
            Cursor = Cursors.Hand,
        };
        pic.MouseDown += (_, e) => _mouseDown = e.Location;
        pic.MouseMove += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            if (Math.Abs(e.X - _mouseDown.X) < 6 && Math.Abs(e.Y - _mouseDown.Y) < 6) return;
            pic.DoDragDrop(new DataObject(DataFormats.FileDrop, new[] { _path }), DragDropEffects.Copy);
        };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            BackColor = Color.FromArgb(30, 30, 34),
            Margin = Padding.Empty,
        };
        buttons.Controls.Add(MakeButton("Copy", (_, _) => CopyImage()));
        buttons.Controls.Add(MakeButton("OCR", async (_, _) => await RunOcr()));
        buttons.Controls.Add(MakeButton("Link", async (_, _) => await ShareLink()));
        buttons.Controls.Add(MakeButton("✕", (_, _) => Close()));

        Controls.Add(pic);
        Controls.Add(buttons);
        ClientSize = new Size(pic.Image.Width + 6, pic.Image.Height + 34);
    }

    // Never steal focus from whatever the user is working in.
    protected override bool ShowWithoutActivation => true;

    Button MakeButton(string text, EventHandler onClick)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.Gainsboro,
            BackColor = Color.FromArgb(50, 50, 56),
            Margin = new Padding(2),
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += onClick;
        return b;
    }

    void CopyImage()
    {
        using var img = Image.FromFile(_path);
        Clipboard.SetImage(img);
        _tray.ShowBalloonTip(1500, "SnapShelf", "Copied to clipboard", ToolTipIcon.None);
    }

    async Task RunOcr()
    {
        string text = await Ocr.Recognize(_path);
        if (string.IsNullOrWhiteSpace(text))
        {
            _tray.ShowBalloonTip(2500, "SnapShelf", "No text found", ToolTipIcon.None);
            return;
        }
        Clipboard.SetText(text);
        _tray.ShowBalloonTip(2500, "SnapShelf", "Text copied to clipboard", ToolTipIcon.None);
    }

    async Task ShareLink()
    {
        try
        {
            string url = await Upload.ToLitterbox(_path);
            Clipboard.SetText(url);
            _tray.ShowBalloonTip(3000, "SnapShelf", "Share link copied (expires in 72h)", ToolTipIcon.None);
        }
        catch (Exception ex)
        {
            _tray.ShowBalloonTip(3000, "SnapShelf", $"Upload failed: {ex.Message}", ToolTipIcon.Error);
        }
    }
}
