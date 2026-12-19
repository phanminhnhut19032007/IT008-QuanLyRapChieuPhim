using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyRapChieuPhim.DTO
{
    public class GheDTO
    {
        public int MaGhe { get; set; }
        public string TenGhe { get; set; }
        public string LoaiGhe { get; set; }
        public decimal PhuThu { get; set; }
        public decimal GiaVeCoBan { get; set; }
        public decimal GiaVe { get; set; }
        public bool DaDat { get; set; }
    }
}
