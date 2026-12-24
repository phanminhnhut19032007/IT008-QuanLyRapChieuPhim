namespace Cinema.DTO.SqlServer;

// Một hóa đơn tập hợp các vé và món của cùng đơn. Màn xác nhận cũng dùng cấu trúc này để xem trước báo giá.
public sealed class CinemaInvoiceDTO
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentMethod { get; set; } = "";
    public decimal SeatTotal { get; set; }
    public decimal ServiceTotal { get; set; }
    public decimal Discount { get; set; }
    public string PaymentStatus { get; set; } = "Đã thanh toán";
    public bool IsPaid => PaymentStatus == "Đã thanh toán";
    public int PointsUsed { get; set; }
    public int? PointsEarned { get; set; }
    public decimal Total { get; set; }
    public List<CinemaTicketDTO> Tickets { get; set; } = [];
    public List<CinemaServiceLineDTO> Services { get; set; } = [];
}
