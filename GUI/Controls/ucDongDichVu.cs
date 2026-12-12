using Cinema.DTO.SqlServer;

using Cinema.GUI.Forms.SqlServer;

namespace Cinema.GUI.Controls;

public sealed partial class ucDongDichVu : UserControl
{
    public ucDongDichVu()
    {
        InitializeComponent();
    }

    internal ucDongDichVu(CinemaServiceDTO service) : this()
    {
        Service = service;
        picDichVu.Image = SnackImages.Load(service.ImagePath, service.Name);
        picDichVu.AccessibleName = $"Ảnh {service.Name}";
        lblTenDichVu.Text = service.Name;
        lblDonGia.Text = CinemaTheme.Amount(service.Price);
        lblSoLuong.AccessibleName = $"Số lượng {service.Name}";
        btnGiamSoLuong.AccessibleName = $"Giảm số lượng {service.Name}";
        btnTangSoLuong.AccessibleName = $"Tăng số lượng {service.Name}";
    }

    internal CinemaServiceDTO Service { get; } = null!;
    internal int Quantity { get; private set; }
    internal event EventHandler? QuantityChanged;

    private void BtnGiamSoLuong_Click(object? sender, EventArgs e) => ChangeQuantity(-1);
    private void BtnTangSoLuong_Click(object? sender, EventArgs e) => ChangeQuantity(1);

    private void ChangeQuantity(int delta)
    {
        Quantity = Math.Clamp(Quantity + delta, 0, 999);
        lblSoLuong.Text = Quantity.ToString();
        btnGiamSoLuong.Enabled = Quantity > 0;
        btnTangSoLuong.Enabled = Quantity < 999;
        tlpDongDichVu.BackColor = Quantity > 0 ? CinemaTheme.Raised : BackColor;
        QuantityChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed && picDichVu is not null)
            SnackImages.Replace(picDichVu, null);
        base.Dispose(disposing);
    }
}
