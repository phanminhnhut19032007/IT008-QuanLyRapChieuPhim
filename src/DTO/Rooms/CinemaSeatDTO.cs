namespace Cinema.DTO.SqlServer;

public sealed class CinemaSeatDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    // Phụ thu thuộc cấu hình ghế. Khi tải theo suất, Price đã gồm cả giá cơ bản nên không cộng phụ thu lần nữa.
    public decimal Surcharge { get; set; }
    public decimal Price { get; set; }
    public bool Sold { get; set; }
    public bool Blocked { get; set; }
    public bool IsGap { get; set; }
    public PairSide Side { get; set; }
    // null = tự chia giữa phòng, 0 = không chia, n = lối đi sau cột n.
    public int? AisleAfter { get; set; }

    public CinemaSeatDTO Copy() => (CinemaSeatDTO)MemberwiseClone();
    // Đây là điều kiện của từng chỗ. Với ghế đôi, màn đặt vé còn kiểm tra chỗ đi cùng.
    public bool Available => !Sold && !Blocked && !IsGap;
    // Trên nút ghế dùng mã ngắn như A1, vẫn giữ nguyên Name để đối chiếu với dữ liệu đã lưu.
    public string Code => CinemaSeatCode.TryGetPosition(Name, out var row, out var column)
        ? $"{(char)('A' + row - 1)}{column}" : Name;

    // Trong cùng sơ đồ, hai chỗ phải cùng hàng, với nửa phải nằm ngay sau nửa trái. Chỉ trùng loại Đôi là chưa đủ.
    public bool IsPartnerOf(CinemaSeatDTO other) =>
        Side != PairSide.None && other.Side != PairSide.None && Side != other.Side
        && CinemaSeatCode.TryGetPosition(Name, out int row, out int col)
        && CinemaSeatCode.TryGetPosition(other.Name, out int r, out int c)
        && row == r && c == col + (Side == PairSide.Left ? 1 : -1);

    public static int AisleColumn(int? after, int columns)
    {
        // Chỉ tự chia giữa phòng khi có ít nhất 6 cột. Lối đi ở ngoài hai cột biên không tạo khoảng cách trong sơ đồ.
        int value = after ?? (columns >= 6 ? columns / 2 : 0);
        return value > 0 && value < columns ? value : 0;
    }
}

public enum PairSide : byte { None, Left, Right }
