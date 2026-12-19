#nullable enable
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmVeCuaToi : CinemaForm
{
    private const int PageSize = 3;
    private readonly DatVeBUS _booking = null!;
    private readonly Font filmFont = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Font strong = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly Font caption = new("Segoe UI", 9F);
    private List<CinemaInvoiceDTO> history = [];
    private int page;

    public frmVeCuaToi()
    {
        InitializeComponent();
        sort.SelectedIndex = 0;
        foreach (var button in new[] { back, refresh, previous, next })
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = button.Enabled ? BookingStyle.Tile : CinemaTheme.Muted;
            button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? BookingStyle.Tile : CinemaTheme.Muted;
            button.FlatAppearance.BorderColor = Color.FromArgb(120, 130, 160);
            button.Cursor = Cursors.Hand;
            button.Font = strong;
        }
        ButtonIcons.Attach(back, ButtonIcons.Back);
        back.Click += (_, _) => ReturnToMenu();
        ButtonIcons.Attach(refresh, ButtonIcons.Refresh);
        search.TextChanged += (_, _) => Display(0);
        sort.SelectedIndexChanged += (_, _) => Display(0);
        previous.Click += (_, _) => Display(page - 1);
        next.Click += (_, _) => Display(page + 1);
        refresh.Click += async (_, _) => await Reload();
    }

    internal frmVeCuaToi(DatVeBUS booking) : this()
    {
        _booking = booking;
        Shown += async (_, _) => await Reload();
    }

    protected override Control WorkSurface => tlpChinh;

    private async Task Reload()
    {
        if (!await Work(_booking.GetHistory, BindHistory) && history.Count == 0)
            empty.Text = "Không tải được lịch sử vé. Bấm Tải lại để thử lại.";
    }

    private void BindHistory(List<CinemaInvoiceDTO> invoices)
    {
        history = invoices;
        Display(page);
    }

    private void Display(int requested)
    {
        var query = search.Text.Trim();
        var filtered = history.Where(h => query.StartsWith('#') ? h.Id.ToString() == query[1..] :
            query.Length == 0 || h.Id.ToString().Contains(query, StringComparison.Ordinal) ||
            h.Tickets.Any(t => t.Movie.Contains(query, StringComparison.CurrentCultureIgnoreCase))).ToList();
        if (sort.SelectedIndex == 1) filtered.Reverse();
        int pages = (filtered.Count + PageSize - 1) / PageSize;
        page = Math.Clamp(requested, 0, Math.Max(0, pages - 1));
        previous.Enabled = page > 0;
        next.Enabled = page + 1 < pages;
        pageNumber.Text = pages == 0 ? "" : $"Trang {page + 1} / {pages}";
        summary.Text = query.Length == 0 ? $"{history.Count} đơn đã thanh toán"
            : $"Tìm thấy {filtered.Count} / {history.Count} đơn";
        viewport.AutoScrollPosition = Point.Empty;
        cards.SuspendLayout();
        try
        {
            while (cards.Controls.Count > 0) cards.Controls[0].Dispose();
            cards.RowStyles.Clear();
            cards.RowCount = 0;
            empty.Visible = filtered.Count == 0;
            empty.Text = history.Count == 0 ? "Bạn chưa có đơn đặt vé nào."
                : "Không tìm thấy đơn phù hợp. Hãy thử tên phim hoặc mã hóa đơn khác.";
            foreach (var invoice in filtered.Skip(page * PageSize).Take(PageSize))
            {
                cards.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(160)));
                cards.Controls.Add(CreateCard(invoice), 0, cards.RowCount++);
            }
        }
        finally { cards.ResumeLayout(true); }
    }

    private Control CreateCard(CinemaInvoiceDTO invoice)
    {
        var ticket = invoice.Tickets.FirstOrDefault();
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = BookingStyle.Card, ColumnCount = 3, RowCount = 5,
            Padding = new Padding(LogicalToDeviceUnits(10)), Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(10)),
            Tag = invoice.Id
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(112)));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(185)));
        foreach (int weight in new[] { 17, 26, 20, 19, 18 })
            card.RowStyles.Add(new RowStyle(SizeType.Percent, weight));

        var poster = BookingStyle.Poster(ticket?.Poster ?? "", ticket?.Movie ?? "Cinestar");
        card.Controls.Add(poster, 0, 0);
        card.SetRowSpan(poster, 5);
        void Line(string value, Font font, Color color, int row, int column = 1)
        {
            card.Controls.Add(new Label
            {
                Dock = DockStyle.Fill, Text = value, UseMnemonic = false, AutoEllipsis = true,
                Font = font, ForeColor = color, TextAlign = column == 1 ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight
            }, column, row);
        }
        Line($"HÓA ĐƠN #{invoice.Id}    •    Đặt lúc {invoice.CreatedAt:HH:mm  dd/MM/yyyy}", caption, CinemaTheme.Muted, 0);
        Line(ticket?.Movie ?? "Đơn dịch vụ", filmFont, Color.White, 1);
        if (ticket != null)
        {
            var group = invoice.Tickets.Where(t => t.Movie == ticket.Movie && t.Room == ticket.Room && t.Start == ticket.Start).ToList();
            Line($"{ticket.Start:HH:mm}   •   {ticket.Start:dd/MM/yyyy}   •   {ticket.Room}", strong, BookingStyle.Yellow, 2);
            var seats = string.Join(", ", group.Select(t => CinemaSeatCode.Display(t.Seat)));
            Line($"Ghế ({group.Count})   {seats}", Font, Color.White, 3);
            if (group.Count < invoice.Tickets.Count)
                Line("Còn suất khác trong chi tiết đơn", caption, CinemaTheme.Muted, 4);
            else if (ticket.ShowtimeStatus.Contains("hủy", StringComparison.OrdinalIgnoreCase))
                Line(ticket.ShowtimeStatus, strong, Color.LightSalmon, 4);
            else Line(invoice.PaymentMethod, caption, CinemaTheme.Muted, 4);
        }
        else Line(invoice.PaymentMethod, caption, CinemaTheme.Muted, 3);

        Line("●  Đã thanh toán", caption, Color.MediumSpringGreen, 0, 2);
        Line(CinemaTheme.Amount(invoice.Total), filmFont, Color.White, 1, 2);
        var qr = BookingStyle.Action("Vé điện tử / QR", true);
        var detail = BookingStyle.Action("Xem chi tiết");
        ButtonIcons.Attach(qr, ButtonIcons.Grid);
        ButtonIcons.Attach(detail, ButtonIcons.Next);
        foreach (var button in new[] { qr, detail })
        {
            button.AutoSize = false;
            button.Dock = DockStyle.Fill;
            button.MinimumSize = Size.Empty;
            button.Padding = Padding.Empty;
            button.Margin = new Padding(0, 2, 0, 2);
        }
        qr.Click += async (_, _) => await Open(invoice.Id, true);
        detail.Click += async (_, _) => await Open(invoice.Id, false);
        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        actions.Controls.Add(qr, 0, 0);
        actions.Controls.Add(detail, 0, 1);
        card.Controls.Add(actions, 2, 2);
        card.SetRowSpan(actions, 3);
        return card;
    }

    private Task<bool> Open(int id, bool qr) => Work(() => _booking.GetInvoice(id), invoice =>
    {
        using Form dialog = qr ? new frmInVe(invoice) : new frmBookingDetails(invoice);
        dialog.ShowDialog(this);
    });

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            filmFont.Dispose();
            strong.Dispose();
            caption.Dispose();
        }
        base.Dispose(disposing);
    }
}
