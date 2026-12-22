#nullable enable
using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmVeCuaToi : CinemaForm
{
    private readonly DatVeBUS _booking = null!;
    private CinemaForm? account;
    private readonly Font filmFont = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Font strong = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly Font caption = new("Segoe UI", 9F);
    private List<CinemaInvoiceDTO> history = [];

    public frmVeCuaToi()
    {
        InitializeComponent();
        foreach (var input in new Control[] { search, range, payment, sort })
        {
            input.BackColor = Color.FromArgb(255, 248, 236);
            input.ForeColor = CinemaTheme.Background;
        }
        sort.SelectedIndex = range.SelectedIndex = payment.SelectedIndex = 0;
        foreach (var button in new[] { back, refresh })
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = button.Enabled ? BookingStyle.Tile : CinemaTheme.Muted;
            button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? BookingStyle.Tile : CinemaTheme.Muted;
            button.FlatAppearance.BorderColor = Color.FromArgb(157, 107, 92);
            button.Cursor = Cursors.Hand;
            button.Font = strong;
        }
        ButtonIcons.Attach(back, ButtonIcons.Back);
        back.Click += (_, _) => ReturnToMenu();
        ButtonIcons.Attach(refresh, ButtonIcons.Refresh);
        search.TextChanged += (_, _) => Display();
        range.SelectedIndexChanged += (_, _) => Display();
        payment.SelectedIndexChanged += (_, _) => Display();
        sort.SelectedIndexChanged += (_, _) => Display();
        refresh.Click += async (_, _) => await Reload();
    }

    internal frmVeCuaToi(DatVeBUS booking) : this()
    {
        _booking = booking;
        Shown += async (_, _) => await Reload();
    }

    protected override Control WorkSurface => tlpChinh;

    internal void AttachToAccount(CinemaForm owner, Panel content)
    {
        account = owner;
        TopLevel = false;
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = Size.Empty;
        Dock = DockStyle.Fill;
        CancelButton = null;
        back.Visible = false;
        Load += (_, _) => FitAccountLayout();
        content.Controls.Add(this);
    }

    private void FitAccountLayout()
    {
        // The account already has a Back button. Use that space for the search box.
        int D(int value) => LogicalToDeviceUnits(value);
        tlpChinh.SuspendLayout();
        tlpChinh.Padding = new Padding(D(10), 0, D(10), D(6));
        tlpChinh.ColumnStyles[0].Width = 45;
        tlpChinh.ColumnStyles[1].SizeType = SizeType.Percent;
        tlpChinh.ColumnStyles[1].Width = 55;
        tlpChinh.RowStyles[0].Height = D(50);
        tlpChinh.RowStyles[1].Height = D(46);
        viewport.Margin = new Padding(3, D(6), 3, 0);
        search.Margin = new Padding(3);
        tlpChinh.Controls.Add(search, 1, 0);
        filters.ColumnStyles.Clear();
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
        foreach (int weight in new[] { 24, 30, 26, 20 })
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));
        sort.Margin = new Padding(3, 0, 3, 0);
        tlpChinh.ResumeLayout(true);
    }

    internal bool CloseDetails()
    {
        var details = Controls.OfType<frmBookingDetails>().FirstOrDefault();
        if (details?.CancelButton == null) return false;
        details.CancelButton.PerformClick();
        return true;
    }

    private async Task Reload()
    {
        if (!await (account ?? this).Work(_booking.GetHistory, BindHistory) && history.Count == 0)
            empty.Text = "Không tải được lịch sử vé. Bấm Tải lại để thử lại.";
    }

    private void BindHistory(List<CinemaInvoiceDTO> invoices)
    {
        history = invoices;
        Display();
    }

    private void Display()
    {
        var query = search.Text.Trim();
        DateTime from = range.SelectedIndex switch
        {
            1 => CinemaClock.Today.AddDays(-6),
            2 => CinemaClock.Today.AddDays(-29),
            3 => new DateTime(CinemaClock.Today.Year, 1, 1),
            _ => DateTime.MinValue
        };
        var filtered = history.Where(h => (payment.SelectedIndex == 0 || h.PaymentStatus == payment.Text)
            && (range.SelectedIndex == 0 || h.CreatedAt >= from && h.CreatedAt.Date <= CinemaClock.Today))
            .Where(h => query.StartsWith('#') ? h.Id.ToString() == query[1..] :
            query.Length == 0 || h.Id.ToString().Contains(query, StringComparison.Ordinal) ||
            h.Tickets.Any(t => t.Movie.Contains(query, StringComparison.CurrentCultureIgnoreCase))).ToList();
        if (sort.SelectedIndex == 1) filtered.Reverse();
        summary.Text = filtered.Count == history.Count ? $"{history.Count} đơn"
            : $"{filtered.Count} / {history.Count} đơn";
        viewport.SuspendLayout();
        cards.SuspendLayout();
        try
        {
            viewport.AutoScrollPosition = Point.Empty;
            while (cards.Controls.Count > 0) cards.Controls[^1].Dispose();
            cards.RowStyles.Clear();
            cards.RowCount = 0;
            empty.Visible = filtered.Count == 0;
            empty.Text = history.Count == 0 ? "Bạn chưa có đơn đặt vé nào."
                : "Không tìm thấy đơn phù hợp. Hãy thử đổi bộ lọc hoặc từ khóa.";
            foreach (var invoice in filtered)
            {
                cards.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(160)));
                cards.Controls.Add(CreateCard(invoice), 0, cards.RowCount++);
            }
        }
        finally
        {
            cards.ResumeLayout(true);
            viewport.ResumeLayout(true);
        }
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
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(account == null ? 112 : 90)));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(account == null ? 185 : 158)));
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
        string reward = invoice.IsPaid && invoice.PointsEarned is int earned ? $"    •    +{earned} điểm" : "";
        Line($"HÓA ĐƠN #{invoice.Id}    •    {invoice.CreatedAt:HH:mm  dd/MM/yyyy}{reward}", caption, CinemaTheme.Muted, 0);
        Line(ticket?.Movie ?? "Đơn dịch vụ", filmFont, Color.White, 1);
        if (ticket != null)
        {
            var group = invoice.Tickets.Where(t => t.Movie == ticket.Movie && t.Room == ticket.Room && t.Start == ticket.Start).ToList();
            Line($"{ticket.Start:HH:mm}   •   {ticket.Start:dd/MM/yyyy}   •   {ticket.Room}", strong, CinemaTheme.Text, 2);
            var seats = string.Join(", ", group.Select(t => CinemaSeatCode.Display(t.Seat)));
            Line($"Ghế ({group.Count})   {seats}", Font, Color.White, 3);
            if (group.Count < invoice.Tickets.Count)
                Line("Còn suất khác trong chi tiết đơn", caption, CinemaTheme.Muted, 4);
            else if (ticket.ShowtimeStatus.Contains("hủy", StringComparison.OrdinalIgnoreCase))
                Line(ticket.ShowtimeStatus, strong, Color.LightSalmon, 4);
            else Line(invoice.PaymentMethod, caption, CinemaTheme.Muted, 4);
        }
        else Line(invoice.PaymentMethod, caption, CinemaTheme.Muted, 3);

        Line($"●  {invoice.PaymentStatus}", caption, invoice.IsPaid ? Color.MediumSpringGreen : Color.LightSalmon, 0, 2);
        Line(CinemaTheme.Amount(invoice.Total), filmFont, Color.White, 1, 2);
        if (!invoice.IsPaid)
        {
            var note = new Label { Text = "Vé không khả dụng", ForeColor = CinemaTheme.Muted,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            card.Controls.Add(note, 2, 2);
            card.SetRowSpan(note, 3);
            return card;
        }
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

    private async Task Open(int id, bool qr)
    {
        CinemaInvoiceDTO? invoice = null;
        if (!await (account ?? this).Work(() => _booking.GetInvoice(id), value => invoice = value)
            || invoice == null || IsDisposed) return;
        if (qr)
        {
            using var ticket = new frmInVe(invoice);
            ticket.ShowDialog(TopLevelControl);
            return;
        }
        await ShowDetails(invoice);
    }

    private async Task ShowDetails(CinemaInvoiceDTO invoice)
    {
        int scrollTop = -viewport.AutoScrollPosition.Y;
        using var details = new frmBookingDetails(invoice);
        await details.ShowInsideAsync(this);
        if (!IsDisposed) viewport.AutoScrollPosition = new Point(0, scrollTop);
    }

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
