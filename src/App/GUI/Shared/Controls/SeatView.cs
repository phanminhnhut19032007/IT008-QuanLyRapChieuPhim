#nullable enable
using System.Drawing.Drawing2D;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Controls;

internal class SeatView : Panel
{
    private readonly Panel _canvas = new BufferedCanvas();
    private readonly List<Chair> _chairs = [];
    private readonly HashSet<CinemaSeatDTO> _selected = [];
    private int _rows, _columns, _pitch, _step, _left, _top;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal float ScreenWidth { get; private set; }
    internal float ScreenRise => ScreenWidth * .055f;
    private Font? _seatFont;
    private bool _arranging;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool MultiSelect { get; set; }

    internal event Action? SelectionChanged;
    internal IReadOnlyCollection<CinemaSeatDTO> Selected => _selected;

    internal SeatView()
    {
        MultiSelect = true;
        AutoScroll = true;
        Dock = DockStyle.Fill;
        _canvas.Paint += PaintTheater;
        Controls.Add(_canvas);
        Resize += (_, _) => Arrange();
        DpiChangedAfterParent += (_, _) => Arrange();
    }

    internal void Render(IReadOnlyList<CinemaSeatDTO> seats)
    {
        _selected.Clear();
        _canvas.SuspendLayout();
        foreach (var chair in _chairs) chair.Dispose();
        _chairs.Clear();
        _rows = _columns = 0;
        foreach (var seat in seats)
        {
            if (!CinemaSeatCode.TryGetPosition(seat.Name, out int row, out int col)) continue;
            _rows = Math.Max(_rows, row);
            _columns = Math.Max(_columns, col);
            var chair = new Chair(seat, row, col) { TabIndex = _chairs.Count, Enabled = !seat.Sold };
            chair.Click += (_, _) => SelectSeat(seat, MultiSelect || chair.ControlAtPress ||
                (ModifierKeys & Keys.Control) != 0);
            _chairs.Add(chair);
            _canvas.Controls.Add(chair);
        }
        _canvas.ResumeLayout(false);
        AutoScrollPosition = Point.Empty;
        Arrange();
        SelectionChanged?.Invoke();
    }

    internal void SelectSeat(CinemaSeatDTO seat, bool multiple)
    {
        if (seat.Sold) return;
        if (!multiple) _selected.Clear();
        if (!_selected.Add(seat)) _selected.Remove(seat);
        RefreshSelection();
    }

    protected void ExtendSelectionToRows()
    {
        var rows = _chairs.Where(c => _selected.Contains(c.Seat)).Select(c => c.Row).ToHashSet();
        foreach (var chair in _chairs)
            if (!chair.Seat.Sold && rows.Contains(chair.Row)) _selected.Add(chair.Seat);
        RefreshSelection();
    }

    internal void ClearSelection()
    {
        _selected.Clear();
        RefreshSelection();
    }

    private void RefreshSelection()
    {
        foreach (var chair in _chairs)
        {
            chair.Chosen = _selected.Contains(chair.Seat);
            chair.Invalidate();
        }
        SelectionChanged?.Invoke();
    }

    internal void RefreshTypes()
    {
        foreach (var chair in _chairs)
        {
            chair.AccessibleName = $"{chair.Seat.Name} · {chair.Seat.Type}";
            chair.Invalidate();
        }
    }

