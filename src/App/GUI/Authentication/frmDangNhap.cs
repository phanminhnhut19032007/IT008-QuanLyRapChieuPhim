using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using QuanLyRapChieuPhim.GUI.auth;
using System;
using System.Drawing;
using System.Windows.Forms;
using Cinema.BUS.SqlServer;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmDangNhap : Form
    {
        private string tenDaLuu;
        private bool daTuDien;

        public frmDangNhap()
        {
            InitializeComponent();
            Cinema.GUI.Forms.SqlServer.ChristmasArtwork.SetBackdrop(this, pblDangNhap);
            KhoiTaoGiaoDienDangNhap();

            // Gán phím Enter cho nút Đăng nhập và ESC cho nút Hủy/Thoát
            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnHuy;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;

            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnHuy;
            tb2.UseSystemPasswordChar = true;
            Shown += DocDangNhapDaLuu;
            tb2.TextChanged += (_, _) => daTuDien = false;
            tb1.TextChanged += (_, _) =>
            {
                if (tenDaLuu == null || tb1.Text.Trim() == tenDaLuu) return;
                if (daTuDien) tb2.Clear();
                chkGhiNho.Checked = false;
            };
            // Khi thay tên bằng code, không tự ý xóa bản lưu trên đĩa.
            chkGhiNho.Click += (_, _) =>
            {
                if (chkGhiNho.Checked) return;
                if (daTuDien) tb2.Clear();
                XoaBanLuu();
            };
        }

        private void DocDangNhapDaLuu(object sender, EventArgs e)
        {
            try
            {
                var info = GhiNhoDangNhap.Doc();
                if (!info.HasValue) return;
                tenDaLuu = info.Value.Ten;
                tb1.Text = tenDaLuu;
                tb2.Text = info.Value.MatKhau;
                daTuDien = true;
                chkGhiNho.Checked = true;
                btnDangNhap.Focus();
            }
            catch (Exception ex) when (GhiNhoDangNhap.LaLoiLuuTru(ex))
            {
                XoaBanLuu();
                MessageBox.Show(this, "Không đọc được thông tin đã lưu. Bạn hãy đăng nhập lại.",
                    "Cinema Star", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void XoaBanLuu()
        {
            if (GhiNhoDangNhap.ThuXoa())
            {
                tenDaLuu = null;
                return;
            }
            chkGhiNho.Checked = tenDaLuu != null && tb1.Text.Trim() == tenDaLuu;
            MessageBox.Show(this, "Không xóa được mật khẩu đã lưu. Hãy kiểm tra quyền ghi thư mục CinemaStar.",
                "Cinema Star", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void CapNhatBanLuu(string ten, string matKhau)
        {
            if (!chkGhiNho.Checked)
            {
                if (tenDaLuu != null) XoaBanLuu();
                return;
            }

            try
            {
                GhiNhoDangNhap.Luu(ten, matKhau);
                tenDaLuu = ten;
            }
            catch (Exception ex) when (GhiNhoDangNhap.LaLoiLuuTru(ex))
            {
                chkGhiNho.Checked = false;
                MessageBox.Show(this, "Đăng nhập thành công nhưng không lưu được mật khẩu mới.",
                    "Cinema Star", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KhoiTaoGiaoDienDangNhap()
        {
            //  Bo góc panel đăng nhập chính
            if (pblDangNhap != null)
            {
                pblDangNhap.Resize += (s, e) => effuiux.BoGocControl(pblDangNhap, 24);
                effuiux.BoGocControl(pblDangNhap, 24);
            }

            // Cắt tròn khung ảnh động và vẽ viền vàng.
            if (picGif != null)
            {
                picGif.SizeMode = PictureBoxSizeMode.StretchImage;
                effuiux.BoTronControl(picGif);
                picGif.Paint += (s, e) =>
                {
                    effuiux.VeVienTron(e.Graphics, picGif.Width, picGif.Height, Cinema.GUI.Forms.SqlServer.CinemaTheme.Accent, 2f);
                };
            }
            if (tb1 != null)
            {
                tb1.Resize += (s, e) => effuiux.BoGocControl(tb1, 4);
                effuiux.BoGocControl(tb1, 4);
            }
            if (tb2 != null)
            {
                tb2.Resize += (s, e) => effuiux.BoGocControl(tb2, 4);
                effuiux.BoGocControl(tb2, 4);
            }
            if(btnDangNhap != null)
            {
                btnDangNhap.Resize += (s, e) => effuiux.BoGocControl(btnDangNhap, 18);
                effuiux.BoGocControl(btnDangNhap, 18);
            }
            if(btnHuy != null)
            {
                btnHuy.Resize += (s, e) => effuiux.BoGocControl(btnHuy, 18);
                effuiux.BoGocControl(btnHuy, 18);
            }


        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = tb1.Text.Trim();
                string matKhau = tb2.Text;

                // 1. Kiểm tra tên đăng nhập
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                    tb1.Focus();
                    return;
                }

                // 2. Kiểm tra mật khẩu
                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    tb2.Focus();
                    return;
                }

                // 3. Xác thực tài khoản bằng BUS của Nhựt
                var (thanhCong, thongBao, tk) =
                    TaiKhoanBUS.Instance.XuLyDangNhap(
                        tenDangNhap, matKhau);

                if (!thanhCong)
                {
                    MessageBox.Show(thongBao, "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    tb2.SelectAll();
                    tb2.Focus();
                    return;
                }

                // 4. Đăng nhập thành công
                try
                {
                    CapNhatBanLuu(tenDangNhap, matKhau);
                    tb2.Clear();
                    var sessionKha = CinemaSessionBUS.FromCurrentSession();

                    // Mở trang chủ tương ứng với quyền tài khoản
                    using (Form frm = sessionKha.IsAdmin
                     ? new Cinema.MovieManagerForm(sessionKha)
                     : new Cinema.MainForm(sessionKha))
                    {
                        this.Hide();
                        frm.ShowDialog();
                    }
                }
                finally
                {
                    // 6. Xóa phiên khi đóng trang chủ
                    Session.Clear();
                    tb2.Clear();
                    if (tenDaLuu != null && !GhiNhoDangNhap.CoBanLuu)
                    {
                        tenDaLuu = null;
                        chkGhiNho.Checked = false;
                    }
                    this.Show();
                    tb1.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Xác nhận thoát ứng dụng
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát ứng dụng không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


        private void llbTaoTaiKhoan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide(); // Ẩn tạm form Đăng nhập
            using (frmDangKy frm = new frmDangKy())
            {
                frm.ShowDialog(); // Mở form Đăng ký và chờ người dùng thao tác xong
            }
            this.Show(); // Tự động hiện lại form Đăng nhập khi form Đăng ký đóng
        }

      

        private void llbQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide(); // Ẩn tạm form Đăng nhập
            using (frmDoiMatKhau frm = new frmDoiMatKhau())
            {
                frm.ShowDialog(); // Mở form Đổi mật khẩu và chờ người dùng thao tác xong
            }
            this.Show(); // Tự động hiện lại form Đăng nhập khi form Đổi mật khẩu đóng
        }
    }
}
