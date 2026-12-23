#nullable enable
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;
using Cinema.GUI.Forms.SqlServer;

namespace Cinema
{
    internal sealed class FormManagerSchedule : CinemaForm
    {
        private static readonly Color BgDark = CinemaTheme.Background;
        private static readonly Color CardBg = CinemaTheme.Surface;
        private static readonly Color HeaderBg = CinemaTheme.Header;
        private static readonly Color HeaderText = CinemaTheme.Text;
        private static readonly Color ActionColor = CinemaTheme.Primary;

        private readonly LichChieuBUS _showtimes;
        private List<CinemaShowtimeDTO> _rows = [];
        private CinemaShowtimeDTO? _editing;
        private DateTime? _previewEnd;
        private bool _ready;
        private DateTime _serverTimeAtLoad;

        // Layout chính
        private readonly Panel _pnlMainContent = new Panel();

        // Controls nhập liệu
        private readonly TextBox _txtMaSuat = new TextBox();
        private readonly ComboBox _cboMovie = new ComboBox();
        private readonly ComboBox _cboRoom = new ComboBox();
        private readonly DateTimePicker _dtpDate = new DateTimePicker();
        private readonly DateTimePicker _dtpStart = new DateTimePicker();
        private readonly Label _scheduleHint = new Label();
        private readonly TextBox _txtEnd = new TextBox();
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

        internal FormManagerSchedule(CinemaSession session)
        {
            if (!session.IsAdmin)
                throw new UnauthorizedAccessException("Bạn không có quyền xếp lịch.");
            _showtimes = session.Showtimes;
            SuspendLayout();
            Text = "Quản Lý Suất Chiếu - Cinestar";
            Size = new Size(1480, 780);
            MinimumSize = new Size(800, 530);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgDark;
            DoubleBuffered = true;
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;

            var viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            _pnlMainContent.Size = new Size(1240, 710);
            _pnlMainContent.MinimumSize = new Size(1140, 540);
            viewport.Controls.Add(_pnlMainContent);
            viewport.Resize += (_, _) => _pnlMainContent.Size = viewport.ClientSize;
            _pnlMainContent.BackColor = BgDark;
            _pnlMainContent.AutoScroll = false;

            // 3. Xây dựng giao diện.
            // Control add SAU sẽ được dock TRƯỚC (nằm trên cùng), nên thứ tự phải là:
            // Grid (Fill) -> Form nhập liệu (Top) -> Header (Top)
            BuildGridSection();
            BuildInputSection();
            BuildHeaderBar();

            Controls.Add(viewport);

            ResumeLayout(true);

            Shown += async (_, _) =>
            {
                if (await Work(_showtimes.Today, today => _dtpFilterDate.Value = today))
                    await Reload();
            };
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
                Text = "🕒  QUẢN LÝ LỊCH CHIẾU (SUẤT CHIẾU)",
                ForeColor = HeaderText,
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
                ForeColor = HeaderText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = CinemaTheme.Muted;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => ReturnToMenu();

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
                Width = 1240,
                BackColor = CardBg
            };

            // --- CỘT 1: Mã suất, Phim, Phòng chiếu, Giá vé ---
            AddFieldLabel(pnlForm, "Mã suất:", 20, 18, 130);
            AddStyledTextBox(pnlForm, _txtMaSuat, 155, 17, 250);
            _txtMaSuat.ReadOnly = true;
            _txtMaSuat.PlaceholderText = "Tự động";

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
            _numPrice.DecimalPlaces = 2;
            _numPrice.Minimum = 0.01m;
            _numPrice.Maximum = 9_999_999_999_999_999.99m;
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
            _dtpDate.ValueChanged += (_, _) => AutoCalculateEndTime();
            pnlForm.Controls.Add(_dtpDate);

            AddFieldLabel(pnlForm, "Giờ bắt đầu (*):", 440, 62, 150);
            _dtpStart.Bounds = new Rectangle(595, 61, 260, 28);
            _dtpStart.Font = new Font("Segoe UI", 9.5f);
            _dtpStart.Format = DateTimePickerFormat.Custom;
            _dtpStart.CustomFormat = "HH:mm";
            _dtpStart.ShowUpDown = true;
            _dtpStart.Value = CinemaClock.Today.AddHours(18);
            _dtpStart.ValueChanged += (s, e) => AutoCalculateEndTime();
            pnlForm.Controls.Add(_dtpStart);

