using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class VeDienTuDAL(SqlCinemaDatabase database)
{
    public List<CinemaInvoiceDTO> GetHistory(int customerId)
    {
        using var connection = database.Open();
        using var command = Command(connection, $"""
            SELECT hd.MaHoaDon, hd.NgayLap, hd.PhuongThucThanhToan, hd.TienVe, hd.TienDichVu,
                   hd.GiamGia, hd.TongTien, v.MaVe, COALESCE(v.TenPhimLucDat, ph.TenPhim), ph.Poster,
                   COALESCE(v.TenPhongLucDat, p.TenPhong),
                   lc.ThoiGianBatDau, {LichChieuDAL.ShowtimeStatusSql} AS TrangThai, g.TenGhe,
                   hd.TrangThaiThanhToan, hd.DiemDaDung, hd.DiemDaCong
            FROM dbo.HoaDon hd
            LEFT JOIN dbo.Ve v ON v.MaHoaDon = hd.MaHoaDon
            LEFT JOIN dbo.LichChieu lc ON lc.MaLichChieu = v.MaLichChieu
            LEFT JOIN dbo.Phim ph ON ph.MaPhim = lc.MaPhim
            LEFT JOIN dbo.PhongChieu p ON p.MaPhong = lc.MaPhong
            LEFT JOIN dbo.Ghe g ON g.MaGhe = v.MaGhe
            WHERE hd.MaKH = @MaKH
            ORDER BY hd.NgayLap DESC, hd.MaHoaDon DESC, v.MaVe;
            """, Int("@MaKH", customerId));
        using var reader = command.ExecuteReader();
        List<CinemaInvoiceDTO> history = [];
        while (reader.Read())
        {
            if (history.Count == 0 || history[^1].Id != reader.GetInt32(0))
                history.Add(MapInvoice(reader, 14));
            if (reader.IsDBNull(7)) continue;
            history[^1].Tickets.Add(new CinemaTicketDTO
            {
                Id = reader.GetInt32(7), Movie = reader.GetString(8),
                Poster = reader.IsDBNull(9) ? "" : reader.GetString(9), Room = reader.GetString(10),
                Start = reader.GetDateTime(11), ShowtimeStatus = reader.GetString(12), Seat = reader.GetString(13)
            });
        }
        return history;
    }

    // Chỉ xuất vé cho hóa đơn đã thanh toán của đúng khách. Tách phần chung, vé và món thành ba tập kết quả
    // để tránh lặp dữ liệu khi một đơn có nhiều ghế và nhiều món.
    public CinemaInvoiceDTO? Get(int invoiceId, int customerId)
    {
        using var connection = database.Open();
        // Ưu tiên tên phim, phòng, loại ghế và tên món lúc đặt. COALESCE dùng thông tin hiện tại nếu đơn cũ thiếu các giá trị này.
        using var command = Command(connection, $"""
            SELECT MaHoaDon, NgayLap, PhuongThucThanhToan, TienVe, TienDichVu, GiamGia, TongTien,
                   TrangThaiThanhToan, DiemDaDung, DiemDaCong
            FROM dbo.HoaDon
            WHERE MaHoaDon = @MaHoaDon AND MaKH = @MaKH AND TrangThaiThanhToan = N'Đã thanh toán';

            SELECT v.MaVe, COALESCE(v.TenPhimLucDat, ph.TenPhim), COALESCE(v.TenPhongLucDat, p.TenPhong),
                   lc.ThoiGianBatDau, {LichChieuDAL.ShowtimeStatusSql} AS TrangThai, g.TenGhe, v.GiaVe,
                   COALESCE(v.LoaiGheLucDat, g.LoaiGhe), ph.Poster,
                   DATEDIFF(MINUTE, lc.ThoiGianBatDau, lc.ThoiGianKetThuc),
                   (SELECT STRING_AGG(CAST(t.TenTheLoai AS nvarchar(max)), N', ')
                    FROM dbo.Phim_TheLoai pt JOIN dbo.TheLoai t ON pt.MaTheLoai = t.MaTheLoai
                    WHERE pt.MaPhim = ph.MaPhim)
            FROM dbo.Ve AS v
            JOIN dbo.HoaDon AS hd ON hd.MaHoaDon = v.MaHoaDon
            JOIN dbo.LichChieu AS lc ON lc.MaLichChieu = v.MaLichChieu
            JOIN dbo.Phim AS ph ON ph.MaPhim = lc.MaPhim
            JOIN dbo.PhongChieu AS p ON p.MaPhong = lc.MaPhong
            JOIN dbo.Ghe AS g ON g.MaGhe = v.MaGhe
            WHERE hd.MaHoaDon = @MaHoaDon AND hd.MaKH = @MaKH
              AND hd.TrangThaiThanhToan = N'Đã thanh toán'
            ORDER BY v.MaVe;

            SELECT COALESCE(ct.TenDichVuLucDat, dv.TenDichVu), ct.SoLuong, ct.DonGiaBan,
                   CAST(ct.ThanhTien AS DECIMAL(18,2))
            FROM dbo.ChiTietDichVu AS ct
            JOIN dbo.DichVu AS dv ON dv.MaDichVu = ct.MaDichVu
            JOIN dbo.HoaDon AS hd ON hd.MaHoaDon = ct.MaHoaDon
            WHERE hd.MaHoaDon = @MaHoaDon AND hd.MaKH = @MaKH
              AND hd.TrangThaiThanhToan = N'Đã thanh toán'
            ORDER BY ct.MaDichVu;
            """, Int("@MaHoaDon", invoiceId), Int("@MaKH", customerId));

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        var invoice = MapInvoice(reader, 7);
        reader.NextResult();
        while (reader.Read())
            invoice.Tickets.Add(new CinemaTicketDTO
            {
                Id = reader.GetInt32(0), Movie = reader.GetString(1), Room = reader.GetString(2),
                Start = reader.GetDateTime(3), ShowtimeStatus = reader.GetString(4),
                Seat = reader.GetString(5), Price = reader.GetDecimal(6), SeatType = reader.GetString(7),
                Poster = reader.IsDBNull(8) ? "" : reader.GetString(8), DurationMinutes = reader.GetInt32(9),
                Genre = reader.IsDBNull(10) ? "" : reader.GetString(10)
            });
        // Đọc giá bán đã ghi trong chi tiết hóa đơn để việc đổi giá món sau này không làm thay đổi số tiền trên vé.
        reader.NextResult();
        while (reader.Read())
            invoice.Services.Add(new CinemaServiceLineDTO
            {
                Name = reader.GetString(0), Quantity = reader.GetInt32(1),
                UnitPrice = reader.GetDecimal(2), LineTotal = reader.GetDecimal(3)
            });

        return invoice;
    }

    // Tham số status là vị trí cột trạng thái trong từng truy vấn. Hai cột kế tiếp lần lượt chứa điểm đã dùng và điểm đã cộng.
    private static CinemaInvoiceDTO MapInvoice(System.Data.Common.DbDataReader r, int status) => new()
    {
        Id = r.GetInt32(0), CreatedAt = r.GetDateTime(1),
        PaymentMethod = r.IsDBNull(2) ? "" : r.GetString(2),
        SeatTotal = r.GetDecimal(3), ServiceTotal = r.GetDecimal(4),
        Discount = r.GetDecimal(5), Total = r.GetDecimal(6), PaymentStatus = r.GetString(status),
        PointsUsed = r.GetInt32(status + 1), PointsEarned = r.IsDBNull(status + 2) ? null : r.GetInt32(status + 2)
    };
}
