using Cinema.BUS.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmMenuSqlServer : CinemaForm
{
    private readonly CinemaSession _session = null!;

    public frmMenuSqlServer()
    {
        InitializeComponent();
    }

    internal frmMenuSqlServer(CinemaSession session) : this()
    {
        _session = session;
        flpQuanTri.Visible = session.IsAdmin;
        flpKhachHang.Visible = !session.IsAdmin;
        lblVaiTro.Text = session.IsAdmin ? "Trang chủ quản trị" : "Trang chủ khách hàng";
        Text = session.IsAdmin ? "Admin · CinemaManagement" : "Khách hàng · CinemaManagement";
    }

    protected override Control WorkSurface => tlpChinh;

    private void BtnPhongChieu_Click(object? sender, EventArgs e) => ShowPage(new frmPhongChieu(_session.Rooms));
    private void BtnLichChieu_Click(object? sender, EventArgs e) => ShowPage(new frmLichChieu(_session.Showtimes));
    private void BtnBapNuoc_Click(object? sender, EventArgs e) => ShowPage(new frmDichVu(_session.Services));
    private void BtnDatVe_Click(object? sender, EventArgs e) => ShowPage(new frmLichChieu(_session.Showtimes, _session.Booking));
    private void BtnVeCuaToi_Click(object? sender, EventArgs e) => ShowPage(new frmVeCuaToi(_session.Booking));
    private void BtnDangXuat_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Retry;

    private void ShowPage(Form page)
    {
        using (page)
            page.ShowDialog(this);
    }
}