            AddFieldLabel(pnlForm, "Giờ kết thúc:", 440, 106, 150);
            AddStyledTextBox(pnlForm, _txtEnd, 595, 105, 260);
            _txtEnd.ReadOnly = true;

            _scheduleHint.Bounds = new Rectangle(440, 150, 455, 44);
            _scheduleHint.Font = new Font("Segoe UI", 8.8f, FontStyle.Italic);
            pnlForm.Controls.Add(_scheduleHint);

            var lblNote = new Label
            {
                Text = "Trạng thái tính theo giờ khi tải danh sách. Chỉ sửa hoặc hủy suất sắp chiếu chưa bán vé. Bấm Làm mới form để thêm suất.",
                Bounds = new Rectangle(20, 205, 880, 22),
                ForeColor = CinemaTheme.Muted,
                Font = new Font("Segoe UI", 9f, FontStyle.Italic)
            };
            pnlForm.Controls.Add(lblNote);

            // --- CỘT 3: Nhóm 4 nút CRUD ---
            ConfigureActionButton(pnlForm, _btnAdd, "➕  Thêm suất chiếu", ActionColor, Color.White, new Rectangle(1000, 16, 220, 44));
            ConfigureActionButton(pnlForm, _btnUpdate, "✏️  Cập nhật suất", Color.FromArgb(21, 105, 82), Color.White, new Rectangle(1000, 70, 220, 44));
            ConfigureActionButton(pnlForm, _btnDelete, "🗑️  Hủy suất chiếu", Color.FromArgb(117, 42, 59), Color.White, new Rectangle(1000, 124, 220, 44));
            ConfigureActionButton(pnlForm, _btnClear, "🔄  Làm mới form", CinemaTheme.Raised, HeaderText, new Rectangle(1000, 178, 220, 44));

            _btnUpdate.Enabled = _btnDelete.Enabled = _btnAdd.Enabled = false;
            _btnAdd.Click += async (_, _) => await SaveShowtime();
            _btnUpdate.Click += async (_, _) => await SaveShowtime();
            _btnDelete.Click += async (_, _) => await CancelShowtime();
            _btnClear.Click += async (_, _) => await Reload();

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
            _cboFilterMovie.SelectedIndexChanged += (_, _) => ApplyFilter();

            _chkFilterByDate.Text = "Lọc theo ngày chiếu:";
            _chkFilterByDate.Bounds = new Rectangle(500, 15, 185, 28);
            _chkFilterByDate.ForeColor = Color.White;
            _chkFilterByDate.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _chkFilterByDate.CheckedChanged += async (_, _) =>
            {
                _dtpFilterDate.Enabled = _chkFilterByDate.Checked;
                if (_ready) await Reload();
            };

            _dtpFilterDate.Bounds = new Rectangle(690, 15, 180, 28);
            _dtpFilterDate.Font = new Font("Segoe UI", 9.5f);
            _dtpFilterDate.Format = DateTimePickerFormat.Custom;
            _dtpFilterDate.CustomFormat = "dd/MM/yyyy";
            _dtpFilterDate.Enabled = false;
            _dtpFilterDate.ValueChanged += async (_, _) =>
            {
                if (_ready && _chkFilterByDate.Checked) await Reload();
            };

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
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.BackColor = CinemaTheme.TableHeader;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.SelectionBackColor = CinemaTheme.TableHeader;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeaderText;
            _dgvShowtimes.GridColor = CinemaTheme.Border;
            _dgvShowtimes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _dgvShowtimes.ColumnHeadersHeight = 38;

            _dgvShowtimes.DefaultCellStyle.BackColor = CinemaTheme.PanelDark;
            _dgvShowtimes.DefaultCellStyle.ForeColor = Color.White;
            _dgvShowtimes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            _dgvShowtimes.DefaultCellStyle.SelectionBackColor = CinemaTheme.Selection;
            _dgvShowtimes.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvShowtimes.AlternatingRowsDefaultCellStyle.BackColor = CinemaTheme.Surface;

