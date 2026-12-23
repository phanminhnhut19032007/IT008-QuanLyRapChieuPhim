#nullable enable annotations
using Cinema.DTO.SqlServer;
using QuanLyRapChieuPhim.DTO;
using System.Globalization;
using static Cinema.GUI.Forms.SqlServer.CinemaTheme;

namespace Cinema.GUI.Forms.SqlServer;

public sealed class frmBookingDetails : CinemaForm
{
    private readonly TableLayoutPanel body = Stack();
    private readonly Font heading = new("Segoe UI", 14, FontStyle.Bold);
    private readonly Font bold = new("Segoe UI", 10, FontStyle.Bold);

    // Chuyển báo giá thành dữ liệu xem trước cho cùng một bố cục. Mỗi ghế tạo một dòng tạm, chưa có vé hay hóa đơn nào được ghi.
    public frmBookingDetails(CinemaOrderDTO order) : this(new CinemaInvoiceDTO
    {
        PaymentMethod = "Tiền mặt", SeatTotal = order.SeatTotal, ServiceTotal = order.ServiceTotal,
        Total = order.Total, Services = order.Services, Discount = order.Discount,
        PointsUsed = order.PointsUsed, PointsEarned = order.PointsEarned,
        Tickets = order.Seats.Select(s => new CinemaTicketDTO
        {
            Movie = order.Showtime.Movie, Room = order.Showtime.Room, Start = order.Showtime.Start,
            DurationMinutes = order.Showtime.DurationMinutes, Poster = order.Showtime.Poster,
            Genre = order.Showtime.Genre,
            Seat = s.Name, SeatType = s.Type, Price = s.Price
        }).ToList()
    }, false) { }

    public frmBookingDetails(CinemaInvoiceDTO invoice) : this(invoice, true) { }

    // Cờ paid phân biệt việc xem lại hóa đơn đã trả tiền với bước xác nhận đơn mới, kể cả khi hai bên dùng chung DTO.
    private frmBookingDetails(CinemaInvoiceDTO invoice, bool paid)
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        Font = new Font("Segoe UI", 10);
        BackColor = MainForm.Navy;
        ForeColor = CinemaTheme.Text;
        Text = paid ? $"Chi tiết hóa đơn #{invoice.Id}" : "Kiểm tra đơn đặt vé";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(950, 710);
        MinimumSize = new Size(560, 420);
        Padding = new Padding(10);
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.BackColor = MainForm.Navy;
        body.Padding = Padding.Empty;
        scroll.Controls.Add(body);
        Controls.Add(scroll);

        var header = Columns(48, 52);
        header.Controls.Add(Line("CHI TIẾT ĐƠN ĐẶT VÉ", heading));
        header.Controls.Add(Line(paid ? "●  ĐÃ THANH TOÁN" : "●  CHỜ XÁC NHẬN",
            bold, paid ? Color.MediumSpringGreen : CinemaTheme.Accent, true));
        header.Controls.Add(Line(paid ? $"Mã hóa đơn   #{invoice.Id}" : "Mã hóa đơn sẽ có sau khi thanh toán", null, CinemaTheme.Accent));
        var customer = string.IsNullOrWhiteSpace(Session.TenDangNhap) ? "Khách hàng" : $"Khách hàng: {Session.TenDangNhap}";
        header.Controls.Add(Line(paid ? $"Ngày đặt: {invoice.CreatedAt:dd/MM/yyyy HH:mm}   |   {customer}" : customer, null, Muted, true));
        body.Controls.Add(header);

