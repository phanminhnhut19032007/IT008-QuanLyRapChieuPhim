#nullable enable
using Cinema.DAL.SqlServer;
using System.Transactions;

namespace Cinema.BUS.Imaging;

public enum ImageFolder { Posters, Snacks, Avatars }

public sealed record ImageUpload(string Extension, byte[] Data);

public static class ImageStorage
{
    public static string Root
    {
        get
        {
            string? configured = Environment.GetEnvironmentVariable("CINESTAR_IMAGE_ROOT");
            if (!string.IsNullOrWhiteSpace(configured))
            {
                if (!Path.IsPathFullyQualified(configured))
                    throw new InvalidOperationException("CINESTAR_IMAGE_ROOT phải là đường dẫn thư mục đầy đủ.");
                return Path.GetFullPath(configured);
            }

            // Both Debug and Release use the same directory, outside bin and obj.
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "QuanLyRapChieuPhim.GUI.csproj")))
                    return Path.Combine(dir.FullName, "Images", "Uploads");

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Cinestar", "Images");
        }
    }

    private static bool Allowed(string extension) =>
        extension is ".jpg" or ".jpeg" or ".png" or ".webp" or ".bmp" or ".gif";

    // Only a generated reference for the requested category can be resolved here.
    public static string? Resolve(ImageFolder folder, string? reference)
    {
        string prefix = folder + "/";
        if (reference == null || !reference.StartsWith(prefix, StringComparison.Ordinal)) return null;
        string name = reference[prefix.Length..];
        if (name.Length < 36 || !Guid.TryParseExact(name[..32], "N", out _) || !Allowed(name[32..]))
            return null;
        return Path.Combine(Root, folder.ToString(), name);
    }

    public static byte[]? ReadAvatar(string reference)
    {
        try
        {
            string? file = Resolve(ImageFolder.Avatars, reference);
            if (file == null) return null;
            using var stream = File.OpenRead(file);
            if (stream.Length is <= 0 or > 262144) return null;
            byte[] data = new byte[stream.Length];
            stream.ReadExactly(data);
            return data;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    }

    internal static void Cleanup(ImageFolder folder, string? previous, string? current,
        SqlCinemaDatabase? database = null)
    {
        if (string.IsNullOrEmpty(previous) || string.Equals(previous, current, StringComparison.OrdinalIgnoreCase))
            return;
        // Các lệnh thông thường đã commit. Không xóa file khi còn giao dịch ngoài có thể rollback.
        if (Transaction.Current != null) return;
        RemoveUnused(folder, previous, (path, file) => ImageReferenceDAL.InUse(path, file, database));
    }

    private static void RemoveUnused(ImageFolder folder, string previous, Func<string, string, bool> inUse)
    {
        try
        {
            var file = Resolve(folder, previous);
            if (file == null || !File.Exists(file)) return;
            if (File.GetAttributes(Path.GetDirectoryName(file)!).HasFlag(FileAttributes.ReparsePoint)
                || File.GetAttributes(file).HasFlag(FileAttributes.ReparsePoint)) return;
            if (!inUse(previous, file)) File.Delete(file);
        }
        catch (Exception error)
        {
            // Dữ liệu đã lưu thành công. Lỗi dọn ảnh không được làm mất ảnh mới.
            System.Diagnostics.Trace.TraceWarning("Bỏ qua dọn ảnh {0}: {1}", folder, error.GetType().Name);
        }
    }

    // Write only when saving. Never replace the original or another record's file.
    public static string Save(ImageFolder folder, string extension, byte[] data, Action<string> persist)
    {
        ArgumentNullException.ThrowIfNull(persist);
        if (!Enum.IsDefined(folder) || !Allowed(extension) || data is not { Length: > 0 })
            throw new ArgumentException("Ảnh không hợp lệ.");
        string reference = $"{folder}/{Guid.NewGuid():N}{extension}";
        string file = Resolve(folder, reference)!;
        bool created = false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using (var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                created = true;
                stream.Write(data);
            }
            persist(reference);
            return reference;
        }
        catch (Exception ex)
        {
            if (created)
            {
                try { File.Delete(file); }
                catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException)
                {
                    System.Diagnostics.Debug.WriteLine(cleanup.Message);
                }
            }
            if (ex is IOException or UnauthorizedAccessException)
                throw new InvalidOperationException("Không lưu được ảnh. Kiểm tra thư mục ảnh và quyền ghi.", ex);
            throw;
        }
    }
}
