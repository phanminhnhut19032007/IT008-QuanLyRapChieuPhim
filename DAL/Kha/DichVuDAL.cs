using System.Data;
using Cinema.DTO.SqlServer;
using Microsoft.Data.SqlClient;
using static Cinema.DAL.SqlServer.SqlCinemaDatabase;

namespace Cinema.DAL.SqlServer;

public sealed class DichVuDAL(SqlCinemaDatabase database)
{
    public List<CinemaServiceDTO> GetAll(bool onlyActive) => database.Read("""
        SELECT MaDichVu, TenDichVu, DonGia, HinhAnh, TrangThai
        FROM dbo.DichVu
        WHERE @ChiDangBan = 0 OR TrangThai = 1
        ORDER BY TenDichVu, MaDichVu;
        """, r => new CinemaServiceDTO
        {
            Id = r.GetInt32(0), Name = r.GetString(1), Price = r.GetDecimal(2),
            ImagePath = r.IsDBNull(3) ? null : r.GetString(3), Active = r.GetBoolean(4)
        }, new SqlParameter("@ChiDangBan", SqlDbType.Bit) { Value = onlyActive });

    public int Delete(int id)
    {
        try
        {
            return database.Execute("DELETE FROM dbo.DichVu WHERE MaDichVu = @Id;", Int("@Id", id));
        }
        catch (SqlException error) when (error.Number == 547)
        {
            throw new InvalidOperationException(
                "Món này đã có trong hóa đơn. Bạn có thể bỏ chọn Đang bán để ngừng bán.", error);
        }
    }

    public int Save(CinemaServiceDTO service) => database.Execute(service.Id == 0 ? """
        INSERT INTO dbo.DichVu (TenDichVu, DonGia, HinhAnh, TrangThai)
        VALUES (@Ten, @Gia, @Anh, @TrangThai);
        """ : """
        UPDATE dbo.DichVu SET TenDichVu = @Ten, DonGia = @Gia, HinhAnh = @Anh, TrangThai = @TrangThai
        WHERE MaDichVu = @MaDichVu;
        """, Int("@MaDichVu", service.Id), Text("@Ten", 100, service.Name),
        Money("@Gia", service.Price), Text("@Anh", 500, service.ImagePath),
        new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = service.Active });
}
