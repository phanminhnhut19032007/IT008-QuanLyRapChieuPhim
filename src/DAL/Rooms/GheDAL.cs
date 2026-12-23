using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class GheDAL(SqlCinemaDatabase database)
{
    // Lấy toàn bộ sơ đồ phòng của suất đã chọn. LEFT JOIN giữ cả ghế chưa bán và chỉ đối chiếu vé của đúng suất này.
    // Giá mỗi chỗ gồm giá cơ bản của suất và phụ thu riêng của ghế.
    public List<CinemaSeatDTO> GetForShowtime(int showtimeId) => database.Read("""
        SELECT g.MaGhe, g.TenGhe, g.LoaiGhe, g.PhuThu, g.ViTriDoi, g.BiKhoa, g.BoTrong, g.LoiDiSauCot,
               l.GiaVeCoBan + g.PhuThu, v.MaVe
        FROM dbo.LichChieu l JOIN dbo.vw_SoDoGhe g ON g.MaPhong = l.MaPhong
        LEFT JOIN dbo.Ve v ON v.MaLichChieu = l.MaLichChieu AND v.MaGhe = g.MaGhe
        WHERE l.MaLichChieu = @MaLichChieu;
        """, reader =>
        {
            var seat = PhongChieuDAL.ReadSeat(reader);
            seat.Price = reader.GetDecimal(8);
            // Có mã vé ở kết quả nối nghĩa là ghế này đã bán cho suất đang xem.
            seat.Sold = !reader.IsDBNull(9);
            return seat;
        }, Int("@MaLichChieu", showtimeId));
}
