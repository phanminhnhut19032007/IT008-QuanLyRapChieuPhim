#nullable enable annotations
using Cinema.BUS.Imaging;
using Cinema.Controls;
using Cinema.FuntionHelper;
using Cinema.Model;
using QuanLyRapChieuPhim.BUS;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Cinema.BUS.SqlServer;
using Cinema.GUI.Forms.SqlServer;
using QuanLyRapChieuPhim.GUI;
namespace Cinema
{
    public class MovieManagerForm : Form
    {
        private static readonly Color BgDark = CinemaTheme.Background;
        private static readonly Color CardBg = CinemaTheme.Surface;
        private static readonly Color HeaderBg = CinemaTheme.Header;
        private static readonly Color HeaderText = CinemaTheme.Text;
        private static readonly Color ActionColor = CinemaTheme.Primary;

        private readonly CinemaSession _session;
        private Form _activePage;
        private string _activeKey = "MOVIES";
        private const string MoviesTitle = "Quản Lý Danh Sách Phim - Cinestar";
        // Tầng truy xuất dữ liệu SQL Server
        private readonly MovieBUS _movieDal = new MovieBUS();
        private readonly Func<string, string, CancellationToken, Task<List<Movie>>> _searchMovies;
        private CancellationTokenSource _search;
        private bool _saving;
        private List<Movie> _currentMovies = new List<Movie>();
        private readonly AdminSidebar _sidebar = new AdminSidebar(); // Đổi tên class nếu UserControl của bạn tên khác (vd: AdminSideBar)
        private readonly Panel _pnlMainContent = new Panel();

        // Các control nhập liệu
        private readonly TextBox _txtId = new TextBox();
        private readonly TextBox _txtTitle = new TextBox();
        private readonly TextBox _txtGenre = new TextBox();
        private readonly TextBox _txtNation = new TextBox();
        private readonly NumericUpDown _numDuration = new NumericUpDown();
        private readonly ComboBox _cboAge = new ComboBox();
        private readonly ComboBox _cboStatus = new ComboBox();
        private readonly DateTimePicker _dtpRelease = new DateTimePicker();
        private readonly TextBox _txtTrailer = new TextBox();
        private readonly TextBox _txtPosterFile = new TextBox();
        private ImageUpload? _pendingPoster;
        private readonly TextBox _txtDescription = new TextBox();
        private readonly PictureBox _picPreview = new PictureBox();

        // Tìm kiếm & Bảng dữ liệu
        private readonly TextBox _txtSearch = new TextBox();
        private readonly ComboBox _cboFilterStatus = new ComboBox();
        private readonly DataGridView _dgvMovies = new DataGridView();

        // Nút thao tác
        private readonly Button _btnAdd = new Button();
        private readonly Button _btnUpdate = new Button();
        private readonly Button _btnDelete = new Button();
        private readonly Button _btnClear = new Button();

        internal MovieManagerForm(CinemaSession session) : this(session, null) { }

        private MovieManagerForm(CinemaSession session,
            Func<string, string, CancellationToken, Task<List<Movie>>> searchMovies)
        {
            if (session == null || !session.IsAdmin)
                throw new UnauthorizedAccessException("Bạn không có quyền quản trị!");

            _session = session;
            _searchMovies = searchMovies ?? _movieDal.SearchMoviesAsync;

            Text = MoviesTitle;
            Size = new Size(1480, 780);
            MinimumSize = new Size(1360, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgDark;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;

            SuspendLayout();


            // 1. Vùng nội dung chính bên phải (KHÔNG dùng AutoScroll để grid tự có thanh cuộn riêng)
            _pnlMainContent.Dock = DockStyle.Fill;
            _pnlMainContent.BackColor = BgDark;
            _pnlMainContent.AutoScroll = false;

            // 2. Sidebar bên trái
            _sidebar.Dock = DockStyle.Left;
            _sidebar.SetActiveItem("MOVIES");

            // 3. Xây dựng giao diện.
            // Control add SAU sẽ được dock TRƯỚC (nằm trên cùng), nên thứ tự phải là:
            // Grid (Fill) -> Form nhập liệu (Top) -> Header (Top)
            BuildGridSection();
            BuildInputSection();
            BuildHeaderBar();

            // 4. Add Fill TRƯỚC, Sidebar (Left) SAU CÙNG
            Controls.Add(_pnlMainContent);
            Controls.Add(_sidebar);
            _sidebar.MenuItemClicked += _sidebar_MenuItemClicked;

            ResumeLayout(true);

            Shown += async (_, _) => await LoadMovieGridAsync();
            Disposed += (_, _) => _search?.Cancel();
        }

        // ================= 1. THANH TIÊU ĐỀ =================
        private void BuildHeaderBar()
        {
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = HeaderBg
            };

            var lblTitle = new Label
            {
                Text = "🎬  QUẢN LÝ PHIM (THÊM - XÓA - SỬA)",
                ForeColor = HeaderText,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                AutoSize = false,
                Bounds = new Rectangle(24, 12, 650, 34),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnClose = new Button
            {
                Text = "Đăng xuất",
                Size = new Size(195, 36),
                Location = new Point(1000, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = BgDark,
                ForeColor = HeaderText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = CinemaTheme.Muted;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Bạn có muốn đăng xuất không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Retry;
                    this.Close();
                }
            };

            // Luôn bám mép phải khi đổi kích thước cửa sổ
            pnlTop.Resize += (s, e) => btnClose.Left = pnlTop.Width - btnClose.Width - 25;

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnClose);
            _pnlMainContent.Controls.Add(pnlTop);
        }

