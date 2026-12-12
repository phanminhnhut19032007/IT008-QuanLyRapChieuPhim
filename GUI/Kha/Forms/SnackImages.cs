using System.Drawing.Drawing2D;
using System.Globalization;

namespace Cinema.GUI.Forms.SqlServer;

internal static class SnackImages
{
    internal static Bitmap? Load(string? path, string name)
    {
        if (LoadLocal(path) is { } custom)
            return custom;

        var culture = CultureInfo.GetCultureInfo("vi-VN").CompareInfo;
        bool Has(string term) => culture.IndexOf(name, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        string? image = Has("combo") ? "combo" : Has("bắp") || Has("popcorn") || Has("caramel") ? "popcorn"
            : Has("nước suối") || Has("nước khoáng") || Has("water") ? "water"
            : Has("nước") || Has("cola") || Has("pepsi") || Has("soda") ? "soda" : null;
        if (image is null)
            return null;

        using var stream = typeof(SnackImages).Assembly.GetManifestResourceStream($"Cinema.GUI.Resources.Snacks.{image}.png");
        return stream is null ? null : Read(stream);
    }

    internal static Bitmap? LoadLocal(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith(@"\\", StringComparison.Ordinal))
            return null;

        try
        {
            var absolute = Path.GetFullPath(path, AppContext.BaseDirectory);
            using var stream = File.OpenRead(absolute);
            return Read(stream);
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException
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

    private static Bitmap Read(Stream stream)
    {
        using var picture = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
        const int size = 128;
        float scale = (float)size / Math.Max(picture.Width, picture.Height);
        var bitmap = new Bitmap(size, size);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        float width = picture.Width * scale, height = picture.Height * scale;
        graphics.DrawImage(picture, (size - width) / 2, (size - height) / 2, width, height);
        return bitmap;
    }
}
