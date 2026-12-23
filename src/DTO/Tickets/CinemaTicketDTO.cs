namespace Cinema.DTO.SqlServer;

// Một dòng vé ứng với một chỗ ngồi. Hai nửa ghế đôi có mã ghế và giá riêng trên cùng hóa đơn.
public sealed class CinemaTicketDTO
{
    public string Genre { get; set; } = "";
    public string Poster { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string SeatType { get; set; } = "";
    public int Id { get; set; }
    public string Movie { get; set; } = "";
    public string Room { get; set; } = "";
    public DateTime Start { get; set; }
    public string ShowtimeStatus { get; set; } = "";
    public string Seat { get; set; } = "";
    public decimal Price { get; set; }
}
