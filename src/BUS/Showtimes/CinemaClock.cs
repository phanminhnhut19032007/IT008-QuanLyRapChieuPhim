namespace Cinema.BUS.SqlServer;

// Lịch chiếu và hóa đơn lưu giờ Việt Nam, kể cả khi máy trạm ở múi giờ khác.
public static class CinemaClock
{
    public static DateTime Today => LocalDate(DateTimeOffset.UtcNow);
    public static DateTime LocalDate(DateTimeOffset instant) => instant.ToOffset(TimeSpan.FromHours(7)).Date;
}
