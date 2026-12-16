using Cinema.Model;
using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS;

public sealed class ShowtimeBUS
{
    private readonly ShowtimeDAL _dal = new ShowtimeDAL();

    public List<Showtime> GetShowtimesByMovie(string maPhim)
        => _dal.GetShowtimesByMovie(maPhim);
}