namespace Cinema.DTO.SqlServer;

public sealed class CinemaAccountDTO
{
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";
    public int? CustomerId { get; set; }
}
