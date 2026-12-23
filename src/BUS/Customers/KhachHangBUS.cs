using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Cinema.BUS.Imaging;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

#nullable enable annotations
namespace QuanLyRapChieuPhim.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL khachHangDAL = new KhachHangDAL();

        public KhachHangDTO? LayThongTinCaNhan(int maKH)
        {
            if (maKH <= 0)
                throw new ArgumentOutOfRangeException(nameof(maKH), "Mã khách hàng phải lớn hơn 0.");

            DataTable dataTable = khachHangDAL.LayThongTinCaNhan(maKH);
            if (dataTable.Rows.Count == 0)
                return null;

            DataRow row = dataTable.Rows[0];
            string? duongDan = row["DuongDanAnhDaiDien"] as string;
            return new KhachHangDTO
            {
                MaKH = Convert.ToInt32(row["MaKH"]),
                HoTen = Convert.ToString(row["HoTen"]) ?? string.Empty,
                NgaySinh = row.IsNull("NgaySinh") ? null : Convert.ToDateTime(row["NgaySinh"]),
                SoDienThoai = Convert.ToString(row["SoDienThoai"]) ?? string.Empty,
                Email = Convert.ToString(row["Email"]) ?? string.Empty,
                DiemTichLuy = Convert.ToInt32(row["DiemTichLuy"]),
                DuongDanAnhDaiDien = duongDan,
                AnhDaiDien = duongDan == null ? row["AnhDaiDien"] as byte[] : ImageStorage.ReadAvatar(duongDan),
                DiemChoThuHoi = Convert.ToInt32(row["DiemChoThuHoi"]),
                DiemDaDung = Convert.ToInt64(row["DiemDaDung"]),
                TongChiTieu = Convert.ToDecimal(row["TongChiTieu"]),
                SoDon = Convert.ToInt32(row["SoDon"]),
                SoVe = Convert.ToInt32(row["SoVe"]),
                TenDangNhap = Convert.ToString(row["TenDangNhap"]) ?? string.Empty,
                TrangThaiTaiKhoan = !row.IsNull("TrangThaiTaiKhoan") && Convert.ToBoolean(row["TrangThaiTaiKhoan"])
            };
        }

        public List<KhachHangDTO> LayDanhSachKhachHang()
        {
            return TimKiemKhachHang(string.Empty, "Tất cả");
        }

        public List<KhachHangDTO> TimKiemKhachHang(string tuKhoa, string trangThai)
        {
            tuKhoa = tuKhoa?.Trim() ?? string.Empty;
            if (tuKhoa.Length > 100)
                throw new ArgumentException("Từ khóa tìm kiếm không được vượt quá 100 ký tự.", nameof(tuKhoa));

            if (trangThai != "Tất cả" && trangThai != "Hoạt động" && trangThai != "Bị khóa")
                throw new ArgumentException("Trạng thái lọc không hợp lệ.", nameof(trangThai));

            DataTable dataTable = khachHangDAL.LayDanhSachKhachHang(tuKhoa, trangThai);
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>(dataTable.Rows.Count);

            foreach (DataRow row in dataTable.Rows)
            {
                danhSach.Add(new KhachHangDTO
                {
                    MaKH = Convert.ToInt32(row["MaKH"]),
                    HoTen = Convert.ToString(row["HoTen"]) ?? string.Empty,
                    SoDienThoai = Convert.ToString(row["SoDienThoai"]) ?? string.Empty,
                    Email = Convert.ToString(row["Email"]) ?? string.Empty,
                    DiemTichLuy = Convert.ToInt32(row["DiemTichLuy"]),
                    TenDangNhap = Convert.ToString(row["TenDangNhap"]) ?? string.Empty,
                    TrangThaiTaiKhoan = !row.IsNull("TrangThaiTaiKhoan") && Convert.ToBoolean(row["TrangThaiTaiKhoan"]),
                    TrangThai = Convert.ToString(row["TrangThai"]) ?? string.Empty
                });
            }

            return danhSach;
        }

        public void CapNhatThongTinCaNhan(KhachHangDTO khachHang, bool doiAnh)
        {
            ArgumentNullException.ThrowIfNull(khachHang);
            if (khachHang.MaKH <= 0)
                throw new ArgumentOutOfRangeException(nameof(khachHang.MaKH), "Mã khách hàng không hợp lệ.");

            string hoTen = khachHang.HoTen?.Trim() ?? string.Empty;
            string soDienThoai = khachHang.SoDienThoai?.Trim() ?? string.Empty;
            string email = khachHang.Email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(hoTen) || hoTen.Length > 100)
                throw new ArgumentException("Họ tên không được để trống và tối đa 100 ký tự.", nameof(khachHang));

            if (!Regex.IsMatch(soDienThoai, @"^\+?[0-9]{9,14}$"))
                throw new ArgumentException("Số điện thoại phải gồm 9–14 chữ số, có thể bắt đầu bằng dấu +.", nameof(khachHang));

            if (khachHang.NgaySinh.HasValue && khachHang.NgaySinh.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại.", nameof(khachHang));

            if (email.Length > 100)
                throw new ArgumentException("Email không được vượt quá 100 ký tự.", nameof(khachHang));

            if (email.Length > 0)
            {
                try
                {
                    MailAddress emailAddress = new MailAddress(email);
                    if (!string.Equals(emailAddress.Address, email, StringComparison.OrdinalIgnoreCase))
                        throw new FormatException();
                }
                catch (FormatException ex)
                {
                    throw new ArgumentException("Email không đúng định dạng.", nameof(khachHang), ex);
                }
            }

            if (doiAnh && khachHang.AnhDaiDien is { Length: > 262144 })
                throw new ArgumentException("Ảnh đại diện sau khi thu nhỏ phải dưới 256 KB.");

            if (khachHangDAL.SoDienThoaiDaTonTai(khachHang.MaKH, soDienThoai))
                throw new InvalidOperationException("Số điện thoại này đã được sử dụng bởi khách hàng khác.");

            string? previousAvatar = null;
            void Luu(string? duongDan)
            {
                int count = khachHangDAL.CapNhatThongTinCaNhan(khachHang.MaKH, hoTen, khachHang.NgaySinh?.Date,
                    soDienThoai, email, doiAnh, duongDan, out previousAvatar);
                if (count == 0)
                    throw new InvalidOperationException("Không tìm thấy khách hàng để cập nhật.");
            }

            if (doiAnh && khachHang.AnhDaiDien is byte[] anh)
                khachHang.DuongDanAnhDaiDien = ImageStorage.Save(ImageFolder.Avatars, ".jpg", anh, Luu);
            else
            {
                Luu(null);
                if (doiAnh) khachHang.DuongDanAnhDaiDien = null;
            }
            if (doiAnh) ImageStorage.Cleanup(ImageFolder.Avatars, previousAvatar, khachHang.DuongDanAnhDaiDien);
        }

        public bool ThuDoiTrangThaiTaiKhoan(int maKH, string tenDangNhap, bool trangThaiCu)
        {
            if (maKH <= 0)
                throw new ArgumentOutOfRangeException(nameof(maKH), "Mã khách hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(tenDangNhap) || tenDangNhap.Length > 50)
                throw new ArgumentException("Tên đăng nhập không hợp lệ.", nameof(tenDangNhap));

            return khachHangDAL.DoiTrangThaiTaiKhoan(maKH, tenDangNhap, trangThaiCu) == 1;
        }
    }
}
