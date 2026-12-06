using QuanLyRapChieuPhim.GUI;
using QuanLyRapChieuPhim.BUS;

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
            // Kiểm thử lấy danh sách ghế
            var danhSachGhe = GheBUS.Instance
                .LayDanhSachGheTheoSuatChieu(9);

            string ketQua = "";

            foreach (var ghe in danhSachGhe)
            {
                ketQua += $"Mã ghế: {ghe.MaGhe}\n";
                ketQua += $"Tên ghế: {ghe.TenGhe}\n";
                ketQua += $"Loại ghế: {ghe.LoaiGhe}\n";
                ketQua += $"Giá vé: {ghe.GiaVe:N0} VNĐ\n";
                ketQua += $"Trạng thái: " +
                    (ghe.DaDat ? "Đã đặt" : "Còn trống") + "\n\n";
            }

            MessageBox.Show(
                ketQua,
                $"Danh sách ghế - Tổng: {danhSachGhe.Count}");

            Application.Run(new frmDangNhap());


        }
    }
}