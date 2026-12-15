using Cinema.BUS.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmDangNhap : CinemaForm
{
    private readonly CinemaSqlBUS _application = null!;
    internal CinemaSession? Session { get; private set; }

    public frmDangNhap()
    {
        InitializeComponent();
    }

    internal frmDangNhap(CinemaSqlBUS application) : this() => _application = application;

    protected override Control WorkSurface => tlpChinh;

    private async void BtnDangNhap_Click(object? sender, EventArgs e)
    {
        var username = txtTenDangNhap.Text;
        var password = txtMatKhau.Text;
        if (!await Work(() => _application.SignIn(username, password), result => Session = result))
            return;
        txtMatKhau.Clear();
        if (Session is null)
        {
            MessageBox.Show(this, "Thông tin đăng nhập không hợp lệ hoặc tài khoản đã bị khóa.");
            txtMatKhau.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
