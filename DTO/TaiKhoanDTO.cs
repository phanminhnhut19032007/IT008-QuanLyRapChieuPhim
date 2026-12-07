namespace QuanLyRapChieuPhim.DTO
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauHash { get; set; } = string.Empty;
        public string Quyen { get; set; } = string.Empty;
        public bool TrangThai { get; set; }
        public TaiKhoanDTO(string TenDangNhap, string MatKhauHash, string Quyen, bool TrangThai = true)
        {
            this.TenDangNhap = TenDangNhap;
            this.MatKhauHash = MatKhauHash;
            this.Quyen = Quyen;
        }
        public TaiKhoanDTO() { }
    }
    
}