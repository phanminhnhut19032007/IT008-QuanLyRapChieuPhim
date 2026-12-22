using QuanLyRapChieuPhim.DAL;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public static class ImageReferenceDAL
{
    public static bool InUse(string reference, string fullPath, SqlCinemaDatabase database = null)
    {
        database ??= new SqlCinemaDatabase(DataProvider.Instance.GetConnectionString());
        return database.Read("""
            SELECT CASE WHEN
                EXISTS (SELECT 1 FROM dbo.Phim WHERE Poster IN (@ref, @path)) OR
                EXISTS (SELECT 1 FROM dbo.DichVu WHERE HinhAnh IN (@ref, @path)) OR
                EXISTS (SELECT 1 FROM dbo.KhachHang WHERE DuongDanAnhDaiDien IN (@ref, @path))
            THEN 1 ELSE 0 END;
            """, r => r.GetInt32(0) != 0, Text("@ref", 500, reference), Text("@path", -1, fullPath)).Single();
    }
}
