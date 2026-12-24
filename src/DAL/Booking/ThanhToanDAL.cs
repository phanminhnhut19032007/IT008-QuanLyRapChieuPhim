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
        // Hai bảng truyền vào SQL theo đúng thứ tự cột của kiểu bảng khai báo trong database.
        // Chỉ gửi mã ghế, mã món và số lượng để thủ tục tự lấy giá đang bán.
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
        // Đối chiếu và ghi đơn trong cùng giao dịch. Khi trả về null trước Commit, using giải phóng giao dịch và các thay đổi được hoàn tác.
        using var transaction = connection.BeginTransaction();

        // Khóa dữ liệu dùng để đối chiếu báo giá trước khi gọi thủ tục của nhóm.
        using var showtime = Command(connection, """
            SELECT lc.MaPhim, lc.MaPhong, lc.ThoiGianBatDau, lc.GiaVeCoBan,
                   lc.ThoiGianKetThuc, ph.TenPhim, p.TenPhong
            FROM dbo.LichChieu AS lc WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.Phim AS ph WITH (HOLDLOCK) ON ph.MaPhim = lc.MaPhim
            JOIN dbo.PhongChieu AS p WITH (HOLDLOCK) ON p.MaPhong = lc.MaPhong
            WHERE lc.MaLichChieu = @MaLichChieu AND lc.ThoiGianBatDau >= ph.NgayKhoiChieu;
            """, Int("@MaLichChieu", order.Showtime.Id));
        showtime.Transaction = transaction;
        using (var reader = showtime.ExecuteReader())
        {
            // Đối chiếu cả tên, phòng, thời gian và giá vì cùng một mã suất vẫn có thể đã được admin chỉnh sửa.
            if (!reader.Read() || reader.GetInt32(0) != order.Showtime.MovieId
                || reader.GetInt32(1) != order.Showtime.RoomId || reader.GetDateTime(2) != order.Showtime.Start
                || reader.GetDecimal(3) != order.Showtime.BasePrice || reader.GetDateTime(4) != order.Showtime.End
                || reader.GetString(5) != order.Showtime.Movie || reader.GetString(6) != order.Showtime.Room)
                return null;
        }

        using var seatPrices = Command(connection, """
            SELECT g.MaGhe, g.PhuThu, g.ViTriDoi, g.TenGhe, g.LoaiGhe
            FROM dbo.Ghe AS g WITH (HOLDLOCK)
            JOIN @DanhSachGhe AS s ON s.MaGhe = g.MaGhe
            WHERE g.MaPhong = @MaPhong AND g.BiKhoa = 0 AND g.BoTrong = 0;
            """, Int("@MaPhong", order.Showtime.RoomId), SeatParameter(seats));
        seatPrices.Transaction = transaction;
        // Gỡ từng mã ghế khớp khỏi danh sách cần kiểm tra. Mã còn sót là ghế không còn thỏa truy vấn, chẳng hạn vừa bị khóa.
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

        // Chỉ đọc món còn bán và giữ khóa đến cuối giao dịch. Món bị ngừng bán, đổi tên hoặc đổi giá đều cần khách xác nhận lại.
        using var serviceDetails = Command(connection, """
            SELECT dv.MaDichVu, dv.DonGia, dv.TenDichVu
            FROM dbo.DichVu AS dv WITH (HOLDLOCK)
            JOIN @DanhSachDichVu AS ds ON ds.MaDichVu = dv.MaDichVu
            WHERE dv.TrangThai = 1;
            """, ServiceParameter(services));
        serviceDetails.Transaction = transaction;
        var expectedServices = order.Services.ToDictionary(s => s.Id);
        using (var reader = serviceDetails.ExecuteReader())
        {
            while (reader.Read())
                if (!expectedServices.Remove(reader.GetInt32(0), out var service)
                    || service.UnitPrice != reader.GetDecimal(1) || service.Name != reader.GetString(2))
                    return null;
        }
        if (expectedServices.Count != 0)
            return null;

        // Thủ tục kiểm tra ghế đã bán, điểm hiện có và ghi các bảng liên quan trên chính kết nối đang giữ khóa.
        using var payment = Command(connection, "dbo.usp_ThanhToanDatVe",
            Int("@MaLichChieu", order.Showtime.Id), Int("@MaKH", customerId),
            Text("@PhuongThucThanhToan", 50, "Tiền mặt"), SeatParameter(seats), ServiceParameter(services),
            Int("@DiemDaDung", order.PointsUsed));
        payment.CommandType = CommandType.StoredProcedure;
        payment.Transaction = transaction;
        int invoiceId;
        using (var reader = payment.ExecuteReader())
        {
            // Chỉ chốt khi tổng tiền và điểm SQL tính lại khớp với đơn. Nếu lệch, ném lỗi để hủy cả phần đã ghi trong thủ tục.
            if (!reader.Read() || reader.GetDecimal(3) != order.Total || reader.GetInt32(4) != order.PointsEarned)
                throw new InvalidOperationException("Tổng tiền lưu khác với tổng tiền đã xác nhận.");

            invoiceId = reader.GetInt32(0);
        }

        try
        {
            transaction.Commit();
        }
        // Nếu mất kết nối lúc Commit, máy khách có thể chưa nhận phản hồi dù đơn đã lưu. Tra mã hóa đơn trước khi thử lại.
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
