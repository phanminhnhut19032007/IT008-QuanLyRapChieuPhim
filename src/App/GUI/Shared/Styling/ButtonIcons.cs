using System.Drawing.Text;

namespace Cinema.GUI.Forms.SqlServer;

internal static class ButtonIcons
{
    internal const string Back = "\uE72B", Next = "\uE72A", Add = "\uE710", Edit = "\uE70F",
        Refresh = "\uE72C", Save = "\uE74E", Undo = "\uE7A7", Clear = "\uE711",
        Delete = "\uE74D", Find = "\uE721", Photo = "\uEB9F", Grid = "\uE80A",
        Row = "\uE8B3", Seat = "\uE8FB", Star = "\uE735", Check = "\uE73E";

    // Segoe MDL2 Assets ships with Windows. Render separately so the label keeps its normal font.
    internal static void Attach(Button button, string glyph)
    {
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.ImageAlign = ContentAlignment.MiddleCenter;
        button.TextAlign = ContentAlignment.MiddleCenter;
        void Draw()
        {
            int size = button.LogicalToDeviceUnits(15);
            var image = new Bitmap(size + button.LogicalToDeviceUnits(4), size);
            using var graphics = Graphics.FromImage(image);
            using var font = new Font("Segoe MDL2 Assets", size * .88f, GraphicsUnit.Pixel);
            using var ink = new SolidBrush(button.ForeColor);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.DrawString(glyph, font, ink, new RectangleF(0, 0, size, size), format);
            var old = button.Image;
            button.Image = image;
            old?.Dispose();
        }
        Draw();
        button.DpiChangedAfterParent += (_, _) => Draw();
        button.Disposed += (_, _) => button.Image?.Dispose();
    }
}
