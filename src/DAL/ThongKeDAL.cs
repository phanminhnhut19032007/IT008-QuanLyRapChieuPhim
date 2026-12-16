using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class ThongKeDAL
    {
        private readonly Provider provider = new Provider();

        public DataTable LayThongKeDoanhThu(DateTime tuNgay, DateTime denNgay, string kieuThongKe)
        {
            (string bieuThucNhomNgay, string bieuThucMocDau, string bieuThucMocCuoi, string buocThoiGian) = kieuThongKe switch
            {
                "Theo ngày" => (
                    "CONVERT(date, hd.NgayLap)",
                    "CONVERT(date, @TuNgay)",
                    "CONVERT(date, DATEADD(day, -1, @DenNgay))",
                    "DATEADD(day, 1, ThoiGian)"),
                "Theo tháng" => (
                    "DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1)",
                    "DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1)",
                    "DATEFROMPARTS(YEAR(DATEADD(day, -1, @DenNgay)), MONTH(DATEADD(day, -1, @DenNgay)), 1)",
                    "DATEADD(month, 1, ThoiGian)"),
                "Theo năm" => (
                    "DATEFROMPARTS(YEAR(hd.NgayLap), 1, 1)",
                    "DATEFROMPARTS(YEAR(@TuNgay), 1, 1)",
                    "DATEFROMPARTS(YEAR(DATEADD(day, -1, @DenNgay)), 1, 1)",
                    "DATEADD(year, 1, ThoiGian)"),
                _ => throw new ArgumentException("Kiểu thống kê không hợp lệ.", nameof(kieuThongKe))
            };

            string query = $@"
                ;WITH CacMocThoiGian AS
                (
                    SELECT {bieuThucMocDau} AS ThoiGian
                    UNION ALL
                    SELECT {buocThoiGian}
                    FROM CacMocThoiGian
                    WHERE ThoiGian < {bieuThucMocCuoi}
                ),
                HoaDonTheoNgay AS
                (
                    SELECT
                        hd.MaHoaDon,
                        hd.NgayLap,
                        hd.TongTien,
                        COUNT(v.MaVe) AS SoVeBan
                    FROM dbo.HoaDon AS hd
                    INNER JOIN dbo.Ve AS v ON v.MaHoaDon = hd.MaHoaDon
                    WHERE hd.TrangThaiThanhToan = N'Đã thanh toán'
                        AND hd.NgayLap >= @TuNgay
                        AND hd.NgayLap < @DenNgay
                    GROUP BY hd.MaHoaDon, hd.NgayLap, hd.TongTien
                ),
                DoanhThuTheoKy AS
                (
                    SELECT
                        {bieuThucNhomNgay} AS ThoiGian,
                        SUM(hd.SoVeBan) AS SoVeBan,
                        SUM(hd.TongTien) AS DoanhThu
                    FROM HoaDonTheoNgay AS hd
                    GROUP BY {bieuThucNhomNgay}
                )
                SELECT
                    m.ThoiGian,
                    ISNULL(dt.SoVeBan, 0) AS SoVeBan,
                    ISNULL(dt.DoanhThu, 0) AS DoanhThu
                FROM CacMocThoiGian AS m
                LEFT JOIN DoanhThuTheoKy AS dt ON dt.ThoiGian = m.ThoiGian
                ORDER BY m.ThoiGian
                OPTION (MAXRECURSION 0);";

            return provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@TuNgay", SqlDbType.DateTime2) { Value = tuNgay.Date },
                new SqlParameter("@DenNgay", SqlDbType.DateTime2) { Value = denNgay.Date.AddDays(1) });
        }
    }
}