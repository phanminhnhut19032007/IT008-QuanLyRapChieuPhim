using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

internal static class SeatOrder
{
    internal static List<CinemaSeatDTO> Sort(IEnumerable<CinemaSeatDTO> seats) => seats
        .OrderBy(seat => Row(seat.Name), StringComparer.OrdinalIgnoreCase)
        .ThenBy(seat => int.TryParse(seat.Name.AsSpan(Row(seat.Name).Length), out int column) ? column : int.MaxValue)
        .ThenBy(seat => seat.Name, StringComparer.OrdinalIgnoreCase).ToList();

    internal static string Row(string name) => new(name.TakeWhile(char.IsLetter).ToArray());
}
