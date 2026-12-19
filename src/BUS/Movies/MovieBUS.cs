using Cinema.Model;
using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS;

public sealed class MovieBUS
{
    private readonly MovieDAL _dal = new MovieDAL();

    public List<Movie> GetMovies(string? trangthai = null)
        => _dal.GetMovies(trangthai);

    public List<Movie> SearchMovies(string keyword, string? trangThai = null)
        => _dal.SearchMovies(keyword, trangThai);

    public bool Insert(Movie movie) => _dal.Insert(movie);
    public bool Update(Movie movie) => _dal.Update(movie);
    public bool Delete(string maPhim) => _dal.Delete(maPhim);
    public bool ExistsId(string maPhim) => _dal.ExistsId(maPhim);
}