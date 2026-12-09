using System;
using System.Collections.Generic;
using System.Data;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS
{
    public class ChiTietVeBUS
    {
        private readonly ChiTietVeDAL chiTietVeDAL = new ChiTietVeDAL();

        public List<ChiTietVeDTO> LayDanhSachChiTietVe(int maKH)
        {
            if (maKH <= 0)
                throw new ArgumentOutOfRangeException(nameof(maKH), "Mã khách hàng phải lớn hơn 0.");

            DataTable dataTable = chiTietVeDAL.LayDanhSachChiTietVe(maKH);
            List<ChiTietVeDTO> danhSach = new List<ChiTietVeDTO>(dataTable.Rows.Count);

            foreach (DataRow row in dataTable.Rows)
            {
                danhSach.Add(new ChiTietVeDTO(
                    Convert.ToString(row["MaVe"]) ?? string.Empty,
                    Convert.ToString(row["SoGhe"]) ?? string.Empty,
                    Convert.ToString(row["TenPhim"]) ?? string.Empty,
                    Convert.ToDateTime(row["NgayMuaVe"]),
                    Convert.ToDateTime(row["ThoiGianChieu"]),
                    Convert.ToDecimal(row["GiaVe"]),
                    Convert.ToString(row["TrangThai"]) ?? string.Empty));
            }

            return danhSach;
        }
    }
}
