using QuanLyRapChieuPhim.GUI;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using (frmDangNhap frmDangNhap = new frmDangNhap())
            {
                if (frmDangNhap.ShowDialog() == DialogResult.OK)
                {
                    if (string.Equals(Session.Quyen, "Admin", StringComparison.Ordinal))
                        Application.Run(new frmThongKe());
                    else if (string.Equals(Session.Quyen, "KhachHang", StringComparison.Ordinal))
                        Application.Run(new frmLichSuVe());
                }
            }

            Session.Clear();
        }
    }
}