namespace Cinema.DTO.SqlServer;

public sealed class CinemaSeatDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Surcharge { get; set; }
    public decimal Price { get; set; }
    public bool Sold { get; set; }
    public bool Blocked { get; set; }
    public bool IsGap { get; set; }
    public PairSide Side { get; set; }
    // null = tự chia giữa phòng, 0 = không chia, n = lối đi sau cột n.
    public int? AisleAfter { get; set; }

    public CinemaSeatDTO Copy() => (CinemaSeatDTO)MemberwiseClone();
    public bool Available => !Sold && !Blocked && !IsGap;
    public string Code => CinemaSeatCode.TryGetPosition(Name, out var row, out var column)
        ? $"{(char)('A' + row - 1)}{column}" : Name;

    public bool IsPartnerOf(CinemaSeatDTO other) =>
        Side != PairSide.None && other.Side != PairSide.None && Side != other.Side
        && CinemaSeatCode.TryGetPosition(Name, out int row, out int col)
        && CinemaSeatCode.TryGetPosition(other.Name, out int r, out int c)
        && row == r && c == col + (Side == PairSide.Left ? 1 : -1);

    public static int AisleColumn(int? after, int columns)
    {
        int value = after ?? (columns >= 6 ? columns / 2 : 0);
        return value > 0 && value < columns ? value : 0;
    }
}

public enum PairSide : byte { None, Left, Right }
