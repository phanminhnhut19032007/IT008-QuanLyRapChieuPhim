
using System;
using System.Collections.Generic;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS
{
    public class ThanhToanBUS
    {
        private static ThanhToanBUS instance;

        public static ThanhToanBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new ThanhToanBUS();

                return instance;
            }
        }

        private ThanhToanBUS() { }

        public ThanhToanDTO ThanhToanDatVe(
            int maLichChieu,
            int? maKH,
            string phuongThucThanhToan,
            List<int> danhSachGhe,
            Dictionary<int, int> danhSachDichVu)
        {
            // 1. Kiểm tra mã lịch chiếu
            if (maLichChieu <= 0)
                throw new ArgumentException(
                    "Mã lịch chiếu không hợp lệ!");

            // 2. Kiểm tra mã khách hàng
            if (maKH.HasValue && maKH.Value <= 0)
                throw new ArgumentException(
                    "Mã khách hàng không hợp lệ!");

            // 3. Kiểm tra phương thức thanh toán
            if (phuongThucThanhToan != "Tiền mặt"
                && phuongThucThanhToan != "QR")
                throw new ArgumentException(
                    "Phương thức thanh toán không hợp lệ!");

            // 4. Kiểm tra danh sách ghế
            if (danhSachGhe == null || danhSachGhe.Count == 0)
                throw new ArgumentException(
                    "Vui lòng chọn ít nhất một ghế!");

            HashSet<int> gheDaChon = new HashSet<int>();

            foreach (int maGhe in danhSachGhe)
            {
                if (maGhe <= 0)
                    throw new ArgumentException(
                        "Mã ghế không hợp lệ!");

                if (!gheDaChon.Add(maGhe))
                    throw new ArgumentException(
                        "Danh sách ghế bị trùng!");
            }

            // 5. Kiểm tra danh sách dịch vụ
            if (danhSachDichVu == null)
                throw new ArgumentException(
                    "Danh sách dịch vụ không hợp lệ!");

            foreach (var dv in danhSachDichVu)
            {
                if (dv.Key <= 0 || dv.Value <= 0)
                    throw new ArgumentException(
                        "Thông tin dịch vụ không hợp lệ!");
            }

            // 6. Gọi DAL thực hiện thanh toán
            return ThanhToanDAL.Instance.ThanhToanDatVe(
                maLichChieu,
                maKH,
                phuongThucThanhToan,
                danhSachGhe,
                danhSachDichVu);
        }
    }
}
