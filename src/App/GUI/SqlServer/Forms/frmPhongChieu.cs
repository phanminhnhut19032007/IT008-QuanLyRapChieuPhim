#nullable enable
using Cinema.GUI.Controls;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmPhongChieu : CinemaForm
{
    private readonly PhongChieuBUS _rooms = null!;
    private readonly AdminSeatView _map = new();
    private IReadOnlyList<CinemaSeatDTO> _saved = [];
    private List<CinemaSeatDTO> _working = [];
    private bool _dirty;
    private int _loadedIndex = -1;
    private bool _bindingRooms;
    private bool _layoutLoaded;
    private (decimal Rows, decimal Columns, decimal VipRows) _renderedSize;
    private (decimal Rows, decimal Columns, decimal VipRows) Dimensions =>
        (nudSoHang.Value, nudGheMoiHang.Value, nudSoHangVip.Value);

    public frmPhongChieu()
    {
        InitializeComponent();
        ButtonIcons.Attach(btnDong, ButtonIcons.Back);
        ButtonIcons.Attach(btnThemPhong, ButtonIcons.Add);
        ButtonIcons.Attach(btnCapNhatPhong, ButtonIcons.Edit);
        ButtonIcons.Attach(btnLamMoiPhong, ButtonIcons.Refresh);
        ButtonIcons.Attach(btnXemTruoc, ButtonIcons.Grid);
        ButtonIcons.Attach(btnTaiLaiSoDo, ButtonIcons.Undo);
        ButtonIcons.Attach(btnChonHang, ButtonIcons.Row);
        ButtonIcons.Attach(btnBoChon, ButtonIcons.Clear);
        ButtonIcons.Attach(btnThuong, ButtonIcons.Seat);
        ButtonIcons.Attach(btnVip, ButtonIcons.Star);
        ButtonIcons.Attach(btnLuuSoDo, ButtonIcons.Save);
        cboTrangThaiPhong.SelectedIndex = 0;
        pnlSoDoGhe.Controls.Add(_map);
        _map.SelectionChanged += UpdateActions;
        btnDong.Click += (_, _) => ReturnToMenu();
        btnChonHang.Click += (_, _) => _map.SelectRows();
        btnBoChon.Click += (_, _) => _map.ClearSelection();
        chkChonNhieu.CheckedChanged += (_, _) => _map.MultiSelect = chkChonNhieu.Checked;
        foreach (var button in new[] { btnChonHang, btnBoChon, btnThuong, btnVip, btnLuuSoDo,
            btnCapNhatPhong, btnXemTruoc, btnTaiLaiSoDo })
        {
            var color = button.BackColor;
            button.EnabledChanged += (_, _) =>
                button.BackColor = button.Enabled ? color : Color.FromArgb(180, 190, 210);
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
        int height = Math.Clamp(settingsHost.ClientSize.Height, LogicalToDeviceUnits(510), LogicalToDeviceUnits(840));
        settings.SuspendLayout();
        settings.Height = height;
        int[] heights = roomy
            ? [46, 0, 46, 47, 20, 42, 42, 42, 42, 50, 20, 42, 46, 46, 56]
            : [32, 0, 32, 36, 5, 31, 31, 31, 31, 37, 5, 31, 35, 35, 41];
        for (int i = 0; i < heights.Length; i++)
            if (heights[i] > 0) settings.RowStyles[i].Height = LogicalToDeviceUnits(heights[i]);
        lstPhongChieu.ItemHeight = LogicalToDeviceUnits(roomy ? 36 : 29);
        settings.ResumeLayout(true);
    }

    private void DimensionsChanged(object? sender, EventArgs e)
    {
        if (_layoutLoaded) UpdateActions();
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
        var rowColor = e.Index % 2 == 0 ? Color.FromArgb(22, 29, 52) : Color.FromArgb(30, 38, 66);
        using var background = new SolidBrush(selected ? Color.FromArgb(243, 112, 33) : rowColor);
        var bounds = Rectangle.Inflate(e.Bounds, -2, -3);
        e.Graphics.FillRectangle(background, bounds);

        int countWidth = LogicalToDeviceUnits(68), statusWidth = LogicalToDeviceUnits(96);
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
        var name = new Rectangle(bounds.Left + 6, bounds.Top, bounds.Width - countWidth - statusWidth - 6, bounds.Height);
        TextRenderer.DrawText(e.Graphics, room.Name, e.Font, name, Color.White, flags);
        TextRenderer.DrawText(e.Graphics, $"{room.SeatCount} ghế", e.Font,
            new Rectangle(name.Right, bounds.Top, countWidth, bounds.Height), selected ? Color.White : CinemaTheme.Muted, flags);
        TextRenderer.DrawText(e.Graphics, room.Status, e.Font,
            new Rectangle(bounds.Right - statusWidth, bounds.Top, statusWidth, bounds.Height),
            selected ? Color.White : room.Status == "Bảo trì" ? Color.FromArgb(243, 234, 40) : Color.LightGreen, flags);
        if ((e.State & DrawItemState.Focus) != 0)
            e.DrawFocusRectangle();
    }

    private async Task LoadRooms(int? roomId = null, string? chosenName = null)
    {
        bool loaded = await Work(_rooms.GetAll, rooms =>
        {
            _bindingRooms = true;
            try
            {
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

    private async Task SaveRoom(bool update)
    {
        if (!ConfirmDiscard()) return;
        int id = update ? SelectedRoom?.Id ?? 0 : 0;
        if (update && id == 0)
            return;

        string name = txtTenPhong.Text;
        string status = cboTrangThaiPhong.Text;
        if (await Work(() => _rooms.Save(id, name, status)))
            await LoadRooms(update ? id : null, update ? null : name.Trim());
    }

    private async Task LoadLayout(bool updateRoomFields)
    {
        var room = SelectedRoom;
        _loadedIndex = lstPhongChieu.SelectedIndex;
        _dirty = false;
        _working = [];
        _saved = [];
        _layoutLoaded = false;
        _map.Render(_working);
        UpdateActions();
        if (updateRoomFields)
        {
            txtTenPhong.Text = room?.Name ?? "";
            cboTrangThaiPhong.SelectedIndex = room?.Status == "Bảo trì" ? 1 : 0;
        }

        if (room is null)
        {
            _saved = [];
            lblThongTinPhong.Text = "Chọn phòng chiếu";
            lblTrangThaiSoDo.Text = "Thêm phòng để tạo sơ đồ.";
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
        _saved = seats;
        _working = seats.Select(s => new CinemaSeatDTO
        {
            Id = s.Id, Name = s.Name, Type = s.Type, Surcharge = s.Surcharge
        }).ToList();
        int rows = 0, columns = 0;
        var regular = new HashSet<int>();
        var positions = new HashSet<(int, int)>();
        foreach (var seat in seats)
        {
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
        nudSoHangVip.Value = rows - regular.DefaultIfEmpty(0).Max();
        nudPhuThuVip.Value = seats.FirstOrDefault(s => s.Type == "VIP")?.Surcharge ?? 30000;
        _renderedSize = Dimensions;
        _layoutLoaded = true;
        _dirty = false;
        _map.Render(_working);
    }

    private void UpdateActions()
    {
        btnCapNhatPhong.Enabled = btnTaiLaiSoDo.Enabled = SelectedRoom is not null;
        btnXemTruoc.Enabled = nudSoHang.Enabled = nudGheMoiHang.Enabled =
            nudSoHangVip.Enabled = nudPhuThuVip.Enabled = _layoutLoaded;
        btnChonHang.Enabled = btnBoChon.Enabled = btnThuong.Enabled = btnVip.Enabled =
            _layoutLoaded && _map.Selected.Count > 0;
        bool needsPreview = _layoutLoaded && _renderedSize != Dimensions;
        btnLuuSoDo.Enabled = _layoutLoaded && _dirty && !needsPreview;
        lblCauHinh.Text = $"02    TẠO SƠ ĐỒ   ·   {nudSoHang.Value * nudGheMoiHang.Value:0} GHẾ";
        lblQuick.Text = _map.Selected.Count > 0
            ? $"03    ĐANG CHỌN   ·   {_map.Selected.Count} GHẾ"
            : "03    CHỌN GHẾ ĐỂ ĐỔI LOẠI";
        btnLuuSoDo.Text = _dirty ? "LƯU THAY ĐỔI SƠ ĐỒ" : "LƯU SƠ ĐỒ GHẾ";
        int vip = _working.Count(seat => seat.Type == "VIP");
        lblGheThuong.Text = $"■  Thường ({_working.Count - vip})";
        lblGheVip.Text = $"■  VIP ({vip})";
        lblChon.Text = $"■  Đang chọn ({_map.Selected.Count})";
        if (!_layoutLoaded) return;
        lblThongTinPhong.Text = $"SƠ ĐỒ GHẾ   /   {SelectedRoom?.Name}   ·   {_working.Count} ghế";
        if (needsPreview)
        {
            lblTrangThaiSoDo.Text = "Thông số đã đổi. Bấm Tạo sơ đồ hoặc trả lại thông số cũ trước khi lưu.";
            return;
        }
        lblTrangThaiSoDo.Text = _dirty ? "Có thay đổi chưa lưu" :
            _working.Count == 0 ? "Đặt số hàng và ghế mỗi hàng, sau đó bấm Tạo sơ đồ." : "Sơ đồ đã lưu";
        if (_map.Selected.Count == 1)
        {
            var seat = _map.Selected.First();
            lblTrangThaiSoDo.Text += $"   ·   {seat.Name}   ·   {seat.Type}   ·   +{CinemaTheme.Amount(seat.Surcharge)}";
        }
    }

    private void BtnThuong_Click(object? sender, EventArgs e) => SetType(false);
    private void BtnVip_Click(object? sender, EventArgs e) => SetType(true);

    private void SetType(bool vip)
    {
        string type = vip ? "VIP" : "Thường";
        decimal price = vip ? nudPhuThuVip.Value : 0;
        foreach (var seat in _map.Selected)
        {
            if (seat.Type == type && seat.Surcharge == price) continue;
            seat.Type = type;
            seat.Surcharge = price;
            _dirty = true;
        }
        _map.RefreshTypes();
        UpdateActions();
    }

    internal bool ConfirmDiscard() => !_dirty || MessageBox.Show(this,
        "Bỏ các thay đổi chưa lưu trên sơ đồ ghế?", "Sơ đồ ghế", MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel && e.CloseReason == CloseReason.UserClosing && !ConfirmDiscard()) e.Cancel = true;
    }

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
        var retained = _working.Select(s => CinemaSeatCode.Display(s.Name)).ToHashSet();
        int removed = _saved.Count(s => !retained.Contains(CinemaSeatCode.Display(s.Name)));
        if (removed > 0 && MessageBox.Show(this, $"Lưu sơ đồ sẽ xóa {removed} ghế khỏi {room.Name}. Tiếp tục?",
            "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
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
