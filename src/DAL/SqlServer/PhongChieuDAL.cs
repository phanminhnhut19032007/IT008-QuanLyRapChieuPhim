using Cinema.DTO.SqlServer;
using Microsoft.Data.SqlClient;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class PhongChieuDAL(SqlCinemaDatabase database)
{
    public List<CinemaRoomDTO> GetAll() => database.Read("""
        SELECT p.MaPhong, p.TenPhong, COUNT(g.MaGhe), p.TrangThai
        FROM dbo.PhongChieu AS p
        LEFT JOIN dbo.Ghe AS g ON g.MaPhong = p.MaPhong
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
        SELECT MaGhe, TenGhe, LoaiGhe, PhuThu FROM dbo.Ghe WHERE MaPhong = @MaPhong;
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
            SELECT MaGhe, TenGhe, LoaiGhe, PhuThu
            FROM dbo.Ghe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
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
                || seat.Type != saved.Type || seat.Surcharge != saved.Surcharge))
            return false;

        var retained = desired.Where(seat => seat.Id > 0).Select(seat => seat.Id).ToHashSet();
        using var delete = Command(connection, """
            DELETE FROM dbo.Ghe WHERE MaGhe = @MaGhe AND MaPhong = @MaPhong;
            """, Int("@MaGhe", 0), Int("@MaPhong", roomId));
        delete.Transaction = transaction;
        foreach (var seat in stored.Values.Where(seat => !retained.Contains(seat.Id)))
        {
            delete.Parameters["@MaGhe"].Value = seat.Id;
            try
            {
                delete.ExecuteNonQuery();
            }
            catch (SqlException error) when (error.Number == 547)
            {
                throw new InvalidOperationException(
                    $"Ghế {CinemaSeatCode.Display(seat.Name)} đã có vé. Hãy giữ ghế này trong sơ đồ.", error);
            }
        }

        using var insert = Command(connection, """
            INSERT INTO dbo.Ghe (MaPhong, TenGhe, LoaiGhe, PhuThu)
            VALUES (@MaPhong, @Ten, @Loai, @PhuThu);
            """, Int("@MaPhong", roomId), Ascii("@Ten", 10, ""),
            Text("@Loai", 20, ""), Money("@PhuThu", 0));
        insert.Transaction = transaction;

        using var update = Command(connection, """
            UPDATE dbo.Ghe SET LoaiGhe = @Loai, PhuThu = @PhuThu
            WHERE MaGhe = @MaGhe AND MaPhong = @MaPhong;
            """, Int("@MaPhong", roomId), Int("@MaGhe", 0), Text("@Loai", 20, ""), Money("@PhuThu", 0));
        update.Transaction = transaction;

        foreach (var seat in desired)
        {
            if (seat.Id == 0)
            {
                insert.Parameters["@Ten"].Value = seat.Name;
                insert.Parameters["@Loai"].Value = seat.Type;
                insert.Parameters["@PhuThu"].Value = seat.Surcharge;
                insert.ExecuteNonQuery();
            }
            else if (stored.TryGetValue(seat.Id, out var saved)
                && (seat.Type != saved.Type || seat.Surcharge != saved.Surcharge))
            {
                update.Parameters["@MaGhe"].Value = seat.Id;
                update.Parameters["@Loai"].Value = seat.Type;
                update.Parameters["@PhuThu"].Value = seat.Surcharge;
                update.ExecuteNonQuery();
            }
        }

        transaction.Commit();
        return true;
    }

    private static CinemaSeatDTO ReadSeat(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), Name = reader.GetString(1),
        Type = reader.GetString(2), Surcharge = reader.GetDecimal(3)
    };
}
