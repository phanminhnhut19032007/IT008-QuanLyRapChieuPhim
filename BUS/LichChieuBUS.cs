
using System;
using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS
{
    public class LichChieuBUS
    {
        private static LichChieuBUS instance;

        public static LichChieuBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new LichChieuBUS();

                return instance;
            }
            private set { instance = value; }
        }

        private LichChieuBUS() { }

        // Kiểm tra nghiệp vụ lịch chiếu
        public (bool hopLe, string thongBao) KiemTraLichChieu(
            int maPhong,
            DateTime batDau,
            DateTime ketThuc,
            int? maLichChieu = null)
        {
            // Kiểm tra mã phòng
            if (maPhong <= 0)
                return (false, "Vui lòng chọn phòng chiếu!");

            // Kiểm tra thời gian
            if (ketThuc <= batDau)
                return (false, "Thời gian kết thúc không hợp lệ!");

            // Gọi DAL kiểm tra trùng lịch
            bool biTrung = LichChieuDAL.Instance
                .KiemTraTrungLichChieu(
                    maPhong,
                    batDau,
                    ketThuc,
                    maLichChieu);

            if (biTrung)
                return (false,
                    "Lịch chiếu bị trùng hoặc không đủ 15 phút dọn phòng!");

            return (true, "Lịch chiếu hợp lệ!");
        }
    }
}
