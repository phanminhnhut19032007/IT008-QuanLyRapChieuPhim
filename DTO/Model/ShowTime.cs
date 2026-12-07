using System;

namespace Cinema.Model
{
    public class Showtime
    {
        public string MaSuat { get; set; } = string.Empty;
        public string MaPhim { get; set; } = string.Empty;
        public string TenPhim { get; set; } = string.Empty;
        public string MaPhong { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public DateTime NgayChieu { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public decimal GiaVe { get; set; }

        // Constructor mặc định
        public Showtime() { }

        // Constructor đầy đủ tham số
        public Showtime(string maSuat, string maPhim, string maPhong, DateTime ngayChieu, TimeSpan gioBatDau, TimeSpan gioKetThuc, decimal giaVe)
        {
            MaSuat = maSuat;
            MaPhim = maPhim;
            MaPhong = maPhong;
            NgayChieu = ngayChieu;
            GioBatDau = gioBatDau;
            GioKetThuc = gioKetThuc;
            GiaVe = giaVe;
        }

        // Các thuộc tính hỗ trợ hiển thị nhanh trên UI (MovieCard / DataGridView)
        public string GioBatDauText => GioBatDau.ToString(@"hh\:mm");
        public string GioKetThucText => GioKetThuc.ToString(@"hh\:mm");
        public string GiaVeText => $"{GiaVe:N0} đ";

        public override string ToString()
        {
            return $"{GioBatDauText} - {TenPhong} ({NgayChieu:dd/MM/yyyy})";
        }
    }
}