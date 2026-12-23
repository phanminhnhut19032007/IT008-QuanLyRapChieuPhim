namespace Cinema.DTO.SqlServer;

// Mỗi món có một dòng trong đơn, số lượng cho biết khách mua bao nhiêu phần. Khi xem lại hóa đơn, dùng đơn giá lúc bán.
public sealed class CinemaServiceLineDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
