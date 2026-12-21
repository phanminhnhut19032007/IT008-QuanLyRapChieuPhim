using Cinema.GUI.Forms.SqlServer;
using static QuanLyRapChieuPhim.GUI.AccountStyle;

namespace QuanLyRapChieuPhim.GUI;

public sealed class ucDoiMatKhau : UserControl
{
    private readonly TextBox current = Input(128);
    private readonly TextBox next = Input(128);
    private readonly TextBox confirm = Input(128);
    private readonly Label strength = Line("");
    private readonly Label status = Line("");
    private readonly CheckBox reveal = new() { Text = "Hiện mật khẩu", Dock = DockStyle.Fill };
    private readonly Button apply = Action("Đổi mật khẩu", ButtonIcons.Save, true);
    internal event EventHandler ChangeRequested;
    internal (string Current, string Next, string Confirm) Values => (current.Text, next.Text, confirm.Text);

    public ucDoiMatKhau()
    {
        AutoScaleMode = AutoScaleMode.Inherit;
        var body = Grid([100], 12, 17, 17, 9, 17, 9, 7, 12);
        body.Controls.Add(Line("Đổi mật khẩu", Heading));
        body.Controls.Add(Field("Mật khẩu hiện tại", current));
        body.Controls.Add(Field("Mật khẩu mới", next));
        body.Controls.Add(strength);
        body.Controls.Add(Field("Xác nhận mật khẩu mới", confirm));
        body.Controls.Add(reveal);
        body.Controls.Add(status);
        var actions = Grid([62, 38], 100);
        actions.Controls.Add(apply, 1, 0);
        body.Controls.Add(actions);
        Controls.Add(body);
        foreach (var input in new[] { current, next, confirm })
        {
            input.UseSystemPasswordChar = true;
            input.TextChanged += ValidateInputs;
            reveal.CheckedChanged += (_, _) => input.UseSystemPasswordChar = !reveal.Checked;
        }
        apply.Click += (_, _) => ChangeRequested?.Invoke(this, EventArgs.Empty);
        ValidateInputs(this, EventArgs.Empty);
    }

    private void ValidateInputs(object sender, EventArgs e)
    {
        string value = next.Text;
        int groups = new[] { value.Any(char.IsUpper), value.Any(char.IsLower), value.Any(char.IsDigit),
            value.Any(c => !char.IsLetterOrDigit(c)) }.Count(v => v);
        bool strong = value.Length >= 12 && groups >= 3;
        strength.Text = value.Length == 0 ? "Dùng từ 6 đến 128 ký tự." :
            strong ? "Độ mạnh cao" : value.Length >= 9 && groups >= 2 ? "Độ mạnh trung bình" :
            "Mật khẩu yếu. Nên kết hợp chữ, số và ký tự đặc biệt.";
        strength.ForeColor = value.Length == 0 ? CinemaTheme.Muted : strong ? Success : BookingStyle.Yellow;
        status.ForeColor = Warning;
        status.Text = value.Length > 0 && current.Text == value ? "Mật khẩu mới phải khác mật khẩu hiện tại." :
            confirm.Text.Length > 0 && value != confirm.Text ? "Mật khẩu xác nhận chưa khớp." : "";
        apply.Enabled = status.Text.Length == 0 && !string.IsNullOrWhiteSpace(current.Text)
            && !string.IsNullOrWhiteSpace(value) && value.Length >= 6 && value == confirm.Text;
        apply.BackColor = apply.Enabled ? BookingStyle.Yellow : CinemaTheme.Muted;
    }

    internal void ResetInputs(bool changed = false)
    {
        reveal.Checked = false;
        current.Clear();
        next.Clear();
        confirm.Clear();
        status.ForeColor = Success;
        status.Text = changed ? "Đã đổi mật khẩu." : "";
    }
}
