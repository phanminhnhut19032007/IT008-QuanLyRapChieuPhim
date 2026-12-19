
using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.DAL
{
    public class ThanhToanDAL
    {
        private static ThanhToanDAL instance;

        public static ThanhToanDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new ThanhToanDAL();

                return instance;
            }
        }

        private ThanhToanDAL() { }

        public ThanhToanDTO ThanhToanDatVe(
            int maLichChieu,
            int? maKH,
            string phuongThucThanhToan,
            List<int> danhSachGhe,
            Dictionary<int, int> danhSachDichVu)
        {
            // 1. Tạo bảng danh sách ghế
            DataTable dtGhe = new DataTable();

            dtGhe.Columns.Add("MaGhe", typeof(int));

            foreach (int maGhe in danhSachGhe)
            {
                dtGhe.Rows.Add(maGhe);
            }

            // 2. Tạo bảng danh sách dịch vụ
            DataTable dtDichVu = new DataTable();

            dtDichVu.Columns.Add("MaDichVu", typeof(int));
            dtDichVu.Columns.Add("SoLuong", typeof(int));

            foreach (var dv in danhSachDichVu)
            {
                dtDichVu.Rows.Add(dv.Key, dv.Value);
            }

            // 3. Gọi Stored Procedure
            string query = @"EXEC dbo.usp_ThanhToanDatVe
                @MaLichChieu,
                @MaKH,
                @PhuongThucThanhToan,
                @DanhSachGhe,
                @DanhSachDichVu";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaLichChieu", SqlDbType.Int)
                {
                    Value = maLichChieu
                },

                new SqlParameter("@MaKH", SqlDbType.Int)
                {
                    Value = (object)maKH ?? DBNull.Value
                },

                new SqlParameter(
                    "@PhuongThucThanhToan",
                    SqlDbType.NVarChar, 50)
                {
                    Value = phuongThucThanhToan
                },

                new SqlParameter(
                    "@DanhSachGhe", SqlDbType.Structured)
                {
                    TypeName = "dbo.DanhSachGheDat",
                    Value = dtGhe
                },

                new SqlParameter(
                    "@DanhSachDichVu", SqlDbType.Structured)
                {
                    TypeName = "dbo.DanhSachDichVuDat",
                    Value = dtDichVu
                }
            };

            // 4. Nhận kết quả thanh toán
            DataTable dt = DataProvider.Instance
                .ExecuteQuery(query, parameters);

            if (dt.Rows.Count != 1)
            {
                throw new InvalidOperationException(
                    "Không nhận được kết quả thanh toán hợp lệ!");
            }

            DataRow row = dt.Rows[0];

            return new ThanhToanDTO
            {
                MaHoaDon = Convert.ToInt32(row["MaHoaDon"]),
                TienVe = Convert.ToDecimal(row["TienVe"]),
                TienDichVu = Convert.ToDecimal(row["TienDichVu"]),
                TongTien = Convert.ToDecimal(row["TongTien"]),
                DiemCong = Convert.ToInt32(row["DiemCong"])
            };
        }
    }
}
