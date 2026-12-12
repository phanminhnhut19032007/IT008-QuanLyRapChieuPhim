using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class VeDienTuDAL(SqlCinemaDatabase database)
{
    public List<CinemaInvoiceDTO> GetHistory(int customerId) => database.Read("""
        SELECT MaHoaDon, NgayLap, PhuongThucThanhToan, TienVe, TienDichVu, GiamGia, TongTien
        FROM dbo.HoaDon
        WHERE MaKH = @MaKH AND TrangThaiThanhToan = N'Đã thanh toán'
        ORDER BY NgayLap DESC, MaHoaDon DESC;
        """, MapInvoice, Int("@MaKH", customerId));

    public CinemaInvoiceDTO? Get(int invoiceId, int customerId)
    {
        using var connection = database.Open();
        using var command = Command(connection, """
            SELECT MaHoaDon, NgayLap, PhuongThucThanhToan, TienVe, TienDichVu, GiamGia, TongTien
            FROM dbo.HoaDon
            WHERE MaHoaDon = @MaHoaDon AND MaKH = @MaKH AND TrangThaiThanhToan = N'Đã thanh toán';

            SELECT v.MaVe, ph.TenPhim, p.TenPhong, lc.ThoiGianBatDau, lc.TrangThai, g.TenGhe, v.GiaVe
            FROM dbo.Ve AS v
            JOIN dbo.HoaDon AS hd ON hd.MaHoaDon = v.MaHoaDon
            JOIN dbo.LichChieu AS lc ON lc.MaLichChieu = v.MaLichChieu
            JOIN dbo.Phim AS ph ON ph.MaPhim = lc.MaPhim
            JOIN dbo.PhongChieu AS p ON p.MaPhong = lc.MaPhong
            JOIN dbo.Ghe AS g ON g.MaGhe = v.MaGhe
            WHERE hd.MaHoaDon = @MaHoaDon AND hd.MaKH = @MaKH
              AND hd.TrangThaiThanhToan = N'Đã thanh toán'
            ORDER BY v.MaVe;

            SELECT dv.TenDichVu, ct.SoLuong, ct.DonGiaBan,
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

        var invoice = MapInvoice(reader);
        reader.NextResult();
        while (reader.Read())
            invoice.Tickets.Add(new CinemaTicketDTO
            {
                Id = reader.GetInt32(0), Movie = reader.GetString(1), Room = reader.GetString(2),
                Start = reader.GetDateTime(3), ShowtimeStatus = reader.GetString(4),
                Seat = reader.GetString(5), Price = reader.GetDecimal(6)
            });
        reader.NextResult();
        while (reader.Read())
            invoice.Services.Add(new CinemaServiceLineDTO
            {
                Name = reader.GetString(0), Quantity = reader.GetInt32(1),
                UnitPrice = reader.GetDecimal(2), LineTotal = reader.GetDecimal(3)
            });

        return invoice;
    }

    private static CinemaInvoiceDTO MapInvoice(System.Data.Common.DbDataReader r) => new()
    {
        Id = r.GetInt32(0), CreatedAt = r.GetDateTime(1),
        PaymentMethod = r.IsDBNull(2) ? "" : r.GetString(2),
        SeatTotal = r.GetDecimal(3), ServiceTotal = r.GetDecimal(4),
        Discount = r.GetDecimal(5), Total = r.GetDecimal(6)
    };
}
