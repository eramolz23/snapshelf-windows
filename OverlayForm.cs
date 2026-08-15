namespace SnapShelf;

/// <summary>
/// Freeze-frame area selector: shows the already-captured virtual screen full
/// size, dims it, and lets the user rubber-band a rectangle. Working on the
/// frozen bitmap keeps selection coordinates in image pixels — no live-DPI math.
/// </summary>
class OverlayForm : Form
{
    public Rectangle? Selection { get; private set; }

    readonly Bitmap _frozen;
    Point _start;
    Rectangle _rubber;
    bool _dragging;

    public OverlayForm(Bitmap frozen, Rectangle virtualBounds)
    {
        _frozen = frozen;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = virtualBounds;
        TopMost = true;
        ShowInTaskbar = false;
        Cursor = Cursors.Cross;
        KeyPreview = true;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); } };
        MouseDown += OnDown;
        MouseMove += OnMove;
        MouseUp += OnUp;
    }

    void OnDown(object? s, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        _dragging = true;
        _start = e.Location;
        _rubber = new Rectangle(e.Location, Size.Empty);
    }

    void OnMove(object? s, MouseEventArgs e)
    {
        if (!_dragging) return;
        _rubber = Rectangle.FromLTRB(
            Math.Min(_start.X, e.X), Math.Min(_start.Y, e.Y),
            Math.Max(_start.X, e.X), Math.Max(_start.Y, e.Y));
        Invalidate();
    }

    void OnUp(object? s, MouseEventArgs e)
    {
        if (!_dragging) return;
        _dragging = false;
        // Client coords == frozen-bitmap coords: the borderless form fills the
        // virtual screen and the bitmap is drawn at (0,0) unscaled.
        var sel = Rectangle.Intersect(_rubber, new Rectangle(Point.Empty, _frozen.Size));
        if (sel.Width > 3 && sel.Height > 3)
        {
            Selection = sel;
            DialogResult = DialogResult.OK;
        }
        else DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.DrawImageUnscaled(_frozen, 0, 0);
        using var dim = new SolidBrush(Color.FromArgb(96, 0, 0, 0));
        if (_rubber.IsEmpty)
        {
            g.FillRectangle(dim, ClientRectangle);
        }
        else
        {
            // Dim everything except the live selection, then outline it.
            var r = _rubber;
            g.FillRectangle(dim, 0, 0, Width, r.Top);
            g.FillRectangle(dim, 0, r.Bottom, Width, Height - r.Bottom);
            g.FillRectangle(dim, 0, r.Top, r.Left, r.Height);
            g.FillRectangle(dim, r.Right, r.Top, Width - r.Right, r.Height);
            using var pen = new Pen(Color.FromArgb(120, 190, 255), 2);
            g.DrawRectangle(pen, r);
        }
    }
}
