#nullable enable annotations
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;
using QRCoder;
using static Cinema.GUI.Forms.SqlServer.CinemaTheme;

namespace Cinema.GUI.Forms.SqlServer;

internal static class TicketImage
{
    private const int Width = 520, Scale = 2;

    internal static Bitmap Create(CinemaInvoiceDTO invoice)
    {
        // Tạo một QR cho cả hóa đơn, kể cả khi khách đặt nhiều ghế. Nội dung mã do DatVeBUS quy định.
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(DatVeBUS.InvoiceQrText(invoice), QRCodeGenerator.ECCLevel.M);
        using var renderer = new PngByteQRCode(data);
        using var stream = new MemoryStream(renderer.GetGraphic(8));
        using var qr = Image.FromStream(stream);
        // Chạy cùng cách dàn trang hai lần. Lần đầu đo chiều cao cho danh sách ghế và món, lần sau vẽ lên ảnh đủ lớn.
        using var probe = new Bitmap(1, 1);
        int height = Layout(probe, invoice, qr);
        var result = new Bitmap(Width * Scale, height * Scale);
        Layout(result, invoice, qr);
        return result;
    }

    // Measure with the same fonts and wrapping used for export, including long seat lists.
    private static int Layout(Bitmap target, CinemaInvoiceDTO invoice, Image qr)
    {
        using var g = Graphics.FromImage(target);
        g.ScaleTransform(Scale, Scale);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Surface);
        using var title = new Font("Segoe UI", 23, FontStyle.Bold, GraphicsUnit.Pixel);
        using var strong = new Font("Segoe UI", 17, FontStyle.Bold, GraphicsUnit.Pixel);
        using var small = new Font("Segoe UI", 15, GraphicsUnit.Pixel);
        using var fill = new SolidBrush(Raised);
        using var rule = new Pen(Border, 2);
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        int y = 20;

        int Height(string value, Font font, int width) => (int)Math.Ceiling(g.MeasureString(value, font, width).Height) + 2;

        void Write(string value, Font font, Color color, int x, int top, int width, StringFormat? format = null)
        {
            using var ink = new SolidBrush(color);
            g.DrawString(value, font, ink, new RectangleF(x, top, width, Height(value, font, width)), format);
        }

        void Fields(string key, string value, string? secondKey = null, string second = "")
        {
            int width = secondKey == null ? 472 : 231;
            // Lấy chiều cao của ô có nhiều dòng hơn để hàng tiếp theo không đè lên nội dung bên cạnh.
            int height = 40 + Math.Max(Height(value, strong, width - 20), Height(second, strong, width - 20));
            void Cell(int x, string name, string content)
            {
                g.FillRectangle(fill, x, y, width, height);
                Write(name, small, Muted, x + 10, y + 6, width - 20);
                Write(content, strong, Text, x + 10, y + 29, width - 20);
            }
            Cell(24, key, value);
            if (secondKey != null) Cell(265, secondKey, second);
            y += height + 9;
        }

        Write("CINESTAR", title, Accent, 24, y, 200);
        Write("VÉ ĐIỆN TỬ", strong, Text, 260, y + 5, 236, right);
        y += 42;
        g.DrawLine(rule, 24, y, 496, y);
        foreach (var group in invoice.Tickets.GroupBy(t => (t.Movie, t.Start, t.Room, t.ShowtimeStatus)))
        {
            var film = group.First();
            y += 14;
            Write(film.Movie, title, Text, 24, y, 472);
            y += Height(film.Movie, title, 472) + 4;
            var meta = string.Join("   •   ", new[] { film.DurationMinutes > 0 ? $"{film.DurationMinutes} phút" : "",
                film.ShowtimeStatus }.Where(s => s.Length > 0));
            if (meta.Length > 0)
            {
                Write(meta, small, Muted, 24, y, 472);
                y += Height(meta, small, 472) + 9;
            }
            Fields("Ngày chiếu", film.Start.ToString("dd/MM/yyyy"), "Suất chiếu", film.Start.ToString("HH:mm"));
            var seats = group.GroupBy(t => t.SeatType).Select(type =>
                string.Join(", ", type.Select(t => CinemaSeatCode.Display(t.Seat))) +
                (type.Key.Length > 0 ? $" ({type.Key})" : ""));
            Fields("Phòng chiếu", film.Room, $"Ghế đã chọn ({group.Count()})", string.Join("  •  ", seats));
        }
        Fields("Bắp nước & dịch vụ", invoice.Services.Count == 0 ? "Không đặt kèm" :
            string.Join("  •  ", invoice.Services.Select(s => $"{s.Quantity} × {s.Name}")));
        y += 12;
        rule.DashStyle = DashStyle.Dash;
        g.DrawLine(rule, 0, y, Width, y);
        g.FillEllipse(Brushes.Black, -12, y - 12, 24, 24);
        g.FillEllipse(Brushes.Black, Width - 12, y - 12, 24, 24);
        y += 18;
        // Keep the white quiet zone and exact module pixels in the saved PNG.
        // Tạm bỏ phép phóng to khi đặt QR vào ảnh để từng ô vuông giữ đúng số điểm ảnh mà thư viện đã tạo.
        g.ResetTransform();
        g.DrawImageUnscaled(qr, (Width * Scale - qr.Width) / 2, y * Scale);
        g.ScaleTransform(Scale, Scale);
        y += qr.Height / Scale + 7;
        Write($"MÃ HÓA ĐƠN  #{invoice.Id}", strong, Text, 0, y, Width, center);
        y += 26;
        Write("Xuất trình mã QR tại quầy soát vé", small, Muted, 0, y, Width, center);
        y += 33;
        rule.DashStyle = DashStyle.Solid;
        g.DrawLine(rule, 24, y, 496, y);
        y += 10;
        void Cost(string label, decimal cost)
        {
            Write(label, small, Muted, 24, y, 200);
            Write(Amount(cost), strong, Text, 224, y, 272, right);
            y += 26;
        }
        Cost("Tiền vé", invoice.SeatTotal);
        Cost("Bắp nước", invoice.ServiceTotal);
        Cost(invoice.PointsUsed > 0 ? $"Đổi {invoice.PointsUsed} điểm" : "Giảm giá", -invoice.Discount);
        y += 8;
        g.FillRectangle(fill, 24, y, 472, 48);
        Write("TỔNG TIỀN   " + Amount(invoice.Total), title, Accent, 24, y + 7, 472, center);
        y += 60;
        Write("●   ĐÃ THANH TOÁN", strong, Color.MediumSpringGreen, 0, y, Width, center);
        return y + 42;
    }
}
