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
    private readonly Dictionary<int, CinemaSeatDTO> _selected = [];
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
        _seats = new SeatView { Dock = DockStyle.Fill };
        pnlSoDoGhe.Controls.Add(_seats);
        ShowStep(payment: false);
        Shown += FrmBanVe_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    public int? InvoiceId { get; private set; }

    private async void FrmBanVe_Shown(object? sender, EventArgs e) => await Reload();
    private async void BtnTaiLai_Click(object? sender, EventArgs e) => await Reload();
    private void BtnTiepTuc_Click(object? sender, EventArgs e) => ShowStep(payment: true);
    private void BtnVeSuatChieu_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;
    private void BtnVeChonGhe_Click(object? sender, EventArgs e) => ShowStep(payment: false);
    private async void BtnThanhToan_Click(object? sender, EventArgs e) => await Pay();

    private void ShowStep(bool payment)
    {
        tlpChonGhe.Visible = !payment;
        tlpThanhToan.Visible = payment;
        if (payment)
            tlpThanhToan.BringToFront();
        else
            tlpChonGhe.BringToFront();
    }

    private async Task Reload()
    {
        _selected.Clear();
        _showtime = null;
        lblTenPhim.Text = "Đang tải suất chiếu…";
        lblThongTinSuat.Text = "";
        lstVeDangChon.Items.Clear();
        lblTamTinh.Text = lblTongTien.Text = lblTomTatVe.Text = lblTomTatBapNuoc.Text = "";
        btnTiepTuc.Enabled = btnThanhToan.Enabled = false;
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
        lblThongTinSuat.Text = $"{showtime.Start:dd/MM/yyyy} · {showtime.Room}";
        BuildShowtimeButtons();
        _seats.Render(seats, (button, seat) =>
        {
            button.UpdateSelection(false, booking: true);
            button.Click += (_, _) =>
            {
                if (!_selected.Remove(seat.Id))
                    _selected.Add(seat.Id, seat);
                button.UpdateSelection(_selected.ContainsKey(seat.Id), booking: true);
                UpdateTotal();
            };
        });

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
            var button = CinemaTheme.Action(caption, primary: active);
            button.AccessibleName = $"{(active ? "Suất đã chọn, " : "")}{slot.Start:HH:mm}, {slot.Room}";
            button.Click += async (_, _) =>
            {
                if (slot.Id == _showtimeId)
                    return;
                _showtimeId = slot.Id;
                await Reload();
            };
            flpGioChieu.Controls.Add(button);
        }
    }

    private CinemaOrderDTO ReadQuote() => _booking.Quote(
        _showtime ?? throw new InvalidOperationException("Chọn suất chiếu trước khi thanh toán."),
        _selected.Values.OrderBy(s => CinemaSeatCode.Display(s.Name), StringComparer.Ordinal).ToList(),
        _services.Where(choice => choice.Quantity > 0).Select(choice => new CinemaServiceLineDTO
        {
            Id = choice.Service.Id, Name = choice.Service.Name, UnitPrice = choice.Service.Price, Quantity = choice.Quantity
        }).ToList());

    private void UpdateTotal()
    {
        try
        {
            var quote = ReadQuote();
            lstVeDangChon.Items.Clear();
            foreach (var seat in quote.Seats)
                lstVeDangChon.Items.Add($"{CinemaSeatCode.Display(seat.Name)} · {seat.Type} · {CinemaTheme.Amount(seat.Price)}");

            lblTamTinh.Text = $"Tạm tính {CinemaTheme.Amount(quote.SeatTotal)}";
            string codes = string.Join(", ", quote.Seats.Select(s => CinemaSeatCode.Display(s.Name)));
            lblTomTatVe.Text = $"Vé {codes} · {CinemaTheme.Amount(quote.SeatTotal)}";
            lblTomTatBapNuoc.Text = quote.Services.Count == 0 ? "Bắp nước · 0 đ"
                : string.Join(Environment.NewLine, quote.Services.Select(
                    line => $"{line.Name} × {line.Quantity} · {CinemaTheme.Amount(line.LineTotal)}"));
            lblTongTien.Text = $"Tổng thanh toán  {CinemaTheme.Amount(quote.Total)}";
            btnTiepTuc.Enabled = btnThanhToan.Enabled = quote.Seats.Count > 0;
        }
        catch (Exception error) when (error is ArgumentException or ArithmeticException)
        {
            lblTamTinh.Text = lblTongTien.Text = error is ArithmeticException ? "Tổng tiền vượt phạm vi hỗ trợ." : error.Message;
            btnTiepTuc.Enabled = btnThanhToan.Enabled = false;
        }
    }

    private async Task Pay()
    {
        var order = ReadQuote();
        if (await Work(() => _booking.Pay(order), id => InvoiceId = id))
        {
            DialogResult = DialogResult.OK;
            return;
        }
        await Reload();
    }

    private void AddCatalogRow(Control control)
    {
        int row = tlpDanhSachBapNuoc.RowCount++;
        tlpDanhSachBapNuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