        // ================= 2. KHU VỰC NHẬP LIỆU =================
        private void BuildInputSection()
        {
            var pnlForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 305,
                BackColor = CardBg
            };

            // --- CỘT 1 ---
            AddFieldLabel(pnlForm, "Mã phim:", 16, 15, 110);
            AddStyledTextBox(pnlForm, _txtId, 130, 14, 215);

            _txtId.ReadOnly = true;
            _txtId.PlaceholderText = "Tự động";
            _txtId.BackColor = Color.FromArgb(239, 228, 217);

            AddFieldLabel(pnlForm, "Tên phim (*):", 16, 53, 110);
            AddStyledTextBox(pnlForm, _txtTitle, 130, 52, 215);

            AddFieldLabel(pnlForm, "Thể loại:", 16, 91, 110);
            AddStyledTextBox(pnlForm, _txtGenre, 130, 90, 215);

            AddFieldLabel(pnlForm, "Quốc gia:", 16, 129, 110);
            AddStyledTextBox(pnlForm, _txtNation, 130, 128, 215);

            AddFieldLabel(pnlForm, "Trạng thái:", 16, 167, 110);
            _cboStatus.Bounds = new Rectangle(130, 166, 215, 28);
            _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboStatus.Font = new Font("Segoe UI", 9.5f);
            _cboStatus.Items.AddRange(new object[] { "Đang chiếu", "Sắp chiếu", "Ngừng chiếu" });
            _cboStatus.SelectedIndex = 0;
            pnlForm.Controls.Add(_cboStatus);

            // --- CỘT 2 ---
            AddFieldLabel(pnlForm, "Thời lượng (phút):", 365, 15, 145);
            _numDuration.Bounds = new Rectangle(515, 14, 105, 28);
            _numDuration.Font = new Font("Segoe UI", 9.5f);
            _numDuration.Minimum = 1;
            _numDuration.Maximum = 500;
            _numDuration.Value = 120;
            pnlForm.Controls.Add(_numDuration);

            AddFieldLabel(pnlForm, "Độ tuổi:", 632, 15, 70);
            _cboAge.Bounds = new Rectangle(705, 14, 105, 28);
            _cboAge.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboAge.Font = new Font("Segoe UI", 9.5f);
            _cboAge.Items.AddRange(new object[] { "P", "K", "T13", "T16", "T18" });
            _cboAge.SelectedIndex = 0;
            pnlForm.Controls.Add(_cboAge);

            AddFieldLabel(pnlForm, "Ngày khởi chiếu:", 365, 53, 145);
            _dtpRelease.Bounds = new Rectangle(515, 52, 295, 28);
            _dtpRelease.Font = new Font("Segoe UI", 9.5f);
            _dtpRelease.Format = DateTimePickerFormat.Custom;
            _dtpRelease.CustomFormat = "dd/MM/yyyy";
            pnlForm.Controls.Add(_dtpRelease);

            AddFieldLabel(pnlForm, "Link Trailer:", 365, 91, 145);
            AddStyledTextBox(pnlForm, _txtTrailer, 515, 90, 295);

