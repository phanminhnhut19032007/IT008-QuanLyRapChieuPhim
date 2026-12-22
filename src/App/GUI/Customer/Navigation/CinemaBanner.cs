using Cinema.GUI.Forms.SqlServer;
using Cinema.FuntionHelper;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Cinema.Controls
{
    public class CinemaBanner : UserControl
    {
        public CinemaBanner() : this("Mùa phim Giáng sinh", null) { }

        public CinemaBanner(string title, string imageFileName)
        {
            Size = new Size(1080,200 );
            Margin = Padding.Empty;
            DoubleBuffered = true;

            var picBanner = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 180,
                BackColor = CinemaTheme.Background
            };
            picBanner.AccessibleName = title;
            string imgPath = imageFileName == null ? null : ImageHelper.ResPath(imageFileName);
            if (imageFileName == null)
            {
                picBanner.Paint += (_, e) => ChristmasArtwork.Draw(e.Graphics,
                    picBanner.ClientRectangle, ChristmasArtwork.Layout.Banner);
            }
            else if (File.Exists(imgPath))
            {
                var image = Image.FromFile(imgPath);
                picBanner.Disposed += (_, _) => image.Dispose();
                picBanner.Paint += (_, e) => DrawCover(e.Graphics, image, picBanner.ClientRectangle, .82f);
            }
            else
            {
                picBanner.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill, Text = title.ToUpperInvariant(), TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White, Font = new Font("Impact", 28f)
                });
            }
            Controls.Add(picBanner);
            SizeChanged += (_, _) =>
            {
                picBanner.Height = Math.Clamp(ClientSize.Width / 6, 120, LogicalToDeviceUnits(240));
                Height = picBanner.Height + 20;
                picBanner.Invalidate();
            };
        }

        internal static void DrawCover(Graphics graphics, Image image, Rectangle bounds, float focusY)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            float scale = Math.Min((float)image.Width / bounds.Width, (float)image.Height / bounds.Height);
            float width = bounds.Width * scale;
            float height = bounds.Height * scale;
            var source = new RectangleF((image.Width - width) / 2, (image.Height - height) * focusY, width, height);
            graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
            graphics.DrawImage(image, bounds, source, GraphicsUnit.Pixel);
        }
    }
}
