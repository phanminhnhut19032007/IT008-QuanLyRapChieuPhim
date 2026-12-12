using System.Data.Common;
using System.Diagnostics;
using System.Globalization;

namespace Cinema.GUI.Forms.SqlServer;

public class CinemaForm : Form
{
    private bool _busy;

    protected virtual Control WorkSurface => this;

    internal async Task<bool> Work<T>(Func<T> operation, Action<T>? display = null)
    {
        if (_busy)
            return false;

        _busy = true;
        WorkSurface.Enabled = false;
        UseWaitCursor = true;
        T result;
        try
        {
            result = await Task.Run(operation);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or DbException
            or IOException or UnauthorizedAccessException or ArithmeticException)
        {
            Notify(ex);
            return false;
        }
        finally
        {
            _busy = false;
            UseWaitCursor = false;
            WorkSurface.Enabled = true;
        }

        display?.Invoke(result);
        return true;
    }

    internal Task<bool> Work(Action operation) => Work(() => { operation(); return true; });

    protected void Notify(Exception error)
    {
        Debug.WriteLine(error);
        string message = error switch
        {
            DbException => "Có lỗi khi truy cập SQL Server. Kiểm tra kết nối, quyền và phiên bản schema.",
            UnauthorizedAccessException => "Bạn không có quyền thực hiện thao tác.",
            IOException => "Không ghi được file tại đường dẫn đã chọn.",
            ArithmeticException => "Giá trị tính toán vượt phạm vi hỗ trợ.",
            _ => error.Message
        };
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (_busy && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}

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
