using Cinema.BUS.SqlServer;
using Cinema.GUI.Forms.SqlServer;
using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using static QuanLyRapChieuPhim.GUI.AccountStyle;

namespace QuanLyRapChieuPhim.GUI;

public sealed partial class frmTaiKhoan : CinemaForm
{
    private readonly KhachHangBUS customers = new();
    private readonly ucThongTinCaNhan personal = new();
    private readonly ucThanhVien member = new();
    private readonly ucDoiMatKhau password = new();
    private readonly Label username = Line("", Strong);
    private readonly Label points = Line("", Body, CinemaTheme.Accent);
    private readonly Label avatar = Line("", Heading, CinemaTheme.Accent);
    private readonly Button infoButton = Action("Thông tin cá nhân", "\uE77B");
    private readonly Button memberButton = Action("Thành viên", ButtonIcons.Star);
    private readonly Button historyButton = Action("Lịch sử đặt vé", "\uE81C");
    private readonly Button passwordButton = Action("Đổi mật khẩu", "\uE72E");
    private readonly Button logout = Action("Đăng xuất", "\uE8AC");
    private readonly Button retry = Action("Tải lại hồ sơ", ButtonIcons.Refresh);
    private Func<frmVeCuaToi> createHistory;
    private frmVeCuaToi history;
    private Control currentPage;
    private Control beforeHistory;
    private KhachHangDTO customer;

    public frmTaiKhoan()
    {
        InitializeComponent();
        ButtonIcons.Attach(btnQuayLai, ButtonIcons.Back);
        var menu = Grid([100], 23, 8, 8, 12, 12, 12, 12, 13);
        sidebar.Controls.Add(menu);
        avatar.TextAlign = username.TextAlign = points.TextAlign = ContentAlignment.MiddleCenter;
        avatar.BackColor = BookingStyle.Card;
        avatar.AccessibleName = "Ảnh đại diện";
        avatar.Anchor = AnchorStyles.None;
        menu.SizeChanged += (_, _) => FitAvatar();
        avatar.Disposed += (_, _) => avatar.Image?.Dispose();
        menu.Controls.Add(avatar);
        menu.Controls.Add(username);
        menu.Controls.Add(points);
        foreach (var button in new[] { infoButton, memberButton, historyButton, passwordButton, logout })
        {
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = CinemaTheme.Hover;
            menu.Controls.Add(button);
        }
        logout.ForeColor = CinemaTheme.Accent;
        logout.BackColor = Color.FromArgb(90, 26, 39);
        foreach (var page in new UserControl[] { personal, member, password })
        {
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
        }
        retry.Dock = DockStyle.None;
        retry.Visible = false;
        content.Controls.Add(retry);
        retry.Click += async (_, _) => await LoadProfile();
        personal.AvatarChanged += PreviewAvatar;
        personal.SaveRequested += SaveProfile;
        password.ChangeRequested += ChangePassword;
        infoButton.Click += (_, _) => SelectPage(personal);
        memberButton.Click += (_, _) => SelectPage(member);
        passwordButton.Click += (_, _) => SelectPage(password);
        historyButton.Click += History_Click;
        logout.Click += (_, _) =>
        {
            if (!CanLeave()) return;
            DialogResult = DialogResult.Retry;
            ReturnToMenu();
        };
        viewport.SizeChanged += ResizeProfile;
        DpiChangedAfterParent += ResizeProfile;
        Load += async (_, _) => await LoadProfile();
        SelectPage(personal);
        ResizeProfile(this, EventArgs.Empty);
    }

    internal static async Task ShowProfileAsync(Form host, DatVeBUS booking)
    {
        using var profile = new frmTaiKhoan { createHistory = () => new frmVeCuaToi(booking) };
        var result = await profile.ShowInsideAsync(host);
        if (result == DialogResult.Retry && !host.IsDisposed)
        {
            host.DialogResult = DialogResult.Retry;
            host.Close();
        }
    }

    private void ResizeProfile(object sender, EventArgs e)
    {
        int D(int value) => LogicalToDeviceUnits(value);
        int width = Math.Clamp(viewport.ClientSize.Width - D(40), D(752), D(1260));
        int height = Math.Clamp(viewport.ClientSize.Height - D(94), D(464), D(590));
        int x = Math.Max(D(20), (viewport.ClientSize.Width - width) / 2) + viewport.AutoScrollPosition.X;
        int y = viewport.AutoScrollPosition.Y + Math.Max(D(16), (viewport.ClientSize.Height - height - D(60)) / 3);
        viewport.SuspendLayout();
        title.SetBounds(x, y, width - D(150), D(40));
        btnQuayLai.SetBounds(x + width - D(128), y, D(128), D(40));
        sidebar.SetBounds(x, y + D(58), D(222), height);
        sidebar.Padding = new Padding(D(11));
        int start = sidebar.Right + D(16);
        content.SetBounds(start, sidebar.Top, x + width - start, height);
        FitContent();
        retry.SetBounds((content.Width - D(200)) / 2, (height - D(44)) / 2, D(200), D(44));
        viewport.ResumeLayout(true);
        viewport.PerformLayout();
        FitAvatar();
    }

