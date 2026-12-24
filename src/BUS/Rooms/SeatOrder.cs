using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

internal static class SeatOrder
{
    // Sắp theo chữ cái của hàng rồi theo giá trị số của cột để A2 đứng trước A10 kể cả khi mã không có số 0 đệm.
    internal static List<CinemaSeatDTO> Sort(IEnumerable<CinemaSeatDTO> seats) => seats
        .OrderBy(seat => Row(seat.Name), StringComparer.OrdinalIgnoreCase)
        .ThenBy(seat => int.TryParse(seat.Name.AsSpan(Row(seat.Name).Length), out int column) ? column : int.MaxValue)
        .ThenBy(seat => seat.Name, StringComparer.OrdinalIgnoreCase).ToList();

    internal static string Row(string name) => new(name.TakeWhile(char.IsLetter).ToArray());
}
