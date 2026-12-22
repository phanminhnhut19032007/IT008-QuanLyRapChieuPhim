#nullable enable
using System.Globalization;
using System.Text;
using Cinema.BUS.Imaging;
using Cinema.BUS.SqlServer;
using Cinema.FuntionHelper;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmDichVu : CinemaForm
{
    private readonly DichVuBUS _services = null!;
    private readonly Dictionary<int, Bitmap?> _images = [];
    private List<CinemaServiceDTO> _catalog = [];
    private CinemaServiceDTO? _editing;
    private string? _path;
    private ImageUpload? _pendingImage;
    private bool _binding = true;
    private bool _details = true;
    private bool _dirty;

    public frmDichVu()
    {
        InitializeComponent();
        ButtonIcons.Attach(btnBack, ButtonIcons.Back);
        ButtonIcons.Attach(btnTim, ButtonIcons.Find);
        ButtonIcons.Attach(btnChonAnh, ButtonIcons.Photo);
        ButtonIcons.Attach(btnXoaAnh, ButtonIcons.Clear);
        ButtonIcons.Attach(btnAnhMacDinh, ButtonIcons.Undo);
        ButtonIcons.Attach(btnThemDichVu, ButtonIcons.Add);
        ButtonIcons.Attach(btnCapNhatDichVu, ButtonIcons.Edit);
        ButtonIcons.Attach(btnXoaDichVu, ButtonIcons.Delete);
        ButtonIcons.Attach(btnLamMoiDichVu, ButtonIcons.Refresh);
        foreach (var category in DichVuBUS.Categories)
        {
            cboLocLoai.Items.Add(category);
            cboLoai.Items.Add(category);
        }
        cboLocTrangThai.SelectedIndex = cboLocLoai.SelectedIndex = 0;
        foreach (var combo in new[] { cboLocTrangThai, cboLocLoai, cboLoai })
        {
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.DrawItem += DrawOption;
        }
        foreach (var button in new[] { btnCapNhatDichVu, btnXoaDichVu, btnXoaAnh, btnAnhMacDinh })
        {
            var active = button.BackColor;
            button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? active : CinemaTheme.Muted;
        }
        txtTimDichVu.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            BtnTim_Click(this, EventArgs.Empty);
        };
        txtTenDichVu.TextChanged += MarkDirty;
        txtMoTa.TextChanged += MarkDirty;
        cboLoai.SelectedIndexChanged += MarkDirty;
        nudDonGia.ValueChanged += MarkDirty;
        rbDangBan.CheckedChanged += MarkDirty;
        ApplyService(null);
    }

    public frmDichVu(DichVuBUS services) : this()
    {
        _services = services;
        Shown += async (_, _) => await Reload();
    }

    private static void DrawOption(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox combo) return;
        string value = e.Index < 0 ? combo.Text : combo.GetItemText(combo.Items[e.Index]) ?? "";
        bool selected = combo.Enabled && e.State.HasFlag(DrawItemState.Selected)
            && !e.State.HasFlag(DrawItemState.ComboBoxEdit);
        using var fill = new SolidBrush(selected ? CinemaTheme.Selection : combo.BackColor);
        e.Graphics.FillRectangle(fill, e.Bounds);
        TextRenderer.DrawText(e.Graphics, value, e.Font, e.Bounds, selected ? CinemaTheme.Accent : combo.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }

    private void ResizeEditor(object? sender, EventArgs e)
    {
        fields.Height = Math.Clamp(editorScroll.ClientSize.Height, LogicalToDeviceUnits(414), LogicalToDeviceUnits(552));
        dgvDichVu.RowTemplate.Height = LogicalToDeviceUnits(62);
    }

    private void BtnBack_Click(object? sender, EventArgs e) => ReturnToMenu();
    private void MarkDirty(object? sender, EventArgs e)
    {
        if (!_binding) _dirty = true;
    }

    internal bool ConfirmDiscard() => !_dirty || MessageBox.Show(this, "Bỏ thay đổi chưa lưu của dịch vụ này?",
        "Bắp nước & combo", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
        MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel && TopLevel && !ConfirmDiscard()) e.Cancel = true;
    }

    private void BtnTim_Click(object? sender, EventArgs e) =>
        ApplyFilter(_editing?.Id, selectFirst: !_dirty, preserveEditor: true);
    private void BtnChonAnh_Click(object? sender, EventArgs e) => ChooseImage();
    private async void BtnCapNhatDichVu_Click(object? sender, EventArgs e) => await Save();
    private async void BtnLamMoiDichVu_Click(object? sender, EventArgs e)
    {
        if (ConfirmDiscard()) await Reload(clear: true);
    }

    private async void BtnThemDichVu_Click(object? sender, EventArgs e)
    {
        if (_editing is null)
        {
            await Save();
            return;
        }
        if (!ConfirmDiscard()) return;
        _binding = true;
        dgvDichVu.CurrentCell = null;
        dgvDichVu.ClearSelection();
        ApplyService(null);
        txtTenDichVu.Focus();
    }

    private async void BtnXoaDichVu_Click(object? sender, EventArgs e)
    {
        if (_editing is not { } item || MessageBox.Show(this,
                $"Xóa {Code(item)} – {item.Name} khỏi danh mục?", "Xóa dịch vụ",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        if (await Work(() => _services.Delete(item.Id)))
            await Reload(clear: true);
    }

    private void BtnAnhMacDinh_Click(object? sender, EventArgs e)
    {
        _pendingImage = null;
        _path = null;
        _dirty = true;
        ShowImage();
    }

    private void BtnXoaAnh_Click(object? sender, EventArgs e)
    {
        _pendingImage = null;
        _path = "";
        _dirty = true;
        ShowImage();
    }

    private static string Code(CinemaServiceDTO item) => $"DV{item.Id:000}";

    private static string SearchKey(string value) => new string(value.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
        .ToArray()).Replace('đ', 'd').Replace('Đ', 'D');

    private void DgvDichVu_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (_binding || dgvDichVu.CurrentRow?.DataBoundItem is not CinemaServiceDTO row || row == _editing)
            return;
        if (ConfirmDiscard())
            ApplyService(row);
        else
            BeginInvoke(() => ApplyFilter(_editing?.Id, preserveEditor: true));
    }

    private void TxtTenDichVu_TextChanged(object? sender, EventArgs e)
    {
        if (_binding) return;
        if (!_details) cboLoai.SelectedItem = DichVuBUS.InferCategory(txtTenDichVu.Text);
        if (_path is null && _pendingImage is null) ShowImage();
    }

    private void BoLoc_Changed(object? sender, EventArgs e)
    {
        if (!_binding) ApplyFilter(_editing?.Id, preserveEditor: true);
    }

    private Task<bool> Reload(bool clear = false, int? selectedId = null) =>
        Work(() => (_services.GetAll(), _services.SupportsDetails), result =>
            BindCatalog(result.Item1, result.Item2, clear, selectedId));

    private void BindCatalog(List<CinemaServiceDTO> rows, bool details, bool clear, int? selectedId)
    {
        _binding = true;
        _details = details;
        cboLoai.Enabled = details;
        txtMoTa.ReadOnly = !details;
        txtMoTa.PlaceholderText = details ? "Thành phần, kích cỡ, ghi chú…"
            : "Cần cập nhật CSDL để nhập mô tả.";
        _catalog = rows;
        dgvDichVu.DataSource = null;
        DisposeThumbnails();
        foreach (var row in rows)
            _images[row.Id] = SnackImages.Load(row.ImagePath, row.Name);
        txtTimDichVu.Clear();
        cboLocLoai.SelectedIndex = cboLocTrangThai.SelectedIndex = 0;
        ApplyFilter(selectedId, selectFirst: !clear);
    }

    private void ApplyFilter(int? selectedId, bool selectFirst = false, bool preserveEditor = false)
    {
        string query = SearchKey(txtTimDichVu.Text.Trim());
        int state = cboLocTrangThai.SelectedIndex;
        bool Matches(string value) => SearchKey(value).Contains(query, StringComparison.OrdinalIgnoreCase);
        var visible = _catalog.Where(row =>
            (state == 0 || row.Active == (state == 1))
            && (cboLocLoai.SelectedIndex == 0 || row.Category == cboLocLoai.Text)
            && (query.Length == 0 || Matches(row.Name) || Matches(Code(row)) || Matches(row.Description))).ToList();
        _binding = true;
        dgvDichVu.DataSource = visible;
        int index = visible.FindIndex(row => row.Id == selectedId);
        if (index < 0 && selectFirst && visible.Count > 0) index = 0;
        dgvDichVu.CurrentCell = index < 0 ? null : dgvDichVu.Rows[index].Cells[colTenDichVu.Index];
        if (index < 0) dgvDichVu.ClearSelection();
        lblCount.Text = $"Hiển thị {visible.Count} / {_catalog.Count} dịch vụ    ·    {visible.Count(row => row.Active)} đang bán";
        _binding = false;
        var row = index < 0 ? null : visible[index];
        if (!preserveEditor || (!_dirty && _editing != row)) ApplyService(row);
    }

    private void ApplyService(CinemaServiceDTO? item)
    {
        _binding = true;
        _editing = item;
        _pendingImage = null;
        _path = item?.ImagePath;
        txtMa.Text = item is null ? "Tự động" : Code(item);
        txtTenDichVu.Text = item?.Name ?? "";
        nudDonGia.Value = item?.Price ?? 0;
        cboLoai.SelectedItem = item?.Category ?? (_details ? "Đồ ăn" : "Khác");
        txtMoTa.Text = item?.Description ?? "";
        rbDangBan.Checked = item?.Active ?? true;
        rbNgungBan.Checked = !rbDangBan.Checked;
        btnThemDichVu.Text = item is null ? "Lưu mới" : "Thêm mới";
        lblTieuDeThongTin.Text = item is null ? "THÊM DỊCH VỤ" : "THÔNG TIN DỊCH VỤ";
        btnCapNhatDichVu.Enabled = btnXoaDichVu.Enabled = item is not null;
        _dirty = false;
        _binding = false;
        ShowImage();
    }

    private void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDichVu.Rows[e.RowIndex].DataBoundItem is not CinemaServiceDTO row) return;
        if (e.ColumnIndex == colAnhDichVu.Index) e.Value = _images.GetValueOrDefault(row.Id);
        else if (e.ColumnIndex == colMaDichVu.Index) e.Value = Code(row);
        else if (e.ColumnIndex == colDonGia.Index) e.Value = CinemaTheme.Amount(row.Price);
        else if (e.ColumnIndex == colTrangThai.Index) e.Value = row.Active ? "Đang bán" : "Ngừng bán";
        else return;
        e.FormattingApplied = true;
    }

    private void PaintStatus(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colTrangThai.Index ||
            dgvDichVu.Rows[e.RowIndex].DataBoundItem is not CinemaServiceDTO row) return;
        e.PaintBackground(e.CellBounds, true);
        var g = e.Graphics!;
        var box = e.CellBounds;
        int h = dgvDichVu.Font.Height + LogicalToDeviceUnits(9);
        int w = Math.Min(box.Width - 6, LogicalToDeviceUnits(96));
        var badge = new Rectangle(box.X + (box.Width - w) / 2, box.Y + (box.Height - h) / 2, w, h);
        using var brush = new SolidBrush(row.Active ? Color.FromArgb(21, 73, 62) : Color.FromArgb(91, 40, 53));
        g.FillRoundedRectangle(brush, badge, new Size(h / 2, h / 2));
        TextRenderer.DrawText(g, row.Active ? "Đang bán" : "Ngừng bán", dgvDichVu.Font, badge,
            row.Active ? Color.FromArgb(137, 240, 184) : Color.FromArgb(255, 167, 172),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        e.Handled = true;
    }

    private void ShowImage()
    {
        SnackImages.Replace(picAnhDichVu, SnackImages.Load(_path, txtTenDichVu.Text, 384));
        btnXoaAnh.Enabled = picAnhDichVu.Image != null;
        btnAnhMacDinh.Enabled = _path != null;
    }

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh bắp nước",
            Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _pendingImage = ImageHelper.SelectImage(dialog.FileName, out var preview);
            _dirty = true;
            SnackImages.Replace(picAnhDichVu, preview);
            btnXoaAnh.Enabled = btnAnhMacDinh.Enabled = true;
        }
        catch (ArgumentException error)
        {
            Notify(error);
        }
    }

    private async Task Save()
    {
        var data = new CinemaServiceDTO
        {
            Id = _editing?.Id ?? 0, Name = txtTenDichVu.Text, Price = nudDonGia.Value,
            ImagePath = _path, Active = rbDangBan.Checked, Category = cboLoai.Text, Description = txtMoTa.Text
        };
        int id = 0;
        var picture = _pendingImage;
        if (await Work(() => _services.Save(data, picture), savedId => id = savedId))
        {
            data.Id = id;
            ApplyService(data);
            await Reload(selectedId: id);
        }
    }

    private void DisposeThumbnails()
    {
        foreach (var image in _images.Values)
            image?.Dispose();
        _images.Clear();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            if (picAnhDichVu is not null)
                SnackImages.Replace(picAnhDichVu, null);
            DisposeThumbnails();
        }
        base.Dispose(disposing);
    }
}
