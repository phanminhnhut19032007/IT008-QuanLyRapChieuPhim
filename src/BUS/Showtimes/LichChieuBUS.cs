using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class LichChieuBUS
{
    public const int CleanupMinutes = 15;
    private readonly LichChieuDAL _showtimes;
    private readonly PhongChieuDAL _rooms;
    private readonly bool _admin;

    internal LichChieuBUS(SqlCinemaDatabase database, bool admin)
    {
        _showtimes = new(database);
        _rooms = new(database);
        _admin = admin;
    }

    public DateTime Today() => _showtimes.ServerNow().Date;

    public List<CinemaShowtimeDTO> GetAll()
    {
        EnsureAdmin();
        return _showtimes.GetAll();
    }

    public List<CinemaShowtimeDTO> GetForDay(DateTime day) =>
        _showtimes.GetForDay(day.Date, CinemaValidation.ExclusiveEnd(day, day), !_admin);

    public List<CinemaMovieDTO> GetMovies()
    {
        EnsureAdmin();
        return _showtimes.GetMovies();
    }

    public List<CinemaRoomDTO> GetAvailableRooms()
    {
        EnsureAdmin();
        return _rooms.GetAll().Where(room => room.Status == "Hoạt động" && room.SeatCount > 0).ToList();
    }

    public static DateTime CalculateEnd(DateTime start, int duration)
    {
        if (start.Year < 1753 || duration <= 0
            || (DateTime.MaxValue - start).TotalMinutes < (long)duration + CleanupMinutes)
            throw new ArgumentException("Thời gian hoặc thời lượng chiếu không hợp lệ.");

        return start.AddMinutes(duration);
    }

    public void Save(int id, int movieId, int roomId, DateTime start, DateTime previewEnd, decimal price)
    {
        EnsureAdmin();
        if (id < 0 || movieId <= 0 || roomId <= 0)
            throw new ArgumentException("Chọn phim và phòng có sơ đồ ghế.");
        CinemaValidation.CheckMoney(price, 0.01m, "Giá vé");
        // Giữ độ chính xác đến phút như bộ chọn giờ trên form.
        if (start.Ticks % TimeSpan.TicksPerMinute != 0 || start <= _showtimes.ServerNow())
            throw new ArgumentException("Chọn giờ bắt đầu trong tương lai, chính xác đến phút.");

        var movie = _showtimes.GetMovies().SingleOrDefault(m => m.Id == movieId)
            ?? throw new InvalidOperationException("Phim không còn khả dụng.");
        var end = CalculateEnd(start, movie.DurationMinutes);
        if (previewEnd != end)
            throw new InvalidOperationException("Thời lượng phim đã đổi. Hãy mở lại màn hình xếp lịch.");

        var showtime = new CinemaShowtimeDTO
        {
            Id = id, MovieId = movieId, RoomId = roomId, Start = start, End = end, BasePrice = price
        };

        if (_showtimes.HasConflict(showtime))
            throw new InvalidOperationException("Trùng suất chiếu hoặc chưa đủ 15 phút dọn phòng.");
        if (!SqlCinemaDatabase.WithMessage(() => _showtimes.Save(showtime, movie.DurationMinutes)))
            throw new InvalidOperationException("Suất, phim hoặc phòng đã thay đổi. Suất có vé đã bán không thể sửa.");
    }

    public void Cancel(int id)
    {
        EnsureAdmin();
        if (id <= 0 || !SqlCinemaDatabase.WithMessage(() => _showtimes.Cancel(id)))
            throw new InvalidOperationException("Chỉ hủy suất sắp chiếu chưa bán vé.");
    }

    private void EnsureAdmin()
    {
        if (!_admin)
            throw new UnauthorizedAccessException();
    }
}
