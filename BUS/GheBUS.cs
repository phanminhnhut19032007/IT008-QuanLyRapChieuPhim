
using System;
using System.Collections.Generic;
using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;

namespace QuanLyRapChieuPhim.BUS
{
    public class GheBUS
    {
        private static GheBUS instance;

        public static GheBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new GheBUS();

                return instance;
            }
            private set { instance = value; }
        }

        private GheBUS() { }

        // Lấy danh sách ghế theo suất chiếu
        public List<GheDTO> LayDanhSachGheTheoSuatChieu(
            int maLichChieu)
        {
            // Kiểm tra mã lịch chiếu
            if (maLichChieu <= 0)
            {
                throw new ArgumentException(
                    "Mã lịch chiếu không hợp lệ!");
            }

            return GheDAL.Instance
                .LayDanhSachGheTheoSuatChieu(maLichChieu);
        }
    }
}
