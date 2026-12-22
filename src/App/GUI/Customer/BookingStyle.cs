using Cinema.FuntionHelper;

namespace Cinema.GUI.Forms.SqlServer;

internal static class BookingStyle
{
    internal static readonly Color Card = CinemaTheme.Card;
    internal static readonly Color Tile = CinemaTheme.PanelDark;

    internal static Button Action(string caption, bool primary = false)
    {
        var button = CinemaTheme.Action(caption, primary);
        if (!primary)
        {
            button.BackColor = Tile;
            button.FlatAppearance.BorderColor = Color.FromArgb(157, 107, 92);
        }
        button.Cursor = Cursors.Hand;
        return button;
    }

    internal static Control Poster(string file, string movie)
    {
        if (ImageHelper.LoadPoster(file, 720) is { } image)
        {
            var poster = new PictureBox
            {
                Image = image, SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill, AccessibleName = "Poster " + movie, Margin = new Padding(0, 0, 12, 0)
            };
            poster.Disposed += (_, _) => poster.Image?.Dispose();
            return poster;
        }
        return new Label { Text = "CINESTAR", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Tile, ForeColor = CinemaTheme.Accent, Margin = new Padding(0, 0, 12, 0) };
    }
}
