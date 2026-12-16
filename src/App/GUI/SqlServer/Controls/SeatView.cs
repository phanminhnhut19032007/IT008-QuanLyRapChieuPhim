using System.Drawing.Drawing2D;
using Cinema.DTO.SqlServer;

using Cinema.GUI.Forms.SqlServer;

namespace Cinema.GUI.Controls;

internal sealed class SeatView : Panel
{
    private readonly Panel _canvas = new() { TabStop = false };
    private readonly Label _empty = CinemaTheme.MutedLabel("Phòng chưa có ghế.");
    private SeatRow[] _rows = [];
    private int _columns;
    private bool _arranging;

    internal SeatView()
    {
        AutoScroll = true;
        BackColor = CinemaTheme.Surface;
        TabStop = false;
        AccessibleName = "Sơ đồ ghế";
        _canvas.Paint += DrawScreen;
        Controls.Add(_canvas);
    }

    internal void Render(IEnumerable<CinemaSeatDTO> seats, Action<SeatButton, CinemaSeatDTO>? configure = null)
    {
        SuspendLayout();
        _canvas.SuspendLayout();
        try
        {
            AutoScrollPosition = Point.Empty;
            _canvas.Controls.Remove(_empty);
            while (_canvas.Controls.Count > 0)
                _canvas.Controls[0].Dispose();

            _rows = seats.GroupBy(seat => new string(seat.Name.TakeWhile(char.IsLetter).ToArray()),
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => CreateRow(group.Key.ToUpperInvariant(), group.ToArray(), configure))
                .ToArray();
            _columns = _rows.SelectMany(row => row.Seats).Select(seat => seat.Column).DefaultIfEmpty(0).Max();
            if (_rows.Length == 0)
                _canvas.Controls.Add(_empty);
            Arrange();
        }
        finally
        {
            _canvas.ResumeLayout(performLayout: true);
            ResumeLayout(performLayout: true);
        }
    }

    private SeatRow CreateRow(string name, CinemaSeatDTO[] seats, Action<SeatButton, CinemaSeatDTO>? configure)
    {
        var left = CinemaTheme.MutedLabel(name);
        var right = CinemaTheme.MutedLabel(name);
        foreach (var label in new[] { left, right })
        {
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.AutoEllipsis = true;
            _canvas.Controls.Add(label);
        }

        var entries = new SeatCell[seats.Length];
        var positions = new HashSet<int>();
        bool hasColumns = seats.All(seat => CinemaSeatCode.TryGetPosition(seat.Name, out _, out int col)
            && positions.Add(col));
        for (int i = 0; i < seats.Length; i++)
        {
            var seat = seats[i];
            CinemaSeatCode.TryGetPosition(seat.Name, out _, out int col);
            var button = new SeatButton(seat) { TabIndex = _canvas.Controls.Count };
            configure?.Invoke(button, seat);
            _canvas.Controls.Add(button);
            entries[i] = new SeatCell(hasColumns ? col : i + 1, button);
        }

        return new SeatRow(left, right, entries);
    }

    protected override void OnResize(EventArgs eventArgs)
    {
        base.OnResize(eventArgs);
        Arrange();
    }

    protected override void OnDpiChangedAfterParent(EventArgs eventArgs)
    {
        base.OnDpiChangedAfterParent(eventArgs);
        Arrange();
    }

    private int ScalePixels(int pixels) => (int)Math.Round(pixels * DeviceDpi / 96d);

    private void Arrange()
    {
        if (_arranging || _canvas?.Parent != this)
            return;

        _arranging = true;
        try
        {
            int padding = ScalePixels(10);
            int rowLabel = ScalePixels(21);
            int pitch = ScalePixels(34);
            int gap = ScalePixels(5);
            int aisle = _columns > 1 ? ScalePixels(26) : 0;
            int columns = Math.Max(1, _columns);
            int split = (columns + 1) / 2;
            int contentHeight = ScalePixels(82) + pitch * Math.Max(1, _rows.Length);
            int edge = padding + rowLabel;
            int gaps = (columns - 1) * gap + aisle;
            int minimumWidth = Math.Max(ScalePixels(300), 2 * edge + gaps + columns * ScalePixels(40));
            bool needsHorizontal = minimumWidth > Width;
            int availableHeight = Height - (needsHorizontal ? SystemInformation.HorizontalScrollBarHeight : 0);
            int scrollWidth = contentHeight > availableHeight ? SystemInformation.VerticalScrollBarWidth : 0;
            int width = Math.Max(minimumWidth, Width - scrollWidth);
            int cellWidth = Math.Clamp((width - 2 * edge - gaps) / columns, ScalePixels(40), ScalePixels(68));
            int mapWidth = columns * cellWidth + gaps;
            int start = (width - mapWidth) / 2;

            AutoScrollMinSize = new Size(minimumWidth, contentHeight);
            // Keep the scroll origin when a resize adds or removes a scrollbar.
            _canvas.Bounds = new Rectangle(AutoScrollPosition, new Size(width, contentHeight));
            _empty.Location = new Point(Math.Max(padding, (width - _empty.PreferredWidth) / 2), ScalePixels(80));
            for (int i = 0; i < _rows.Length; i++)
            {
                var row = _rows[i];
                int y = ScalePixels(72) + i * pitch;
                int height = pitch - gap;
                row.Left.SetBounds(start - rowLabel, y, rowLabel, height);
                row.Right.SetBounds(start + mapWidth, y, rowLabel, height);
                foreach (var seat in row.Seats)
                {
                    int x = start + (seat.Column - 1) * (cellWidth + gap);
                    if (seat.Column > split)
                        x += aisle;
                    seat.Button.SetBounds(x, y, cellWidth, height);
                }
            }
            _canvas.Invalidate();
        }
        finally
        {
            _arranging = false;
        }
    }

