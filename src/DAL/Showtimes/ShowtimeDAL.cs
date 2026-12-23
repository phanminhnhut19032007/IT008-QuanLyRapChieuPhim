using Cinema.Model;
using System;
using System.Collections.Generic;

namespace QuanLyRapChieuPhim.DAL
{
    public class ShowtimeDAL
    {
        public Task<List<Showtime>> GetHomeShowtimesAsync(CancellationToken cancellation)
        {
            const string query = @"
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
                WHERE p.TrangThai = N'Đang chiếu'
                    AND lc.TrangThai = N'Sắp chiếu'
                    AND lc.ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE())
                    AND lc.ThoiGianBatDau >= p.NgayKhoiChieu
                    AND pc.TrangThai = N'Hoạt động'
                ORDER BY lc.MaPhim, lc.ThoiGianBatDau, lc.MaLichChieu";

            return DataProvider.Instance.ReadAsync(query, r =>
            {
                DateTime batDau = Convert.ToDateTime(
                    r["ThoiGianBatDau"]);

                DateTime ketThuc = Convert.ToDateTime(
                    r["ThoiGianKetThuc"]);

                return new Showtime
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
                };
            }, cancellation);
        }
    }
}
