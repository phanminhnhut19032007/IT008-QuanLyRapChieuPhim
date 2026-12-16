using System.Globalization;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmDichVu : CinemaForm
{
    private readonly DichVuBUS _services = null!;
    private readonly Dictionary<int, Bitmap?> _images = [];
    private static readonly CompareInfo CatalogCompare = CultureInfo.GetCultureInfo("vi-VN").CompareInfo;
    private List<CinemaServiceDTO> _catalog = [];
    private string? _path;
    private bool _binding;

    public frmDichVu()
    {
        InitializeComponent();
        cboLocTrangThai.SelectedIndex = 0;
    }

    public frmDichVu(DichVuBUS services) : this()
    {
        _services = services;
        Shown += FrmDichVu_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    private CinemaServiceDTO? SelectedService => dgvDichVu.CurrentRow?.DataBoundItem as CinemaServiceDTO;

    private async void FrmDichVu_Shown(object? sender, EventArgs e) => await Reload();
    private void BtnChonAnh_Click(object? sender, EventArgs e) => ChooseImage();
    private async void BtnThemDichVu_Click(object? sender, EventArgs e) => await Save(update: false);
    private async void BtnCapNhatDichVu_Click(object? sender, EventArgs e) => await Save(update: true);
    private async void BtnLamMoiDichVu_Click(object? sender, EventArgs e) => await Reload(clearSelection: true);

    private async void BtnXoaDichVu_Click(object? sender, EventArgs e)
    {
        if (SelectedService is not { } service || MessageBox.Show(this,
                $"Xóa món {service.Name} khỏi danh mục?", "Xóa dịch vụ",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        if (await Work(() => _services.Delete(service.Id)))
            await Reload(clearSelection: true);
    }

    private void BtnAnhMacDinh_Click(object? sender, EventArgs e)
    {
        _path = null;
        ShowImage();
    }

    private void DgvDichVu_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (!_binding && _services is not null)
            ApplyService(SelectedService);
    }

    private void TxtTenDichVu_TextChanged(object? sender, EventArgs e)
    {
        if (!_binding && _services is not null && string.IsNullOrEmpty(_path))
            ShowImage();
    }

    private void BoLoc_Changed(object? sender, EventArgs e)
    {
        if (!_binding)
            ApplyFilter(SelectedService?.Id, preserveEditor: true);
    }

    private Task<bool> Reload(bool clearSelection = false, int? selectedId = null, string? addedName = null) =>
        Work(_services.GetAll, rows =>
        {
            _catalog = rows;
            dgvDichVu.DataSource = null;
            DisposeThumbnails();
            foreach (var row in rows)
                _images[row.Id] = SnackImages.Load(row.ImagePath, row.Name);
            selectedId ??= addedName is null ? null : rows.LastOrDefault(row => row.Name == addedName)?.Id;
            ApplyFilter(selectedId, selectFirst: !clearSelection && selectedId is null);
        });

    private void ApplyFilter(int? selectedId, bool selectFirst = false, bool preserveEditor = false)
    {
        string query = txtTimDichVu.Text.Trim();
        int status = cboLocTrangThai.SelectedIndex;
        var visibleRows = _catalog.Where(row =>
            (status is not (1 or 2) || row.Active == (status == 1))
            && (query.Length == 0 || CatalogCompare.IndexOf(row.Name, query,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)).ToList();

        _binding = true;
        try
        {
            dgvDichVu.DataSource = visibleRows;
            int index = selectedId is int id ? visibleRows.FindIndex(row => row.Id == id) : -1;
            if (index < 0 && selectFirst && visibleRows.Count > 0)
                index = 0;
            if (index >= 0)
                dgvDichVu.CurrentCell = dgvDichVu.Rows[index].Cells[0];
            else
            {
                dgvDichVu.CurrentCell = null;
                dgvDichVu.ClearSelection();
            }
        }
        finally
        {
            _binding = false;
        }
        if (!preserveEditor || selectedId != SelectedService?.Id)
            ApplyService(SelectedService);
    }

    private void ApplyService(CinemaServiceDTO? service)
    {
        _binding = true;
        _path = service?.ImagePath;
        txtTenDichVu.Text = service?.Name ?? "";
        nudDonGia.Value = service?.Price ?? 0;
        chkDangBan.Checked = service?.Active ?? true;
        _binding = false;
        btnCapNhatDichVu.Enabled = btnXoaDichVu.Enabled = service is not null;
        ShowImage();
    }

    private void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDichVu.Rows[e.RowIndex].DataBoundItem is not CinemaServiceDTO row)
            return;

        if (e.ColumnIndex == colAnhDichVu.Index)
        {
            e.Value = _images.GetValueOrDefault(row.Id);
            e.FormattingApplied = true;
        }
        else if (dgvDichVu.Columns[e.ColumnIndex].DataPropertyName == nameof(CinemaServiceDTO.Active))
        {
            e.Value = row.Active ? "Đang bán" : "Ngừng bán";
            e.CellStyle!.ForeColor = row.Active ? Color.FromArgb(146, 226, 186) : CinemaTheme.Accent;
            e.FormattingApplied = true;
        }
        else if (dgvDichVu.Columns[e.ColumnIndex].DataPropertyName == nameof(CinemaServiceDTO.Price))
        {
            e.Value = CinemaTheme.Amount(row.Price);
            e.FormattingApplied = true;
        }
    }

    private void ShowImage() => SnackImages.Replace(picAnhDichVu, SnackImages.Load(_path, txtTenDichVu.Text));

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh bắp nước",
            Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var chosen = SnackImages.LoadLocal(dialog.FileName);
        if (chosen is null)
        {
            Notify(new ArgumentException("Không đọc được ảnh đã chọn."));
            return;
        }
        _path = dialog.FileName;
        SnackImages.Replace(picAnhDichVu, chosen);
    }

    private async Task Save(bool update)
    {
        var selected = SelectedService;
        if (update && selected is null)
            return;

        var data = new CinemaServiceDTO
        {
            Id = update ? selected!.Id : 0, Name = txtTenDichVu.Text, Price = nudDonGia.Value,
            ImagePath = _path, Active = chkDangBan.Checked
        };
        if (await Work(() => _services.Save(data)))
            await Reload(selectedId: update ? data.Id : null, addedName: update ? null : data.Name);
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
