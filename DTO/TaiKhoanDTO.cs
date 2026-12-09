namespace QuanLyRapChieuPhim.DTO
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauHash { get; set; } = string.Empty;
        public string Quyen { get; set; } = string.Empty;
        public bool TrangThai { get; set; }
        public int? MaKH { get; set; }
    }
}