            AddFieldLabel(pnlForm, "File Poster:", 365, 129, 145);
            AddStyledTextBox(pnlForm, _txtPosterFile, 515, 128, 185);
            _txtPosterFile.ReadOnly = true;
            _txtPosterFile.BackColor = Color.FromArgb(247, 237, 222);

            var btnBrowse = new Button
            {
                Text = "Chọn ảnh",
                Bounds = new Rectangle(706, 127, 104, 29),
                FlatStyle = FlatStyle.Flat,
                BackColor = HeaderBg,
                ForeColor = HeaderText,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBrowse.FlatAppearance.BorderColor = HeaderText;
            btnBrowse.FlatAppearance.BorderSize = 1;
            btnBrowse.Click += BtnBrowse_Click;
            pnlForm.Controls.Add(btnBrowse);

            AddFieldLabel(pnlForm, "Mô tả nội dung:", 365, 167, 145);
            _txtDescription.Bounds = new Rectangle(515, 166, 295, 72);
            _txtDescription.Font = new Font("Segoe UI", 9.5f);
            _txtDescription.Multiline = true;
            _txtDescription.ScrollBars = ScrollBars.Vertical;
            _txtDescription.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(_txtDescription);

            // --- CỘT 3: Khung xem trước Poster ---
            _picPreview.Bounds = new Rectangle(835, 15, 160, 222);
            _picPreview.BackColor = BgDark;
            _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            _picPreview.BorderStyle = BorderStyle.FixedSingle;
            _picPreview.Disposed += (_, _) => _picPreview.Image?.Dispose();
            pnlForm.Controls.Add(_picPreview);

            var lblPreviewHint = new Label
            {
                Text = "Xem trước Poster",
                Bounds = new Rectangle(835, 240, 160, 22),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlForm.Controls.Add(lblPreviewHint);

            // --- CỘT 4: Nhóm 4 nút CRUD ---
            ConfigureActionButton(pnlForm, _btnAdd, "➕  Thêm phim", ActionColor, Color.White, new Rectangle(1018, 16, 185, 44));
            ConfigureActionButton(pnlForm, _btnUpdate, "✏️  Cập nhật (Sửa)", Color.FromArgb(21, 105, 82), Color.White, new Rectangle(1018, 72, 185, 44));
            ConfigureActionButton(pnlForm, _btnDelete, "🗑️  Xóa phim", Color.FromArgb(117, 42, 59), Color.White, new Rectangle(1018, 128, 185, 44));
            ConfigureActionButton(pnlForm, _btnClear, "🔄  Làm mới form", CinemaTheme.Raised, HeaderText, new Rectangle(1018, 184, 185, 44));

            _btnAdd.Click += BtnAdd_Click;
            _btnUpdate.Click += BtnUpdate_Click;
            _btnDelete.Click += BtnDelete_Click;
            _btnClear.Click += (s, e) => ClearInputs();

            // Các nút CRUD luôn bám mép phải khi cửa sổ co giãn
            pnlForm.Resize += (s, e) =>
            {
                int left = Math.Max(1018, pnlForm.Width - 185 - 20);
                _btnAdd.Left = left;
                _btnUpdate.Left = left;
                _btnDelete.Left = left;
                _btnClear.Left = left;
            };

            var lblNote = new Label
            {
                Text = "* Bấm chọn một dòng phim ở bảng bên dưới để chỉnh sửa hoặc xóa. Khi thêm mới, Mã phim không được trùng.",
                Bounds = new Rectangle(16, 270, 980, 22),
                ForeColor = CinemaTheme.Muted,
                Font = new Font("Segoe UI", 9f, FontStyle.Italic)
            };
            pnlForm.Controls.Add(lblNote);

            // Khoảng cách giữa form và bảng (add TRƯỚC form để form nằm trên spacer)
            var spacer = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = BgDark };

            _pnlMainContent.Controls.Add(spacer);
            _pnlMainContent.Controls.Add(pnlForm);
        }

        // ================= 3. KHU VỰC TÌM KIẾM + BẢNG =================
        private void BuildGridSection()
        {
            // Khung ngoài chiếm toàn bộ phần còn lại
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg
            };

            // Thanh tìm kiếm ở trên
            var pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = CardBg
            };

