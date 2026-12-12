using Cinema.GUI.Controls;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmPhongChieu : CinemaForm
{
    private readonly PhongChieuBUS _rooms = null!;
    private readonly SeatView _map = null!;
    private IReadOnlyList<CinemaSeatDTO> _saved = [];
    private SeatDimensions? _draft;
    private bool _bindingRooms;
    private bool _bindingLayout;
    private bool _layoutLoaded;

    public frmPhongChieu()
    {
        InitializeComponent();
    }

    public frmPhongChieu(PhongChieuBUS rooms) : this()
    {
        _rooms = rooms;
        cboTrangThaiPhong.SelectedIndex = 0;
        lstPhongChieu.ItemHeight = Math.Max(lstPhongChieu.ItemHeight,
            (int)Math.Ceiling(lstPhongChieu.Font.GetHeight()) * 2 + 14);
        _map = new SeatView { Dock = DockStyle.Fill };
        pnlSoDoGhe.Controls.Add(_map);
        _map.Render([]);
        UpdateActions();
        Shown += FrmPhongChieu_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    private CinemaRoomDTO? SelectedRoom => lstPhongChieu.SelectedItem as CinemaRoomDTO;

    private async void FrmPhongChieu_Shown(object? sender, EventArgs e) => await LoadRooms();
    private async void BtnThemPhong_Click(object? sender, EventArgs e) => await SaveRoom(update: false);
    private async void BtnLamMoiPhong_Click(object? sender, EventArgs e) => await LoadRooms(SelectedRoom?.Id);
    private async void BtnCapNhatPhong_Click(object? sender, EventArgs e) => await SaveRoom(update: true);
    private void BtnXemTruoc_Click(object? sender, EventArgs e) => Preview();
    private async void BtnTaiLaiSoDo_Click(object? sender, EventArgs e) => await LoadLayout(updateRoomFields: false);
    private async void BtnLuuSoDo_Click(object? sender, EventArgs e) => await SaveLayout();
    private void CaiDatGhe_ValueChanged(object? sender, EventArgs e) => InvalidateDraft();

    private async void LstPhongChieu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_bindingRooms && _rooms is not null)
            await LoadLayout(updateRoomFields: true);
    }

    private void DrawRoom(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || lstPhongChieu.Items[e.Index] is not CinemaRoomDTO room)
            return;
        bool selected = (e.State & DrawItemState.Selected) != 0;
        using var background = new SolidBrush(selected ? CinemaTheme.Raised : CinemaTheme.Surface);
        var bounds = Rectangle.Inflate(e.Bounds, -2, -3);
        e.Graphics.FillRectangle(background, bounds);
        if (selected)
        {
            using var border = new Pen(CinemaTheme.Accent);
            e.Graphics.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }

        var name = new Rectangle(bounds.X + 7, bounds.Y + 5, bounds.Width - 14, e.Font!.Height + 2);
        var caption = new Rectangle(name.X, name.Bottom + 2, name.Width, e.Font!.Height + 2);
        TextRenderer.DrawText(e.Graphics, room.Name, e.Font, name, lstPhongChieu.ForeColor,
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(e.Graphics, $"{room.SeatCount} ghế · {room.Status}", e.Font, caption, CinemaTheme.Muted,
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
        _draft = null;
        _layoutLoaded = false;
        UpdateActions();
        if (updateRoomFields)
        {
            txtTenPhong.Text = room?.Name ?? "";
            cboTrangThaiPhong.SelectedIndex = room?.Status == "Bảo trì" ? 1 : 0;
        }

        if (room is null)
        {
            _saved = [];
            _map.Render([]);
            lblThongTinPhong.Text = "Chọn phòng chiếu";
            lblThongTinVip.Text = "";
            lblTrangThaiSoDo.Text = "Thêm phòng để tạo sơ đồ.";
            return;
        }

        lblThongTinPhong.Text = room.Name;
        lblTrangThaiSoDo.Text = "Đang tải sơ đồ đã lưu…";
        if (!await Work(() => _rooms.GetSeats(room.Id), DisplaySavedLayout))
        {
            _map.Render([]);
            lblThongTinVip.Text = "";
            lblTrangThaiSoDo.Text = "Không tải được sơ đồ. Bấm Tải lại để thử lại.";
        }
    }

    private void DisplaySavedLayout(List<CinemaSeatDTO> seats)
    {
        _saved = seats;
        _layoutLoaded = true;
        _bindingLayout = true;
        try
        {
            var positions = new List<(int Row, int Column, CinemaSeatDTO Seat)>();
            foreach (var seat in seats)
                if (CinemaSeatCode.TryGetPosition(seat.Name, out int row, out int column))
                    positions.Add((row, column, seat));

            int rows = positions.Count == 0 ? 8 : positions.Max(seat => seat.Row);
            int columns = positions.Count == 0 ? 15 : positions.Max(seat => seat.Column);
            int vipRows = 0;
            decimal surcharge = 0;
            foreach (var group in positions.GroupBy(seat => seat.Row).OrderByDescending(group => group.Key))
            {
                if (group.Key != rows - vipRows || group.Any(seat => seat.Seat.Type != "VIP"))
                    break;
                if (vipRows == 0)
                    surcharge = group.First().Seat.Surcharge;
                vipRows++;
            }

            nudSoHang.Value = rows;
            nudGheMoiHang.Value = columns;
            nudSoHangVip.Value = vipRows;
            nudPhuThuVip.Value = surcharge;
        }
        finally
        {
            _bindingLayout = false;
        }
        lblThongTinPhong.Text = $"{SelectedRoom?.Name} · {seats.Count} ghế đã lưu";
        lblTrangThaiSoDo.Text = seats.Count == 0 ? "Phòng chưa có ghế. Chỉnh kích thước rồi bấm Xem trước." : $"{seats.Count} ghế · Sơ đồ đã lưu";
        Render(seats);
        UpdateActions();
    }

    private void Render(IReadOnlyList<CinemaSeatDTO> seats)
    {
        _map.Render(seats);
        var vipPrices = seats.Where(seat => seat.Type == "VIP").Select(seat => seat.Surcharge).Distinct().Take(2).ToList();
        lblThongTinVip.Text = vipPrices.Count == 1 ? $"VIP +{CinemaTheme.Amount(vipPrices[0])}/ghế" : "";
    }

    private void InvalidateDraft()
    {
        if (_bindingLayout || !_layoutLoaded)
            return;
        if (nudSoHangVip.Value == 0 && nudPhuThuVip.Value != 0)
        {
            _bindingLayout = true;
            nudPhuThuVip.Value = 0;
            _bindingLayout = false;
        }

        _draft = null;
        lblTrangThaiSoDo.Text = "Cấu hình đã đổi. Bấm Xem trước để cập nhật sơ đồ.";
        UpdateActions();
    }

    private SeatDimensions ReadDimensions() =>
        new((int)nudSoHang.Value, (int)nudGheMoiHang.Value, (int)nudSoHangVip.Value, nudPhuThuVip.Value);

    private void UpdateActions()
    {
        btnCapNhatPhong.Enabled = btnTaiLaiSoDo.Enabled = SelectedRoom is not null;
        btnXemTruoc.Enabled = nudSoHang.Enabled = nudGheMoiHang.Enabled = nudSoHangVip.Enabled = _layoutLoaded;
        nudPhuThuVip.Enabled = _layoutLoaded && nudSoHangVip.Value > 0;
        btnLuuSoDo.Enabled = _layoutLoaded && _draft is not null;
    }

    private void Preview()
    {
        var size = ReadDimensions();
        try
        {
            var seats = _rooms.PreviewLayout(size.Rows, size.Columns, size.VipRows, size.Surcharge);
            Render(seats);
            _draft = size;
            lblTrangThaiSoDo.Text = $"{seats.Count} ghế · Bản xem trước, chưa lưu";
        }
        catch (ArgumentException error)
        {
            _draft = null;
            Notify(error);
        }
        UpdateActions();
    }

    private async Task SaveLayout()
    {
        if (SelectedRoom is not { } room || _draft is not { } size || size != ReadDimensions())
            return;
        var current = _saved;
        if (await Work(() => _rooms.SaveLayout(room.Id, current, size.Rows, size.Columns, size.VipRows, size.Surcharge)))
            await LoadRooms(room.Id);
    }

    private readonly record struct SeatDimensions(int Rows, int Columns, int VipRows, decimal Surcharge);
}