    private void FitAvatar()
    {
        int size = Math.Clamp(sidebar.DisplayRectangle.Height * 20 / 100, 1, LogicalToDeviceUnits(104));
        avatar.Size = new Size(size, size);
    }

    private void PreviewAvatar(byte[] data)
    {
        var old = avatar.Image;
        avatar.Image = null;
        old?.Dispose();
        avatar.Text = (customer?.HoTen ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault()?.Substring(0, 1).ToUpperInvariant() ?? "C";
        if (data == null) return;
        try
        {
            using var stream = new MemoryStream(data);
            using var image = Image.FromStream(stream);
            avatar.Image = new Bitmap(image, avatar.Size);
            avatar.Text = "";
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void FitContent()
    {
        content.Padding = currentPage is frmVeCuaToi ? Padding.Empty :
            new Padding(LogicalToDeviceUnits(22), LogicalToDeviceUnits(14),
                LogicalToDeviceUnits(22), LogicalToDeviceUnits(16));
    }

    private void SelectPage(Control selected)
    {
        if (currentPage == selected) return;
        if (currentPage is frmVeCuaToi previous) previous.CloseDetails();
        if (selected == history) beforeHistory = currentPage;
        if (selected != password) password.ResetInputs();
        currentPage = selected;
        FitContent();
        retry.Visible = selected == retry;
        foreach (var (button, page) in new[] { (infoButton, (Control)personal), (memberButton, member),
            (historyButton, history), (passwordButton, password) })
        {
            bool active = selected == page;
            if (page != null) page.Visible = active;
            button.BackColor = active ? CinemaTheme.Selection : BookingStyle.Tile;
            button.ForeColor = active ? CinemaTheme.Accent : Color.White;
            button.FlatAppearance.BorderSize = active ? 1 : 0;
            button.FlatAppearance.BorderColor = CinemaTheme.Accent;
        }
    }

    private async Task LoadProfile()
    {
        ResizeProfile(this, EventArgs.Empty);
        if (Session.MaKH is not int id) return;
        bool ok = await Work(() => customers.LayThongTinCaNhan(id)
            ?? throw new InvalidOperationException("Không tìm thấy hồ sơ khách hàng."), Bind);
        if (ok || IsDisposed) return;
        infoButton.Enabled = memberButton.Enabled = passwordButton.Enabled = false;
        SelectPage(retry);
    }

    private void Bind(KhachHangDTO data)
    {
        customer = data;
        username.Text = data.TenDangNhap;
        points.Text = $"{ThanhVien.CacHang[ThanhVien.ChiSoHang(data.DiemXepHang)].Ten}   ·   {data.DiemTichLuy} điểm";
        infoButton.Enabled = memberButton.Enabled = passwordButton.Enabled = true;
        personal.Bind(data);
        member.Bind(data);
        SelectPage(personal);
    }

    private async void SaveProfile(object sender, EventArgs e)
    {
        if (customer == null || Session.MaKH != customer.MaKH) return;
        var data = personal.ReadProfile();
        bool doiAnh = data.AnhDaiDien != customer.AnhDaiDien || data.DuongDanAnhDaiDien != customer.DuongDanAnhDaiDien;
        if (await Work(() => customers.CapNhatThongTinCaNhan(data, doiAnh)) && !IsDisposed)
            personal.Saved(data);
    }

    private async void ChangePassword(object sender, EventArgs e)
    {
        if (customer == null || Session.MaKH != customer.MaKH) return;
        var input = password.Values;
        string account = customer.TenDangNhap;
        if (!await Work(() => TaiKhoanBUS.Instance.DoiMatKhau(account,
                input.Current, input.Next, input.Confirm))) return;

        bool cleared = GhiNhoDangNhap.ThuXoa(account);
        if (IsDisposed) return;
        password.ResetInputs(true);
        if (!cleared)
            MessageBox.Show(this, "Đã đổi mật khẩu nhưng không xóa được mật khẩu cũ đã lưu trên máy.",
                "Cinema Star", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void History_Click(object sender, EventArgs e)
    {
        if (createHistory == null) return;
        if (history == null)
        {
            history = createHistory();
            history.AttachToAccount(this, content);
        }
        SelectPage(history);
    }

    private bool CanLeave() => !personal.HasChanges ||
        MessageBox.Show(this, "Bỏ các thay đổi chưa lưu trong hồ sơ?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void Back_Click(object sender, EventArgs e)
    {
        if (currentPage is frmVeCuaToi tickets)
        {
            if (!tickets.CloseDetails()) SelectPage(beforeHistory);
            return;
        }
        if (CanLeave()) ReturnToMenu();
    }
}