            var lblSearch = new Label
            {
                Text = "🔍 Tìm kiếm (Tên / Mã / Thể loại):",
                AutoSize = false,
                Bounds = new Rectangle(16, 12, 265, 28),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _txtSearch.Bounds = new Rectangle(285, 13, 310, 28);
            _txtSearch.Font = new Font("Segoe UI", 9.5f);
            _txtSearch.TextChanged += async (_, _) => await LoadMovieGridAsync(delay: true);

            var lblFilter = new Label
            {
                Text = "Lọc danh sách:",
                AutoSize = false,
                Bounds = new Rectangle(625, 12, 125, 28),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _cboFilterStatus.Bounds = new Rectangle(755, 13, 190, 28);
            _cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboFilterStatus.Font = new Font("Segoe UI", 9.5f);
            _cboFilterStatus.Items.AddRange(new object[] { "Tất cả phim", "Đang chiếu", "Sắp chiếu", "Ngừng chiếu" });
            _cboFilterStatus.SelectedIndex = 0;
            _cboFilterStatus.SelectedIndexChanged += async (_, _) => await LoadMovieGridAsync();

            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(_txtSearch);
            pnlSearch.Controls.Add(lblFilter);
            pnlSearch.Controls.Add(_cboFilterStatus);

            // Vùng chứa grid (có lề). Grid Dock Fill nên thanh cuộn luôn nằm trong vùng nhìn thấy
            var pnlGridHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg,
                Padding = new Padding(16, 0, 16, 16)
            };

            _dgvMovies.Dock = DockStyle.Fill;
            _dgvMovies.ScrollBars = ScrollBars.Both;
            _dgvMovies.BackgroundColor = BgDark;
            _dgvMovies.BorderStyle = BorderStyle.None;
            _dgvMovies.AllowUserToAddRows = false;
            _dgvMovies.AllowUserToDeleteRows = false;
            _dgvMovies.AllowUserToResizeRows = false;
            _dgvMovies.ReadOnly = true;
            _dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvMovies.MultiSelect = false;
            _dgvMovies.RowHeadersVisible = false;
            _dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvMovies.RowTemplate.Height = 34;

            _dgvMovies.EnableHeadersVisualStyles = false;
            _dgvMovies.ColumnHeadersDefaultCellStyle.BackColor = CinemaTheme.TableHeader;
            _dgvMovies.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            _dgvMovies.ColumnHeadersDefaultCellStyle.SelectionBackColor = CinemaTheme.TableHeader;
            _dgvMovies.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeaderText;
            _dgvMovies.GridColor = CinemaTheme.Border;
            _dgvMovies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _dgvMovies.ColumnHeadersHeight = 38;

            _dgvMovies.DefaultCellStyle.BackColor = CinemaTheme.PanelDark;
            _dgvMovies.DefaultCellStyle.ForeColor = Color.White;
            _dgvMovies.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            _dgvMovies.DefaultCellStyle.SelectionBackColor = CinemaTheme.Selection;
            _dgvMovies.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvMovies.AlternatingRowsDefaultCellStyle.BackColor = CinemaTheme.Surface;

            _dgvMovies.Columns.Add("Id", "Mã Phim");
            _dgvMovies.Columns.Add("Title", "Tên Phim");
            _dgvMovies.Columns.Add("Status", "Trạng Thái");
            _dgvMovies.Columns.Add("Genre", "Thể Loại");
            _dgvMovies.Columns.Add("Nation", "Quốc Gia");
            _dgvMovies.Columns.Add("Duration", "Thời Lượng");
            _dgvMovies.Columns.Add("Age", "Độ Tuổi");
            _dgvMovies.Columns.Add("ReleaseDate", "Khởi Chiếu");

            _dgvMovies.Columns["Id"].FillWeight = 55;
            _dgvMovies.Columns["Title"].FillWeight = 140;
            _dgvMovies.Columns["Status"].FillWeight = 85;
            _dgvMovies.Columns["Genre"].FillWeight = 115;
            _dgvMovies.Columns["Nation"].FillWeight = 80;
            _dgvMovies.Columns["Duration"].FillWeight = 70;
            _dgvMovies.Columns["Age"].FillWeight = 55;
            _dgvMovies.Columns["ReleaseDate"].FillWeight = 85;

            _dgvMovies.CellClick += DgvMovies_CellClick;

            pnlGridHost.Controls.Add(_dgvMovies);

            // Thứ tự: Fill add trước, Top add sau
            pnlBottom.Controls.Add(pnlGridHost);
            pnlBottom.Controls.Add(pnlSearch);

            _pnlMainContent.Controls.Add(pnlBottom);
        }

