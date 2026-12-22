using Cinema.Model;
using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS;

public sealed class ShowtimeBUS
{
    private readonly ShowtimeDAL _dal = new ShowtimeDAL();

    public Task<List<Showtime>> GetHomeShowtimesAsync(CancellationToken cancellation)
        => _dal.GetHomeShowtimesAsync(cancellation);
}
