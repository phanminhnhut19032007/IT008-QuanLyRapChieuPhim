namespace Cinema.DTO.SqlServer;

public sealed class CinemaOrderDTO
{
    public CinemaShowtimeDTO Showtime { get; set; } = new();
    public List<CinemaSeatDTO> Seats { get; set; } = [];
    public List<CinemaServiceLineDTO> Services { get; set; } = [];
    public decimal SeatTotal { get; set; }
    public decimal ServiceTotal { get; set; }
    public int PointsUsed { get; set; }
    public int PointsEarned { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}
