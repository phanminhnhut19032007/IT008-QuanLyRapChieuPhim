
using Cinema.BUS.SqlServer;
using QuanLyRapChieuPhim.GUI;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmMenuSqlServer : CinemaForm
{
    private readonly CinemaSession _session = null!;

    public frmMenuSqlServer()
    {
        InitializeComponent();
    }
    private void MoHoSoCaNhan()
    {
        using (var frm = new frmLichSuVe())
        {
            if (frm.ShowDialog(this) == DialogResult.Retry)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }

    internal frmMenuSqlServer(CinemaSession session) : this()
    {
        _session = session;

        // Phân quyền giao diện
        flpQuanTri.Visible = session.IsAdmin;
        flpKhachHang.Visible = !session.IsAdmin;

        lblVaiTro.Text = session.IsAdmin
            ? "Trang chủ quản trị"
            : "Trang chủ khách hàng";

        Text = session.IsAdmin
            ? "Admin - CinemaManagement"
            : "Khách hàng - CinemaManagement";

        // Mở rộng vùng chứa menu
        tlpMenu.SetRowSpan(pnlMenuTheoQuyen, 2);
        flpQuanTri.AutoScroll = true;
        flpKhachHang.AutoScroll = true;

        // Bổ sung chức năng của Nhân
        if (session.IsAdmin)
        {

            ThemNutMenu(flpQuanTri, "Quản lý phim",
     () => ShowPage(new Cinema.MovieManagerForm(_session)));

            ThemNutMenu(flpQuanTri, "Quản lý khách hàng",
                () => ShowPage(new frmKhachHang()));

            ThemNutMenu(flpQuanTri, "Thống kê doanh thu",
                () => ShowPage(new frmThongKe()));
        }
        else
        {
             ThemNutMenu(flpQuanTri, "Quản lý phim",
              () => ShowPage(new Cinema.MovieManagerForm(_session)));

            ThemNutMenu(flpKhachHang, "Hồ sơ cá nhân",
                MoHoSoCaNhan);
        }
    }
    private void MoDanhSachPhim()
    {
        using var frm = new Cinema.MainForm(_session);

        if (frm.ShowDialog(this) == DialogResult.Retry)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }

    protected override Control WorkSurface => tlpChinh;

    // Tạo nút mới theo giao diện của Kha
    private void ThemNutMenu(
        FlowLayoutPanel panel, string ten, Action action)
    {
        Button btn = new Button
        {
            Text = ten,
            Size = btnPhongChieu.Size,
            Font = btnPhongChieu.Font,
            BackColor = btnPhongChieu.BackColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Margin = btnPhongChieu.Margin,
            Cursor = Cursors.Hand
        };

        btn.FlatAppearance.BorderColor =
            btnPhongChieu.FlatAppearance.BorderColor;

        btn.Click += (s, e) => action();

        panel.Controls.Add(btn);
    }

    // Các chức năng gốc của Kha
    private void BtnPhongChieu_Click(
        object? sender, EventArgs e)
        => ShowPage(new frmPhongChieu(_session));

    private void BtnLichChieu_Click(
        object? sender, EventArgs e)
        => ShowPage(new FormManagerSchedule(_session));

    private void BtnBapNuoc_Click(
        object? sender, EventArgs e)
        => ShowPage(new frmDichVu(_session.Services));

    private void BtnDatVe_Click(
        object? sender, EventArgs e)
        => ShowPage(new frmLichChieu(
            _session.Showtimes, _session.Booking));

    private async void BtnVeCuaToi_Click(object? sender, EventArgs e)
    {
        using var history = new frmVeCuaToi(_session.Booking);
        await history.ShowInsideAsync(this);
    }

    private void BtnDangXuat_Click(
        object? sender, EventArgs e)
        => DialogResult = DialogResult.Retry;

    private void ShowPage(Form page)
    {
        using (page)
            page.ShowDialog(this);
    }
}
