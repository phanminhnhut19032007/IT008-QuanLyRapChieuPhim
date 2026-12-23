#nullable enable annotations
using Cinema.BUS.Imaging;
using Cinema.Model;
using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS;

public sealed class MovieBUS
{
    private readonly MovieDAL _dal = new MovieDAL();

    public Task<List<Movie>> SearchMoviesAsync(string keyword, string? status, CancellationToken cancellation)
        => _dal.SearchMoviesAsync(keyword, status, cancellation);

    public bool Insert(Movie movie, ImageUpload? poster = null) => Save(movie, poster, _dal.Insert);
    public bool TryUpdate(Movie movie, ImageUpload? poster, out string warning)
    {
        warning = string.Empty;
        try
        {
            return Update(movie, poster);
        }
        catch (Exception error) when (error is ReleaseDateConflictException or MovieDurationConflictException)
        {
            // Save đã hoàn tác cả ảnh vừa tải lên nếu có.
            warning = error.Message;
            return false;
        }
    }

    public bool Update(Movie movie, ImageUpload? poster = null)
    {
        string? previous = null;
        bool saved = Save(movie, poster, item => _dal.Update(item, out previous));
        if (saved) ImageStorage.Cleanup(ImageFolder.Posters, previous, movie.pathposterfile);
        return saved;
    }

    private static bool Save(Movie movie, ImageUpload? poster, Func<Movie, bool> persist)
    {
        if (poster == null) return persist(movie);

        var previous = movie.pathposterfile;
        try
        {
            ImageStorage.Save(ImageFolder.Posters, poster.Extension, poster.Data, reference =>
            {
                movie.pathposterfile = reference;
                if (!persist(movie)) throw new InvalidOperationException("Không thể lưu phim đã chọn.");
            });
            return true;
        }
        catch
        {
            movie.pathposterfile = previous;
            throw;
        }
    }

    public MovieDeletionPlan? PreviewDelete(int id) => _dal.PreviewDelete(id);

    public bool Delete(MovieDeletionPlan plan)
    {
        if (!_dal.Delete(plan, out var previous)) return false;
        ImageStorage.Cleanup(ImageFolder.Posters, previous, null);
        return true;
    }
    public bool ExistsId(string maPhim) => _dal.ExistsId(maPhim);
}
