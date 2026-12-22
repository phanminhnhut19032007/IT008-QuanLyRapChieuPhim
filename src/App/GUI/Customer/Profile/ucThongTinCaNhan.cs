using Cinema.GUI.Forms.SqlServer;
using QuanLyRapChieuPhim.DTO;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using static QuanLyRapChieuPhim.GUI.AccountStyle;

namespace QuanLyRapChieuPhim.GUI;

public sealed class ucThongTinCaNhan : UserControl
{
    private readonly TextBox name = Input();
    private readonly TextBox phone = Input(15);
    private readonly TextBox email = Input();
    private readonly DateTimePicker birthday = new()
    {
        Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
        ShowCheckBox = true, MaxDate = DateTime.Today, Font = Strong
    };
    private readonly Label identifier = Line("—", Strong);
    private readonly Label login = Line("—", Strong);
    private readonly Label status = Line("", Body, CinemaTheme.Muted);
    private readonly Button save = Action("Lưu thay đổi", ButtonIcons.Save, true);
    private readonly Button reset = Action("Đặt lại", ButtonIcons.Undo);
    private readonly Button photo = Action("Chọn ảnh", ButtonIcons.Photo);
    private readonly Button remove = Action("Gỡ ảnh", ButtonIcons.Clear);
    private KhachHangDTO original;
    private byte[] avatar;
    private string avatarPath;
    internal event EventHandler SaveRequested;
    internal event Action<byte[]> AvatarChanged;
    internal bool HasChanges => save.Enabled && original != null;

