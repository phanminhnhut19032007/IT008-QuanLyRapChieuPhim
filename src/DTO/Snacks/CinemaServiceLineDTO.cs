namespace Cinema.DTO.SqlServer;

public sealed class CinemaServiceLineDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
