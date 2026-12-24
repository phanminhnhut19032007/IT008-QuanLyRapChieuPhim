#nullable enable annotations
using System.Drawing.Imaging;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmInVe : CinemaForm
{
    private readonly int invoiceId;

    public frmInVe() => InitializeComponent();

    public frmInVe(CinemaInvoiceDTO invoice) : this()
    {
        invoiceId = invoice.Id;
        Text = $"Vé điện tử · Hóa đơn #{invoiceId}";
        preview.AccessibleName = $"Vé điện tử #{invoiceId} • " +
            string.Join(", ", invoice.Tickets.Select(t => $"{t.Movie} {t.Room} {t.Seat}"));
        // Dùng chung ảnh được dựng từ hóa đơn cho cả phần xem trước và tệp vé khách lưu.
        preview.Image = TicketImage.Create(invoice);
        viewport.Resize += (_, _) => FitTicket();
        Shown += (_, _) => FitTicket();
        FitTicket();
    }

    private void FitTicket()
    {
        var image = preview.Image;
        if (image == null) return;
        // Fit the original PNG without resampling the saved ticket. Long receipts can scroll.
        int available = Math.Max(1, viewport.Height - 16);
        int widthLimit = Math.Max(1, viewport.Width - SystemInformation.VerticalScrollBarWidth - 20);
        int fitWidth = (int)((double)available * image.Width / image.Height);
        int width = Math.Min(widthLimit, Math.Clamp(fitWidth, LogicalToDeviceUnits(360), image.Width));
        int height = Math.Max(1, (int)((double)image.Height * width / image.Width));
        if (height <= available) viewport.AutoScrollPosition = Point.Empty;
        int scrollbar = height > available ? SystemInformation.VerticalScrollBarWidth : 0;
        preview.Bounds = new Rectangle((viewport.Width - scrollbar - width) / 2,
            Math.Max(8, (viewport.Height - height) / 2) + viewport.AutoScrollPosition.Y, width, height);
    }

    private void SaveTicket(object? sender, EventArgs e)
    {
        if (preview.Image == null) return;
        using var dialog = new SaveFileDialog { Filter = "Ảnh vé PNG|*.png", DefaultExt = "png",
            FileName = $"Cinestar-HD{invoiceId}.png", Title = "Lưu vé điện tử" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            // Ghi ảnh gốc ở định dạng PNG để mã QR giữ được độ nét dù khung xem trước đang thu nhỏ.
            using var output = dialog.OpenFile();
            preview.Image.Save(output, ImageFormat.Png);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            Notify(ex);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed) preview?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
