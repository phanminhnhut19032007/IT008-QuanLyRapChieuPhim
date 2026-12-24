#nullable enable
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmLichChieu : CinemaForm
{
    private readonly LichChieuBUS _showtimes = null!;
    private readonly DatVeBUS? _booking;
    private List<CinemaShowtimeDTO> _rows = [];
    private bool _ready;
    private bool _binding;

    public frmLichChieu()
    {
        InitializeComponent();
        ButtonIcons.Attach(btnBack, ButtonIcons.Back);
        ButtonIcons.Attach(btnTaiLai, ButtonIcons.Refresh);
        movies.SizeChanged += (_, _) => FitMovieCards();
    }

    public frmLichChieu(LichChieuBUS showtimes, DatVeBUS booking) : this()
    {
        _showtimes = showtimes;
        _booking = booking;
        Shown += async (_, _) => await Reload();
    }

    private void BuildDays(DateTime today)
    {
        string[] names = ["Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy"];
        for (int i = 0; i < 7; i++)
        {
            var day = today.AddDays(i);
            var name = i switch { 0 => "Hôm nay", 1 => "Ngày mai", _ => names[(int)day.DayOfWeek] };
            var button = BookingStyle.Action($"{name}\n{day:dd/MM}");
            button.Tag = day;
            button.BackColor = i == 0 ? CinemaTheme.Primary : BookingStyle.Tile;
            button.ForeColor = i == 0 ? Color.White : CinemaTheme.Text;
            button.AutoSize = false;
            button.Dock = DockStyle.Fill;
            // Nút ngày và lịch chọn ngày cùng đi qua ValueChanged để chỉ có một luồng tải lịch.
            button.Click += (_, _) => dtpNgayChieu.Value = day;
            days.Controls.Add(button, i, 0);
        }
    }

    private void Back_Click(object? sender, EventArgs e) => ReturnToMenu();
    private async void BtnTaiLai_Click(object? sender, EventArgs e) => await Reload();
    private async void DtpNgayChieu_ValueChanged(object? sender, EventArgs e)
    {
        if (_ready) await Reload();
    }

    private void CboLocPhim_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding) ApplyFilter();
    }

    private async Task Reload()
    {
        if (!_ready)
        {
            // Lấy ngày từ BUS theo giờ máy chủ để mốc Hôm nay và giới hạn ngày đặt khớp với dữ liệu suất chiếu.
            _ready = await Work(_showtimes.Today, today =>
            {
                dtpNgayChieu.Value = today;
                dtpNgayChieu.MinDate = today;
                BuildDays(today);
            });
            if (!_ready)
            {
                lblCount.Text = "Không tải được lịch chiếu. Bấm Tải lại để thử lại.";
                return;
            }
        }
        var day = dtpNgayChieu.Value.Date;
        foreach (Button tab in days.Controls)
        {
            bool selected = (DateTime)tab.Tag! == day;
            tab.BackColor = selected ? CinemaTheme.Primary : BookingStyle.Tile;
            tab.ForeColor = selected ? Color.White : CinemaTheme.Text;
        }
        ClearMovies();
        _rows = [];
        lblCount.Text = "Đang tải suất chiếu…";
        if (!await Work(() => _showtimes.GetForDay(day), BindMovies))
            lblCount.Text = "Không tải được lịch chiếu. Bấm Tải lại để thử lại.";
    }

    private void BindMovies(List<CinemaShowtimeDTO> rows)
    {
        _rows = rows;
        // Mỗi phim chỉ xuất hiện một lần trong bộ lọc. Giữ lựa chọn cũ nếu ngày vừa tải vẫn có phim đó.
        int previous = (cboLocPhim.SelectedItem as CinemaMovieDTO)?.Id ?? 0;
        var options = rows.DistinctBy(r => r.MovieId).OrderBy(r => r.Movie)
            .Select(r => new CinemaMovieDTO { Id = r.MovieId, Name = r.Movie }).ToList();
        options.Insert(0, new CinemaMovieDTO { Name = "Tất cả phim" });
        _binding = true;
        cboLocPhim.DataSource = options;
        cboLocPhim.SelectedValue = options.Any(m => m.Id == previous) ? previous : 0;
        _binding = false;
        ApplyFilter();
    }

    private void ClearMovies()
    {
        while (movies.Controls.Count > 0) movies.Controls[0].Dispose();
        movies.RowStyles.Clear();
        movies.RowCount = 0;
    }

    private void ApplyFilter()
    {
        int id = (cboLocPhim.SelectedItem as CinemaMovieDTO)?.Id ?? 0;
        // Lọc trên danh sách của ngày đã tải rồi gom theo mã phim. Mỗi nhóm dùng chung poster và có một nút cho từng suất.
        var groups = _rows.Where(r => id == 0 || r.MovieId == id)
            .OrderBy(r => r.Start).GroupBy(r => r.MovieId).ToList();
        lblCount.Text = groups.Count == 0 ? "Chưa có suất chiếu. Hãy chọn ngày khác."
            : $"{groups.Count} phim   ·   {groups.Sum(g => g.Count())} suất   /   Chọn giờ để xem sơ đồ ghế";
        movies.SuspendLayout();
        ClearMovies();
        viewport.AutoScrollPosition = Point.Empty;
        foreach (var group in groups)
        {
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
                Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(12)),
                Padding = new Padding(LogicalToDeviceUnits(14)), BackColor = BookingStyle.Card
            };
            var film = group.First();
            var poster = BookingStyle.Poster(film.Poster, film.Movie);
            card.Controls.Add(poster, 0, 0);
            card.SetRowSpan(poster, 2);
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(126)));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, title.Font.Height + LogicalToDeviceUnits(10)));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.Controls.Add(new Label
            {
                Text = film.Movie, UseMnemonic = false, AutoEllipsis = true, Dock = DockStyle.Fill, ForeColor = CinemaTheme.Text,
                Font = title.Font, Margin = new Padding(3, 0, 0, 8)
            }, 1, 0);
            var slots = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, WrapContents = true };
            card.Controls.Add(slots, 1, 1);
            foreach (var slot in group)
            {
                // Giá trên nút là giá cơ bản của suất. Phụ thu chỉ xác định được sau khi khách chọn vị trí.
                var button = BookingStyle.Action($"{slot.Start:HH:mm} – {slot.End:HH:mm}   ·   {slot.Room}\nTừ {CinemaTheme.Amount(slot.BasePrice)}");
                button.UseMnemonic = false;
                button.Cursor = Cursors.Hand;
                button.Tag = slot.Id;
                button.Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(6),
                    LogicalToDeviceUnits(10), LogicalToDeviceUnits(6));
                button.FlatAppearance.MouseOverBackColor = CinemaTheme.Hover;
                button.Click += async (_, _) => await Book(slot);
                slots.Controls.Add(button);
            }
            movies.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            movies.Controls.Add(card, 0, movies.RowCount++);
        }
        FitMovieCards();
        movies.ResumeLayout(true);
    }

    private bool _fitting;
    private void FitMovieCards()
    {
        if (_fitting || movies.IsDisposed || movies.ClientSize.Width <= 0) return;
        _fitting = true;
        movies.SuspendLayout();
        try
        {
            for (int i = 0; i < movies.RowCount; i++)
            {
                if (movies.GetControlFromPosition(0, i) is not TableLayoutPanel card ||
                    card.GetControlFromPosition(1, 1) is not FlowLayoutPanel slots) continue;
                int width = Math.Max(1, movies.ClientSize.Width - card.Padding.Horizontal - (int)card.ColumnStyles[0].Width);
                var size = slots.GetPreferredSize(new Size(width, 0));
                movies.RowStyles[i].Height = card.Padding.Vertical + card.Margin.Vertical
                    + Math.Max(LogicalToDeviceUnits(156), card.RowStyles[0].Height + size.Height);
            }
        }
        finally
        {
            movies.ResumeLayout(true);
            _fitting = false;
        }
    }

    private async Task Book(CinemaShowtimeDTO showtime)
    {
        if (_booking is null) return;
        // Truyền thêm các suất cùng phim trong ngày để khách đổi giờ ngay trên màn chọn ghế.
        var sameMovie = _rows.Where(row => row.MovieId == showtime.MovieId).OrderBy(row => row.Start).ToList();
        using var form = new frmBanVe(_booking, showtime.Id, sameMovie);
        var result = await form.ShowInsideAsync(this);
        if (IsDisposed) return;
        // Chỉ mở vé điện tử khi bước thanh toán trả về mã hóa đơn. Đọc lại đơn đã lưu để in đúng số tiền thực thu.
        if (result == DialogResult.OK && form.InvoiceId is int id)
        {
            await Work(() => _booking.GetInvoice(id), invoice =>
            {
                using var ticket = new frmInVe(invoice);
                ticket.ShowDialog(TopLevelControl);
            });
        }
        if (!IsDisposed) await Reload();
    }
}
