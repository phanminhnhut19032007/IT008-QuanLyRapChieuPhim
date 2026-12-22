#nullable enable annotations
using Cinema.BUS.Imaging;
using System.Drawing.Imaging;

namespace Cinema.FuntionHelper
{
    public class ImageHelper
    {
        // lay duong dan cua anh
        // cac tham so dau la thu muc, tham so cuoi cung la anh;
        public static string ResPath(params string[] paths)
        {
            string link = Path.Combine(AppContext.BaseDirectory);// lay duong dan thu muc goc cua file dang chay
            link = Path.Combine(link, "GUI");
            link = Path.Combine(link, "recourse");
            foreach (string path in paths)
            {
                link = Path.Combine(link, path);
            }
            
            return link;
        }
        // Keep a validated copy in memory until the user actually saves the record.
        public static ImageUpload SelectImage(string path, out Bitmap preview)
        {
            try
            {
                byte[] data = File.ReadAllBytes(path);
                using var stream = new MemoryStream(data);
                using var image = Image.FromStream(stream, false, true);
                var format = image.RawFormat;
                string extension = format.Equals(ImageFormat.Jpeg) ? ".jpg"
                    : format.Equals(ImageFormat.Png) ? ".png"
                    : format.Equals(ImageFormat.Gif) ? ".gif"
                    : format.Equals(ImageFormat.Bmp) ? ".bmp"
                    : Path.GetExtension(path).Equals(".webp", StringComparison.OrdinalIgnoreCase) ? ".webp"
                    : throw new ArgumentException("Định dạng ảnh không được hỗ trợ.");
                preview = Resize(image, 720);
                return new ImageUpload(extension, data);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException
                or System.Runtime.InteropServices.ExternalException or OutOfMemoryException)
            {
                throw new ArgumentException("Không thể đọc ảnh. Vui lòng chọn lại tệp ảnh hợp lệ.", e);
            }
        }

        public static Bitmap? LoadPoster(string? reference, int maxSize = 1080)
        {
            if (string.IsNullOrWhiteSpace(reference)) return null;
            try
            {
                string? path = ImageStorage.Resolve(ImageFolder.Posters, reference);
                // Earlier releases and bundled posters use a bare filename under GUI/recourse.
                if (path == null && reference.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
                    && reference != "." && reference != "..")
                    path = ResPath(reference);
                if (path == null || !File.Exists(path)) return null;
                using var stream = File.OpenRead(path);
                using var image = Image.FromStream(stream);
                return Resize(image, maxSize);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException
                or System.Runtime.InteropServices.ExternalException or OutOfMemoryException)
            {
                return null;
            }
        }

        private static Bitmap Resize(Image source, int maxSize)
        {
            float scale = Math.Min(1f, (float)maxSize / Math.Max(source.Width, source.Height));
            return new Bitmap(source, Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
        }

        public static void SetImage(PictureBox pic, string path, string fallbackText, float FontSize = 12f)
        {
            // xoa chu ra khoi picturebox;
            for (int i = pic.Controls.Count; i >= 0; i--)
            {
                Control control = pic.Controls[i];
                if (control.GetType() == typeof(Label))
                {
                    if (control.Tag != null && control.Tag.ToString() == "fallback")
                    {
                        pic.Controls.RemoveAt(i); //  xoa khoi picture 
                        control.Dispose(); // giai phong tai nguyen, giong delete con tro ben c++;

                    }
                }
            }
            // xoa anh ra khoi picture box;
            Image oldpic = pic.Image;
            pic.Image = null;
            oldpic?.Dispose();
            // them anh tu path 
            if (File.Exists(path))
            {
                pic.Image = Image.FromFile(path);
                return;
            }
            // khong co anh -> nen xam + chu
            Label lbl = new Label
            {
                Tag = "fallback",
                Text = "fallbacktext",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", FontSize)
            };
            pic.Controls.Add(lbl);
            lbl.SendToBack();
        }
    } 

    
}
