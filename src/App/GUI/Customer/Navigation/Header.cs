
using Cinema.FuntionHelper;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Cinema.Controls
{
    public class Header : UserControl
    {
        public RoundedSearchBox txtSearch = new RoundedSearchBox()
        {
            Bounds = new Rectangle(560, 25, 280, 45),
            BorderRadius = 18
        };

        Panel line = new Panel
        {
            Bounds = new Rectangle(90, 100, 1080, 1),
            BackColor = Color.FromArgb(220, 224, 230)
        };

        private readonly ContextMenuStrip _userMenu =
            new ContextMenuStrip();

        PictureBox logoDangNhap = new PictureBox()
        {
            Bounds = new Rectangle(850, 35, 35, 32),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        Button btnBook;
        Button btnLichSuVe;

        // 4 sự kiện kết nối với MainForm
        public event EventHandler? BookClicked;
        public event EventHandler? HistoryClicked;
        public event EventHandler? ProfileClicked;
        public event EventHandler? LogoutClicked;

        public Button btnUser { get; } = new Button();

        public Header()
        {
            Bounds = new Rectangle(90, 0, 1080, 99);
            DoubleBuffered = true;

            var pnlTop = new Panel
            {
                Dock = DockStyle.Fill
            };

            Control logo;

            // Hiển thị logo rạp phim
            string logoPath = ImageHelper.ResPath("logo.jpg");

            if (File.Exists(logoPath))
            {
                logo = new PictureBox
                {
                    Bounds = new Rectangle(0, 8, 110, 90),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(logoPath)
                };
            }
            else
            {
                logo = new Label
                {
                    Text = "Cinema",
                    Bounds = new Rectangle(20, 8, 150, 48),
                    ForeColor = Color.FromArgb(255, 120, 0),
                    Font = new Font(
                        "Segoe UI", 18f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft
                };
            }

            // Hình nền Header
            string bgPath =
                ImageHelper.ResPath("header_bg.png");

            if (File.Exists(bgPath))
            {
                var background = Image.FromFile(bgPath);
                pnlTop.Disposed += (_, _) => background.Dispose();
                pnlTop.Paint += (_, e) => CinemaBanner.DrawCover(e.Graphics, background, pnlTop.ClientRectangle, .5f);
                pnlTop.Resize += (_, _) => pnlTop.Invalidate(true);
            }

            // Hình ảnh tài khoản
            string dangNhapPath =
                ImageHelper.ResPath("login2.png");

            if (File.Exists(dangNhapPath))
            {
                logoDangNhap.Image =
                    Image.FromFile(dangNhapPath);
            }

            logo.Cursor = Cursors.Hand;

            // Tạo nút đặt vé
            btnBook = Make_Button(
                "🎫 Đặt vé ngay",
                Color.FromArgb(255, 120, 0),
                Color.White,
                new Rectangle(200, 25, 140, 45));

            // Tạo nút xem lịch sử vé
            btnLichSuVe = Make_Button(
                "🍿 Xem lịch sử vé",
                Color.DarkViolet,
                Color.White,
                new Rectangle(350, 25, 160, 45));

            // Kết nối sự kiện đặt vé
            btnBook.Click += (s, e) =>
            {
                BookClicked?.Invoke(
                    this, EventArgs.Empty);
            };

            // Kết nối sự kiện xem lịch sử vé
            btnLichSuVe.Click += (s, e) =>
            {
                HistoryClicked?.Invoke(
                    this, EventArgs.Empty);
            };

            // Cấu hình nút tài khoản
            btnUser.Bounds =
                new Rectangle(890, 28, 185, 42);

            btnUser.FlatStyle = FlatStyle.Flat;
            btnUser.FlatAppearance.BorderSize = 0;

            btnUser.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(35, 255, 255, 255);

            btnUser.BackColor = Color.Transparent;
            btnUser.ForeColor = Color.White;

            btnUser.Font = new Font(
                "Segoe UI", 10.5f, FontStyle.Bold);

            btnUser.TextAlign =
                ContentAlignment.MiddleLeft;

            btnUser.AutoEllipsis = true;
            btnUser.Cursor = Cursors.Hand;

            // Hiển thị tài khoản đang đăng nhập
            if (string.IsNullOrEmpty(Session.TenDangNhap))
            {
                btnUser.Text = "Xin chào User";
            }
            else
            {
                btnUser.Text =
                    "Xin chào " + Session.TenDangNhap;
            }

            // Thêm các thành phần vào Header
            pnlTop.Controls.Add(logo);
            pnlTop.Controls.Add(btnBook);
            pnlTop.Controls.Add(btnLichSuVe);
            pnlTop.Controls.Add(btnUser);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(logoDangNhap);

            this.Controls.Add(pnlTop);
            this.Controls.Add(line);
            SizeChanged += ResizeHeader;
            ResizeHeader(this, EventArgs.Empty);

            // Tạo menu tài khoản
            BuildUserDropdownMenu();
            SetupUserButtonEvents();
        }

        private void ResizeHeader(object sender, EventArgs e)
        {
            int width = Math.Max(810, ClientSize.Width);
            btnUser.Width = width < 990 ? 144 : 185;
            btnUser.Left = width - btnUser.Width - 5;
            logoDangNhap.Left = btnUser.Left - 40;
            int end = logoDangNhap.Left - 10;
            // Measure the captions, not the button widths left by the previous layout.
            int book = TextRenderer.MeasureText(btnBook.Text, btnBook.Font).Width + 24;
            int history = TextRenderer.MeasureText(btnLichSuVe.Text, btnLichSuVe.Font).Width + 24;
            int actionsWidth = Math.Min(end - 250, Math.Max(330, book + history + 10));
            btnBook.Left = Math.Clamp((width - actionsWidth) / 2 - 175, 120, 200);
            btnBook.Width = (actionsWidth - 10) * book / (book + history);
            btnLichSuVe.Left = btnBook.Right + 10;
            btnLichSuVe.Width = actionsWidth - 10 - btnBook.Width;
            int searchWidth = Math.Clamp(end - btnLichSuVe.Right - 20, 100, Math.Clamp(width / 3, 340, 620));
            txtSearch.SetBounds(end - searchWidth, txtSearch.Top, searchWidth, txtSearch.Height);
        }

        // Menu thông tin cá nhân và đăng xuất
        private void BuildUserDropdownMenu()
        {
            _userMenu.Renderer = new DarkMenuRenderer();
            _userMenu.ShowImageMargin = false;

            _userMenu.BackColor =
                Color.FromArgb(28, 34, 62);

            _userMenu.ForeColor = Color.White;

            _userMenu.Font = new Font(
                "Segoe UI", 10f, FontStyle.Bold);

            // Thông tin cá nhân
            var itemProfile =
                new ToolStripMenuItem("👤   Thông tin cá nhân")
                {
                    Padding = new Padding(12, 8, 16, 8),
                    ForeColor = Color.White
                };

            itemProfile.Click += (s, e) =>
            {
                ProfileClicked?.Invoke(
                    this, EventArgs.Empty);
            };

            // Đăng xuất
            var itemLogout =
                new ToolStripMenuItem("🚪   Đăng xuất")
                {
                    Padding = new Padding(12, 8, 16, 8),

                    ForeColor =
                        Color.FromArgb(255, 110, 110)
                };

            itemLogout.Click += (s, e) =>
            {
                LogoutClicked?.Invoke(
                    this, EventArgs.Empty);
            };

            _userMenu.Items.Add(itemProfile);
            _userMenu.Items.Add(new ToolStripSeparator());
            _userMenu.Items.Add(itemLogout);
        }

        // Hiển thị menu khi di chuột hoặc bấm tài khoản
        private void SetupUserButtonEvents()
        {
            btnUser.MouseEnter += (s, e) =>
            {
                if (!_userMenu.Visible)
                {
                    _userMenu.Show(
                        btnUser,
                        new Point(0, btnUser.Height + 2));
                }
            };

            btnUser.Click += (s, e) =>
            {
                _userMenu.Show(
                    btnUser,
                    new Point(0, btnUser.Height + 2));
            };
        }

        // Thiết kế màu nền menu
        private class DarkMenuRenderer
            : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer()
                : base(new DarkColorTable())
            {
            }

            protected override void OnRenderMenuItemBackground(
                ToolStripItemRenderEventArgs e)
            {
                var rect = new Rectangle(
                    Point.Empty, e.Item.Size);

                Color bg = e.Item.Selected
                    ? Color.FromArgb(44, 34, 85)
                    : Color.FromArgb(28, 34, 62);

                using var brush = new SolidBrush(bg);

                e.Graphics.FillRectangle(brush, rect);
            }
        }

        // Cấu hình màu sắc menu
        private class DarkColorTable
            : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground
                => Color.FromArgb(28, 34, 62);

            public override Color MenuBorder
                => Color.FromArgb(243, 234, 40);

            public override Color SeparatorDark
                => Color.FromArgb(60, 70, 110);

            public override Color SeparatorLight
                => Color.Transparent;
        }

        // Hàm tạo Button dùng chung
        public static Button Make_Button(
            string text,
            Color back,
            Color fore,
            Rectangle Bound,
            float fontsize = 10f)
        {
            Button b = new Button
            {
                Text = text,
                BackColor = back,
                Bounds = Bound,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,

                TextAlign =
                    ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", fontsize, FontStyle.Bold),

                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };

            return b;
        }
    }
}
