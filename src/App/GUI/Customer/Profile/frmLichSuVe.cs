using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using QuanLyRapChieuPhim.Properties;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmLichSuVe : Cinema.GUI.Forms.SqlServer.CinemaForm
    {
        // Biến lưu phần trăm tiến độ (từ 0.0f đến 1.0f)
        private float tyLeDiem = 0f;
        private readonly ChiTietVeBUS chiTietVeBUS = new ChiTietVeBUS();
        private readonly KhachHangBUS khachHangBUS = new KhachHangBUS();
        private readonly TaiKhoanBUS taiKhoanBUS = TaiKhoanBUS.Instance;
        public frmLichSuVe()
        {
            InitializeComponent();
            label4.Cursor = Cursors.Hand;

            label4.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Retry;
                ReturnToMenu();
            };
            this.DoubleBuffered = true;

            // Bật DoubleBuffered cho tất cả Panel và TableLayoutPanel để chống nhấp nháy
            BatDoubleBuffer(tableLayoutPanel1);
            BatDoubleBuffer(panel1);
            BatDoubleBuffer(panel2);
            BatDoubleBuffer(panel5);
            BatDoubleBuffer(panel6);
            dtpNgaySinh.ShowCheckBox = true;
            panel1.SizeChanged += ResizeProfile;
            DpiChangedAfterParent += ResizeProfile;
            ResizeProfile(this, EventArgs.Empty);
        }

        internal static async Task ShowProfileAsync(Form host)
        {
            DialogResult result;
            using (var profile = new frmLichSuVe())
                result = await profile.ShowInsideAsync(host);
            if (result == DialogResult.Retry && !host.IsDisposed)
            {
                host.DialogResult = DialogResult.Retry;
                host.Close();
            }
        }

        private void BtnQuayLai_Click(object sender, EventArgs e) => ReturnToMenu();

        private void ResizeProfile(object sender, EventArgs e)
        {
            int gap = LogicalToDeviceUnits(18);
            int available = panel1.Width - SystemInformation.VerticalScrollBarWidth;
            int width = Math.Clamp(available - panel2.Width - 3 * gap,
                LogicalToDeviceUnits(375), LogicalToDeviceUnits(920));
            int left = Math.Max(gap, (available - panel2.Width - gap - width) / 2);
            int x = panel1.AutoScrollPosition.X + left;
            int y = panel1.AutoScrollPosition.Y + gap;
            panel1.SuspendLayout();
            try
            {
                panel2.Location = new Point(x, y);
                int main = panel2.Right + gap;
                label8.Location = new Point(main, y);
                panel5.SetBounds(main, label8.Bottom + gap, width, panel5.Height);
                panel6.SetBounds(main, panel5.Bottom + gap, width, panel6.Height);
                int gridHeight = Math.Max(LogicalToDeviceUnits(270),
                    panel1.Height - label8.Height - 3 * gap - panel1.AutoScrollMargin.Height);
                dataGridView1.SetBounds(main, panel5.Top, width, gridHeight);

                int fieldWidth = (width - 3 * gap) / 2;
                textBox1.Left = textBox3.Left = label10.Left = label11.Left = gap;
                dtpNgaySinh.Left = textBox4.Left = label12.Left = label13.Left = 2 * gap + fieldWidth;
                textBox1.Width = textBox3.Width = textBox4.Width = dtpNgaySinh.Width = fieldWidth;
                foreach (var input in new[] { textBox5, textBox6, textBox7 })
                {
                    input.Left = gap;
                    input.Width = width - 2 * gap;
                }
            }
            finally { panel1.ResumeLayout(true); }
        }

        private void BatDoubleBuffer(Control ctrl)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, ctrl, new object[] { true });
        }
        private void HienThiDanhSachChiTietVe()
        {
            try
            {
                if (!Session.MaKH.HasValue)
                {
                    dataGridView1.DataSource = new System.Collections.Generic.List<ChiTietVeDTO>();
                    MessageBox.Show(
                        "Không tìm thấy mã khách hàng trong phiên đăng nhập. Vui lòng đăng nhập lại để xem lịch sử vé.",
                        "Thiếu thông tin khách hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                dataGridView1.DataSource = chiTietVeBUS.LayDanhSachChiTietVe(Session.MaKH.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị danh sách chi tiết vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiThongTinCaNhan()
        {
            if (!Session.MaKH.HasValue)
                return;

            try
            {
                KhachHangDTO? khachHang = khachHangBUS.LayThongTinCaNhan(Session.MaKH.Value);
                if (khachHang == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                label1.Text = Session.TenDangNhap ?? khachHang.TenDangNhap;
                textBox1.Text = khachHang.HoTen;
                dtpNgaySinh.Value = khachHang.NgaySinh ?? DateTime.Today;
                dtpNgaySinh.Checked = khachHang.NgaySinh.HasValue;
                textBox3.Text = khachHang.SoDienThoai;
                textBox4.Text = khachHang.Email;
                CapNhatTichDiem(khachHang.DiemTichLuy);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin cá nhân: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!Session.MaKH.HasValue)
            {
                MessageBox.Show("Không tìm thấy mã khách hàng trong phiên đăng nhập.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime? ngaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date: null;

            KhachHangDTO khachHang = new KhachHangDTO
            {
                MaKH = Session.MaKH.Value,
                HoTen = textBox1.Text,
                NgaySinh = ngaySinh,
                SoDienThoai = textBox3.Text,
                Email = textBox4.Text
            };

            button1.Enabled = false;
            try
            {
                khachHangBUS.CapNhatThongTinCaNhan(khachHang);
                textBox1.Text = khachHang.HoTen.Trim();
                dtpNgaySinh.Value = ngaySinh ?? DateTime.Today;
                dtpNgaySinh.Checked = ngaySinh.HasValue;
                textBox3.Text = khachHang.SoDienThoai.Trim();
                textBox4.Text = khachHang.Email.Trim();
                MessageBox.Show("Đã lưu thông tin cá nhân.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông tin chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Session.TenDangNhap))
            {
                MessageBox.Show("Không tìm thấy tài khoản trong phiên đăng nhập.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            button2.Enabled = false;
            try
            {
                taiKhoanBUS.DoiMatKhau(Session.TenDangNhap, textBox5.Text, textBox6.Text, textBox7.Text);
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                MessageBox.Show("Đổi mật khẩu thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông tin chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button2.Enabled = true;
            }
        }

        private void frmLichSuVe_Load(object sender, EventArgs e)
        {
            ChonTabMenu(label5); // Mặc định chọn tab "Thông tin cá nhân"
            label1.Text = Session.TenDangNhap ?? string.Empty;
            ResizeProfile(sender, e);
            HienThiThongTinCaNhan();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            if (panel2.ClientRectangle.Width == 0 || panel2.ClientRectangle.Height == 0) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int r = 14;
            int d = r * 2;
            Rectangle rect = panel2.ClientRectangle;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                // Chỉ cập nhật Region khi kích thước thay đổi để tránh kích hoạt vẽ lại liên tục
                if (panel2.Region == null)
                    panel2.Region = new Region(path);

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(118, 62, 160),
                    Color.FromArgb(52, 86, 175),
                    45F))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, panel1.Width, panel1.Height);
            if (rect.Width == 0 || rect.Height == 0) return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(45, 22, 68),
                Color.FromArgb(18, 30, 70),
                45F))
            {
                // Chỉ tô lại đúng vùng vừa lộ ra khi cuộn (e.ClipRectangle) giúp mượt gấp nhiều lần
                e.Graphics.FillRectangle(brush, e.ClipRectangle);
            }
        }

        private void panel1_Scroll(object sender, ScrollEventArgs e)
        {
            panel1.Invalidate();
        }

        private void panel2_Scroll(object sender, ScrollEventArgs e)
        {
            panel2.Invalidate();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = panel7.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            int r = rect.Height / 2; // Bo tròn 2 đầu dạng viên thuốc (pill shape)

            // 1. Vẽ thanh nền màu xám xanh nhạt (#646E8C)
            using (GraphicsPath bgPath = TaoDuongBoVienThuoc(rect, r))
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(100, 110, 140)))
            {
                e.Graphics.FillPath(bgBrush, bgPath);
            }

            // 2. Vẽ phần điểm đã đạt màu vàng sáng (#F3EA28)
            int fillWidth = (int)(rect.Width * tyLeDiem);
            if (fillWidth >= rect.Height) // Chỉ vẽ khi đủ độ rộng bo tròn
            {
                Rectangle fillRect = new Rectangle(0, 0, fillWidth, rect.Height);
                using (GraphicsPath fillPath = TaoDuongBoVienThuoc(fillRect, r))
                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(243, 234, 40)))
                {
                    e.Graphics.FillPath(fillBrush, fillPath);
                }
            }
        }
        private GraphicsPath TaoDuongBoVienThuoc(Rectangle rect, int r)
        {
            GraphicsPath path = new GraphicsPath();
            int d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void CapNhatTichDiem(int diemHienTai)
        {
            int mocToiDa = 10000;

            // Rút gọn số lớn hơn 1000 thành dạng "k" (vd: 2500 -> "2.5k", 0 -> "0")
            string chuoiDiem = diemHienTai >= 1000
                ? $"{(diemHienTai / 1000.0):0.#}k"
                : diemHienTai.ToString();

            label3.Text = $"{chuoiDiem}";

            // Cập nhật tỉ lệ cho thanh tiến trình
            tyLeDiem = Math.Min(1.0f, (float)diemHienTai / mocToiDa);
            panel7.Invalidate();
        }
        private void ChonTabMenu(Label lblDangChon)
        {
            Color mauVangSang = Color.FromArgb(243, 234, 40);
            Color mauTrangThuong = Color.White;

            // 1. Đưa cả 3 mục menu về màu trắng bình thường
            label7.ForeColor = mauTrangThuong; // Thông tin cá nhân
            label6.ForeColor = mauTrangThuong; // Thành viên
            label5.ForeColor = mauTrangThuong; // Lịch sử mua hàng

            // 2. Tô vàng sáng cả icon lẫn chữ của mục vừa bấm
            lblDangChon.ForeColor = mauVangSang;

            // 3. Căn giữa theo chiều dọc vạch vàng pnlIndicator với dòng đang chọn
            panel8.Top = lblDangChon.Top + (lblDangChon.Height - panel8.Height) / 2;
            panel8.Visible = true;
        }
        private void label5_Click(object sender, EventArgs e)
        {
            ChonTabMenu(label5);
            label8.Text = "THÔNG TIN KHÁCH HÀNG";
            panel5.Visible = true;
            panel6.Visible = true;
            dataGridView1.Visible = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ChonTabMenu(label6);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            ChonTabMenu(label7);
            HienThiDanhSachChiTietVe();
            label8.Text = "LỊCH SỬ MUA HÀNG";
            panel5.Visible = false;
            panel6.Visible = false;
            dataGridView1.Visible = true;

        }
        

    }
}
