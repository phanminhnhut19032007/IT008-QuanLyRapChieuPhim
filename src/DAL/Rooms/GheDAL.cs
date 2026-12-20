using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class GheDAL(SqlCinemaDatabase database)
{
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
            seat.Sold = !reader.IsDBNull(9);
            return seat;
        }, Int("@MaLichChieu", showtimeId));
}
