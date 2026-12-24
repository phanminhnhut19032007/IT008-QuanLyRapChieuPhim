namespace Cinema.DTO.SqlServer;

public sealed class CinemaServiceDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    // Đây là giá và trạng thái bán trong danh mục hiện tại. Giá của đơn đã mua được lưu riêng trong chi tiết dịch vụ.
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public bool Active { get; set; }
}