    public ucThongTinCaNhan()
    {
        AutoScaleMode = AutoScaleMode.Inherit;
        var body = Grid([100], 12, 15, 17, 17, 17, 10, 12);
        body.Controls.Add(Line("Thông tin cá nhân", Heading));
        var pictures = Grid([39, 32, 29], 100);
        pictures.Controls.Add(Line("Ảnh đại diện", Strong));
        pictures.Controls.Add(photo);
        pictures.Controls.Add(remove);
        pictures.Padding = new Padding(0, 6, 0, 6);
        body.Controls.Add(pictures);
        void Pair(string left, Control a, string right, Control b)
        {
            var row = Grid([50, 50], 100);
            row.Controls.Add(Field(left, a));
            row.Controls.Add(Field(right, b));
            body.Controls.Add(row);
        }
        Pair("Mã khách hàng", identifier, "Tên đăng nhập", login);
        Pair("Họ và tên", name, "Ngày sinh", birthday);
        Pair("Số điện thoại", phone, "Email", email);
        body.Controls.Add(status);
        var actions = Grid([38, 26, 36], 100);
        actions.Controls.Add(reset, 1, 0);
        actions.Controls.Add(save, 2, 0);
        body.Controls.Add(actions);
        Controls.Add(body);
        save.Enabled = reset.Enabled = false;
        foreach (var box in new[] { name, phone, email }) box.TextChanged += Edited;
        birthday.ValueChanged += Edited;
        photo.Click += PickPhoto;
        remove.Click += (_, _) => SetAvatar(null);
        reset.Click += (_, _) => Bind(original);
        save.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    internal void Bind(KhachHangDTO customer)
    {
        original = customer;
        identifier.Text = $"KH{customer.MaKH:D5}";
        login.Text = customer.TenDangNhap;
        name.Text = customer.HoTen;
        phone.Text = customer.SoDienThoai;
        email.Text = customer.Email;
        birthday.Value = customer.NgaySinh is DateTime day && day >= birthday.MinDate && day <= birthday.MaxDate
            ? day : DateTime.Today;
        birthday.Checked = customer.NgaySinh.HasValue;
        avatarPath = customer.DuongDanAnhDaiDien;
        avatar = customer.AnhDaiDien;
        ShowAvatar();
    }

    internal KhachHangDTO ReadProfile() => new()
    {
        MaKH = original.MaKH, HoTen = name.Text.Trim(), NgaySinh = birthday.Checked ? birthday.Value.Date : null,
        Email = email.Text.Trim(), SoDienThoai = phone.Text.Trim(), AnhDaiDien = avatar,
        DuongDanAnhDaiDien = avatarPath
    };

    internal void Saved(KhachHangDTO data)
    {
        original.HoTen = data.HoTen;
        original.NgaySinh = data.NgaySinh;
        original.Email = data.Email;
        original.SoDienThoai = data.SoDienThoai;
        original.AnhDaiDien = data.AnhDaiDien;
        original.DuongDanAnhDaiDien = data.DuongDanAnhDaiDien;
        Bind(original);
        status.ForeColor = Success;
        status.Text = "Đã lưu thông tin cá nhân.";
    }

    private void Edited(object sender, EventArgs e)
    {
        birthday.CustomFormat = birthday.Checked ? "dd/MM/yyyy" : " ";
        if (original == null) return;
        var data = ReadProfile();
        bool dirty = data.HoTen != original.HoTen || data.Email != original.Email ||
            data.NgaySinh != original.NgaySinh?.Date || data.SoDienThoai != original.SoDienThoai ||
            data.AnhDaiDien != original.AnhDaiDien || data.DuongDanAnhDaiDien != original.DuongDanAnhDaiDien;
        reset.Enabled = save.Enabled = dirty;
        reset.BackColor = dirty ? BookingStyle.Tile : CinemaTheme.Muted;
        save.BackColor = dirty ? CinemaTheme.Primary : CinemaTheme.Muted;
        status.ForeColor = dirty ? CinemaTheme.Accent : CinemaTheme.Muted;
        status.Text = dirty ? "Có thay đổi chưa lưu." : avatar == null && avatarPath != null
            ? "Không tìm thấy ảnh trong thư mục dùng chung." : "Ảnh JPG hoặc PNG, tối đa 5 MB.";
    }

    private void SetAvatar(byte[] bytes)
    {
        avatar = bytes;
        avatarPath = null;
        ShowAvatar();
    }

    private void ShowAvatar()
    {
        remove.Enabled = avatar != null || avatarPath != null;
        remove.BackColor = remove.Enabled ? BookingStyle.Tile : CinemaTheme.Muted;
        AvatarChanged?.Invoke(avatar);
        Edited(this, EventArgs.Empty);
    }

    private void PickPhoto(object sender, EventArgs e)
    {
        using var picker = new OpenFileDialog { Filter = "Ảnh JPG, PNG|*.jpg;*.jpeg;*.png", Title = "Chọn ảnh đại diện" };
        if (picker.ShowDialog(FindForm()) != DialogResult.OK) return;
        try
        {
            using var stream = File.OpenRead(picker.FileName);
            SetAvatar(Thumbnail(stream));
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException
            or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
        {
            status.ForeColor = Warning;
            status.Text = "Không đọc được ảnh. Chọn tệp JPG hoặc PNG dưới 5 MB.";
        }
    }

    private static byte[] Thumbnail(Stream stream)
    {
        if (stream.Length > 5 * 1024 * 1024) throw new InvalidDataException();
        using var source = Image.FromStream(stream);
        if ((!source.RawFormat.Equals(ImageFormat.Jpeg) && !source.RawFormat.Equals(ImageFormat.Png))
            || (long)source.Width * source.Height > 32_000_000) throw new InvalidDataException();
        int size = Math.Min(source.Width, source.Height);
        using var image = new Bitmap(256, 256);
        using (var g = Graphics.FromImage(image))
        {
            g.Clear(BookingStyle.Tile);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(source, new Rectangle(0, 0, 256, 256), (source.Width - size) / 2,
                (source.Height - size) / 2, size, size, GraphicsUnit.Pixel);
        }
        using var output = new MemoryStream();
        image.Save(output, ImageFormat.Jpeg);
        return output.ToArray();
    }
}
