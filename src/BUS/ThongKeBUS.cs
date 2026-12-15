using System;
using System.Collections.Generic;
using System.Data;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL thongKeDAL = new ThongKeDAL();

        public List<ThongKeDoanhThuDTO> LayThongKeDoanhThu(DateTime tuNgay, DateTime denNgay, string kieuThongKe)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");

            if (kieuThongKe is not ("Theo ngày" or "Theo tháng" or "Theo năm"))
                throw new ArgumentException("Vui lòng chọn kiểu thống kê hợp lệ.", nameof(kieuThongKe));

            DataTable dataTable = thongKeDAL.LayThongKeDoanhThu(tuNgay, denNgay, kieuThongKe);
            List<ThongKeDoanhThuDTO> danhSach = new List<ThongKeDoanhThuDTO>(dataTable.Rows.Count);

            foreach (DataRow row in dataTable.Rows)
            {
                DateTime thoiGian = Convert.ToDateTime(row["ThoiGian"]);
                string nhanThoiGian = kieuThongKe switch
                {
                    "Theo ngày" => thoiGian.ToString("dd/MM/yyyy"),
                    "Theo tháng" => thoiGian.ToString("MM/yyyy"),
                    _ => thoiGian.ToString("yyyy")
                };

                danhSach.Add(new ThongKeDoanhThuDTO
                {
                    ThoiGian = nhanThoiGian,
                    SoVeBan = Convert.ToInt32(row["SoVeBan"]),
                    DoanhThu = Convert.ToDecimal(row["DoanhThu"])
                });
            }

            return danhSach;
        }
    }
}