using System.Globalization;

namespace Cinema.GUI.Forms.SqlServer;

internal static class CinemaControls
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    internal static Button Button(string text) => new()
    {
        Text = text, AutoSize = true, Padding = new Padding(6, 2, 6, 2)
    };

    internal static Label Label(string text) => new()
    {
        Text = text, AutoSize = true, Margin = new Padding(3, 8, 8, 8)
    };

    internal static string Money(decimal amount) => amount.ToString("N2", Vietnamese) + " đ";
}
