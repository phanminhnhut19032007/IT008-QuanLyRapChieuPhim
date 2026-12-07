using QuanLyRapChieuPhim.GUI;
using QuanLyRapChieuPhim.BUS;

using QuanLyRapChieuPhim.DAL;
using System.Collections.Generic;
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
            try
            {
                // Lấy mã khách hàng kiểm thử
                object maKHObj = DataProvider.Instance.ExecuteScalar(
                    @"SELECT MaKH FROM KhachHang
              WHERE TenDangNhap = 'khachhang1'");

                // Lấy mã dịch vụ kiểm thử
                object maDVObj = DataProvider.Instance.ExecuteScalar(
                    @"SELECT TOP 1 MaDichVu FROM DichVu
              WHERE TenDichVu = N'TEST_Combo_0712'
                AND DonGia = 45000
                AND TrangThai = 1
              ORDER BY MaDichVu");

                if (maKHObj is not int maKH ||
                    maDVObj is not int maDV)
                {
                    throw new Exception(
                        "Chưa có dữ liệu kiểm thử!");
                }

                // Chọn ghế A01 và A03 VIP
                List<int> danhSachGhe = new List<int>
        {
            1, 3
        };

                // Mua 2 combo bắp nước
                Dictionary<int, int> danhSachDichVu =
                    new Dictionary<int, int>
                    {
                { maDV, 2 }
                    };

                // Gọi BUS thực hiện thanh toán
                var ketQua = ThanhToanBUS.Instance.ThanhToanDatVe(
                    9,
                    maKH,
                    "Tiền mặt",
                    danhSachGhe,
                    danhSachDichVu);

                MessageBox.Show(
                    $"Thanh toán thành công!\n\n" +
                    $"Mã hóa đơn: {ketQua.MaHoaDon}\n" +
                    $"Tiền vé: {ketQua.TienVe:N0} VNĐ\n" +
                    $"Tiền dịch vụ: {ketQua.TienDichVu:N0} VNĐ\n" +
                    $"Tổng tiền: {ketQua.TongTien:N0} VNĐ\n" +
                    $"Điểm cộng: {ketQua.DiemCong}",
                    "Kiểm thử thanh toán");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi thanh toán");
            }
            Application.Run(new frmDangNhap());


        }
    }
}