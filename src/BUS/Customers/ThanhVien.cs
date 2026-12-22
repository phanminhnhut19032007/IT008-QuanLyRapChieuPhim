namespace Cinema.BUS.SqlServer;

public static class ThanhVien
{
    public const int GiaTriDiem = 100;
    public const int ChiTieuMoiDiem = 10_000;
    public static readonly IReadOnlyList<(string Ten, int Moc)> CacHang =
        Array.AsReadOnly(new[] { ("Member", 0), ("Silver", 500), ("Gold", 1000), ("Diamond", 2000) });

    public static int ChiSoHang(long diem) => CacHang.TakeWhile(hang => diem >= hang.Moc).Count() - 1;

    public static int DiemToiDa(int soDu, decimal tongTien) =>
        (int)Math.Clamp(decimal.Floor(tongTien / GiaTriDiem), 0, soDu);
}
