#nullable enable
using Cinema.GUI.Controls;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmPhongChieu : CinemaForm
{
    private readonly PhongChieuBUS _rooms = null!;
    private readonly AdminSeatView _map = new();
    // _saved giữ dữ liệu lúc tải để đối chiếu khi lưu. Mọi thao tác trên sơ đồ chỉ sửa bản nháp _working.
    private IReadOnlyList<CinemaSeatDTO> _saved = [];
    private List<CinemaSeatDTO> _working = [];
    private bool _dirty;
    private int _loadedIndex = -1;
    private bool _bindingRooms;
    private int _roomFilter;
    private bool _layoutLoaded;
    private bool _updatingAisle;
    private (decimal Rows, decimal Columns, decimal VipRows) _renderedSize;
    private (decimal Rows, decimal Columns, decimal VipRows) Dimensions =>
        (nudSoHang.Value, nudGheMoiHang.Value, nudSoHangVip.Value);

    public frmPhongChieu()
    {
        InitializeComponent();
        ButtonIcons.Attach(btnDong, ButtonIcons.Back);
        ButtonIcons.Attach(btnThemPhong, ButtonIcons.Add);
        ButtonIcons.Attach(btnXoaPhong, ButtonIcons.Delete);
        ButtonIcons.Attach(btnCapNhatPhong, ButtonIcons.Edit);
        ButtonIcons.Attach(btnLamMoiPhong, ButtonIcons.Refresh);
        ButtonIcons.Attach(btnXemTruoc, ButtonIcons.Grid);
        ButtonIcons.Attach(btnTaiLaiSoDo, ButtonIcons.Undo);
        ButtonIcons.Attach(btnChonHang, ButtonIcons.Row);
        ButtonIcons.Attach(btnBoChon, ButtonIcons.Clear);
        ButtonIcons.Attach(btnThuong, ButtonIcons.Seat);
        ButtonIcons.Attach(btnVip, ButtonIcons.Star);
        ButtonIcons.Attach(btnLuuSoDo, ButtonIcons.Save);
        ButtonIcons.Attach(btnTatCa, ButtonIcons.Check);
        ButtonIcons.Attach(btnGheDoi, "\uEB51");
        ButtonIcons.Attach(btnKhoa, "\uE72E");
        ButtonIcons.Attach(btnLoiDi, "\uE739");
        ButtonIcons.Attach(btnXoaGhe, ButtonIcons.Delete);
        btnTatCa.Click += (_, _) => _map.SelectAll();
        btnGheDoi.Click += (_, _) => ChangeSeats("Đôi", nudPhuThuDoi.Value);
        btnKhoa.Click += (_, _) => ToggleBlocked();
        // Bỏ trống giữ lại ô để có thể đổi thành ghế sau này. Xóa ghế loại hẳn vị trí khỏi bản nháp.
        btnLoiDi.Click += (_, _) => ChangeSeats("Thường", 0, gap: true);
        btnXoaGhe.Click += (_, _) => DeleteSeats();
        cboLoiDi.SelectedIndexChanged += (_, _) => ChangeAisle();
        cboTrangThaiPhong.SelectedIndex = 0;
        cboLocPhong.SelectedIndex = 0;
        cboLocPhong.SelectionChangeCommitted += async (_, _) =>
        {
            if (ConfirmDiscard())
                await LoadRooms(SelectedRoom?.Id, filter: cboLocPhong.SelectedIndex);
            if (!IsDisposed && !Disposing) cboLocPhong.SelectedIndex = _roomFilter;
        };
        SeatView.FitLegend(tlpSoDo, legend, 34);
        pnlSoDoGhe.Controls.Add(_map);
        _map.SelectionChanged += UpdateActions;
        btnDong.Click += (_, _) => ReturnToMenu();
        btnChonHang.Click += (_, _) => _map.SelectRows();
        btnBoChon.Click += (_, _) => _map.ClearSelection();
        chkChonNhieu.CheckedChanged += (_, _) => _map.MultiSelect = chkChonNhieu.Checked;
        foreach (var button in new[] { btnChonHang, btnBoChon, btnThuong, btnVip, btnLuuSoDo,
            btnCapNhatPhong, btnXoaPhong, btnXemTruoc, btnTaiLaiSoDo, btnTatCa, btnGheDoi, btnKhoa, btnLoiDi, btnXoaGhe })
        {
            var color = button.BackColor;
            button.EnabledChanged += (_, _) =>
                button.BackColor = button.Enabled ? color : Color.FromArgb(141, 157, 178);
        }
        UpdateActions();
    }

    internal frmPhongChieu(CinemaSession session) : this()
    {
        _rooms = session.Rooms;
        Shown += async (_, _) => await LoadRooms();
    }

    private void SettingsHost_Resize(object? sender, EventArgs e)
    {
        // Leave enough space for the actions without stretching a short room list to full height.
        bool roomy = settingsHost.ClientSize.Height >= LogicalToDeviceUnits(745);
        int minimum = LogicalToDeviceUnits(510);
        settingsHost.AutoScroll = settingsHost.Height < minimum;
        int height = Math.Clamp(settingsHost.Height, minimum, LogicalToDeviceUnits(840));
        settings.SuspendLayout();
        settings.Height = height;
        bool compact = height < LogicalToDeviceUnits(605);
        int[] heights = roomy
            ? [44, 0, 38, 44, 16, 40, 36, 36, 36, 36, 45, 16, 40, 42, 36, 44, 44]
            : compact ? [28, 0, 28, 32, 4, 28, 27, 27, 27, 27, 33, 4, 28, 33, 27, 33, 33]
            : [34, 0, 32, 37, 8, 32, 31, 31, 31, 31, 38, 8, 32, 35, 31, 38, 38];
        for (int i = 0; i < heights.Length; i++)
            if (heights[i] > 0) settings.RowStyles[i].Height = LogicalToDeviceUnits(heights[i]);
        lstPhongChieu.ItemHeight = LogicalToDeviceUnits(roomy ? 36 : compact ? 24 : 29);
        settings.ResumeLayout(true);
    }

    private void DimensionsChanged(object? sender, EventArgs e)
    {
        if (!_layoutLoaded) return;
        if (sender == nudGheMoiHang)
            ConfigureAisle((int)nudGheMoiHang.Value, _working.FirstOrDefault()?.AisleAfter);
        if (Dimensions == _renderedSize) ChangeAisle();
        UpdateActions();
    }

    private CinemaRoomDTO? SelectedRoom => lstPhongChieu.SelectedItem as CinemaRoomDTO;

    private async void BtnThemPhong_Click(object? sender, EventArgs e) => await SaveRoom(update: false);
    private async void BtnLamMoiPhong_Click(object? sender, EventArgs e) { if (ConfirmDiscard()) await LoadRooms(SelectedRoom?.Id); }
    private async void BtnCapNhatPhong_Click(object? sender, EventArgs e) => await SaveRoom(update: true);
    private void BtnXemTruoc_Click(object? sender, EventArgs e) => Preview();
    private async void BtnTaiLaiSoDo_Click(object? sender, EventArgs e) { if (ConfirmDiscard()) await LoadLayout(updateRoomFields: false); }
    private async void BtnLuuSoDo_Click(object? sender, EventArgs e) => await SaveLayout();

    private async void LstPhongChieu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_bindingRooms || _rooms is null) return;
        // Nếu admin muốn giữ bản nháp, chọn lại phòng cũ và chặn sự kiện phát sinh khi gán lại chỉ số.
        if (!ConfirmDiscard())
        {
            _bindingRooms = true;
            lstPhongChieu.SelectedIndex = _loadedIndex;
            _bindingRooms = false;
            return;
        }
        await LoadLayout(updateRoomFields: true);
    }

    private void DrawRoom(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || lstPhongChieu.Items[e.Index] is not CinemaRoomDTO room)
            return;
        bool selected = (e.State & DrawItemState.Selected) != 0;
        var rowColor = e.Index % 2 == 0 ? CinemaTheme.PanelDark : CinemaTheme.Surface;
        using var background = new SolidBrush(selected ? CinemaTheme.Selection : rowColor);
        var bounds = Rectangle.Inflate(e.Bounds, -2, -3);
        e.Graphics.FillRectangle(background, bounds);

        int countWidth = LogicalToDeviceUnits(59), statusWidth = LogicalToDeviceUnits(
            room.Status == PhongChieuBUS.Retired ? 121 : 85);
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
        var name = new Rectangle(bounds.Left + 6, bounds.Top, bounds.Width - countWidth - statusWidth - 6, bounds.Height);
        TextRenderer.DrawText(e.Graphics, room.Name, e.Font, name, selected ? CinemaTheme.Accent : Color.White, flags);
        TextRenderer.DrawText(e.Graphics, $"{room.SeatCount} ghế", e.Font,
            new Rectangle(name.Right, bounds.Top, countWidth, bounds.Height), selected ? Color.White : CinemaTheme.Muted, flags);
        TextRenderer.DrawText(e.Graphics, room.Status, e.Font,
            new Rectangle(bounds.Right - statusWidth, bounds.Top, statusWidth, bounds.Height),
            room.Status switch
            {
                PhongChieuBUS.Retired => Color.LightSalmon,
                "Bảo trì" => CinemaTheme.Accent,
                _ => Color.LightGreen
            }, flags);
        if ((e.State & DrawItemState.Focus) != 0)
            e.DrawFocusRectangle();
    }

    private async Task LoadRooms(int? roomId = null, string? chosenName = null, int? filter = null)
    {
        bool loaded = await Work(_rooms.GetAll, rooms =>
        {
            _bindingRooms = true;
            try
            {
                // Lọc theo trạng thái ngay trên danh sách vừa tải. Ưu tiên chọn lại phòng cũ hoặc phòng vừa thêm.
                _roomFilter = filter ?? _roomFilter;
                cboLocPhong.SelectedIndex = _roomFilter;
                if (_roomFilter == 0) rooms.RemoveAll(r => r.Status == PhongChieuBUS.Retired);
                if (_roomFilter == 1) rooms.RemoveAll(r => r.Status != PhongChieuBUS.Retired);
                lstPhongChieu.DataSource = rooms;
                int index = rooms.FindIndex(room => room.Id == roomId || room.Name == chosenName);
                lstPhongChieu.SelectedIndex = index >= 0 ? index : rooms.Count > 0 ? 0 : -1;
            }
            finally
            {
                _bindingRooms = false;
            }
        });

        if (loaded)
            await LoadLayout(updateRoomFields: true);
    }

    // Nút Cập nhật ghi tên và trạng thái phòng. Sơ đồ có bước lưu riêng vì cần kiểm tra từng vị trí và vé đã bán.
    private async Task SaveRoom(bool update)
    {
        var room = update ? SelectedRoom : null;
        if (update && room is null) return;
        string name = txtTenPhong.Text.Trim();
        string status = cboTrangThaiPhong.Text;
        // Ngừng hoạt động cần kiểm tra lịch và xác nhận riêng, nên phải lưu thay đổi tên trước.
        if (status == PhongChieuBUS.Retired)
        {
            if (room is null)
                MessageBox.Show(this, "Chọn Hoạt động hoặc Bảo trì khi thêm phòng.");
            else if (room.Status == PhongChieuBUS.Retired)
                MessageBox.Show(this, "Chọn Hoạt động hoặc Bảo trì để mở lại phòng.");
            else if (name != room.Name)
                MessageBox.Show(this, "Hãy lưu tên phòng trước khi ngừng hoạt động.");
            else
                await RetireRoom(room);
            return;
        }
        if (!ConfirmDiscard()) return;
        if (await Work(() => _rooms.Save(room?.Id ?? 0, name, status, room?.Status)))
            await LoadRooms(room?.Id, update ? null : name, _roomFilter == 1 ? 0 : _roomFilter);
    }

    private async void BtnXoaPhong_Click(object? sender, EventArgs e)
    {
        if (SelectedRoom is not { } room || room.Status == PhongChieuBUS.Retired) return;
        // Chỉ xóa hẳn phòng chưa từng có lịch. Nếu đã có lịch, chuyển sang quy trình ngừng hoạt động để giữ lịch sử.
        if (room.HasShowtimes)
        {
            await RetireRoom(room);
            return;
        }

        string question = $"Xóa vĩnh viễn phòng “{room.Name}” (mã {room.Id}) " +
            $"và toàn bộ sơ đồ ghế ({room.SeatCount} ghế)?";
        if (_dirty) question += "\nCác thay đổi chưa lưu trên sơ đồ cũng sẽ bị mất.";
        if (MessageBox.Show(this, question, "Xác nhận xóa phòng", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        bool deleted = false;
        if (!await Work(() => _rooms.TryDelete(room), result => deleted = result)
            || IsDisposed || Disposing) return;
        if (!deleted)
        {
            MessageBox.Show(this,
                "Phòng đã thay đổi, không còn tồn tại hoặc có dữ liệu liên quan. Bấm Tải lại để kiểm tra.",
                "Không thể xóa phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _dirty = false;
        await LoadRooms();
    }

    private async Task RetireRoom(CinemaRoomDTO room)
    {
        // Còn suất chưa hủy và chưa kết thúc thì chưa cho ngừng phòng. DAL sẽ kiểm tra lại sau khi admin xác nhận.
        if (room.HasOpenShowtimes)
        {
            MessageBox.Show(this, $"Phòng “{room.Name}” còn suất đang chiếu hoặc sắp chiếu. " +
                "Hãy kiểm tra lịch chiếu. Nếu suất vừa kết thúc, bấm Tải lại.",
                "Chưa thể ngừng hoạt động", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string question = $"Ngừng hoạt động phòng “{room.Name}” (mã {room.Id})?\n" +
            "Phòng sẽ ẩn khỏi danh sách mặc định. Sơ đồ đã lưu, lịch chiếu và vé vẫn được giữ lại.";
        if (_dirty) question += "\nCác chỉnh sửa sơ đồ chưa lưu sẽ bị bỏ.";
        if (MessageBox.Show(this, question, "Xác nhận ngừng hoạt động", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        bool retired = false;
        if (!await Work(() => _rooms.TryRetire(room), result => retired = result)
            || IsDisposed || Disposing) return;
        if (!retired)
        {
            MessageBox.Show(this, "Phòng đã thay đổi hoặc vừa có thêm lịch chiếu. Hãy bấm Tải lại.",
                "Chưa thể ngừng hoạt động", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _dirty = false;
        await LoadRooms(filter: 0);
    }

    private async Task LoadLayout(bool updateRoomFields)
    {
        var room = SelectedRoom;
        _loadedIndex = lstPhongChieu.SelectedIndex;
        // Xóa sơ đồ cũ và tạm khóa công cụ sửa để tránh lưu nhầm ghế của phòng trước nếu tải phòng mới thất bại.
        _dirty = false;
        _working = [];
        _saved = [];
        _layoutLoaded = false;
        _map.Render(_working);
        UpdateActions();
        if (updateRoomFields)
        {
            txtTenPhong.Text = room?.Name ?? "";
            cboTrangThaiPhong.SelectedItem = room?.Status ?? "Hoạt động";
        }

        if (room is null)
        {
            _saved = [];
            lblThongTinPhong.Text = "Chọn phòng chiếu";
            lblTrangThaiSoDo.Text = _roomFilter == 1 ? "Chưa có phòng ngừng hoạt động." : "Thêm phòng để tạo sơ đồ.";
            return;
        }

        lblThongTinPhong.Text = room.Name;
        lblTrangThaiSoDo.Text = "Đang tải sơ đồ đã lưu…";
        if (!await Work(() => _rooms.GetSeats(room.Id), DisplaySavedLayout))
        {
            lblTrangThaiSoDo.Text = "Không tải được sơ đồ. Bấm Tải lại để thử lại.";
        }
    }

    private void DisplaySavedLayout(List<CinemaSeatDTO> seats)
    {
        _layoutLoaded = false;
        _saved = seats;
        // Sao chép từng ghế vì chỉ sao chép danh sách sẽ khiến hai bản cùng trỏ vào một đối tượng ghế.
        _working = seats.Select(s => s.Copy()).ToList();
        int rows = 0, columns = 0;
        var regular = new HashSet<int>();
        var positions = new HashSet<(int, int)>();
        foreach (var seat in seats)
        {
            // Hai mã như A1 và A01 cùng nằm ở một ô. Dừng chế độ sửa nếu tọa độ bị trùng hoặc không đọc được.
            if (!CinemaSeatCode.TryGetPosition(seat.Name, out int row, out int column)
                || !positions.Add((row, column)))
            {
                lblTrangThaiSoDo.Text = $"Không thể sửa sơ đồ. Kiểm tra mã ghế {seat.Name}.";
                return;
            }
            rows = Math.Max(rows, row);
            columns = Math.Max(columns, column);
            if (seat.Type != "VIP") regular.Add(row);
        }
        nudSoHang.Value = rows == 0 ? 8 : rows;
        nudGheMoiHang.Value = columns == 0 ? 15 : columns;
        // Chỉ tính dãy hàng VIP liên tiếp ở cuối phòng, tính từ sau hàng cuối có ít nhất một vị trí khác VIP.
        nudSoHangVip.Value = rows - regular.DefaultIfEmpty(0).Max();
        nudPhuThuVip.Value = seats.FirstOrDefault(s => s.Type == "VIP")?.Surcharge ?? 30000;
        nudPhuThuDoi.Value = seats.FirstOrDefault(s => s.Type == "Đôi")?.Surcharge ?? 20000;
        ConfigureAisle((int)nudGheMoiHang.Value, seats.FirstOrDefault()?.AisleAfter);
        _renderedSize = Dimensions;
        _layoutLoaded = SelectedRoom?.Status != PhongChieuBUS.Retired;
        _dirty = false;
        _map.Render(_working);
    }

    private void UpdateActions()
    {
        bool retired = SelectedRoom?.Status == PhongChieuBUS.Retired;
        btnCapNhatPhong.Enabled = btnTaiLaiSoDo.Enabled = SelectedRoom is not null;
        btnXoaPhong.Enabled = SelectedRoom is not null && !retired;
        txtTenPhong.ReadOnly = retired;
        btnThemPhong.Enabled = !retired;
        _map.Enabled = !retired;
        btnXemTruoc.Enabled = nudSoHang.Enabled = nudGheMoiHang.Enabled = cboLoiDi.Enabled =
            nudSoHangVip.Enabled = nudPhuThuVip.Enabled = nudPhuThuDoi.Enabled = _layoutLoaded;
        int count = _map.Selected.Count;
        bool selected = _layoutLoaded && count > 0;
        btnTatCa.Enabled = _layoutLoaded && _working.Count > 0;
        btnChonHang.Enabled = btnBoChon.Enabled = btnThuong.Enabled = btnVip.Enabled =
            btnLoiDi.Enabled = btnXoaGhe.Enabled = selected;
        btnKhoa.Enabled = selected && _map.Selected.Any(s => !s.IsGap);
        btnKhoa.Text = btnKhoa.Enabled && _map.Selected.All(s => s.IsGap || s.Blocked) ? "Mở khóa" : "Ghế hỏng";
        btnGheDoi.Enabled = selected && _map.Selected.All(s => !s.Blocked);
        // Nếu thông số tạo sơ đồ khác bản đang hiển thị, phải tạo lại hoặc trả về thông số cũ trước khi lưu.
        bool needsPreview = _layoutLoaded && _renderedSize != Dimensions;
        btnLuuSoDo.Enabled = _layoutLoaded && _dirty && !needsPreview;
        int split = CinemaSeatDTO.AisleColumn(SelectedAisle, (int)nudGheMoiHang.Value);
        lblLoiDi.Text = split == 0 ? "Lối đi giữa" : $"Lối đi   ·   {split} – {split + 1}";
        lblCauHinh.Text = $"02    TẠO SƠ ĐỒ   ·   {nudSoHang.Value * nudGheMoiHang.Value:0} VỊ TRÍ";
        lblQuick.Text = selected ? $"03    ĐANG CHỌN   ·   {count} VỊ TRÍ" : "03    CÔNG CỤ CHỈNH SỬA";
        btnLuuSoDo.Text = "Lưu sơ đồ";
        // Đếm theo chỗ ngồi nên một cặp chiếm hai chỗ. Tách riêng ghế khóa để tránh tính lặp trong từng loại.
        int gaps = _working.Count(s => s.IsGap);
        int total = _working.Count - gaps;
        int vip = _working.Count(s => s.Type == "VIP" && !s.Blocked);
        int pairs = _working.Count(s => s.Type == "Đôi" && !s.Blocked);
        int locked = _working.Count(s => s.Blocked);
        lblGheThuong.Text = $"■ Thường ({total - vip - pairs - locked})";
        lblGheVip.Text = $"■ VIP ({vip})";
        lblDoi.Text = $"■ Đôi ({pairs})";
        lblHong.Text = $"! Hỏng ({locked})";
        lblTrong.Text = $"□ Trống ({gaps})";
        lblChon.Text = $"■ Đang chọn ({count})";
        if (retired)
        {
            lblTrangThaiSoDo.Text = "Để mở lại phòng, chọn Hoạt động rồi bấm Cập nhật.";
            return;
        }
        if (!_layoutLoaded) return;
        lblThongTinPhong.Text = $"{SelectedRoom?.Name}   ·   {total} ghế";
        if (needsPreview)
        {
            lblTrangThaiSoDo.Text = "Thông số đã đổi. Bấm Tạo sơ đồ hoặc trả lại thông số cũ trước khi lưu.";
            return;
        }
        lblTrangThaiSoDo.Text = _dirty ? "Có thay đổi chưa lưu" :
            total == 0 ? "Đặt số hàng và ghế mỗi hàng, sau đó bấm Tạo sơ đồ." : "Sơ đồ đã lưu";
        if (count == 1)
        {
            var seat = _map.Selected.First();
            string state = seat.IsGap ? "Ô trống" : seat.Blocked ? "Ghế hỏng" :
                $"{seat.Type}   ·   +{CinemaTheme.Amount(seat.Surcharge)}";
            lblTrangThaiSoDo.Text += $"   ·   {seat.Code}   ·   {state}";
        }
        else if (count == 2 && _map.Selected.All(s => s.Type == "Đôi"))
            lblTrangThaiSoDo.Text += $"   ·   Ghế đôi   ·   +{CinemaTheme.Amount(_map.Selected.Sum(s => s.Surcharge))} / cặp";
    }

    private void BtnThuong_Click(object? sender, EventArgs e) => SetType(false);
    private void BtnVip_Click(object? sender, EventArgs e) => SetType(true);

    private void SetType(bool vip) =>
        ChangeSeats(vip ? "VIP" : "Thường", vip ? nudPhuThuVip.Value : 0);

    private int LayoutColumns => _working.Select(s =>
        CinemaSeatCode.TryGetPosition(s.Name, out _, out var col) ? col : 0).DefaultIfEmpty().Max();

    private int? SelectedAisle => cboLoiDi.SelectedIndex <= 0 ? null : cboLoiDi.SelectedIndex - 1;

    private void ConfigureAisle(int columns, int? after)
    {
        _updatingAisle = true;
        try
        {
            cboLoiDi.Items.Clear();
            cboLoiDi.Items.Add("Tự động");
            cboLoiDi.Items.Add("Không chia");
            for (int i = 1; i < columns; i++) cboLoiDi.Items.Add($"Sau cột {i}");
            cboLoiDi.SelectedIndex = after is null ? 0 : after >= columns ? 1 : after.Value + 1;
        }
        finally { _updatingAisle = false; }
    }

    private void ChangeAisle()
    {
        if (_updatingAisle || !_layoutLoaded) return;
        if (_working.Count == 0 || Dimensions != _renderedSize)
        {
            UpdateActions();
            return;
        }
        int columns = LayoutColumns;
        int? after = SelectedAisle;
        if (after == _working[0].AisleAfter) return;
        int aisle = CinemaSeatDTO.AisleColumn(after, columns);
        // Lối đi sau cột chứa nửa trái sẽ chia đôi một cặp. Khôi phục lựa chọn cũ trước khi báo cho admin.
        if (after >= columns || _working.Any(s => s.Side == PairSide.Left
            && CinemaSeatCode.TryGetPosition(s.Name, out _, out int c) && c == aisle))
        {
            ConfigureAisle(columns, _working[0].AisleAfter);
            UpdateActions();
            lblTrangThaiSoDo.Text = "Lối đi không thể cắt ngang ghế đôi. Hãy chọn cột khác.";
            return;
        }
        foreach (var seat in _working) seat.AisleAfter = after;
        _dirty = true;
        _map.RefreshTypes();
        UpdateActions();
    }

    private void ChangeSeats(string type, decimal price, bool gap = false)
    {
        // Sắp theo mã chuẩn A01, A02… để việc ghép cặp từ trái sang phải không phụ thuộc thứ tự bấm chuột.
        var selected = _map.Selected.OrderBy(s => CinemaSeatCode.Display(s.Name), StringComparer.Ordinal).ToList();
        if (selected.Count == 0) return;
        if (gap && !_working.Except(selected).Any(s => !s.IsGap))
        {
            lblTrangThaiSoDo.Text = "Cần giữ ít nhất một ghế trong phòng.";
            return;
        }
        if (type == "Đôi")
        {
            int aisle = CinemaSeatDTO.AisleColumn(_working[0].AisleAfter, LayoutColumns);
            // Kiểm tra toàn bộ vùng chọn trước khi sửa. Mỗi nhóm hai ô phải đủ hai chỗ cùng hàng, sát nhau và cùng phía lối đi.
            for (int i = 0; i < selected.Count; i += 2)
            {
                CinemaSeatCode.TryGetPosition(selected[i].Name, out int row, out int col);
                if (i + 1 == selected.Count || col == aisle || !CinemaSeatCode.TryGetPosition(
                    selected[i + 1].Name, out int r, out int c) || r != row || c != col + 1)
                {
                    lblTrangThaiSoDo.Text = "Giữ Ctrl chọn hai ghế cạnh nhau. Nếu lối đi cắt cặp, hãy đổi cột hoặc chọn Không chia.";
                    return;
                }
            }
        }
        for (int i = 0; i < selected.Count; i++)
        {
            var seat = selected[i];
            // Mỗi cặp nhận một nửa trái và một nửa phải. Đổi sang loại khác sẽ xóa dấu ghép trên từng chỗ.
            var side = type != "Đôi" ? PairSide.None : i % 2 == 0 ? PairSide.Left : PairSide.Right;
            if (seat.Type == type && seat.Surcharge == price && seat.IsGap == gap && seat.Side == side) continue;
            seat.Type = type;
            seat.Side = side;
            seat.IsGap = gap;
            if (gap) seat.Blocked = false;
            seat.Surcharge = price;
            _dirty = true;
        }
        // Cập nhật liên kết giữa hai nửa và vẽ lại ngay trên các nút đang có để giữ vùng chọn.
        _map.RefreshTypes();
        UpdateActions();
    }

    private void ToggleBlocked()
    {
        // Nếu còn ghế sử dụng được trong vùng chọn thì khóa tất cả ghế thật. Khi tất cả đã khóa thì mở lại.
        bool block = _map.Selected.Any(s => !s.IsGap && !s.Blocked);
        foreach (var seat in _map.Selected.Where(s => !s.IsGap))
            seat.Blocked = block;
        _dirty = true;
        _map.RefreshTypes();
        UpdateActions();
    }

    private void DeleteSeats()
    {
        var selected = _map.Selected.ToHashSet();
        if (!_working.Any(s => !selected.Contains(s) && !s.IsGap))
        {
            lblTrangThaiSoDo.Text = "Cần giữ ít nhất một ghế trong phòng.";
            return;
        }
        int before = LayoutColumns;
        int aisle = CinemaSeatDTO.AisleColumn(_working[0].AisleAfter, before);
        _working.RemoveAll(selected.Contains);
        int columns = LayoutColumns;
        // Khi xóa hết cột ngoài cùng, giữ lối đi cũ nếu vẫn nằm trong phòng, nếu không thì bỏ lối đi.
        if (before != columns)
        {
            int after = aisle < columns ? aisle : 0;
            foreach (var seat in _working) seat.AisleAfter = after;
            ConfigureAisle(columns, after);
        }
        _dirty = true;
        _map.Render(_working);
    }

    internal bool ConfirmDiscard() => !_dirty || MessageBox.Show(this,
        "Bỏ các thay đổi chưa lưu trên sơ đồ ghế?", "Sơ đồ ghế", MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel && e.CloseReason == CloseReason.UserClosing && !ConfirmDiscard()) e.Cancel = true;
    }

    // Tạo lại theo kích thước và số hàng VIP sẽ thay thế cả những ghế đã chỉnh riêng trong bản nháp.
    private void Preview()
    {
        try
        {
            int vipRows = (int)nudSoHangVip.Value;
            var seats = _rooms.PreviewLayout((int)nudSoHang.Value, (int)nudGheMoiHang.Value,
                vipRows, vipRows == 0 ? 0 : nudPhuThuVip.Value);
            if (_working.Count > 0 && MessageBox.Show(this,
                "Tạo lại toàn bộ sơ đồ theo số hàng VIP cuối? Các chỉnh sửa riêng từng ghế sẽ được thay thế trong bản xem trước.",
                "Tạo sơ đồ", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            foreach (var seat in seats) seat.AisleAfter = SelectedAisle;
            _working = seats;
            _renderedSize = Dimensions;
            _dirty = true;
            _map.Render(_working);
        }
        catch (ArgumentException error) { Notify(error); }
    }

    private async Task SaveLayout()
    {
        if (SelectedRoom is not { } room || !_layoutLoaded || !_dirty || Dimensions != _renderedSize) return;
        // So theo tọa độ đã chuẩn hóa để đếm đúng vị trí bị xóa kể cả khi tên cũ thiếu số 0 ở đầu.
        var retained = _working.Select(s => CinemaSeatCode.Display(s.Name)).ToHashSet();
        int removed = _saved.Count(s => !retained.Contains(CinemaSeatCode.Display(s.Name)));
        if (removed > 0 && MessageBox.Show(this, $"Lưu sơ đồ sẽ xóa {removed} ghế khỏi {room.Name}. Tiếp tục?",
            "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        // Gửi cả bản gốc và bản nháp cho BUS. Sau khi lưu thành công, đọc lại số ghế và mã do SQL Server cấp.
        if (await Work(() => _rooms.SaveLayout(room.Id, _saved, _working)))
        {
            _dirty = false;
            _layoutLoaded = false;
            UpdateActions();
            lblTrangThaiSoDo.Text = "Đã lưu. Đang tải lại dữ liệu…";
            await LoadRooms(room.Id);
        }
    }
}
