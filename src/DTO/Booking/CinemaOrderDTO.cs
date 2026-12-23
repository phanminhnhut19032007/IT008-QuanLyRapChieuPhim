namespace Cinema.DTO.SqlServer;

// Báo giá dùng từ lúc chọn ghế đến khi xác nhận. Mã hóa đơn chỉ được trả về sau khi thanh toán thành công.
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
    // Số tiền khách trả bằng tiền ghế cộng tiền dịch vụ rồi trừ giá trị điểm đã đổi.
    public decimal Total { get; set; }
}
