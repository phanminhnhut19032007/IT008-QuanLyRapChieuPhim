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

    // Kiểm tra lại khả năng đặt khi mở sơ đồ vì lịch hiển thị ở màn chọn suất có thể đã cũ.
    public CinemaShowtimeDTO Showtime(int showtimeId) => _showtimes.GetBookable(showtimeId)
        ?? throw new InvalidOperationException("Suất đã bắt đầu, đã hủy hoặc phòng không khả dụng.");

    public List<CinemaSeatDTO> GetSeats(int showtimeId) => SeatOrder.Sort(_seats.GetForShowtime(showtimeId));

    public List<CinemaServiceDTO> GetServices() => _services.GetAll(onlyActive: true);

    public int GetBalance() => _payment.GetBalance(_customerId);

    // Tính thử để giao diện cập nhật giỏ hàng kể cả lúc chưa chọn ghế. Bước Pay mới bắt buộc có ghế.
    public CinemaOrderDTO Quote(CinemaShowtimeDTO showtime, IReadOnlyList<CinemaSeatDTO> seats,
        IReadOnlyList<CinemaServiceLineDTO> services, int pointsUsed = 0)
    {
        if (showtime.Id <= 0 || seats.Any(seat => seat.Id <= 0 || !seat.Available)
            || seats.Select(seat => seat.Id).Distinct().Count() != seats.Count)
            throw new ArgumentException("Danh sách ghế không hợp lệ.");
        // Mỗi nửa ghế đôi phải có đúng chỗ liền kề tương ứng trong đơn. Chỉ kiểm tra tổng số ghế chẵn là chưa đủ.
        if (seats.Any(s => (s.Type == "Đôi") != (s.Side != PairSide.None)
            || (s.Side != PairSide.None && !seats.Any(s.IsPartnerOf))))
            throw new ArgumentException("Ghế đôi phải được đặt theo cặp.");
        if (services.Any(service => service.Id <= 0 || service.Quantity <= 0)
            || services.Select(service => service.Id).Distinct().Count() != services.Count)
            throw new ArgumentException("Danh sách dịch vụ không hợp lệ.");

        // Tính lại từng dòng theo số lượng hiện tại. Giá mỗi ghế đã gồm phụ thu và mỗi nửa ghế đôi được tính một lần.
        foreach (var service in services)
            service.LineTotal = service.UnitPrice * service.Quantity;

        var totalSeats = seats.Sum(seat => seat.Price);
        var totalServices = services.Sum(service => service.LineTotal);
        CinemaValidation.CheckMoney(totalSeats + totalServices, 0, "Tổng tiền");
        // Trừ giá trị điểm đổi trước khi tính điểm mới. Phần chi tiêu chưa đủ một điểm được bỏ qua khi ép về số nguyên.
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
        // Tính lại từ danh sách khách vừa xác nhận để phát hiện tổng tiền hoặc giảm giá đã thay đổi trước khi gọi DAL.
        var order = Quote(quote.Showtime, quote.Seats, quote.Services, quote.PointsUsed);
        if (order.Seats.Count == 0)
            throw new ArgumentException("Chọn ít nhất một ghế.");
        if (order.Total != quote.Total || order.Discount != quote.Discount)
            throw new InvalidOperationException("Giỏ hàng đã thay đổi. Hãy kiểm tra tổng tiền.");

        // DAL trả về null khi dữ liệu đang bán không còn khớp với báo giá. Khách cần xem lại đơn trước khi trả tiền.
        return SqlCinemaDatabase.WithMessage(() => _payment.Pay(_customerId, order))
            ?? throw new InvalidOperationException(
                "Thông tin suất chiếu, ghế, dịch vụ hoặc giá đã thay đổi. Đơn chưa được thanh toán. Hãy kiểm tra và xác nhận lại.");
    }

    public List<CinemaInvoiceDTO> GetHistory() => _invoices.GetHistory(_customerId);

    // Lấy hóa đơn theo cả mã đơn và khách đang đăng nhập để tránh mở vé của tài khoản khác.
    public CinemaInvoiceDTO GetInvoice(int invoiceId) => _invoices.Get(invoiceId, _customerId)
        ?? throw new InvalidOperationException("Hóa đơn không khả dụng với tài khoản này.");

    // QR chứa mã tra cứu hóa đơn. Việc tạo QR không thực hiện thanh toán.
    public static string InvoiceQrText(CinemaInvoiceDTO invoice) => $"CinemaDB:HoaDon:{invoice.Id}";
}
