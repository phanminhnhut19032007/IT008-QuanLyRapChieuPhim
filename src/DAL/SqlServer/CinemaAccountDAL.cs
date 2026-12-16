using Cinema.DTO.SqlServer;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class CinemaAccountDAL(SqlCinemaDatabase database)
{
    public CinemaAccountDTO? Find(string username) => database.Read("""
        SELECT t.MatKhauHash, t.Quyen, kh.MaKH
        FROM dbo.TaiKhoan AS t
        LEFT JOIN dbo.KhachHang AS kh
            ON kh.TenDangNhap = t.TenDangNhap AND kh.TrangThai = 1
        WHERE t.TenDangNhap = @Ten AND t.TrangThai = 1;
        """, r => new CinemaAccountDTO
        {
            PasswordHash = r.GetString(0), Role = r.GetString(1),
            CustomerId = r.IsDBNull(2) ? null : r.GetInt32(2)
        }, Ascii("@Ten", 50, username)).SingleOrDefault();
}