            _dgvShowtimes.AutoGenerateColumns = false;
            _dgvShowtimes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _dgvShowtimes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AddColumn(nameof(CinemaShowtimeDTO.Id), "Mã suất", 65);
            AddColumn(nameof(CinemaShowtimeDTO.Movie), "Tên phim", 175);
            AddColumn(nameof(CinemaShowtimeDTO.Room), "Phòng chiếu", 105);
            AddColumn(nameof(CinemaShowtimeDTO.Start), "Ngày chiếu", 90, "dd/MM/yyyy");
            AddColumn(nameof(CinemaShowtimeDTO.Start), "Bắt đầu", 70, "HH:mm");
            AddColumn(nameof(CinemaShowtimeDTO.End), "Kết thúc", 70, "HH:mm");
            AddColumn(nameof(CinemaShowtimeDTO.BasePrice), "Giá vé", 90, "#,##0.##");
            AddColumn(nameof(CinemaShowtimeDTO.Status), "Trạng thái", 100);
            AddColumn(nameof(CinemaShowtimeDTO.SoldSeats), "Vé bán", 60);
            _dgvShowtimes.SelectionChanged += (_, _) => LoadSelection();

            pnlGridHost.Controls.Add(_dgvShowtimes);

            // Thứ tự: Fill add trước, Top add sau
            pnlBottom.Controls.Add(pnlGridHost);
            pnlBottom.Controls.Add(pnlFilter);

            _pnlMainContent.Controls.Add(pnlBottom);
        }

