using Cinema.BUS.SqlServer;
using Cinema.GUI.Forms.SqlServer;

namespace Cinema.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var connectionString = Environment.GetEnvironmentVariable("CINEMA_SQL_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show("Hãy đặt biến môi trường CINEMA_SQL_CONNECTION_STRING để kết nối CinemaDB.",
                "CinemaManagement", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var application = new CinemaSqlBUS(connectionString);
        while (true)
        {
            using var login = new frmDangNhap(application);
            if (login.ShowDialog() != DialogResult.OK || login.Session is not { } session)
                return;

            using var menu = new frmMenuSqlServer(session);
            menu.ShowDialog();
            if (menu.DialogResult != DialogResult.Retry)
                return;
        }
    }
}
