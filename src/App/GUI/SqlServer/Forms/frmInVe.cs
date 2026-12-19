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
        preview.Image = TicketImage.Create(invoice);
        viewport.Resize += (_, _) => FitTicket();
        Shown += (_, _) => FitTicket();
        FitTicket();
    }

    private void FitTicket()
    {
        var image = preview.Image;
        if (image == null) return;
        int width = Math.Max(1, Math.Min(LogicalToDeviceUnits(520),
            viewport.Width - SystemInformation.VerticalScrollBarWidth - 20));
        int height = (int)((double)image.Height * width / image.Width);
        int available = viewport.Height - 16;
        if (height > available && available >= height * .78)
        {
            width = width * available / height;
            height = available;
        }
        preview.Bounds = new Rectangle((viewport.ClientSize.Width - width) / 2,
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