        private void AddColumn(string property, string title, float weight, string format = "")
        {
            _dgvShowtimes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = title,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Format = format }
            });
        }

        private async Task Reload(int? movieId = null)
        {
            _ready = false;
            var day = _dtpFilterDate.Value.Date;
            bool byDate = _chkFilterByDate.Checked;
            int filter = movieId ?? (_cboFilterMovie.SelectedItem as CinemaMovieDTO)?.Id ?? 0;
            ClearInputs();
            _dgvShowtimes.DataSource = null;
            if (!await Work(() => (
                Movies: _showtimes.GetMovies(),
                Rooms: _showtimes.GetAvailableRooms(),
                Rows: byDate ? _showtimes.GetForDay(day) : _showtimes.GetAll(),
                Now: _showtimes.ServerNow()), data =>
            {
                _rows = data.Rows;
                _serverTimeAtLoad = data.Now;
                _cboMovie.DisplayMember = nameof(CinemaMovieDTO.Name);
                _cboMovie.ValueMember = nameof(CinemaMovieDTO.Id);
                _cboMovie.DataSource = data.Movies;
                _cboRoom.DisplayMember = nameof(CinemaRoomDTO.Name);
                _cboRoom.ValueMember = nameof(CinemaRoomDTO.Id);
                _cboRoom.DataSource = data.Rooms;
                // Lọc được cả phim chưa có suất trong ngày và phim ngừng chiếu có lịch cũ.
                var history = _rows.DistinctBy(row => row.MovieId)
                    .Select(row => new CinemaMovieDTO { Id = row.MovieId, Name = row.Movie });
                var options = data.Movies.UnionBy(history, movie => movie.Id)
                    .OrderBy(movie => movie.Name).ThenBy(movie => movie.Id).ToList();
                options.Insert(0, new CinemaMovieDTO { Name = "Tất cả phim" });
                _cboFilterMovie.DisplayMember = nameof(CinemaMovieDTO.Name);
                _cboFilterMovie.ValueMember = nameof(CinemaMovieDTO.Id);
                _cboFilterMovie.DataSource = options;
                _cboFilterMovie.SelectedValue = options.Any(m => m.Id == filter) ? filter : 0;
            }))
            {
                _rows = [];
                return;
            }
            _ready = true;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!_ready) return;
            _ready = false;
            _dgvShowtimes.DataSource = _cboFilterMovie.SelectedItem is CinemaMovieDTO { Id: > 0 } movie
                ? _rows.Where(row => row.MovieId == movie.Id).ToList() : _rows;
            _dgvShowtimes.CurrentCell = null;
            _dgvShowtimes.ClearSelection();
            _ready = true;
            ClearInputs();
        }

        private void ClearInputs()
        {
            _editing = null;
            _txtMaSuat.Clear();
            if (_ready && _cboFilterMovie.SelectedItem is CinemaMovieDTO { Id: > 0 } filter)
                _cboMovie.SelectedValue = filter.Id;
            else if (_cboMovie.Items.Count > 0)
                _cboMovie.SelectedIndex = 0;
            if (_cboRoom.Items.Count > 0) _cboRoom.SelectedIndex = 0;
            _dtpDate.Value = _dtpFilterDate.Value.Date;
            _dtpStart.Value = _dtpDate.Value.AddHours(18);
            _numPrice.Value = 75000;
            _btnUpdate.Enabled = _btnDelete.Enabled = false;
            _btnAdd.Enabled = _ready && _cboMovie.Items.Count > 0 && _cboRoom.Items.Count > 0;
            AutoCalculateEndTime();
        }

        private void LoadSelection()
        {
            if (!_ready || _dgvShowtimes.SelectedRows.Count == 0 ||
                _dgvShowtimes.SelectedRows[0].DataBoundItem is not CinemaShowtimeDTO row)
                return;

            _editing = row;
            _txtMaSuat.Text = row.Id.ToString();
            _cboMovie.SelectedValue = row.MovieId;
            _cboRoom.SelectedValue = row.RoomId;
            _dtpDate.Value = row.Start.Date;
            _dtpStart.Value = row.Start;
            AutoCalculateEndTime(row.End);
            _numPrice.Value = row.BasePrice;
            _btnAdd.Enabled = false;
            _btnUpdate.Enabled = _btnDelete.Enabled = CanManage(row);
        }

        private bool CanManage(CinemaShowtimeDTO row)
        {
            return row is { Status: "Sắp chiếu", SoldSeats: 0 } && row.Start > _serverTimeAtLoad;
        }

        private DateTime ReadStart() => _dtpDate.Value.Date
            .AddHours(_dtpStart.Value.Hour).AddMinutes(_dtpStart.Value.Minute);

        private void AutoCalculateEndTime(DateTime? savedEnd = null)
        {
            var movie = _cboMovie.SelectedItem as CinemaMovieDTO;
            var start = ReadStart();
            bool tooEarly = movie?.StartsBeforeRelease(start) == true;
            _scheduleHint.ForeColor = tooEarly ? CinemaTheme.Accent : CinemaTheme.Muted;
            _scheduleHint.Text = movie == null ? "Chọn phim để xem ngày khởi chiếu."
                : tooEarly ? $"Ngày chiếu quá sớm. Chọn từ {movie.ReleaseDate:dd/MM/yyyy}."
                : $"Khởi chiếu ngày {movie.ReleaseDate:dd/MM/yyyy}. Dành {LichChieuBUS.CleanupMinutes} phút dọn phòng sau suất.";
            try
            {
                // Khi chọn dòng, giữ đúng giờ đã lưu kể cả với phim đã ngừng chiếu.
                _previewEnd = savedEnd ?? (movie == null ? null : LichChieuBUS.CalculateEnd(start, movie.DurationMinutes));
                _txtEnd.Text = _previewEnd?.ToString("dd/MM/yyyy HH:mm") ?? "—";
            }
            catch (ArgumentException)
            {
                _previewEnd = null;
                _txtEnd.Text = "Thời gian ngoài phạm vi";
            }
        }

        private async Task SaveShowtime()
        {
            if (_cboMovie.SelectedItem is not CinemaMovieDTO movie || _cboRoom.SelectedItem is not CinemaRoomDTO room)
            {
                MessageBox.Show(this, "Chọn phim Đang chiếu hoặc Sắp chiếu và phòng hoạt động có sơ đồ ghế.");
                return;
            }
            int id = _editing?.Id ?? 0;
            if (_previewEnd is not DateTime end)
            {
                MessageBox.Show(this, "Kiểm tra lại giờ bắt đầu và thời lượng phim.");
                return;
            }
            var start = ReadStart();
            var price = _numPrice.Value;
            string warning = string.Empty;
            if (!await Work(() => _showtimes.Save(id, movie.Id, room.Id, start, end, price), result => warning = result)
                || IsDisposed || Disposing)
                return;
            if (warning.Length != 0)
            {
                MessageBox.Show(this, warning, "Chưa lưu suất chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _ready = false;
            _dtpFilterDate.Value = start.Date;
            await Reload(_cboFilterMovie.SelectedIndex > 0 ? movie.Id : 0);
        }

        private async Task CancelShowtime()
        {
            if (_editing is not CinemaShowtimeDTO row || !CanManage(row)) return;
            if (MessageBox.Show(this, $"Hủy suất {row.Id} của phim {row.Movie} lúc {row.Start:HH:mm dd/MM/yyyy}?",
                "Hủy suất chiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Kể cả sau khi xác nhận, có thể vừa tới giờ chiếu hoặc vừa có người mua vé.
            bool cancelled = false;
            if (!await Work(() => _showtimes.TryCancel(row.Id), result => cancelled = result)
                || IsDisposed || Disposing)
                return;

            if (!cancelled)
                MessageBox.Show(this,
                    $"Không thể hủy suất {row.Id}. Suất đã đến giờ, đã bán vé hoặc lịch đã thay đổi.",
                    "Không thể hủy suất chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            await Reload();
        }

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
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

    }
}
