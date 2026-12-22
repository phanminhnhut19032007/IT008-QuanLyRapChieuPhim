
using Cinema.Controls;
using Cinema.Model;
using Cinema.BUS.SqlServer;
using Cinema.GUI.Forms.SqlServer;
using QuanLyRapChieuPhim.BUS;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyRapChieuPhim.GUI;
namespace Cinema
{
    public class MainForm : Form
    {
        private readonly CinemaSession _session;

        public static Color Navy = CinemaTheme.Background;
        public static Color Orange = CinemaTheme.Primary;
        public static Color Bg = Color.FromArgb(245, 245, 245);
        public static Color RedPrimary = CinemaTheme.Primary;

        private List<Movie> showingMovies = [];
        private List<Movie> upcomingMovies = [];
        private ILookup<string, Showtime> schedules = Array.Empty<Showtime>().ToLookup(s => s.MaPhim);
        private readonly Func<CancellationToken, Task<List<Showtime>>> loadSchedules;
        private readonly CancellationTokenSource lifetime = new();
        private readonly System.Windows.Forms.Timer searchDelay = new() { Interval = 300 };
        private int scheduleVersion;

        // Lưu trạng thái tab hiện tại
        private bool _isUpcoming = false;

        // Vùng chứa nội dung trang chủ
        DoubleBufferedFlowPanel flowpage = new DoubleBufferedFlowPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = CinemaTheme.Background,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = Padding.Empty
        };

        // Vùng chứa danh sách phim
        DoubleBufferedFlowPanel flowMovies = new DoubleBufferedFlowPanel
        {
            Margin = Padding.Empty,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = CinemaTheme.Card,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = Padding.Empty
        };

