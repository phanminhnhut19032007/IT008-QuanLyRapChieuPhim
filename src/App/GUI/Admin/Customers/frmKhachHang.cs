#nullable enable annotations
using Cinema.GUI.Forms.SqlServer;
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
            foreach (var card in new[] { pnlTop, pnlDanhSach, pnlChiTiet })
            {
                card.SizeChanged += UpdateCardRegion;
                UpdateCardRegion(card, EventArgs.Empty);
            }
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            int[] widths = { 58, 110, 98, 125, 78, 84 };
            for (int i = 0; i < widths.Length; i++)
                dgvKhachHang.Columns[i].MinimumWidth = LogicalToDeviceUnits(widths[i]);
            ClientSizeChanged += ResizeCustomers;
            DpiChangedAfterParent += ResizeCustomers;
            ResizeCustomers(this, EventArgs.Empty);
        }

        private bool arranging;

        private void ResizeCustomers(object sender, EventArgs e)
        {
            if (arranging || ClientSize.Width < 1 || ClientSize.Height < 1) return;
            arranging = true;
            SuspendLayout();
            try
            {
                int Px(int value) => LogicalToDeviceUnits(value);
                int gap = Px(14);
                int margin = Px(18);
                int header = Math.Max(Px(56), lblTieuDe.PreferredHeight + Px(12));
                int line = Math.Max(Px(36), Math.Max(txtTimKiemSDT.Height, cboTrangThai.Height) + Px(6));
                int field = lblMaKH.PreferredHeight + txtMaKH.Height + Px(3);
                int leftLabel = lblTimKiem.PreferredWidth + Px(8);
                int rightLabel = lblLocTrangThai.PreferredWidth + Px(8);
                int refreshWidth = Px(116);
                // Measure the viewport before scrollbars. Old scrollbars must not force
                // the narrow layout to persist after the admin window grows again.
                int viewportWidth = ClientSize.Width + (VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0);
                int viewportHeight = ClientSize.Height + (HorizontalScroll.Visible ? SystemInformation.HorizontalScrollBarHeight : 0);
                int available = viewportWidth - 2 * margin;
                bool stacked = available < Px(845);
                bool wrap = available < leftLabel + rightLabel + refreshWidth + Px(360);
                int filterHeight = (wrap ? 2 : 1) * line + (wrap ? Px(26) : Px(20));
                int bodyTop = header + filterHeight + gap;
                int detailsMin = lblTieuDeChiTiet.PreferredHeight + (stacked ? 3 : 5) * (field + Px(6))
                    + Px(105);
                int minimumHeight = bodyTop + detailsMin + margin + (stacked ? Px(195) + gap : 0);
                int minimumWidth = Px(500);
                bool scroll = viewportWidth < minimumWidth || viewportHeight < minimumHeight;
                if (!scroll && AutoScroll) AutoScrollPosition = Point.Empty;
                AutoScrollMinSize = scroll ? new Size(minimumWidth, minimumHeight) : Size.Empty;
                AutoScroll = scroll;
                if (viewportHeight < minimumHeight) viewportWidth -= SystemInformation.VerticalScrollBarWidth;
                if (viewportWidth < minimumWidth) viewportHeight -= SystemInformation.HorizontalScrollBarHeight;
                int width = Math.Max(minimumWidth, viewportWidth) - 2 * margin;
                int height = Math.Max(minimumHeight, viewportHeight) - bodyTop - margin;
                int x = AutoScrollPosition.X + margin, y = AutoScrollPosition.Y;

                pictureBox1.SetBounds(x, y + Px(6), Px(58), header - Px(12));
                lblTieuDe.Location = new Point(pictureBox1.Right + Px(8), y + (header - lblTieuDe.Height) / 2);
                pnlTop.SetBounds(x, y + header, width, filterHeight);
                int last = width - gap;
                int filterY = filterHeight - Px(10) - line;
                int statusWidth = Math.Clamp(width / 5, Px(135), Px(235));
                btnLamMoi.SetBounds(last - refreshWidth, filterY, refreshWidth, line);
                int statusLeft = wrap ? gap : btnLamMoi.Left - gap - statusWidth - rightLabel;
                lblLocTrangThai.Location = new Point(statusLeft, filterY + (line - lblLocTrangThai.Height) / 2);
                cboTrangThai.SetBounds(statusLeft + rightLabel, filterY + (line - cboTrangThai.Height) / 2,
                    btnLamMoi.Left - gap - statusLeft - rightLabel, cboTrangThai.Height);
                lblTimKiem.Location = new Point(gap, Px(10) + (line - lblTimKiem.Height) / 2);
                txtTimKiemSDT.SetBounds(gap + leftLabel, Px(10) + (line - txtTimKiemSDT.Height) / 2,
                    (wrap ? last : statusLeft - gap) - gap - leftLabel, txtTimKiemSDT.Height);

                int detailWidth = stacked ? width : Math.Clamp(width * 28 / 100, Px(265), Px(390));
                int listHeight = stacked ? height - detailsMin - gap : height;
                pnlDanhSach.SetBounds(x, y + bodyTop, stacked ? width : width - detailWidth - gap, listHeight);
                pnlChiTiet.SetBounds(stacked ? x : pnlDanhSach.Right + gap,
                    stacked ? pnlDanhSach.Bottom + gap : y + bodyTop, detailWidth, stacked ? detailsMin : height);
                LayoutCustomerDetails(stacked, field, gap);
            }
            finally
            {
                ResumeLayout(true);
                arranging = false;
            }
        }

        private void LayoutCustomerDetails(bool stacked, int field, int gap)
        {
            int inner = pnlChiTiet.ClientSize.Width - gap * 2;
            int fieldWidth = stacked ? (inner - gap) / 2 : inner;
            lblTieuDeChiTiet.Location = new Point(gap, gap);
            int top = lblTieuDeChiTiet.Bottom + LogicalToDeviceUnits(10);
            var labels = new[] { lblMaKH, lblHoTen, lblSDT, lblEmail, lblDiemTichLuy };
            var inputs = new[] { txtMaKH, txtHoTen, txtSDT, txtEmail, txtDiemTichLuy };
            int step = field + LogicalToDeviceUnits(6);
            if (!stacked)
                step = Math.Clamp((pnlChiTiet.Height - top - LogicalToDeviceUnits(90)) / 5,
                    field + LogicalToDeviceUnits(4), field + LogicalToDeviceUnits(18));
            for (int i = 0; i < labels.Length; i++)
            {
                int x = gap + (stacked ? i % 2 * (fieldWidth + gap) : 0);
                int y = top + (stacked ? i / 2 : i) * step;
                labels[i].Location = new Point(x, y);
                inputs[i].SetBounds(x, labels[i].Bottom + LogicalToDeviceUnits(2), fieldWidth, inputs[i].Height);
            }
            pnlPhanCach.SetBounds(gap, txtDiemTichLuy.Bottom + LogicalToDeviceUnits(7), inner, 1);
            lblTrangThaiTK.Location = new Point(gap, pnlPhanCach.Bottom + LogicalToDeviceUnits(6));
            button1.SetBounds(gap, lblTrangThaiTK.Bottom + LogicalToDeviceUnits(6), inner, LogicalToDeviceUnits(36));
        }

        private void UpdateCardRegion(object sender, EventArgs e)
        {
            if (sender is not Panel panel || panel.Width < 1 || panel.Height < 1) return;
            using var path = TaoDuongBoGoc(panel.ClientRectangle, panel == pnlTop ? 12 : 14);
            panel.Region = new Region(path);
            panel.Invalidate();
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
                CinemaTheme.Card,
                CinemaTheme.Background,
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
                CinemaTheme.Selection,
                CinemaTheme.Header,
                45F))
            {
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
            using (SolidBrush brush = new SolidBrush(panel.BackColor))
            {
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

        private int requestVersion;

        private async void frmKhachHang_Load(object sender, EventArgs e)
        {
            ResizeCustomers(sender, e);
            await HienThiDanhSachKhachHangAsync();
        }

        private async Task HienThiDanhSachKhachHangAsync()
        {
            int version = ++requestVersion;
            try
            {
                string tuKhoa = txtTimKiemSDT.Text.Trim();
                string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";
                var rows = await Task.Run(() => khachHangBUS.TimKiemKhachHang(tuKhoa, trangThai));
                if (!IsDisposed && !Disposing && version == requestVersion)
                    dgvKhachHang.DataSource = rows;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && version == requestVersion)
                    MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtTimKiemSDT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            e.Handled = true;
            await HienThiDanhSachKhachHangAsync();
        }

        private async void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) await HienThiDanhSachKhachHangAsync();
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiemSDT.Clear();
            if (cboTrangThai.SelectedIndex != 0)
                cboTrangThai.SelectedIndex = 0;
            else
                await HienThiDanhSachKhachHangAsync();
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


        private async void button1_Click(object sender, EventArgs e)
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
            var login = khachHangDangChon.TenDangNhap;
            Enabled = false;
            try
            {
                await Task.Run(() => khachHangBUS.CapNhatTrangThaiTaiKhoan(login, trangThaiMoi));
                if (IsDisposed || Disposing) return;
                khachHangDangChon.TrangThaiTaiKhoan = trangThaiMoi;
                khachHangDangChon.TrangThai = trangThaiMoi ? "Hoạt động" : "Bị khóa";
                HienThiChiTietKhachHang(khachHangDangChon);
                await HienThiDanhSachKhachHangAsync();
                if (IsDisposed || Disposing) return;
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
                if (!IsDisposed && !Disposing) Enabled = true;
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
