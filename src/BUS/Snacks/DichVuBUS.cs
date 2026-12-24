#nullable enable annotations
using Cinema.BUS.Imaging;
using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class DichVuBUS
{
    private readonly DichVuDAL _services;
    private readonly SqlCinemaDatabase _database;
    internal DichVuBUS(SqlCinemaDatabase database)
    {
        _database = database;
        _services = new(database);
    }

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
        // Admin cần thấy cả món ngừng bán để có thể mở bán lại. Chỉ suy ra loại từ tên khi dữ liệu chưa có loại.
        var rows = _services.GetAll(onlyActive: false);
        foreach (var row in rows)
            if (string.IsNullOrWhiteSpace(row.Category)) row.Category = InferCategory(row.Name);
        return rows;
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Hãy chọn món cần xóa.");
        var deleted = SqlCinemaDatabase.WithMessage(() => _services.Delete(id));
        if (deleted.Id == 0)
            throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
        // Chỉ yêu cầu dọn ảnh sau khi xóa món thành công để món bị từ chối xóa vẫn còn ảnh.
        ImageStorage.Cleanup(ImageFolder.Snacks, deleted.PreviousImage, null, _database);
    }

    public int Save(CinemaServiceDTO service, ImageUpload? picture = null)
    {
        // Chuẩn hóa dữ liệu trước khi kiểm tra độ dài, loại và đơn giá để không lưu tên chỉ gồm khoảng trắng.
        service.Name = service.Name.Trim();
        service.ImagePath = service.ImagePath?.Trim();
        service.Description = service.Description.Trim();
        if (string.IsNullOrWhiteSpace(service.Category)) service.Category = InferCategory(service.Name);
        if (service.Id < 0 || service.Name.Length is < 1 or > 100 || service.ImagePath?.Length > 500)
            throw new ArgumentException("Tên dịch vụ cần 1–100 ký tự. Đường dẫn ảnh tối đa 500 ký tự.");
        CinemaValidation.CheckMoney(service.Price, 0, "Đơn giá");
        if (!Categories.Contains(service.Category) || service.Description.Length > 500)
            throw new ArgumentException("Chọn loại dịch vụ hợp lệ và nhập mô tả tối đa 500 ký tự.");
        // Nếu bảng cũ thiếu cột, báo rõ khi không thể lưu đủ nội dung thay vì âm thầm bỏ loại hoặc mô tả vừa nhập.
        if (!SupportsDetails && (service.Description.Length > 0 || service.Category != InferCategory(service.Name)))
            throw new InvalidOperationException(
                "Chưa thể lưu loại và mô tả. Hãy nhờ quản trị viên kiểm tra hai cột LoaiDichVu và MoTa trong bảng dbo.DichVu.");
        int Persist()
        {
            var saved = SqlCinemaDatabase.WithMessage(() => _services.Save(service));
            if (saved.Id == 0) throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
            // Chỉ xem xét dọn ảnh cũ sau khi DAL đã ghi đường dẫn mới và trả về ảnh trước khi cập nhật.
            ImageStorage.Cleanup(ImageFolder.Snacks, saved.PreviousImage, service.ImagePath, _database);
            return saved.Id;
        }

        if (picture == null) return Persist();
        string? previous = service.ImagePath;
        int result = 0;
        try
        {
            // Lưu ảnh vào thư mục bắp nước rồi chuyển đường dẫn cho DAL. Dữ liệu ảnh không nằm trong dòng dịch vụ.
            ImageStorage.Save(ImageFolder.Snacks, picture.Extension, picture.Data, reference =>
            {
                service.ImagePath = reference;
                result = Persist();
            });
            return result;
        }
        catch
        {
            // Nếu lưu thất bại, trả DTO về đường dẫn trước đó và chuyển lỗi lên form.
            service.ImagePath = previous;
            throw;
        }
    }
}
