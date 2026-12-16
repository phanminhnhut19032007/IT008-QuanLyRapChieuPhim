using Cinema.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.DAL
{
    public class ShowtimeDAL
    {
        public List<Showtime> GetShowtimesByMovie(string maPhim)
        {
            List<Showtime> list = new List<Showtime>();

            if (!int.TryParse(maPhim, out int id) || id <= 0)
                return list;

            string query = @"
                SELECT lc.MaLichChieu,
                       lc.MaPhim,
                       p.TenPhim,
                       lc.MaPhong,
                       pc.TenPhong,
                       lc.ThoiGianBatDau,
                       lc.ThoiGianKetThuc,
                       lc.GiaVeCoBan
                FROM dbo.LichChieu lc
                JOIN dbo.Phim p
                    ON lc.MaPhim = p.MaPhim
                JOIN dbo.PhongChieu pc
                    ON lc.MaPhong = pc.MaPhong
                WHERE lc.MaPhim = @MaPhim
                    AND lc.TrangThai = N'Sắp chiếu'
                    AND lc.ThoiGianBatDau > GETDATE()
                    AND pc.TrangThai = N'Hoạt động'
                ORDER BY lc.ThoiGianBatDau";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", SqlDbType.Int)
                {
                    Value = id
                }
            };

            DataTable dt = DataProvider.Instance
                .ExecuteQuery(query, parameters);

            foreach (DataRow r in dt.Rows)
            {
                DateTime batDau = Convert.ToDateTime(
                    r["ThoiGianBatDau"]);

                DateTime ketThuc = Convert.ToDateTime(
                    r["ThoiGianKetThuc"]);

                list.Add(new Showtime
                {
                    MaSuat = r["MaLichChieu"].ToString(),
                    MaPhim = r["MaPhim"].ToString(),
                    TenPhim = r["TenPhim"].ToString(),
                    MaPhong = r["MaPhong"].ToString(),
                    TenPhong = r["TenPhong"].ToString(),
                    NgayChieu = batDau.Date,
                    GioBatDau = batDau.TimeOfDay,
                    GioKetThuc = ketThuc.TimeOfDay,
                    GiaVe = Convert.ToDecimal(r["GiaVeCoBan"])
                });
            }

            return list;
        }
    }
}