using Cinema.BUS.SqlServer;
using Cinema.GUI.Forms.SqlServer;
using QuanLyRapChieuPhim.DTO;
using static QuanLyRapChieuPhim.GUI.AccountStyle;

namespace QuanLyRapChieuPhim.GUI;

public sealed class ucThanhVien : UserControl
{
    private readonly Label tier = Line("", Heading, BookingStyle.Yellow);
    private readonly Label balance = Line("", Strong);
    private readonly Label progress = Line("", Body, CinemaTheme.Muted);
    private readonly Panel bar = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(72, 74, 121) };
    private readonly Label spent = Line("", Strong);
    private readonly Label orders = Line("", Strong);
    private readonly Label tickets = Line("", Strong);
    private readonly Label detail = Line("", Body, Success);
    private readonly List<Label> levels = [];
    private float ratio;

    public ucThanhVien()
    {
        AutoScaleMode = AutoScaleMode.Inherit;
        var body = Grid([100], 12, 28, 11, 18, 10, 10, 11);
        body.Controls.Add(Line("Thành viên Cinestar", Heading));
        var card = Grid([100], 37, 26, 12, 25);
        card.BackColor = BookingStyle.Tile;
        card.Padding = new Padding(14, 6, 14, 6);
        card.Controls.Add(tier);
        card.Controls.Add(balance);
        card.Controls.Add(bar);
        card.Controls.Add(progress);
        bar.Paint += (_, e) =>
        {
            using var brush = new SolidBrush(BookingStyle.Yellow);
            e.Graphics.FillRectangle(brush, 0, 0, bar.Width * ratio, bar.Height);
        };
        bar.SizeChanged += (_, _) => bar.Invalidate();
        body.Controls.Add(card);
        var ranks = Grid([25, 25, 25, 25], 100);
        foreach (var rank in ThanhVien.CacHang)
        {
            var level = Line($"{rank.Ten}  ·  {rank.Moc}", Body, CinemaTheme.Muted);
            level.TextAlign = ContentAlignment.MiddleCenter;
            levels.Add(level);
            ranks.Controls.Add(level);
        }
        body.Controls.Add(ranks);
        var stats = Grid([43, 29, 28], 100);
        foreach (var (caption, label) in new[] { ("Đã chi tiêu", spent), ("Số đơn", orders), ("Vé đã mua", tickets) })
        {
            var item = Grid([100], 50, 50);
            item.BackColor = BookingStyle.Tile;
            item.Margin = new Padding(3, 5, 3, 5);
            item.Padding = new Padding(9, 0, 5, 0);
            item.Controls.Add(Line(caption, Body, CinemaTheme.Muted));
            item.Controls.Add(label);
            stats.Controls.Add(item);
        }
        body.Controls.Add(stats);
        body.Controls.Add(Line("Quyền lợi thành viên", Strong));
        body.Controls.Add(Line("Mỗi 10.000 đ thực trả được 1 điểm. Đổi 1 điểm để giảm 100 đ khi đặt vé."));
        body.Controls.Add(detail);
        Controls.Add(body);
    }

    internal void Bind(KhachHangDTO customer)
    {
        long score = customer.DiemXepHang;
        var ranks = ThanhVien.CacHang;
        int index = ThanhVien.ChiSoHang(score);
        var current = ranks[index];
        bool highest = index == ranks.Count - 1;
        var target = ranks[highest ? index : index + 1];
        tier.Text = $"{current.Ten}     ·     KH{customer.MaKH:D5}";
        balance.Text = $"{customer.DiemTichLuy} điểm khả dụng    ·    {CinemaTheme.Amount((decimal)customer.DiemTichLuy * ThanhVien.GiaTriDiem)}";
        progress.Text = $"{score} điểm xét hạng    ·    " + (highest ? "Bạn đã đạt hạng cao nhất" :
            $"Còn {target.Moc - score} điểm lên {target.Ten}");
        ratio = highest ? 1 : (float)(score - current.Moc) / (target.Moc - current.Moc);
        bar.Invalidate();
        for (int i = 0; i < levels.Count; i++)
            levels[i].ForeColor = i == index ? BookingStyle.Yellow : CinemaTheme.Muted;
        spent.Text = CinemaTheme.Amount(customer.TongChiTieu);
        orders.Text = customer.SoDon.ToString();
        tickets.Text = customer.SoVe.ToString();
        detail.Text = customer.DiemChoThuHoi > 0 ? $"Còn {customer.DiemChoThuHoi} điểm sẽ được trừ sau khi hoàn tiền." :
            "Đổi điểm không làm giảm hạng. Điểm được điều chỉnh khi hoàn tiền.";
    }
}
