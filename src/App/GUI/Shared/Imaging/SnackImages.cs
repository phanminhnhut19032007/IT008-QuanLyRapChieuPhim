using Cinema.BUS.Imaging;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Cinema.GUI.Forms.SqlServer;

internal static class SnackImages
{
    internal static Bitmap? Load(string? path, string name, int size = 128)
    {
        // NULL uses the catalog artwork. An empty path explicitly hides the picture.
        if (path == "") return null;
        if (LoadLocal(path, size) is { } custom)
            return custom;

        // Nếu không đọc được ảnh riêng, thử chọn ảnh có sẵn theo tên món, không phân biệt hoa thường và dấu tiếng Việt.
        var culture = CultureInfo.GetCultureInfo("vi-VN").CompareInfo;
        bool Has(string term) => culture.IndexOf(name, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        string? image = Has("combo") ? "combo" : Has("bắp") || Has("popcorn") || Has("caramel") ? "popcorn"
            : Has("nước suối") || Has("nước khoáng") || Has("water") ? "water"
            : Has("nước") || Has("cola") || Has("pepsi") || Has("soda") || Has("trà ") ? "soda" : null;
        if (image is null)
            return null;

        using var stream = typeof(SnackImages).Assembly.GetManifestResourceStream($"Cinema.GUI.Resources.Snacks.{image}.png");
        return stream is null ? null : Read(stream, size);
    }

    private static Bitmap? LoadLocal(string? path, int size)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            // Ưu tiên đường dẫn trong thư mục ảnh bắp nước. Nhánh bên dưới hỗ trợ các món cũ còn lưu đường dẫn cục bộ.
            string? absolute = ImageStorage.Resolve(ImageFolder.Snacks, path);
            if (absolute == null)
            {
                // Existing snack records may point at an original local file.
                if (path.StartsWith(@"\\") || path.StartsWith("//") || path.StartsWith("Snacks/") ||
                    path.Replace('\\', '/').Split('/').Contains("..")) return null;
                absolute = Path.GetFullPath(path, AppContext.BaseDirectory);
            }
            using var stream = File.OpenRead(absolute);
            return Read(stream, size);
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or InvalidOperationException
            or NotSupportedException or System.Runtime.InteropServices.ExternalException or OutOfMemoryException)
        {
            return null;
        }
    }

    internal static void Replace(PictureBox box, Image? image)
    {
        var previous = box.Image;
        box.Image = image;
        previous?.Dispose();
    }

    private static Bitmap Read(Stream stream, int size)
    {
        using var picture = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
        // Thu phóng theo cạnh dài rồi căn giữa để ảnh không bị méo. Bitmap kết quả dùng được cả khi đã đóng file gốc.
        float scale = (float)size / Math.Max(picture.Width, picture.Height);
        var bitmap = new Bitmap(size, size);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        float width = picture.Width * scale, height = picture.Height * scale;
        graphics.DrawImage(picture, (size - width) / 2, (size - height) / 2, width, height);
        return bitmap;
    }
}
