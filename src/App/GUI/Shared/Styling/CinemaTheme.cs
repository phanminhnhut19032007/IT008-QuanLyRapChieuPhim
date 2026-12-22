namespace Cinema.GUI.Forms.SqlServer;

internal static class CinemaTheme
{
    internal static readonly Color Background = Color.FromArgb(28, 16, 22);
    internal static readonly Color PanelDark = Color.FromArgb(41, 20, 28);
    internal static readonly Color Card = Color.FromArgb(59, 29, 37);
    internal static readonly Color Header = Color.FromArgb(118, 24, 42);
    internal static readonly Color TableHeader = Color.FromArgb(79, 34, 44);
    internal static readonly Color Primary = Color.FromArgb(193, 34, 57);
    internal static readonly Color Selection = Color.FromArgb(131, 24, 42);
    internal static readonly Color Hover = Color.FromArgb(116, 49, 57);
    internal static readonly Color Surface = Color.FromArgb(48, 24, 32);
    internal static readonly Color Raised = Color.FromArgb(27, 74, 64);
    internal static readonly Color Border = Color.FromArgb(130, 82, 78);
    internal static readonly Color Text = Color.FromArgb(255, 247, 232);
    internal static readonly Color Muted = Color.FromArgb(229, 206, 197);
    internal static readonly Color Accent = Color.FromArgb(255, 218, 143);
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
        button.BackColor = primary ? Primary : Raised;
        button.ForeColor = primary ? Color.White : Text;
        button.FlatAppearance.BorderColor = primary ? Primary : Border;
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
