using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;
using QRCoder;
using static Cinema.GUI.Forms.SqlServer.CinemaTheme;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmInVe : CinemaForm
{
    public frmInVe()
    {
        InitializeComponent();
        dgvVe.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        dgvDichVu.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
    }

    public frmInVe(CinemaInvoiceDTO invoice) : this()
    {
        Text = $"Vé điện tử · Hóa đơn #{invoice.Id}";
        lblHoaDon.Text = $"Hóa đơn #{invoice.Id}";
        lblTongTien.Text = $"{invoice.CreatedAt:dd/MM/yyyy HH:mm}  ·  {invoice.PaymentMethod}  ·  Tổng {Amount(invoice.Total)}"
            + $"\nVé {Amount(invoice.SeatTotal)}  ·  Dịch vụ {Amount(invoice.ServiceTotal)}  ·  Giảm {Amount(invoice.Discount)}";
        dgvVe.DataSource = invoice.Tickets;
        dgvDichVu.DataSource = invoice.Services;
        if (invoice.Services.Count == 0)
            tabDichVu.Dispose();

        var qrText = DatVeBUS.InvoiceQrText(invoice);
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.M);
        using var renderer = new PngByteQRCode(data);
        using var stream = new MemoryStream(renderer.GetGraphic(6));
        using var bitmap = Image.FromStream(stream);
        picQrHoaDon.Image = new Bitmap(bitmap);
        picQrHoaDon.AccessibleName = $"QR nhận diện hóa đơn {invoice.Id}";
        lblNoiDungQr.Text = qrText;
    }

    protected override Control WorkSurface => tlpChinh;

    private void DgvVe_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colGhe.Index && e.Value is string code)
        {
            e.Value = CinemaSeatCode.Display(code);
            e.FormattingApplied = true;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed && picQrHoaDon is not null)
            SnackImages.Replace(picQrHoaDon, null);
        base.Dispose(disposing);
    }
}
