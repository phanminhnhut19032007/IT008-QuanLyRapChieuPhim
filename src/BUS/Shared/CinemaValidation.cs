namespace Cinema.BUS.SqlServer;

internal static class CinemaValidation
{
    internal const decimal MaxMoney = 9_999_999_999_999_999.99m;

    internal static void CheckMoney(decimal value, decimal min, string label)
    {
        if (value < min || value > MaxMoney || decimal.Round(value, 2) != value)
            throw new ArgumentException($"{label} nằm ngoài phạm vi hoặc có quá 2 chữ số thập phân.");
    }

    internal static DateTime ExclusiveEnd(DateTime from, DateTime through)
    {
        if (from.Year < 1753 || through.Date < from.Date || through.Date == DateTime.MaxValue.Date)
            throw new ArgumentException("Khoảng ngày không hợp lệ.");

        return through.Date.AddDays(1);
    }
}
