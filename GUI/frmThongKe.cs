using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly ThongKeBUS thongKeBUS = new ThongKeBUS();
        private static readonly Color MauTimDam = Color.FromArgb(45, 22, 68);
        private static readonly Color MauXanhDen = Color.FromArgb(18, 30, 70);
        private static readonly Color MauTimSang = Color.FromArgb(118, 62, 160);
        private static readonly Color MauXanhDuong = Color.FromArgb(52, 86, 175);

        public frmThongKe()
        {
            InitializeComponent();
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            cboKieuThongKe.SelectedIndex = 0;
            btnThongKe.Click += btnThongKe_Click;
            chartDoanhThu.MouseClick += chartDoanhThu_MouseClick;
            BatDoubleBuffer(pnlTop);
            BatDoubleBuffer(pnlTongQuan);
            BatDoubleBuffer(tblKpi);
            BatDoubleBuffer(pnlCardTongVe);
            BatDoubleBuffer(pnlCardDoanhThu);
            BatDoubleBuffer(pnlMain);
            BatDoubleBuffer(splitMain);
            BatDoubleBuffer(pnlChartCard);
            BatDoubleBuffer(pnlTableCard);
            HienThiThongKe();
        }

        private void btnThongKe_Click(object? sender, EventArgs e)
        {
            HienThiThongKe();
        }

        private void HienThiThongKe()
        {
            try
            {
                string kieuThongKe = cboKieuThongKe.SelectedItem?.ToString() ?? string.Empty;
                List<ThongKeDoanhThuDTO> danhSachBieuDo = thongKeBUS.LayThongKeDoanhThu(
                    dtpTuNgay.Value,
                    dtpDenNgay.Value,
                    kieuThongKe);
                List<ThongKeDoanhThuDTO> danhSachChiTietTheoNgay = thongKeBUS.LayThongKeDoanhThu(
                    dtpTuNgay.Value,
                    dtpDenNgay.Value,
                    "Theo ngày");

                HienThiBangChiTietTheoNgay(danhSachChiTietTheoNgay, "CHI TIẾT DOANH THU THEO NGÀY");
                lblTongVe.Text = danhSachChiTietTheoNgay.Sum(item => item.SoVeBan).ToString("N0", CultureInfo.CurrentCulture);
                lblTongDoanhThu.Text = danhSachChiTietTheoNgay.Sum(item => item.DoanhThu).ToString("N0", CultureInfo.CurrentCulture) + " ₫";

                Series series = chartDoanhThu.Series["DoanhThu"];
                series.Points.Clear();
                series["PointWidth"] = "0.7";
                series.IsXValueIndexed = true;
                foreach (ThongKeDoanhThuDTO mucThongKe in danhSachBieuDo)
                {
                    int diem = series.Points.AddY((double)mucThongKe.DoanhThu);
                    series.Points[diem].AxisLabel = mucThongKe.ThoiGian;
                    series.Points[diem].ToolTip = mucThongKe.DoanhThu.ToString("N0", CultureInfo.CurrentCulture) + " ₫";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải thống kê doanh thu: " + ex.Message, "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chartDoanhThu_MouseClick(object? sender, MouseEventArgs e)
        {
            HitTestResult hit = chartDoanhThu.HitTest(e.X, e.Y);
            if (hit.ChartElementType != ChartElementType.DataPoint ||
                hit.Series != chartDoanhThu.Series["DoanhThu"] ||
                hit.PointIndex < 0)
            {
                return;
            }

            string nhanKy = hit.Series.Points[hit.PointIndex].AxisLabel;
            DateTime tuNgayKy;
            DateTime denNgayKy;

            if (cboKieuThongKe.SelectedItem?.ToString() == "Theo tháng")
            {
                if (!DateTime.TryParseExact(nhanKy, "MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgayKy))
                    return;

                denNgayKy = tuNgayKy.AddMonths(1).AddDays(-1);
            }
            else if (int.TryParse(nhanKy, out int nam))
            {
                tuNgayKy = new DateTime(nam, 1, 1);
                denNgayKy = new DateTime(nam, 12, 31);
            }
            else
            {
                return;
            }

            DateTime tuNgay = tuNgayKy > dtpTuNgay.Value.Date ? tuNgayKy : dtpTuNgay.Value.Date;
            DateTime denNgay = denNgayKy < dtpDenNgay.Value.Date ? denNgayKy : dtpDenNgay.Value.Date;
            if (tuNgay > denNgay)
                return;

            try
            {
                List<ThongKeDoanhThuDTO> danhSachTheoNgay = thongKeBUS.LayThongKeDoanhThu(tuNgay, denNgay, "Theo ngày");
                HienThiBangChiTietTheoNgay(danhSachTheoNgay, $"CHI TIẾT DOANH THU THEO NGÀY - {nhanKy}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chi tiết doanh thu theo ngày: " + ex.Message, "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiBangChiTietTheoNgay(List<ThongKeDoanhThuDTO> danhSach, string tieuDe)
        {
            dgvThongKe.DataSource = null;
            dgvThongKe.DataSource = danhSach;
            lblTableTitle.Text = tieuDe;
        }

        private static void BatDoubleBuffer(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void frmThongKe_Paint(object? sender, PaintEventArgs e)
        {
            Rectangle bounds = ClientRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using LinearGradientBrush brush = new LinearGradientBrush(
                bounds, MauTimDam, MauXanhDen, 45F);
            e.Graphics.FillRectangle(brush, e.ClipRectangle);
        }

        private void pnlGradient_Paint(object? sender, PaintEventArgs e)
        {
            
        }

        private void pnlWhiteCard_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel)
                return;

            Rectangle bounds = panel.ClientRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = TaoDuongBoGoc(bounds, 14);
            CapNhatVungBoGoc(panel, path);
            using SolidBrush brush = new SolidBrush(Color.White);
            e.Graphics.FillPath(brush, path);
        }

        private void btnThongKe_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button button)
                return;

            Rectangle bounds = button.ClientRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = TaoDuongBoGoc(bounds, 10);
            button.Region = new Region(path);
        }

        private static GraphicsPath TaoDuongBoGoc(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void CapNhatVungBoGoc(Control control, GraphicsPath path)
        {
            Region? oldRegion = control.Region;
            control.Region = new Region(path);
            oldRegion?.Dispose();
        }
    }
}
