using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class DatVeBUS
{
    private readonly int _customerId;
    private readonly LichChieuDAL _showtimes;
    private readonly GheDAL _seats;
    private readonly DichVuDAL _services;
    private readonly ThanhToanDAL _payment;
    private readonly VeDienTuDAL _invoices;

    internal DatVeBUS(SqlCinemaDatabase database, int customerId)
    {
        _customerId = customerId;
        _showtimes = new(database);
        _seats = new(database);
        _services = new(database);
        _payment = new(database);
        _invoices = new(database);
    }

    public CinemaShowtimeDTO Showtime(int showtimeId) => _showtimes.GetBookable(showtimeId)
        ?? throw new InvalidOperationException("Suất đã bắt đầu, đã hủy hoặc phòng không khả dụng.");

    public List<CinemaSeatDTO> GetSeats(int showtimeId) => SeatOrder.Sort(_seats.GetForShowtime(showtimeId));

    public List<CinemaServiceDTO> GetServices() => _services.GetAll(onlyActive: true);

    public int GetBalance() => _payment.GetBalance(_customerId);

    public CinemaOrderDTO Quote(CinemaShowtimeDTO showtime, IReadOnlyList<CinemaSeatDTO> seats,
        IReadOnlyList<CinemaServiceLineDTO> services, int pointsUsed = 0)
    {
        if (showtime.Id <= 0 || seats.Any(seat => seat.Id <= 0 || !seat.Available)
            || seats.Select(seat => seat.Id).Distinct().Count() != seats.Count)
            throw new ArgumentException("Danh sách ghế không hợp lệ.");
        if (seats.Any(s => (s.Type == "Đôi") != (s.Side != PairSide.None)
            || (s.Side != PairSide.None && !seats.Any(s.IsPartnerOf))))
            throw new ArgumentException("Ghế đôi phải được đặt theo cặp.");
        if (services.Any(service => service.Id <= 0 || service.Quantity <= 0)
            || services.Select(service => service.Id).Distinct().Count() != services.Count)
            throw new ArgumentException("Danh sách dịch vụ không hợp lệ.");

        foreach (var service in services)
            service.LineTotal = service.UnitPrice * service.Quantity;

        var totalSeats = seats.Sum(seat => seat.Price);
        var totalServices = services.Sum(service => service.LineTotal);
        CinemaValidation.CheckMoney(totalSeats + totalServices, 0, "Tổng tiền");
        decimal discount = pointsUsed * (decimal)ThanhVien.GiaTriDiem;
        decimal total = totalSeats + totalServices - discount;
        if (pointsUsed < 0 || total < 0)
            throw new ArgumentException("Số điểm đổi không hợp lệ.");
        return new CinemaOrderDTO
        {
            Showtime = showtime, Seats = seats.ToList(), Services = services.ToList(),
            SeatTotal = totalSeats, ServiceTotal = totalServices, Total = total,
            PointsUsed = pointsUsed, Discount = discount, PointsEarned = (int)(total / ThanhVien.ChiTieuMoiDiem)
        };
    }

    public int Pay(CinemaOrderDTO quote)
    {
        var order = Quote(quote.Showtime, quote.Seats, quote.Services, quote.PointsUsed);
        if (order.Seats.Count == 0)
            throw new ArgumentException("Chọn ít nhất một ghế.");
        if (order.Total != quote.Total || order.Discount != quote.Discount)
            throw new InvalidOperationException("Giỏ hàng đã thay đổi. Hãy kiểm tra tổng tiền.");

        return SqlCinemaDatabase.WithMessage(() => _payment.Pay(_customerId, order))
            ?? throw new InvalidOperationException("Suất, ghế hoặc giá đã đổi. Hãy tải lại và xác nhận đơn mới.");
    }

    public List<CinemaInvoiceDTO> GetHistory() => _invoices.GetHistory(_customerId);

    public CinemaInvoiceDTO GetInvoice(int invoiceId) => _invoices.Get(invoiceId, _customerId)
        ?? throw new InvalidOperationException("Hóa đơn không khả dụng với tài khoản này.");

    public static string InvoiceQrText(CinemaInvoiceDTO invoice) => $"CinemaDB:HoaDon:{invoice.Id}";
}
