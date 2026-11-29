using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmThongKe : Form
    {
        private static readonly Color MauTimDam = Color.FromArgb(45, 22, 68);
        private static readonly Color MauXanhDen = Color.FromArgb(18, 30, 70);
        private static readonly Color MauTimSang = Color.FromArgb(118, 62, 160);
        private static readonly Color MauXanhDuong = Color.FromArgb(52, 86, 175);

        public frmThongKe()
        {
            InitializeComponent();
            BatDoubleBuffer(pnlTop);
            BatDoubleBuffer(pnlTongQuan);
            BatDoubleBuffer(tblKpi);
            BatDoubleBuffer(pnlCardTongVe);
            BatDoubleBuffer(pnlCardDoanhThu);
            BatDoubleBuffer(pnlMain);
            BatDoubleBuffer(splitMain);
            BatDoubleBuffer(pnlChartCard);
            BatDoubleBuffer(pnlTableCard);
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
            if (sender is not Panel panel)
                return;

            Rectangle bounds = panel.ClientRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = TaoDuongBoGoc(bounds, 14);
            CapNhatVungBoGoc(panel, path);
            using LinearGradientBrush brush = new LinearGradientBrush(
                bounds, MauTimSang, MauXanhDuong, 45F);
            e.Graphics.FillPath(brush, path);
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
