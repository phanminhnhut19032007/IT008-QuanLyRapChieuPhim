namespace Cinema.DTO.SqlServer;

public sealed class CinemaMovieDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DurationMinutes { get; set; }
    public DateTime ReleaseDate { get; set; }
    public bool StartsBeforeRelease(DateTime start) => start.Date < ReleaseDate.Date;
}
