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

    public sealed class MovieDurationConflictException(string message, Exception? cause = null)
        : InvalidOperationException(message, cause);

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
                    OUTPUT deleted.Poster, deleted.ThoiLuong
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

                    int oldDuration;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return false;
                        previousPoster = reader.IsDBNull(0) ? null : reader.GetString(0);
                        oldDuration = reader.GetInt32(1);
                    }
                    if (oldDuration != m.duration)
                        UpdateShowtimeEnds(conn, transaction, maPhim, m.duration);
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

        // Phim đã được khóa bởi UPDATE. Giữ khóa trên lịch và vé tới khi lưu xong cả thể loại.
        private static void UpdateShowtimeEnds(SqlConnection conn, SqlTransaction transaction,
            int movieId, int duration)
        {
            const string sql = """
                DECLARE @Lich TABLE (Id int PRIMARY KEY, BatDau datetime, KetThuc datetime);
                INSERT @Lich
                SELECT MaLichChieu, ThoiGianBatDau, ThoiGianKetThuc
                FROM dbo.LichChieu WITH (UPDLOCK, HOLDLOCK)
                WHERE MaPhim = @MaPhim AND TrangThai <> N'Đã hủy'
                  AND ThoiGianKetThuc > DATEADD(HOUR, 7, GETUTCDATE());

                DECLARE @HienTai datetime = DATEADD(HOUR, 7, GETUTCDATE());
                DECLARE @CanhBao nvarchar(250);
                SELECT TOP (1) @CanhBao = CONCAT(N'Không thể đổi thời lượng phim. Suất #', l.Id,
                    N' lúc ', CONVERT(char(5), l.BatDau, 108), N' ', CONVERT(char(10), l.BatDau, 103),
                    CASE WHEN l.BatDau <= @HienTai THEN N' đang chiếu.' ELSE N' đã bán vé.' END)
                FROM @Lich l
                WHERE l.KetThuc > @HienTai AND (l.BatDau <= @HienTai OR EXISTS (
                    SELECT 1 FROM dbo.Ve v WITH (UPDLOCK, HOLDLOCK) WHERE v.MaLichChieu = l.Id))
                ORDER BY l.BatDau, l.Id;

                IF @CanhBao IS NOT NULL
                BEGIN
                    SELECT @CanhBao;
                    RETURN;
                END;

                -- Trigger chống trùng lịch kiểm tra toàn bộ giờ mới, kể cả khoảng dọn phòng.
                UPDATE lc SET ThoiGianKetThuc = DATEADD(MINUTE, @ThoiLuong, l.BatDau)
                FROM dbo.LichChieu lc JOIN @Lich l ON l.Id = lc.MaLichChieu
                WHERE l.BatDau > @HienTai;
                """;
            using var cmd = new SqlCommand(sql, conn, transaction);
            cmd.Parameters.Add("@MaPhim", SqlDbType.Int).Value = movieId;
            cmd.Parameters.Add("@ThoiLuong", SqlDbType.Int).Value = duration;
            try
            {
                if (cmd.ExecuteScalar() is string warning)
                    throw new MovieDurationConflictException(warning);
            }
            catch (SqlException ex) when (ex.Number is 50001 or 517 or 1205)
            {
                throw new MovieDurationConflictException(ex.Number switch
                {
                    50001 => "Thời lượng mới làm trùng lịch hoặc không đủ 15 phút dọn phòng. Hãy điều chỉnh lịch chiếu trước.",
                    517 => "Thời lượng mới làm giờ kết thúc vượt phạm vi ngày giờ cho phép.",
                    _ => "Lịch chiếu đang được cập nhật. Hãy tải lại và thử lại."
                }, ex);
            }
        }

        // 7. Xem trước và kiểm tra lại toàn bộ lịch của phim khi xác nhận xóa.
        public MovieDeletionPlan? PreviewDelete(int id)
        {
            using var conn = new SqlConnection(DataProvider.Instance.GetConnectionString());
            conn.Open();
            return ReadDeletePlan(id, conn, null);
        }

        private static MovieDeletionPlan? ReadDeletePlan(int id, SqlConnection conn, SqlTransaction? transaction)
        {
            const string sql = @"
                SELECT p.TenPhim, lc.MaLichChieu,
                       CASE WHEN lc.TrangThai = N'Đã hủy' THEN 1
                            WHEN lc.ThoiGianKetThuc <= DATEADD(HOUR, 7, GETUTCDATE()) THEN 2
                            ELSE 0 END,
                       (SELECT COUNT(*) FROM dbo.Ve AS v WHERE v.MaLichChieu = lc.MaLichChieu)
                FROM dbo.Phim AS p
                LEFT JOIN dbo.LichChieu AS lc ON lc.MaPhim = p.MaPhim
                WHERE p.MaPhim = @MaPhim
                ORDER BY lc.MaLichChieu;";
            using var cmd = new SqlCommand(sql, conn, transaction);
            cmd.Parameters.Add("@MaPhim", SqlDbType.Int).Value = id;
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            string title = reader.GetString(0);
            var ids = new List<int>();
            int cancelled = 0, ended = 0, active = 0, tickets = 0;
            do
            {
                if (reader.IsDBNull(1)) continue; // Phim chưa có lịch.
                ids.Add(reader.GetInt32(1));
                switch (reader.GetInt32(2))
                {
                    case 1: cancelled++; break;
                    case 2: ended++; break;
                    default: active++; break;
                }
                tickets += reader.GetInt32(3);
            } while (reader.Read());

            return new MovieDeletionPlan(id, title, string.Join(",", ids), cancelled, ended, active, tickets);
        }

        public bool Delete(MovieDeletionPlan confirmed, out string? previousPoster)
        {
            previousPoster = null;
            if (!confirmed.CanDelete || confirmed.MovieId <= 0) return false;
            using var conn = new SqlConnection(DataProvider.Instance.GetConnectionString());
            conn.Open();
            // Chỉ giữ khóa sau khi người dùng đồng ý. Ngăn thêm suất hoặc vé trong lúc xóa.
            using var transaction = conn.BeginTransaction(IsolationLevel.Serializable);
            var current = ReadDeletePlan(confirmed.MovieId, conn, transaction);
            if (current == null || !current.CanDelete || current != confirmed)
            {
                transaction.Rollback();
                return false;
            }

            const string sql = @"
                DELETE FROM dbo.LichChieu
                WHERE MaPhim = @MaPhim
                  AND (TrangThai = N'Đã hủy' OR ThoiGianKetThuc <= DATEADD(HOUR, 7, GETUTCDATE()))
                  AND NOT EXISTS (SELECT 1 FROM dbo.Ve AS v
                                  WHERE v.MaLichChieu = dbo.LichChieu.MaLichChieu);

                IF @@ROWCOUNT <> @SoSuat RETURN;

                DELETE FROM dbo.Phim_TheLoai WHERE MaPhim = @MaPhim;
                DELETE FROM dbo.Phim
                OUTPUT deleted.Poster
                WHERE MaPhim = @MaPhim
                  AND NOT EXISTS (SELECT 1 FROM dbo.LichChieu WHERE MaPhim = @MaPhim);";
            using var cmd = new SqlCommand(sql, conn, transaction);
            cmd.Parameters.Add("@MaPhim", SqlDbType.Int).Value = current.MovieId;
            cmd.Parameters.Add("@SoSuat", SqlDbType.Int).Value = current.Cancelled + current.Ended;
            var poster = cmd.ExecuteScalar();
            if (poster == null) // DBNull.Value vẫn là một phim đã xóa, không có poster.
            {
                transaction.Rollback();
                return false;
            }
            transaction.Commit();
            previousPoster = poster as string;
            return true;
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
