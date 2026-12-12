namespace Cinema.GUI.Forms.SqlServer;

internal static class CinemaTheme
{
    internal static readonly Color Surface = Color.FromArgb(24, 30, 45);
    internal static readonly Color Raised = Color.FromArgb(38, 49, 71);
    internal static readonly Color Border = Color.FromArgb(53, 65, 89);
    internal static readonly Color Text = Color.FromArgb(241, 244, 250);
    internal static readonly Color Muted = Color.FromArgb(184, 196, 217);
    internal static readonly Color Accent = Color.FromArgb(255, 190, 89);
    internal static readonly Color AccentInk = Color.FromArgb(42, 27, 8);
    internal static readonly Color Free = Color.FromArgb(218, 227, 240);
    internal static readonly Color Vip = Color.FromArgb(223, 211, 249);
    internal static readonly Color Sold = Color.FromArgb(97, 45, 69);

    private static readonly Font ActionFont = new("Segoe UI", 10F, FontStyle.Bold);

    internal static string Amount(decimal value) =>
        value.ToString("#,##0.##", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đ";

    internal static Button Action(string text, bool primary = false)
    {
        var button = CinemaControls.Button(text);
        button.Font = ActionFont;
        button.TextAlign = ContentAlignment.MiddleCenter;
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.BackColor = primary ? Accent : Raised;
        button.ForeColor = primary ? AccentInk : Text;
        button.FlatAppearance.BorderColor = primary ? Accent : Border;
        button.MinimumSize = new Size(0, 34);
        return button;
    }

    internal static Label MutedLabel(string value)
    {
        var label = CinemaControls.Label(value);
        label.ForeColor = Muted;
        return label;
    }
}