        // ================= XỬ LÝ DỮ LIỆU VỚI DATABASE =================

        private async Task LoadMovieGridAsync(bool delay = false)
        {
            _search?.Cancel();
            using var request = new CancellationTokenSource();
            _search = request;
            try
            {
                if (delay) await Task.Delay(300, request.Token);
                if (request.IsCancellationRequested || IsDisposed || Disposing) return;
                string keyword = _txtSearch.Text.Trim();
                string? filter = _cboFilterStatus.SelectedItem?.ToString();
                if (filter == "Tất cả phim") filter = null;

                var rows = await _searchMovies(keyword, filter, request.Token);
                if (request.IsCancellationRequested || IsDisposed || Disposing) return;
                _currentMovies = rows;
                _dgvMovies.Rows.Clear();

                foreach (var m in _currentMovies)
                {
                    string releaseStr = m.releasedate.HasValue ? m.releasedate.Value.ToString("dd/MM/yyyy") : "";
                    _dgvMovies.Rows.Add(m.id, m.title, m.status, m.genre, m.nation, $"{m.duration} phút", m.age, releaseStr);
                }
            }
            catch (Exception ex)
            {
                if (!request.IsCancellationRequested && !IsDisposed && !Disposing)
                    MessageBox.Show(this, $"Lỗi tải danh sách phim từ database:\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_search == request) _search = null;
            }
        }

        private Task<bool> SaveMovieAsync(Func<bool> save) =>
            RunMovieChangeAsync(() => Task.Run(save));

        private async Task<bool> RunMovieChangeAsync(Func<Task<bool>> save)
        {
            if (_saving) return false;
            _saving = true;
            _search?.Cancel();
            _pnlMainContent.Enabled = _sidebar.Enabled = false;
            try
            {
                if (!await save() || IsDisposed || Disposing) return false;
                await LoadMovieGridAsync();
                return !IsDisposed && !Disposing;
            }
            finally
            {
                _saving = false;
                if (!IsDisposed && !Disposing) _pnlMainContent.Enabled = _sidebar.Enabled = true;
            }
        }

        private void DgvMovies_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string selectedId = _dgvMovies.Rows[e.RowIndex].Cells["Id"].Value?.ToString() ?? "";
            var m = _currentMovies.FirstOrDefault(x => x.id.Equals(selectedId, StringComparison.OrdinalIgnoreCase));
            if (m == null) return;

            _txtId.Text = m.id;
            _txtId.ReadOnly = true;
            _txtId.BackColor = Color.FromArgb(239, 228, 217);
            _txtTitle.Text = m.title;
            _txtGenre.Text = m.genre;
            _txtNation.Text = m.nation;
            _numDuration.Value = Math.Clamp(m.duration, 1, 500);
            _cboAge.SelectedItem = _cboAge.Items.Contains(m.age) ? m.age : "P";
            _cboStatus.SelectedItem = _cboStatus.Items.Contains(m.status) ? m.status : "Đang chiếu";
            _dtpRelease.Value = m.releasedate ?? CinemaClock.Today;
            _txtTrailer.Text = m.trailer;
            _pendingPoster = null;
            _txtPosterFile.Text = m.pathposterfile ?? "";
            _txtDescription.Text = m.description ?? "";

            // Hiển thị ảnh poster lên PictureBox
            LoadPreviewImage(m.pathposterfile);
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh Poster phim",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.webp"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _pendingPoster = ImageHelper.SelectImage(ofd.FileName, out var preview);
                _txtPosterFile.Text = Path.GetFileName(ofd.FileName);
                _picPreview.Image?.Dispose();
                _picPreview.Image = preview;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải ảnh: {ex.Message}", "Lỗi ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_txtId.Text))
            {
                MessageBox.Show("Vui lòng làm mới trước khi thêm phim!");
                return;
            }

            if (!ValidateInput(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // SQL Server sẽ tự sinh mã phim
                var newMovie = BuildMovieFromInputs(string.Empty);

                var poster = _pendingPoster;
                if (await SaveMovieAsync(() => _movieDal.Insert(newMovie, poster)))
                {
                    ClearInputs();

                    MessageBox.Show(

                        $"Thêm phim thành công! Mã phim: {newMovie.id}",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phim:\n{ex.Message}",
                    "Lỗi Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            string id = _txtId.Text.Trim();
            if (!_txtId.ReadOnly || string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Vui lòng chọn một bộ phim trong bảng để sửa!", "Chưa chọn phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updatedMovie = BuildMovieFromInputs(id);

                bool stopShowing = updatedMovie.status == "Ngừng chiếu";
                if (stopShowing && MessageBox.Show(this,
                    $"Ngừng chiếu “{updatedMovie.title}” (mã {id})? Phim sẽ ẩn trên trang chủ khách hàng. " +
                    "Hệ thống vẫn giữ lịch chiếu, vé và doanh thu.",
                    "Xác nhận ngừng chiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;

                var poster = _pendingPoster;
                string warning = string.Empty;
                bool saved = await SaveMovieAsync(() => _movieDal.TryUpdate(updatedMovie, poster, out warning));
                if (IsDisposed || Disposing) return;
                if (warning.Length != 0)
                {
                    MessageBox.Show(this, warning, "Chưa cập nhật ngày khởi chiếu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (saved)
                {
                    _pendingPoster = null;
                    _txtPosterFile.Text = updatedMovie.pathposterfile ?? "";
                    MessageBox.Show(this, stopShowing
                        ? "Đã ngừng chiếu. Bạn có thể tìm lại phim bằng bộ lọc Ngừng chiếu."
                        : "Đã cập nhật thông tin phim.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(this, stopShowing
                        ? "Không thể ngừng chiếu. Kiểm tra xem phim còn suất đang chiếu, sắp chiếu hoặc đã bị xóa."
                        : "Phim không còn trong danh sách. Hãy tải lại.",
                        "Chưa cập nhật phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật phim:\n{ex.Message}", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!_txtId.ReadOnly || !int.TryParse(_txtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show(this, "Vui lòng chọn phim cần xóa.", "Chưa chọn phim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (await RunMovieChangeAsync(() => ConfirmAndDeleteMovieAsync(id)))
                {
                    ClearInputs();
                    MessageBox.Show(this, "Đã xóa phim.", "Đã xóa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, $"Không thể hoàn tất thao tác xóa phim.\n{ex.Message}",
                        "Lỗi xóa phim", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<bool> ConfirmAndDeleteMovieAsync(int id)
        {
            var plan = await Task.Run(() => _movieDal.PreviewDelete(id));
            if (IsDisposed || Disposing) return false;
            if (plan == null)
            {
                ClearInputs();
                MessageBox.Show(this, "Phim không còn trong danh sách.", "Không tìm thấy phim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadMovieGridAsync();
                return false;
            }
            if (!plan.CanDelete)
            {
                string reason = plan.Tickets > 0
                    ? $"Phim đã bán {plan.Tickets} vé. Cần giữ lịch sử vé và doanh thu. " +
                      "Khi không còn suất đang hoặc sắp chiếu, bạn có thể chọn Ngừng chiếu."
                    : $"Còn {plan.Active} suất đang hoặc sắp chiếu. Hãy hủy các suất chưa bắt đầu " +
                      "hoặc đợi suất đang chiếu kết thúc.";
                MessageBox.Show(this, reason, $"Không thể xóa phim “{plan.Title}”",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string detail = plan.Cancelled + plan.Ended == 0
                ? "Phim chưa có lịch chiếu."
                : $"Sẽ xóa kèm {plan.Cancelled} suất đã hủy và {plan.Ended} suất đã kết thúc. Các suất này chưa bán vé.";
            if (MessageBox.Show(this,
                $"Xóa vĩnh viễn phim “{plan.Title}” (mã {id})?\n{detail}\nThao tác này không thể hoàn tác.",
                "Xác nhận xóa phim", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return false;

            bool deleted = await Task.Run(() => _movieDal.Delete(plan));
            if (!deleted && !IsDisposed && !Disposing)
            {
                MessageBox.Show(this, "Thông tin phim, lịch chiếu hoặc vé đã thay đổi. Hãy kiểm tra lại trước khi xóa.",
                    "Chưa xóa phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadMovieGridAsync();
            }
            return deleted;
        }

        // Gom code tạo đối tượng Movie từ form để dùng chung cho Thêm / Sửa
        private Movie BuildMovieFromInputs(string id)
        {
            return new Movie
            {
                id = id,
                title = _txtTitle.Text.Trim(),
                genre = _txtGenre.Text.Trim(),
                nation = _txtNation.Text.Trim(),
                duration = (int)_numDuration.Value,
                age = _cboAge.SelectedItem?.ToString() ?? "P",
                trailer = _txtTrailer.Text.Trim(),
                pathposterfile = _txtPosterFile.Text.Trim(),
                releasedate = _dtpRelease.Value.Date, // Luôn truyền ngày vì cột NgayKhoiChieu là NOT NULL
                status = _cboStatus.SelectedItem?.ToString() ?? "Đang chiếu",
                description = _txtDescription.Text.Trim()
            };
        }

        private void ClearInputs()
        {
            _txtId.ReadOnly = true;
            _txtId.BackColor = Color.FromArgb(239, 228, 217);
            _txtId.Clear();
            _txtTitle.Clear();
            _txtGenre.Clear();
            _txtNation.Clear();
            _numDuration.Value = 120;
            _cboAge.SelectedIndex = 0;
            _cboStatus.SelectedIndex = 0;
            _dtpRelease.Value = CinemaClock.Today;
            _txtTrailer.Clear();
            _pendingPoster = null;
            _txtPosterFile.Clear();
            _txtDescription.Clear();
            _picPreview.Image?.Dispose();
            _picPreview.Image = null;
            _dgvMovies.ClearSelection();
            _txtId.Focus();
        }

        private bool ValidateInput(out string message)
        {
            if (string.IsNullOrWhiteSpace(_txtTitle.Text))
            {
                message = "Vui lòng nhập tên phim!";
                return false;
            }

            if (_txtTitle.Text.Trim().Length > 200)
            {
                message = "Tên phim không được quá 200 ký tự!";
                return false;
            }

            message = string.Empty;
            return true;
        }

        private void LoadPreviewImage(string? fileName)
        {
            _picPreview.Image?.Dispose();
            _picPreview.Image = ImageHelper.LoadPoster(fileName, 720);
        }

        // ================= HÀM TIỆN ÍCH UI =================

        private static void AddFieldLabel(Control parent, string text, int x, int y, int width)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                AutoSize = false,
                Bounds = new Rectangle(x, y, width, 26),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            });
        }

        private static void AddStyledTextBox(Control parent, TextBox txt, int x, int y, int width)
        {
            txt.Bounds = new Rectangle(x, y, width, 28);
            txt.Font = new Font("Segoe UI", 9.5f);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(txt);
        }

        private static void ConfigureActionButton(Control parent, Button btn, string text, Color bg, Color fg, Rectangle bounds)
        {
            btn.Text = text;
            btn.Bounds = bounds;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            parent.Controls.Add(btn);
        }

        private bool CanLeavePage() => !_saving && _activePage is not { Enabled: false }
            && (_activePage is not frmPhongChieu rooms || rooms.ConfirmDiscard())
            && (_activePage is not frmDichVu snacks || snacks.ConfirmDiscard());

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && !CanLeavePage()) e.Cancel = true;
        }

        private void _sidebar_MenuItemClicked(string key)
        {
            try
            {
                if (key == _activeKey || _activePage is { Enabled: false }) return;
                if (key is "MOVIES" or "SHOWTIMES" or "THEATERS" or "SERVICES" or "TICKETS" or "USERS")
                {
                    if (!CanLeavePage()) return;
                    Form next = key switch
                    {
                        "THEATERS" => new frmPhongChieu(_session),
                        "SHOWTIMES" => new FormManagerSchedule(_session),
                        "SERVICES" => new frmDichVu(_session.Services),
                        "TICKETS" => new frmThongKe(),
                        "USERS" => new frmKhachHang(),
                        _ => null
                    };
                    SuspendLayout();
                    try
                    {
                        _activePage?.Dispose();
                        _activePage = next;
                        _activeKey = key;
                        _pnlMainContent.Visible = next == null;
                        Text = next?.Text ?? MoviesTitle;
                        if (next != null)
                        {
                            next.TopLevel = false;
                            next.FormBorderStyle = FormBorderStyle.None;
                            next.MinimumSize = Size.Empty;
                            next.Dock = DockStyle.Fill;
                            if (next is CinemaForm page)
                                page.BackRequested += () => _sidebar_MenuItemClicked("MOVIES");
                            Controls.Add(next);
                            next.BringToFront();
                            next.Show();
                        }
                    }
                    finally { ResumeLayout(true); }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally { _sidebar.SetActiveItem(_activeKey); }
        }
    }
}
