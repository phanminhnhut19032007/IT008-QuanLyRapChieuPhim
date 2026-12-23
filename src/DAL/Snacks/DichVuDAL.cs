using System.Data;
using Cinema.DTO.SqlServer;
using Microsoft.Data.SqlClient;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class DichVuDAL(SqlCinemaDatabase database)
{
    private bool? _supportsDetails;
    // Kiểm tra một lần cho đối tượng DAL này để dùng đúng danh sách cột khi đọc và ghi trên các bản database khác nhau.
    public bool SupportsDetails => _supportsDetails ??= database.Read("""
        SELECT CASE WHEN COL_LENGTH('dbo.DichVu', 'LoaiDichVu') IS NOT NULL
            AND COL_LENGTH('dbo.DichVu', 'MoTa') IS NOT NULL THEN 1 ELSE 0 END;
        """, r => r.GetInt32(0) == 1).Single();

    // Khi đặt vé, onlyActive lọc ngay tại SQL để khách chỉ chọn được món đang bán. Admin tải cả danh mục.
    public List<CinemaServiceDTO> GetAll(bool onlyActive)
    {
        // The booking screen only needs the original five columns.
        var details = !onlyActive && SupportsDetails ? ", LoaiDichVu, MoTa" : ", NULL, NULL";
        return database.Read($"""
        SELECT MaDichVu, TenDichVu, DonGia, HinhAnh, TrangThai{details}
        FROM dbo.DichVu
        WHERE @ChiDangBan = 0 OR TrangThai = 1
        ORDER BY TenDichVu, MaDichVu;
        """, r => new CinemaServiceDTO
        {
            Id = r.GetInt32(0), Name = r.GetString(1), Price = r.GetDecimal(2),
            ImagePath = r.IsDBNull(3) ? null : r.GetString(3), Active = r.GetBoolean(4),
            Category = r.IsDBNull(5) ? "" : r.GetString(5),
            Description = r.IsDBNull(6) ? "" : r.GetString(6)
        }, new SqlParameter("@ChiDangBan", SqlDbType.Bit) { Value = onlyActive });
    }

    public (int Id, string PreviousImage) Delete(int id)
    {
        try
        {
            return database.Read("""
                DELETE FROM dbo.DichVu OUTPUT deleted.MaDichVu, deleted.HinhAnh WHERE MaDichVu = @Id;
                """, r => (r.GetInt32(0), r[1] as string), Int("@Id", id)).SingleOrDefault();
        }
        // Khóa ngoại từ chi tiết hóa đơn chặn việc xóa món đã bán. Ngừng bán sẽ giữ liên kết với các đơn cũ.
        catch (SqlException error) when (error.Number == 547)
        {
            throw new InvalidOperationException(
                "Món này đã có trong hóa đơn. Bạn có thể bỏ chọn Đang bán để ngừng bán.", error);
        }
    }

    public (int Id, string PreviousImage) Save(CinemaServiceDTO service)
    {
        var columns = SupportsDetails ? ", LoaiDichVu, MoTa" : "";
        var values = SupportsDetails ? ", @Loai, @MoTa" : "";
        var changes = SupportsDetails ? ", LoaiDichVu = @Loai, MoTa = @MoTa" : "";
        // Mã 0 tạo món mới và lấy mã vừa sinh. Khi cập nhật, OUTPUT trả cả đường dẫn ảnh cũ để BUS xử lý sau khi lưu.
        return database.Read(service.Id == 0 ? $"""
            INSERT INTO dbo.DichVu (TenDichVu, DonGia, HinhAnh, TrangThai{columns})
            VALUES (@Ten, @Gia, @Anh, @TrangThai{values});
            SELECT CONVERT(int, SCOPE_IDENTITY()), NULL;
            """ : $"""
            UPDATE dbo.DichVu SET TenDichVu = @Ten, DonGia = @Gia, HinhAnh = @Anh, TrangThai = @TrangThai{changes}
            OUTPUT inserted.MaDichVu, deleted.HinhAnh
            WHERE MaDichVu = @MaDichVu;
            """, r => (r.GetInt32(0), r[1] as string), Int("@MaDichVu", service.Id), Text("@Ten", 100, service.Name),
            Money("@Gia", service.Price), Text("@Anh", 500, service.ImagePath),
            Text("@Loai", 30, service.Category), Text("@MoTa", 500, service.Description),
            new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = service.Active }).SingleOrDefault();
    }
}
