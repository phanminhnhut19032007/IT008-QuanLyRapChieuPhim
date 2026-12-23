using System.Data;
using Cinema.DTO.SqlServer;
using Microsoft.Data.SqlClient;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class ThanhToanDAL(SqlCinemaDatabase database)
{
    public int GetBalance(int customerId) => database.Read(
        "SELECT DiemTichLuy FROM dbo.KhachHang WHERE MaKH = @MaKH;",
        r => r.GetInt32(0), Int("@MaKH", customerId)).Single();

    public int? Pay(int customerId, CinemaOrderDTO order)
    {
        using var seats = new DataTable();
        seats.Columns.Add("MaGhe", typeof(int));
        foreach (var seat in order.Seats)
            seats.Rows.Add(seat.Id);

        using var services = new DataTable();
        services.Columns.Add("MaDichVu", typeof(int));
        services.Columns.Add("SoLuong", typeof(int));
        foreach (var service in order.Services)
            services.Rows.Add(service.Id, service.Quantity);

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();

        // Khóa dữ liệu dùng để đối chiếu báo giá trước khi gọi thủ tục của nhóm.
        using var showtime = Command(connection, """
            SELECT lc.MaPhim, lc.MaPhong, lc.ThoiGianBatDau, lc.GiaVeCoBan
            FROM dbo.LichChieu AS lc WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.Phim AS ph WITH (HOLDLOCK) ON ph.MaPhim = lc.MaPhim
            WHERE lc.MaLichChieu = @MaLichChieu AND lc.ThoiGianBatDau >= ph.NgayKhoiChieu;
            """, Int("@MaLichChieu", order.Showtime.Id));
        showtime.Transaction = transaction;
        using (var reader = showtime.ExecuteReader())
        {
            if (!reader.Read() || reader.GetInt32(0) != order.Showtime.MovieId
                || reader.GetInt32(1) != order.Showtime.RoomId || reader.GetDateTime(2) != order.Showtime.Start
                || reader.GetDecimal(3) != order.Showtime.BasePrice)
                return null;
        }

        using var seatPrices = Command(connection, """
            SELECT g.MaGhe, g.PhuThu, g.ViTriDoi, g.TenGhe, g.LoaiGhe
            FROM dbo.Ghe AS g WITH (HOLDLOCK)
            JOIN @DanhSachGhe AS s ON s.MaGhe = g.MaGhe
            WHERE g.MaPhong = @MaPhong AND g.BiKhoa = 0 AND g.BoTrong = 0;
            """, Int("@MaPhong", order.Showtime.RoomId), SeatParameter(seats));
        seatPrices.Transaction = transaction;
        var expectedSeats = order.Seats.ToDictionary(s => s.Id);
        using (var reader = seatPrices.ExecuteReader())
        {
            while (reader.Read())
                if (!expectedSeats.Remove(reader.GetInt32(0), out var seat)
                    || seat.Side != (PairSide)reader.GetByte(2) || seat.Name != reader.GetString(3)
                    || (seat.Side == PairSide.None && seat.Type != reader.GetString(4))
                    || seat.Price != order.Showtime.BasePrice + reader.GetDecimal(1))
                    return null;
        }
        if (expectedSeats.Count != 0)
            return null;

        using var servicePrices = Command(connection, """
            SELECT dv.MaDichVu, dv.DonGia
            FROM dbo.DichVu AS dv WITH (HOLDLOCK)
            JOIN @DanhSachDichVu AS ds ON ds.MaDichVu = dv.MaDichVu
            WHERE dv.TrangThai = 1;
            """, ServiceParameter(services));
        servicePrices.Transaction = transaction;
        var expectedServices = order.Services.ToDictionary(s => s.Id, s => s.UnitPrice);
        using (var reader = servicePrices.ExecuteReader())
        {
            while (reader.Read())
                if (!expectedServices.Remove(reader.GetInt32(0), out decimal price) || price != reader.GetDecimal(1))
                    return null;
        }
        if (expectedServices.Count != 0)
            return null;

        using var payment = Command(connection, "dbo.usp_ThanhToanDatVe",
            Int("@MaLichChieu", order.Showtime.Id), Int("@MaKH", customerId),
            Text("@PhuongThucThanhToan", 50, "Tiền mặt"), SeatParameter(seats), ServiceParameter(services),
            Int("@DiemDaDung", order.PointsUsed));
        payment.CommandType = CommandType.StoredProcedure;
        payment.Transaction = transaction;
        int invoiceId;
        using (var reader = payment.ExecuteReader())
        {
            if (!reader.Read() || reader.GetDecimal(3) != order.Total || reader.GetInt32(4) != order.PointsEarned)
                throw new InvalidOperationException("Tổng tiền lưu khác với tổng tiền đã xác nhận.");

            invoiceId = reader.GetInt32(0);
        }

        try
        {
            transaction.Commit();
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            throw new InvalidOperationException(
                $"Chưa xác định kết quả thanh toán. Kiểm tra mã hóa đơn {invoiceId} trong mục Vé của tôi trước khi thử lại.", ex);
        }

        return invoiceId;
    }

    private static SqlParameter SeatParameter(DataTable seats) =>
        new("@DanhSachGhe", SqlDbType.Structured) { TypeName = "dbo.DanhSachGheDat", Value = seats };

    private static SqlParameter ServiceParameter(DataTable services) =>
        new("@DanhSachDichVu", SqlDbType.Structured) { TypeName = "dbo.DanhSachDichVuDat", Value = services };
}
