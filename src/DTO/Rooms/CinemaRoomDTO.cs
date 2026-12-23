namespace Cinema.DTO.SqlServer;

public sealed class CinemaRoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool HasOpenShowtimes { get; set; }
    public bool HasShowtimes { get; set; }
    public int SeatCount { get; set; }
    public string Status { get; set; } = "";
}
