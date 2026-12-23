using System.Data;
using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class LichChieuDAL(SqlCinemaDatabase database)
{
    // Lịch chiếu và vé cùng tính trạng thái theo giờ Việt Nam của máy chủ SQL.
    internal const string ShowtimeStatusSql = """
        CASE
            WHEN lc.TrangThai <> N'Sắp chiếu' THEN lc.TrangThai
            WHEN lc.ThoiGianKetThuc <= DATEADD(HOUR, 7, GETUTCDATE()) THEN N'Đã kết thúc'
            WHEN lc.ThoiGianBatDau <= DATEADD(HOUR, 7, GETUTCDATE()) THEN N'Đang chiếu'
            ELSE N'Sắp chiếu'
        END
        """;

    private const string ShowtimeSelect = $"""
        SELECT lc.MaLichChieu, lc.MaPhim, ph.TenPhim, lc.MaPhong, p.TenPhong,
               lc.ThoiGianBatDau, lc.ThoiGianKetThuc, lc.GiaVeCoBan,
               {ShowtimeStatusSql} AS TrangThai,
               (SELECT COUNT(*) FROM dbo.Ve AS v WHERE v.MaLichChieu = lc.MaLichChieu),
               ph.Poster, DATEDIFF(MINUTE, lc.ThoiGianBatDau, lc.ThoiGianKetThuc),
               (SELECT STRING_AGG(CAST(t.TenTheLoai AS nvarchar(max)), N', ')
                FROM dbo.Phim_TheLoai pt JOIN dbo.TheLoai t ON pt.MaTheLoai = t.MaTheLoai
                WHERE pt.MaPhim = ph.MaPhim)
        FROM dbo.LichChieu AS lc
        JOIN dbo.Phim AS ph ON ph.MaPhim = lc.MaPhim
        JOIN dbo.PhongChieu AS p ON p.MaPhong = lc.MaPhong
        """;

    private static CinemaShowtimeDTO Map(System.Data.Common.DbDataReader r) => new()
    {
        Id = r.GetInt32(0), MovieId = r.GetInt32(1), Movie = r.GetString(2),
        RoomId = r.GetInt32(3), Room = r.GetString(4), Start = r.GetDateTime(5),
        End = r.GetDateTime(6), BasePrice = r.GetDecimal(7), Status = r.GetString(8),
        SoldSeats = r.GetInt32(9), Poster = r.IsDBNull(10) ? "" : r.GetString(10),
        DurationMinutes = r.GetInt32(11), Genre = r.IsDBNull(12) ? "" : r.GetString(12)
    };

    public DateTime ServerNow() => database.Read("SELECT DATEADD(HOUR, 7, GETUTCDATE());", r => r.GetDateTime(0)).Single();

    public List<CinemaMovieDTO> GetMovies() => database.Read("""
        SELECT MaPhim, TenPhim, ThoiLuong, NgayKhoiChieu FROM dbo.Phim
        WHERE TrangThai IN (N'Đang chiếu', N'Sắp chiếu') ORDER BY TenPhim, MaPhim;
        """, r => new CinemaMovieDTO
        {
            Id = r.GetInt32(0), Name = r.GetString(1), DurationMinutes = r.GetInt32(2),
            ReleaseDate = r.GetDateTime(3)
        });

    public List<CinemaShowtimeDTO> GetAll() =>
        database.Read(ShowtimeSelect + " ORDER BY lc.ThoiGianBatDau, lc.MaLichChieu;", Map);

    public List<CinemaShowtimeDTO> GetForDay(DateTime start, DateTime end, bool customersOnly) =>
        database.Read(ShowtimeSelect + """

            WHERE lc.ThoiGianBatDau >= @Tu AND lc.ThoiGianBatDau < @Den
              AND (@ChiSuatMo = 0 OR
                  (lc.TrangThai = N'Sắp chiếu' AND lc.ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE())
                   AND lc.ThoiGianBatDau >= ph.NgayKhoiChieu
                   AND p.TrangThai = N'Hoạt động'))
            ORDER BY lc.ThoiGianBatDau, lc.MaLichChieu;
            """, Map, Date("@Tu", start), Date("@Den", end), Int("@ChiSuatMo", customersOnly ? 1 : 0));

    public CinemaShowtimeDTO? GetBookable(int id) => database.Read(ShowtimeSelect + """

        WHERE lc.MaLichChieu = @MaLichChieu AND lc.TrangThai = N'Sắp chiếu'
          AND lc.ThoiGianBatDau >= ph.NgayKhoiChieu
          AND lc.ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE()) AND p.TrangThai = N'Hoạt động';
        """, Map, Int("@MaLichChieu", id)).SingleOrDefault();

    public bool HasConflict(CinemaShowtimeDTO showtime)
    {
        using var connection = database.Open();
        using var command = Command(connection, "dbo.usp_KiemTraTrungLichChieu",
            Int("@MaPhong", showtime.RoomId), Date("@ThoiGianBatDau", showtime.Start),
            Date("@ThoiGianKetThuc", showtime.End),
            Int("@MaLichChieu", showtime.Id == 0 ? null : showtime.Id));
        command.CommandType = CommandType.StoredProcedure;
        return command.ExecuteScalar() is true;
    }

    public bool Save(CinemaShowtimeDTO showtime, int movieDuration)
    {
        // Trigger kiểm tra trùng lịch trong cùng giao dịch ghi.
        const string eligibility = """
            @BatDau > DATEADD(HOUR, 7, GETUTCDATE())
            AND EXISTS (SELECT 1 FROM dbo.Phim WITH (HOLDLOCK)
                WHERE MaPhim = @MaPhim AND TrangThai IN (N'Đang chiếu', N'Sắp chiếu')
                  AND ThoiLuong = @ThoiLuong
                  AND NgayKhoiChieu <= CONVERT(date, @BatDau))
            AND EXISTS (SELECT 1 FROM dbo.PhongChieu WITH (HOLDLOCK)
                WHERE MaPhong = @MaPhong AND TrangThai = N'Hoạt động')
            AND EXISTS (SELECT 1 FROM dbo.Ghe WITH (HOLDLOCK) WHERE MaPhong = @MaPhong AND BoTrong = 0 AND BiKhoa = 0)
            """;

        return database.Execute((showtime.Id == 0 ? """
            INSERT INTO dbo.LichChieu
                (MaPhim, MaPhong, ThoiGianBatDau, ThoiGianKetThuc, GiaVeCoBan)
            SELECT @MaPhim, @MaPhong, @BatDau, @KetThuc, @Gia
            WHERE
            """ : """
            UPDATE dbo.LichChieu SET MaPhim = @MaPhim, MaPhong = @MaPhong,
                ThoiGianBatDau = @BatDau, ThoiGianKetThuc = @KetThuc, GiaVeCoBan = @Gia
            WHERE MaLichChieu = @MaLichChieu AND TrangThai = N'Sắp chiếu'
              AND ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE())
              AND NOT EXISTS (SELECT 1 FROM dbo.Ve WITH (UPDLOCK, HOLDLOCK)
                  WHERE MaLichChieu = @MaLichChieu)
              AND
            """) + "\n" + eligibility,
            Int("@MaLichChieu", showtime.Id), Int("@MaPhim", showtime.MovieId),
            Int("@MaPhong", showtime.RoomId), Date("@BatDau", showtime.Start),
            Date("@KetThuc", showtime.End), Money("@Gia", showtime.BasePrice),
            Int("@ThoiLuong", movieDuration)) == 1;
    }

    public bool Cancel(int id) => database.Execute("""
        UPDATE dbo.LichChieu SET TrangThai = N'Đã hủy'
        WHERE MaLichChieu = @MaLichChieu AND TrangThai = N'Sắp chiếu'
          AND ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE())
          AND NOT EXISTS (SELECT 1 FROM dbo.Ve WITH (UPDLOCK, HOLDLOCK)
              WHERE MaLichChieu = @MaLichChieu);
        """, Int("@MaLichChieu", id)) == 1;
}
