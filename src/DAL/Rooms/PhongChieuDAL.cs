using Cinema.DTO.SqlServer;
using Microsoft.Data.SqlClient;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class PhongChieuDAL(SqlCinemaDatabase database)
{
    public List<CinemaRoomDTO> GetAll() => database.Read("""
        SELECT p.MaPhong, p.TenPhong, COUNT(g.MaGhe), p.TrangThai
        FROM dbo.PhongChieu AS p
        LEFT JOIN dbo.Ghe AS g ON g.MaPhong = p.MaPhong AND g.BoTrong = 0
        GROUP BY p.MaPhong, p.TenPhong, p.TrangThai
        ORDER BY p.MaPhong;
        """, r => new CinemaRoomDTO
        {
            Id = r.GetInt32(0), Name = r.GetString(1),
            SeatCount = r.GetInt32(2), Status = r.GetString(3)
        });

    public int Save(int id, string name, string status)
    {
        if (id == 0)
            return database.Execute("""
                INSERT INTO dbo.PhongChieu (TenPhong, TrangThai)
                VALUES (@Ten, @TrangThai);
                """, Text("@Ten", 50, name), Text("@TrangThai", 50, status));

        return database.Execute("""
            UPDATE dbo.PhongChieu SET TenPhong = @Ten, TrangThai = @TrangThai
            WHERE MaPhong = @MaPhong;
            """, Int("@MaPhong", id), Text("@Ten", 50, name), Text("@TrangThai", 50, status));
    }

    public List<CinemaSeatDTO> GetSeats(int roomId) => database.Read("""
        SELECT MaGhe, TenGhe, LoaiGhe, PhuThu, ViTriDoi, BiKhoa, BoTrong, LoiDiSauCot
        FROM dbo.vw_SoDoGhe WHERE MaPhong = @MaPhong;
        """, ReadSeat, Int("@MaPhong", roomId));

    public bool CreateLayout(int roomId, IReadOnlyList<CinemaSeatDTO> seats) =>
        WriteLayout(roomId, [], seats);

    public int SaveLayout(int roomId, IReadOnlyList<CinemaSeatDTO> current, IReadOnlyList<CinemaSeatDTO> seats)
    {
        if (!WriteLayout(roomId, current, seats))
            throw new InvalidOperationException("Sơ đồ đã thay đổi hoặc phòng không còn tồn tại. Hãy tải lại.");
        return seats.Count;
    }

    private bool WriteLayout(int roomId, IReadOnlyList<CinemaSeatDTO> expected, IReadOnlyList<CinemaSeatDTO> desired)
    {
        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        using var check = Command(connection, """
            SELECT MaPhong FROM dbo.PhongChieu WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
            """, Int("@MaPhong", roomId));
        check.Transaction = transaction;
        if (check.ExecuteScalar() is null)
            return false;

        check.CommandText = """
            SELECT MaGhe, TenGhe, LoaiGhe, PhuThu, ViTriDoi, BiKhoa, BoTrong, LoiDiSauCot
            FROM dbo.vw_SoDoGhe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
            """;
        var stored = new Dictionary<int, CinemaSeatDTO>();
        using (var reader = check.ExecuteReader())
            while (reader.Read())
            {
                var seat = ReadSeat(reader);
                stored.Add(seat.Id, seat);
            }

        if (stored.Count != expected.Count || expected.Any(seat =>
                !stored.TryGetValue(seat.Id, out var saved) || seat.Name != saved.Name
                || seat.Type != saved.Type || seat.Surcharge != saved.Surcharge || seat.Side != saved.Side
                || seat.Blocked != saved.Blocked || seat.IsGap != saved.IsGap || seat.AisleAfter != saved.AisleAfter))
            return false;

        // Một lượt ghi cho cả sơ đồ, giữ nguyên MaGhe và lịch sử vé của các ghế cũ.
        var json = System.Text.Json.JsonSerializer.Serialize(desired.Select(s => new
        {
            MaGhe = s.Id, TenGhe = s.Name, LoaiGhe = s.Side == PairSide.None ? s.Type : "Thường",
            PhuThu = s.Surcharge, ViTriDoi = (byte)s.Side, BiKhoa = s.Blocked, BoTrong = s.IsGap
        }));
        using var write = Command(connection, """
            DECLARE @Draft TABLE (MaGhe int, TenGhe varchar(10), LoaiGhe nvarchar(20),
                PhuThu decimal(18,2), ViTriDoi tinyint, BiKhoa bit, BoTrong bit);
            INSERT @Draft SELECT * FROM OPENJSON(@Json) WITH (
                MaGhe int, TenGhe varchar(10), LoaiGhe nvarchar(20), PhuThu decimal(18,2),
                ViTriDoi tinyint, BiKhoa bit, BoTrong bit);

            IF EXISTS (SELECT 1 FROM dbo.Ghe g JOIN dbo.Ve v ON v.MaGhe = g.MaGhe
                WHERE g.MaPhong = @MaPhong AND NOT EXISTS (SELECT 1 FROM @Draft d WHERE d.MaGhe = g.MaGhe))
                THROW 50013, N'Không thể xóa ghế đã có vé. Hãy giữ lại vị trí đó.', 1;
            IF EXISTS (SELECT 1 FROM dbo.Ghe g JOIN @Draft d ON g.MaGhe = d.MaGhe
                JOIN dbo.Ve v ON v.MaGhe = g.MaGhe JOIN dbo.LichChieu l ON l.MaLichChieu = v.MaLichChieu
                WHERE g.MaPhong = @MaPhong AND l.ThoiGianKetThuc > DATEADD(HOUR, 7, GETUTCDATE()) AND l.TrangThai <> N'Đã hủy'
                  AND (g.ViTriDoi <> d.ViTriDoi OR d.BiKhoa = 1 OR d.BoTrong = 1))
                THROW 50013, N'Không thể khóa, ghép đôi, tách đôi hoặc bỏ trống ghế đã bán cho suất chưa kết thúc.', 1;

            UPDATE dbo.PhongChieu SET LoiDiSauCot = @LoiDi WHERE MaPhong = @MaPhong;
            DELETE g FROM dbo.Ghe g WHERE g.MaPhong = @MaPhong
                AND NOT EXISTS (SELECT 1 FROM @Draft d WHERE d.MaGhe = g.MaGhe);
            UPDATE g SET LoaiGhe = d.LoaiGhe, PhuThu = d.PhuThu, ViTriDoi = d.ViTriDoi,
                         BiKhoa = d.BiKhoa, BoTrong = d.BoTrong
            FROM dbo.Ghe g JOIN @Draft d ON g.MaGhe = d.MaGhe WHERE g.MaPhong = @MaPhong
                AND (g.LoaiGhe <> d.LoaiGhe OR g.PhuThu <> d.PhuThu OR g.ViTriDoi <> d.ViTriDoi
                     OR g.BiKhoa <> d.BiKhoa OR g.BoTrong <> d.BoTrong);
            INSERT dbo.Ghe (MaPhong, TenGhe, LoaiGhe, PhuThu, ViTriDoi, BiKhoa, BoTrong)
            SELECT @MaPhong, TenGhe, LoaiGhe, PhuThu, ViTriDoi, BiKhoa, BoTrong FROM @Draft WHERE MaGhe = 0;
            """, Int("@MaPhong", roomId), Int("@LoiDi", desired[0].AisleAfter), Text("@Json", -1, json));
        write.Transaction = transaction;
        write.ExecuteNonQuery();
        transaction.Commit();
        return true;
    }

    internal static CinemaSeatDTO ReadSeat(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), Name = reader.GetString(1),
        Type = reader.GetString(2), Surcharge = reader.GetDecimal(3),
        Side = (PairSide)reader.GetByte(4), Blocked = reader.GetBoolean(5),
        IsGap = reader.GetBoolean(6), AisleAfter = reader.IsDBNull(7) ? null : reader.GetInt32(7)
    };
}
