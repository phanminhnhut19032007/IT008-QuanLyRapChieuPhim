using Cinema.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyRapChieuPhim.DAL
{
    public class MovieDAL
    {
        public List <Movie> GetMovies(string? trangthai = null)
        {
            List<Movie> list = new List<Movie>();
            DataTable dt;
            if (string.IsNullOrWhiteSpace(trangthai)){
                dt = DataProvider.Instance.ExecuteQuery("SELECT * FROM PHIM");

            }
            else
            {
                string query = "SELECT * FROM PHIM WHERE TrangThai = @TrangThai";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@TrangThai",trangthai)
                };

                dt = DataProvider.Instance.ExecuteQuery(query, parameters);
            }
            foreach(DataRow row in dt.Rows)
            {
                list.Add(MapRowToMovie(row)); 
            }
            return list;
        }
        private static Movie MapRowToMovie(DataRow r)
        {
            Movie _movie = new Movie()
            {
                id = r["MaPhim"].ToString() ?? "",
                title = r["TenPhim"].ToString() ?? "",
                genre = r["TheLoai"] == DBNull.Value ? "" : r["TheLoai"].ToString(),
                age = r["DoTuoi"] == DBNull.Value ? "" : r["DoTuoi"].ToString(),
                duration = Convert.ToInt32(r["ThoiLuong"]),
                nation = r["QuocGia"] == DBNull.Value ? "" : r["QuocGia"].ToString()!,
                trailer = r["Trailer"] == DBNull.Value ? "" : r["Trailer"].ToString()!,
                releasedate = r["NgayKhoiChieu"] == DBNull.Value ? null : Convert.ToDateTime(r["NgayKhoiChieu"]),
                status = r["TrangThai"].ToString() ?? "Đang chiếu",
                pathposterfile = r["PathPoster"] == DBNull.Value ? null : r["PathPoster"].ToString(),
                description = r["MoTa"] == DBNull.Value ? null : r["MoTa"].ToString()


            };
            return _movie;
        }
        public bool Update(Movie m)
        {
            string query = @"UPDATE PHIM 
                             SET TenPhim = @TenPhim,
                                 TheLoai = @TheLoai,
                                 QuocGia = @QuocGia,
                                 ThoiLuong = @ThoiLuong,
                                 DoTuoi = @DoTuoi,
                                 Trailer = @Trailer,
                                 PathPoster = @PathPoster,
                                 NgayKhoiChieu = @NgayKhoiChieu,
                                 TrangThai = @TrangThai,
                                 MoTa = @MoTa
                             WHERE MaPhim = @MaPhim";

            return DataProvider.Instance.ExecuteNonQuery(query, CreateMovieParameters(m)) > 0;
        }
        public bool Delete(string maPhim)
        {
            string query = "DELETE FROM PHIM WHERE MaPhim = @MaPhim";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", maPhim)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }
        public bool Insert(Movie m)
        {
            string query = @"INSERT INTO PHIM (MaPhim, TenPhim, TheLoai, QuocGia, ThoiLuong, DoTuoi, Trailer, PathPoster, NgayKhoiChieu, TrangThai, MoTa)
                             VALUES (@MaPhim, @TenPhim, @TheLoai, @QuocGia, @ThoiLuong, @DoTuoi, @Trailer, @PathPoster, @NgayKhoiChieu, @TrangThai, @MoTa)";

            return DataProvider.Instance.ExecuteNonQuery(query, CreateMovieParameters(m)) > 0;
        }
        public List<Movie> SearchMovies(string keyword, string? trangThai = null)
        {
            var list = new List<Movie>();
            string query = @"SELECT * FROM PHIM 
                             WHERE (MaPhim LIKE @Kw OR TenPhim LIKE @Kw OR TheLoai LIKE @Kw)
                               AND (@TrangThai IS NULL OR TrangThai = @TrangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Kw", SqlDbType.NVarChar, 200) { Value = $"%{keyword}%" },
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 50)
                {
                    Value = string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai
                }
            };

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRowToMovie(row));
            }
            return list;
        }
        public bool ExistsId(string maPhim)
        {
            string query = "SELECT COUNT(1) FROM PHIM WHERE MaPhim = @MaPhim";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhim", SqlDbType.VarChar, 20) { Value = maPhim }
            };

            object result = DataProvider.Instance.ExecuteScalar(query, parameters);
            return result != null && Convert.ToInt32(result) > 0;
        }
        private static SqlParameter[] CreateMovieParameters(Movie m)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@MaPhim", SqlDbType.VarChar, 20) { Value = m.id },
                new SqlParameter("@TenPhim", SqlDbType.NVarChar, 200) { Value = m.title },
                new SqlParameter("@TheLoai", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(m.genre) ? DBNull.Value : m.genre },
                new SqlParameter("@QuocGia", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(m.nation) ? DBNull.Value : m.nation },
                new SqlParameter("@ThoiLuong", SqlDbType.Int) { Value = m.duration },
                new SqlParameter("@DoTuoi", SqlDbType.VarChar, 10) { Value = string.IsNullOrWhiteSpace(m.age) ? "P" : m.age },
                new SqlParameter("@Trailer", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(m.trailer) ? DBNull.Value : m.trailer },
                new SqlParameter("@PathPoster", SqlDbType.NVarChar, 255) { Value = string.IsNullOrWhiteSpace(m.pathposterfile) ? DBNull.Value : m.pathposterfile },
                new SqlParameter("@NgayKhoiChieu", SqlDbType.Date) { Value = m.releasedate.HasValue ? m.releasedate.Value : DBNull.Value },
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 50) { Value = m.status},
                new SqlParameter("@MoTa", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(m.description) ? DBNull.Value : m.description }
            };
        }
    }
}
