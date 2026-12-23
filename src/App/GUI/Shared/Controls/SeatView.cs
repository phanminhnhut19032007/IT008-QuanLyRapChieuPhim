#nullable enable
using Cinema.GUI.Forms.SqlServer;
using System.Drawing.Drawing2D;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Controls;

internal class SeatView : Panel
{
    private readonly Panel _canvas = new BufferedCanvas();
    private readonly List<Chair> _chairs = [];
    // Mỗi nút giữ đúng đối tượng ghế đã đưa vào sơ đồ. HashSet giúp chọn cả hàng mà không đếm lặp ghế đã chọn.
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
        BackColor = CinemaTheme.Background;
        MultiSelect = true;
        Dock = DockStyle.Fill;
        _canvas.Paint += PaintTheater;
        Controls.Add(_canvas);
        Resize += (_, _) => Arrange();
        DpiChangedAfterParent += (_, _) => Arrange();
    }

    private readonly ToolTip _tip = new();
    private readonly Dictionary<CinemaSeatDTO, CinemaSeatDTO> _partners = [];
    private int _gridWidth;
    protected virtual bool Editing => false;
    internal IEnumerable<CinemaSeatDTO> AvailableSeats => _chairs.Where(c => c.Enabled).Select(c => c.Seat);

    internal static void FitLegend(TableLayoutPanel panel, TableLayoutPanel legend, int height)
    {
        var keys = legend.Controls.Cast<Control>().OrderBy(legend.GetColumn).ToArray();
        var widths = legend.ColumnStyles.Cast<ColumnStyle>().Select(style => style.Width).ToArray();
        void ResizeLegend()
        {
            // Khi khung hẹp, chia chú giải thành hai hàng và tăng cả chiều cao của ô chứa để tránh cắt chữ.
            bool compact = legend.ClientSize.Width < panel.LogicalToDeviceUnits(560);
            int columns = compact ? 3 : keys.Length;
            if (legend.ColumnCount == columns) return;
            panel.SuspendLayout();
            legend.SuspendLayout();
            legend.ColumnCount = columns;
            legend.RowCount = compact ? 2 : 1;
            legend.ColumnStyles.Clear();
            legend.RowStyles.Clear();
            for (int i = 0; i < columns; i++)
                legend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, compact ? 100f / 3 : widths[i]));
            for (int i = 0; i < legend.RowCount; i++)
                legend.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < keys.Length; i++)
                legend.SetCellPosition(keys[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
            panel.RowStyles[panel.GetRow(legend)].Height = panel.LogicalToDeviceUnits(height + (compact ? 24 : 0));
            legend.ResumeLayout(true);
            panel.ResumeLayout(true);
        }
        legend.SizeChanged += (_, _) => ResizeLegend();
        ResizeLegend();
    }

    // Mỗi lần đổi phòng hoặc tải lại suất, bỏ lựa chọn và nút cũ để chúng không mang theo dữ liệu của sơ đồ trước.
    internal void Render(IReadOnlyList<CinemaSeatDTO> seats)
    {
        _selected.Clear();
        _partners.Clear();
        _tip.RemoveAll();
        _canvas.SuspendLayout();
        foreach (var chair in _chairs) chair.Dispose();
        _chairs.Clear();
        _rows = _columns = 0;
        foreach (var seat in seats)
        {
            // Lấy hàng và cột lớn nhất từ mã ghế. Đếm số nút sẽ làm lệch tọa độ nếu một hàng bị khuyết ghế.
            if (!CinemaSeatCode.TryGetPosition(seat.Name, out int row, out int col)) continue;
            _rows = Math.Max(_rows, row);
            _columns = Math.Max(_columns, col);
            var chair = new Chair(seat, row, col, Editing) { TabIndex = _chairs.Count };
            // Khách có thể bấm liên tiếp để chọn nhiều ghế. Admin có thể giữ Ctrl hoặc bật chế độ chọn nhiều.
            chair.Click += (_, _) => SelectSeat(seat, MultiSelect || chair.ControlAtPress ||
                (ModifierKeys & Keys.Control) != 0);
            _chairs.Add(chair);
            _canvas.Controls.Add(chair);
        }
        _canvas.ResumeLayout(false);
        AutoScrollPosition = Point.Empty;
        RefreshTypes();
        SelectionChanged?.Invoke();
    }

    internal void SelectSeat(CinemaSeatDTO seat, bool multiple)
    {
        if (!_chairs.Any(c => c.Seat == seat && c.Enabled)) return;
        // Chọn đơn thay thế vùng chọn cũ. Khi chọn nhiều, bấm lại một ghế sẽ bỏ ghế đó khỏi tập đang chọn.
        if (!multiple) _selected.Clear();
        bool add = !_selected.Remove(seat);
        if (add) _selected.Add(seat);
        // Hai nửa ghế đôi vẫn có mã riêng nhưng phải cùng được thêm hoặc cùng được bỏ khi bấm vào một nửa.
        if (_partners.TryGetValue(seat, out var partner))
        {
            if (add) _selected.Add(partner);
            else _selected.Remove(partner);
        }
        RefreshSelection();
    }

    protected void ExtendSelectionToRows(bool all = false)
    {
        // Chốt các hàng đang chọn trước khi mở rộng vùng chọn để thao tác chỉ tác động lên những hàng đó.
        var rows = _chairs.Where(c => _selected.Contains(c.Seat)).Select(c => c.Row).ToHashSet();
        foreach (var chair in _chairs)
            if (chair.Enabled && (all || rows.Contains(chair.Row))) _selected.Add(chair.Seat);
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
            bool chosen = _selected.Contains(chair.Seat);
            // Chỉ yêu cầu vẽ lại nút đổi trạng thái. Sau vòng lặp, form nhận một thông báo để cập nhật số ghế và tiền.
            if (chosen == chair.Chosen) continue;
            chair.Chosen = chosen;
            chair.Invalidate();
        }
        SelectionChanged?.Invoke();
    }

    internal void RefreshTypes()
    {
        // Sau khi admin ghép hoặc tách ghế, phải tìm lại ghế cùng cặp theo vị trí mới.
        _partners.Clear();
        foreach (var chair in _chairs)
        {
            var seat = chair.Seat;
            var partner = seat.Side == PairSide.None ? null :
                _chairs.FirstOrDefault(c => seat.IsPartnerOf(c.Seat))?.Seat;
            if (partner != null) _partners[seat] = partner;
            // Admin cần bấm được cả ô trống và ghế khóa để sửa. Khách chỉ chọn được ghế đôi khi cả hai chỗ đều còn bán được.
            chair.Enabled = Editing || (seat.Available && (seat.Side == PairSide.None || partner?.Available == true));
            chair.Visible = Editing || !seat.IsGap;
            string state = seat.IsGap ? "Ô trống" : seat.Blocked ? "Bảo trì" :
                !chair.Enabled ? "Đã đặt" : seat.Type;
            string cost = Editing ? $"+{seat.Surcharge:N0} đ" : $"{seat.Price:N0} đ";
            string name = partner is null ? seat.Code : $"{seat.Code} + {partner.Code}";
            chair.AccessibleName = $"{name} · {state}" +
                (!seat.IsGap && chair.Enabled ? $" · {cost}" + (partner != null ? " / chỗ" : "") : "");
            _tip.SetToolTip(chair, chair.AccessibleName);
            chair.Invalidate();
        }
        Arrange();
    }

    private void Arrange()
    {
        // Đổi kích thước vùng vẽ và thanh cuộn có thể kích hoạt bố trí lại khi lần tính trước chưa xong.
        if (_arranging || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
        _arranging = true;
        _canvas.SuspendLayout();
        try
        {
            int Px(int value) => LogicalToDeviceUnits(value);
            // The panel has no border. Use its full size before accounting for either scrollbar.
            int w = Width, h = Height;
            // Lối đi dọc chiếm gần một ô theo chiều ngang nhưng không làm tăng số cột hay thay đổi mã ghế.
            int aisle = CinemaSeatDTO.AisleColumn(_chairs.FirstOrDefault()?.Seat.AisleAfter, _columns);
            float slots = Math.Max(1, _columns) + (aisle == 0 ? 0 : .92f);
            int usable = Math.Min(w - Px(64), (int)(w * (w > Px(1400) ? .74 : .88)));
            // Reserve the arc, its label, and padding before sizing the seats.
            // Bước cột bị giới hạn bởi cả chiều rộng và chiều cao còn lại sau khi dành chỗ cho màn chiếu.
            // Giới hạn dưới giữ nút đủ lớn để bấm, giới hạn trên tránh ghế quá to khi phóng rộng cửa sổ.
            _pitch = Math.Clamp((int)Math.Min(usable / slots,
                (h - Px(74)) / (.70f * Math.Max(1, _rows) + .06f * slots)), Px(32), Px(104));
            int aisleWidth = aisle == 0 ? 0 : (int)(_pitch * .92f);
            _gridWidth = _columns * _pitch + aisleWidth;
            ScreenWidth = Math.Max(Px(180), _gridWidth + Math.Min(Px(40), _gridWidth * .06f));
            int screenHeight = Px(70) + (int)ScreenRise;
            // Bước hàng tính theo chiều cao còn lại và giữ trong khoảng 70–84% bước cột để ghế không bị kéo dài.
            _step = Math.Clamp((h - screenHeight) / Math.Max(1, _rows), (int)(_pitch * .70f), (int)(_pitch * .84f));
            int contentHeight = _rows * _step + screenHeight;
            int contentWidth = Math.Max(Px(230), _gridWidth + Px(64));
            // Nếu đã chạm kích thước tối thiểu mà sơ đồ vẫn tràn, cho phép cuộn. Một thanh cuộn có thể làm thiếu chỗ cho chiều kia.
            bool scroll = contentWidth > w || contentHeight > h;
            if (AutoScroll && !scroll) AutoScrollPosition = Point.Empty;
            AutoScroll = scroll;
            if (contentHeight > h) w -= SystemInformation.VerticalScrollBarWidth;
            if (contentWidth > w)
            {
                int reducedHeight = h - SystemInformation.HorizontalScrollBarHeight;
                if (contentHeight <= h && contentHeight > reducedHeight) w -= SystemInformation.VerticalScrollBarWidth;
                h = reducedHeight;
            }
            _canvas.Size = new Size(Math.Max(w - 1, contentWidth), Math.Max(h - 1, contentHeight));
            // Căn giữa trên vùng vẽ thực tế, chừa phần cong của màn chiếu phía trên hàng A.
            _left = (_canvas.Width - _gridWidth) / 2;
            _top = (_canvas.Height - contentHeight) / 2 + Px(57) + (int)ScreenRise;
            int fontPixels = Math.Clamp((int)(_pitch * .245f), Px(10), Px(22));
            if (_seatFont?.Size != fontPixels)
            {
                var previous = _seatFont;
                _seatFont = new Font("Segoe UI", fontPixels, FontStyle.Bold, GraphicsUnit.Pixel);
                _canvas.Font = _seatFont;
                previous?.Dispose();
            }
            int gap = Math.Max(Px(4), _pitch / 6);
            foreach (var chair in _chairs)
            {
                // Hàng và cột bắt đầu từ 1. Chỉ các cột phía sau lối đi mới cộng thêm chiều rộng lối đi.
                int x = _left + (chair.Column - 1) * _pitch + (chair.Column > aisle ? aisleWidth : 0);
                // Bỏ lề ở cạnh tiếp giáp để hai nút của một cặp nhìn như một ghế liền nhau.
                int insetLeft = chair.Seat.Side == PairSide.Right ? 0 : gap / 2;
                int insetRight = chair.Seat.Side == PairSide.Left ? 0 : gap - gap / 2;
                chair.Bounds = new Rectangle(x + insetLeft, _top + (chair.Row - 1) * _step,
                    _pitch - insetLeft - insetRight, _step - gap / 2);
            }
            _canvas.Invalidate();
        }
        finally
        {
            _canvas.ResumeLayout(false);
            _arranging = false;
        }
    }

    // Vẽ màn chiếu và nhãn hàng trên nền chung. Mỗi nút ghế tự vẽ phần bên trong bằng Chair.OnPaint.
    private void PaintTheater(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int w = _canvas.Width;
        if (w < 10 || _top < 10) return;
        const TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        if (_rows == 0)
        {
            TextRenderer.DrawText(g, "Chưa có sơ đồ ghế", Font, _canvas.ClientRectangle, Color.WhiteSmoke, center);
            return;
        }
        float width = ScreenWidth;
        float left = (w - width) / 2, right = w - left;
        // Ở giữa đường Bézier bậc ba đối xứng, độ vồng bằng 3/4 độ nâng của hai điểm điều khiển.
        // Nhân 4/3 để đỉnh cung cao đúng ScreenRise, luôn bằng 5,5% chiều rộng màn chiếu.
        float y = _top - LogicalToDeviceUnits(38), bend = ScreenRise * 4 / 3;
        using var arc = new GraphicsPath();
        arc.AddBezier(left, y, left + width / 3, y - bend, right - width / 3, y - bend, right, y);
        // Khép bản sao của cung đến sát hàng đầu rồi tô mờ dần xuống dưới để tạo vùng ánh sáng.
        using var beam = (GraphicsPath)arc.Clone();
        beam.AddLine(right - width * .045f, _top, left + width * .045f, _top);
        beam.CloseFigure();
        using var fade = new LinearGradientBrush(new PointF(0, y - ScreenRise - 1), new PointF(0, _top + 1),
            Color.FromArgb(63, 224, 232, 249), Color.Transparent);
        g.FillPath(fade, beam);
        using var light = new LinearGradientBrush(new PointF(left - 1, 0), new PointF(right + 1, 0),
            Color.White, Color.White)
        {
            InterpolationColors = new ColorBlend
            {
                Colors = [Color.FromArgb(187, 200, 221), Color.White, Color.FromArgb(187, 200, 221)],
                Positions = [0, .5f, 1]
            }
        };
        // Chồng các nét mờ từ dày đến mảnh trước khi vẽ viền sáng rõ ở giữa.
        for (int thickness = 31; thickness > 7; thickness -= 3)
        {
            using var glow = new Pen(Color.FromArgb(8, 192, 212, 242), LogicalToDeviceUnits(thickness))
                { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawPath(glow, arc);
        }
        using var edge = new Pen(light, LogicalToDeviceUnits(7)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawPath(edge, arc);
        using var caption = new Font("Segoe UI", 10, FontStyle.Bold);
        TextRenderer.DrawText(g, "MÀN HÌNH  •  SCREEN", caption,
            new Rectangle(0, (int)(y - ScreenRise / 2), w, LogicalToDeviceUnits(34)), Color.WhiteSmoke, center);
        int offset = LogicalToDeviceUnits(30);
        for (int i = 0; i < _rows; i++)
            foreach (int x in new[] { _left - offset, _left + _gridWidth })
                TextRenderer.DrawText(g, ((char)('A' + i)).ToString(), _seatFont,
                    new Rectangle(x, _top + i * _step, offset, _step), Color.FromArgb(201, 209, 221), center);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _tip.Dispose();
            _seatFont?.Dispose();
        }
    }

    // Vẽ vào bộ đệm trước khi hiện lên màn hình để hạn chế nhấp nháy khi co giãn sơ đồ.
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
            // Click có thể chạy ngay trong base.WndProc khi nhả chuột. Chỉ xóa cờ Ctrl sau khi Click đã đọc xong.
            base.WndProc(ref m);
            if (m.Msg == WM_LBUTTONUP) _controlAtPress = false;
        }

        private readonly bool _editing;

        internal Chair(CinemaSeatDTO seat, int row, int column, bool editing)
        {
            _editing = editing;
            Seat = seat;
            Row = row;
            Column = column;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            DoubleBuffered = true;
        }

        // Giữ cơ chế nhận chuột và bàn phím của Button, còn hình ghế được vẽ bằng GDI+ theo kích thước hiện tại.
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            if (Width < 10 || Height < 10) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int d = Math.Max(3, Height / 8);
            var radius = new Size(d, d);
            var outline = Rectangle.Inflate(ClientRectangle, -1, -1);
            var cyan = Color.FromArgb(66, 226, 241);
            // Ô trống chỉ hiện khung nét đứt trong chế độ sửa để admin có thể chọn và khôi phục vị trí này.
            if (Seat.IsGap)
            {
                using var dash = new Pen(Chosen ? cyan : Color.FromArgb(99, 121, 149), Chosen ? 2 : 1)
                    { DashStyle = DashStyle.Dash };
                g.DrawRoundedRectangle(dash, Rectangle.Inflate(outline, -d / 2, -d / 2), radius);
                if (Chosen) TextRenderer.DrawText(g, Seat.Code, Font, outline, cyan, Center);
                return;
            }

            // Ghế khóa hoặc không thể chọn ưu tiên màu tối. Khi chọn, khách thấy ghế xanh, admin vẫn thấy màu loại ghế kèm viền chọn.
            bool inactive = Seat.Blocked || !Enabled;
            var (top, bottom) = inactive ? (Color.FromArgb(51, 65, 85), Color.FromArgb(29, 39, 57)) :
                Chosen && !_editing ? (Color.FromArgb(21, 201, 223), Color.FromArgb(5, 112, 141)) :
                Seat.Type switch
                {
                    "VIP" => (Color.FromArgb(255, 192, 45), Color.FromArgb(166, 93, 3)),
                    "Đôi" => (Color.FromArgb(255, 103, 134), Color.FromArgb(179, 35, 70)),
                    _ => (Color.FromArgb(159, 177, 199), Color.FromArgb(70, 87, 111))
                };
            if (Enabled && ClientRectangle.Contains(PointToClient(MousePosition)))
                top = ControlPaint.Light(top, .28f);

            // Ghế đôi chỉ có hai tay vịn ngoài. Phần tựa và đệm của mỗi nửa kéo đến sát đường ghép.
            bool left = Seat.Side != PairSide.Right, right = Seat.Side != PairSide.Left;
            int arm = d + 2, pad = Math.Max(2, d / 2);
            var back = Rectangle.FromLTRB(left ? arm : 1, pad, Width - (right ? arm : 1), Height - d * 2);
            var baseRect = Rectangle.FromLTRB(left ? d : 0, back.Bottom, Width - (right ? d : 0), Height - pad);
            void Cushion(Rectangle rect)
            {
                using var gradient = new LinearGradientBrush(rect, top, bottom, LinearGradientMode.Vertical);
                using var edge = new Pen(Color.FromArgb(inactive ? 45 : 100, Color.White));
                g.FillRoundedRectangle(gradient, rect, radius);
                g.DrawRoundedRectangle(edge, rect, radius);
            }
            Cushion(back);
            int armY = Height / 3;
            if (left) Cushion(new Rectangle(pad, armY, arm - pad - 1, Height - armY - d));
            if (right) Cushion(new Rectangle(Width - arm + 1, armY, arm - pad - 1, Height - armY - d));
            Cushion(baseRect);
            if (Chosen || Seat.Blocked)
            {
                using var stroke = new Pen(Chosen ? cyan : Color.FromArgb(164, 174, 199), Chosen ? 2 : 1)
                    { DashStyle = Chosen ? DashStyle.Solid : DashStyle.Dash };
                g.DrawRoundedRectangle(stroke, outline, radius);
            }
            // Khách thấy dấu ! ở ghế bảo trì và dấu × ở chỗ không thể chọn khác. Admin cần mã ghế để xác định vị trí sửa.
            var text = Seat.Blocked && !_editing ? "!" : !Enabled ? "×" : Seat.Code;
            var label = new Rectangle(0, back.Y, Width, back.Height);
            label.Offset(0, 1);
            TextRenderer.DrawText(g, text, Font, label, Color.FromArgb(39, 43, 58), Center);
            label.Offset(0, -1);
            TextRenderer.DrawText(g, text, Font, label,
                Seat.Blocked ? Color.FromArgb(255, 172, 168) : !Enabled ? Color.FromArgb(151, 167, 191) : Color.White, Center);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, outline);
        }

        private const TextFormatFlags Center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
    }
}
