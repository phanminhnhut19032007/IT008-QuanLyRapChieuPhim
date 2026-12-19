namespace Cinema.DTO.SqlServer;

public sealed class CinemaShowtimeDTO
{
    public string Genre { get; set; } = "";
    public string Poster { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string Movie { get; set; } = "";
    public int RoomId { get; set; }
    public string Room { get; set; } = "";
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public decimal BasePrice { get; set; }
    public string Status { get; set; } = "";
    public int SoldSeats { get; set; }
}
