using Cinema.FuntionHelper;

namespace Cinema.GUI.Forms.SqlServer;

internal static class BookingStyle
{
    internal static readonly Color Card = Color.FromArgb(44, 34, 85);
    internal static readonly Color Tile = Color.FromArgb(22, 28, 52);
    internal static readonly Color Yellow = Color.FromArgb(243, 234, 40);

    internal static Button Action(string caption, bool primary = false)
    {
        var button = CinemaTheme.Action(caption, primary);
        button.BackColor = primary ? Yellow : Tile;
        button.ForeColor = primary ? MainForm.Navy : Color.White;
        button.FlatAppearance.BorderColor = primary ? Yellow : Color.FromArgb(120, 130, 160);
        button.Cursor = Cursors.Hand;
        return button;
    }

    internal static Control Poster(string file, string movie)
    {
        if (!string.IsNullOrWhiteSpace(file))
        {
            try
            {
                using var source = Image.FromFile(ImageHelper.ResPath(Path.GetFileName(file)));
                var poster = new PictureBox
                {
                    Image = new Bitmap(source), SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill, AccessibleName = "Poster " + movie, Margin = new Padding(0, 0, 12, 0)
                };
                poster.Disposed += (_, _) => poster.Image?.Dispose();
                return poster;
            }
            catch (Exception e) when (e is IOException or ArgumentException or OutOfMemoryException or UnauthorizedAccessException)
            {
                // Missing or unsupported local image. Keep the schedule accessible.
            }
        }
        return new Label { Text = "CINESTAR", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Tile, ForeColor = Yellow, Margin = new Padding(0, 0, 12, 0) };
    }
}
