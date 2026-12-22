using Cinema.GUI.Forms.SqlServer;

namespace QuanLyRapChieuPhim.GUI;

internal static class AccountStyle
{
    internal static readonly Color Success = Color.FromArgb(99, 235, 167);
    internal static readonly Color Warning = Color.FromArgb(255, 151, 151);
    internal static readonly Font Heading = new("Segoe UI", 17, FontStyle.Bold);
    internal static readonly Font Strong = new("Segoe UI", 11, FontStyle.Bold);
    internal static readonly Font Body = new("Segoe UI", 10);

    internal static TableLayoutPanel Grid(int[] columns, params int[] rows)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = columns.Length, RowCount = rows.Length
        };
        foreach (int width in columns) panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        foreach (int height in rows) panel.RowStyles.Add(new RowStyle(SizeType.Percent, height));
        return panel;
    }

    internal static Label Line(string text, Font font = null, Color? color = null) => new()
    {
        Text = text, Font = font ?? Body, ForeColor = color ?? Color.White, Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, UseMnemonic = false
    };

    internal static Button Action(string text, string icon, bool primary = false)
    {
        var button = BookingStyle.Action(text, primary);
        button.AutoSize = false;
        button.Dock = DockStyle.Fill;
        button.MinimumSize = Size.Empty;
        button.Padding = Padding.Empty;
        ButtonIcons.Attach(button, icon);
        return button;
    }

    internal static TextBox Input(int length = 100) => new()
    {
        MaxLength = length, Font = Strong, BorderStyle = BorderStyle.FixedSingle,
        ForeColor = Color.White, BackColor = BookingStyle.Tile
    };

    internal static Control Field(string name, Control input)
    {
        var field = Grid([100], 42, 58);
        field.Margin = new Padding(0, 0, 10, 4);
        field.Controls.Add(Line(name, Body, CinemaTheme.Muted), 0, 0);
        input.AccessibleName = name;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.Margin = new Padding(3, 0, 3, 0);
        field.Controls.Add(input, 0, 1);
        return field;
    }
}
