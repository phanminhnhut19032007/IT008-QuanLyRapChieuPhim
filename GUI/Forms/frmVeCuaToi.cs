using Cinema.BUS.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmVeCuaToi : CinemaForm
{
    private readonly DatVeBUS _booking = null!;

    public frmVeCuaToi()
    {
        InitializeComponent();
        dgvHoaDon.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
    }

    internal frmVeCuaToi(DatVeBUS booking) : this()
    {
        _booking = booking;
        Shown += FrmVeCuaToi_Shown;
    }

    protected override Control WorkSurface => tlpChinh;

    private async void FrmVeCuaToi_Shown(object? sender, EventArgs e) => await Reload();
    private async void BtnTaiLai_Click(object? sender, EventArgs e) => await Reload();

    private void DgvHoaDon_CurrentCellChanged(object? sender, EventArgs e) =>
        btnXemVe.Enabled = dgvHoaDon.CurrentRow?.DataBoundItem is CinemaInvoiceDTO;

    private async void BtnXemVe_Click(object? sender, EventArgs e)
    {
        if (dgvHoaDon.CurrentRow?.DataBoundItem is CinemaInvoiceDTO item)
            await Work(() => _booking.GetInvoice(item.Id), invoice =>
            {
                using var ticket = new frmInVe(invoice);
                ticket.ShowDialog(this);
            });
    }

    private Task<bool> Reload() => Work(_booking.GetHistory, history => dgvHoaDon.DataSource = history);
}
