using Cinema.DAL.SqlServer;
using Cinema.DTO.SqlServer;

namespace Cinema.BUS.SqlServer;

public sealed class DichVuBUS
{
    private readonly DichVuDAL _services;
    internal DichVuBUS(SqlCinemaDatabase database) => _services = new(database);

    public List<CinemaServiceDTO> GetAll() => _services.GetAll(onlyActive: false);

    public void Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Hãy chọn món cần xóa.");
        if (SqlCinemaDatabase.WithMessage(() => _services.Delete(id)) == 0)
            throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
    }

    public void Save(CinemaServiceDTO service)
    {
        service.Name = service.Name.Trim();
        service.ImagePath = string.IsNullOrWhiteSpace(service.ImagePath) ? null : service.ImagePath.Trim();
        if (service.Id < 0 || service.Name.Length is < 1 or > 100 || service.ImagePath?.Length > 500)
            throw new ArgumentException("Tên dịch vụ cần 1–100 ký tự. Đường dẫn ảnh tối đa 500 ký tự.");
        CinemaValidation.CheckMoney(service.Price, 0, "Đơn giá");
        if (SqlCinemaDatabase.WithMessage(() => _services.Save(service)) == 0)
            throw new InvalidOperationException("Dịch vụ không còn tồn tại.");
    }
}
