using System.Security.Cryptography;
using System.Text;
using Cinema.DAL.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class CinemaSqlBUS
{
    private readonly SqlCinemaDatabase _database;

    public CinemaSqlBUS(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _database = new SqlCinemaDatabase(connectionString);
    }

    public CinemaSession? SignIn(string username, string password)
    {
        username = username.Trim();
        if (username.Length is < 1 or > 50 || password.Length is < 1 or > 256)
            return null;

        var account = new CinemaAccountDAL(_database).Find(username);
        if (account is null || account.PasswordHash.Length != 64)
            return null;

        // Định dạng SHA-256 hex của tài khoản mẫu trong CinemaDB.
        byte[] storedHash;
        try
        {
            storedHash = Convert.FromHexString(account.PasswordHash);
        }
        catch (FormatException)
        {
            return null;
        }
        if (!CryptographicOperations.FixedTimeEquals(storedHash, SHA256.HashData(Encoding.UTF8.GetBytes(password))))
            return null;

        return account.Role switch
        {
            "Admin" => new CinemaSession(_database, true, null),
            "KhachHang" when account.CustomerId.HasValue => new CinemaSession(_database, false, account.CustomerId),
            _ => null
        };
    }
}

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
