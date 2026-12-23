#nullable enable annotations

using Cinema.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public sealed class ReleaseDateConflictException(DateTime firstShowtime)
        : InvalidOperationException($"Phim đã có suất chưa hủy lúc {firstShowtime:HH:mm dd/MM/yyyy}. " +
            $"Ngày khởi chiếu phải từ {firstShowtime:dd/MM/yyyy} trở về trước.")
    {
    }

    public class MovieDAL
    {
        // Lấy thông tin phim và ghép các thể loại
        private const string SelectMovie = @"
            SELECT p.MaPhim, p.TenPhim,
                   p.ThoiLuong, p.NgayKhoiChieu,
                   p.Poster, p.TrangThai,
                   p.QuocGia, p.DoTuoi,
                   p.Trailer, p.MoTa,
                   tl.TheLoai
            FROM dbo.Phim p
            OUTER APPLY
            (
                SELECT STRING_AGG(
                    CAST(t.TenTheLoai AS NVARCHAR(MAX)),
                    N', ') AS TheLoai
                FROM dbo.Phim_TheLoai pt
                JOIN dbo.TheLoai t
                    ON pt.MaTheLoai = t.MaTheLoai
                WHERE pt.MaPhim = p.MaPhim
            ) tl";

        public Task<List<Movie>> SearchMoviesAsync(
            string keyword, string? trangThai, CancellationToken cancellation)
        {
            string query = SelectMovie + @"
                WHERE (
                    CONVERT(NVARCHAR(20), p.MaPhim) LIKE @Kw
                    OR p.TenPhim LIKE @Kw
                    OR tl.TheLoai LIKE @Kw
                )
                AND (
                    @TrangThai IS NULL
                    OR p.TrangThai = @TrangThai
                )
                ORDER BY p.MaPhim DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Kw", SqlDbType.NVarChar, -1)
                {
                    Value = $"%{keyword?.Trim()}%"
                },

                new SqlParameter("@TrangThai",
                    SqlDbType.NVarChar, 50)
                {
                    Value = string.IsNullOrWhiteSpace(trangThai)
                        ? DBNull.Value : trangThai
                }
            };

            return DataProvider.Instance.ReadAsync(query, MapRowToMovie, cancellation, parameters);
        }

        // 3. Chuyển dữ liệu SQL thành Movie DTO
        private static Movie MapRowToMovie(SqlDataReader r)
        {
            return new Movie
            {
                id = r["MaPhim"].ToString(),
                title = r["TenPhim"].ToString(),
                genre = r["TheLoai"].ToString(),
                nation = r["QuocGia"].ToString(),
                age = r["DoTuoi"].ToString(),
                duration = Convert.ToInt32(r["ThoiLuong"]),
                trailer = r["Trailer"].ToString(),
                releasedate = Convert.ToDateTime(
                    r["NgayKhoiChieu"]),
                status = r["TrangThai"].ToString(),
                pathposterfile = r["Poster"].ToString(),
                description = r["MoTa"].ToString()
            };
        }

        // 4. Thêm phim
        public bool Insert(Movie m)
        {
            return SaveMovie(m, true, out _);
        }

        // 5. Cập nhật phim
        public bool Update(Movie m, out string? previousPoster)
        {
            return SaveMovie(m, false, out previousPoster);
        }

        // 6. Lưu phim và thể loại trong cùng Transaction
        private bool SaveMovie(Movie m, bool isNew, out string? previousPoster)
        {
            previousPoster = null;
            int maPhim = 0;

            if (!isNew &&
                (!int.TryParse(m.id, out maPhim)
                || maPhim <= 0))
                return false;

            if (string.IsNullOrWhiteSpace(m.title)
                || m.title.Length > 200)
                throw new ArgumentException(
                    "Tên phim không hợp lệ!");

            if (m.duration <= 0)
                throw new ArgumentException(
                    "Thời lượng phim phải lớn hơn 0!");

            if (!m.releasedate.HasValue)
                throw new ArgumentException(
                    "Vui lòng chọn ngày khởi chiếu!");

            using var conn = new SqlConnection(
                DataProvider.Instance.GetConnectionString());

            conn.Open();

            using var transaction = conn.BeginTransaction();

            // Chỉ chặn khi dời ngày khởi chiếu muộn hơn. Giữ khóa đến khi cập nhật xong.
            if (!isNew)
            {
                using var check = new SqlCommand(@"
                    SELECT MIN(lc.ThoiGianBatDau)
                    FROM dbo.Phim AS ph WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.LichChieu AS lc WITH (HOLDLOCK) ON lc.MaPhim = ph.MaPhim
                    WHERE ph.MaPhim = @MaPhim AND ph.NgayKhoiChieu < @NgayKhoiChieu
                      AND lc.TrangThai <> N'Đã hủy'
                      AND lc.ThoiGianBatDau < @NgayKhoiChieu", conn, transaction);
                check.Parameters.Add("@MaPhim", SqlDbType.Int).Value = maPhim;
                check.Parameters.Add("@NgayKhoiChieu", SqlDbType.Date).Value = m.releasedate.Value.Date;
                if (check.ExecuteScalar() is DateTime firstShowtime)
                    throw new ReleaseDateConflictException(firstShowtime);
            }

            string query = isNew
                ? @"INSERT INTO dbo.Phim
                    (TenPhim, ThoiLuong, NgayKhoiChieu,
                     Poster, TrangThai, QuocGia,
                     DoTuoi, Trailer, MoTa)
                    VALUES
                    (@TenPhim, @ThoiLuong, @NgayKhoiChieu,
                     @Poster, @TrangThai, @QuocGia,
                     @DoTuoi, @Trailer, @MoTa);

                    SELECT CONVERT(INT, SCOPE_IDENTITY());"

                : @"UPDATE dbo.Phim
                    SET TenPhim = @TenPhim,
                        ThoiLuong = @ThoiLuong,
                        NgayKhoiChieu = @NgayKhoiChieu,
                        Poster = @Poster,
                        TrangThai = @TrangThai,
                        QuocGia = @QuocGia,
                        DoTuoi = @DoTuoi,
                        Trailer = @Trailer,
                        MoTa = @MoTa
                    OUTPUT deleted.Poster
                    WHERE MaPhim = @MaPhim
                      AND (@TrangThai <> N'Ngừng chiếu' OR NOT EXISTS (
                          SELECT 1 FROM dbo.LichChieu AS lc WITH (UPDLOCK, HOLDLOCK)
                          WHERE lc.MaPhim = @MaPhim
                            AND lc.TrangThai <> N'Đã hủy'
                            AND lc.ThoiGianKetThuc > DATEADD(HOUR, 7, GETUTCDATE())
                      ))";

            using (var cmd = new SqlCommand(
                query, conn, transaction))
            {
                AddMovieParameters(cmd, m);

                if (isNew)
                {
                    // SQL Server tự sinh mã phim
                    maPhim = Convert.ToInt32(
                        cmd.ExecuteScalar());
                }
                else
                {
                    cmd.Parameters.Add(
                        "@MaPhim", SqlDbType.Int)
                        .Value = maPhim;

                    var oldValue = cmd.ExecuteScalar();
                    if (oldValue == null)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    previousPoster = oldValue as string;
                }
            }

            // Xóa liên kết thể loại cũ của phim
            using (var cmd = new SqlCommand(
                @"DELETE FROM dbo.Phim_TheLoai
                  WHERE MaPhim = @MaPhim",
                conn, transaction))
            {
                cmd.Parameters.Add(
                    "@MaPhim", SqlDbType.Int).Value = maPhim;

                cmd.ExecuteNonQuery();
            }

            // Tách thể loại bằng dấu phẩy
            string[] genres = (m.genre ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries
                          | StringSplitOptions.TrimEntries);

            foreach (string genre in genres)
            {
                if (genre.Length > 100)
                    throw new ArgumentException(
                        "Tên thể loại quá dài!");

                string genreQuery = @"
                    DECLARE @MaTheLoai INT;

                    SELECT @MaTheLoai = MaTheLoai
                    FROM dbo.TheLoai WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenTheLoai = @TenTheLoai;

                    IF @MaTheLoai IS NULL
                    BEGIN
                        INSERT INTO dbo.TheLoai(TenTheLoai)
                        VALUES (@TenTheLoai);

                        SET @MaTheLoai =
                            CONVERT(INT, SCOPE_IDENTITY());
                    END;

                    IF NOT EXISTS (
                        SELECT 1
                        FROM dbo.Phim_TheLoai
                        WHERE MaPhim = @MaPhim
                        AND MaTheLoai = @MaTheLoai
                    )
                    BEGIN
                        INSERT INTO dbo.Phim_TheLoai
                            (MaPhim, MaTheLoai)
                        VALUES (@MaPhim, @MaTheLoai);
                    END;";

                using var cmd = new SqlCommand(
                    genreQuery, conn, transaction);

                cmd.Parameters.Add(
                    "@MaPhim", SqlDbType.Int).Value = maPhim;

                cmd.Parameters.Add(
                    "@TenTheLoai", SqlDbType.NVarChar, 100)
                    .Value = genre;

                cmd.ExecuteNonQuery();
            }

            // Chỉ lưu khi toàn bộ thao tác thành công
            transaction.Commit();

            m.id = maPhim.ToString();

            return true;
        }

        // 7. Xóa phim
        public bool Delete(string maPhim, out string? previousPoster)
        {
            previousPoster = null;
            if (!int.TryParse(maPhim, out int id)
                || id <= 0)
                return false;

            // Kiểm tra mọi suất chiếu ngay trong lệnh xóa, kể cả suất cũ và chưa bán vé.
            string query = @"DELETE FROM dbo.Phim
                             OUTPUT deleted.Poster
                             WHERE MaPhim = @MaPhim
                               AND NOT EXISTS (
                                   SELECT 1 FROM dbo.LichChieu WITH (UPDLOCK, HOLDLOCK)
                                   WHERE MaPhim = @MaPhim
                               )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", SqlDbType.Int)
                {
                    Value = id
                }
            };

            var oldValue = DataProvider.Instance.ExecuteScalar(query, parameters);
            previousPoster = oldValue as string;
            return oldValue != null;
        }

        // 8. Kiểm tra mã phim tồn tại
        public bool ExistsId(string maPhim)
        {
            if (!int.TryParse(maPhim, out int id)
                || id <= 0)
                return false;

            string query = @"SELECT COUNT(*)
                             FROM dbo.Phim
                             WHERE MaPhim = @MaPhim";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", SqlDbType.Int)
                {
                    Value = id
                }
            };

            return Convert.ToInt32(
                DataProvider.Instance.ExecuteScalar(
                    query, parameters)) > 0;
        }

        // 9. Khai báo tham số SQL
        private static void AddMovieParameters(
            SqlCommand cmd, Movie m)
        {
            cmd.Parameters.Add("@TenPhim",
                SqlDbType.NVarChar, 200).Value = m.title;

            cmd.Parameters.Add("@ThoiLuong",
                SqlDbType.Int).Value = m.duration;

            cmd.Parameters.Add("@NgayKhoiChieu",
                SqlDbType.Date).Value = m.releasedate.Value.Date;

            AddText(cmd, "@Poster",
                SqlDbType.NVarChar, 500, m.pathposterfile);

            cmd.Parameters.Add("@TrangThai",
                SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(m.status)
                    ? "Đang chiếu" : m.status;

            AddText(cmd, "@QuocGia",
                SqlDbType.NVarChar, 50, m.nation);

            AddText(cmd, "@DoTuoi",
                SqlDbType.VarChar, 10, m.age);

            AddText(cmd, "@Trailer",
                SqlDbType.NVarChar, 500, m.trailer);

            AddText(cmd, "@MoTa",
                SqlDbType.NVarChar, -1, m.description);
        }

        // 10. Xử lý các chuỗi có thể NULL
        private static void AddText(SqlCommand cmd,
            string name, SqlDbType type,
            int size, string? value)
        {
            if (size > 0 && value != null
                && value.Length > size)
                throw new ArgumentException(
                    $"Dữ liệu {name} quá dài!");

            cmd.Parameters.Add(name, type, size).Value =
                string.IsNullOrWhiteSpace(value)
                    ? DBNull.Value : value.Trim();
        }
    }
}
