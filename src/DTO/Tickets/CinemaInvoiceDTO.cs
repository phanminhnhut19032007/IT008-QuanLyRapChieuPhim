namespace Cinema.DTO.SqlServer;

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