        // Gom các vé cùng phim, phòng, giờ và trạng thái để chỉ hiện thông tin suất một lần, còn giá vẫn tách theo chỗ.
        foreach (var group in invoice.Tickets.GroupBy(t => (t.Movie, t.Room, t.Start, t.ShowtimeStatus)))
        {
            var film = group.First();
            var banner = Columns(13, 41, 46);
            var frame = new Panel { Height = 104, MaximumSize = new Size(0, 104), Dock = DockStyle.Fill, Margin = Padding.Empty };
            frame.Controls.Add(BookingStyle.Poster(film.Poster, film.Movie));
            banner.Controls.Add(frame);
            var movie = Stack();
            movie.Controls.Add(Line(film.Movie, heading));
            if (film.DurationMinutes > 0) movie.Controls.Add(Line($"{film.DurationMinutes} phút", null, Muted));
            if (film.Genre.Length > 0) movie.Controls.Add(Line(film.Genre, null, Muted));
            banner.Controls.Add(movie);
            var slot = Stack();
            slot.BackColor = BookingStyle.Tile;
            slot.Controls.Add(Line("Thông tin suất chiếu", bold));
            var date = film.Start.ToString("HH:mm  •  dddd, dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"));
            slot.Controls.Add(Line(date, bold, CinemaTheme.Accent));
            slot.Controls.Add(Line("Phòng chiếu:  " + film.Room, bold));
            if (film.ShowtimeStatus.Length > 0) slot.Controls.Add(Line(film.ShowtimeStatus, null, Muted));
            banner.Controls.Add(slot);
            body.Controls.Add(banner);
            var seatCard = Stack();
            seatCard.Controls.Add(Line($"Danh sách ghế đặt   •   {group.Count()} ghế", bold));
            var seats = Grid(["STT", "Mã ghế", "Loại ghế", "Giá vé"], [12, 23, 30, 35], group.Count());
            int index = 0;
            foreach (var t in group)
                seats.Rows.Add(++index, CinemaSeatCode.Display(t.Seat), t.SeatType, Amount(t.Price));
            seatCard.Controls.Add(seats);
            seatCard.Controls.Add(Sum("Tổng tiền vé", group.Sum(t => t.Price)));
            body.Controls.Add(seatCard);
        }
        var bottom = Columns(57, 43);
        bottom.BackColor = MainForm.Navy;
        bottom.Padding = Padding.Empty;
        var snacks = Stack();
        snacks.Controls.Add(Line("Bắp nước & dịch vụ", bold));
        if (invoice.Services.Count == 0) snacks.Controls.Add(Line("Không đặt kèm", null, Muted));
        else
        {
            var items = Grid(["Tên dịch vụ", "SL", "Thành tiền"], [51, 12, 37], invoice.Services.Count);
            foreach (var item in invoice.Services) items.Rows.Add(item.Name, item.Quantity, Amount(item.LineTotal));
            snacks.Controls.Add(items);
        }
        snacks.Controls.Add(Sum("Tổng bắp nước", invoice.ServiceTotal));
        bottom.Controls.Add(snacks);
        var totals = Stack();
        // Hiện tiền trước giảm và khoản trừ riêng. Total đã trừ điểm đổi nên không trừ thêm lần nữa.
        totals.Controls.Add(Sum("Vé & dịch vụ", invoice.SeatTotal + invoice.ServiceTotal));
        totals.Controls.Add(Sum(invoice.PointsUsed > 0 ? $"Đổi {invoice.PointsUsed} điểm" : "Giảm giá", -invoice.Discount));
        totals.Controls.Add(Sum("TỔNG TIỀN", invoice.Total, true));
        totals.Controls.Add(Line($"Phương thức:   {invoice.PaymentMethod}", null, Muted));
        if (invoice.PointsEarned is int earned)
            totals.Controls.Add(Line(paid ? $"Đã tích {earned} điểm" : $"Dự kiến tích {earned} điểm", null, Color.MediumSpringGreen));
        bottom.Controls.Add(totals);
        body.Controls.Add(bottom);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 9, 0, 0) };
        var close = BookingStyle.Action(paid ? "Đóng" : "Quay lại");
        ButtonIcons.Attach(close, ButtonIcons.Back);
        close.DialogResult = DialogResult.Cancel;
        close.Click += (_, _) => { if (!TopLevel) ReturnToMenu(); };
        CancelButton = close;
        var next = BookingStyle.Action(paid ? "Xem vé / QR" : "Xác nhận thanh toán", true);
        ButtonIcons.Attach(next, paid ? ButtonIcons.Next : ButtonIcons.Check);
        // Đơn đã trả tiền được mở QR ngay. Đơn mới trả kết quả OK cho frmBanVe.Pay xử lý giao dịch.
        if (paid)
            next.Click += (_, _) => { using var ticket = new frmInVe(invoice); ticket.ShowDialog(this); };
        else
        {
            next.DialogResult = DialogResult.OK;
            next.Click += (_, _) => { if (!TopLevel) ReturnToMenu(); };
        }
        actions.Controls.AddRange([close, next]);
        Controls.Add(actions);
        ResumeLayout(true);
    }

    private static TableLayoutPanel Stack() => Columns(100);

    private static TableLayoutPanel Columns(params int[] weights)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = weights.Length,
            Padding = new Padding(3), Margin = new Padding(3, 1, 3, 3), BackColor = BookingStyle.Card };
        foreach (int weight in weights) panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));
        return panel;
    }

    private Label Line(string text, Font? font = null, Color? color = null, bool right = false) => new()
    {
        Text = text, AutoSize = true, Dock = DockStyle.Fill, UseMnemonic = false,
        TextAlign = right ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
        Font = font ?? Font, ForeColor = color ?? ForeColor, Padding = new Padding(6, 2, 6, 2)
    };

    private Control Sum(string label, decimal value, bool highlight = false)
    {
        var row = Columns(46, 54);
        if (highlight) row.BackColor = BookingStyle.Tile;
        row.Controls.Add(Line(label, bold));
        row.Controls.Add(Line(Amount(value), highlight ? heading : bold, highlight ? CinemaTheme.Accent : ForeColor, true));
        return row;
    }

    private DataGridView Grid(string[] names, int[] widths, int count)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Top, Height = 36 + Math.Min(count, 5) * 30, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            RowHeadersVisible = false, EnableHeadersVisualStyles = false, BackgroundColor = Surface,
            BorderStyle = BorderStyle.None, GridColor = Border, ColumnHeadersHeight = 34,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            DefaultCellStyle = new() { BackColor = BookingStyle.Card, ForeColor = ForeColor, SelectionBackColor = BookingStyle.Tile,
                SelectionForeColor = CinemaTheme.Accent, Padding = new Padding(5, 0, 5, 0) },
            ColumnHeadersDefaultCellStyle = new() { BackColor = Header, ForeColor = CinemaTheme.Text, Font = bold },
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        // Paint the fixed, non-sortable headings consistently when reopening an embedded invoice.
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0) return;
            e.Handled = true;
            var style = e.CellStyle!;
            using var fill = new SolidBrush(style.BackColor);
            e.Graphics!.FillRectangle(fill, e.CellBounds);
            var bounds = Rectangle.Inflate(e.CellBounds, -grid.LogicalToDeviceUnits(5), 0);
            if (bounds.Width <= 0) return;
            var align = e.ColumnIndex == names.Length - 1 ? TextFormatFlags.Right : TextFormatFlags.Left;
            TextRenderer.DrawText(e.Graphics, e.FormattedValue?.ToString(), style.Font, bounds, style.ForeColor,
                align | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
        };

        void SizeRows()
        {
            grid.ColumnHeadersHeight = grid.LogicalToDeviceUnits(27);
            int height = grid.LogicalToDeviceUnits(25);
            foreach (DataGridViewRow row in grid.Rows) row.Height = height;
            FitGrid();
        }
        void FitGrid()
        {
            int height = grid.LogicalToDeviceUnits(25);
            // Share the extra height between seat and concession tables.
            int extra = Math.Max(0, ClientSize.Height - LogicalToDeviceUnits(720));
            int visibleRows = Math.Min(count, 5 + extra / (2 * height));
            grid.Height = grid.ColumnHeadersHeight + visibleRows * height + 2;
        }
        if (count > 5) ClientSizeChanged += (_, _) => FitGrid();
        grid.HandleCreated += (_, _) => SizeRows();
        grid.DpiChangedAfterParent += (_, _) => SizeRows();
        grid.RowTemplate.Height = 30;
        for (int i = 0; i < names.Length; i++)
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = names[i], FillWeight = widths[i],
                SortMode = DataGridViewColumnSortMode.NotSortable });
        grid.Columns[names.Length - 1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return grid;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            heading.Dispose();
            bold.Dispose();
        }
        base.Dispose(disposing);
    }
}
