using Cinema.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.DAL
{
    public class ShowtimeDAL
    {
        // 1. Lấy danh sách suất chiếu (có thể lọc theo Mã phim hoặc Ngày chiếu)
        public List<Showtime> GetShowtimes(string? maPhim = null, DateTime? ngayChieu = null)
        {
            string query = @"
                SELECT sc.MaSuat, sc.MaPhim, p.TenPhim, sc.MaPhong, pc.TenPhong, 
                       sc.NgayChieu, sc.GioBatDau, sc.GioKetThuc, sc.GiaVe
                FROM SUATCHIEU sc
                INNER JOIN Phim p ON sc.MaPhim = p.MaPhim
                INNER JOIN PHONGCHIEU pc ON sc.MaPhong = pc.MaPhong
                WHERE (@MaPhim IS NULL OR sc.MaPhim = @MaPhim)
                  AND (@NgayChieu IS NULL OR sc.NgayChieu = @NgayChieu)
                ORDER BY sc.NgayChieu DESC, sc.GioBatDau ASC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", string.IsNullOrWhiteSpace(maPhim) ? DBNull.Value : maPhim),
                new SqlParameter("@NgayChieu", ngayChieu.HasValue ? ngayChieu.Value.Date : DBNull.Value)
            };

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, parameters);
            return MapDataTableToList(dt);
        }

        // 2. Lấy toàn bộ suất chiếu của 1 phim (sắp xếp ngày & giờ tăng dần để hiển thị lên MovieCard)
        public List<Showtime> GetShowtimesByMovie(string maPhim)
        {
            string query = @"
                SELECT sc.MaSuat, sc.MaPhim, p.TenPhim, sc.MaPhong, pc.TenPhong, 
                       sc.NgayChieu, sc.GioBatDau, sc.GioKetThuc, sc.GiaVe
                FROM SUATCHIEU sc
                INNER JOIN Phim p ON sc.MaPhim = p.MaPhim
                INNER JOIN PHONGCHIEU pc ON sc.MaPhong = pc.MaPhong
                WHERE sc.MaPhim = @MaPhim
                ORDER BY sc.NgayChieu ASC, sc.GioBatDau ASC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new[] { new SqlParameter("@MaPhim", maPhim) });
            return MapDataTableToList(dt);
        }

        // 3. Lấy danh sách phòng chiếu đổ vào ComboBox
        public DataTable GetRooms()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT MaPhong, TenPhong FROM PHONGCHIEU ORDER BY MaPhong");
        }

        // 4. Kiểm tra trùng mã suất chiếu
        public bool ExistsId(string maSuat)
        {
            string query = "SELECT COUNT(*) FROM SUATCHIEU WHERE MaSuat = @MaSuat";
            object result = DataProvider.Instance.ExecuteScalar(query, new[] { new SqlParameter("@MaSuat", maSuat) });
            return Convert.ToInt32(result) > 0;
        }

        // 5. Kiểm tra trùng khung giờ trong cùng một phòng chiếu & ngày chiếu
        public bool IsRoomConflict(string maPhong, DateTime ngayChieu, TimeSpan start, TimeSpan end, string? ignoreMaSuat = null)
        {
            string query = @"
                SELECT COUNT(*) FROM SUATCHIEU
                WHERE MaPhong = @MaPhong
                  AND NgayChieu = @NgayChieu
                  AND (@IgnoreMaSuat IS NULL OR MaSuat <> @IgnoreMaSuat)
                  AND (@Start < GioKetThuc AND @End > GioBatDau)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@NgayChieu", ngayChieu.Date),
                new SqlParameter("@IgnoreMaSuat", string.IsNullOrWhiteSpace(ignoreMaSuat) ? DBNull.Value : ignoreMaSuat),
                new SqlParameter("@Start", start),
                new SqlParameter("@End", end)
            };

            object result = DataProvider.Instance.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        // 6. Thêm suất chiếu mới
        public bool Insert(Showtime s)
        {
            string query = @"
                INSERT INTO SUATCHIEU (MaSuat, MaPhim, MaPhong, NgayChieu, GioBatDau, GioKetThuc, GiaVe)
                VALUES (@MaSuat, @MaPhim, @MaPhong, @NgayChieu, @GioBatDau, @GioKetThuc, @GiaVe)";

            return DataProvider.Instance.ExecuteNonQuery(query, BuildParameters(s)) > 0;
        }

        // 7. Cập nhật suất chiếu
        public bool Update(Showtime s)
        {
            string query = @"
                UPDATE SUATCHIEU
                SET MaPhim = @MaPhim,
                    MaPhong = @MaPhong,
                    NgayChieu = @NgayChieu,
                    GioBatDau = @GioBatDau,
                    GioKetThuc = @GioKetThuc,
                    GiaVe = @GiaVe
                WHERE MaSuat = @MaSuat";

            return DataProvider.Instance.ExecuteNonQuery(query, BuildParameters(s)) > 0;
        }

        // 8. Xóa suất chiếu
        public bool Delete(string maSuat)
        {
            string query = "DELETE FROM SUATCHIEU WHERE MaSuat = @MaSuat";
            return DataProvider.Instance.ExecuteNonQuery(query, new[] { new SqlParameter("@MaSuat", maSuat) }) > 0;
        }

        // ================= HÀM HỖ TRỢ NỘI BỘ =================

        private static List<Showtime> MapDataTableToList(DataTable dt)
        {
            var list = new List<Showtime>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Showtime
                {
                    MaSuat = r["MaSuat"].ToString() ?? "",
                    MaPhim = r["MaPhim"].ToString() ?? "",
                    TenPhim = r["TenPhim"].ToString() ?? "",
                    MaPhong = r["MaPhong"].ToString() ?? "",
                    TenPhong = r["TenPhong"].ToString() ?? "",
                    NgayChieu = Convert.ToDateTime(r["NgayChieu"]),
                    GioBatDau = (TimeSpan)r["GioBatDau"],
                    GioKetThuc = (TimeSpan)r["GioKetThuc"],
                    GiaVe = Convert.ToDecimal(r["GiaVe"])
                });
            }
            return list;
        }

        private static SqlParameter[] BuildParameters(Showtime s) => new[]
        {
            new SqlParameter("@MaSuat", s.MaSuat),
            new SqlParameter("@MaPhim", s.MaPhim),
            new SqlParameter("@MaPhong", s.MaPhong),
            new SqlParameter("@NgayChieu", s.NgayChieu.Date),
            new SqlParameter("@GioBatDau", s.GioBatDau),
            new SqlParameter("@GioKetThuc", s.GioKetThuc),
            new SqlParameter("@GiaVe", s.GiaVe)
        };
    }
}