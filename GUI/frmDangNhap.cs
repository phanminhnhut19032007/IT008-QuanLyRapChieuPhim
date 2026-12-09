using System;
using System.Windows.Forms;
using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            lblThongBao.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtMatKhau.Text))
            {
                lblThongBao.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            btnDangNhap.Enabled = false;
            try
            {
                TaiKhoanDTO? taiKhoan = taiKhoanBUS.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (taiKhoan == null)
                {
                    lblThongBao.Text = "Thông tin không đúng hoặc tài khoản không hoạt động.";
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                Session.TenDangNhap = taiKhoan.TenDangNhap;
                Session.Quyen = taiKhoan.Quyen;
                Session.MaKH = taiKhoan.MaKH;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng nhập. Vui lòng kiểm tra kết nối cơ sở dữ liệu.\n\n" + ex.Message,
                    "Lỗi đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnDangNhap.Enabled = true;
            }
        }
    }
}