        // Panel hỗ trợ cuộn trang
        readonly BufferedPanel pnlScroll = new()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = CinemaTheme.Background
        };

        readonly CinemaBanner Banner = new();

        Header header = new Header();

        Panel line = new Panel
        {
            Size = new Size(1080, 1),
            BackColor = CinemaTheme.Border,
            Margin = Padding.Empty
        };

        MovieTabBar MovieTabBar_ = new MovieTabBar();

        // Khởi tạo trang chủ khách hàng
        internal MainForm(CinemaSession session) : this(session,
            token => new MovieBUS().SearchMoviesAsync("", null, token),
            new ShowtimeBUS().GetHomeShowtimesAsync) { }

        private MainForm(CinemaSession session, Func<CancellationToken, Task<List<Movie>>> getMovies,
            Func<CancellationToken, Task<List<Showtime>>> getSchedules)
        {
            _session = session;
            loadSchedules = getSchedules;
            Shown += async (_, _) => await LoadHomeAsync(getMovies);
            Disposed += (_, _) =>
            {
                if (lifetime.IsCancellationRequested) return;
                searchDelay.Dispose();
                lifetime.Cancel();
                lifetime.Dispose();
            };

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1280, 720);
            DoubleBuffered = true;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Font = new Font("Segoe UI", 8);
            Text = "Hệ thống quản lý rạp chiếu phim";

            // Thêm các thành phần giao diện
            pnlScroll.Controls.Add(flowpage);

            flowpage.Controls.Add(header);
            flowpage.Controls.Add(Banner);
            flowpage.Controls.Add(line);
            flowpage.Controls.Add(MovieTabBar_);
            flowpage.Controls.Add(flowMovies);

            header.Margin = MovieTabBar_.Margin = Padding.Empty;
            Controls.Add(pnlScroll);
            pnlScroll.SizeChanged += LayoutMovies;
            DpiChanged += (_, _) => LayoutMovies(this, EventArgs.Empty);
            LayoutMovies(this, EventArgs.Empty);

            this.ActiveControl = pnlScroll;

            // Kết nối sự kiện chuyển tab
            MovieTabBar_.TabChanged += MovieTabBar_TabChanged;

            // Kết nối chức năng tìm kiếm phim
            header.txtSearch.Placeholder = "🔍 Tìm kiếm phim...";

            header.txtSearch.InnerTextBox.TextChanged += (_, _) =>
            {
                searchDelay.Stop();
                searchDelay.Start();
            };
            searchDelay.Tick += (_, _) => TimKiemPhim();
            // Nút đặt vé ngay
            header.BookClicked += async (s, e) =>
            {
                using var frm = new frmLichChieu(
                    _session.Showtimes,
                    _session.Booking);

                await frm.ShowInsideAsync(this);
                if (IsDisposed) return;

                await RefreshSchedulesAsync();
            };

            // Nút xem lịch sử vé
            header.HistoryClicked += async (_, _) => await MoLichSuVe();

            // Nút thông tin cá nhân
            header.ProfileClicked += async (_, _) => await frmTaiKhoan.ShowProfileAsync(this, _session.Booking);

            // Nút đăng xuất
            header.LogoutClicked += (s, e) =>
            {
                DangXuat();
            };
        }

        private async Task LoadHomeAsync(Func<CancellationToken, Task<List<Movie>>> getMovies)
        {
            try
            {
                var movies = await getMovies(lifetime.Token);
                if (IsDisposed || Disposing) return;
                showingMovies = movies.Where(m => m.status == "Đang chiếu").ToList();
                upcomingMovies = movies.Where(m => m.status == "Sắp chiếu").ToList();
                await RefreshSchedulesAsync();
                if (!IsDisposed && !Disposing) TimKiemPhim();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, "Không thể tải danh sách phim");
            }
        }

        private async Task RefreshSchedulesAsync()
        {
            if (showingMovies.Count == 0 || IsDisposed || Disposing) return;
            int version = ++scheduleVersion;
            try
            {
                var rows = await loadSchedules(lifetime.Token);
                if (IsDisposed || Disposing || version != scheduleVersion) return;
                schedules = rows.ToLookup(s => s.MaPhim);
                foreach (var card in flowMovies.Controls.OfType<MovieCard>())
                    card.LoadSchedules(schedules[card.movie.id].ToList());
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && version == scheduleVersion)
                    MessageBox.Show(this, ex.Message, "Không thể tải lịch chiếu");
            }
        }

        private int columns = 1;
        private int cardWidth;
        private int gap;

        private void LayoutMovies(object sender, EventArgs e)
        {
            // Reserve space for the vertical scrollbar even when the current search has few results.
            int available = pnlScroll.Width - SystemInformation.VerticalScrollBarWidth;
            if (available <= 0) return;
            gap = LogicalToDeviceUnits(20);
            int width = Math.Clamp(available - 2 * gap, 810, LogicalToDeviceUnits(2440));
            columns = Math.Max(1, (width + gap) / (Math.Max(485, LogicalToDeviceUnits(400)) + gap));
            cardWidth = (width + gap) / columns - gap;
            width = (cardWidth + gap) * columns - gap;

            pnlScroll.SuspendLayout();
            flowpage.SuspendLayout();
            flowMovies.SuspendLayout();
            try
            {
                flowpage.Padding = new Padding(Math.Max(0, (available - width) / 2), 0, 0, 0);
                header.Width = Banner.Width = line.Width = MovieTabBar_.Width = width;
                flowMovies.MinimumSize = Size.Empty;
                flowMovies.MaximumSize = new Size(width, 0);
                flowMovies.MinimumSize = new Size(width, 0);
                for (int i = 0; i < flowMovies.Controls.Count; i++)
                    if (flowMovies.Controls[i] is MovieCard card)
                        FitCard(card, i);
            }
            finally
            {
                flowMovies.ResumeLayout(true);
                flowpage.ResumeLayout(true);
                pnlScroll.ResumeLayout(true);
                pnlScroll.PerformLayout();
            }
        }

        private void FitCard(MovieCard card, int index)
        {
            card.Margin = new Padding(0, 0, (index + 1) % columns == 0 ? 0 : gap, gap);
            card.Width = cardWidth;
        }

        private async Task MoLichSuVe()
        {
            using var history = new frmVeCuaToi(_session.Booking);
            await history.ShowInsideAsync(this);
        }

        private void DangXuat()
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
        private async void MoChiTietPhim(Movie movie, bool isUpcoming)
        {
            using var detail = new MovieDetailForm(movie, isUpcoming);

            var detailHeader = detail.NavigationHeader;
            string tuKhoa = null;

            // Đặt vé
            detailHeader.BookClicked += (_, _) => detail.Finish(DialogResult.Yes);

            // Xem lịch sử vé
            bool openHistory = false;
            detailHeader.HistoryClicked += (_, _) =>
            {
                openHistory = true;
                detail.Finish(DialogResult.Cancel);
            };

            // Thông tin cá nhân
            detailHeader.ProfileClicked += async (_, _) => await frmTaiKhoan.ShowProfileAsync(this, _session.Booking);

            // Đăng xuất
            detailHeader.LogoutClicked += (s, e) =>
            {
                detail.Finish(DialogResult.Retry);
            };

            // Tìm kiếm phim bằng phím Enter
            detailHeader.txtSearch.Placeholder =
                "Tìm kiếm phim (Enter)...";

            detailHeader.txtSearch.InnerTextBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;

                    tuKhoa = detailHeader.txtSearch.SearchText;

                    detail.Finish(DialogResult.OK);
                }
            };

            // Mở chi tiết phim
            var result = await detail.ShowInsideAsync(this);
            if (IsDisposed) return;

            if (openHistory)
            {
                await MoLichSuVe();
                return;
            }

            if (result == DialogResult.Yes)
            {
                using var picker = new frmLichChieu(_session.Showtimes, _session.Booking);
                await picker.ShowInsideAsync(this);
                if (IsDisposed) return;
            }

            // Xử lý đăng xuất
            if (result == DialogResult.Retry)
            {
                DangXuat();
                return;
            }

            // Chuyển từ khóa tìm kiếm về trang chủ
            if (tuKhoa != null)
            {
                header.txtSearch.InnerTextBox.Focus();
                header.txtSearch.InnerTextBox.Text = tuKhoa;
            }

            await RefreshSchedulesAsync();
        }


        // Chuyển đổi giữa phim đang chiếu và sắp chiếu
        private void MovieTabBar_TabChanged(int index_)
        {
            if (index_ != 1 && index_ != 2)
                return;

            _isUpcoming = index_ == 2;

            TimKiemPhim();
        }

        // Tìm kiếm phim theo tên, mã hoặc thể loại
        private void TimKiemPhim()
        {
            searchDelay.Stop();
            string keyword = header.txtSearch.SearchText;

            var movies = _isUpcoming
                ? upcomingMovies
                : showingMovies;

            var ketQua = movies.Where(m =>
                string.IsNullOrWhiteSpace(keyword)

                || (m.title ?? "").Contains(
                    keyword,
                    StringComparison.CurrentCultureIgnoreCase)

                || (m.genre ?? "").Contains(
                    keyword,
                    StringComparison.CurrentCultureIgnoreCase)

                || (m.id ?? "").Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)

            ).ToList();

            LoadMovie(ketQua, _isUpcoming);
        }

        // Hiển thị danh sách phim
        private void LoadMovie(
            List<Movie> movies, bool isUpcoming)
        {
            flowMovies.SuspendLayout();

            try
            {
                // Xóa các MovieCard cũ
                var oldCards = flowMovies.Controls
                    .Cast<Control>().ToList();

                flowMovies.Controls.Clear();

                foreach (var c in oldCards)
                    c.Dispose();

                // Thông báo nếu không tìm thấy phim
                if (movies.Count == 0)
                {
                    Label lblThongBao = new Label
                    {
                        Text = "Không tìm thấy phim phù hợp.",
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 12),
                        AutoSize = true,
                        Margin = new Padding(20, 30, 20, 30)
                    };

                    flowMovies.Controls.Add(lblThongBao);
                    return;
                }

                // Tạo MovieCard cho từng phim
                for (int i = 0; i < movies.Count; i++)
                {
                    var card = new MovieCard(movies[i], isUpcoming, schedules[movies[i].id].ToList());
                    card.DetailRequested += MoChiTietPhim;

                    // Khi khách hàng chọn giờ chiếu
                    card.ShowtimeSelected += async (s, st) =>
                    {
                        await MoDatVe(st);
                        await RefreshSchedulesAsync();
                    };

                    FitCard(card, i);

                    flowMovies.Controls.Add(card);
                }
            }
            finally
            {
                flowMovies.ResumeLayout(true);
            }
        }

        // Kết nối chức năng đặt vé của Kha
        private async Task MoDatVe(Showtime st)
        {
            try
            {
                // Kiểm tra mã suất chiếu
                if (!int.TryParse(st.MaSuat,
                    out int maLichChieu)
                    || maLichChieu <= 0)
                {
                    MessageBox.Show(
                        "Mã suất chiếu không hợp lệ!");

                    return;
                }

                // Lấy Backend đặt vé của khách hàng
                var booking = _session.Booking;

                // Mở giao diện chọn ghế và thanh toán
                using var frm = new frmBanVe(
                    booking, maLichChieu);

                // Nếu thanh toán thành công
                if (await frm.ShowInsideAsync(this) == DialogResult.OK
                    && frm.InvoiceId is int maHoaDon)
                {
                    // Lấy hóa đơn từ Database
                    var invoice = await Task.Run(() => booking.GetInvoice(maHoaDon));
                    if (IsDisposed) return;

                    // Hiển thị vé điện tử và mã QR
                    using var ticket = new frmInVe(invoice);

                    ticket.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi đặt vé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
