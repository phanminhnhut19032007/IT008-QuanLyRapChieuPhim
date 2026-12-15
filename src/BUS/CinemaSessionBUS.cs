using Cinema.BUS.SqlServer;
using Cinema.DAL.SqlServer;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS;

public static class CinemaSessionBUS
{
    // This entry point is called only after TaiKhoanBUS authenticates the user.
    public static CinemaSession FromCurrentSession()
    {
        if (string.IsNullOrWhiteSpace(Session.TenDangNhap))
            throw new UnauthorizedAccessException("Invalid session.");

        var database = new SqlCinemaDatabase(
            DataProvider.Instance.GetConnectionString());

        return Session.Quyen switch
        {
            "Admin" => new CinemaSession(database, true, null),
            "KhachHang" when Session.MaKH is int id && id > 0
                => new CinemaSession(database, false, id),
            _ => throw new UnauthorizedAccessException("Invalid session role.")
        };
    }
}