    private void Arrange()
    {
        if (_arranging || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
        _arranging = true;
        try
        {
            int Px(int value) => LogicalToDeviceUnits(value);
            int w = ClientSize.Width, h = ClientSize.Height;
            // Keep side aisles on large displays, but allow scrolling at the minimum seat size.
            int usableWidth = Math.Min(w - Px(62), (int)(w * .74));
            int maxGrid = Math.Max(_columns * Px(30), Math.Min(usableWidth, _columns * Px(104)));
            int screenSpace = Px(82) + (int)(maxGrid * .06);
            _pitch = Math.Clamp(Math.Min(usableWidth / Math.Max(1, _columns),
                (h - screenSpace - Px(16)) * 5 / (4 * Math.Max(1, _rows))), Px(30), Px(104));
            _step = _pitch * 4 / 5;
            int gridWidth = _columns * _pitch;
            _canvas.Size = new Size(Math.Max(Math.Max(w - 1, Px(230)), gridWidth + Px(62)),
                Math.Max(h - 1, screenSpace + _rows * _step + Px(14)));
            ScreenWidth = Math.Min(_canvas.Width - Px(50),
                Math.Max(Px(180), gridWidth + Math.Min(Px(40), gridWidth * .06f)));
            _left = (_canvas.Width - gridWidth) / 2;
            _top = (_canvas.Height - _rows * _step + Px(82) + (int)ScreenRise) / 2;
            int fontPixels = Math.Clamp(_pitch / 4, Px(11), Px(24));
            if (_seatFont?.Size != fontPixels)
            {
                var previous = _seatFont;
                _seatFont = new Font("Segoe UI", fontPixels, FontStyle.Bold, GraphicsUnit.Pixel);
                _canvas.Font = _seatFont;
                previous?.Dispose();
            }
            int gap = Math.Max(Px(3), _pitch / 10);
            foreach (var chair in _chairs)
                chair.SetBounds(_left + (chair.Column - 1) * _pitch + gap / 2, _top + (chair.Row - 1) * _step,
                    _pitch - gap, _step - gap);
            _canvas.Invalidate();
        }
        finally { _arranging = false; }
    }

    private void PaintTheater(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int w = _canvas.Width;
        if (w < 10 || _top < 10) return;
        const TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        float width = ScreenWidth;
        float left = (w - width) / 2, right = w - left;
        // At the midpoint a cubic Bézier reaches 3/4 of the control points' elevation.
        float y = _top - LogicalToDeviceUnits(48), bend = ScreenRise * 4 / 3;
        using var arc = new GraphicsPath();
        arc.AddBezier(left, y, left + width / 3, y - bend, right - width / 3, y - bend, right, y);
        using var beam = (GraphicsPath)arc.Clone();
        beam.AddLine(right + width * .05f, _top, left - width * .05f, _top);
        beam.CloseFigure();
        using var fade = new LinearGradientBrush(new PointF(0, y - bend), new PointF(0, _top + 2),
            Color.FromArgb(100, 210, 222, 255), Color.Transparent);
        g.FillPath(fade, beam);
        foreach (int thickness in new[] { 44, 36, 28 })
        {
            using var pen = new Pen(thickness == 28 ? Color.White : Color.FromArgb(24, 220, 230, 255),
                LogicalToDeviceUnits(thickness)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawPath(pen, arc);
        }
        TextRenderer.DrawText(g, "MÀN HÌNH  •  SCREEN", Font,
            new Rectangle(0, (int)(y - bend * .75f) - Font.Height / 2, w, Font.Height + 2), Color.Black, center);
        if (_rows == 0)
            TextRenderer.DrawText(g, "Chưa có sơ đồ ghế", Font, _canvas.ClientRectangle, Color.WhiteSmoke, center);
        for (int i = 0; i < _rows; i++)
        {
            int offset = LogicalToDeviceUnits(28);
            foreach (int x in new[] { _left - offset, _left + _columns * _pitch })
                TextRenderer.DrawText(g, ((char)('A' + i)).ToString(), _seatFont,
                    new Rectangle(x, _top + i * _step, offset, _step), Color.WhiteSmoke, center);
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _seatFont?.Dispose();
    }

    private sealed class BufferedCanvas : Panel
    {
        internal BufferedCanvas() => DoubleBuffered = true;
    }

    private sealed class Chair : Button
    {
        internal CinemaSeatDTO Seat { get; }
        internal int Row { get; }
        internal int Column { get; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal bool Chosen { get; set; }
        internal bool ControlAtPress => _controlAtPress;
        private bool _controlAtPress;

        protected override void WndProc(ref Message m)
        {
            // WinForms raises Click on release. Keep the modifier from the original press.
            const int WM_LBUTTONDOWN = 0x0201, WM_LBUTTONUP = 0x0202, WM_LBUTTONDBLCLK = 0x0203;
            const int MK_CONTROL = 0x0008;
            if (m.Msg is WM_LBUTTONDOWN or WM_LBUTTONDBLCLK)
                _controlAtPress = (m.WParam.ToInt64() & MK_CONTROL) != 0 || (ModifierKeys & Keys.Control) != 0;
            base.WndProc(ref m);
            if (m.Msg == WM_LBUTTONUP) _controlAtPress = false;
        }

        internal Chair(CinemaSeatDTO seat, int row, int column)
        {
            Seat = seat;
            Row = row;
            Column = column;
            AccessibleName = $"{seat.Name} · {seat.Type}" + (seat.Sold ? " · Đã bán" : $" · {seat.Price:N0} đ");
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int d = Math.Max(2, Width / 10);
            Color ink = Seat.Sold ? Color.FromArgb(115, 75, 94) : Chosen ? Color.FromArgb(86, 227, 178) :
                Seat.Type == "VIP" ? Color.FromArgb(255, 192, 45) : Color.FromArgb(221, 229, 241);
            if (Enabled && ClientRectangle.Contains(PointToClient(MousePosition))) ink = ControlPaint.Light(ink);
            using var fill = new SolidBrush(ink);
            using var arms = new Pen(ink, d) { StartCap = LineCap.Round, EndCap = LineCap.Round,
                LineJoin = LineJoin.Round };
            g.DrawLines(arms, new Point[] { new(d, Height / 3), new(d, Height - d),
                new(Width - d, Height - d), new(Width - d, Height / 3) });
            var cushion = new Rectangle(2 * d, 1, Width - 4 * d, Height - 3 * d);
            g.FillRoundedRectangle(fill, cushion, new Size(d, d));
            TextRenderer.DrawText(g, Seat.Sold ? "×" : Column.ToString(), Font, cushion, Seat.Sold ? Color.White : Color.FromArgb(14, 20, 35),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, ClientRectangle);
        }
    }
}
