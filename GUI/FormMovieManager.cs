using Cinema.FuntionHelper;
using Cinema.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Cinema
{
    public class FormMovieManager : System.Windows.Forms.Form
    {
        // Bảng màu đồng bộ giao diện Cinestar
        private static readonly Color BgDark = Color.FromArgb(17, 23, 42);
        private static readonly Color CardBg = Color.FromArgb(28, 34, 62);
        private static readonly Color PurpleBg = Color.FromArgb(44, 34, 85);
        private static readonly Color AccentYellow = Color.FromArgb(243, 234, 40);
        private static readonly Color AccentOrange = Color.FromArgb(243, 112, 33);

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

        public FormMovieManager()
        {
            Text = "Quản Lý Danh Sách Phim - Cinestar";
            Size = new Size(1280, 760);
            MinimumSize = new Size(1180, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgDark;
            DoubleBuffered = true;

            SuspendLayout();
            BuildHeaderBar();
            BuildInputSection();
            BuildGridSection();
            ResumeLayout(true);

            LoadMovieGrid();
        }

        // 1. Thanh tiêu đề trên cùng
        private void BuildHeaderBar()
        {
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = PurpleBg,
                Padding = new Padding(24, 0, 24, 0)
            };

            var lblTitle = new Label
            {
                Text = "🎬  QUẢN LÝ PHIM (THÊM - XÓA - SỬA)",
                ForeColor = AccentYellow,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 14)
            };

            var btnClose = new Button
            {
                Text = "← Quay lại trang chủ",
                Size = new Size(185, 34),
                Location = new Point(1055, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = BgDark,
                ForeColor = AccentYellow,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = AccentYellow;
            btnClose.Click += (s, e) => this.Close();

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnClose);
            Controls.Add(pnlTop);
        }

        // 2. Khu vực nhập thông tin phim + Xem trước Poster + Nút CRUD
        private void BuildInputSection()
        {
            var pnlForm = new Panel
            {
                Location = new Point(24, 72),
                Size = new Size(1216, 305),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBg
            };

            // Cột 1 (X = 20)
            AddFieldLabel(pnlForm, "Mã phim (*):", 20, 16);
            StyleTextBox(_txtId, 130, 13, 210);

            AddFieldLabel(pnlForm, "Tên phim (*):", 20, 54);
            StyleTextBox(_txtTitle, 130, 51, 210);

            AddFieldLabel(pnlForm, "Thể loại:", 20, 92);
            StyleTextBox(_txtGenre, 130, 89, 210);

            AddFieldLabel(pnlForm, "Quốc gia:", 20, 130);
            StyleTextBox(_txtNation, 130, 127, 210);

            AddFieldLabel(pnlForm, "Trạng thái:", 20, 168);
            _cboStatus.Bounds = new Rectangle(130, 165, 210, 28);
            _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboStatus.Font = new Font("Segoe UI", 10f);
            _cboStatus.Items.AddRange(new object[] { "Đang chiếu", "Sắp chiếu" });
            _cboStatus.SelectedIndex = 0;
            pnlForm.Controls.Add(_cboStatus);

            // Cột 2 (X = 375)
            AddFieldLabel(pnlForm, "Thời lượng (phút):", 375, 16);
            _numDuration.Bounds = new Rectangle(510, 13, 110, 28);
            _numDuration.Font = new Font("Segoe UI", 10f);
            _numDuration.Minimum = 1;
            _numDuration.Maximum = 500;
            _numDuration.Value = 120;
            pnlForm.Controls.Add(_numDuration);

            AddFieldLabel(pnlForm, "Độ tuổi:", 640, 16);
            _cboAge.Bounds = new Rectangle(705, 13, 85, 28);
            _cboAge.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboAge.Font = new Font("Segoe UI", 10f);
            _cboAge.Items.AddRange(new object[] { "P", "K", "T13", "T16", "T18" });
            _cboAge.SelectedIndex = 0;
            pnlForm.Controls.Add(_cboAge);

            AddFieldLabel(pnlForm, "Ngày khởi chiếu:", 375, 54);
            _dtpRelease.Bounds = new Rectangle(510, 51, 280, 28);
            _dtpRelease.Font = new Font("Segoe UI", 10f);
            _dtpRelease.Format = DateTimePickerFormat.Custom;
            _dtpRelease.CustomFormat = "dd/MM/yyyy";
            pnlForm.Controls.Add(_dtpRelease);

            AddFieldLabel(pnlForm, "Link Trailer:", 375, 92);
            StyleTextBox(_txtTrailer, 510, 89, 280);

            AddFieldLabel(pnlForm, "File Poster:", 375, 130);
            StyleTextBox(_txtPosterFile, 510, 127, 195);
            _txtPosterFile.ReadOnly = true;

            var btnBrowse = new Button
            {
                Text = "Chọn ảnh",
                Bounds = new Rectangle(710, 126, 80, 29),
                FlatStyle = FlatStyle.Flat,
                BackColor = PurpleBg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBrowse.FlatAppearance.BorderColor = AccentYellow;
            btnBrowse.Click += BtnBrowse_Click;
            pnlForm.Controls.Add(btnBrowse);

            AddFieldLabel(pnlForm, "Mô tả nội dung:", 375, 168);
            _txtDescription.Bounds = new Rectangle(510, 165, 280, 68);
            _txtDescription.Font = new Font("Segoe UI", 9.5f);
            _txtDescription.Multiline = true;
            _txtDescription.ScrollBars = ScrollBars.Vertical;
            _txtDescription.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(_txtDescription);

            // Cột 3: Khung xem trước Poster (X = 825)
            _picPreview.Bounds = new Rectangle(825, 15, 155, 220);
            _picPreview.BackColor = BgDark;
            _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            _picPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(_picPreview);

            var lblPreviewHint = new Label
            {
                Text = "Xem trước Poster",
                Bounds = new Rectangle(825, 238, 155, 20),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlForm.Controls.Add(lblPreviewHint);

            // Cột 4: Nhóm nút chức năng Thêm / Sửa / Xóa / Làm mới (X = 1010)
            ConfigureActionButton(_btnAdd, "➕  Thêm phim", AccentOrange, Color.White, new Rectangle(1010, 20, 180, 44));
            ConfigureActionButton(_btnUpdate, "✏️  Cập nhật (Sửa)", Color.FromArgb(37, 99, 235), Color.White, new Rectangle(1010, 76, 180, 44));
            ConfigureActionButton(_btnDelete, "🗑️  Xóa phim", Color.FromArgb(220, 38, 38), Color.White, new Rectangle(1010, 132, 180, 44));
            ConfigureActionButton(_btnClear, "🔄  Làm mới form", PurpleBg, AccentYellow, new Rectangle(1010, 188, 180, 44));

            _btnAdd.Click += BtnAdd_Click;
            _btnUpdate.Click += BtnUpdate_Click;
            _btnDelete.Click += BtnDelete_Click;
            _btnClear.Click += (s, e) => ClearInputs();

            // Dòng ghi chú hướng dẫn nhanh
            var lblNote = new Label
            {
                Text = "* Chọn một dòng phim ở bảng bên dưới để chỉnh sửa hoặc xóa. Khi thêm mới, Mã phim không được trùng.",
                Location = new Point(20, 268),
                Size = new Size(950, 22),
                ForeColor = Color.FromArgb(180, 190, 210),
                Font = new Font("Segoe UI", 9f, FontStyle.Italic)
            };
            pnlForm.Controls.Add(lblNote);

            Controls.Add(pnlForm);
        }

        // 3. Khu vực tìm kiếm + Bảng DataGridView
        private void BuildGridSection()
        {
            var pnlBottom = new Panel
            {
                Location = new Point(24, 390),
                Size = new Size(1216, 315),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBg
            };

            var lblSearch = new Label
            {
                Text = "🔍 Tìm kiếm (Tên / Mã / Thể loại):",
                Location = new Point(16, 15),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            _txtSearch.Bounds = new Rectangle(250, 12, 320, 28);
            _txtSearch.Font = new Font("Segoe UI", 10f);
            _txtSearch.TextChanged += (s, e) => LoadMovieGrid();

            var lblFilter = new Label
            {
                Text = "Lọc danh sách:",
                Location = new Point(600, 15),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            _cboFilterStatus.Bounds = new Rectangle(710, 12, 180, 28);
            _cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboFilterStatus.Font = new Font("Segoe UI", 10f);
            _cboFilterStatus.Items.AddRange(new object[] { "Tất cả phim", "Đang chiếu", "Sắp chiếu" });
            _cboFilterStatus.SelectedIndex = 0;
            _cboFilterStatus.SelectedIndexChanged += (s, e) => LoadMovieGrid();

            pnlBottom.Controls.Add(lblSearch);
            pnlBottom.Controls.Add(_txtSearch);
            pnlBottom.Controls.Add(lblFilter);
            pnlBottom.Controls.Add(_cboFilterStatus);

            // Cấu hình DataGridView
            _dgvMovies.Bounds = new Rectangle(16, 52, 1184, 248);
            _dgvMovies.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _dgvMovies.BackgroundColor = BgDark;
            _dgvMovies.BorderStyle = BorderStyle.None;
            _dgvMovies.AllowUserToAddRows = false;
            _dgvMovies.AllowUserToDeleteRows = false;
            _dgvMovies.ReadOnly = true;
            _dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvMovies.MultiSelect = false;
            _dgvMovies.RowHeadersVisible = false;
            _dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvMovies.RowTemplate.Height = 34;

            // Style Header & Dòng dữ liệu
            _dgvMovies.EnableHeadersVisualStyles = false;
            _dgvMovies.ColumnHeadersDefaultCellStyle.BackColor = PurpleBg;
            _dgvMovies.ColumnHeadersDefaultCellStyle.ForeColor = AccentYellow;
            _dgvMovies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            _dgvMovies.ColumnHeadersHeight = 38;

            _dgvMovies.DefaultCellStyle.BackColor = Color.FromArgb(22, 29, 52);
            _dgvMovies.DefaultCellStyle.ForeColor = Color.White;
            _dgvMovies.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            _dgvMovies.DefaultCellStyle.SelectionBackColor = AccentOrange;
            _dgvMovies.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvMovies.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 38, 66);

            _dgvMovies.Columns.Add("Id", "Mã Phim");
            _dgvMovies.Columns.Add("Title", "Tên Phim");
            _dgvMovies.Columns.Add("Status", "Trạng Thái");
            _dgvMovies.Columns.Add("Genre", "Thể Loại");
            _dgvMovies.Columns.Add("Nation", "Quốc Gia");
            _dgvMovies.Columns.Add("Duration", "Thời Lượng");
            _dgvMovies.Columns.Add("Age", "Độ Tuổi");
            _dgvMovies.Columns.Add("ReleaseDate", "Khởi Chiếu");

            _dgvMovies.Columns["Id"].FillWeight = 55;
            _dgvMovies.Columns["Title"].FillWeight = 160;
            _dgvMovies.Columns["Status"].FillWeight = 85;
            _dgvMovies.Columns["Genre"].FillWeight = 115;
            _dgvMovies.Columns["Nation"].FillWeight = 80;
            _dgvMovies.Columns["Duration"].FillWeight = 70;
            _dgvMovies.Columns["Age"].FillWeight = 55;
            _dgvMovies.Columns["ReleaseDate"].FillWeight = 85;

            _dgvMovies.CellClick += DgvMovies_CellClick;

            pnlBottom.Controls.Add(_dgvMovies);
            Controls.Add(pnlBottom);
        }

        // ================= XỬ LÝ DỮ LIỆU & SỰ KIỆN =================

        private void LoadMovieGrid()
        {
            _dgvMovies.Rows.Clear();
            string keyword = _txtSearch.Text.Trim().ToLower();
            string filter = _cboFilterStatus.SelectedItem?.ToString() ?? "Tất cả phim";

            var items = new List<(Movie Movie, string Status)>();

            if (filter == "Tất cả phim" || filter == "Đang chiếu")
            {
                items.AddRange(SampleData.ShowingMovie.Select(m => (m, "Đang chiếu")));
            }
            if (filter == "Tất cả phim" || filter == "Sắp chiếu")
            {
                items.AddRange(SampleData.UpcomingMovie.Select(m => (m, "Sắp chiếu")));
            }

            foreach (var item in items)
            {
                var m = item.Movie;
                bool match = string.IsNullOrEmpty(keyword)
                    || (m.id?.ToLower().Contains(keyword) ?? false)
                    || (m.title?.ToLower().Contains(keyword) ?? false)
                    || (m.genre?.ToLower().Contains(keyword) ?? false);

                if (!match) continue;

                string releaseStr = m.releasedate.HasValue ? m.releasedate.Value.ToString("dd/MM/yyyy") : "Đang chiếu";
                _dgvMovies.Rows.Add(m.id, m.title, item.Status, m.genre, m.nation, $"{m.duration} phút", m.age, releaseStr);
            }
        }

        // Đổ dữ liệu từ dòng được chọn lên form nhập liệu
        private void DgvMovies_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string selectedId = _dgvMovies.Rows[e.RowIndex].Cells["Id"].Value?.ToString() ?? "";
            var found = FindMovieById(selectedId);
            if (found.Movie == null) return;

            var m = found.Movie;
            _txtId.Text = m.id;
            _txtId.ReadOnly = true; // Khóa mã phim khi đang chọn sửa
            _txtTitle.Text = m.title;
            _txtGenre.Text = m.genre;
            _txtNation.Text = m.nation;
            _numDuration.Value = Math.Clamp(m.duration, 1, 500);
            _cboAge.SelectedItem = _cboAge.Items.Contains(m.age) ? m.age : "P";
            _cboStatus.SelectedItem = found.IsUpcoming ? "Sắp chiếu" : "Đang chiếu";
            _dtpRelease.Value = m.releasedate ?? DateTime.Today;
            _txtTrailer.Text = m.trailer;
            _txtPosterFile.Text = m.pathposterfile ?? "";
            _txtDescription.Text = m.description ?? "";

            LoadPreviewImage(m.pathposterfile);
        }

        // Chọn file ảnh poster từ máy và copy vào thư mục Resources/Images của app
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
                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = ImageHelper.ResPath(fileName);
                string? destDir = Path.GetDirectoryName(destPath);

                if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                if (!string.Equals(ofd.FileName, destPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(ofd.FileName, destPath, overwrite: true);
                }

                _txtPosterFile.Text = fileName;
                LoadPreviewImage(fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải ảnh: {ex.Message}", "Lỗi ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // THÊM PHIM MỚI
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = _txtId.Text.Trim();
            if (FindMovieById(id).Movie != null)
            {
                MessageBox.Show($"Mã phim '{id}' đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isUpcoming = _cboStatus.SelectedItem?.ToString() == "Sắp chiếu";
            var newMovie = new Movie(
                id: id,
                title: _txtTitle.Text.Trim(),
                genre: _txtGenre.Text.Trim(),
                nation: _txtNation.Text.Trim(),
                duration: (int)_numDuration.Value,
                age: _cboAge.SelectedItem?.ToString() ?? "P",
                trailer: _txtTrailer.Text.Trim(),
                pathposterfile: _txtPosterFile.Text.Trim(),
                releaseDate: isUpcoming ? _dtpRelease.Value.Date : null,
                description: _txtDescription.Text.Trim()
            );

            if (isUpcoming)
                SampleData.UpcomingMovie.Add(newMovie);
            else
                SampleData.ShowingMovie.Add(newMovie);

            LoadMovieGrid();
            ClearInputs();
            MessageBox.Show("Đã thêm phim mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // CẬP NHẬT (SỬA) PHIM
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            string id = _txtId.Text.Trim();
            var existing = FindMovieById(id);
            if (existing.Movie == null)
            {
                MessageBox.Show("Vui lòng chọn một bộ phim trong bảng để sửa!", "Chưa chọn phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool newIsUpcoming = _cboStatus.SelectedItem?.ToString() == "Sắp chiếu";
            var movie = existing.Movie;

            movie.title = _txtTitle.Text.Trim();
            movie.genre = _txtGenre.Text.Trim();
            movie.nation = _txtNation.Text.Trim();
            movie.duration = (int)_numDuration.Value;
            movie.age = _cboAge.SelectedItem?.ToString() ?? "P";
            movie.trailer = _txtTrailer.Text.Trim();
            movie.pathposterfile = _txtPosterFile.Text.Trim();
            movie.releasedate = newIsUpcoming ? _dtpRelease.Value.Date : null;
            movie.description = _txtDescription.Text.Trim();

            // Nếu người dùng đổi trạng thái từ Đang chiếu <-> Sắp chiếu thì chuyển danh sách
            if (existing.IsUpcoming != newIsUpcoming)
            {
                if (existing.IsUpcoming)
                {
                    SampleData.UpcomingMovie.Remove(movie);
                    SampleData.ShowingMovie.Add(movie);
                }
                else
                {
                    SampleData.ShowingMovie.Remove(movie);
                    SampleData.UpcomingMovie.Add(movie);
                }
            }

            LoadMovieGrid();
            MessageBox.Show("Đã cập nhật thông tin phim!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // XÓA PHIM
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            string id = _txtId.Text.Trim();
            var existing = FindMovieById(id);
            if (existing.Movie == null)
            {
                MessageBox.Show("Vui lòng chọn bộ phim cần xóa trong bảng!", "Chưa chọn phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa phim \"{existing.Movie.title}\" ({id}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            if (existing.IsUpcoming)
                SampleData.UpcomingMovie.Remove(existing.Movie);
            else
                SampleData.ShowingMovie.Remove(existing.Movie);

            LoadMovieGrid();
            ClearInputs();
            MessageBox.Show("Đã xóa phim khỏi danh sách!", "Đã xóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearInputs()
        {
            _txtId.ReadOnly = false;
            _txtId.Clear();
            _txtTitle.Clear();
            _txtGenre.Clear();
            _txtNation.Clear();
            _numDuration.Value = 120;
            _cboAge.SelectedIndex = 0;
            _cboStatus.SelectedIndex = 0;
            _dtpRelease.Value = DateTime.Today;
            _txtTrailer.Clear();
            _txtPosterFile.Clear();
            _txtDescription.Clear();
            _picPreview.Image?.Dispose();
            _picPreview.Image = null;
            _dgvMovies.ClearSelection();
            _txtId.Focus();
        }

        private bool ValidateInput(out string message)
        {
            if (string.IsNullOrWhiteSpace(_txtId.Text))
            {
                message = "Vui lòng nhập Mã phim!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(_txtTitle.Text))
            {
                message = "Vui lòng nhập Tên phim!";
                return false;
            }
            message = string.Empty;
            return true;
        }

        private static (Movie? Movie, bool IsUpcoming) FindMovieById(string id)
        {
            var showing = SampleData.ShowingMovie.FirstOrDefault(m => m.id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (showing != null) return (showing, false);

            var upcoming = SampleData.UpcomingMovie.FirstOrDefault(m => m.id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (upcoming != null) return (upcoming, true);

            return (null, false);
        }

        private void LoadPreviewImage(string? fileName)
        {
            _picPreview.Image?.Dispose();
            _picPreview.Image = null;

            if (string.IsNullOrWhiteSpace(fileName)) return;
            string path = ImageHelper.ResPath(fileName);
            if (!File.Exists(path)) return;

            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms);
                _picPreview.Image = new Bitmap(img);
            }
            catch { }
        }

        // ================= HÀM TIỆN ÍCH UI =================

        private static void AddFieldLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            });
        }

        private void StyleTextBox(TextBox txt, int x, int y, int width)
        {
            txt.Bounds = new Rectangle(x, y, width, 28);
            txt.Font = new Font("Segoe UI", 10f);
            txt.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(txt); // Thêm tạm để khởi tạo handle
            txt.Parent?.Controls.Remove(txt);
            // Được thêm vào pnlForm ngay sau khi gọi
            var pnl = Controls.OfType<Panel>().Last();
            pnl.Controls.Add(txt);
        }

        private static void ConfigureActionButton(Button btn, string text, Color bg, Color fg, Rectangle bounds)
        {
            btn.Text = text;
            btn.Bounds = bounds;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
        }
    }
}