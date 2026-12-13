using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmLichChieu : CinemaForm
{
    private readonly LichChieuBUS _showtimes = null!;
    private readonly DatVeBUS? _booking;
    private List<CinemaShowtimeDTO> _rows = [];
    private bool _ready;

    public frmLichChieu()
    {
        InitializeComponent();
        dgvLichChieu.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
    }

    public frmLichChieu(LichChieuBUS showtimes, DatVeBUS? booking = null) : this()
    {
        _showtimes = showtimes;
        _booking = booking;
        Text = booking is null ? "Xếp lịch chiếu" : "Suất chiếu & Đặt vé";
        btnThemSuat.Visible = btnSuaSuat.Visible = btnHuySuat.Visible = booking is null;
        btnDatVe.Visible = booking is not null;
        Shown += FrmLichChieu_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    private async void FrmLichChieu_Shown(object? sender, EventArgs e)
    {
        bool loadedToday = await Work(_showtimes.Today, today => dtpNgayChieu.Value = today);
        _ready = true;
        if (loadedToday)
            await Reload();
    }

    private async void BtnTaiLai_Click(object? sender, EventArgs e) => await Reload();
    private async void BtnThemSuat_Click(object? sender, EventArgs e) => await Edit(null);
    private async void BtnSuaSuat_Click(object? sender, EventArgs e)
    {
        if (CanEdit)
            await Edit(Selected);
    }

    private async void BtnHuySuat_Click(object? sender, EventArgs e) => await CancelShowtime();
    private async void BtnDatVe_Click(object? sender, EventArgs e) => await Book();
    private async void DtpNgayChieu_ValueChanged(object? sender, EventArgs e)
    {
        if (_ready)
            await Reload();
    }

    private void CboLocPhim_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_showtimes is not null)
            ApplyFilter();
    }

    private void DgvLichChieu_CurrentCellChanged(object? sender, EventArgs e)
    {
        btnSuaSuat.Enabled = btnHuySuat.Enabled = CanEdit;
        btnDatVe.Enabled = Selected is not null;
    }

    private CinemaShowtimeDTO? Selected => dgvLichChieu.CurrentRow?.DataBoundItem as CinemaShowtimeDTO;
    private bool CanEdit => Selected is { Status: "Sắp chiếu", SoldSeats: 0 };

    private Task<bool> Reload()
    {
        var day = dtpNgayChieu.Value.Date;
        return Work(() => _showtimes.GetForDay(day), rows =>
        {
            _rows = rows;
            int previous = (cboLocPhim.SelectedItem as CinemaMovieDTO)?.Id ?? 0;
            var movies = rows.DistinctBy(r => r.MovieId).OrderBy(r => r.Movie, StringComparer.CurrentCulture)
                .ThenBy(r => r.MovieId).Select(r => new CinemaMovieDTO
                {
                    Id = r.MovieId, Name = $"{r.Movie} · #{r.MovieId}"
                }).ToList();
            movies.Insert(0, new CinemaMovieDTO { Name = "Tất cả" });
            cboLocPhim.DataSource = movies;
            cboLocPhim.SelectedValue = movies.Any(m => m.Id == previous) ? previous : 0;
            ApplyFilter();
        });
    }

    private void ApplyFilter()
    {
        dgvLichChieu.DataSource = cboLocPhim.SelectedItem is CinemaMovieDTO { Id: > 0 } movie
            ? _rows.Where(r => r.MovieId == movie.Id).ToList() : _rows;
    }

    private async Task Edit(CinemaShowtimeDTO? showtime)
    {
        List<CinemaMovieDTO> movies = [];
        List<CinemaRoomDTO> rooms = [];
        if (!await Work(() => (_showtimes.GetMovies(), _showtimes.GetAvailableRooms()),
                data => (movies, rooms) = data))
            return;
        if (movies.Count == 0 || rooms.Count == 0)
        {
            MessageBox.Show(this, "Cần phim đang chiếu và phòng hoạt động đã có sơ đồ ghế.");
            return;
        }

        using var editor = new frmChinhSuaSuatChieu
        {
            Text = showtime is null ? "Thêm suất chiếu" : "Sửa suất chiếu"
        };
        var movie = editor.Movie;
        var room = editor.Room;
        var start = editor.StartTime;
        var end = editor.EndTime;
        var price = editor.Price;
        movie.DataSource = movies;
        room.DataSource = rooms;
        start.Value = showtime?.Start ?? dtpNgayChieu.Value.Date.AddHours(19);
        price.Value = showtime?.BasePrice ?? 70000;
        if (showtime is not null)
        {
            movie.SelectedValue = showtime.MovieId;
            room.SelectedValue = showtime.RoomId;
        }

        DateTime ReadStart() => new(start.Value.Year, start.Value.Month, start.Value.Day,
            start.Value.Hour, start.Value.Minute, 0);

        void UpdatePreview()
        {
            try
            {
                end.Text = movie.SelectedItem is CinemaMovieDTO option
                    ? LichChieuBUS.CalculateEnd(ReadStart(), option.DurationMinutes).ToString("dd/MM/yyyy HH:mm") : "—";
                editor.SaveButton.Enabled = movie.SelectedItem is CinemaMovieDTO && room.SelectedItem is CinemaRoomDTO;
            }
            catch (ArgumentException)
            {
                end.Text = "Thời gian ngoài phạm vi";
                editor.SaveButton.Enabled = false;
            }
        }

        start.ValueChanged += (_, _) => UpdatePreview();
        movie.SelectedIndexChanged += (_, _) => UpdatePreview();
        room.SelectedIndexChanged += (_, _) => UpdatePreview();
        UpdatePreview();
        editor.SaveButton.Click += async (_, _) =>
        {
            if (movie.SelectedItem is not CinemaMovieDTO option || room.SelectedItem is not CinemaRoomDTO roomOption)
                return;
            var begins = ReadStart();
            var ends = LichChieuBUS.CalculateEnd(begins, option.DurationMinutes);
            var amount = price.Value;
            if (await editor.Work(() => _showtimes.Save(showtime?.Id ?? 0, option.Id, roomOption.Id, begins, ends, amount)))
                editor.DialogResult = DialogResult.OK;
        };
        if (editor.ShowDialog(this) != DialogResult.OK)
            return;
        if (dtpNgayChieu.Value.Date != start.Value.Date)
            dtpNgayChieu.Value = start.Value.Date;
        else
            await Reload();
    }

    private async Task CancelShowtime()
    {
        if (!CanEdit || Selected is not CinemaShowtimeDTO showtime)
            return;

        if (MessageBox.Show(this, $"Hủy suất {showtime.Id} của phim {showtime.Movie}?",
                "Hủy suất chiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
            && await Work(() => _showtimes.Cancel(showtime.Id)))
            await Reload();
    }

    private async Task Book()
    {
        if (_booking is null || Selected is not CinemaShowtimeDTO showtime)
            return;

        var sameMovie = _rows.Where(row => row.MovieId == showtime.MovieId).OrderBy(row => row.Start).ToList();
        using var form = new frmBanVe(_booking, showtime.Id, sameMovie);
        if (form.ShowDialog(this) == DialogResult.OK && form.InvoiceId is int id)
        {
            await Work(() => _booking.GetInvoice(id), invoice =>
            {
                using var ticket = new frmInVe(invoice);
                ticket.ShowDialog(this);
            });
        }
        await Reload();
    }
}