    private void DrawScreen(object? sender, PaintEventArgs e)
    {
        int width = _canvas.ClientSize.Width;
        float inset = Math.Max(ScalePixels(23), width * .055f);
        float endY = ScalePixels(40);
        float controlY = ScalePixels(6);
        var left = new PointF(inset, endY);
        var right = new PointF(width - inset, endY);
        var leftControl = new PointF(width * .35f, controlY);
        var rightControl = new PointF(width * .65f, controlY);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var glow = new Pen(Color.FromArgb(84, CinemaTheme.Accent), ScalePixels(7))
        { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var edge = new Pen(CinemaTheme.Accent, ScalePixels(3))
        { StartCap = LineCap.Round, EndCap = LineCap.Round };
        e.Graphics.DrawBezier(glow, left, leftControl, rightControl, right);
        e.Graphics.DrawBezier(edge, left, leftControl, rightControl, right);
        TextRenderer.DrawText(e.Graphics, "MÀN HÌNH CHIẾU", Font,
            new Rectangle(0, ScalePixels(45), width, ScalePixels(21)), CinemaTheme.Accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private sealed record SeatCell(int Column, SeatButton Button);
    private sealed record SeatRow(Label Left, Label Right, SeatCell[] Seats);
}

internal sealed class SeatButton : Button
{
    private static readonly Font SeatFont = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly CinemaSeatDTO _seat;
    private readonly string _code;
    private bool _selected;

    internal SeatButton(CinemaSeatDTO seat)
    {
        _seat = seat;
        _code = CinemaSeatCode.Display(seat.Name);
        FlatStyle = FlatStyle.Flat;
        UseVisualStyleBackColor = false;
        UseMnemonic = false;
        FlatAppearance.BorderSize = 0;
        UpdateSelection(false, booking: false);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    internal void UpdateSelection(bool selected, bool booking)
    {
        _selected = selected;
        string status = _seat.Sold ? "Đã bán" : selected ? "Đang chọn" : "Trống";
        Text = _code + (_seat.Sold ? " ×" : selected ? " ✓" : "");
        AccessibleName = booking
            ? $"Ghế {_code}, {_seat.Type}, {status}, giá {CinemaControls.Money(_seat.Price)}"
            : $"Ghế {_code}, {_seat.Type}, phụ thu {CinemaControls.Money(_seat.Surcharge)}";
        Enabled = !_seat.Sold;
        TabStop = booking && !_seat.Sold;
        Cursor = TabStop ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? CinemaTheme.Surface);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Color color = _seat.Sold ? CinemaTheme.Sold : _selected ? CinemaTheme.Accent
            : _seat.Type == "VIP" ? CinemaTheme.Vip : CinemaTheme.Free;
        Color ink = _seat.Sold ? CinemaTheme.Text : Color.FromArgb(23, 34, 54);
        using var background = new SolidBrush(color);
        using var outline = new GraphicsPath();
        float r = 6 * DeviceDpi / 96f;
        float right = ClientSize.Width - 1;
        float bottom = ClientSize.Height - 1;
        if (right < r || bottom < r)
            return;
        outline.AddArc(0, 0, r, r, 180, 90);
        outline.AddArc(right - r, 0, r, r, 270, 90);
        outline.AddArc(right - r, bottom - r, r, r, 0, 90);
        outline.AddArc(0, bottom - r, r, r, 90, 90);
        outline.CloseFigure();
        e.Graphics.FillPath(background, outline);
        if (_seat.Type == "VIP" && !_seat.Sold && !_selected)
        {
            using var vip = new Pen(Color.FromArgb(153, 118, 214), DeviceDpi / 96f);
            e.Graphics.DrawLine(vip, r, bottom - 2, right - r, bottom - 2);
        }
        TextRenderer.DrawText(e.Graphics, Text, SeatFont, ClientRectangle, ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine
            | TextFormatFlags.NoPadding);
        if (Focused)
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -3, -3), ink, color);
    }
}
