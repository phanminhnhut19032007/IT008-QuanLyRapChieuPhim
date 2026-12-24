using System.Data;
using Microsoft.Data.SqlClient;

#nullable enable annotations
namespace QuanLyRapChieuPhim.DAL
{
    public class KhachHangDAL
    {
        private readonly Provider provider = new Provider();

        public DataTable LayThongTinCaNhan(int maKH)
        {
            const string query = @"
                SELECT
                    kh.MaKH,
                    kh.HoTen,
                    kh.NgaySinh,
                    kh.SoDienThoai,
                    kh.Email,
                    kh.DiemTichLuy,
                    kh.TenDangNhap,
                    tk.TrangThai AS TrangThaiTaiKhoan,
                    kh.DuongDanAnhDaiDien,
                    CASE WHEN kh.DuongDanAnhDaiDien IS NULL THEN kh.AnhDaiDien END AS AnhDaiDien,
                    kh.DiemChoThuHoi, hd.DiemDaDung, hd.SoDon, hd.TongChiTieu,
                    (SELECT COUNT(*) FROM dbo.Ve v JOIN dbo.HoaDon h ON h.MaHoaDon = v.MaHoaDon
                     WHERE h.MaKH = kh.MaKH AND h.TrangThaiThanhToan = N'Đã thanh toán') AS SoVe
                FROM dbo.KhachHang AS kh
                CROSS APPLY (
                    SELECT COUNT(*) AS SoDon, ISNULL(SUM(h.TongTien), 0) AS TongChiTieu,
                           ISNULL(SUM(CONVERT(BIGINT, h.DiemDaDung)), 0) AS DiemDaDung
                    FROM dbo.HoaDon h
                    WHERE h.MaKH = kh.MaKH AND h.TrangThaiThanhToan = N'Đã thanh toán'
                ) hd
                LEFT JOIN dbo.TaiKhoan AS tk ON tk.TenDangNhap = kh.TenDangNhap
                WHERE kh.MaKH = @MaKH;";

            return provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@MaKH", SqlDbType.Int) { Value = maKH });
        }

        public DataTable LayDanhSachKhachHang(string tuKhoa, string trangThai)
        {
            const string query = @"
                SELECT
                    kh.MaKH,
                    kh.HoTen,
                    kh.SoDienThoai,
                    kh.Email,
                    kh.DiemTichLuy,
                    tk.TenDangNhap,
                    tk.TrangThai AS TrangThaiTaiKhoan,
                    CASE
                        WHEN tk.TenDangNhap IS NULL THEN N'Chưa có tài khoản'
                        WHEN tk.TrangThai = 1 THEN N'Hoạt động'
                        ELSE N'Bị khóa'
                    END AS TrangThai
                FROM dbo.KhachHang AS kh
                LEFT JOIN dbo.TaiKhoan AS tk ON tk.TenDangNhap = kh.TenDangNhap AND tk.Quyen = N'KhachHang'
                WHERE
                    (@TuKhoa = N'' OR kh.HoTen LIKE N'%' + @TuKhoa + N'%' OR kh.SoDienThoai LIKE N'%' + @TuKhoa + N'%')
                    AND (
                        @TrangThai = N'Tất cả'
                        OR (@TrangThai = N'Hoạt động' AND tk.TrangThai = 1)
                        OR (@TrangThai = N'Bị khóa' AND tk.TrangThai = 0)
                    )
                ORDER BY kh.MaKH DESC;";

            return provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100) { Value = tuKhoa },
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 20) { Value = trangThai });
        }

        public bool SoDienThoaiDaTonTai(int maKH, string soDienThoai)
        {
            const string query = @"
                SELECT CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM dbo.KhachHang
                    WHERE SoDienThoai = @SoDienThoai AND MaKH <> @MaKH
                ) THEN 1 ELSE 0 END AS BIT) AS DaTonTai;";

            DataTable dataTable = provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 15) { Value = soDienThoai },
                new SqlParameter("@MaKH", SqlDbType.Int) { Value = maKH });

            return Convert.ToBoolean(dataTable.Rows[0]["DaTonTai"]);
        }

        public int CapNhatThongTinCaNhan(int maKH, string hoTen, DateTime? ngaySinh, string soDienThoai, string email,
            bool doiAnh, string? duongDanAnhDaiDien, out string? previousAvatar)
        {
            const string query = @"
                UPDATE dbo.KhachHang
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DuongDanAnhDaiDien = CASE WHEN @DoiAnh = 1 THEN @DuongDanAnh ELSE DuongDanAnhDaiDien END,
                    AnhDaiDien = CASE WHEN @DoiAnh = 1 THEN NULL ELSE AnhDaiDien END
                OUTPUT deleted.DuongDanAnhDaiDien
                WHERE MaKH = @MaKH;";

            var result = provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@MaKH", SqlDbType.Int) { Value = maKH },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = hoTen },
                new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = (object?)ngaySinh ?? DBNull.Value },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 15) { Value = soDienThoai },
                new SqlParameter("@DoiAnh", SqlDbType.Bit) { Value = doiAnh },
                new SqlParameter("@DuongDanAnh", SqlDbType.NVarChar, 500) { Value = (object?)duongDanAnhDaiDien ?? DBNull.Value },
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = string.IsNullOrEmpty(email) ? DBNull.Value : email });
            previousAvatar = result.Rows.Count == 1 ? result.Rows[0][0] as string : null;
            return result.Rows.Count;
        }

        public int DoiTrangThaiTaiKhoan(int maKH, string tenDangNhap, bool trangThaiCu)
        {
            // Chỉ đổi nếu khách vẫn liên kết đúng tài khoản và trạng thái chưa thay đổi.
            const string query = @"
                UPDATE tk
                SET TrangThai = @TrangThaiMoi
                FROM dbo.TaiKhoan AS tk
                JOIN dbo.KhachHang AS kh WITH (HOLDLOCK) ON kh.TenDangNhap = tk.TenDangNhap
                WHERE kh.MaKH = @MaKH AND tk.TenDangNhap = @TenDangNhap
                  AND tk.Quyen = N'KhachHang' AND tk.TrangThai = @TrangThaiCu;";

            return provider.ExecuteNonQuery(
                CommandType.Text,
                query,
                new SqlParameter("@MaKH", SqlDbType.Int) { Value = maKH },
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap },
                new SqlParameter("@TrangThaiCu", SqlDbType.Bit) { Value = trangThaiCu },
                new SqlParameter("@TrangThaiMoi", SqlDbType.Bit) { Value = !trangThaiCu });
        }
    }
}
