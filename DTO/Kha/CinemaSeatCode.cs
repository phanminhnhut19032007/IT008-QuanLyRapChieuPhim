using System.Globalization;

namespace Cinema.DTO.SqlServer;

public static class CinemaSeatCode
{
    public const int MaxRows = 26;
    public const int MaxSeatsPerRow = 20;

    public static bool TryGetPosition(string name, out int row, out int column)
    {
        row = name.Length > 0 ? char.ToUpperInvariant(name[0]) - 'A' + 1 : 0;
        column = 0;
        return row is >= 1 and <= MaxRows && name.Length > 1
            && int.TryParse(name.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out column)
            && column is >= 1 and <= MaxSeatsPerRow;
    }

    public static string Format(int row, int column) =>
        (char)('A' + row - 1) + column.ToString("00", CultureInfo.InvariantCulture);

    public static string Display(string name) =>
        TryGetPosition(name, out int row, out int column) ? Format(row, column) : name;
}
