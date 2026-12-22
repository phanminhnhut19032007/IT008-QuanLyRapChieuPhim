using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Cinema.GUI.Forms.SqlServer;

// Shared winter illustration. All coordinates are in the design space of the current panel.
internal static class ChristmasArtwork
{
    private static readonly Color Cranberry = Color.FromArgb(126, 13, 36);
    private static readonly Color Fir = Color.FromArgb(11, 59, 56);
    private static readonly Color Holly = Color.FromArgb(20, 98, 79);
    private static readonly Color Gold = Color.FromArgb(255, 207, 111);
    private static readonly Color Snow = Color.FromArgb(255, 245, 219);

    internal static void SetBackdrop(Form form, Panel fields)
    {
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
        Bitmap scene = null;
        var lastPanel = Rectangle.Empty;
        void Redraw()
        {
            var size = form.ClientSize;
            if (form.Disposing || form.IsDisposed || size.Width <= 0 || size.Height <= 0) return;
            if (scene?.Size == size && lastPanel == fields.Bounds) return;

            var next = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(next))
            {
                g.Clear(Cranberry);
                int space = size.Width - fields.Right;
                var frame = space > size.Height * .52f
                    ? new Rectangle(fields.Right, 0, space, size.Height)
                    : new Rectangle(Point.Empty, size);
                Draw(g, frame, space > size.Height * .52f ? Layout.Poster : Layout.Border);
            }
            lastPanel = fields.Bounds;
            form.BackgroundImage = next;
            scene?.Dispose();
            scene = next;
        }
        form.BackgroundImageLayout = ImageLayout.Stretch;
        form.Layout += (_, _) => Redraw();
        form.Disposed += (_, _) => scene?.Dispose();
        Redraw();
    }

    internal enum Layout { Banner, Poster, Sidebar, Border }

    internal static void Draw(Graphics g, Rectangle bounds, Layout layout)
    {
        if (bounds.Width < 1 || bounds.Height < 1) return;
        var saved = g.Save();
        try
        {
            g.SetClip(bounds, CombineMode.Intersect);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            bool wide = layout == Layout.Banner;
            bool small = layout == Layout.Sidebar;
            int width = wide ? 1200 : small ? 320 : 520;
            int height = wide || small ? 200 : 540;
            g.TranslateTransform(bounds.Left, bounds.Top);
            g.ScaleTransform((float)bounds.Width / width, (float)bounds.Height / height);

            using var sky = new LinearGradientBrush(new Rectangle(0, 0, width, height + 1),
                small ? CinemaTheme.PanelDark : Cranberry, Color.FromArgb(188, 39, 54), 90f);
            g.FillRectangle(sky, 0, 0, width, height);
            var random = new Random(2412);
            using var flakes = new SolidBrush(Color.FromArgb(166, Snow));
            for (int i = 0; i < width * height / 1400; i++)
            {
                float x = random.Next(width), y = random.Next(height);
                if (wide && x > 375 && x < 825 && y > 27 && y < 149) continue;
                if (layout == Layout.Poster && x > 40 && x < 480 && y > 75 && y < 239) continue;
                float r = random.Next(1, 4);
                g.FillEllipse(flakes, x, y, r, r);
            }
            if (layout == Layout.Border)
            {
                Lights(g, width, 11);
                return;
            }
            int ground = height - (wide ? 21 : small ? 26 : 64);
            using var hills = new SolidBrush(Color.FromArgb(100, 19, 40));
            g.FillEllipse(hills, -width / 4, ground - 47, width * .85f, 190);
            g.FillEllipse(hills, width * .44f, ground - 39, width * .82f, 160);
            using var frost = new SolidBrush(Color.FromArgb(245, 208, 170));
            g.FillEllipse(frost, -width * .15f, ground - 7, width * 1.3f, 155);
            for (int x = -14; x < width + 20; x += random.Next(18, 35))
            {
                if (wide && x > 390 && x < 810) continue;
                Pine(g, x, ground, random.Next(26, wide ? 60 : 95), false);
            }

            if (wide)
            {
                Lights(g, 345, 16);
                Lights(g, 345, 16, width - 345);
                Pine(g, 44, ground + 7, 102, false);
                Pine(g, 175, ground + 4, 135, true);
                Pine(g, 258, ground + 6, 80, false);
                Theatre(g, 1004, ground, 1.00f);
                Pine(g, 1128, ground + 5, 110, true);
                Title(g, 600, 94, 1f);
            }
            else if (small)
            {
                Theatre(g, 194, ground, .94f);
                Pine(g, 71, ground + 8, 144, true);
            }
            else
            {
                Lights(g, width, 41);
                Title(g, 260, 160, 1.03f);
                Theatre(g, 343, ground, 1.53f);
                Pine(g, 126, ground + 12, 211, true);
                Pine(g, 489, ground + 10, 103, false);
            }

            using var snow = new SolidBrush(Snow);
            g.FillEllipse(snow, -width * .16f, ground + 2, width * .91f, 179);
            g.FillEllipse(snow, width * .45f, ground - 2, width * .81f, 181);
        }
        finally { g.Restore(saved); }
    }

    private static void Title(Graphics g, float x, float y, float scale)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(scale, scale);
        using var label = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        using var title = new Font("Georgia", 65, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel);
        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var gold = new SolidBrush(Gold);
        using var ivory = new SolidBrush(Snow);
        using var shadow = new SolidBrush(Color.FromArgb(137, 85, 2, 24));
        using var rule = new Pen(Gold, 1.4f);
        g.DrawLine(rule, -139, -46, -78, -46);
        g.DrawLine(rule, 78, -46, 139, -46);
        g.DrawString("M Ù A   P H I M", label, gold, 0, -46, centered);
        g.DrawString("Giáng sinh", title, shadow, 0, 14, centered);
        g.DrawString("Giáng sinh", title, ivory, 0, 10, centered);
        foreach (int side in new[] { -1, 1 })
        {
            Star(g, side * 210, 6, 11, 4);
            Star(g, side * 186, -17, 5, 4);
        }
        g.Restore(state);
    }

    private static void Lights(Graphics g, int width, float drop, int left = 0)
    {
        using var wire = new Pen(Color.FromArgb(84, 15, 32), 2);
        using var bulb = new SolidBrush(Snow);
        using var glow = new SolidBrush(Color.FromArgb(70, Gold));
        float last = 0;
        for (int i = 1; i <= 20; i++)
        {
            float step = width / 20f;
            float y = drop * MathF.Sin(MathF.PI * i / 20);
            float x = left + step * i;
            g.DrawLine(wire, x - step, last, x, y);
            last = y;
            if (i % 2 == 0) continue;
            g.DrawLine(wire, x, y, x, y + 6);
            g.FillEllipse(glow, x - 8, y - 1, 16, 17);
            if (i % 6 == 3) Star(g, x, y + 10, 8, 5);
            else g.FillEllipse(bulb, x - 3, y + 4, 6, 8);
        }
    }

    private static void Star(Graphics g, float x, float y, float radius, int tips)
    {
        Span<PointF> points = stackalloc PointF[tips * 2];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = MathF.PI * i / tips;
            float r = i % 2 == 0 ? radius : radius * .4f;
            points[i] = new PointF(x + MathF.Sin(angle) * r, y - MathF.Cos(angle) * r);
        }
        using var brush = new SolidBrush(Gold);
        g.FillPolygon(brush, points);
    }

    private static void Pine(Graphics g, float x, int ground, int height, bool decorated)
    {
        var state = g.Save();
        g.TranslateTransform(x, ground - height);
        g.ScaleTransform(height / 100f, height / 100f);
        using var dark = new SolidBrush(Fir);
        using var green = new SolidBrush(Holly);
        using var snow = new SolidBrush(Snow);
        using var gold = decorated ? new SolidBrush(Gold) : null;
        using var red = decorated ? new SolidBrush(Color.FromArgb(230, 52, 56)) : null;
        g.FillRectangle(dark, -3, 82, 6, 18);
        for (int i = 3; i >= 0; i--)
        {
            int w = 17 + i * 7, y = i * 17, bottom = y + 39;
            Point[] branches = [new(0, y), new(w, bottom), new(0, bottom - 4), new(-w, bottom)];
            g.FillPolygon(dark, branches);
            Point[] face = [new(0, y), new(w - 4, bottom - 6), new(-w, bottom)];
            g.FillPolygon(green, face);
            if (decorated)
            {
                for (int k = -i - 1; k <= i + 1; k++)
                {
                    float dx = k * 6.4f;
                    float dy = bottom - 11 - k * k * .37f + k;
                    g.FillEllipse((k + i) % 3 == 0 ? red : gold, dx - 2, dy - 2, 4, 4);
                }
            }
            else
            {
                Point[] cap = [new(0, y), new(w, bottom), new(0, y + 16), new(-w, bottom)];
                g.FillPolygon(snow, cap);
            }
        }
        if (decorated) Star(g, 0, 1, 10, 5);
        g.Restore(state);
    }

    private static void Theatre(Graphics g, int x, int ground, float scale)
    {
        var state = g.Save();
        g.TranslateTransform(x, ground);
        g.ScaleTransform(scale, scale);
        using var red = new SolidBrush(Cranberry);
        using var wall = new SolidBrush(Color.FromArgb(202, 48, 54));
        using var frame = new SolidBrush(Fir);
        using var gold = new SolidBrush(Gold);
        using var cream = new SolidBrush(Snow);
        g.FillRectangle(red, -78, -92, 156, 96);
        g.FillRectangle(cream, -80, -95, 160, 5);
        g.FillRectangle(wall, -53, -108, 106, 111);
        g.FillRectangle(cream, -55, -111, 110, 5);
        g.FillRectangle(red, -26, -125, 52, 80);
        g.FillRectangle(cream, -28, -128, 56, 5);
        Star(g, 0, -103, 14, 5);
        for (int i = -3; i <= 3; i++)
        {
            int left = i * 19 - 8;
            g.FillRectangle(frame, left, -42, 16, 44);
            g.FillRectangle(gold, left + 2, -39, 12, 26);
            g.FillRectangle(cream, left + 2, -39, 12, 5);
            g.FillRectangle(frame, left + 7, -39, 2, 26);
        }
        g.FillRectangle(frame, -88, -83, 176, 38);
        g.FillRectangle(cream, -82, -77, 164, 26);
        for (int i = -84; i <= 84; i += 8)
        {
            g.FillEllipse(gold, i - 1.65f, -82, 3.3f, 3.3f);
            g.FillEllipse(gold, i - 1.65f, -49, 3.3f, 3.3f);
        }
        using var sign = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel);
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("C I N E S T A R", sign, red, 0, -65, center);
        g.Restore(state);
    }
}
