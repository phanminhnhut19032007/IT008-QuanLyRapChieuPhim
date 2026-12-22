using System;
using System.Collections.Generic;
using System.Text;

#nullable enable annotations
namespace QuanLyRapChieuPhim.DTO
{
    public class KhachHangDTO
    {
        public int MaKH { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public int DiemTichLuy { get; set; }
        public string? DuongDanAnhDaiDien { get; set; }
        // Dữ liệu xem trước trong bộ nhớ, gồm cả ảnh cũ đọc từ SQL.
        public byte[]? AnhDaiDien { get; set; }
        public int DiemChoThuHoi { get; set; }
        public long DiemDaDung { get; set; }
        public long DiemXepHang => Math.Max(0L, DiemDaDung + DiemTichLuy - DiemChoThuHoi);
        public decimal TongChiTieu { get; set; }
        public int SoDon { get; set; }
        public int SoVe { get; set; }
        public string TenDangNhap { get; set; }
        public string TrangThai { get; set; }

        // Thuộc tính mở rộng (JOIN từ bảng TaiKhoan) dùng cho frmKhachHang
        public bool TrangThaiTaiKhoan { get; set; }

        public KhachHangDTO() { }

        public KhachHangDTO(int maKH, string hoTen, string soDienThoai, string email, int diemTichLuy, string tenDangNhap, bool trangThaiTaiKhoan = true)
        {
            MaKH = maKH;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            DiemTichLuy = diemTichLuy;
            TenDangNhap = tenDangNhap;
            TrangThaiTaiKhoan = trangThaiTaiKhoan;
        }
    }
}
