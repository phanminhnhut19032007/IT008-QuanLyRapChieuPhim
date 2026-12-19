namespace Cinema.DTO.SqlServer;

public sealed class CinemaAccountDTO
{
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";
    public int? CustomerId { get; set; }
}

public sealed class CinemaRoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SeatCount { get; set; }
    public string Status { get; set; } = "";
}

public sealed class CinemaMovieDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DurationMinutes { get; set; }
}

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

public sealed class CinemaSeatDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Surcharge { get; set; }
    public decimal Price { get; set; }
    public bool Sold { get; set; }
}

public sealed class CinemaServiceDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public bool Active { get; set; }
}

public sealed class CinemaServiceLineDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public sealed class CinemaOrderDTO
{
    public CinemaShowtimeDTO Showtime { get; set; } = new();
    public List<CinemaSeatDTO> Seats { get; set; } = [];
    public List<CinemaServiceLineDTO> Services { get; set; } = [];
    public decimal SeatTotal { get; set; }
    public decimal ServiceTotal { get; set; }
    public decimal Total { get; set; }
}

public sealed class CinemaInvoiceDTO
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentMethod { get; set; } = "";
    public decimal SeatTotal { get; set; }
    public decimal ServiceTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public List<CinemaTicketDTO> Tickets { get; set; } = [];
    public List<CinemaServiceLineDTO> Services { get; set; } = [];
}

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
