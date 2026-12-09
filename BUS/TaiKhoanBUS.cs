using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                return null;

            DataTable dataTable = taiKhoanDAL.LayThongTinDangNhap(tenDangNhap.Trim());
            if (dataTable.Rows.Count == 0)
                return null;

            DataRow row = dataTable.Rows[0];
            string hashTrongCSDL = Convert.ToString(row["MatKhauHash"]) ?? string.Empty;
            if (!KiemTraMatKhau(matKhau, hashTrongCSDL))
                return null;

            return new TaiKhoanDTO
            {
                TenDangNhap = Convert.ToString(row["TenDangNhap"]) ?? string.Empty,
                Quyen = Convert.ToString(row["Quyen"]) ?? string.Empty,
                MaKH = row.IsNull("MaKH") ? null : Convert.ToInt32(row["MaKH"])
            };
        }

        public void DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new ArgumentException("Không tìm thấy tài khoản đăng nhập.", nameof(tenDangNhap));
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
                throw new ArgumentException("Vui lòng nhập đầy đủ mật khẩu hiện tại, mật khẩu mới và xác nhận.");
            if (matKhauMoi.Length < 6 || matKhauMoi.Length > 128)
                throw new ArgumentException("Mật khẩu mới phải có từ 6 đến 128 ký tự.", nameof(matKhauMoi));
            if (!string.Equals(matKhauMoi, xacNhanMatKhau, StringComparison.Ordinal))
                throw new ArgumentException("Mật khẩu xác nhận không khớp.", nameof(xacNhanMatKhau));
            if (string.Equals(matKhauCu, matKhauMoi, StringComparison.Ordinal))
                throw new ArgumentException("Mật khẩu mới phải khác mật khẩu hiện tại.", nameof(matKhauMoi));

            DataTable dataTable = taiKhoanDAL.LayThongTinDangNhap(tenDangNhap.Trim());
            if (dataTable.Rows.Count == 0)
                throw new InvalidOperationException("Tài khoản không tồn tại hoặc đã bị khóa.");

            string hashCu = Convert.ToString(dataTable.Rows[0]["MatKhauHash"]) ?? string.Empty;
            if (!KiemTraMatKhau(matKhauCu, hashCu))
                throw new InvalidOperationException("Mật khẩu hiện tại không chính xác.");

            string hashMoi = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhauMoi))).ToLowerInvariant();
            if (taiKhoanDAL.CapNhatMatKhau(tenDangNhap.Trim(), hashCu, hashMoi) == 0)
                throw new InvalidOperationException("Không thể đổi mật khẩu. Tài khoản có thể đã bị thay đổi hoặc khóa.");
        }

        private static bool KiemTraMatKhau(string matKhau, string hashDaLuuHex)
        {
            byte[] hashDaLuu = Convert.FromHexString(hashDaLuuHex);
            byte[] hashNhapVao = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
            return hashDaLuu.Length == hashNhapVao.Length &&
                CryptographicOperations.FixedTimeEquals(hashDaLuu, hashNhapVao);
        }
    }
}
