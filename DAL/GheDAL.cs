using System.Data;
using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class GheDAL(SqlCinemaDatabase database)
{
    public List<CinemaSeatDTO> GetForShowtime(int showtimeId)
    {
        using var connection = database.Open();
        using var command = Command(connection, "dbo.usp_LayDanhSachGheTheoSuatChieu",
            Int("@MaLichChieu", showtimeId));
        command.CommandType = CommandType.StoredProcedure;
        using var reader = command.ExecuteReader();
        var seats = new List<CinemaSeatDTO>();
        while (reader.Read())
            seats.Add(new CinemaSeatDTO
            {
                Id = reader.GetInt32(0), Name = reader.GetString(1), Type = reader.GetString(2),
                Surcharge = reader.GetDecimal(3), Price = reader.GetDecimal(5), Sold = reader.GetBoolean(6)
            });

        return seats;
    }
}
