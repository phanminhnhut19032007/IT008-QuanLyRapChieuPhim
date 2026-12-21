using Cinema.DAL.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class CinemaSession
{
    private readonly SqlCinemaDatabase _database;
    private readonly int? _customerId;

    internal CinemaSession(SqlCinemaDatabase database, bool isAdmin, int? customerId)
    {
        _database = database;
        IsAdmin = isAdmin;
        _customerId = customerId;
    }

    public bool IsAdmin { get; }
    public LichChieuBUS Showtimes => new(_database, IsAdmin);
    public PhongChieuBUS Rooms => IsAdmin ? new(_database) : throw new UnauthorizedAccessException();
    public DichVuBUS Services => IsAdmin ? new(_database) : throw new UnauthorizedAccessException();
    public DatVeBUS Booking => _customerId is int id ? new(_database, id) : throw new UnauthorizedAccessException();
}
