namespace Cinema.DTO.SqlServer;

public sealed class CinemaSeatDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Surcharge { get; set; }
    public decimal Price { get; set; }
    public bool Sold { get; set; }
}
