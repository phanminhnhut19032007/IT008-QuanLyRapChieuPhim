using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class TaiKhoanDAL
    {
        private readonly Provider provider = new Provider();

        public DataTable LayThongTinDangNhap(string tenDangNhap)
        {
            const string query = @"
                SELECT tk.TenDangNhap, tk.MatKhauHash, tk.Quyen, kh.MaKH
                FROM dbo.TaiKhoan AS tk
                LEFT JOIN dbo.KhachHang AS kh ON kh.TenDangNhap = tk.TenDangNhap
                WHERE tk.TenDangNhap = @TenDangNhap
                    AND tk.TrangThai = 1
                    AND (
                        tk.Quyen = N'Admin'
                        OR (tk.Quyen = N'KhachHang' AND kh.MaKH IS NOT NULL AND kh.TrangThai = 1)
                    );";

            return provider.Select(
                CommandType.Text,
                query,
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap });
        }

        public int CapNhatMatKhau(string tenDangNhap, string hashCu, string hashMoi)
        {
            const string query = @"
                UPDATE dbo.TaiKhoan
                SET MatKhauHash = @HashMoi
                WHERE TenDangNhap = @TenDangNhap
                    AND MatKhauHash = @HashCu
                    AND TrangThai = 1;";

            return provider.ExecuteNonQuery(
                CommandType.Text,
                query,
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap },
                new SqlParameter("@HashCu", SqlDbType.VarChar, 256) { Value = hashCu },
                new SqlParameter("@HashMoi", SqlDbType.VarChar, 256) { Value = hashMoi });
        }
    }
}
