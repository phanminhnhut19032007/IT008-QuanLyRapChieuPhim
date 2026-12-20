#nullable enable
using Cinema.GUI.Controls;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmBanVe : CinemaForm
{
    private readonly DatVeBUS _booking = null!;
    private int _showtimeId;
    private CinemaShowtimeDTO? _showtime;
    private readonly IReadOnlyList<CinemaShowtimeDTO> _movieShowtimes = [];
    private bool _payment;
    private readonly List<ucDongDichVu> _services = [];
    private readonly SeatView _seats = null!;

    public frmBanVe()
    {
        InitializeComponent();
    }

    public frmBanVe(DatVeBUS booking, int showtimeId) : this(booking, showtimeId, [])
    {
    }

    internal frmBanVe(DatVeBUS booking, int showtimeId, IReadOnlyList<CinemaShowtimeDTO> movieShowtimes)
        : this()
    {
        _booking = booking;
        _showtimeId = showtimeId;
        _movieShowtimes = movieShowtimes;
        ButtonIcons.Attach(btnTaiLai, ButtonIcons.Refresh);
        ButtonIcons.Attach(btnNext, ButtonIcons.Next);
        ButtonIcons.Attach(btnPrevious, ButtonIcons.Back);
        ButtonIcons.Attach(btnClear, ButtonIcons.Clear);
        SeatView.FitLegend(tlpChonGhe, legend, 48);
        _seats = new SeatView();
        _seats.SelectionChanged += () =>
        {
            if (_showtime is not null) UpdateTotal();
        };
        pnlSoDoGhe.Controls.Add(_seats);
        ShowStep(payment: false);
        Shown += FrmBanVe_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    public int? InvoiceId { get; private set; }

    private async void FrmBanVe_Shown(object? sender, EventArgs e) => await Reload();
    private bool ConfirmReset() => (_seats.Selected.Count == 0 && _services.All(s => s.Quantity == 0))
        || MessageBox.Show(this, "Thao tác này sẽ bỏ các ghế và bắp nước đã chọn. Tiếp tục?",
            "Đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private async void BtnTaiLai_Click(object? sender, EventArgs e)
    {
        if (ConfirmReset()) await Reload();
    }

    private void BtnClear_Click(object? sender, EventArgs e) => _seats.ClearSelection();

    private async void BtnNext_Click(object? sender, EventArgs e)
    {
        if (_seats.Selected.Count == 0) return;
        if (_payment) await Pay();
        else ShowStep(true);
    }

    private void BtnPrevious_Click(object? sender, EventArgs e)
    {
        if (_payment) ShowStep(false);
        else if (ConfirmReset()) ReturnToMenu();
    }

    private void ShowStep(bool payment)
    {
        _payment = payment;
        tlpChonGhe.Visible = !payment;
        tlpThanhToan.Visible = payment;
        (payment ? tlpThanhToan : tlpChonGhe).BringToFront();
        Text = payment ? "Đặt vé • Bắp nước và thanh toán" : "Đặt vé • Chọn ghế";
        btnClear.Visible = !payment;
        btnNext.Text = payment ? "Xem lại đơn hàng" : "Tiếp tục đến bắp nước";
        btnPrevious.Text = payment ? "Quay lại chọn ghế" : "Quay lại";
        lblPhuongThuc.Text = payment ? "Phương thức thanh toán: Tiền mặt" : "Ghế đôi được chọn và tính tiền theo cặp. Bấm lại để bỏ chọn.";
    }

    private async Task Reload()
    {
        _showtime = null;
        lblTenPhim.Text = "Đang tải suất chiếu…";
        lblChonGhe.Text = "01    CHỌN GHẾ";
        key0.Text = "■ Thường";
        key1.Text = "■ VIP";
        keyPair.Text = "■ Đôi / cặp";
        lblThongTinSuat.Text = "";
        lstVeDangChon.Items.Clear();
        lblTamTinh.Text = lblTongTien.Text = lblTomTatBapNuoc.Text = "";
        btnNext.Enabled = btnClear.Enabled = false;
        lblVeDangChon.Text = "Chưa chọn ghế";
        ShowStep(payment: false);
        _seats.Render([]);
        ClearServices();
        foreach (Control button in flpGioChieu.Controls)
            button.Enabled = false;

        var id = _showtimeId;
        if (!await Work(() => (_booking.Showtime(id), _booking.GetSeats(id), _booking.GetServices()),
                data => Populate(data.Item1, data.Item2, data.Item3)))
        {
            lblTenPhim.Text = "Không tải được sơ đồ ghế";
            lblThongTinSuat.Text = "Bấm Tải lại hoặc quay lại suất chiếu.";
            BuildShowtimeButtons();
        }
    }

    private void Populate(CinemaShowtimeDTO showtime, List<CinemaSeatDTO> seats, List<CinemaServiceDTO> services)
    {
        _showtime = showtime;
        lblTenPhim.Text = showtime.Movie;
        lblThongTinSuat.Text = $"{showtime.Start:dd/MM/yyyy}   ·   {showtime.Start:HH:mm} – {showtime.End:HH:mm}   ·   {showtime.Room}";
        BuildShowtimeButtons();
        _seats.Render(seats);
        var free = _seats.AvailableSeats.ToList();
        lblChonGhe.Text = free.Count == 0 ? "Suất này không còn ghế trống" :
            $"01    CHỌN GHẾ    ·    {free.Count} chỗ trống";
        string PriceKey(string type)
        {
            var prices = seats.Where(s => !s.IsGap && !s.Blocked && s.Type == type)
                .Select(s => s.Price * (s.Side == PairSide.None ? 1 : 2)).Distinct().Order().ToList();
            string name = type == "Đôi" ? "Đôi / cặp" : type;
            return $"■ {name}" + (prices.Count == 0 ? "" : "\n" +
                (prices.Count > 1 ? "Từ " : "") + CinemaTheme.Amount(prices[0]));
        }
        key0.Text = PriceKey("Thường");
        key1.Text = PriceKey("VIP");
        keyPair.Text = PriceKey("Đôi");

        foreach (var item in services)
        {
            var choice = new ucDongDichVu(item);
            choice.QuantityChanged += (_, _) => UpdateTotal();
            _services.Add(choice);
            AddCatalogRow(choice);
        }
        if (services.Count == 0)
            AddCatalogRow(CinemaTheme.MutedLabel("Chưa có dịch vụ đang bán."));
        UpdateTotal();
    }

    private void BuildShowtimeButtons()
    {
        while (flpGioChieu.Controls.Count > 0)
            flpGioChieu.Controls[0].Dispose();

        IReadOnlyList<CinemaShowtimeDTO> slots = _movieShowtimes.Count > 0 ? _movieShowtimes : _showtime is null ? [] : [_showtime];
        flpGioChieu.Visible = slots.Count != 0;
        foreach (var slot in slots)
        {
            bool active = slot.Id == _showtimeId;
            string caption = $"{slot.Start:HH:mm}";
            if (slots.Count(other => other.Start == slot.Start) > 1)
                caption += $" · {slot.Room}";
            var button = BookingStyle.Action(caption, active);
            button.BackColor = active ? Color.FromArgb(255, 189, 53) : Color.FromArgb(45, 62, 86);
            button.ForeColor = active ? CinemaTheme.AccentInk : CinemaTheme.Text;
            button.FlatAppearance.BorderColor = active ? button.BackColor : CinemaTheme.Border;
            button.AccessibleName = $"{(active ? "Suất đã chọn, " : "")}{slot.Start:HH:mm}, {slot.Room}";
            button.Click += async (_, _) =>
            {
                if ((slot.Id == _showtimeId && _showtime is not null) || !ConfirmReset())
                    return;
                _showtimeId = slot.Id;
                await Reload();
            };
            flpGioChieu.Controls.Add(button);
        }
    }

    private CinemaOrderDTO ReadQuote() => _booking.Quote(
        _showtime ?? throw new InvalidOperationException("Chọn suất chiếu trước khi thanh toán."),
        _seats.Selected.OrderBy(s => CinemaSeatCode.Display(s.Name), StringComparer.Ordinal).ToList(),
        _services.Where(choice => choice.Quantity > 0).Select(choice => new CinemaServiceLineDTO
        {
            Id = choice.Service.Id, Name = choice.Service.Name, UnitPrice = choice.Service.Price, Quantity = choice.Quantity
        }).ToList());

    private void UpdateTotal()
    {
        try
        {
            var quote = ReadQuote();
            lstVeDangChon.BeginUpdate();
            lstVeDangChon.Items.Clear();
            foreach (var seat in quote.Seats)
            {
                if (seat.Side == PairSide.Right) continue;
                var partner = seat.Side == PairSide.Left ? quote.Seats.First(seat.IsPartnerOf) : null;
                string code = partner is null ? seat.Code : $"{seat.Code} + {partner.Code}";
                lstVeDangChon.Items.Add(new OrderLine($"{code}   ·   {seat.Type}", seat.Price + (partner?.Price ?? 0)));
            }
            foreach (var line in quote.Services)
                lstVeDangChon.Items.Add(new OrderLine($"{line.Quantity} × {line.Name}", line.LineTotal));
            lstVeDangChon.EndUpdate();

            lblVeDangChon.Text = quote.Seats.Count == 0 ? "Chưa chọn ghế" : $"Đã chọn {quote.Seats.Count} ghế";
            lblTamTinh.Text = $"Tiền vé     {CinemaTheme.Amount(quote.SeatTotal)}";
            lblTomTatBapNuoc.Text = $"Bắp nước     {CinemaTheme.Amount(quote.ServiceTotal)}";
            lblTongTien.Text = $"Tổng cộng    {CinemaTheme.Amount(quote.Total)}";
            btnNext.Enabled = btnClear.Enabled = quote.Seats.Count > 0;
        }
        catch (Exception error) when (error is ArgumentException or ArithmeticException)
        {
            lblTongTien.Text = error is ArithmeticException ? "Tổng tiền vượt phạm vi hỗ trợ." : error.Message;
            btnNext.Enabled = false;
        }
    }

    private sealed record OrderLine(string Name, decimal Price)
    {
        public override string ToString() => $"{Name} · {CinemaTheme.Amount(Price)}";
    }

    private void DrawLine(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || lstVeDangChon.Items[e.Index] is not OrderLine line) return;
        e.DrawBackground();
        var rect = Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(7), 0);
        string price = CinemaTheme.Amount(line.Price);
        int width = TextRenderer.MeasureText(price, e.Font).Width;
        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(e.Graphics, price, e.Font, rect, CinemaTheme.Text, flags | TextFormatFlags.Right);
        rect.Width = Math.Max(0, rect.Width - width - 5);
        TextRenderer.DrawText(e.Graphics, line.Name, e.Font, rect, CinemaTheme.Text, flags);
    }

    private async Task Pay()
    {
        var order = ReadQuote();
        using var review = new frmBookingDetails(order);
        if (await review.ShowInsideAsync(this) != DialogResult.OK || IsDisposed) return;
        if (await Work(() => _booking.Pay(order), id => InvoiceId = id))
        {
            DialogResult = DialogResult.OK;
            if (!TopLevel) ReturnToMenu();
            return;
        }
        await Reload();
    }

    private void AddCatalogRow(Control control)
    {
        int row = tlpDanhSachBapNuoc.RowCount++;
        tlpDanhSachBapNuoc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(90)));
        control.Dock = DockStyle.Fill;
        tlpDanhSachBapNuoc.Controls.Add(control, 0, row);
    }

    private void ClearServices()
    {
        _services.Clear();
        while (tlpDanhSachBapNuoc.Controls.Count > 0)
            tlpDanhSachBapNuoc.Controls[0].Dispose();
        tlpDanhSachBapNuoc.RowCount = 0;
        tlpDanhSachBapNuoc.RowStyles.Clear();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            if (tlpDanhSachBapNuoc is not null)
                ClearServices();
        }
        base.Dispose(disposing);
    }

}
