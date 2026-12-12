
using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.DAL
{
    public class GheDAL
    {
        private static GheDAL instance;

        public static GheDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new GheDAL();

                return instance;
            }
            private set { instance = value; }
        }

        private GheDAL() { }

        // Lấy danh sách ghế theo suất chiếu
        public List<GheDTO> LayDanhSachGheTheoSuatChieu(
            int maLichChieu)
        {
            string query = @"EXEC dbo.usp_LayDanhSachGheTheoSuatChieu
                             @MaLichChieu";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaLichChieu", SqlDbType.Int)
                {
                    Value = maLichChieu
                }
            };

            DataTable dt = DataProvider.Instance
                .ExecuteQuery(query, parameters);

            List<GheDTO> danhSachGhe = new List<GheDTO>();

            foreach (DataRow row in dt.Rows)
            {
                GheDTO ghe = new GheDTO
                {
                    MaGhe = Convert.ToInt32(row["MaGhe"]),
                    TenGhe = row["TenGhe"].ToString(),
                    LoaiGhe = row["LoaiGhe"].ToString(),
                    PhuThu = Convert.ToDecimal(row["PhuThu"]),
                    GiaVeCoBan = Convert.ToDecimal(row["GiaVeCoBan"]),
                    GiaVe = Convert.ToDecimal(row["GiaVe"]),
                    DaDat = Convert.ToBoolean(row["DaDat"])
                };

                danhSachGhe.Add(ghe);
            }

            return danhSachGhe;
        }
    }
}
