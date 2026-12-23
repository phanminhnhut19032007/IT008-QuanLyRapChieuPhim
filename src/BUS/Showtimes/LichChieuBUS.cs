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

    // Trả về thông báo cho form khi lịch không hợp lệ, chuỗi rỗng khi lưu thành công.
    public string Save(int id, int movieId, int roomId, DateTime start, DateTime previewEnd, decimal price)
    {
        EnsureAdmin();
        if (id < 0 || movieId <= 0 || roomId <= 0)
            return "Chọn phim và phòng có sơ đồ ghế.";
        CinemaValidation.CheckMoney(price, 0.01m, "Giá vé");
        var movie = _showtimes.GetMovies().SingleOrDefault(m => m.Id == movieId);
        if (movie == null)
            return "Phim không còn khả dụng. Hãy tải lại danh sách.";
        if (movie.StartsBeforeRelease(start))
            return $"Phim “{movie.Name}” khởi chiếu ngày {movie.ReleaseDate:dd/MM/yyyy}. " +
                $"Không thể xếp suất ngày {start:dd/MM/yyyy}. Hãy chọn ngày khởi chiếu hoặc ngày sau đó.";

        // Giữ độ chính xác đến phút như bộ chọn giờ trên form.
        if (start.Ticks % TimeSpan.TicksPerMinute != 0 || start <= _showtimes.ServerNow())
            return "Chọn giờ bắt đầu trong tương lai, chính xác đến phút.";

        var end = CalculateEnd(start, movie.DurationMinutes);
        if (previewEnd != end)
            return "Thời lượng phim đã đổi. Hãy mở lại màn hình xếp lịch.";

        var showtime = new CinemaShowtimeDTO
        {
            Id = id, MovieId = movieId, RoomId = roomId, Start = start, End = end, BasePrice = price
        };

        if (_showtimes.HasConflict(showtime))
            return $"Trùng suất chiếu hoặc chưa đủ {CleanupMinutes} phút dọn phòng. Hãy chọn giờ hoặc phòng khác.";
        if (!SqlCinemaDatabase.WithMessage(() => _showtimes.Save(showtime, movie.DurationMinutes)))
            return "Suất, phim hoặc phòng đã thay đổi. Hãy tải lại lịch và kiểm tra ngày khởi chiếu, giờ chiếu và vé đã bán.";
        return string.Empty;
    }

    public DateTime ServerNow()
    {
        EnsureAdmin();
        return _showtimes.ServerNow();
    }

    // Suất không còn đủ điều kiện là kết quả nghiệp vụ bình thường.
    // DAL vẫn kiểm tra giờ, trạng thái và vé trong cùng câu UPDATE.
    public bool TryCancel(int id)
    {
        EnsureAdmin();
        return id > 0 && SqlCinemaDatabase.WithMessage(() => _showtimes.Cancel(id));
    }

    private void EnsureAdmin()
    {
        if (!_admin)
            throw new UnauthorizedAccessException();
    }
}
