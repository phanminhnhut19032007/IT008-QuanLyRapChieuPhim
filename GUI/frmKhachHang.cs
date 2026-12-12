using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmKhachHang : Form
    {
        private readonly KhachHangBUS khachHangBUS = new KhachHangBUS();
        private KhachHangDTO? khachHangDangChon;

        public frmKhachHang()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BatDoubleBuffer(pnlTop);
            BatDoubleBuffer(pnlDanhSach);
            BatDoubleBuffer(pnlChiTiet);
        }

        private void BatDoubleBuffer(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void frmKhachHang_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(45, 22, 68),
                Color.FromArgb(18, 30, 70),
                45F))
            {
                e.Graphics.FillRectangle(brush, e.ClipRectangle);
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            Rectangle rect = panel.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = TaoDuongBoGoc(rect, 12))
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(118, 62, 160),
                Color.FromArgb(52, 86, 175),
                45F))
            {
                CapNhatVungBoGoc(panel, path);
                e.Graphics.FillPath(brush, path);
            }
        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            Rectangle rect = panel.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = TaoDuongBoGoc(rect, 14))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                CapNhatVungBoGoc(panel, path);
                e.Graphics.FillPath(brush, path);
            }
        }

        private GraphicsPath TaoDuongBoGoc(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void CapNhatVungBoGoc(Panel panel, GraphicsPath path)
        {
            Region oldRegion = panel.Region;
            panel.Region = new Region(path);
            oldRegion?.Dispose();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            HienThiDanhSachKhachHang();
        }

        private void HienThiDanhSachKhachHang()
        {
            try
            {
                string tuKhoa = txtTimKiemSDT.Text.Trim();
                string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";
                dgvKhachHang.DataSource = khachHangBUS.TimKiemKhachHang(tuKhoa, trangThai);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiemSDT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            e.Handled = true;
            HienThiDanhSachKhachHang();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiDanhSachKhachHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiemSDT.Clear();
            if (cboTrangThai.SelectedIndex != 0)
                cboTrangThai.SelectedIndex = 0;
            else
                HienThiDanhSachKhachHang();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            khachHangDangChon = dgvKhachHang.Rows[e.RowIndex].DataBoundItem as KhachHangDTO;
            if (khachHangDangChon == null)
                return;

            HienThiChiTietKhachHang(khachHangDangChon);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (khachHangDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần thay đổi trạng thái.", "Chưa chọn khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(khachHangDangChon.TenDangNhap))
            {
                MessageBox.Show("Khách hàng này chưa liên kết tài khoản.", "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool trangThaiMoi = !khachHangDangChon.TrangThaiTaiKhoan;
            int maKH = khachHangDangChon.MaKH;
                button1.Enabled = false;
            try
            {
                khachHangBUS.CapNhatTrangThaiTaiKhoan(khachHangDangChon.TenDangNhap, trangThaiMoi);
                khachHangDangChon.TrangThaiTaiKhoan = trangThaiMoi;
                khachHangDangChon.TrangThai = trangThaiMoi ? "Hoạt động" : "Bị khóa";
                HienThiChiTietKhachHang(khachHangDangChon);
                HienThiDanhSachKhachHang();
                ChonDongKhachHang(maKH);
                MessageBox.Show(
                    trangThaiMoi ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.",
                    "Cập nhật trạng thái",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật trạng thái tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = khachHangDangChon != null && !string.IsNullOrWhiteSpace(khachHangDangChon.TenDangNhap);
            }
        }

        private void HienThiChiTietKhachHang(KhachHangDTO khachHang)
        {
            txtMaKH.Text = khachHang.MaKH.ToString();
            txtHoTen.Text = khachHang.HoTen;
            txtSDT.Text = khachHang.SoDienThoai;
            txtEmail.Text = khachHang.Email;
            txtDiemTichLuy.Text = khachHang.DiemTichLuy.ToString();

            bool coTaiKhoan = !string.IsNullOrWhiteSpace(khachHang.TenDangNhap);
            lblTrangThaiTK.Text = !coTaiKhoan
                ? "Khách hàng chưa có tài khoản"
                : khachHang.TrangThaiTaiKhoan ? "Tài khoản đang hoạt động" : "Tài khoản đang bị khóa";
            button1.Text = khachHang.TrangThaiTaiKhoan ? "Khóa Tài Khoản" : "Mở Khóa Tài Khoản";
            button1.Enabled = coTaiKhoan;
        }

        private void ChonDongKhachHang(int maKH)
        {
            foreach (DataGridViewRow row in dgvKhachHang.Rows)
            {
                if (Convert.ToInt32(row.Cells[nameof(MaKH)].Value) == maKH)
                {
                    row.Selected = true;
                    dgvKhachHang.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }


    }
}
