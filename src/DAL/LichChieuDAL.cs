
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class LichChieuDAL
    {
        private static LichChieuDAL instance;

        public static LichChieuDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new LichChieuDAL();

                return instance;
            }
            private set { instance = value; }
        }

        private LichChieuDAL() { }

        // Kiểm tra trùng lịch chiếu
        public bool KiemTraTrungLichChieu(
            int maPhong,
            DateTime batDau,
            DateTime ketThuc,
            int? maLichChieu = null)
        {
            string query = @"EXEC dbo.usp_KiemTraTrungLichChieu
                @MaPhong,
                @ThoiGianBatDau,
                @ThoiGianKetThuc,
                @MaLichChieu";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhong", SqlDbType.Int)
                { Value = maPhong },

                new SqlParameter("@ThoiGianBatDau", SqlDbType.DateTime)
                { Value = batDau },

                new SqlParameter("@ThoiGianKetThuc", SqlDbType.DateTime)
                { Value = ketThuc },

                new SqlParameter("@MaLichChieu", SqlDbType.Int)
                { Value = (object)maLichChieu ?? DBNull.Value }
            };

            object result = DataProvider.Instance
                .ExecuteScalar(query, parameters);

            if (result == null || result == DBNull.Value)
                throw new InvalidOperationException(
                    "Không nhận được kết quả kiểm tra lịch chiếu!");

            return Convert.ToBoolean(result);
        }
    }
}
