using System.Globalization;
using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class PhongChieuBUS
{
    private readonly PhongChieuDAL _rooms;

    internal PhongChieuBUS(SqlCinemaDatabase database) => _rooms = new(database);

    public List<CinemaRoomDTO> GetAll() => _rooms.GetAll();

    public const string Retired = "Ngừng hoạt động";

    // Ngừng hoạt động giữ lại phòng và lịch sử. DAL kiểm tra xem còn suất nào chưa hủy và chưa kết thúc hay không.
    public bool TryRetire(CinemaRoomDTO room) =>
        room is { Id: > 0, Status: "Hoạt động" or "Bảo trì" } &&
        SqlCinemaDatabase.WithMessage(() => _rooms.TryRetire(room));

    public void Save(int roomId, string name, string status, string expectedStatus = null)
    {
        name = name.Trim();
        if (roomId < 0 || name.Length is < 1 or > 50)
            throw new ArgumentException("Tên phòng phải có từ 1 đến 50 ký tự.");
        // Thêm và cập nhật thông thường chỉ dùng hai trạng thái này. Ngừng hoạt động đi qua TryRetire.
        if (status is not ("Hoạt động" or "Bảo trì"))
            throw new ArgumentException("Trạng thái phòng không hợp lệ.");
        // Nếu trạng thái đã khác lúc mở form, lệnh cập nhật có thể không khớp dòng nào. Yêu cầu tải lại thay vì báo lưu thành công.
        if (SqlCinemaDatabase.WithMessage(() => _rooms.Save(roomId, name, status, expectedStatus)) == 0)
            throw new InvalidOperationException("Phòng đã thay đổi hoặc không còn tồn tại. Hãy tải lại.");
    }

    public bool TryDelete(CinemaRoomDTO room) =>
        room is { Id: > 0, HasShowtimes: false, Status: not Retired } &&
        SqlCinemaDatabase.WithMessage(() => _rooms.TryDelete(room));

    public List<CinemaSeatDTO> GetSeats(int roomId) => SeatOrder.Sort(_rooms.GetSeats(roomId));

    public void CreateLayout(int roomId, int rows, int columns, int lastVipRows, decimal vipSurcharge)
    {
        if (roomId <= 0)
            throw new ArgumentException("Chọn phòng trước khi lưu sơ đồ.");

        var seats = BuildLayout(rows, columns, lastVipRows, vipSurcharge, zeroPadded: false);
        if (!SqlCinemaDatabase.WithMessage(() => _rooms.CreateLayout(roomId, seats)))
            throw new InvalidOperationException("Phòng đã có sơ đồ hoặc không còn tồn tại. Hãy tải lại.");
    }

    public List<CinemaSeatDTO> PreviewLayout(int rows, int columns, int lastVipRows, decimal vipSurcharge) =>
        BuildLayout(rows, columns, lastVipRows, vipSurcharge);

    public void SaveLayout(int roomId, IReadOnlyList<CinemaSeatDTO> current,
        int rows, int columns, int lastVipRows, decimal vipSurcharge)
        => SaveLayout(roomId, current, BuildLayout(rows, columns, lastVipRows, vipSurcharge));

    public void SaveLayout(int roomId, IReadOnlyList<CinemaSeatDTO> current, IReadOnlyList<CinemaSeatDTO> draft)
    {
        if (roomId <= 0)
            throw new ArgumentException("Chọn phòng trước khi lưu sơ đồ.");

        var seats = PrepareLayout(current, draft);
        SqlCinemaDatabase.WithMessage(() => _rooms.SaveLayout(roomId, current, seats));
    }

    // Đối chiếu theo tọa độ vì sơ đồ tạo lại chưa có mã định danh và cách ghi số cột có thể khác dữ liệu cũ.
    internal static List<CinemaSeatDTO> PrepareLayout(IReadOnlyList<CinemaSeatDTO> current, IReadOnlyList<CinemaSeatDTO> draft)
    {
        if (!draft.Any(s => !s.IsGap))
            throw new ArgumentException("Sơ đồ phải có ít nhất một ghế.");
        var byPosition = new Dictionary<(int Row, int Column), CinemaSeatDTO>();
        foreach (var seat in current)
        {
            if (!CinemaSeatCode.TryGetPosition(seat.Name, out int row, out int column))
                throw new InvalidOperationException($"Mã ghế không hợp lệ: {seat.Name}.");
            if (!byPosition.TryAdd((row, column), seat))
                throw new InvalidOperationException($"Phòng có nhiều ghế cùng vị trí {CinemaSeatCode.Display(seat.Name)}.");
        }

        var seats = new List<CinemaSeatDTO>(draft.Count);
        var positions = new HashSet<(int, int)>();
        foreach (var item in draft)
        {
            if (!CinemaSeatCode.TryGetPosition(item.Name, out int row, out int column)
                || !positions.Add((row, column)))
                throw new ArgumentException($"Vị trí ghế không hợp lệ hoặc bị trùng: {item.Name}.");
            // Ghế thường không có phụ thu. Chỉ ghế đôi mới có phía trái hoặc phải, còn ô trống không được mang trạng thái khóa.
            if (item.Type is not ("Thường" or "VIP" or "Đôi") || (item.Type == "Thường" && item.Surcharge != 0)
                || !Enum.IsDefined(item.Side) || (item.Type == "Đôi") != (item.Side != PairSide.None)
                || (item.IsGap && (item.Blocked || item.Type != "Thường")))
                throw new ArgumentException("Loại ghế hoặc phụ thu không hợp lệ.");
            CinemaValidation.CheckMoney(item.Surcharge, 0, "Phụ thu");
            var seat = new CinemaSeatDTO
            {
                Name = CinemaSeatCode.Format(row, column), Type = item.Type, Surcharge = item.Surcharge,
                Side = item.Side, IsGap = item.IsGap, Blocked = item.Blocked, AisleAfter = item.AisleAfter
            };
            // Giữ cả khóa chính và tên cũ ở vị trí đã có, tránh tạo ghế mới làm mất liên kết với vé đã phát hành.
            if (byPosition.TryGetValue((row, column), out var existing))
            {
                seat.Id = existing.Id;
                seat.Name = existing.Name;
            }
            seats.Add(seat);
        }
        // Lối đi dọc là cấu hình chung của phòng nên mọi vị trí phải cùng giá trị, kể cả khi chọn tự động.
        int columns = positions.Max(position => position.Item2);
        int? after = seats[0].AisleAfter;
        if (after < 0 || after >= columns || seats.Any(s => s.AisleAfter != after))
            throw new ArgumentException("Lối đi phải nằm giữa hai cột ghế.");
        int aisle = CinemaSeatDTO.AisleColumn(after, columns);
        // Kiểm tra lại cả cặp tại BUS, kể cả khi bản nháp được tạo ngoài form. Hai nửa phải khớp giá, trạng thái và không bị lối đi chia cắt.
        foreach (var seat in seats.Where(s => s.Side != PairSide.None))
        {
            var partner = seats.FirstOrDefault(seat.IsPartnerOf);
            CinemaSeatCode.TryGetPosition(seat.Name, out _, out int column);
            if (partner is null || partner.Blocked != seat.Blocked || partner.Surcharge != seat.Surcharge
                || (seat.Side == PairSide.Left && column == aisle))
                throw new ArgumentException($"Cặp ghế tại {seat.Code} phải liền nhau, cùng giá và cùng trạng thái.");
        }
        return seats;
    }

    // Dựng sơ đồ trong bộ nhớ để dùng cho cả xem trước và tạo mới. Mỗi tọa độ sinh một chỗ, chỉ các hàng cuối được gán VIP.
    private static List<CinemaSeatDTO> BuildLayout(int rows, int columns, int lastVipRows, decimal vipSurcharge, bool zeroPadded = true)
    {
        if (rows is < 1 or > CinemaSeatCode.MaxRows || columns is < 1 or > CinemaSeatCode.MaxSeatsPerRow)
            throw new ArgumentException($"Chọn 1–{CinemaSeatCode.MaxRows} hàng và 1–{CinemaSeatCode.MaxSeatsPerRow} ghế mỗi hàng.");
        if (lastVipRows < 0 || lastVipRows > rows)
            throw new ArgumentException("Số hàng VIP phải nằm trong số hàng của phòng.");
        CinemaValidation.CheckMoney(vipSurcharge, 0, "Phụ thu");
        if (lastVipRows == 0 && vipSurcharge != 0)
            throw new ArgumentException("Chỉ nhập phụ thu khi có hàng VIP.");

        var seats = new List<CinemaSeatDTO>(rows * columns);
        for (int row = 1; row <= rows; row++)
        {
            bool vip = row > rows - lastVipRows;
            for (int column = 1; column <= columns; column++)
                seats.Add(new CinemaSeatDTO
                {
                    Name = zeroPadded ? CinemaSeatCode.Format(row, column)
                        : (char)('A' + row - 1) + column.ToString(CultureInfo.InvariantCulture),
                    Type = vip ? "VIP" : "Thường",
                    Surcharge = vip ? vipSurcharge : 0
                });
        }
        return seats;
    }
}
