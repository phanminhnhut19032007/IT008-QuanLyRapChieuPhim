using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class DichVuBUS
{
    private readonly DichVuDAL _services;
    internal DichVuBUS(SqlCinemaDatabase database) => _services = new(database);

    public static IReadOnlyList<string> Categories { get; } = ["Đồ ăn", "Đồ uống", "Combo", "Khác"];
    public bool SupportsDetails => _services.SupportsDetails;

    public static string InferCategory(string name)
    {
        string text = name.ToLowerInvariant();
        if (text.Contains("combo")) return "Combo";
        if (text.Contains("bắp") || text.Contains("popcorn")) return "Đồ ăn";
        if (new[] { "nước", "trà ", "cola", "pepsi", "soda", "water" }.Any(text.Contains))
            return "Đồ uống";
        return "Khác";
    }

    public List<CinemaServiceDTO> GetAll()
    {
        var rows = _services.GetAll(onlyActive: false);
        foreach (var row in rows)
            if (string.IsNullOrWhiteSpace(row.Category)) row.Category = InferCategory(row.Name);
        return rows;
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Hãy chọn món cần xóa.");
        if (SqlCinemaDatabase.WithMessage(() => _services.Delete(id)) == 0)
            throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
    }

    public int Save(CinemaServiceDTO service)
    {
        service.Name = service.Name.Trim();
        service.ImagePath = service.ImagePath?.Trim();
        service.Description = service.Description.Trim();
        if (string.IsNullOrWhiteSpace(service.Category)) service.Category = InferCategory(service.Name);
        if (service.Id < 0 || service.Name.Length is < 1 or > 100 || service.ImagePath?.Length > 500)
            throw new ArgumentException("Tên dịch vụ cần 1–100 ký tự. Đường dẫn ảnh tối đa 500 ký tự.");
        CinemaValidation.CheckMoney(service.Price, 0, "Đơn giá");
        if (!Categories.Contains(service.Category) || service.Description.Length > 500)
            throw new ArgumentException("Chọn loại dịch vụ hợp lệ và nhập mô tả tối đa 500 ký tự.");
        if (!SupportsDetails && (service.Description.Length > 0 || service.Category != InferCategory(service.Name)))
            throw new InvalidOperationException("Cần chạy Database/Migrations/CinemaDB_DichVu.sql để lưu loại và mô tả.");
        int id = SqlCinemaDatabase.WithMessage(() => _services.Save(service));
        if (id == 0)
            throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
        return id;
    }
}
