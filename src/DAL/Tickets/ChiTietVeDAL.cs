using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class ChiTietVeDAL
    {
        Provider p = new Provider();
        public DataTable LayDanhSachChiTietVe(int maKH)
        {
            try
            {
                const string query = @"
                    SELECT
                        v.MaVe,
                        g.TenGhe AS SoGhe,
                        COALESCE(v.TenPhimLucDat, p.TenPhim) AS TenPhim,
                        hd.NgayLap AS NgayMuaVe,
                        lc.ThoiGianBatDau AS ThoiGianChieu,
                        v.GiaVe,
                        hd.TrangThaiThanhToan AS TrangThai
                    FROM dbo.Ve AS v
                    INNER JOIN dbo.Ghe AS g ON g.MaGhe = v.MaGhe
                    INNER JOIN dbo.LichChieu AS lc ON lc.MaLichChieu = v.MaLichChieu
                    INNER JOIN dbo.Phim AS p ON p.MaPhim = lc.MaPhim
                    INNER JOIN dbo.HoaDon AS hd ON hd.MaHoaDon = v.MaHoaDon
                    WHERE hd.MaKH = @MaKH
                    ORDER BY hd.NgayLap DESC, v.MaVe DESC;";

                return p.Select(
                    CommandType.Text,
                    query,
                    new SqlParameter("@MaKH", SqlDbType.Int) { Value = maKH });
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách chi tiết vé: " + ex.Message);
            }
        }
    }
}
