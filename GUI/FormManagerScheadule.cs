using Cinema.Controls;
using Cinema.Model;
using QuanLyRapChieuPhim.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cinema
{
    public class FormManagerScheadule : Form
    {
        private static readonly Color BgDark = Color.FromArgb(17, 23, 42);
        private static readonly Color CardBg = Color.FromArgb(28, 34, 62);
        private static readonly Color PurpleBg = Color.FromArgb(44, 34, 85);
        private static readonly Color AccentYellow = Color.FromArgb(243, 234, 40);
        private static readonly Color AccentOrange = Color.FromArgb(243, 112, 33);

        // Tầng truy xuất dữ liệu SQL Server
        private readonly ShowtimeDAL _showtimeDal = new ShowtimeDAL();
        private readonly MovieDAL _movieDal = new MovieDAL();

        private List<Movie> _movies = new List<Movie>();
        private List<Showtime> _currentShowtimes = new List<Showtime>();

        // Layout chính
        private readonly AdminSidebar _sidebar = new AdminSidebar();
        private readonly Panel _pnlMainContent = new Panel();

        // Controls nhập liệu
        private readonly TextBox _txtMaSuat = new TextBox();
        private readonly ComboBox _cboMovie = new ComboBox();
        private readonly ComboBox _cboRoom = new ComboBox();
        private readonly DateTimePicker _dtpDate = new DateTimePicker();
        private readonly DateTimePicker _dtpStart = new DateTimePicker();
        private readonly DateTimePicker _dtpEnd = new DateTimePicker();
        private readonly NumericUpDown _numPrice = new NumericUpDown();

        // Controls lọc & Bảng dữ liệu
        private readonly ComboBox _cboFilterMovie = new ComboBox();
        private readonly DateTimePicker _dtpFilterDate = new DateTimePicker();
        private readonly CheckBox _chkFilterByDate = new CheckBox();
        private readonly DataGridView _dgvShowtimes = new DataGridView();

        // Nút thao tác CRUD
        private readonly Button _btnAdd = new Button();
        private readonly Button _btnUpdate = new Button();
        private readonly Button _btnDelete = new Button();
        private readonly Button _btnClear = new Button();

        public FormManagerScheadule()
        {
            Text = "Quản Lý Suất Chiếu - Cinestar";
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
            _sidebar.SetActiveItem("SHOWTIMES");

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

            LoadComboBoxData();
            LoadShowtimeGrid();
        }

        // ================= 1. THANH TIÊU ĐỀ =================
        private void BuildHeaderBar()
        {
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = PurpleBg
            };

            var lblTitle = new Label
            {
                Text = "🕒  QUẢN LÝ LỊCH CHIẾU (SUẤT CHIẾU)",
                ForeColor = AccentYellow,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                AutoSize = false,
                Bounds = new Rectangle(24, 12, 650, 34),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnClose = new Button
            {
                Text = "← Quay lại trang chủ",
                Size = new Size(195, 36),
                Location = new Point(1000, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = BgDark,
                ForeColor = AccentYellow,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = AccentYellow;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();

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
                Height = 245,
                BackColor = CardBg
            };

            // --- CỘT 1: Mã suất, Phim, Phòng chiếu, Giá vé ---
            AddFieldLabel(pnlForm, "Mã suất (*):", 20, 18, 130);
            AddStyledTextBox(pnlForm, _txtMaSuat, 155, 17, 250);

            AddFieldLabel(pnlForm, "Chọn phim (*):", 20, 62, 130);
            _cboMovie.Bounds = new Rectangle(155, 61, 250, 28);
            _cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboMovie.Font = new Font("Segoe UI", 9.5f);
            _cboMovie.SelectedIndexChanged += (s, e) => AutoCalculateEndTime();
            pnlForm.Controls.Add(_cboMovie);

            AddFieldLabel(pnlForm, "Phòng chiếu (*):", 20, 106, 130);
            _cboRoom.Bounds = new Rectangle(155, 105, 250, 28);
            _cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboRoom.Font = new Font("Segoe UI", 9.5f);
            pnlForm.Controls.Add(_cboRoom);

            AddFieldLabel(pnlForm, "Giá vé (VNĐ):", 20, 150, 130);
            _numPrice.Bounds = new Rectangle(155, 149, 250, 28);
            _numPrice.Font = new Font("Segoe UI", 9.5f);
            _numPrice.Minimum = 10000;
            _numPrice.Maximum = 1000000;
            _numPrice.Increment = 5000;
            _numPrice.ThousandsSeparator = true;
            _numPrice.Value = 75000;
            pnlForm.Controls.Add(_numPrice);

            // --- CỘT 2: Ngày chiếu, Giờ bắt đầu, Giờ kết thúc ---
            AddFieldLabel(pnlForm, "Ngày chiếu (*):", 440, 18, 150);
            _dtpDate.Bounds = new Rectangle(595, 17, 260, 28);
            _dtpDate.Font = new Font("Segoe UI", 9.5f);
            _dtpDate.Format = DateTimePickerFormat.Custom;
            _dtpDate.CustomFormat = "dd/MM/yyyy";
            pnlForm.Controls.Add(_dtpDate);

            AddFieldLabel(pnlForm, "Giờ bắt đầu (*):", 440, 62, 150);
            _dtpStart.Bounds = new Rectangle(595, 61, 260, 28);
            _dtpStart.Font = new Font("Segoe UI", 9.5f);
            _dtpStart.Format = DateTimePickerFormat.Custom;
            _dtpStart.CustomFormat = "HH:mm";
            _dtpStart.ShowUpDown = true;
            _dtpStart.Value = DateTime.Today.AddHours(18);
            _dtpStart.ValueChanged += (s, e) => AutoCalculateEndTime();
            pnlForm.Controls.Add(_dtpStart);

            AddFieldLabel(pnlForm, "Giờ kết thúc:", 440, 106, 150);
            _dtpEnd.Bounds = new Rectangle(595, 105, 260, 28);
            _dtpEnd.Font = new Font("Segoe UI", 9.5f);
            _dtpEnd.Format = DateTimePickerFormat.Custom;
            _dtpEnd.CustomFormat = "HH:mm";
            _dtpEnd.ShowUpDown = true;
            pnlForm.Controls.Add(_dtpEnd);

            var lblHint = new Label
            {
                Text = "* Giờ kết thúc tự tính = Giờ bắt đầu + Thời lượng phim + 15 phút dọn phòng.",
                Bounds = new Rectangle(440, 150, 480, 26),
                ForeColor = Color.FromArgb(180, 190, 210),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Italic)
            };
            pnlForm.Controls.Add(lblHint);

            var lblNote = new Label
            {
                Text = "* Bấm chọn một dòng suất chiếu ở bảng bên dưới để chỉnh sửa giờ, phòng chiếu hoặc xóa.",
                Bounds = new Rectangle(20, 205, 880, 22),
                ForeColor = Color.FromArgb(180, 190, 210),
                Font = new Font("Segoe UI", 9f, FontStyle.Italic)
            };
            pnlForm.Controls.Add(lblNote);

            // --- CỘT 3: Nhóm 4 nút CRUD ---
            ConfigureActionButton(pnlForm, _btnAdd, "➕  Thêm suất chiếu", AccentOrange, Color.White, new Rectangle(975, 16, 220, 44));
            ConfigureActionButton(pnlForm, _btnUpdate, "✏️  Cập nhật suất", Color.FromArgb(37, 99, 235), Color.White, new Rectangle(975, 70, 220, 44));
            ConfigureActionButton(pnlForm, _btnDelete, "🗑️  Xóa suất chiếu", Color.FromArgb(220, 38, 38), Color.White, new Rectangle(975, 124, 220, 44));
            ConfigureActionButton(pnlForm, _btnClear, "🔄  Làm mới form", PurpleBg, AccentYellow, new Rectangle(975, 178, 220, 44));

            _btnAdd.Click += BtnAdd_Click;
            _btnUpdate.Click += BtnUpdate_Click;
            _btnDelete.Click += BtnDelete_Click;
            _btnClear.Click += (s, e) => ClearInputs();

            // Các nút CRUD luôn bám mép phải khi cửa sổ co giãn
            pnlForm.Resize += (s, e) =>
            {
                int left = Math.Max(975, pnlForm.Width - 220 - 20);
                _btnAdd.Left = left;
                _btnUpdate.Left = left;
                _btnDelete.Left = left;
                _btnClear.Left = left;
            };

            // Khoảng cách giữa form và bảng (add TRƯỚC form để form nằm trên spacer)
            var spacer = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = BgDark };

            _pnlMainContent.Controls.Add(spacer);
            _pnlMainContent.Controls.Add(pnlForm);
        }

        // ================= 3. KHU VỰC LỌC + BẢNG =================
        private void BuildGridSection()
        {
            // Khung ngoài chiếm toàn bộ phần còn lại
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg
            };

            // Thanh lọc ở trên
            var pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = CardBg
            };

            var lblFilterMovie = new Label
            {
                Text = "🎬 Lọc theo phim:",
                Bounds = new Rectangle(20, 14, 150, 28),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _cboFilterMovie.Bounds = new Rectangle(175, 15, 290, 28);
            _cboFilterMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboFilterMovie.Font = new Font("Segoe UI", 9.5f);
            _cboFilterMovie.SelectedIndexChanged += (s, e) => LoadShowtimeGrid();

            _chkFilterByDate.Text = "Lọc theo ngày chiếu:";
            _chkFilterByDate.Bounds = new Rectangle(500, 15, 185, 28);
            _chkFilterByDate.ForeColor = Color.White;
            _chkFilterByDate.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _chkFilterByDate.CheckedChanged += (s, e) =>
            {
                _dtpFilterDate.Enabled = _chkFilterByDate.Checked;
                LoadShowtimeGrid();
            };

            _dtpFilterDate.Bounds = new Rectangle(690, 15, 180, 28);
            _dtpFilterDate.Font = new Font("Segoe UI", 9.5f);
            _dtpFilterDate.Format = DateTimePickerFormat.Custom;
            _dtpFilterDate.CustomFormat = "dd/MM/yyyy";
            _dtpFilterDate.Enabled = false;
            _dtpFilterDate.ValueChanged += (s, e) => LoadShowtimeGrid();

            pnlFilter.Controls.Add(lblFilterMovie);
            pnlFilter.Controls.Add(_cboFilterMovie);
            pnlFilter.Controls.Add(_chkFilterByDate);
            pnlFilter.Controls.Add(_dtpFilterDate);

            // Vùng chứa grid (có lề). Grid Dock Fill nên thanh cuộn luôn nằm trong vùng nhìn thấy
            var pnlGridHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg,
                Padding = new Padding(20, 0, 20, 16)
            };

            _dgvShowtimes.Dock = DockStyle.Fill;
            _dgvShowtimes.ScrollBars = ScrollBars.Both;
            _dgvShowtimes.BackgroundColor = BgDark;
            _dgvShowtimes.BorderStyle = BorderStyle.None;
            _dgvShowtimes.AllowUserToAddRows = false;
            _dgvShowtimes.AllowUserToDeleteRows = false;
            _dgvShowtimes.AllowUserToResizeRows = false;
            _dgvShowtimes.ReadOnly = true;
            _dgvShowtimes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvShowtimes.MultiSelect = false;
            _dgvShowtimes.RowHeadersVisible = false;
            _dgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvShowtimes.RowTemplate.Height = 34;

            _dgvShowtimes.EnableHeadersVisualStyles = false;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.BackColor = PurpleBg;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.ForeColor = AccentYellow;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _dgvShowtimes.ColumnHeadersHeight = 38;

            _dgvShowtimes.DefaultCellStyle.BackColor = Color.FromArgb(22, 29, 52);
            _dgvShowtimes.DefaultCellStyle.ForeColor = Color.White;
            _dgvShowtimes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            _dgvShowtimes.DefaultCellStyle.SelectionBackColor = AccentOrange;
            _dgvShowtimes.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvShowtimes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 38, 66);

            _dgvShowtimes.Columns.Add("MaSuat", "Mã Suất");
            _dgvShowtimes.Columns.Add("TenPhim", "Tên Phim");
            _dgvShowtimes.Columns.Add("TenPhong", "Phòng Chiếu");
            _dgvShowtimes.Columns.Add("NgayChieu", "Ngày Chiếu");
            _dgvShowtimes.Columns.Add("GioBatDau", "Giờ Bắt Đầu");
            _dgvShowtimes.Columns.Add("GioKetThuc", "Giờ Kết Thúc");
            _dgvShowtimes.Columns.Add("GiaVe", "Giá Vé");

            _dgvShowtimes.Columns["MaSuat"].FillWeight = 65;
            _dgvShowtimes.Columns["TenPhim"].FillWeight = 160;
            _dgvShowtimes.Columns["TenPhong"].FillWeight = 115;
            _dgvShowtimes.Columns["NgayChieu"].FillWeight = 85;
            _dgvShowtimes.Columns["GioBatDau"].FillWeight = 75;
            _dgvShowtimes.Columns["GioKetThuc"].FillWeight = 75;
            _dgvShowtimes.Columns["GiaVe"].FillWeight = 85;

            _dgvShowtimes.CellClick += DgvShowtimes_CellClick;

            pnlGridHost.Controls.Add(_dgvShowtimes);

            // Thứ tự: Fill add trước, Top add sau
            pnlBottom.Controls.Add(pnlGridHost);
            pnlBottom.Controls.Add(pnlFilter);

            _pnlMainContent.Controls.Add(pnlBottom);
        }

        // ================= XỬ LÝ DỮ LIỆU VỚI SQL SERVER =================

        private void LoadComboBoxData()
        {
            try
            {
                _movies = _movieDal.GetMovies(null);

                _cboMovie.DataSource = new List<Movie>(_movies);
                _cboMovie.DisplayMember = "title";
                _cboMovie.ValueMember = "id";

                var filterList = new List<Movie> { new Movie { id = "", title = "-- Tất cả các phim --" } };
                filterList.AddRange(_movies);
                _cboFilterMovie.DataSource = filterList;
                _cboFilterMovie.DisplayMember = "title";
                _cboFilterMovie.ValueMember = "id";

                DataTable dtRooms = _showtimeDal.GetRooms();
                _cboRoom.DataSource = dtRooms;
                _cboRoom.DisplayMember = "TenPhong";
                _cboRoom.ValueMember = "MaPhong";

                AutoCalculateEndTime();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục phim/phòng chiếu:\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AutoCalculateEndTime()
        {
            if (_cboMovie.SelectedItem is Movie selectedMovie)
            {
                int totalMinutes = selectedMovie.duration + 15;
                _dtpEnd.Value = _dtpStart.Value.AddMinutes(totalMinutes);
            }
        }

        private void LoadShowtimeGrid()
        {
            try
            {
                _dgvShowtimes.Rows.Clear();
                string? maPhim = _cboFilterMovie.SelectedValue?.ToString();
                if (string.IsNullOrWhiteSpace(maPhim)) maPhim = null;

                DateTime? ngayChieu = _chkFilterByDate.Checked ? _dtpFilterDate.Value.Date : null;

                _currentShowtimes = _showtimeDal.GetShowtimes(maPhim, ngayChieu);

                foreach (var s in _currentShowtimes)
                {
                    _dgvShowtimes.Rows.Add(
                        s.MaSuat,
                        s.TenPhim,
                        s.TenPhong,
                        s.NgayChieu.ToString("dd/MM/yyyy"),
                        s.GioBatDau.ToString(@"hh\:mm"),
                        s.GioKetThuc.ToString(@"hh\:mm"),
                        $"{s.GiaVe:N0} đ"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách suất chiếu:\n{ex.Message}", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvShowtimes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maSuat = _dgvShowtimes.Rows[e.RowIndex].Cells["MaSuat"].Value?.ToString() ?? "";
            var s = _currentShowtimes.FirstOrDefault(x => x.MaSuat.Equals(maSuat, StringComparison.OrdinalIgnoreCase));
            if (s == null) return;

            _txtMaSuat.Text = s.MaSuat;
            _txtMaSuat.ReadOnly = true;
            _txtMaSuat.BackColor = Color.FromArgb(230, 234, 242);
            _cboMovie.SelectedValue = s.MaPhim;
            _cboRoom.SelectedValue = s.MaPhong;
            _dtpDate.Value = s.NgayChieu;
            _dtpStart.Value = DateTime.Today.Add(s.GioBatDau);
            _dtpEnd.Value = DateTime.Today.Add(s.GioKetThuc);
            _numPrice.Value = Math.Clamp(s.GiaVe, _numPrice.Minimum, _numPrice.Maximum);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maSuat = _txtMaSuat.Text.Trim();
                if (_showtimeDal.ExistsId(maSuat))
                {
                    MessageBox.Show($"Mã suất '{maSuat}' đã tồn tại trong cơ sở dữ liệu!", "Trùng mã suất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var model = BuildShowtimeFromInputs(maSuat);
                if (model.GioKetThuc <= model.GioBatDau)
                {
                    MessageBox.Show("Giờ kết thúc phải lớn hơn giờ bắt đầu!", "Sai khung giờ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_showtimeDal.IsRoomConflict(model.MaPhong, model.NgayChieu, model.GioBatDau, model.GioKetThuc))
                {
                    MessageBox.Show("Phòng chiếu này đã có suất khác trùng khung giờ trong ngày!", "Trùng lịch phòng chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_showtimeDal.Insert(model))
                {
                    LoadShowtimeGrid();
                    ClearInputs();
                    MessageBox.Show("Đã thêm suất chiếu mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm suất chiếu:\n{ex.Message}", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            string maSuat = _txtMaSuat.Text.Trim();
            if (!_txtMaSuat.ReadOnly || string.IsNullOrEmpty(maSuat))
            {
                MessageBox.Show("Vui lòng chọn một suất chiếu trong bảng để cập nhật!", "Chưa chọn suất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var model = BuildShowtimeFromInputs(maSuat);
                if (model.GioKetThuc <= model.GioBatDau)
                {
                    MessageBox.Show("Giờ kết thúc phải lớn hơn giờ bắt đầu!", "Sai khung giờ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_showtimeDal.IsRoomConflict(model.MaPhong, model.NgayChieu, model.GioBatDau, model.GioKetThuc, ignoreMaSuat: maSuat))
                {
                    MessageBox.Show("Phòng chiếu này đã có suất khác trùng khung giờ trong ngày!", "Trùng lịch phòng chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_showtimeDal.Update(model))
                {
                    LoadShowtimeGrid();
                    MessageBox.Show("Đã cập nhật suất chiếu xuống SQL Server!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật suất chiếu:\n{ex.Message}", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            string maSuat = _txtMaSuat.Text.Trim();
            if (!_txtMaSuat.ReadOnly || string.IsNullOrEmpty(maSuat))
            {
                MessageBox.Show("Vui lòng chọn suất chiếu cần xóa trong bảng!", "Chưa chọn suất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa suất chiếu '{maSuat}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (_showtimeDal.Delete(maSuat))
                {
                    LoadShowtimeGrid();
                    ClearInputs();
                    MessageBox.Show("Đã xóa suất chiếu khỏi database!", "Đã xóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xóa suất chiếu (có thể đã có vé được đặt):\n{ex.Message}",
                    "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput(out string message)
        {
            if (string.IsNullOrWhiteSpace(_txtMaSuat.Text))
            {
                message = "Vui lòng nhập Mã suất chiếu (ví dụ: SC01)!";
                return false;
            }
            if (_cboMovie.SelectedValue == null)
            {
                message = "Vui lòng chọn Phim!";
                return false;
            }
            if (_cboRoom.SelectedValue == null)
            {
                message = "Vui lòng chọn Phòng chiếu!";
                return false;
            }
            message = string.Empty;
            return true;
        }

        private Showtime BuildShowtimeFromInputs(string maSuat) => new Showtime
        {
            MaSuat = maSuat,
            MaPhim = _cboMovie.SelectedValue?.ToString() ?? "",
            MaPhong = _cboRoom.SelectedValue?.ToString() ?? "",
            NgayChieu = _dtpDate.Value.Date,
            GioBatDau = new TimeSpan(_dtpStart.Value.Hour, _dtpStart.Value.Minute, 0),
            GioKetThuc = new TimeSpan(_dtpEnd.Value.Hour, _dtpEnd.Value.Minute, 0),
            GiaVe = _numPrice.Value
        };

        private void ClearInputs()
        {
            _txtMaSuat.ReadOnly = false;
            _txtMaSuat.BackColor = Color.White;
            _txtMaSuat.Clear();
            if (_cboMovie.Items.Count > 0) _cboMovie.SelectedIndex = 0;
            if (_cboRoom.Items.Count > 0) _cboRoom.SelectedIndex = 0;
            _dtpDate.Value = DateTime.Today;
            _dtpStart.Value = DateTime.Today.AddHours(18);
            AutoCalculateEndTime();
            _numPrice.Value = 75000;
            _dgvShowtimes.ClearSelection();
            _txtMaSuat.Focus();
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

        private void _sidebar_MenuItemClicked(string key)
        {
            switch (key)
            {
                case "HOME":
                    // Đang ở trang chủ -> làm mới lại danh sách
                    break;

                case "MOVIES":
                    MovieManagerForm frmmovie = new MovieManagerForm();
                    frmmovie.ShowDialog();
                    this.Close();
                    break;

                case "SHOWTIMES":
                    return;

                case "THEATERS":
                case "TICKETS":
                case "USERS":
                    MessageBox.Show($"Đang mở chức năng: {key} (Gắn form quản lý tương ứng của nhóm vào đây)",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _sidebar.SetActiveItem("HOME");
                    break;
            }
        }
    }
}
